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
            // The one-shot belongs to FMOD and outlives the collected object.
            GameAudio.PlayOneShot(GameAudio.Events.pickupCoin, transform.position);
        }
    }
}
