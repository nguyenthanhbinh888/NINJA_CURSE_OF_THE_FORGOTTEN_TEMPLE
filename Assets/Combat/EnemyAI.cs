using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(ActorMotion))]
public class EnemyAI : MonoBehaviour
{
    public enum Mode { Idle, Patrol, Chase, Warning, Dash, Recover, Return, Dead }
    [SerializeField] string kind;
    [SerializeField] Mode state;
    [SerializeField] float detectRange = 5f, leash = 8f, speed = 2.1f;
    [SerializeField] LayerMask walls = 1 << 8;
    [SerializeField] SpriteRenderer warning, echo;
    [SerializeField] Sprite ring, lane;
    public Mode State => state;
    public string Kind => kind;
    public bool PhaseTwo { get; private set; }
    bool Major => kind != "Enemy";
    bool Mini => kind == "MiniBoss";

    Rigidbody2D body;
    ActorMotion motion;
    Health health, player;
    Vector2 home, direction, velocity, origin, extraZone;
    float until, radius, patrolSide = 1f;
    bool engaged, dash, echoAttack, dashHit;
    int strikes;

    public void Configure(string type, SpriteRenderer area, SpriteRenderer extra, Sprite disk, Sprite path)
    {
        kind = type;
        warning = area;
        echo = extra;
        ring = disk;
        lane = path;
        if (Major)
        {
            detectRange = 7f;
            leash = 11f;
            speed = Mini ? 2.4f : 2.25f;
        }
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        motion = GetComponent<ActorMotion>();
        health = GetComponent<Health>();
        home = body.position;
        health.Died += Die;
        health.Changed += CheckPhase;
    }

    void Start()
    {
        var hero = GameObject.FindGameObjectWithTag("Player");
        if (hero) player = hero.GetComponent<Health>();
    }

    void CheckPhase(int hp, int max)
    {
        if (kind != "Boss" || PhaseTwo || hp <= 0 || hp * 2 > max) return;
        PhaseTwo = true;
        speed *= 1.19f;
        GameManager.Sound("charge");
    }

    void Die()
    {
        state = Mode.Dead;
        warning.enabled = echo.enabled = false;
        GameManager.Sound("death");
        GameManager.EnemyKilled(this);
        Destroy(gameObject, .28f);
    }

    void FixedUpdate()
    {
        if (state != Mode.Dead)
            body.linearVelocity = GameManager.Playing ? velocity : Vector2.zero;
    }

    void Update()
    {
        velocity = Vector2.zero;
        if (state == Mode.Dead || !GameManager.Playing || !player || player.IsDead) return;
        Vector2 hero = player.transform.position;
        Vector2 offset = hero - body.position;
        float distance = offset.magnitude;

        if (state == Mode.Warning)
        {
            float brightness = .8f + .2f * Mathf.Sin(Time.time * 27f);
            warning.color = echo.color = new Color(1f, 1f, 1f, brightness);
            if (Time.time < until) return;
            warning.enabled = echo.enabled = false;
            motion.Animate("Attack", direction, true);
            if (dash)
            {
                state = Mode.Dash;
                until = Time.time + .34f;
                dashHit = false;
            }
            else
            {
                if (Vector2.Distance(hero, origin) <= radius ||
                    (echoAttack && Vector2.Distance(hero, extraZone) <= 1.55f))
                    Damage(hero);
                Recover();
            }
            return;
        }
        if (state == Mode.Dash)
        {
            if (!dashHit && distance < 1.27f)
            {
                Damage(hero);
                dashHit = true;
            }
            if (Time.time >= until) Recover();
            else velocity = direction * 13.5f;
            return;
        }
        if (state == Mode.Recover && Time.time < until)
        {
            if (until - Time.time < .4f) motion.Animate("Idle", direction);
            return;
        }

        bool clear = distance < (engaged ? leash : detectRange)
            && Vector2.Distance(home, hero) < leash
            && !Physics2D.Linecast(body.position, hero, walls);

        if (!clear)
        {
            if (engaged || state == Mode.Return)
            {
                state = Mode.Return;
                if (Vector2.Distance(body.position, home) > .3f)
                {
                    Move(home - body.position, speed * .7f);
                    return;
                }
                if (!Major) engaged = false;
            }
            if (Major)
            {
                state = Mode.Idle;
                motion.Animate("Idle", Vector2.zero);
                return;
            }
            state = Mode.Patrol;
            Vector2 path = home + Vector2.right * patrolSide * 1.5f - body.position;
            if (path.magnitude < .25f || Physics2D.CircleCast(body.position, .34f, path, .25f, walls))
                patrolSide *= -1;
            else Move(path, .85f);
            return;
        }

        if (!engaged && Major) GameManager.BossStarted(this);
        engaged = true;
        bool prepareDash = Mini && strikes % 2 == 1;
        float range = prepareDash ? 4.6f : !Major ? 1.05f : Mini ? 1.9f : 2.15f;
        if (distance > range)
        {
            state = Mode.Chase;
            Move(offset, speed);
        }
        else WindUp(hero, prepareDash);
    }

    void Move(Vector2 delta, float pace)
    {
        velocity = delta.normalized * pace;
        motion.Animate("Walk", velocity);
    }

    void WindUp(Vector2 hero, bool charge)
    {
        dash = charge;
        strikes++;
        echoAttack = PhaseTwo && strikes % 2 == 1;
        origin = body.position;
        direction = (hero - origin).normalized;
        state = Mode.Warning;
        until = Time.time + (!Major ? .44f : dash ? .82f : PhaseTwo ? .68f : .78f);
        motion.Animate(Major ? "Charge" : "Idle", direction, true);
        if (Major) GameManager.Sound("charge");
        warning.enabled = true;
        if (dash)
        {
            warning.sprite = lane;
            warning.transform.position = origin + direction * 2.65f;
            warning.transform.right = direction;
            warning.transform.localScale = new Vector3(5.5f, 2.5f, 1);
        }
        else
        {
            radius = !Major ? 1.28f : Mini ? 2.14f : PhaseTwo ? 2.92f : 2.56f;
            ShowCircle(warning, origin, radius);
            if (echoAttack)
            {
                extraZone = hero + direction * 1.15f;
                ShowCircle(echo, extraZone, 1.55f);
            }
        }
    }

    void ShowCircle(SpriteRenderer area, Vector2 center, float r)
    {
        area.enabled = true;
        area.sprite = ring;
        area.transform.position = center;
        area.transform.rotation = Quaternion.identity;
        area.transform.localScale = Vector3.one * (r * 2f);
    }

    void Damage(Vector2 hero)
    {
        if (!Physics2D.Linecast(body.position, hero, walls)) player.TakeDamage(1);
    }

    void Recover()
    {
        state = Mode.Recover;
        until = Time.time + (!Major ? 1.08f : Mini ? 1.25f : PhaseTwo ? .88f : 1.32f);
    }
}
