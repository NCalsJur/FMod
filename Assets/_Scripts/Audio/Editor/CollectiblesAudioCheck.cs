using System;
using System.Linq;
using FMODUnity;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PruebaSonido.Audio.Editor
{
    public static class CollectiblesAudioCheck
    {
        [MenuItem("Tools/Audio/Validate Collectibles Audio")]
        public static void Validate()
        {
            EnemyAudioCheck.Validate();
            var events = GameAudio.Events;
            var pickup = EventManager.EventFromGUID(events.pickupCoin.Guid);
            var chest = EventManager.EventFromGUID(events.chest.Guid);
            Require(pickup.IsOneShot && !pickup.Is3D && pickup.Length > 0, "Check the 2D pickup one-shot.");
            Require(chest.IsOneShot && chest.Is3D && chest.Length > 0, "Check the 3D chest one-shot.");

            var player = Object.FindFirstObjectByType<PlayerController>();
            var playerData = new SerializedObject(player);
            Require(playerData.FindProperty("pickablesText").objectReferenceValue, "Connect the pickup counter.");
            int interactables = playerData.FindProperty("Interactuable").intValue;
            var items = Object.FindObjectsByType<PickableItem>(FindObjectsSortMode.None);
            Require(items.Length > 0, "No collectibles found.");
            foreach (var item in items)
            {
                Require(item.isActiveAndEnabled && item.amount > 0, item.name + ": invalid pickup.");
                Require(item.GetComponents<Collider2D>().Any(c => c.enabled && c.isTrigger),
                    item.name + ": missing trigger.");
                Require(!Physics2D.GetIgnoreLayerCollision(item.gameObject.layer, player.gameObject.layer),
                    item.name + ": player layer ignored.");
                Require(item.GetComponents<PickupAudio>().Count(a => a.isActiveAndEnabled) == 1,
                    item.name + ": expected one active PickupAudio.");
            }

            var chests = Object.FindObjectsByType<Animator>(FindObjectsSortMode.None)
                .Where(a => a.runtimeAnimatorController is AnimatorController ac && ac.parameters.Any(p =>
                    p.name == "IsOpened" && p.type == AnimatorControllerParameterType.Bool)).ToArray();
            Require(chests.Length > 0, "No chest animators found.");
            foreach (var animator in chests)
            {
                Require(animator.GetComponents<ChestAudio>().Count(a => a.isActiveAndEnabled) == 1,
                    animator.name + ": expected one active ChestAudio.");
                Require((interactables & (1 << animator.gameObject.layer)) != 0 &&
                    animator.TryGetComponent<Collider2D>(out var collider) && collider.enabled,
                    animator.name + ": check interaction layer and collider.");
                var controller = (AnimatorController)animator.runtimeAnimatorController;
                var open = (AnimationClip)controller.layers[0].stateMachine.states.Single(s => s.state.name == "Open").state.motion;
                var markers = controller.animationClips.Distinct().SelectMany(clip =>
                    AnimationUtility.GetAnimationEvents(clip).Where(e => e.functionName == nameof(ChestAudio.OnLidOpening))
                    .Select(e => (clip, e.time))).ToArray();
                Require(!open.isLooping && markers.Length == 1 && markers[0].clip == open &&
                    Mathf.Approximately(markers[0].time, 6f / open.frameRate), animator.name + ": check Open frame 6.");
            }

            Debug.Log($"Collectibles audio validated: {items.Length} pickups, {chests.Length} chests, " +
                $"PickupCoin {pickup.Length} ms, Chest {chest.Length} ms.");
        }

        private static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
    }
}
