using System;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Üç kasette ortak 2D oyuncu hareketi (B-01). Kasete özel kod içermez.
    /// Girdi Update'te okunur, fizik FixedUpdate'te uygulanır. Hız Rigidbody2D.linearVelocity ile atanır.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class Player2DController : MonoBehaviour
    {
        [SerializeField] private Player2DConfigSO config;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputLockSO inputLock;

        private const float InputDeadZone = 0.01f;
        private const float NeverTime = -999f;

        private Rigidbody2D body;
        private ContactFilter2D groundFilter;
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[4];

        private float baseGravityScale;
        private float jumpVelocity;

        private bool inputEnabled = true;
        private bool locked;
        private float moveInput;
        private bool jumpHeld;
        private float jumpBufferedUntil = NeverTime;
        private float lastGroundedTime = NeverTime;
        private bool wasGrounded;
        private bool jumpCutApplied;
        private Vector2 pendingImpulse;

        public bool IsGrounded { get; private set; }
        public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;
        public int Facing { get; private set; } = 1;

        public event Action Jumped;
        public event Action Landed;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();

            if (config == null) { Debug.LogError($"{name}: Player2DConfigSO atanmamış", this); enabled = false; return; }
            if (moveAction == null || jumpAction == null) { Debug.LogError($"{name}: move/jump InputActionReference atanmamış", this); enabled = false; return; }
            if (inputLock == null) { Debug.LogError($"{name}: InputLockSO atanmamış", this); enabled = false; return; }

            float worldGravity = Mathf.Abs(Physics2D.gravity.y);
            if (worldGravity <= 0f) { Debug.LogError($"{name}: Physics2D.gravity.y sıfır", this); enabled = false; return; }

            // g = 2h / t², v0 = g * t. Gravity scale, dünya yerçekiminden türetilir.
            float gravity = 2f * config.JumpHeight / (config.TimeToApex * config.TimeToApex);
            jumpVelocity = gravity * config.TimeToApex;
            baseGravityScale = gravity / worldGravity;

            body.bodyType = RigidbodyType2D.Dynamic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.freezeRotation = true;
            body.gravityScale = baseGravityScale;

            groundFilter = new ContactFilter2D
            {
                useTriggers = false,
                useLayerMask = true,
                layerMask = config.GroundMask
            };
        }

        private void OnEnable()
        {
            if (inputLock == null) return;
            inputLock.Changed += OnLockChanged;
            OnLockChanged(inputLock.IsLocked);
            moveAction.action.Enable();
            jumpAction.action.Enable();
        }

        private void OnDisable()
        {
            if (inputLock != null) inputLock.Changed -= OnLockChanged;
            if (moveAction != null) moveAction.action.Disable();
            if (jumpAction != null) jumpAction.action.Disable();
        }

        private void Update()
        {
            bool canInput = inputEnabled && !locked;

            moveInput = canInput ? moveAction.action.ReadValue<Vector2>().x : 0f;
            jumpHeld = canInput && jumpAction.action.IsPressed();

            if (canInput && jumpAction.action.WasPressedThisFrame())
                jumpBufferedUntil = Time.time + config.JumpBufferTime;

            if (Mathf.Abs(moveInput) > InputDeadZone)
                Facing = moveInput > 0f ? 1 : -1;
        }

        private void FixedUpdate()
        {
            UpdateGround();

            Vector2 velocity = body.linearVelocity;
            float dt = Time.fixedDeltaTime;

            // Yatay hareket: hızlanma / yavaşlama, havada AirControl çarpanı.
            bool hasInput = Mathf.Abs(moveInput) > InputDeadZone;
            float targetX = moveInput * config.MoveSpeed;
            float rate = (hasInput ? config.Acceleration : config.Deceleration) * (IsGrounded ? 1f : config.AirControl);
            velocity.x = Mathf.MoveTowards(velocity.x, targetX, rate * dt);

            // Zıplama: coyote time + jump buffer.
            bool canUseCoyote = Time.time - lastGroundedTime <= config.CoyoteTime;
            bool hasBufferedJump = Time.time <= jumpBufferedUntil;
            if (hasBufferedJump && canUseCoyote)
            {
                velocity.y = jumpVelocity;
                jumpBufferedUntil = NeverTime;
                lastGroundedTime = NeverTime;
                jumpCutApplied = false;
                Jumped?.Invoke();
            }

            // Tuş erken bırakılırsa yükselme hızı kısılır (kısa basış = alçak zıplama).
            if (!jumpHeld && velocity.y > 0f && !jumpCutApplied)
            {
                velocity.y *= config.JumpCutMultiplier;
                jumpCutApplied = true;
            }

            // Düşüş: daha hızlı düş, ama maksimum hızı aşma.
            body.gravityScale = velocity.y < 0f ? baseGravityScale * config.FallGravityMultiplier : baseGravityScale;
            velocity.y = Mathf.Max(velocity.y, -config.MaxFallSpeed);

            if (pendingImpulse != Vector2.zero)
            {
                velocity += pendingImpulse / body.mass;
                pendingImpulse = Vector2.zero;
            }

            body.linearVelocity = velocity;
        }

        /// <summary>Girdiyi dışarıdan kapatır/açar (InputLockSO'dan bağımsız, kasete özel durumlar için).</summary>
        public void SetInputEnabled(bool isEnabled)
        {
            inputEnabled = isEnabled;
            if (!isEnabled) moveInput = 0f;
        }

        /// <summary>Respawn / checkpoint. Hızı sıfırlar.</summary>
        public void Teleport(Vector2 worldPosition)
        {
            body.position = worldPosition;
            body.linearVelocity = Vector2.zero;
            pendingImpulse = Vector2.zero;
            jumpBufferedUntil = NeverTime;
        }

        /// <summary>Trambolin, itme. Bir sonraki fizik adımında uygulanır.</summary>
        public void AddImpulse(Vector2 impulse)
        {
            pendingImpulse += impulse;
        }

        private void UpdateGround()
        {
            int count = body.Cast(Vector2.down, groundFilter, groundHits, config.GroundCheckDistance);
            IsGrounded = count > 0;

            if (IsGrounded)
            {
                lastGroundedTime = Time.time;
                if (!wasGrounded) Landed?.Invoke();
            }
            wasGrounded = IsGrounded;
        }

        private void OnLockChanged(bool isLocked)
        {
            locked = isLocked;
            if (locked)
            {
                moveInput = 0f;
                jumpBufferedUntil = NeverTime;
            }
        }
    }
}
