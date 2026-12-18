// GEÇİCİ TEST BİLEŞENİ: B-01 oyuncu prefab'ı gelince silinecek.
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Yalnız Editor / Development build test hareketi (A/D, Space, Q).
    /// Controls_2D_UI'a dokunmadan kodla InputAction oluşturur.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class C3DebugMover : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float jumpSpeed = 13.2f;
        [SerializeField] private float gravityScale = 3f;
        [SerializeField] private float groundNormalThreshold = 0.5f;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private EraShiftAbility eraShift;
        [SerializeField] private Transform debugCamera;
        [SerializeField] private float cameraOffsetY = 2f;

#if UNITY_EDITOR || DEBUG
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private Rigidbody2D body;
        private InputAction moveLeft;
        private InputAction moveRight;
        private InputAction jumpAction;
        private InputAction shiftAction;
        private bool jumpQueued;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
            body.gravityScale = gravityScale;

            moveLeft = new InputAction("C3DebugLeft", InputActionType.Button, "<Keyboard>/a");
            moveLeft.AddBinding("<Keyboard>/leftArrow");
            moveRight = new InputAction("C3DebugRight", InputActionType.Button, "<Keyboard>/d");
            moveRight.AddBinding("<Keyboard>/rightArrow");
            jumpAction = new InputAction("C3DebugJump", InputActionType.Button, "<Keyboard>/space");
            jumpAction.AddBinding("<Keyboard>/w");
            shiftAction = new InputAction("C3DebugShift", InputActionType.Button, "<Keyboard>/q");
        }

        private void OnEnable()
        {
            moveLeft.Enable();
            moveRight.Enable();
            jumpAction.Enable();
            shiftAction.Enable();
            jumpAction.performed += OnJumpPerformed;
            shiftAction.performed += OnShiftPerformed;
        }

        private void OnDisable()
        {
            jumpAction.performed -= OnJumpPerformed;
            shiftAction.performed -= OnShiftPerformed;
            moveLeft.Disable();
            moveRight.Disable();
            jumpAction.Disable();
            shiftAction.Disable();
        }

        private void OnDestroy()
        {
            moveLeft?.Dispose();
            moveRight?.Dispose();
            jumpAction?.Dispose();
            shiftAction?.Dispose();
        }

        private void FixedUpdate()
        {
            if (inputLock != null && inputLock.IsLocked)
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                jumpQueued = false;
                return;
            }

            float dir = (moveRight.IsPressed() ? 1f : 0f) - (moveLeft.IsPressed() ? 1f : 0f);
            Vector2 vel = body.linearVelocity;
            vel.x = dir * moveSpeed;

            if (jumpQueued && IsGrounded()) vel.y = jumpSpeed;
            jumpQueued = false;

            body.linearVelocity = vel;
        }

        private void LateUpdate()
        {
            if (debugCamera == null) return;
            Vector3 p = transform.position;
            debugCamera.position = new Vector3(p.x, p.y + cameraOffsetY, debugCamera.position.z);
        }

        private void OnJumpPerformed(InputAction.CallbackContext _) => jumpQueued = true;

        private void OnShiftPerformed(InputAction.CallbackContext _)
        {
            if (eraShift != null && !eraShift.HasActionBinding) eraShift.TryShift();
        }

        private bool IsGrounded()
        {
            int count = body.GetContacts(contacts);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].normal.y >= groundNormalThreshold) return true;
            }
            return false;
        }
#endif
    }
}
