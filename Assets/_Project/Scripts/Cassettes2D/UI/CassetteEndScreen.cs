using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset sonu ekranı: "Kaset tamamlandı" + ödül adı + hayaletin sözleri (JSON'dan, daktilo efektiyle) + İlerle.
    /// CassetteGoal, ödül alınınca Show()'u bekler; İlerle'ye basılınca ekran kapanır ve kaset biter.
    /// Metin kodda değil: satırlar dialogueFile içindeki conversationId konuşmasından, etiketler Inspector'dan gelir.
    /// </summary>
    public sealed class CassetteEndScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [Tooltip("Opsiyonel: açılışta küçükten büyüyerek gelen ana panel.")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text subtitleLabel;
        [SerializeField] private TMP_Text rewardLabel;
        [Tooltip("{0} = CassetteDefinitionSO.CollectibleName (ör. \"Ödül: {0}\").")]
        [SerializeField] private string rewardFormat = "{0}";
        [SerializeField] private TMP_Text speakerLabel;
        [SerializeField] private TMP_Text lineLabel;
        [Tooltip("Yazı bitince görünen \"İlerle\" düğmesi/ipucu.")]
        [SerializeField] private GameObject continuePrompt;
        [Tooltip("Opsiyonel: sahnede EventSystem varsa fareyle tıklanır. Yoksa Advance tuşu yeter.")]
        [SerializeField] private Button continueButton;
        [Tooltip("Controls_2D_UI → UI/Advance (Space, E, sol tık).")]
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private TextAsset dialogueFile;
        [SerializeField] private string conversationId;
        [SerializeField] private float charsPerSecond = 40f;
        [SerializeField] private float fadeDuration = 0.35f;
        [Tooltip("Açılış/satır değişiminden sonra bu süre tuş yok sayılır (yanlışlıkla atlanmasın).")]
        [SerializeField] private float inputDelay = 0.3f;
        [SerializeField] private AudioCueSO openSfx;
        [SerializeField] private AudioCueSO advanceSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private bool advancePressed;
        private Tween typing;

        private void Awake()
        {
            if (group == null || lineLabel == null || speakerLabel == null) Debug.LogError($"{name}: group / lineLabel / speakerLabel atanmamış", this);
            if (advanceAction == null) Debug.LogError($"{name}: advanceAction (UI/Advance) atanmamış", this);
            if (dialogueFile == null || string.IsNullOrEmpty(conversationId)) Debug.LogError($"{name}: dialogueFile / conversationId atanmamış", this);
            if (continueButton != null) continueButton.onClick.AddListener(OnAdvance);
            SetVisible(false);
            if (group != null) group.alpha = 0f;
        }

        private void OnDisable()
        {
            if (advanceAction != null) advanceAction.action.performed -= OnAdvancePerformed;
            typing?.Kill();
            if (group != null) group.DOKill();
        }

        /// <summary>Ekranı açar, satırları oynatır, son İlerle'de kapanır. Bitince döner.</summary>
        public IEnumerator Show(CassetteDefinitionSO cassette)
        {
            if (subtitleLabel != null) subtitleLabel.text = cassette != null ? cassette.Title : string.Empty;
            if (rewardLabel != null) rewardLabel.text = cassette != null ? string.Format(rewardFormat, cassette.CollectibleName) : string.Empty;
            speakerLabel.text = string.Empty;
            lineLabel.text = string.Empty;
            if (continuePrompt != null) continuePrompt.SetActive(false);

            SetVisible(true);
            Play(openSfx);
            if (panel != null)
            {
                panel.localScale = Vector3.one * 0.85f;
                panel.DOScale(1f, fadeDuration * 1.4f).SetEase(Ease.OutBack).SetLink(gameObject);
            }
            yield return group.DOFade(1f, fadeDuration).SetLink(gameObject).WaitForCompletion();

            advanceAction.action.performed += OnAdvancePerformed;
            advanceAction.action.Enable();

            if (ConversationLoader.TryLoad(dialogueFile, conversationId, this, out ConversationData conversation, out SpeakerData[] speakers)
                && conversation.lines != null)
                foreach (LineData line in conversation.lines) yield return PlayLine(line, speakers);

            if (continuePrompt != null) continuePrompt.SetActive(true);
            yield return WaitAdvance();

            advanceAction.action.performed -= OnAdvancePerformed;
            yield return group.DOFade(0f, fadeDuration).SetLink(gameObject).WaitForCompletion();
            SetVisible(false);
        }

        private IEnumerator PlayLine(LineData line, SpeakerData[] speakers)
        {
            if (line.delay > 0f) yield return new WaitForSeconds(line.delay);
            SpeakerData speaker = ConversationLoader.FindSpeaker(speakers, line.speaker);
            speakerLabel.text = speaker != null ? speaker.displayName : line.speaker;
            speakerLabel.color = speaker != null && ColorUtility.TryParseHtmlString(speaker.color, out Color c) ? c : Color.white;

            lineLabel.text = line.text;
            lineLabel.maxVisibleCharacters = 0;
            int length = line.text != null ? line.text.Length : 0;
            if (continuePrompt != null) continuePrompt.SetActive(false);
            typing = DOTween.To(() => lineLabel.maxVisibleCharacters, v => lineLabel.maxVisibleCharacters = v, length, length / Mathf.Max(1f, charsPerSecond))
                .SetEase(Ease.Linear).SetLink(gameObject)
                .OnComplete(() => { if (continuePrompt != null) continuePrompt.SetActive(true); });

            yield return WaitAdvance();
            if (typing.IsActive() && typing.IsPlaying())
            {
                typing.Complete(); // yazım sürerken basılırsa önce tamamla
                yield return WaitAdvance();
            }
        }

        private IEnumerator WaitAdvance()
        {
            float readyAt = Time.time + inputDelay;
            advancePressed = false;
            while (!(advancePressed && Time.time >= readyAt))
            {
                if (Time.time < readyAt) advancePressed = false;
                yield return null;
            }
            advancePressed = false;
            Play(advanceSfx);
        }

        private void SetVisible(bool visible)
        {
            if (group == null) return;
            group.blocksRaycasts = visible;
            group.interactable = visible;
        }

        private void OnAdvancePerformed(InputAction.CallbackContext _) => OnAdvance();

        private void OnAdvance() => advancePressed = true;

        private void Play(AudioCueSO cue) { if (cue != null && playSfx != null) playSfx.Raise(cue); }
    }
}
