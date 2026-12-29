using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PruebaSonido.Audio.Editor
{
    public static class AudioChecks
    {
        internal const string ScenePath = "Assets/Scenes/SoundScene.unity";

        [MenuItem("Tools/Audio/Validate All Audio")]
        public static void ValidateAll()
        {
            AudioSetupCheck.Validate();
            PlayerAudioCheck.Validate();
            EnemyAudioCheck.Validate();
            CollectiblesAudioCheck.Validate();
            EnvironmentAudioCheck.Validate();
            PauseAudioCheck.Validate();
        }

        internal static Scene RequireScene()
        {
            var scene = SceneManager.GetActiveScene();
            // En una sesión interactiva nunca sustituimos la escena abierta.
            if (scene.path != ScenePath && Application.isBatchMode && !Application.isPlaying)
                scene = EditorSceneManager.OpenScene(ScenePath);

            Require(scene.path == ScenePath, "Open SoundScene to run this check.");
            return scene;
        }

        internal static PlayerController RequirePlayer()
        {
            var player = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
            Require(player, "Missing active player in SoundScene.");
            return player;
        }

        internal static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
