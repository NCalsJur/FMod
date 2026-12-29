using UnityEngine;

namespace PruebaSonido.Audio
{
    [DisallowMultipleComponent, RequireComponent(typeof(Animator))]
    public sealed class ChestAudio : MonoBehaviour
    {
        // El clip Open envía el evento una vez, justo cuando empieza a moverse la tapa.
        public void OnLidOpening()
        {
            if (isActiveAndEnabled)
                GameAudio.PlayOneShot(GameAudio.Events.chest, transform.position);
        }
    }
}
