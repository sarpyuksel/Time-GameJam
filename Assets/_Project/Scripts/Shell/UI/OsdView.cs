using DG.Tweening;
using Jam.Core.Events;
using TMPro;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// VHS köşe yazısı (B-03): EVT_OsdTextRequested ile gelen metni sol üstte gösterir, showSeconds sonra söner.
    /// Yeni mesaj eskisini keser; "" hemen gizler.
    /// </summary>
    public sealed class OsdView : MonoBehaviour
    {
        [SerializeField] private StringEventSO osdTextRequested;
        [SerializeField] private TMP_Text label;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private float showSeconds = 2.5f;
        [SerializeField] private float fadeDuration = 0.25f;

        private Sequence show;

        private void Awake()
        {
            if (osdTextRequested == null) Debug.LogError($"{name}: osdTextRequested atanmamış", this);
            if (label == null) Debug.LogError($"{name}: label atanmamış", this);
            if (group == null) Debug.LogError($"{name}: group atanmamış", this);
            if (group != null) group.alpha = 0f;
        }

        private void OnEnable()
        {
            if (osdTextRequested != null) osdTextRequested.Raised += OnRequested;
        }

        private void OnDisable()
        {
            if (osdTextRequested != null) osdTextRequested.Raised -= OnRequested;
            show?.Kill();
        }

        private void OnRequested(string text)
        {
            show?.Kill();
            show = DOTween.Sequence().SetLink(gameObject);
            if (string.IsNullOrEmpty(text))
            {
                show.Append(group.DOFade(0f, fadeDuration));
                return;
            }
            label.text = text;
            group.alpha = 1f;
            show.AppendInterval(showSeconds).Append(group.DOFade(0f, fadeDuration));
        }
    }
}
