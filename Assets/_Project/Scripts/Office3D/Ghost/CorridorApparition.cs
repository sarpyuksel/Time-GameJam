using UnityEngine;

namespace Jam.Office3D.Ghost
{
    /// <summary>
    /// Koridorun ucunda duran silik, yarı saydam siluet. Uzaktan görünür, hafifçe titrer; oyuncu yaklaştıkça solar ve
    /// goneDistance'a girince kaybolur, bir daha görünmez. Hangi beat'lerde sahnede olduğu BeatVisibility ile ayarlanır.
    /// Saydamlık malzemenin _BaseColor alfasıyla (MaterialPropertyBlock) verilir.
    /// </summary>
    public sealed class CorridorApparition : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Transform viewer;
        [SerializeField] private Renderer[] renderers;
        [SerializeField] private Color tint = new Color(0.62f, 0.76f, 0.92f, 0.3f);
        [SerializeField] private float fullDistance = 7f;
        [SerializeField] private float goneDistance = 4.5f;
        [SerializeField, Range(0f, 1f)] private float shimmer = 0.35f;
        [SerializeField] private float shimmerSpeed = 3f;

        private MaterialPropertyBlock block;
        private bool vanished;

        private void Awake()
        {
            if (viewer == null) Debug.LogError($"{name}: viewer atanmamış", this);
            if (renderers == null || renderers.Length == 0) Debug.LogError($"{name}: renderers boş", this);
            renderers ??= new Renderer[0];
            block = new MaterialPropertyBlock();
        }

        private void OnEnable() => SetVisible(!vanished);

        private void Update()
        {
            if (vanished || viewer == null) return;
            Vector3 offset = viewer.position - transform.position;
            offset.y = 0f;
            float t = Mathf.InverseLerp(goneDistance, fullDistance, offset.magnitude);
            if (t <= 0f)
            {
                vanished = true;
                SetVisible(false);
                return;
            }
            float flicker = 1f - shimmer * Mathf.PerlinNoise(Time.time * shimmerSpeed, 0.37f);
            Color c = tint;
            c.a *= t * flicker;
            foreach (Renderer r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(BaseColorId, c);
                r.SetPropertyBlock(block);
            }
        }

        private void SetVisible(bool visible)
        {
            foreach (Renderer r in renderers)
            {
                if (r != null) r.enabled = visible;
            }
        }
    }
}
