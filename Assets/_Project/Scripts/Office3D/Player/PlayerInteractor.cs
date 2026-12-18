using Jam.Core.Events;
using Jam.Core.Interaction;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Office3D.Player
{
    /// <summary>
    /// Kameradan SphereCast atar, IInteractable bulur. Prompt'u yalnız DEĞİŞTİĞİNDE yayınlar.
    /// E'ye basılınca hedef uygunsa Interact çağırır.
    /// </summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Transform rayOrigin;
        [SerializeField] private float maxDistance = 2f;
        [SerializeField] private float radius = 0.05f;
        [SerializeField] private LayerMask interactableMask;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private StringEventSO promptChanged;
        [SerializeField] private InputLockSO inputLock;

        private IInteractable current;
        private string lastPrompt;

        private bool IsLocked => inputLock != null && inputLock.IsLocked;

        private void Awake()
        {
            if (rayOrigin == null) Debug.LogError($"{name}: rayOrigin atanmamış", this);
            if (interactAction == null) Debug.LogError($"{name}: interactAction atanmamış", this);
            if (promptChanged == null) Debug.LogError($"{name}: promptChanged atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (interactableMask.value == 0) Debug.LogError($"{name}: interactableMask boş (Interactable layer'ını seç)", this);
        }

        private void OnEnable()
        {
            if (interactAction == null) return;
            interactAction.action.Enable();
            interactAction.action.performed += OnInteractPerformed;
        }

        private void OnDisable()
        {
            if (interactAction != null) interactAction.action.performed -= OnInteractPerformed;
            current = null;
            Publish(string.Empty);
        }

        private void Update()
        {
            current = IsLocked ? null : FindTarget();
            bool usable = IsAlive(current) && current.CanInteract(gameObject);
            Publish(usable ? current.Prompt : string.Empty);
        }

        private IInteractable FindTarget()
        {
            if (rayOrigin == null) return null;
            bool hit = Physics.SphereCast(rayOrigin.position, radius, rayOrigin.forward, out RaycastHit info,
                maxDistance, interactableMask, QueryTriggerInteraction.Collide);
            return hit ? info.collider.GetComponentInParent<IInteractable>() : null;
        }

        private void OnInteractPerformed(InputAction.CallbackContext _)
        {
            if (IsLocked || !IsAlive(current) || !current.CanInteract(gameObject)) return;
            current.Interact(gameObject);
        }

        private void Publish(string prompt)
        {
            prompt ??= string.Empty;
            if (prompt == lastPrompt) return;
            lastPrompt = prompt;
            if (promptChanged != null) promptChanged.Raise(prompt);
        }

        /// <summary>Yok edilmiş bir MonoBehaviour arayüz üzerinden null görünmez; Unity null kontrolü gerekir.</summary>
        private static bool IsAlive(IInteractable target)
        {
            return target != null && !(target is Object unityObject && unityObject == null);
        }
    }
}
