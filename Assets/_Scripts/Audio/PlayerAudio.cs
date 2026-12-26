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

        private void Awake()
        {
            player = GetComponentInParent<PlayerController>();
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

        private void Play(PlayerAction action)
        {
            GameAudio.PlayOneShot(GameAudio.Events.playerActions, player.transform.position,
                "PlayerAction", (int)action);
        }
    }
}
