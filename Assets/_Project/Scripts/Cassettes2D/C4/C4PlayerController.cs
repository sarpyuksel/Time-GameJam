using System;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// K4 oyuncusu: CharacterController ile birinci şahıs yürüme, bahçe sınırı. InputLock kilitliyken durur.
    /// FixedUpdate'te hareket eder; C4ShadowRecorder aynı adımın sonunda konumu okur.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(CharacterController))]
    public sealed class C4PlayerController : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float gravity = -25f;
        [SerializeField] private float gardenSize = 16f;
        [SerializeField] private float boundsPadding = 0.15f;
        [Tooltip("Mouse delta (piksel) başına derece.")]
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private float maxPitch = 80f;

        private CharacterController controller;
        private float verticalVelocity;
        private float yaw;
        private float pitch;
        private bool locked;

        public bool IsCaught { get; private set; }

        /// <summary>Oyuncu bir gölgeye değdi (bir kez tetiklenir).</summary>
        public event Action Caught;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (moveAction == null) Debug.LogError($"{name}: moveAction atanmamış", this);
            if (lookAction == null) Debug.LogError($"{name}: lookAction atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (cameraPivot == null) Debug.LogError($"{name}: cameraPivot atanmamış", this);
            yaw = transform.eulerAngles.y;
        }

        private void OnEnable()
        {
            moveAction?.action.Enable();
            lookAction?.action.Enable();
            if (inputLock != null)
            {
                inputLock.Changed += OnLockChanged;
                locked = inputLock.IsLocked;
            }
            ApplyCursor();
        }

        private void OnDisable()
        {
            if (inputLock != null) inputLock.Changed -= OnLockChanged;
            moveAction?.action.Disable();
            lookAction?.action.Disable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private bool CanControl => !locked && !IsCaught;

        private void OnLockChanged(bool isLocked)
        {
            locked = isLocked;
            ApplyCursor();
        }

        private void ApplyCursor()
        {
            Cursor.lockState = CanControl ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !CanControl;
        }

        private void Update()
        {
            if (!CanControl || lookAction == null) return;

            Vector2 look = lookAction.action.ReadValue<Vector2>();
            yaw += look.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -maxPitch, maxPitch);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void FixedUpdate()
        {
            if (!controller.enabled) return;

            Vector3 input = Vector3.zero;
            if (CanControl && moveAction != null)
            {
                Vector2 move = moveAction.action.ReadValue<Vector2>();
                input = transform.right * move.x + transform.forward * move.y;
                input.y = 0f;
                if (input.sqrMagnitude > 1f) input.Normalize();
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            else verticalVelocity += gravity * Time.fixedDeltaTime;

            Vector3 velocity = input * moveSpeed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.fixedDeltaTime);
            ClampToGarden();
        }

        private void ClampToGarden()
        {
            float limit = Mathf.Max(0.5f, gardenSize * 0.5f - controller.radius - boundsPadding);
            Vector3 clamped = transform.position;
            clamped.x = Mathf.Clamp(clamped.x, -limit, limit);
            clamped.z = Mathf.Clamp(clamped.z, -limit, limit);
            if ((clamped - transform.position).sqrMagnitude < 0.0000001f) return;

            // CharacterController açıkken transform.position yazması yok sayılır.
            controller.enabled = false;
            transform.position = clamped;
            controller.enabled = true;
        }

        /// <summary>Gölge değdi: hareket durur, Caught bir kez tetiklenir. C4Session yeniden başlatır.</summary>
        public void Catch()
        {
            if (IsCaught) return;
            IsCaught = true;
            ApplyCursor();
            Caught?.Invoke();
        }

        /// <summary>Yeniden başlatma: konum ve bakış sıfırlanır, yakalanma bayrağı kalkar.</summary>
        public void ResetTo(Vector3 position, float newYaw)
        {
            controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, newYaw, 0f));
            controller.enabled = true;
            yaw = newYaw;
            pitch = 0f;
            verticalVelocity = 0f;
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.identity;
            IsCaught = false;
            ApplyCursor();
        }
    }
}
