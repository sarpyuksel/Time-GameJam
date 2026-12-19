using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jam.Office3D.Rendering
{
    /// <summary>
    /// Trigger bölgesi: oyuncu (CharacterController) girince sahnenin ortam ışığını bu bölgenin rengine kaydırır.
    /// Asansör ve koridorda koyu (lambaların arası kapkara), odada aydınlık. FogZone ile aynı objelerde durur.
    /// PS1_Lit ortam ışığını SH'den okur; bu yüzden ambientProbe da her adımda yeniden yazılır.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class AmbientZone : MonoBehaviour
    {
        [SerializeField] private Color ambient = new Color(0.06f, 0.07f, 0.09f);
        [SerializeField] private float blendSeconds = 1.5f;

        private Tween running;

        private void Awake()
        {
            if (!TryGetComponent(out Collider zone) || !zone.isTrigger)
            {
                Debug.LogError($"{name}: trigger collider gerekli", this);
            }
        }

        private void OnDisable()
        {
            running?.Kill();
            running = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other is not CharacterController) return;
            running?.Kill();
            running = DOTween.To(() => RenderSettings.ambientLight, Apply, ambient, blendSeconds).SetLink(gameObject);
        }

        private static void Apply(Color color)
        {
            RenderSettings.ambientLight = color;
            var probe = new SphericalHarmonicsL2();
            probe.AddAmbientLight(color);
            RenderSettings.ambientProbe = probe;
        }
    }
}
