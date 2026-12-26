using UnityEngine;

namespace PruebaSonido.Audio
{
    [DisallowMultipleComponent, RequireComponent(typeof(Animator))]
    public sealed class ChestAudio : MonoBehaviour
    {
        // Only the non-looping Open clip sends this event, when the lid first moves.
        public void OnLidOpening()
        {
            if (isActiveAndEnabled)
                GameAudio.PlayOneShot(GameAudio.Events.chest, transform.position);
        }
    }
}
