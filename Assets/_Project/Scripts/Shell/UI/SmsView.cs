using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Shell
{
    /// <summary>
    /// SMS telefonu (B-02). Telefon aşağıdan kayar; oyuncunun mesajları sağda, karşı tarafınki solda balon olarak belirir.
    /// Gelen mesajdan önce delay kadar "yazıyor" göstergesi. Her mesajdan sonra Advance beklenir; son mesajdan sonra telefon iner.
    /// </summary>
    public sealed class SmsView : MonoBehaviour, IConversationView
    {
        private const string PlayerSpeaker = "player";

        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform phonePanel;
        [SerializeField] private TMP_Text contactName;
        [SerializeField] private TMP_Text clockText;
        [Tooltip("VerticalLayoutGroup'lu balon kabı.")]
        [SerializeField] private RectTransform bubbleContainer;
        [Tooltip("İçinde TMP_Text (ve LayoutElement) olan balon prefab'ları.")]
        [SerializeField] private GameObject incomingBubblePrefab;
        [SerializeField] private GameObject outgoingBubblePrefab;
        [Tooltip("Balon kabının içindeki 'yazıyor' göstergesi (CanvasGroup'lu).")]
        [SerializeField] private CanvasGroup typingIndicator;
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private AudioCueSO notifySound;
        [SerializeField] private AudioCueEventSO playSfx;
        [Tooltip("0 = tuş bekle; >0 = bu kadar saniye sonra kendiliğinden ilerle.")]
        [SerializeField] private float autoAdvanceAfter;
        [SerializeField] private float bubbleMaxWidth = 380f;
        [SerializeField] private int maxBubbles = 6;
        [SerializeField] private float slideDuration = 0.35f;

        private SmsBubbleStack bubbles;
        private float shownY;
        private float hiddenY;
        private Tween slide;
        private Tween typingBlink;

        public string Type => ConversationTypes.Sms;

        private void Awake()
        {
            if (group == null) Debug.LogError($"{name}: group atanmamış", this);
            if (phonePanel == null) Debug.LogError($"{name}: phonePanel atanmamış", this);
            if (bubbleContainer == null) Debug.LogError($"{name}: bubbleContainer atanmamış", this);
            if (incomingBubblePrefab == null || outgoingBubblePrefab == null) Debug.LogError($"{name}: balon prefab'ları atanmamış", this);
            if (advanceAction == null) Debug.LogError($"{name}: advanceAction atanmamış", this);

            bubbles = new SmsBubbleStack(bubbleContainer, bubbleMaxWidth, maxBubbles);
            shownY = phonePanel.anchoredPosition.y;
            hiddenY = shownY - phonePanel.rect.height - 200f;
            HideImmediate();
        }

        private void OnEnable()
        {
            if (advanceAction != null) advanceAction.action.Enable();
        }

        private void OnDisable()
        {
            slide?.Kill();
            typingBlink?.Kill();
        }

        public IEnumerator Play(ConversationData conversation, DialogueRepository repository)
        {
            bubbles.Clear();
            ShowTyping(false);
            SpeakerData contact = repository.GetSpeaker(conversation.contact);
            contactName.text = contact.displayName;
            if (clockText != null) clockText.text = conversation.clock ?? string.Empty;

            group.alpha = 1f;
            yield return Slide(shownY, Ease.OutBack).WaitForCompletion();

            if (conversation.lines != null)
            {
                foreach (LineData line in conversation.lines)
                {
                    if (line == null) continue;
                    bool mine = line.speaker == PlayerSpeaker;
                    if (line.delay > 0f)
                    {
                        ShowTyping(!mine);
                        yield return new WaitForSeconds(line.delay);
                        ShowTyping(false);
                    }
                    bubbles.Add(mine ? outgoingBubblePrefab : incomingBubblePrefab, line.text);
                    if (typingIndicator != null) typingIndicator.transform.SetAsLastSibling();
                    if (!mine && notifySound != null && playSfx != null) playSfx.Raise(notifySound);
                    yield return AdvanceInput.Wait(advanceAction, autoAdvanceAfter);
                }
            }

            yield return Slide(hiddenY, Ease.InBack).WaitForCompletion();
            group.alpha = 0f;
        }

        public void HideImmediate()
        {
            slide?.Kill();
            ShowTyping(false);
            bubbles?.Clear();
            if (group != null) group.alpha = 0f;
            if (phonePanel != null) phonePanel.anchoredPosition = new Vector2(phonePanel.anchoredPosition.x, hiddenY);
        }

        private void ShowTyping(bool on)
        {
            typingBlink?.Kill();
            if (typingIndicator == null) return;
            typingIndicator.gameObject.SetActive(on);
            if (!on) return;
            typingIndicator.transform.SetAsLastSibling();
            typingIndicator.alpha = 1f;
            typingBlink = typingIndicator.DOFade(0.3f, 0.4f).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private Tween Slide(float y, Ease ease)
        {
            slide?.Kill();
            slide = phonePanel.DOAnchorPosY(y, slideDuration).SetEase(ease).SetLink(gameObject);
            return slide;
        }
    }
}
