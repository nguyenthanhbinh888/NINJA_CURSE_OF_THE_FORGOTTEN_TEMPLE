using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Health : MonoBehaviour
{
    [SerializeField, Min(1)] int maxHP = 5;
    [SerializeField] float invulnerability = .8f;
    [SerializeField] int currentHP;

    public int HP => currentHP;
    public int MaxHP => maxHP;
    public bool IsDead => HP <= 0;
    public event Action<int, int> Changed;
    public event Action Died;

    ActorMotion motion;
    float protectedUntil;

    public void Configure(int hp, float immunity)
    {
        currentHP = maxHP = hp;
        invulnerability = immunity;
    }

    void Awake()
    {
        currentHP = maxHP;
        motion = GetComponent<ActorMotion>();
    }

    public void SetHP(int hp)
    {
        if (IsDead) return;
        currentHP = Mathf.Clamp(hp, 0, maxHP);
        Changed?.Invoke(HP, MaxHP);
        if (!IsDead) return;
        GetComponent<Rigidbody2D>().simulated = false;
        motion.Die();
        Died?.Invoke();
        if (CompareTag("Player")) GameManager.PlayerDied();
    }

    public bool Heal(int amount)
    {
        if (IsDead || amount <= 0 || HP >= MaxHP) return false;
        SetHP(HP + amount);
        return true;
    }

    public bool TakeDamage(int amount)
    {
        if (!GameManager.Playing || IsDead || amount <= 0 || Time.time < protectedUntil) return false;
        protectedUntil = Time.time + invulnerability;
        GameManager.Sound(CompareTag("Player") ? "hurt" : "hit");
        SetHP(HP - amount);
        if (!IsDead) motion.Hit(invulnerability);
        return true;
    }
}
