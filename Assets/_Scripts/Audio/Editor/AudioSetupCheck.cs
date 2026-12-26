using System;
using System.IO;
using System.Linq;
using FMODUnity;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PruebaSonido.Audio.Editor
{
    // Run from the menu with SoundScene open, or with -executeMethod in batch mode.
    public static class AudioSetupCheck
    {
        private const string ScenePath = "Assets/Scenes/SoundScene.unity";

        [MenuItem("Tools/Audio/Validate SoundScene")]
        public static void Validate()
        {
            var first = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled);
            Require(first != null && first.path == ScenePath, "SoundScene must be the first enabled build scene.");
            if (Application.isBatchMode && !Application.isPlaying)
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath);

            var scene = SceneManager.GetActiveScene();
            Require(scene.path == ScenePath, "Open SoundScene to run this check.");
            var roots = scene.GetRootGameObjects();
            var listeners = roots.SelectMany(root => root.GetComponentsInChildren<StudioListener>(true)).ToArray();
            Require(listeners.Length == 1 && listeners[0].isActiveAndEnabled && Camera.main &&
                    listeners[0].gameObject == Camera.main.gameObject, "Expected one StudioListener on Main Camera.");
            var player = listeners[0].AttenuationObject;
            Require(player && player.GetComponent<PlayerController>(), "Link attenuation to the player.");
            Require(!roots.Any(root => root.GetComponentInChildren<AudioSource>(true) ||
                                      root.GetComponentInChildren<AudioListener>(true)), "Unexpected Unity audio component.");

            var settings = FMODUnity.Settings.Instance;
            Require(settings.BankLoadType == BankLoadType.All && settings.ImportType == ImportType.StreamingAssets,
                    "Enable automatic bank loading through StreamingAssets.");
            Require(settings.MasterBanks.Contains("Master"), "Missing Master bank.");
            foreach (var bank in new[] { "Gameplay", "Environment", "Music" })
                Require(settings.Banks.Contains(bank), "Missing bank in FMOD settings: " + bank);
            foreach (var bank in new[] { "Master", "Master.strings", "Gameplay", "Environment", "Music" })
            {
                var file = new FileInfo(Path.Combine(settings.SourceBankPath, "Desktop", bank + ".bank"));
                Require(file.Exists && file.Length > 0, "Missing or empty bank: " + file.FullName);
            }

            var catalog = GameAudio.Events;
            Require(catalog, "Resources/AudioCatalog is missing.");
            var fields = typeof(AudioCatalog).GetFields().Where(field => field.FieldType == typeof(EventReference));
            var guids = new System.Collections.Generic.HashSet<FMOD.GUID>();
            foreach (var field in fields)
            {
                var entry = (EventReference)field.GetValue(catalog);
                var actual = EventManager.EventFromGUID(entry.Guid);
                Require(actual && actual.Path == entry.Path, "Invalid FMOD reference: " + field.Name);
                Require(guids.Add(entry.Guid), "Duplicate FMOD reference: " + field.Name);
            }
            Debug.Log($"SoundScene validated: one StudioListener, no native audio components, five bank files, {guids.Count} FMOD references.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
