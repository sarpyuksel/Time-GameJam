using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>Asansör kapıları. Sahnede KAPALI durur; Open() iki kanadı yerel X'te openDistance kadar kaydırır,
    /// Close() hızla (closeDuration) geri çarpar (S-07 kilitlenme).</summary>
    public sealed class ElevatorDoors : MonoBehaviour
    {
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;
        [SerializeField] private float openDistance = 0.6f;
        [SerializeField] private float openDuration = 1.2f;
        [SerializeField] private float closeDuration = 0.25f;
        [SerializeField] private Ease ease = Ease.InOutSine;

        private Vector3 leftClosed;
        private Vector3 rightClosed;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (leftDoor == null) Debug.LogError($"{name}: leftDoor atanmamış", this);
            if (rightDoor == null) Debug.LogError($"{name}: rightDoor atanmamış", this);
            if (leftDoor != null) leftClosed = leftDoor.localPosition;
            if (rightDoor != null) rightClosed = rightDoor.localPosition;
        }

        public void Open(bool instant)
        {
            if (IsOpen) return;
            IsOpen = true;
            Slide(leftDoor, leftClosed + Vector3.left * openDistance, instant, openDuration, ease);
            Slide(rightDoor, rightClosed + Vector3.right * openDistance, instant, openDuration, ease);
        }

        /// <summary>Hızlı "çarpma" kapanışı (closeDuration).</summary>
        public void Close(bool instant) => Close(instant, closeDuration, Ease.InQuad);

        /// <summary>Normal asansör kapanışı (openDuration, açılışla aynı yumuşaklık): Murat binince.</summary>
        public void CloseGently() => Close(false, openDuration, ease);

        private void Close(bool instant, float seconds, Ease curve)
        {
            if (!IsOpen) return;
            IsOpen = false;
            Slide(leftDoor, leftClosed, instant, seconds, curve);
            Slide(rightDoor, rightClosed, instant, seconds, curve);
        }

        private static void Slide(Transform door, Vector3 target, bool instant, float duration, Ease curve)
        {
            if (door == null) return;
            door.DOKill();
            if (instant) door.localPosition = target;
            else door.DOLocalMove(target, duration).SetEase(curve).SetLink(door.gameObject);
        }
    }
}
