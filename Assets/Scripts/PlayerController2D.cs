using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerController2D : MonoBehaviour
{
    public PlayerSilhouetteAnimator presentation;
    public LayerMask groundMask = ~0;
    public Vector3 respawnPosition;
    [Header("Movement")]
    public float maxSpeed = 5.2f;
    public float acceleration = 30f;
    public float deceleration = 38f;
    public float jumpVelocity = 10.2f;
    public float airControl = 0.72f;
    public float coyoteTime = 0.11f;
    public float jumpBuffer = 0.12f;
    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private float coyote;
    private float bufferedJump;
    private float wasVerticalVelocity;
    private float landingPulse;
    private bool grounded;
    private bool dead;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (dead)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) Respawn();
            return;
        }
        var keyboardJumpPressed = Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame);
        var gamepadJumpPressed = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
        var jumpPressed = keyboardJumpPressed || gamepadJumpPressed;
        var keyboardJumpHeld = Keyboard.current != null && (Keyboard.current.spaceKey.isPressed || Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed);
        var gamepadJumpHeld = Gamepad.current != null && Gamepad.current.buttonSouth.isPressed;
        var jumpHeld = keyboardJumpHeld || gamepadJumpHeld;
        if (jumpPressed) bufferedJump = jumpBuffer;
        else bufferedJump -= Time.deltaTime;
        if (grounded) coyote = coyoteTime;
        else coyote -= Time.deltaTime;
        if (jumpHeld == false && body.linearVelocity.y > 0.7f) body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * 0.92f);
        Animate();
        if (landingPulse > 0f) landingPulse -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (dead) return;
        var axis = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) axis -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) axis += 1f;
        }
        if (Gamepad.current != null)
        {
            var stick = Gamepad.current.leftStick.x.ReadValue();
            if (Mathf.Abs(stick) > 0.08f) axis = stick;
        }
        var target = axis * maxSpeed;
        var rate = Mathf.Abs(target) > 0.01f ? acceleration : deceleration;
        if (!grounded) rate *= airControl;
        var velocity = body.linearVelocity;
        velocity.x = Mathf.MoveTowards(velocity.x, target, rate * Time.fixedDeltaTime);
        if (bufferedJump > 0f && coyote > 0f)
        {
            velocity.y = jumpVelocity;
            bufferedJump = 0f;
            coyote = 0f;
            grounded = false;
        }
        body.linearVelocity = velocity;
        wasVerticalVelocity = velocity.y;
        var feet = Physics2D.BoxCast(bodyCollider.bounds.center, new Vector2(bodyCollider.bounds.size.x * 0.85f, 0.08f), 0f, Vector2.down, bodyCollider.bounds.extents.y + 0.06f, groundMask);
        var nextGrounded = feet.collider != null && body.linearVelocity.y <= 0.2f;
        if (nextGrounded && !grounded && wasVerticalVelocity < -5f) landingPulse = Mathf.Clamp01(Mathf.Abs(wasVerticalVelocity) / 12f);
        grounded = nextGrounded;
    }

    private void Animate()
    {
        if (presentation != null) presentation.SetState(grounded, landingPulse, false);
    }

    public void Kill()
    {
        if (dead) return;
        dead = true;
        if (presentation != null) presentation.SetState(grounded, landingPulse, true);
        body.linearVelocity = new Vector2(body.linearVelocity.x * 0.2f, 5.5f);
        body.gravityScale = 5.5f;
        transform.rotation = Quaternion.Euler(0, 0, -28f * Mathf.Sign(body.linearVelocity.x == 0 ? 1 : body.linearVelocity.x));
        Invoke(nameof(Respawn), 1.1f);
    }

    private void Respawn()
    {
        CancelInvoke();
        dead = false;
        body.gravityScale = 3.8f;
        body.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
        transform.position = respawnPosition;
        if (presentation != null) presentation.SetState(false, 0f, false);
    }
}
