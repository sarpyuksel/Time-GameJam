using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// Animasyonsuz insan modeline (hedef ve gölgeler) yürüyüş hissi: üst nesne yürüdükçe adım adım hafif
    /// iner-kalkar ve yana salınır; dururken nefes alır gibi çok az kıpırdar. Modelin gövde nesnesine konur.
    /// </summary>
    public sealed class C4WalkBob : MonoBehaviour
    {
        [SerializeField] private float stepLength = 0.75f;
        [SerializeField] private float bobHeight = 0.04f;
        [SerializeField] private float swayAngle = 2.5f;
        [SerializeField] private float breathHeight = 0.006f;
        [SerializeField] private float breathSpeed = 1.7f;
        [Tooltip("Bundan hızlı sıçramalar (yeniden doğma, kaydın başa sarması) yürüme sayılmaz.")]
        [SerializeField] private float teleportSpeed = 15f;

        private Vector3 basePosition;
        private Quaternion baseRotation;
        private Vector3 lastParent;
        private float distance;
        private float weight;
        private float breathOffset;

        private void Awake()
        {
            basePosition = transform.localPosition;
            baseRotation = transform.localRotation;
            breathOffset = Random.value * 10f;
            if (transform.parent != null) lastParent = transform.parent.position;
        }

        private void LateUpdate()
        {
            Transform parent = transform.parent;
            if (parent == null) return;

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 moved = parent.position - lastParent;
            moved.y = 0f;
            lastParent = parent.position;

            float step = moved.magnitude;
            if (step / dt > teleportSpeed) step = 0f;
            distance += step;
            weight = Mathf.MoveTowards(weight, step > 0.0005f ? 1f : 0f, dt * 5f);

            float phase = distance / stepLength * Mathf.PI;
            float bob = Mathf.Abs(Mathf.Sin(phase)) * bobHeight * weight;
            float breath = Mathf.Sin((Time.time + breathOffset) * breathSpeed) * breathHeight * (1f - weight);
            transform.localPosition = basePosition + Vector3.up * (bob + breath);
            transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(phase) * swayAngle * weight);
        }
    }
}
