using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// K4 göz kamerası hissi (CameraPivot üstünde). Oyuncu FixedUpdate'te (50 Hz) yürür; pivot iki fizik adımı
    /// arasında yumuşatılır, yoksa görüntü titrer. Yürürken adım adım hafif baş sallanması ekler.
    /// Bakış dönüşüne dokunmaz (C4PlayerController yönetir); yalnızca pivotun konumunu yazar.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public sealed class C4CameraFeel : MonoBehaviour
    {
        [SerializeField] private C4PlayerController player;
        [Tooltip("Göz yüksekliği: oyuncu kökünden yukarı (kapsül merkezi y=1 → göz ~1.7 m).")]
        [SerializeField] private float eyeHeight = 0.7f;
        [Tooltip("Bir adımın boyu (m).")]
        [SerializeField] private float stepLength = 0.8f;
        [SerializeField] private float bobHeight = 0.04f;
        [SerializeField] private float bobSide = 0.022f;
        [Tooltip("Bu hızda (m/sn) sallanma tam olur.")]
        [SerializeField] private float fullBobSpeed = 3f;
        [Tooltip("Bundan uzun sıçrama (yeniden başlatma) yumuşatılmaz.")]
        [SerializeField] private float teleportDistance = 2f;

        private Transform body;
        private Vector3 previous;
        private Vector3 current;
        private float distance;
        private float weight;

        private void Awake()
        {
            if (player == null) { Debug.LogError($"{name}: player atanmamış", this); return; }
            body = player.transform;
            previous = current = body.position;
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            previous = current;
            current = body.position;

            Vector3 moved = current - previous;
            moved.y = 0f;
            float step = moved.magnitude;
            if (step > teleportDistance) { previous = current; step = 0f; }

            distance += step;
            float speed = step / Time.fixedDeltaTime;
            weight = Mathf.MoveTowards(weight, Mathf.Clamp01(speed / fullBobSpeed), Time.fixedDeltaTime * 4f);
        }

        private void LateUpdate()
        {
            if (body == null) return;
            float t = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
            Vector3 smooth = Vector3.Lerp(previous, current, t);

            float phase = distance / stepLength * Mathf.PI;
            Vector3 bob = Vector3.up * (Mathf.Abs(Mathf.Sin(phase)) * bobHeight * 2f - bobHeight)
                          + body.right * (Mathf.Sin(phase) * bobSide);
            transform.position = smooth + Vector3.up * eyeHeight + bob * weight;
        }
    }
}
