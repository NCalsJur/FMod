using UnityEngine;

namespace PruebaSonido.Audio
{
    // Lives on the Animator so Run can send its contact frames directly.
    [DisallowMultipleComponent, RequireComponent(typeof(Animator))]
    public sealed class PlayerAudio : MonoBehaviour
    {
        private enum PlayerAction { Jump = 0, AirJump = 1, Land = 2, Slash = 3, Roll = 4, Hurt = 5 }
        private PlayerController player;
        private bool airborne;
        private CapsuleCollider2D feet;
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

        private void Awake()
        {
            player = GetComponentInParent<PlayerController>();
            feet = player.GetComponent<CapsuleCollider2D>();
        }

        private void OnEnable()
        {
            airborne = false;
            player.Jumped += OnJump;
            player.GroundedChanged += OnGroundChanged;
            player.Attacked += OnAttack;
            player.Dashed += OnRoll;
            player.DamageTaken += OnHurt;
        }

        private void OnDisable()
        {
            player.Jumped -= OnJump;
            player.GroundedChanged -= OnGroundChanged;
            player.Attacked -= OnAttack;
            player.Dashed -= OnRoll;
            player.DamageTaken -= OnHurt;
        }

        private void OnJump(bool extraJump) => Play(extraJump ? PlayerAction.AirJump : PlayerAction.Jump);
        private void OnAttack() => Play(PlayerAction.Slash);
        private void OnRoll() => Play(PlayerAction.Roll);
        private void OnHurt() => Play(PlayerAction.Hurt);

        private void OnGroundChanged(bool grounded, float impact)
        {
            // The first detection at spawn and tiny changes of support are silent.
            if (grounded && airborne && impact > 2f)
                Play(PlayerAction.Land);
            airborne = !grounded;
        }

        // Run frames 1 and 6. Both directions share the same clip in a blend tree.
        public void OnFootstep(AnimationEvent step)
        {
            if (!isActiveAndEnabled || !player.CanStep || step.animatorClipInfo.weight < 0.5f) return;

            int count = feet.GetContacts(contacts);
            int support = -1;
            float bestNormal = 0.5f;
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].normal.y <= bestNormal) continue;
                support = i;
                bestNormal = contacts[i].normal.y;
            }
            if (support < 0) return;

            var hit = contacts[support];
            var surface = hit.collider.GetComponent<FootstepSurface>();
            if (!surface) return;
            var floor = surface.At(hit.point, hit.normal);
            GameAudio.PlayOneShot(GameAudio.Events.steps, hit.point, "FloorChange", (int)floor,
                "Speed", player.RunSpeedFraction >= 0.65f ? 1f : 0f);
        }

        private void Play(PlayerAction action)
        {
            GameAudio.PlayOneShot(GameAudio.Events.playerActions, player.transform.position,
                "PlayerAction", (int)action);
        }
    }
}
