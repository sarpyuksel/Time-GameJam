using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Oyuncu sprite'ını kare kare oynatır: durma, yürüme (hıza göre hızlanır), zıplama (yükselme / tepe / düşüş)
    /// ve iniş. Yalnızca görseldir; Controller'ın durumunu okur, ona yazmaz. Yön çevirme Player2DFeedback'te.
    /// </summary>
    public sealed class Player2DSpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Player2DController controller;
        [SerializeField] private SpriteRenderer target;

        [SerializeField] private Sprite[] idle;
        [SerializeField] private float idleFps = 2f;
        [SerializeField] private Sprite[] walk;
        [Tooltip("Tam hızda yürüme kare hızı; yavaşken orantılı düşer.")]
        [SerializeField] private float walkFps = 12f;
        [SerializeField] private float fullWalkSpeed = 7f;
        [SerializeField] private float walkThreshold = 0.4f;

        [Tooltip("Kalkış: zıplayınca sırayla bir kez oynar, sonra son karede kalır.")]
        [SerializeField] private Sprite[] rise;
        [SerializeField] private float riseFps = 14f;
        [SerializeField] private Sprite peak;
        [SerializeField] private Sprite fall;
        [Tooltip("Tepe sayılacak dikey hız aralığı (±).")]
        [SerializeField] private float peakBand = 3f;
        [SerializeField] private Sprite[] land;
        [SerializeField] private float landFps = 16f;

        private float clock;
        private float airborneSince = -1f;
        private float landedAt = -1f;
        private Sprite[] lastLoop;

        private void Awake()
        {
            if (controller == null) Debug.LogError($"{name}: Player2DController atanmamış", this);
            if (target == null) Debug.LogError($"{name}: SpriteRenderer atanmamış", this);
        }

        private void OnEnable()
        {
            if (controller == null) return;
            controller.Jumped += OnJumped;
            controller.Landed += OnLanded;
        }

        private void OnDisable()
        {
            if (controller == null) return;
            controller.Jumped -= OnJumped;
            controller.Landed -= OnLanded;
        }

        private void OnJumped() => airborneSince = Time.time;

        private void OnLanded()
        {
            airborneSince = -1f;
            landedAt = Time.time;
        }

        private void Update()
        {
            if (controller == null || target == null) return;
            Sprite next = controller.IsGrounded ? Grounded() : Airborne();
            if (next != null && target.sprite != next) target.sprite = next;
        }

        private Sprite Grounded()
        {
            airborneSince = -1f;
            float sinceLand = Time.time - landedAt;
            if (landedAt >= 0f && land != null && land.Length > 0 && sinceLand < land.Length / landFps)
                return land[Mathf.Min((int)(sinceLand * landFps), land.Length - 1)];

            float speed = Mathf.Abs(controller.Velocity.x);
            if (speed > walkThreshold && walk != null && walk.Length > 0)
                return Loop(walk, walkFps * Mathf.Clamp01(speed / fullWalkSpeed));
            return Loop(idle, idleFps);
        }

        private Sprite Airborne()
        {
            float vy = controller.Velocity.y;
            if (airborneSince < 0f) airborneSince = Time.time; // zıplamadan düşüş (kenardan yürüme)
            if (vy > peakBand && rise != null && rise.Length > 0)
                return rise[Mathf.Min((int)((Time.time - airborneSince) * riseFps), rise.Length - 1)];
            if (vy < -peakBand && fall != null) return fall;
            return peak;
        }

        private Sprite Loop(Sprite[] frames, float fps)
        {
            if (frames == null || frames.Length == 0) return null;
            if (frames != lastLoop) { lastLoop = frames; clock = 0f; }
            clock += Time.deltaTime * fps;
            return frames[(int)clock % frames.Length];
        }
    }
}
