using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Ana menü çekmecesi: seçilince (klavye ya da fare üstüne gelince) "aralık" katmanı, basılınca "açık" katmanı görünür.
    /// Görseller arka plandaki çekmecenin üstüne oturan ayrı resimlerdir; kapalıyken ikisi de gizli. Butonun kendi
    /// geçişi (transition) kapalı olmalı; tıklama Button.onClick'ten gelir.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class DrawerButton : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler, ISubmitHandler
    {
        [SerializeField] private Image hoverImage;
        [SerializeField] private Image pressedImage;
        [Tooltip("Basılı görüntünün kalma süresi (klavyeyle seçince), sn.")]
        [SerializeField] private float pressedHold = 0.18f;
        [SerializeField] private float popScale = 1.03f;

        private Button button;
        private bool selected;
        private Tween release;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (hoverImage == null || pressedImage == null) Debug.LogError($"{name}: çekmece görselleri atanmamış", this);
            Show(false, false);
        }

        private void OnDisable()
        {
            release?.Kill();
            selected = false;
            Show(false, false);
        }

        // Fare üstüne gelince seçimi buraya al: klavye ve fare aynı vurguyu paylaşır.
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button.IsInteractable() && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
        }

        public void OnSelect(BaseEventData eventData)
        {
            selected = true;
            Show(true, false);
            if (hoverImage != null) hoverImage.rectTransform.DOScale(1f, 0.12f).From(popScale).SetUpdate(true).SetLink(gameObject);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            selected = false;
            release?.Kill();
            Show(false, false);
        }

        public void OnPointerDown(PointerEventData eventData) { if (button.IsInteractable()) Show(false, true); }

        public void OnPointerUp(PointerEventData eventData) => Show(selected, false);

        public void OnSubmit(BaseEventData eventData)
        {
            if (!button.IsInteractable()) return;
            Show(false, true);
            release?.Kill();
            release = DOVirtual.DelayedCall(pressedHold, () => Show(selected, false), true).SetLink(gameObject);
        }

        private void Show(bool hover, bool pressed)
        {
            if (hoverImage != null) hoverImage.enabled = hover && !pressed;
            if (pressedImage != null) pressedImage.enabled = pressed;
        }
    }
}
