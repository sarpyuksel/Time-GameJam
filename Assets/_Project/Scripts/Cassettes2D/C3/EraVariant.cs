using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Bir odadaki Antik ve Yıkık çağ kökleri arasında anlık geçiş yapar.
    /// EraShiftAbility çakışma testi için hedef kökü geçici olarak açıp kapatabilir.
    /// </summary>
    public sealed class EraVariant : MonoBehaviour
    {
        [SerializeField] private GameObject ancientRoot;
        [SerializeField] private GameObject ruinedRoot;
        [SerializeField] private BoolEventSO eraChanged;
        [SerializeField] private bool startAncient = true;

        public bool IsAncient { get; private set; }

        private void Awake()
        {
            if (ancientRoot == null) Debug.LogError($"{name}: ancientRoot atanmamış", this);
            if (ruinedRoot == null) Debug.LogError($"{name}: ruinedRoot atanmamış", this);
            if (eraChanged == null) Debug.LogError($"{name}: eraChanged atanmamış", this);

            IsAncient = startAncient;
        }

        private void OnEnable()
        {
            ApplyState();
            if (eraChanged != null) eraChanged.Raised += OnEraChanged;
        }

        private void OnDisable()
        {
            if (eraChanged != null) eraChanged.Raised -= OnEraChanged;
        }

        /// <summary>Çakışma testi için hedef kökü geçici açar; mevcut kök açık kalır.</summary>
        public void Preview(bool ancient)
        {
            if (ancient)
            {
                if (ancientRoot != null) ancientRoot.SetActive(true);
            }
            else
            {
                if (ruinedRoot != null) ruinedRoot.SetActive(true);
            }
        }

        /// <summary>Önizleme sonrası gerçek çağ durumuna döner.</summary>
        public void RevertPreview()
        {
            ApplyState();
        }

        private void OnEraChanged(bool ancient)
        {
            IsAncient = ancient;
            ApplyState();
        }

        private void ApplyState()
        {
            if (ancientRoot != null) ancientRoot.SetActive(IsAncient);
            if (ruinedRoot != null) ruinedRoot.SetActive(!IsAncient);
        }
    }
}
