using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Shell
{
    /// <summary>
    /// Jenerik (B-07). Metin koda/sahneye yazılmaz: CREDITS.md'den Jam > Setup > 8 ile üretilen credits_roll.txt okunur.
    /// Play: panel açılır → içerik alttan girip üstten çıkar (yükseklik / scrollSpeed sn) → endHold → kapanır.
    /// skipActions (Enter/Space/E/tık, Esc) hemen kapatır; açan basış saymasın diye ilk skipGrace sn tuşlar yok sayılır.
    /// </summary>
    public sealed class CreditsRoll : MonoBehaviour
    {
        [SerializeField] private TextAsset creditsText;
        [SerializeField] private TMP_Text body;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform viewport;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private InputActionReference[] skipActions;
        [SerializeField] private float scrollSpeed = 60f;
        [SerializeField] private float endHold = 2f;
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private float skipGrace = 0.3f;

        private Sequence roll;
        private float startedAt;

        public event Action Finished;
        public bool IsPlaying => roll != null && roll.IsActive();

        private void Awake()
        {
            if (creditsText == null) Debug.LogError($"{name}: creditsText atanmamış (Data/Credits/credits_roll.txt)", this);
            if (body == null || content == null || viewport == null || group == null) Debug.LogError($"{name}: UI alanları eksik", this);
            Hide();
        }

        private void OnEnable()
        {
            if (skipActions == null) return;
            foreach (InputActionReference action in skipActions) if (action != null) action.action.Enable();
        }

        private void OnDisable()
        {
            roll?.Kill();
            roll = null;
            Hide();
        }

        private void Update()
        {
            if (!IsPlaying || Time.unscaledTime - startedAt < skipGrace || skipActions == null) return;
            foreach (InputActionReference action in skipActions)
                if (action != null && action.action.WasPressedThisFrame()) { Stop(); return; }
        }

        public void Play()
        {
            if (creditsText == null || body == null || content == null || viewport == null || group == null) return;
            roll?.Kill();
            body.text = creditsText.text;
            body.ForceMeshUpdate();
            float height = body.preferredHeight;
            float view = viewport.rect.height;
            content.sizeDelta = new Vector2(content.sizeDelta.x, height);
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, -view);

            group.blocksRaycasts = true;
            startedAt = Time.unscaledTime;
            roll = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .Append(group.DOFade(1f, fadeDuration))
                .Append(content.DOAnchorPosY(height, (height + view) / Mathf.Max(1f, scrollSpeed)).SetEase(Ease.Linear))
                .AppendInterval(endHold)
                .Append(group.DOFade(0f, fadeDuration))
                .OnComplete(Complete);
        }

        public void Stop()
        {
            if (!IsPlaying) return;
            roll.Kill();
            roll = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .Append(group.DOFade(0f, fadeDuration * 0.5f))
                .OnComplete(Complete);
        }

        private void Complete()
        {
            roll = null;
            Hide();
            Finished?.Invoke();
        }

        private void Hide()
        {
            if (group == null) return;
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }
    }
}
