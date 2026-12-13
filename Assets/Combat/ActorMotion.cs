using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class ActorMotion : MonoBehaviour
{
    public enum Style { Ninja, Mushroom, Giant }
    public Style style;
    public SpriteRenderer weapon, shadow;
    public Sprite[] cut, smoke;

    Animator animator;
    SpriteRenderer body;
    string pose;
    int facing;
    float flashUntil;
    float hurtUntil;
    bool dead;

    void Awake()
    {
        animator = GetComponent<Animator>();
        body = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        body.sortingOrder = 1000 - Mathf.RoundToInt(transform.position.y * 10f);
        if (weapon) weapon.sortingOrder = body.sortingOrder + (facing == 1 ? -1 : 1);
        if (shadow) shadow.sortingOrder = body.sortingOrder - 2;
        body.color = Time.time < flashUntil && Mathf.FloorToInt(Time.time * 16) % 2 == 0
            ? new Color(1f, .55f, .52f, .6f) : Color.white;
    }

    public void Animate(string action, Vector2 direction, bool restart = false)
    {
        if (dead || ((action == "Idle" || action == "Walk") && Time.time < hurtUntil)) return;
        int previousFacing = facing;
        if (direction.sqrMagnitude > .01f)
        {
            facing = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x)
                ? (direction.y < 0 ? 0 : 1) : (direction.x < 0 ? 2 : 3);
            if (style == Style.Giant && Mathf.Abs(direction.x) > .05f) body.flipX = direction.x < 0;
        }
        bool directional = style != Style.Giant && action != "Dead";
        if (!restart && pose == action && (!directional || previousFacing == facing)) return;
        string target = directional ? action + facing : action;
        animator.Play(target, 0, 0);
        if (weapon) weapon.enabled = action == "Attack";
        pose = action;
    }

    public void Hit(float invulnerability)
    {
        flashUntil = Time.time + Mathf.Max(.15f, invulnerability);
        // Keep a boss wind-up or sword swing readable when a hit lands.
        if (pose != "Attack" && pose != "Charge")
        {
            Animate("Hurt", Vector2.zero, true);
            hurtUntil = Time.time + .12f;
        }
        Burst(cut);
    }

    public void Die()
    {
        Animate("Dead", Vector2.zero);
        dead = true;
        Burst(smoke);
    }

    void Burst(Sprite[] frames)
    {
        var puff = new GameObject("Impact").AddComponent<CombatBurst>();
        puff.transform.position = transform.position;
        puff.Init(frames, style == Style.Giant ? 1.6f : 1f);
    }
}
