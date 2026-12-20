using System;
using DG.Tweening;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Office3D.Interactables
{
    /// <summary>
    /// Perde 1'in monoton görevleri (mühür → su → yazıcı). Yalnız A1_Chores'ta ve bir kez yapılır;
    /// "requires" doluysa önce o görev bitmelidir (sıra).
    /// Bitince soluklaşır ve OfficeDirector'a UnityEvent ile bildirir (aynı sahne, ARCHITECTURE §6.1).
    /// </summary>
    public sealed class ChoreInteractable : InteractableBase
    {
        [Serializable] public sealed class ChoreEvent : UnityEvent<ChoreInteractable> { }

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private string conversationId;
        [SerializeField] private ChoreInteractable requires;
        [SerializeField] private Renderer[] fadeRenderers;
        [SerializeField] private Color doneTint = new Color(0.45f, 0.45f, 0.5f);
        [SerializeField] private float fadeDuration = 0.6f;
        [SerializeField] private ChoreEvent completed = new ChoreEvent();

        private MaterialPropertyBlock block;

        public bool IsDone { get; private set; }
        public string ConversationId => conversationId;
        public ChoreEvent Completed => completed;

        protected override void Awake()
        {
            base.Awake();
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (string.IsNullOrEmpty(conversationId)) Debug.LogError($"{name}: conversationId boş", this);
            block = new MaterialPropertyBlock();
        }

        public override bool CanInteract(GameObject interactor)
        {
            return !IsDone && timeline != null && timeline.CurrentBeat == StoryBeat.A1_Chores && (requires == null || requires.IsDone);
        }

        protected override void OnInteract(GameObject interactor)
        {
            MarkDone(fadeDuration);
            completed.Invoke(this);
        }

        /// <summary>Görev bitti görünümü. Director, Perde 1 geçildiyse (beat > A1_Chores) anında çağırır.</summary>
        public void MarkDone(float duration)
        {
            IsDone = true;
            if (fadeRenderers == null) return;
            foreach (Renderer r in fadeRenderers)
            {
                if (r == null) continue;
                Color start = r.sharedMaterial != null && r.sharedMaterial.HasProperty(BaseColorId)
                    ? r.sharedMaterial.GetColor(BaseColorId)
                    : Color.white;
                Renderer target = r;
                DOTween.To(() => start, c => SetColor(target, c), doneTint, duration).SetLink(gameObject);
            }
        }

        private void SetColor(Renderer target, Color color)
        {
            target.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            target.SetPropertyBlock(block);
        }
    }
}
