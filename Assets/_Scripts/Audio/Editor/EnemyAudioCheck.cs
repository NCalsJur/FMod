using System;
using System.Linq;
using FMODUnity;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PruebaSonido.Audio.Editor
{
    public static class EnemyAudioCheck
    {
        [MenuItem("Tools/Audio/Validate Enemy Audio")]
        public static void Validate()
        {
            PlayerAudioCheck.Validate();
            var sound = EventManager.EventFromGUID(GameAudio.Events.enemyActions.Guid);
            Require(sound.Is3D && sound.IsOneShot, "Enemy actions must be 3D one-shots.");
            var action = sound.LocalParameters.Single(p => p.Name == "EnemyAction");
            Require(action.Labels.SequenceEqual(new[] { "Strike", "Hit", "Fall" }),
                "EnemyAction labels do not match EnemyAudio.");

            var player = Object.FindFirstObjectByType<PlayerController>();
            var enemies = Object.FindObjectsByType<BasicEnemy>(FindObjectsSortMode.None);
            Require(enemies.Length > 0, "No enemies in SoundScene.");
            foreach (var enemy in enemies)
            {
                var data = new SerializedObject(enemy);
                var receiver = enemy.GetComponents<EnemyAudio>();
                Require(receiver.Length == 1 && receiver[0].isActiveAndEnabled, enemy.name + ": missing EnemyAudio.");
                Require((data.FindProperty("playerLayer").intValue & (1 << player.gameObject.layer)) != 0,
                    enemy.name + ": player outside attack mask.");
                Require(data.FindProperty("attackRadius").floatValue > 0 && data.FindProperty("Health").intValue > 0,
                    enemy.name + ": invalid attack radius or health.");
                var animator = data.FindProperty("enemyAnimator").objectReferenceValue as Animator;
                Require(animator && animator.gameObject == enemy.gameObject && animator.isActiveAndEnabled,
                    enemy.name + ": animation events cannot reach the enemy.");
                var controller = (AnimatorController)animator.runtimeAnimatorController;
                var machine = controller.layers[0].stateMachine;
                Require(machine.anyStateTransitions.Any(t => t.destinationState && t.destinationState.name == "Death"
                    && t.conditions.Any(c => c.parameter == "Die")), "Missing transition to Death.");
                var attack = controller.animationClips.First(c => c.name == "Attack");
                var death = controller.animationClips.First(c => c.name == "Death");
                Require(attack.isLooping && !death.isLooping, "Check Attack and Death loop settings.");
                Marker(attack, nameof(BasicEnemy.OnAttackWindup), 0);
                Marker(attack, nameof(BasicEnemy.OnAttackImpact), 5 / attack.frameRate);
                Marker(death, nameof(BasicEnemy.OnDeathFinished), death.length);
            }
            Debug.Log($"EnemyAudio validated: {enemies.Length} enemies, 3D EnemyAction, attack and death markers.");
        }

        private static void Marker(AnimationClip clip, string method, float time)
        {
            var events = AnimationUtility.GetAnimationEvents(clip).Where(e => e.functionName == method).ToArray();
            Require(events.Length == 1 && Mathf.Approximately(events[0].time, time),
                clip.name + ": check timing or duplicates for " + method);
        }

        private static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
    }
}
