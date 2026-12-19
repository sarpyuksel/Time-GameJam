using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// Verilen kaydı her FixedUpdate'te bir örnek ilerletir, sona gelince başa sarar ("Eski Ben" gölgesi).
    /// Kinematik Rigidbody.MovePosition kullanılır; transform.position yazmak, oyuncu dururken trigger olayını kaçırabilir.
    /// Oyuncuya değerse Catch() çağırır. Prefab'ta scene referansı yoktur; oyuncuyu C4ShadowRecorder verir.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public sealed class C4ShadowReplay : MonoBehaviour
    {
        private C4MotionSample[] samples;
        private C4PlayerController player;
        private Rigidbody body;
        private int index;
        private bool playing;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            GetComponent<Collider>().isTrigger = true;
        }

        public void Begin(C4MotionSample[] recorded, C4PlayerController target)
        {
            samples = recorded;
            player = target;
            playing = samples != null && samples.Length > 0;
            if (!playing) return;

            // Yaratıldığı fizik adımında kendi FixedUpdate'ini almaz: örnek 0 burada, sonraki adım 1'den devam.
            index = 0;
            Apply(samples[0]);
            index = samples.Length == 1 ? 0 : 1;
        }

        private void FixedUpdate()
        {
            if (!playing || (player != null && player.IsCaught)) return;

            Apply(samples[index]);
            index = (index + 1) % samples.Length;
        }

        private void Apply(C4MotionSample sample)
        {
            body.MovePosition(sample.Position);
            body.MoveRotation(sample.Rotation);
        }

        private void OnTriggerEnter(Collider other) => TryCatch(other);

        // CharacterController ilk OnTriggerEnter'ı kaçırabilir.
        private void OnTriggerStay(Collider other) => TryCatch(other);

        private void TryCatch(Collider other)
        {
            C4PlayerController hit = other.GetComponentInParent<C4PlayerController>();
            if (hit != null) hit.Catch();
        }
    }
}
