using DG.Tweening;
using Jam.Core.Interaction;
using UnityEngine;

namespace Jam.Office3D.Interactables
{
    /// <summary>
    /// Ofisteki etkileşimli objelerin ortak tabanı: Inspector'dan gelen prompt ve basılınca küçük bir "punch" geri bildirimi.
    /// Alt sınıflar CanInteract ve OnInteract'ı yazar.
    /// </summary>
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt;
        [SerializeField] private float punchStrength = 0.08f;
        [SerializeField] private float punchDuration = 0.25f;

        private Vector3 restScale;

        public string Prompt => prompt;

        protected virtual void Awake()
        {
            restScale = transform.localScale;
            if (string.IsNullOrEmpty(prompt)) Debug.LogError($"{name}: prompt boş", this);
        }

        public abstract bool CanInteract(GameObject interactor);

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            transform.DOKill();
            transform.localScale = restScale;
            transform.DOPunchScale(restScale * punchStrength, punchDuration).SetLink(gameObject);
            OnInteract(interactor);
        }

        protected abstract void OnInteract(GameObject interactor);

        protected virtual void OnDisable()
        {
            transform.DOKill();
            transform.localScale = restScale;
        }
    }
}
