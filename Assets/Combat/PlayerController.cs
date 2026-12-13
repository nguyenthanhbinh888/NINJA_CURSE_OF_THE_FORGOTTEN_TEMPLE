using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(PlayerCombat))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    public Vector2 Facing { get; private set; } = Vector2.down;
    Vector2 movement;
    Rigidbody2D body;
    Health health;
    PlayerCombat combat;
    ActorMotion motion;
    InputActionMap controls;
    InputAction move, attack;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        combat = GetComponent<PlayerCombat>();
        health = GetComponent<Health>();
        motion = GetComponent<ActorMotion>();
        controls = new InputActionMap("Ninja");
        move = controls.AddAction("Move", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        attack = controls.AddAction("Attack", InputActionType.Button, "<Keyboard>/space");
    }

    void OnEnable() => controls.Enable();
    void OnDisable() => controls.Disable();
    void OnDestroy() => controls?.Dispose();

    void Update()
    {
        if (!GameManager.Playing || health.IsDead)
        {
            movement = Vector2.zero;
            return;
        }
        movement = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        bool moving = movement.sqrMagnitude > .01f;
        if (moving && !combat.Swinging)
            Facing = Mathf.Abs(movement.y) >= Mathf.Abs(movement.x)
                ? Vector2.up * Mathf.Sign(movement.y) : Vector2.right * Mathf.Sign(movement.x);
        if (attack.IsPressed()) combat.TryAttack(Facing);
        if (!combat.Swinging) motion.Animate(moving ? "Walk" : "Idle", Facing);
    }

    void FixedUpdate()
    {
        if (health.IsDead) return;
        body.linearVelocity = GameManager.Playing
            ? movement * moveSpeed * (combat.Swinging ? .58f : 1f) : Vector2.zero;
    }
}
