using DG.Tweening;
using Jam.Core.Events;
using TMPro;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// Etkileşim yazısı (B-02): EVT_InteractPromptChanged ile gelen metni gösterir; "" gelince gizler. Kısa fade ile.
    /// </summary>
    public sealed class InteractPromptView : MonoBehaviour
    {
        [SerializeField] private StringEventSO promptChanged;
        [SerializeField] private TMP_Text label;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private float fadeDuration = 0.12f;

        private string current = string.Empty;
        private Tween fade;

        private void Awake()
        {
            if (promptChanged == null) Debug.LogError($"{name}: promptChanged atanmamış", this);
            if (label == null) Debug.LogError($"{name}: label atanmamış", this);
            if (group == null) Debug.LogError($"{name}: group atanmamış", this);
            if (group != null) group.alpha = 0f;
        }

        private void OnEnable()
        {
            if (promptChanged != null) promptChanged.Raised += OnPromptChanged;
        }

        private void OnDisable()
        {
            if (promptChanged != null) promptChanged.Raised -= OnPromptChanged;
            fade?.Kill();
        }

        private void OnPromptChanged(string text)
        {
            text ??= string.Empty;
            if (text == current) return; // aynı metinde tween'i yeniden başlatma
            current = text;

            bool show = text.Length > 0;
            if (show) label.text = text; // gizlenirken eski metin sönerek kaybolsun
            fade?.Kill();
            fade = group.DOFade(show ? 1f : 0f, fadeDuration).SetLink(gameObject);
        }
    }
}
