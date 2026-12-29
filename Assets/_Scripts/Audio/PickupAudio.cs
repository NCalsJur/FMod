using UnityEngine;

namespace PruebaSonido.Audio
{
    [DisallowMultipleComponent, RequireComponent(typeof(PickableItem))]
    public sealed class PickupAudio : MonoBehaviour
    {
        private PickableItem item;

        private void Awake() => item = GetComponent<PickableItem>();
        private void OnEnable() => item.Collected += Play;
        private void OnDisable() => item.Collected -= Play;

        private void Play()
        {
            // FMOD termina de reproducir el sonido aunque la manzana ya no esté en escena.
            GameAudio.PlayOneShot(GameAudio.Events.pickupCoin, transform.position);
        }
    }
}
