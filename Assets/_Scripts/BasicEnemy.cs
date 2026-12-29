using System;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(Collider2D))]
public class BasicEnemy : MonoBehaviour
{
    [SerializeField] private int Health = 5;
    [SerializeField] private float attackRadius = 2;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Animator enemyAnimator;

    public event Action Struck;
    public event Action Damaged;
    public event Action Died;

    private static readonly int Attacking = Animator.StringToHash("isAttaking");
    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private static readonly int Die = Animator.StringToHash("Die");

    private SpriteRenderer sprite;
    private Collider2D body;
    private bool armed;

    private void Awake()
    {
        if (!enemyAnimator) enemyAnimator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        body = GetComponent<Collider2D>();
    }

    private Collider2D FindPlayer() =>
        Physics2D.OverlapCircle(transform.position, attackRadius, playerLayer);

    private void Update()
    {
        if (Health > 0) enemyAnimator.SetBool(Attacking, FindPlayer() != null);
    }

    // El esqueleto mantiene la dirección que eligió al iniciar el ataque.
    public void OnAttackWindup()
    {
        if (Health <= 0 || !isActiveAndEnabled) return;
        var target = FindPlayer();
        armed = target != null;
        if (armed) sprite.flipX = target.bounds.center.x < transform.position.x;
    }

    // Fotograma 5. La espada suena incluso si el jugador esquiva el golpe.
    public void OnAttackImpact()
    {
        if (!armed || Health <= 0 || !isActiveAndEnabled) return;
        armed = false;
        Struck?.Invoke();

        var target = FindPlayer();
        if (!target || !CanHit(target.bounds)) return;

        var player = target.GetComponentInParent<PlayerController>();
        if (player && player.isActiveAndEnabled) player.NotifyDamageTaken();
    }

    private bool CanHit(Bounds target)
    {
        float direction = sprite.flipX ? -1f : 1f;
        bool inFront = (target.center.x - transform.position.x) * direction > 0f;
        bool sameHeight = target.min.y <= body.bounds.max.y && target.max.y >= body.bounds.min.y;
        return inFront && sameHeight;
    }

    public void TakeDamage(int damage)
    {
        if (Health <= 0 || damage <= 0) return;
        armed = false;
        Health = Mathf.Max(0, Health - damage);
        if (Health > 0)
        {
            enemyAnimator.SetTrigger(Hurt);
            Damaged?.Invoke();
            return;
        }

        // La muerte sustituye al sonido de daño y deja libre el paso.
        body.enabled = false;
        enemyAnimator.SetBool(Attacking, false);
        enemyAnimator.ResetTrigger(Hurt);
        enemyAnimator.SetTrigger(Die);
        Died?.Invoke();
    }

    // El último fotograma de Death permite retirar al enemigo.
    public void OnDeathFinished()
    {
        if (Health == 0) Destroy(gameObject);
    }
}
