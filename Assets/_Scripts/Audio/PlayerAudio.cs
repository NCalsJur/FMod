using UnityEngine;

namespace PruebaSonido.Audio
{
    // El Animator envía los apoyos del clip Run a este componente.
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
            // El primer contacto y los pequeños desniveles no son aterrizajes.
            if (grounded && airborne && impact > 2f)
                Play(PlayerAction.Land);
            airborne = !grounded;
        }

        // Run marca los apoyos en los fotogramas 1 y 6. Al mezclar direcciones solo cuenta el clip dominante.
        public void OnFootstep(AnimationEvent step)
        {
            if (!isActiveAndEnabled || !player.CanStep || step.animatorClipInfo.weight < 0.5f) return;

            if (!TryGetGroundContact(out var hit)) return;
            var surface = hit.collider.GetComponent<FootstepSurface>();
            if (!surface) return;

            var floor = surface.At(hit.point, hit.normal);
            GameAudio.PlayFootstep(hit.point, floor, player.RunSpeedFraction >= 0.65f);
        }

        private bool TryGetGroundContact(out ContactPoint2D hit)
        {
            // Si el jugador toca una pared y el suelo, elegimos el apoyo más vertical.
            hit = default;
            int count = feet.GetContacts(contacts);
            float bestNormal = 0.5f;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].normal.y <= bestNormal) continue;
                hit = contacts[i];
                bestNormal = hit.normal.y;
                found = true;
            }
            return found;
        }

        private void Play(PlayerAction action)
        {
            GameAudio.PlayOneShot(GameAudio.Events.playerActions, player.transform.position,
                "PlayerAction", (int)action);
        }
    }
}
