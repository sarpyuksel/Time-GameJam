using System.Collections;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// İş arkadaşı (Murat) konuşma bitince (A1_Chores) yürüyüp asansöre biner, içeride dönüp yüzünü koridora çevirir,
    /// asansör kapıları kapanır ve kaybolur. Oyuncu asansörün içindeyse kapı onu dışarı çıkana kadar bekler.
    /// İdempotent: sahne A1_Chores ya da sonrasında açılırsa Murat hiç görünmez, kapılar kapalıdır.
    /// Bu bileşen Coworker kökündedir; görseller hideOnExit'teki çocuklardır (kök kapanmaz, coroutine yaşar).
    /// </summary>
    public sealed class CoworkerExit : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private ElevatorDoors elevatorDoors;
        [SerializeField] private Transform[] path;
        [SerializeField] private Transform faceTarget;
        [SerializeField] private GameObject[] hideOnExit;
        [SerializeField] private Transform player;
        [SerializeField] private Transform doorLine;
        [SerializeField] private float playerClearance = 0.6f;
        [SerializeField] private AudioSource dingSound;
        [SerializeField] private float startDelay = 0.6f;
        [SerializeField] private float walkSpeed = 1.3f;
        [SerializeField] private float turnSpeed = 360f;
        [SerializeField] private float bobHeight = 0.04f;
        [SerializeField] private float bobFrequency = 3.6f;
        [SerializeField] private float holdBeforeClose = 0.8f;
        [SerializeField] private float closeSeconds = 1.3f;

        private Coroutine routine;
        private bool gone;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (elevatorDoors == null) Debug.LogError($"{name}: elevatorDoors atanmamış", this);
            if (path == null || path.Length == 0) Debug.LogError($"{name}: path boş", this);
            if (hideOnExit == null || hideOnExit.Length == 0) Debug.LogError($"{name}: hideOnExit boş", this);
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (doorLine == null) Debug.LogError($"{name}: doorLine atanmamış", this);
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            if (timeline != null && timeline.CurrentBeat >= StoryBeat.A1_Chores) Vanish();
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            if (routine != null) StopCoroutine(routine);
            routine = null;
        }

        private void OnBeatChanged(StoryBeat beat)
        {
            if (gone || routine != null) return;
            if (beat == StoryBeat.A1_Chores) routine = StartCoroutine(Leave());
            else if (beat > StoryBeat.A1_Chores) Vanish();
        }

        private IEnumerator Leave()
        {
            yield return new WaitForSeconds(startDelay);
            Vector3 groundY = transform.position;
            float walked = 0f;
            foreach (Transform point in path)
            {
                if (point == null) continue;
                Vector3 target = new Vector3(point.position.x, groundY.y, point.position.z);
                while ((Flat(transform.position) - Flat(target)).sqrMagnitude > 0.0004f)
                {
                    Vector3 next = Vector3.MoveTowards(Flat(transform.position), Flat(target), walkSpeed * Time.deltaTime);
                    walked += walkSpeed * Time.deltaTime;
                    Turn(target - transform.position);
                    transform.position = new Vector3(next.x, groundY.y + Mathf.Abs(Mathf.Sin(walked * bobFrequency)) * bobHeight, next.z);
                    yield return null;
                }
            }
            transform.position = new Vector3(transform.position.x, groundY.y, transform.position.z);

            if (faceTarget != null)
            {
                Vector3 look = faceTarget.position - transform.position;
                while (Vector3.Angle(Flat(transform.forward), Flat(look)) > 2f)
                {
                    Turn(look);
                    yield return null;
                }
            }
            yield return new WaitForSeconds(holdBeforeClose);
            while (PlayerInsideElevator()) yield return null;

            if (elevatorDoors != null) elevatorDoors.CloseGently();
            yield return new WaitForSeconds(closeSeconds);
            if (dingSound != null) dingSound.Play();
            routine = null;
            Vanish();
        }

        private void Turn(Vector3 direction)
        {
            Vector3 flat = Flat(direction);
            if (flat.sqrMagnitude < 0.0001f) return;
            Quaternion goal = Quaternion.LookRotation(flat, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Time.deltaTime);
        }

        /// <summary>doorLine.forward koridora (+Z) bakar; oyuncu çizginin gerisindeyse asansörün içindedir.</summary>
        private bool PlayerInsideElevator()
        {
            if (player == null || doorLine == null) return false;
            return Vector3.Dot(player.position - doorLine.position, doorLine.forward) < playerClearance;
        }

        private void Vanish()
        {
            gone = true;
            if (hideOnExit == null) return;
            foreach (GameObject target in hideOnExit) if (target != null && target != gameObject) target.SetActive(false);
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
