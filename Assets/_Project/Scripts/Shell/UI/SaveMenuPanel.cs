using System;
using Jam.Core.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Ana menüdeki Kayıt çekmecesinin paneli: kayıt varsa "kaldığın yer" + Devam Et, yoksa boş yazısı. Yazılar Inspector'da
    /// (beat başına etiket). Devam Et → ContinueChosen (MainMenuController yeni oyunu kayıttan başlatır); Geri/Esc → Closed.
    /// </summary>
    public sealed class SaveMenuPanel : MonoBehaviour
    {
        [Serializable]
        private struct BeatLabel
        {
            public StoryBeat beat;
            public string label;
        }

        [SerializeField] private TMP_Text infoLabel;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button backButton;
        [TextArea] [SerializeField] private string emptyText;
        [Tooltip("{0} = kayıtlı noktanın etiketi.")]
        [TextArea] [SerializeField] private string savedFormat;
        [SerializeField] private BeatLabel[] labels;

        public event Action ContinueChosen;
        public event Action Closed;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            if (infoLabel == null || continueButton == null || backButton == null) Debug.LogError($"{name}: UI referansları eksik", this);
            if (continueButton != null) continueButton.onClick.AddListener(() => ContinueChosen?.Invoke());
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            bool has = SaveSlot.HasSave;
            if (infoLabel != null) infoLabel.text = has ? string.Format(savedFormat, LabelOf(SaveSlot.Load())) : emptyText;
            gameObject.SetActive(true);
            if (continueButton != null) continueButton.gameObject.SetActive(has);
            Selectable first = has ? continueButton : backButton;
            if (first != null) first.Select();
        }

        public void Close()
        {
            if (!IsOpen) return;
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        public void Lock()
        {
            if (continueButton != null) continueButton.interactable = false;
            if (backButton != null) backButton.interactable = false;
        }

        private string LabelOf(StoryBeat beat)
        {
            if (labels != null)
                foreach (BeatLabel entry in labels)
                    if (entry.beat == beat) return entry.label;
            return beat.ToString();
        }
    }
}
