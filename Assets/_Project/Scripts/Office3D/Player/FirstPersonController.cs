using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Office3D.Player
{
    /// <summary>CharacterController ile yürüme, fareyle bakma ve hafif head-bob. InputLock kilitliyken durur.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private FpsConfigSO config;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;
        [SerializeField] private InputLockSO inputLock;

        private CharacterController controller;
        private Vector3 pivotRestPosition;
        private float pitch;
        private float verticalVelocity;
        private float bobPhase;
        private float bobOffset;
        private bool inputEnabled = true;
        private bool locked;

        public Transform CameraPivot => cameraPivot;

        private bool CanControl => inputEnabled && !locked;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (config == null) Debug.LogError($"{name}: config atanmamış", this);
            if (cameraPivot == null) Debug.LogError($"{name}: cameraPivot atanmamış", this);
            if (moveAction == null) Debug.LogError($"{name}: moveAction atanmamış", this);
            if (lookAction == null) Debug.LogError($"{name}: lookAction atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (cameraPivot != null) pivotRestPosition = cameraPivot.localPosition;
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

        /// <summary>Ara sahneler (kasetçalara yakınlaşma, final) oyuncuyu kendi başına durdurmak için.</summary>
        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            ApplyCursor();
        }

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
            if (config == null || cameraPivot == null) return;

            if (CanControl) Look(lookAction.action.ReadValue<Vector2>());

            Vector2 input = CanControl ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            Vector3 horizontal = (transform.right * input.x + transform.forward * input.y);
            horizontal = Vector3.ClampMagnitude(horizontal, 1f) * config.WalkSpeed;

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = config.GroundStickVelocity;
            verticalVelocity += config.Gravity * Time.deltaTime;

            controller.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
            HeadBob(horizontal.sqrMagnitude > 0.01f && controller.isGrounded);
        }

        private void Look(Vector2 delta)
        {
            delta *= config.LookSensitivity;
            transform.Rotate(0f, delta.x, 0f, Space.Self);
            pitch = Mathf.Clamp(pitch - delta.y, -config.PitchClamp, config.PitchClamp);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void HeadBob(bool walking)
        {
            if (walking)
            {
                bobPhase += Time.deltaTime * config.BobFrequency;
                bobOffset = Mathf.Sin(bobPhase) * config.BobAmplitude;
            }
            else
            {
                bobPhase = 0f;
                bobOffset = Mathf.Lerp(bobOffset, 0f, Time.deltaTime * config.BobReturnSpeed);
            }
            cameraPivot.localPosition = pivotRestPosition + Vector3.up * bobOffset;
        }
    }
}
