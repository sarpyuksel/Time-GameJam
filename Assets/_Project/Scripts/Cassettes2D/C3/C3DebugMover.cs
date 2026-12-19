// GEÇİCİ TEST BİLEŞENİ: B-01 oyuncu prefab'ı gelince silinecek.
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Yalnız Editor / Development build test hareketi (A/D, Space, Q, E/LMB + S kazma).
    /// Controls_2D_UI'a dokunmadan kodla InputAction oluşturur.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class C3DebugMover : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float jumpSpeed = 13.8f;
        [SerializeField] private float gravityScale = 3f;
        [SerializeField] private float groundNormalThreshold = 0.5f;
        [SerializeField] private float jumpBufferSeconds = 0.12f;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private EraShiftAbility eraShift;
        [SerializeField] private PickaxeTool pickaxe;
        [SerializeField] private Transform facingVisual;
        [SerializeField] private Transform debugCamera;
        [SerializeField] private float cameraOffsetY = 2f;

        private Rigidbody2D body;
        private Vector3 respawnPosition;

#if UNITY_EDITOR || DEBUG
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private InputAction moveLeft, moveRight, downAction, jumpAction, shiftAction, digAction;
        private float jumpBufferUntil;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic; body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate; body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep; body.gravityScale = gravityScale;
            respawnPosition = transform.position;

            BoxCollider2D col = GetComponent<BoxCollider2D>();
            if (col != null && col.sharedMaterial == null)
                col.sharedMaterial = new PhysicsMaterial2D("C3PlayerSlip") { friction = 0f, bounciness = 0f };

            moveLeft = new InputAction("C3DebugLeft", InputActionType.Button, "<Keyboard>/a"); moveLeft.AddBinding("<Keyboard>/leftArrow");
            moveRight = new InputAction("C3DebugRight", InputActionType.Button, "<Keyboard>/d"); moveRight.AddBinding("<Keyboard>/rightArrow");
            downAction = new InputAction("C3DebugDown", InputActionType.Button, "<Keyboard>/s"); downAction.AddBinding("<Keyboard>/downArrow");
            jumpAction = new InputAction("C3DebugJump", InputActionType.Button, "<Keyboard>/space"); jumpAction.AddBinding("<Keyboard>/w");
            shiftAction = new InputAction("C3DebugShift", InputActionType.Button, "<Keyboard>/q");
            digAction = new InputAction("C3DebugDig", InputActionType.Button, "<Keyboard>/e"); digAction.AddBinding("<Mouse>/leftButton");
        }

        private void OnEnable()
        {
            moveLeft.Enable(); moveRight.Enable(); downAction.Enable();
            jumpAction.Enable(); shiftAction.Enable(); digAction.Enable();
            jumpAction.performed += OnJumpPerformed;
            shiftAction.performed += OnShiftPerformed;
            digAction.performed += OnDigPerformed;
        }

        private void OnDisable()
        {
            jumpAction.performed -= OnJumpPerformed;
            shiftAction.performed -= OnShiftPerformed;
            digAction.performed -= OnDigPerformed;
            moveLeft.Disable(); moveRight.Disable(); downAction.Disable();
            jumpAction.Disable(); shiftAction.Disable(); digAction.Disable();
        }

        private void OnDestroy()
        {
            moveLeft?.Dispose(); moveRight?.Dispose(); downAction?.Dispose();
            jumpAction?.Dispose(); shiftAction?.Dispose(); digAction?.Dispose();
        }

        private void FixedUpdate()
        {
            if (inputLock != null && inputLock.IsLocked)
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                jumpBufferUntil = 0f;
                return;
            }

            float dir = (moveRight.IsPressed() ? 1f : 0f) - (moveLeft.IsPressed() ? 1f : 0f);
            if (Mathf.Abs(dir) > 0.01f && facingVisual != null)
            {
                Vector3 s = facingVisual.localScale;
                s.x = Mathf.Abs(s.x) * (dir > 0f ? 1f : -1f);
                facingVisual.localScale = s;
            }

            Vector2 vel = body.linearVelocity;
            vel.x = dir * moveSpeed;
            if (Time.time <= jumpBufferUntil && IsGrounded())
            {
                vel.y = jumpSpeed;
                jumpBufferUntil = 0f;
            }
            body.linearVelocity = vel;
        }

        private void LateUpdate()
        {
            if (debugCamera == null) return;
            Vector3 p = transform.position;
            debugCamera.position = new Vector3(p.x, p.y + cameraOffsetY, debugCamera.position.z);
        }

        private void OnJumpPerformed(InputAction.CallbackContext _) => jumpBufferUntil = Time.time + jumpBufferSeconds;

        private void OnShiftPerformed(InputAction.CallbackContext _)
        {
            if (eraShift != null && !eraShift.HasActionBinding) eraShift.TryShift();
        }

        private void OnDigPerformed(InputAction.CallbackContext _)
        {
            if (pickaxe != null && !pickaxe.HasActionBinding) pickaxe.TryDig(downAction.IsPressed());
        }

        private bool IsGrounded()
        {
            int count = body.GetContacts(contacts);
            for (int i = 0; i < count; i++)
                if (contacts[i].normal.y >= groundNormalThreshold) return true;
            return false;
        }
#endif

        public void SetRespawn(Vector3 position) => respawnPosition = position;

        public void Respawn()
        {
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                body.position = respawnPosition;
            }
            transform.position = respawnPosition;
        }
    }
}
