using DG.Tweening;
using Jam.Core.Interaction;
using UnityEngine;

// Not: namespace "Jam.Office3D.Debug" olsaydı modüldeki tüm "Debug.Log" çağrıları bu namespace'e çözülürdü.
namespace Jam.Office3D.Diagnostics
{
    /// <summary>Sandbox test objesi: her zaman etkileşime açık, basılınca zıplar ve Console'a yazar.</summary>
    public sealed class DebugInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "[E] Test";
        [SerializeField] private float punchStrength = 0.15f;
        [SerializeField] private float punchDuration = 0.25f;

        private Vector3 restScale;

        public string Prompt => prompt;

        private void Awake()
        {
            restScale = transform.localScale;
        }

        public bool CanInteract(GameObject interactor) => true;

        public void Interact(GameObject interactor)
        {
            Debug.Log($"[DebugInteractable] {name} ← {interactor.name}", this);
            transform.DOKill();
            transform.localScale = restScale;
            transform.DOPunchScale(Vector3.one * punchStrength, punchDuration).SetLink(gameObject);
        }
    }
}
