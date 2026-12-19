using System;
using System.Collections;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// Sevgilinin temsilcisi: oyuncu değince bahçede, oyuncudan yatayda en az minPlayerDistance uzakta yeniden doğar.
    /// requiredHugs kadar sarılınca kaset biter: input kilitlenir → (opsiyonel) kaset sonu ekranı → EVT_CassetteCompleted.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class C4Target : MonoBehaviour
    {
        [SerializeField] private C4PlayerController player;
        [SerializeField] private float gardenSize = 16f;
        [SerializeField] private float minPlayerDistance = 3f;
        [SerializeField] private float spawnHeight = 1f;
        [SerializeField] private float edgePadding = 0.8f;
        [SerializeField] private int maxAttempts = 40;
        [SerializeField] private int requiredHugs = 10;
        [SerializeField] private CassetteDefinitionSO cassette;
        [SerializeField] private CassetteEventSO cassetteCompleted;
        [SerializeField] private InputLockSO inputLock;
        [Tooltip("Opsiyonel: kaset sonu ekranı (hayaletin sözleri + İlerle).")]
        [SerializeField] private CassetteEndScreen endScreen;

        private Vector3 startPosition;
        private bool finished;
        private Coroutine finishRoutine;

        public int Hugs { get; private set; }
        public int RequiredHugs => Mathf.Max(1, requiredHugs);

        /// <summary>Sarılma sayısı değişti (hugs).</summary>
        public event Action<int> HugsChanged;

        private void Awake()
        {
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (cassette == null) Debug.LogWarning($"{name}: CassetteDefinitionSO atanmamış (Core onayı bekliyor olabilir)", this);
            if (cassetteCompleted == null) Debug.LogError($"{name}: EVT_CassetteCompleted atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: InputLockSO atanmamış", this);

            GetComponent<Collider>().isTrigger = true;
            Rigidbody body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.isKinematic = true;
                body.useGravity = false;
            }
            startPosition = transform.position;
        }

        private void OnDisable()
        {
            // Sahne kapanırken yarıda kaldıysa kilidi bırak.
            if (finishRoutine != null && inputLock != null) inputLock.Release(this);
            finishRoutine = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (finished || player == null || player.IsCaught) return;
            if (other.GetComponentInParent<C4PlayerController>() != player) return;

            Hugs++;
            HugsChanged?.Invoke(Hugs);
            if (Hugs >= RequiredHugs)
            {
                finished = true;
                finishRoutine = StartCoroutine(FinishRoutine());
                return;
            }
            transform.position = PickSpawn();
        }

        /// <summary>Yeniden başlatma: sayaç ve konum sıfırlanır.</summary>
        public void ResetProgress()
        {
            Hugs = 0;
            finished = false;
            transform.position = startPosition;
            HugsChanged?.Invoke(0);
        }

        private IEnumerator FinishRoutine()
        {
            if (inputLock != null) inputLock.Acquire(this);
            if (endScreen != null) yield return endScreen.Show(cassette);
            if (inputLock != null) inputLock.Release(this);
            finishRoutine = null;
            if (cassetteCompleted != null) cassetteCompleted.Raise(cassette);
        }

        private Vector3 PickSpawn()
        {
            float half = Mathf.Max(1f, gardenSize * 0.5f - edgePadding);
            Vector3 playerPos = player != null ? player.transform.position : Vector3.zero;
            Vector3 farthest = transform.position;
            float farthestDistance = -1f;

            for (int i = 0; i < maxAttempts; i++)
            {
                var candidate = new Vector3(UnityEngine.Random.Range(-half, half), spawnHeight, UnityEngine.Random.Range(-half, half));
                float distance = HorizontalDistance(candidate, playerPos);
                if (distance >= minPlayerDistance) return candidate;
                if (distance > farthestDistance)
                {
                    farthestDistance = distance;
                    farthest = candidate;
                }
            }

            Vector3 pushed = PushAwayFromPlayer(playerPos, half);
            if (HorizontalDistance(pushed, playerPos) >= minPlayerDistance) return pushed;

            Vector3[] corners =
            {
                new Vector3(-half, spawnHeight, -half), new Vector3(-half, spawnHeight, half),
                new Vector3(half, spawnHeight, -half), new Vector3(half, spawnHeight, half)
            };
            foreach (Vector3 corner in corners)
                if (HorizontalDistance(corner, playerPos) >= minPlayerDistance) return corner;

            return farthest;
        }

        private Vector3 PushAwayFromPlayer(Vector3 playerPos, float half)
        {
            var away = new Vector3(playerPos.x, 0f, playerPos.z);
            var direction = new Vector3(transform.position.x - away.x, 0f, transform.position.z - away.z);
            if (direction.sqrMagnitude < 0.001f) direction = Vector3.forward;

            Vector3 pushed = away + direction.normalized * minPlayerDistance;
            pushed.x = Mathf.Clamp(pushed.x, -half, half);
            pushed.z = Mathf.Clamp(pushed.z, -half, half);
            pushed.y = spawnHeight;
            return pushed;
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
