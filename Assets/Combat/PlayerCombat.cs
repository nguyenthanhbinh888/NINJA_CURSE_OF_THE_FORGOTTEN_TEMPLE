using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] int damage = 1;
    [SerializeField] float cooldown = .45f;
    [SerializeField] float attackOffset = .87f;
    [SerializeField] float attackRadius = .89f;
    [SerializeField] LayerMask enemyMask = 1 << 9;
    [SerializeField] LayerMask wallMask = 1 << 8;

    readonly HashSet<Health> seen = new();
    float readyAt, swingEnd, hitTime;
    bool hitPending;
    Vector2 direction;
    Health health;
    ActorMotion motion;
    public bool Swinging => Time.time < swingEnd;

    void Awake()
    {
        health = GetComponent<Health>();
        motion = GetComponent<ActorMotion>();
    }

    public bool TryAttack(Vector2 facing)
    {
        if (!GameManager.Playing || !GameManager.HasSword || health.IsDead || Time.time < readyAt)
            return false;
        readyAt = Time.time + cooldown;
        swingEnd = Time.time + .28f;
        hitTime = Time.time + .085f;
        direction = facing.normalized;
        hitPending = true;
        motion.Animate("Attack", facing, true);
        GameManager.Sound("attack");
        return true;
    }

    void Update()
    {
        if (health.IsDead) hitPending = false;
        if (!hitPending || Time.time < hitTime || !GameManager.Playing) return;
        hitPending = false;
        Vector2 center = (Vector2)transform.position + direction * attackOffset;
        seen.Clear();
        foreach (var hit in Physics2D.OverlapCircleAll(center, attackRadius, enemyMask))
        {
            var target = hit.GetComponentInParent<Health>();
            if (!target || !seen.Add(target)) continue;
            if (Physics2D.Linecast(transform.position, target.transform.position, wallMask)) continue;
            target.TakeDamage(damage);
        }
    }
}
