using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PickableItem : MonoBehaviour
{
    public int amount = 1;
    public event Action Collected;
    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected || !isActiveAndEnabled) return;
        var player = collision.GetComponentInParent<PlayerController>();
        if (!player || !player.isActiveAndEnabled) return;

        // Multiple colliders can enter in the same physics step, before Destroy takes effect.
        collected = true;
        player.addPickable(amount);
        Collected?.Invoke();
        Destroy(gameObject);
    }
}
