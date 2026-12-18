using System.Collections.Generic;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 top atıcısı (oyuncu prefab'ında, B-04).
    /// Fare: imlece doğru sabit hız. Klavye (J): baktığı yöne 45°. Sahnede en fazla maxBalls top; fazlası en eskiyi yok eder.
    /// Yerde duran donmamış topa yürüyünce top geri alınır (Freezable2D↔Player2D çarpışması kapalı olduğu için sorguyla).
    /// </summary>
    public sealed class BallThrower : MonoBehaviour, IRoomResettable
    {
        [SerializeField] private Ball ballPrefab;
        [FormerlySerializedAs("spawnPoint")]
        [SerializeField] private Transform throwOrigin;
        [SerializeField] private InputActionReference throwAction;
        [Tooltip("Controls_2D_UI → Player2D/Aim (Value, Vector2, <Pointer>/position).")]
        [SerializeField] private InputActionReference aimAction;
        [SerializeField] private Camera aimCamera;
        [FormerlySerializedAs("controller")]
        [SerializeField] private Player2DController player;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private float throwSpeed = 14f;
        [Tooltip("Klavyeyle atış açısı (derece, yataydan yukarı).")]
        [SerializeField] private float keyboardAngle = 45f;
        [SerializeField] private int maxBalls = 2;
        [SerializeField] private float pickupRadius = 0.8f;
        [Tooltip("Toplanabilir topların layer'ı (Freezable2D).")]
        [SerializeField] private LayerMask pickupMask;
        [SerializeField] private AudioCueSO throwSfx;
        [SerializeField] private AudioCueSO pickupSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private readonly List<Ball> balls = new List<Ball>();
        private readonly List<Collider2D> pickupHits = new List<Collider2D>();
        private ContactFilter2D pickupFilter;

        /// <summary>En son atılan ve hâlâ sahnede olan top (yoksa null).</summary>
        public Ball LastThrown { get { Prune(); return balls.Count > 0 ? balls[balls.Count - 1] : null; } }

        /// <summary>Sahnedeki toplar, eskiden yeniye.</summary>
        public IReadOnlyList<Ball> Balls { get { Prune(); return balls; } }

        private void Awake()
        {
            if (ballPrefab == null || throwOrigin == null || player == null)
                Debug.LogError($"{name}: ballPrefab / throwOrigin / player atanmamış", this);
            if (throwAction == null || aimAction == null || aimCamera == null)
                Debug.LogError($"{name}: throwAction / aimAction / aimCamera atanmamış", this);
            if (inputLock == null || playSfx == null) Debug.LogError($"{name}: InputLockSO / EVT_PlaySfx atanmamış", this);

            pickupFilter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = pickupMask };
        }

        private void OnEnable()
        {
            if (throwAction != null)
            {
                throwAction.action.performed += HandleThrow;
                throwAction.action.Enable();
            }
            if (aimAction != null) aimAction.action.Enable();
        }

        private void OnDisable()
        {
            if (throwAction != null) throwAction.action.performed -= HandleThrow;
        }

        private void FixedUpdate()
        {
            if (balls.Count == 0) return;

            pickupHits.Clear();
            Physics2D.OverlapCircle(transform.position, pickupRadius, pickupFilter, pickupHits);
            for (int i = 0; i < pickupHits.Count; i++)
            {
                Rigidbody2D rb = pickupHits[i].attachedRigidbody;
                if (rb == null || !rb.TryGetComponent(out Ball ball)) continue;
                if (!ball.CanBePickedUp || !balls.Contains(ball)) continue;

                balls.Remove(ball);
                ball.Despawn();
                Play(pickupSfx);
            }
        }

        /// <summary>Tüm topları yok eder (oda reset'i, ölüm).</summary>
        public void ClearAll()
        {
            for (int i = 0; i < balls.Count; i++)
                if (balls[i] != null) balls[i].Despawn();
            balls.Clear();
        }

        public void ResetRoom() => ClearAll();

        private void HandleThrow(InputAction.CallbackContext context)
        {
            if (ballPrefab == null || throwOrigin == null || player == null) return;
            if (inputLock != null && inputLock.IsLocked) return;

            Prune();
            while (balls.Count >= Mathf.Max(1, maxBalls))
            {
                balls[0].Despawn(); // en eski top
                balls.RemoveAt(0);
            }

            Vector2 direction = context.control != null && context.control.device is Mouse
                ? MouseDirection()
                : KeyboardDirection();

            Ball ball = Instantiate(ballPrefab, throwOrigin.position, Quaternion.identity);
            ball.Launch(direction * throwSpeed);
            balls.Add(ball);
            Play(throwSfx);
        }

        private Vector2 MouseDirection()
        {
            if (aimCamera == null || aimAction == null) return KeyboardDirection();

            Vector2 screen = aimAction.action.ReadValue<Vector2>();
            Vector3 world = aimCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -aimCamera.transform.position.z));
            Vector2 dir = (Vector2)world - (Vector2)throwOrigin.position;
            return dir.sqrMagnitude > 0.0001f ? dir.normalized : KeyboardDirection();
        }

        private Vector2 KeyboardDirection()
        {
            float rad = keyboardAngle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad) * player.Facing, Mathf.Sin(rad)).normalized;
        }

        private void Prune() => balls.RemoveAll(b => b == null);

        private void Play(AudioCueSO cue)
        {
            if (cue != null && playSfx != null) playSfx.Raise(cue);
        }
    }
}
