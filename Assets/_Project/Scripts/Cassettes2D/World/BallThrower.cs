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
    /// Space ya da sol tık BASILI TUT → yay görünür (ThrowAim: imleç yön, uzaklık güç); BIRAK → atar. aim yoksa baktığı yöne 45°.
    /// Sahnede en fazla maxBalls top; fazlası en eskiyi yok eder. Yerdeki donmamış topa yürüyünce geri alınır.
    /// </summary>
    public sealed class BallThrower : MonoBehaviour, IRoomResettable
    {
        [SerializeField] private Ball ballPrefab;
        [FormerlySerializedAs("spawnPoint")]
        [SerializeField] private Transform throwOrigin;
        [SerializeField] private InputActionReference throwAction;
        [Tooltip("Fareyle nişan + yay önizlemesi.")]
        [SerializeField] private ThrowAim aim;
        [FormerlySerializedAs("controller")]
        [SerializeField] private Player2DController player;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private float keyboardSpeed = 15f;
        [Tooltip("Klavyeyle atış açısı (derece, yataydan yukarı).")]
        [SerializeField] private float keyboardAngle = 45f;
        [SerializeField] private int maxBalls = 3;
        [SerializeField] private float pickupRadius = 0.8f;
        [Tooltip("Çözülen topun oyuncuya geri uçma hızı.")]
        [SerializeField] private float returnSpeed = 18f;
        [Tooltip("Toplanabilir topların layer'ı (Freezable2D).")]
        [SerializeField] private LayerMask pickupMask;
        [SerializeField] private AudioCueSO throwSfx;
        [SerializeField] private AudioCueSO pickupSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private readonly List<Ball> balls = new List<Ball>();
        private readonly List<Collider2D> pickupHits = new List<Collider2D>();
        private ContactFilter2D pickupFilter;
        private float ballGravityScale = 1f;
        private bool aiming;

        /// <summary>En son atılan ve hâlâ sahnede olan top (yoksa null). Balls: eskiden yeniye.</summary>
        public Ball LastThrown { get { Prune(); return balls.Count > 0 ? balls[balls.Count - 1] : null; } }

        public IReadOnlyList<Ball> Balls { get { Prune(); return balls; } }

        private bool CanThrow => ballPrefab != null && throwOrigin != null && player != null && (inputLock == null || !inputLock.IsLocked);

        private void Awake()
        {
            if (ballPrefab == null || throwOrigin == null || player == null) Debug.LogError($"{name}: ballPrefab / throwOrigin / player atanmamış", this);
            if (throwAction == null || aim == null) Debug.LogError($"{name}: throwAction / aim atanmamış", this);
            if (inputLock == null || playSfx == null) Debug.LogError($"{name}: InputLockSO / EVT_PlaySfx atanmamış", this);
            if (ballPrefab != null && ballPrefab.TryGetComponent(out Rigidbody2D rb)) ballGravityScale = rb.gravityScale;
            pickupFilter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = pickupMask };
        }

        private void OnEnable()
        {
            if (throwAction == null) return;
            throwAction.action.performed += OnThrowPressed;
            throwAction.action.canceled += OnThrowReleased;
            throwAction.action.Enable();
        }

        private void OnDisable()
        {
            if (throwAction != null) { throwAction.action.performed -= OnThrowPressed; throwAction.action.canceled -= OnThrowReleased; }
            StopAiming();
        }

        private void Update()
        {
            if (!aiming) return;
            if (!CanThrow) { StopAiming(); return; } // ölüm / diyalog nişanı iptal eder
            if (aim != null) aim.ShowPreview(ballGravityScale);
        }

        private void FixedUpdate()
        {
            if (balls.Count == 0) return;
            pickupHits.Clear();
            Physics2D.OverlapCircle(transform.position, pickupRadius, pickupFilter, pickupHits);
            for (int i = 0; i < pickupHits.Count; i++)
            {
                Rigidbody2D rb = pickupHits[i].attachedRigidbody;
                if (rb != null && rb.TryGetComponent(out Ball ball) && ball.CanBePickedUp) Collect(ball);
            }
        }

        /// <summary>Topu oyuncuya geri uçurur; varınca toplanır ve yeniden atılabilir.</summary>
        public void Recall(Ball ball) { if (ball != null && balls.Contains(ball)) ball.ReturnTo(transform, returnSpeed, Collect); }

        public void ClearAll()
        {
            for (int i = 0; i < balls.Count; i++) if (balls[i] != null) balls[i].Despawn();
            balls.Clear();
        }

        public void ResetRoom() => ClearAll();

        private void OnThrowPressed(InputAction.CallbackContext context)
        {
            if (!CanThrow) return;
            if (aim != null) aiming = true; // bırakınca atar (Space de fare de imlece nişan alır)
            else Throw(KeyboardVelocity());
        }

        private void OnThrowReleased(InputAction.CallbackContext context)
        {
            if (!aiming) return;
            StopAiming();
            if (CanThrow) Throw(aim.TryGetVelocity(out Vector2 v) ? v : KeyboardVelocity());
        }

        private void StopAiming()
        {
            aiming = false;
            if (aim != null) aim.HidePreview();
        }

        private void Throw(Vector2 velocity)
        {
            Prune();
            while (balls.Count >= Mathf.Max(1, maxBalls)) { balls[0].Despawn(); balls.RemoveAt(0); } // en eski top
            Ball ball = Instantiate(ballPrefab, throwOrigin.position, Quaternion.identity);
            ball.Launch(velocity);
            balls.Add(ball);
            Play(throwSfx);
        }

        private Vector2 KeyboardVelocity()
        {
            float rad = keyboardAngle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad) * player.Facing, Mathf.Sin(rad)) * keyboardSpeed;
        }

        private void Collect(Ball ball) { if (balls.Remove(ball)) { ball.Despawn(); Play(pickupSfx); } }

        private void Prune() => balls.RemoveAll(b => b == null);

        private void Play(AudioCueSO cue) { if (cue != null && playSfx != null) playSfx.Raise(cue); }
    }
}
