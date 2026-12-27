using System;
using System.Linq;
using FMODUnity;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace PruebaSonido.Audio.Editor
{
    public static class PlayerAudioCheck
    {
        [MenuItem("Tools/Audio/Validate Player Audio")]
        public static void Validate()
        {
            AudioSetupCheck.Validate();
            var actor = Object.FindFirstObjectByType<PlayerController>();
            var audio = actor.GetComponentsInChildren<PlayerAudio>(true);
            Require(audio.Length == 1 && audio[0].isActiveAndEnabled, "Expected one active PlayerAudio.");
            Require(!actor.GetComponentsInChildren<StudioEventEmitter>(true)
                .Any(e => e.EventReference.Guid.Equals(GameAudio.Events.steps.Guid)), "Remove the old Steps emitter.");

            var animator = audio[0].GetComponent<Animator>();
            var run = animator.runtimeAnimatorController.animationClips.First(c => c.name == "Run");
            var frames = AnimationUtility.GetAnimationEvents(run)
                .Where(e => e.functionName == nameof(PlayerAudio.OnFootstep))
                .Select(e => Mathf.RoundToInt(e.time * run.frameRate));
            Require(frames.SequenceEqual(new[] { 1, 6 }), "Run should have two foot contacts on frames 1 and 6.");

            var catalog = GameAudio.Events;
            var actions = EventManager.EventFromGUID(catalog.playerActions.Guid);
            var steps = EventManager.EventFromGUID(catalog.steps.Guid);
            Require(actions.IsOneShot && steps.IsOneShot, "Actions and Steps should end on their own.");
            CheckLabels(actions, "PlayerAction", "Jump", "AirJump", "Land", "Slash", "Roll", "Hurt");
            CheckLabels(steps, "FloorChange", Enum.GetNames(typeof(FloorMaterial)));
            var speed = steps.LocalParameters.Single(p => p.Name == "Speed");
            Require(speed.Min == 0 && speed.Max == 1, "Review Speed mapping in PlayerAudio.");

            var surfaces = Object.FindObjectsByType<FootstepSurface>(FindObjectsSortMode.None);
            Require(surfaces.Any(s => s.GetComponent<TilemapCollider2D>()), "Missing surface on the level tilemap.");
            var materials = new System.Collections.Generic.HashSet<int>();
            foreach (var surface in surfaces)
            {
                var data = new SerializedObject(surface);
                materials.Add(data.FindProperty("material").enumValueIndex);
                var regions = data.FindProperty("regions");
                for (int i = 0; i < regions.arraySize; i++)
                    materials.Add(regions.GetArrayElementAtIndex(i).FindPropertyRelative("material").enumValueIndex);
            }
            Require(materials.SetEquals(new[] { 0, 1, 2, 3 }), "Check all four floor assignments.");
            Debug.Log($"PlayerAudio validated: six actions, two contacts, four materials on {surfaces.Length} surfaces.");
        }

        private static void CheckLabels(EditorEventRef sound, string name, params string[] labels)
        {
            var parameter = sound.LocalParameters.Single(p => p.Name == name);
            Require(parameter.Labels.SequenceEqual(labels), "Unexpected label order for " + name);
        }

        private static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
    }
}
