"""Check the SoundScene catalog and FMOD Studio authoring data after Build + Export GUIDs."""
import argparse
import re
import struct
import uuid
import xml.etree.ElementTree as ET
from pathlib import Path


def check(ok, message):
    if not ok:
        raise ValueError(message)


def prop(node, name):
    return node.findtext(f"property[@name='{name}']/value")


def links(node, name):
    return [d.text for d in node.findall(f"relationship[@name='{name}']/destination")]


def objects(tree, kind):
    return tree.findall(f"object[@class='{kind}']")


def by_id(tree, guid):
    item = tree.find(f"object[@id='{guid}']")
    check(item is not None, f"Missing FMOD object {guid}")
    return item


def catalog():
    source = Path(__file__).resolve().parents[1] / "Assets/_Scripts/Audio/Resources/AudioCatalog.asset"
    entries = {}
    for block in source.read_text(encoding="utf-8-sig").split("Guid:")[1:]:
        data = [int(n) for n in re.findall(r"Data[1-4]: (-?\d+)", block)]
        name = re.search(r"Path: (\S+)", block)[1]
        check(name not in entries, f"Duplicate path {name}")
        entries[name] = "{" + str(uuid.UUID(bytes_le=struct.pack("<4i", *data))) + "}"
    return entries


def automation(tree, parameter, target, count):
    curves = objects(tree, "Automator")
    check(len(curves) == count, f"Expected {count} {target} automations")
    for item in curves:
        check(prop(item, "nameOfPropertyBeingAutomated") == target, target)
        curve = by_id(tree, links(item, "automationCurves")[0])
        check(links(curve, "parameter") == [parameter], f"Wrong automation input for {target}")
        points = [by_id(tree, i) for i in links(curve, "automationPoints")]
        check(len({prop(p, "value") for p in points}) > 1, f"Flat curve for {target}")


def verify(project):
    meta = project / "Metadata"
    lines = (project / "Build/GUIDs.txt").read_text(encoding="utf-8-sig").splitlines()
    paths = {path: guid for guid, path in (line.split(maxsplit=1) for line in lines if line.strip())}
    refs = {k: v for k, v in paths.items() if k.startswith(("snapshot:/", "event:/"))}
    check(refs == catalog(), "Unity catalog and exported FMOD paths or GUIDs differ")
    check({n for n in refs if n.startswith("snapshot:/")} == {"snapshot:/Cave", "snapshot:/Pause"}, "Snapshots")
    bank_ids = {v for k, v in paths.items() if k.startswith("bank:/")}
    events = {}
    for path, guid in refs.items():
        kind, name = path.split(":/")
        tree = ET.parse(meta / kind.title() / (guid + ".xml"))
        check(prop(by_id(tree, guid), "name") == name.split("/")[-1], path)
        if kind == "event":
            events[name] = tree
            banks = links(by_id(tree, guid), "banks")
            check(banks and set(banks) <= bank_ids, f"Unassigned or unknown bank for {path}")
    for name in ["Master", "Master.strings", "Gameplay", "Environment", "Music"]:
        check((project / "Build/Desktop" / (name + ".bank")).stat().st_size > 0, name)
    print(f"OK: {len(refs)} catalog GUIDs, {len(events)} events, Desktop banks")

    for name, parameter, count in [("Player/Actions", "PlayerAction", 6),
                                   ("Enemy/Actions", "EnemyAction", 3),
                                   ("Steps", "FloorChange", 4),
                                   ("Environment/ZoneAmbience", "Zone", 12)]:
        tree = events[name]
        sheets = [p for p in objects(tree, "ParameterProxy")
                  if links(p, "preset") == [paths["parameter:/" + parameter]]]
        check(len(sheets) == 1, f"Missing or duplicated sheet {parameter}")
        modules = [by_id(tree, i) for i in links(sheets[0], "modules")]
        check(len(modules) == count, f"Expected {count} instruments for {parameter}")
        if parameter != "Zone":
            starts = sorted(float(prop(m, "start")) for m in modules)
            check(starts == list(range(count)), f"Overlapping or missing instrument for {parameter}")
        if name == "Steps":
            for m in modules:
                check(m.get("class") == "MultiSound" and len(set(links(m, "sounds"))) == 3, name)
            automation(tree, paths["parameter:/Speed"], "pitch", 4)
            randomizers = objects(tree, "RandomizerModulator")
            check(len(randomizers) == 4 and all(prop(m, "nameOfPropertyBeingModulated") == "pitch"
                  and float(prop(m, "amount")) > 0 for m in randomizers), "Step pitch variation")
        if parameter == "Zone":
            starts = [float(prop(m, "start")) for m in modules if m.get("class") == "SoundScatterer"]
            check(sorted(starts) == list(range(6)), "One scatter instrument per zone")
        print(f"OK: {name}, {parameter}, {count} instruments")

    for name in ["Campfire", "Torch", "Well", "Wind", "Plants", "Crickets"]:
        check(objects(events["Environment/" + name], "SpatialiserEffect"), f"Missing spatializer {name}")
    check([n for n in events if n.startswith("Music/")] == ["Music/DynamicMusic"], "Music event")
    music = events["Music/DynamicMusic"]
    layers = objects(music, "SingleSound")
    check(len(objects(music, "GroupTrack")) == len(layers) == 6, "Music tracks")
    check(len({links(layer, "audioFile")[0] for layer in layers}) == 6, "Music stems")
    check(all(float(prop(m, "length")) == 40 for m in layers + objects(music, "LoopRegion"))
          and len(objects(music, "LoopRegion")) == 1, "40-second music loop")
    zone = paths["parameter:/MusicZone"]
    automation(music, zone, "volume", 6)
    presets = [ET.parse(p) for p in (meta / "ParameterPreset").glob("*.xml")]
    preset, = [t for t in presets if t.find(f"object[@id='{zone}']") is not None]
    seek, = objects(preset, "SeekModulator")
    check(seek.get("id") in links(by_id(preset, zone), "modulators"), "MusicZone Seek")
    print("OK: 6 spatial events, 6 music stems, volume automation and Seek")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("project", type=Path, help="Folder containing PruebaSonido.fspro")
    verify(parser.parse_args().project)
