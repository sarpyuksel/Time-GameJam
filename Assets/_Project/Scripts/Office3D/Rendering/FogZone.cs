using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Rendering
{
    /// <summary>
    /// Trigger bölgesi: oyuncu (CharacterController) girince sahne sisinin yoğunluğunu bu bölgenin değerine kaydırır.
    /// Koridorda yoğun, odada hafif sis (ART_DIRECTION §3.2). Sis rengi/modu sahnenin RenderSettings'inde.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class FogZone : MonoBehaviour
    {
        [SerializeField] private float density = 0.05f;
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
            running = DOTween.To(() => RenderSettings.fogDensity, d => RenderSettings.fogDensity = d, density, blendSeconds)
                .SetLink(gameObject);
        }
    }
}
