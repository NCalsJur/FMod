using System;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PruebaSonido.Audio.Editor
{
    public static class PauseAudioCheck
    {
        [MenuItem("Tools/Audio/Validate Pause Audio")]
        public static void Validate()
        {
            EnvironmentAudioCheck.Validate();
            var menu = Object.FindObjectsByType<PauseAudioMenu>(FindObjectsSortMode.None).Single();
            var events = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Single();
            Require(events.isActiveAndEnabled && events.GetComponent<InputSystemUIInputModule>().isActiveAndEnabled,
                "Enable UI input for keyboard and mouse.");
            var canvas = menu.GetComponent<Canvas>();
            Require(menu.isActiveAndEnabled && canvas && canvas.isActiveAndEnabled &&
                canvas.renderMode == RenderMode.ScreenSpaceOverlay &&
                menu.GetComponent<GraphicRaycaster>().isActiveAndEnabled &&
                menu.GetComponent<CanvasScaler>().uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize,
                "Check the pause canvas, raycaster and scaler.");

            var data = new SerializedObject(menu);
            var overlay = data.FindProperty("overlay").objectReferenceValue as GameObject;
            var hud = data.FindProperty("hud").objectReferenceValue as Canvas;
            Require(hud && hud != canvas && hud.enabled && overlay && !overlay.activeSelf &&
                overlay.transform.IsChildOf(menu.transform), "Link the gameplay HUD and hide the menu initially.");

            var rows = data.FindProperty("rows");
            var sliders = new HashSet<Slider>();
            var labels = new HashSet<TMP_Text>();
            var paths = new[] { "bus:/", "bus:/Music", "bus:/Ambience", "bus:/FX" };
            Require(rows.arraySize == paths.Length && overlay.GetComponentsInChildren<Slider>(true).Length == 4,
                "The menu needs four volume sliders.");
            for (int i = 0; i < rows.arraySize; i++)
            {
                var row = rows.GetArrayElementAtIndex(i);
                var level = row.FindPropertyRelative("slider").objectReferenceValue as Slider;
                var text = row.FindPropertyRelative("percentage").objectReferenceValue as TMP_Text;
                Require(row.FindPropertyRelative("channel").enumValueIndex == i &&
                    AudioLevels.Path((AudioLevels.Channel)i) == paths[i], "Check routing for " + paths[i]);
                Require(level && sliders.Add(level) && level.transform.IsChildOf(overlay.transform) &&
                    level.wholeNumbers && level.minValue == 0 && level.maxValue == 100 &&
                    level.fillRect && level.handleRect && level.interactable && level.navigation.selectOnDown &&
                    level.navigation.selectOnUp && text && labels.Add(text) && text.transform.IsChildOf(level.transform),
                    "Check slider, navigation and percentage for " + paths[i]);
            }

            var resume = data.FindProperty("resume").objectReferenceValue as Button;
            var reset = data.FindProperty("reset").objectReferenceValue as Button;
            Require(resume && reset && resume != reset && resume.interactable && reset.interactable &&
                resume.transform.IsChildOf(overlay.transform) && reset.transform.IsChildOf(overlay.transform),
                "Check Resume and Reset buttons.");
            var sounds = GameAudio.Events;
            Require(sounds.pause.Path == "snapshot:/Pause" && sounds.openMenu.Path == "event:/UI/Open" &&
                sounds.closeMenu.Path == "event:/UI/Close" &&
                EventManager.EventFromGUID(sounds.openMenu.Guid).IsOneShot &&
                EventManager.EventFromGUID(sounds.closeMenu.Guid).IsOneShot, "Check Pause, Open and Close in FMOD.");
            Debug.Log("Pause audio validated: 4 sliders, 4 buses, 2 buttons, UI input, Pause, Open and Close.");
        }

        private static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
    }
}
