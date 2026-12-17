using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>Asansör kapıları. Sahnede KAPALI durur; Open() iki kanadı yerel X'te openDistance kadar kaydırır.</summary>
    public sealed class ElevatorDoors : MonoBehaviour
    {
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;
        [SerializeField] private float openDistance = 0.6f;
        [SerializeField] private float openDuration = 1.2f;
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
            Slide(leftDoor, leftClosed + Vector3.left * openDistance, instant);
            Slide(rightDoor, rightClosed + Vector3.right * openDistance, instant);
        }

        private void Slide(Transform door, Vector3 target, bool instant)
        {
            if (door == null) return;
            door.DOKill();
            if (instant) door.localPosition = target;
            else door.DOLocalMove(target, openDuration).SetEase(ease).SetLink(door.gameObject);
        }
    }
}
