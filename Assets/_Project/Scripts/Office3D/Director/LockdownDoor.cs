using System.Collections;
using DG.Tweening;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Odanın koridora açılan çift kanatlı kapısı. [closeFrom, openFrom) aralığında kapalıdır (openFrom = None → hiç açılmaz).
    /// Kapanma anı gelince oyuncu odanın içine (insideDirection yönünde en az insideMargin) girene kadar bekler,
    /// sonra kanatlar çarparak kapanır; böylece kayıttan devamda asansörde doğan oyuncu dışarıda kalmaz.
    /// </summary>
    public sealed class LockdownDoor : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StoryBeat closeFrom = StoryBeat.A2_C1_Ready;
        [SerializeField] private StoryBeat openFrom = StoryBeat.None;
        [SerializeField] private Transform[] leaves;
        [SerializeField] private float[] openYaw;
        [SerializeField] private Transform player;
        [SerializeField] private Vector3 insideDirection = Vector3.forward;
        [SerializeField] private float insideMargin = 1.2f;
        [SerializeField] private float slamDuration = 0.35f;
        [SerializeField] private float openDuration = 1.5f;
        [SerializeField] private AudioSource slamSource;

        private Quaternion[] closedRotations;
        private bool? closed;
        private Coroutine waiting;

        public bool IsClosed => closed == true;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (leaves == null || openYaw == null || leaves.Length != openYaw.Length) Debug.LogError($"{name}: leaves / openYaw eşleşmiyor", this);
            leaves ??= new Transform[0];
            closedRotations = new Quaternion[leaves.Length];
            for (int i = 0; i < leaves.Length; i++) if (leaves[i] != null) closedRotations[i] = leaves[i].localRotation;
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            if (timeline != null) Apply(timeline.CurrentBeat, true);
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            waiting = null;
        }

        private void OnBeatChanged(StoryBeat beat) => Apply(beat, false);

        private void Apply(StoryBeat beat, bool instant)
        {
            bool shouldClose = beat >= closeFrom && (openFrom == StoryBeat.None || beat < openFrom);
            if (closed == shouldClose && waiting == null) return;
            if (waiting != null) StopCoroutine(waiting);
            waiting = null;

            if (!shouldClose)
            {
                closed = false;
                Swing(true, instant ? 0f : openDuration, Ease.InOutSine);
                return;
            }
            if (closed == null) Swing(true, 0f, Ease.Linear); // kapanmadan önce açık başlar
            waiting = StartCoroutine(SlamWhenInside());
        }

        private IEnumerator SlamWhenInside()
        {
            while (!PlayerInside()) yield return null;
            waiting = null;
            closed = true;
            Swing(false, slamDuration, Ease.InQuad);
            if (slamSource != null) slamSource.PlayDelayed(slamDuration * 0.8f);
        }

        private bool PlayerInside()
        {
            if (player == null) return true;
            return Vector3.Dot(player.position - transform.position, insideDirection.normalized) > insideMargin;
        }

        private void Swing(bool open, float duration, Ease ease)
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                Transform leaf = leaves[i];
                if (leaf == null) continue;
                Quaternion target = open ? closedRotations[i] * Quaternion.Euler(0f, openYaw[i], 0f) : closedRotations[i];
                leaf.DOKill();
                if (duration <= 0f) leaf.localRotation = target;
                else leaf.DOLocalRotateQuaternion(target, duration).SetEase(ease).SetLink(leaf.gameObject);
            }
        }
    }
}
