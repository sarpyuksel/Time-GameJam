using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Ekranın altındaki diyalog bandı (B-02). Satırları daktilo efektiyle yazar.
    /// Advance (Space/E/sol tık): yazım sürüyorsa tamamlar, bittiyse sonraki satır. İnput kilidinden etkilenmez.
    /// </summary>
    public sealed class DialogueView : MonoBehaviour, IConversationView
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text speakerName;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject continueIcon;
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private float charsPerSecond = 45f;
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private Color defaultNameColor = new Color(0.94f, 0.63f, 0.29f);
        [Tooltip("Opsiyonel: her 2 harfte bir çalan daktilo sesi.")]
        [SerializeField] private AudioCueSO typeBlip;
        [SerializeField] private AudioCueEventSO playSfx;

        private Graphic iconGraphic;
        private Tween typing;
        private Tween iconBlink;
        private Tween fade;

        public string Type => ConversationTypes.Dialogue;

        private void Awake()
        {
            if (group == null) Debug.LogError($"{name}: group atanmamış", this);
            if (speakerName == null) Debug.LogError($"{name}: speakerName atanmamış", this);
            if (body == null) Debug.LogError($"{name}: body atanmamış", this);
            if (advanceAction == null) Debug.LogError($"{name}: advanceAction atanmamış", this);
            if (continueIcon != null) iconGraphic = continueIcon.GetComponent<Graphic>();
            HideImmediate();
        }

        private void OnEnable()
        {
            if (advanceAction != null) advanceAction.action.Enable();
        }

        private void OnDisable() => KillTweens();

        public IEnumerator Play(ConversationData conversation, DialogueRepository repository)
        {
            speakerName.text = string.Empty;
            body.text = string.Empty;
            SetIcon(false);
            Fade(1f);
            yield return null; // konuşmayı başlatan tuş (örn. E) ilk satırı atlamasın

            if (conversation.lines != null)
            {
                foreach (LineData line in conversation.lines)
                {
                    if (line == null) continue;
                    if (line.delay > 0f) yield return new WaitForSeconds(line.delay);

                    SpeakerData speaker = repository.GetSpeaker(line.speaker);
                    speakerName.text = speaker.displayName;
                    speakerName.color = DialogueRepository.ParseColor(speaker.color, defaultNameColor);
                    yield return TypeLine(line.text);

                    SetIcon(true);
                    yield return AdvanceInput.Wait(advanceAction);
                    SetIcon(false);
                }
            }
            yield return Fade(0f).WaitForCompletion();
        }

        public void HideImmediate()
        {
            KillTweens();
            if (group != null) group.alpha = 0f;
            if (body != null) body.text = string.Empty;
            if (continueIcon != null) continueIcon.SetActive(false);
        }

        private IEnumerator TypeLine(string text)
        {
            body.text = text ?? string.Empty;
            body.maxVisibleCharacters = 0;
            body.ForceMeshUpdate();
            int total = body.textInfo.characterCount;
            int shown = 0;

            typing?.Kill();
            typing = DOTween.To(() => shown, v =>
                {
                    if (v / 2 != shown / 2) Blip();
                    shown = v;
                    body.maxVisibleCharacters = v;
                }, total, total / Mathf.Max(1f, charsPerSecond))
                .SetEase(Ease.Linear)
                .SetLink(gameObject);

            while (typing.IsActive() && typing.IsPlaying())
            {
                if (AdvanceInput.Pressed(advanceAction)) break;
                yield return null;
            }
            typing.Kill();
            body.maxVisibleCharacters = total;
            yield return null; // aynı basış satırı da geçmesin
        }

        private Tween Fade(float target)
        {
            fade?.Kill();
            fade = group.DOFade(target, fadeDuration).SetLink(gameObject);
            return fade;
        }

        private void SetIcon(bool on)
        {
            iconBlink?.Kill();
            if (continueIcon == null) return;
            continueIcon.SetActive(on);
            if (!on || iconGraphic == null) return;
            Color c = iconGraphic.color;
            iconGraphic.color = new Color(c.r, c.g, c.b, 1f);
            iconBlink = iconGraphic.DOFade(0.15f, 0.45f).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private void Blip()
        {
            if (typeBlip != null && playSfx != null) playSfx.Raise(typeBlip);
        }

        private void KillTweens()
        {
            typing?.Kill();
            iconBlink?.Kill();
            fade?.Kill();
        }
    }
}
