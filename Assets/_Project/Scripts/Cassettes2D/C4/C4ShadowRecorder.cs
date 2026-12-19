using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// Oyuncunun konum ve dönüşünü her FixedUpdate'te halka tampona yazar. Tampon dolunca (varsayılan 6 sn)
    /// kopyasını bir gölgeye verir. Sahnede en fazla maxShadows gölge durur; yenisi gelince en eskisi silinir.
    /// C4PlayerController'dan sonra çalışsın diye yürütme sırası yüksektir.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class C4ShadowRecorder : MonoBehaviour
    {
        [SerializeField] private C4PlayerController player;
        [SerializeField] private C4ShadowReplay shadowPrefab;
        [SerializeField] private float recordDuration = 6f;
        [SerializeField] private int maxShadows = 4;

        private readonly Queue<C4ShadowReplay> active = new Queue<C4ShadowReplay>();
        private C4MotionSample[] buffer;
        private int head;
        private int count;
        private int windowSteps;
        private int stepsUntilSpawn;
        private int lastSeconds = -1;

        public int ActiveCount => active.Count;
        public int MaxShadows => Mathf.Max(1, maxShadows);

        /// <summary>Aktif gölge sayısı değişti.</summary>
        public event Action<int> ShadowCountChanged;

        /// <summary>Sonraki gölgeye kalan tam saniye (yalnız değişince tetiklenir).</summary>
        public event Action<int> CountdownChanged;

        private void Awake()
        {
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (shadowPrefab == null) Debug.LogError($"{name}: shadowPrefab atanmamış", this);
            ConfigureWindow();
        }

        private void ConfigureWindow()
        {
            float step = Mathf.Max(0.0001f, Time.fixedDeltaTime);
            windowSteps = Mathf.Max(1, Mathf.RoundToInt(recordDuration / step));
            buffer = new C4MotionSample[windowSteps];
            head = 0;
            count = 0;
            stepsUntilSpawn = windowSteps;
            lastSeconds = -1;
        }

        /// <summary>Yeniden başlatma: tüm gölgeler silinir, kayıt sıfırdan başlar.</summary>
        public void ResetAll()
        {
            while (active.Count > 0)
            {
                C4ShadowReplay shadow = active.Dequeue();
                if (shadow != null) Destroy(shadow.gameObject);
            }
            ConfigureWindow();
            ShadowCountChanged?.Invoke(0);
        }

        private void FixedUpdate()
        {
            if (player == null || shadowPrefab == null || player.IsCaught) return;

            Transform t = player.transform;
            buffer[head] = new C4MotionSample(t.position, t.rotation);
            head = (head + 1) % buffer.Length;
            if (count < buffer.Length) count++;

            stepsUntilSpawn--;
            PublishCountdown();
            if (stepsUntilSpawn > 0) return;

            stepsUntilSpawn = windowSteps;
            if (count < windowSteps) return;

            Spawn(CopyChronological());
        }

        private void PublishCountdown()
        {
            int seconds = Mathf.CeilToInt(Mathf.Max(0, stepsUntilSpawn) * Time.fixedDeltaTime);
            if (seconds == lastSeconds) return;
            lastSeconds = seconds;
            CountdownChanged?.Invoke(seconds);
        }

        private C4MotionSample[] CopyChronological()
        {
            // Canlı tamponu paylaşma: gölge kendi kopyasını oynatır, sonraki kayıtlar onu bozmaz.
            var snapshot = new C4MotionSample[count];
            int start = (head - count + buffer.Length) % buffer.Length;
            for (int i = 0; i < count; i++) snapshot[i] = buffer[(start + i) % buffer.Length];
            return snapshot;
        }

        private void Spawn(C4MotionSample[] snapshot)
        {
            if (snapshot.Length == 0) return;

            while (active.Count >= MaxShadows)
            {
                C4ShadowReplay oldest = active.Dequeue();
                if (oldest != null) Destroy(oldest.gameObject);
            }

            C4MotionSample first = snapshot[0];
            C4ShadowReplay shadow = Instantiate(shadowPrefab, first.Position, first.Rotation, transform);
            shadow.Begin(snapshot, player);
            active.Enqueue(shadow);
            ShadowCountChanged?.Invoke(active.Count);
        }
    }
}
