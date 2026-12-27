using UnityEngine;

namespace PruebaSonido.Audio
{
    [DisallowMultipleComponent, RequireComponent(typeof(BasicEnemy))]
    public sealed class EnemyAudio : MonoBehaviour
    {
        private enum EnemyAction { Strike = 0, Hit = 1, Fall = 2 }
        private BasicEnemy enemy;

        private void Awake() => enemy = GetComponent<BasicEnemy>();

        private void OnEnable()
        {
            enemy.Struck += OnStrike;
            enemy.Damaged += OnHit;
            enemy.Died += OnFall;
        }

        private void OnDisable()
        {
            enemy.Struck -= OnStrike;
            enemy.Damaged -= OnHit;
            enemy.Died -= OnFall;
        }

        private void OnStrike() => Play(EnemyAction.Strike);
        private void OnHit() => Play(EnemyAction.Hit);
        private void OnFall() => Play(EnemyAction.Fall);

        // A detached one-shot lets the bones finish sounding after the sprite disappears.
        private void Play(EnemyAction action)
        {
            GameAudio.PlayOneShot(GameAudio.Events.enemyActions, transform.position,
                "EnemyAction", (int)action);
        }
    }
}
