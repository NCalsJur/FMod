using System;
using System.Linq;
using FMODUnity;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PruebaSonido.Audio.Editor
{
    public static class EnvironmentAudioCheck
    {
        [MenuItem("Tools/Audio/Validate Environment Audio")]
        public static void Validate()
        {
            CollectiblesAudioCheck.Validate();
            var zones = Object.FindObjectsByType<EnvironmentAudio>(FindObjectsSortMode.None).Single();
            var emitters = Object.FindObjectsByType<EnvironmentEmitters>(FindObjectsSortMode.None).Single();
            var player = Object.FindFirstObjectByType<PlayerController>().transform;
            foreach (var component in new MonoBehaviour[] { zones, emitters })
                Require(component.isActiveAndEnabled &&
                    new SerializedObject(component).FindProperty("player").objectReferenceValue == player,
                    component.name + ": check player reference.");

            var events = GameAudio.Events;
            var ambience = EventManager.EventFromGUID(events.zoneAmbience.Guid);
            var music = EventManager.EventFromGUID(events.dynamicMusic.Guid);
            var zone = ambience.LocalParameters.Single(p => p.Name == "Zone");
            var mix = music.LocalParameters.Single(p => p.Name == "MusicZone");
            Require(!ambience.IsOneShot && zone.Labels.SequenceEqual(Enum.GetNames(typeof(SoundZone))),
                "Check Zone labels and persistence.");
            Require(!music.IsOneShot && music.Length == 40000 && mix.Min == 0 && mix.Max == 5,
                "Check the music loop and MusicZone range.");
            Require(EventManager.EventFromGUID(events.cave.Guid).Path == "snapshot:/Cave", "Missing Cave snapshot.");

            void CheckPoint(float x, float y, SoundZone expected, bool cave = false)
            {
                var point = new Vector2(x, y);
                Require(zones.ZoneAt(point) == expected && zones.InCave(point) == cave,
                    $"Review {expected} at {point} (Cave={cave}).");
            }
            CheckPoint(0, 1, SoundZone.Inicio);
            CheckPoint(22, 1, SoundZone.Inicio);
            CheckPoint(-29, 1, SoundZone.Bosque);
            CheckPoint(8, 1, SoundZone.Bosque);
            CheckPoint(31, 0, SoundZone.Bosque);
            CheckPoint(-29, -8, SoundZone.Cementerio, true);
            CheckPoint(-31.7f, -4, SoundZone.Cementerio, true);
            CheckPoint(-22, -3, SoundZone.Cementerio);
            CheckPoint(-7, -7, SoundZone.Mercado);
            CheckPoint(-7, -13, SoundZone.Pozo);
            CheckPoint(11.7f, -6, SoundZone.Plantacion);
            CheckPoint(8, -16, SoundZone.Plantacion);

            var data = new SerializedObject(emitters);
            var sources = data.FindProperty("sources");
            var sounds = new[] { events.campfire, events.torch, events.well, events.wind, events.plants, events.crickets };
            var counts = new int[sounds.Length];
            var unique = new System.Collections.Generic.HashSet<(int, Transform)>();
            for (int i = 0; i < sources.arraySize; i++)
            {
                var source = sources.GetArrayElementAtIndex(i);
                int kind = source.FindPropertyRelative("kind").enumValueIndex;
                var anchor = source.FindPropertyRelative("anchor").objectReferenceValue as Transform;
                Require(anchor && anchor.gameObject.activeInHierarchy && unique.Add((kind, anchor)),
                    $"Source {i} has a missing, inactive or duplicate anchor.");
                counts[kind]++;
            }
            for (int i = 0; i < sounds.Length; i++)
            {
                var sound = EventManager.EventFromGUID(sounds[i].Guid);
                Require(counts[i] > 0 && sound.Is3D && sound.MaxDistance > sound.MinDistance &&
                    sound.IsOneShot == (i >= (int)EnvironmentEmitters.Kind.Plants),
                    "Review emitters and 3D settings for " + sound.Path);
            }
            Require(counts[(int)EnvironmentEmitters.Kind.Torch] == 5, "Check all five torches.");
            Debug.Log($"Environment audio validated: 6 zones, 12 positions, {sources.arraySize} sources, " +
                "DynamicMusic and Cave.");
        }

        private static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
    }
}
