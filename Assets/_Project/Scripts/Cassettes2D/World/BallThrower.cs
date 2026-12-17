using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 topu (B-04). Girdi basılınca topu oyuncunun baktığı yöne doğru atar.
    /// Aynı anda yalnızca tek aktif top olur; yeni atış öncekini yok eder.
    /// </summary>
    public sealed class BallThrower : MonoBehaviour
    {
        [SerializeField] private InputActionReference throwAction;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private Player2DController controller;
        [SerializeField] private Rigidbody2D ballPrefab;
        [SerializeField] private Transform spawnPoint;

        [Tooltip("Atış hızı (birim/sn).")]
        [SerializeField] private float throwSpeed = 12f;

        [Tooltip("Yatayla yapılan atış açısı (derece, yukarı pozitif).")]
        [SerializeField] private float throwAngleDegrees = 45f;

        private Rigidbody2D activeBall;

        private void Awake()
        {
            if (throwAction == null) Debug.LogError($"{name}: throw InputActionReference atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: InputLockSO atanmamış", this);
            if (controller == null) Debug.LogError($"{name}: Player2DController atanmamış", this);
            if (ballPrefab == null) Debug.LogError($"{name}: ballPrefab atanmamış", this);
            if (spawnPoint == null) Debug.LogError($"{name}: spawnPoint atanmamış", this);
        }

        private void OnEnable()
        {
            if (throwAction == null) return;
            throwAction.action.performed += HandleThrow;
            throwAction.action.Enable();
        }

        private void OnDisable()
        {
            if (throwAction == null) return;
            throwAction.action.performed -= HandleThrow;
        }

        private void HandleThrow(InputAction.CallbackContext context)
        {
            if (inputLock == null || controller == null || ballPrefab == null || spawnPoint == null) return;
            if (inputLock.IsLocked) return;

            if (activeBall != null) Destroy(activeBall.gameObject);

            activeBall = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);

            float radians = throwAngleDegrees * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians) * controller.Facing, Mathf.Sin(radians)).normalized;
            activeBall.linearVelocity = direction * throwSpeed;
        }
    }
}
