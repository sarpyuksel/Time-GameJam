using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// K3 kazma aracı. Yatay veya aşağı yönde OverlapBox ile IDiggable yüzeylere vurur.
    /// </summary>
    public sealed class PickaxeTool : MonoBehaviour
    {
        [SerializeField] private InputActionReference digAction;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private Transform facingSource;
        [SerializeField] private Transform visual;
        [SerializeField] private float reach = 1.4f;
        [SerializeField] private Vector2 hitBoxSize = new Vector2(1.4f, 1.4f);
        [SerializeField] private LayerMask diggableMask;
        [SerializeField] private float cooldown = 0.35f;
        [SerializeField] private float digPower = 1f;
        [SerializeField] private float swingAngle = 65f;
        [SerializeField] private float swingDuration = 0.16f;
        [SerializeField] private float swingPunchDistance = 0.25f;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private AudioCueSO swingSfx;
        [SerializeField] private UnityEvent onSwing;

        private readonly Collider2D[] hitResults = new Collider2D[8];
        private float nextDigTime;
        private Vector3 visualRestPos;
        private Quaternion visualRestRot;
        private Sequence swingSeq;

        public bool HasActionBinding => digAction != null && digAction.action != null;

        private void Awake()
        {
            if (digAction == null) Debug.LogWarning($"{name}: digAction atanmamış (testte C3DebugMover E/LMB kullanabilir)", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (facingSource == null) Debug.LogError($"{name}: facingSource atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);

            if (visual != null)
            {
                visualRestPos = visual.localPosition;
                visualRestRot = visual.localRotation;
            }
        }

        private void OnEnable()
        {
            if (HasActionBinding)
            {
                digAction.action.Enable();
                digAction.action.performed += OnDigPerformed;
            }
        }

        private void OnDisable()
        {
            if (HasActionBinding) digAction.action.performed -= OnDigPerformed;
            KillSwing();
        }

        public void TryDig(bool aimDown)
        {
            if (inputLock != null && inputLock.IsLocked) return;
            if (Time.time < nextDigTime) return;

            nextDigTime = Time.time + cooldown;

            float facingSign = (facingSource != null && facingSource.lossyScale.x < 0f) ? -1f : 1f;
            Vector2 dir = aimDown ? Vector2.down : new Vector2(facingSign, 0f);
            Vector2 hitCenter = (Vector2)transform.position + dir * reach;

            PlaySwingVisual(aimDown, facingSign);
            if (swingSfx != null && playSfx != null) playSfx.Raise(swingSfx);
            onSwing?.Invoke();

            IDiggable target = PickClosestDiggable(hitCenter);
            if (target != null) target.Dig(hitCenter, digPower);
        }

        private void OnDigPerformed(InputAction.CallbackContext _) => TryDig(false);

        private IDiggable PickClosestDiggable(Vector2 center)
        {
            var filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = diggableMask,
                useTriggers = true
            };
            int count = Physics2D.OverlapBox(center, hitBoxSize, 0f, filter, hitResults);
            IDiggable best = null;
            float bestDistSq = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider2D col = hitResults[i];
                if (col == null) continue;
                if (!col.TryGetComponent(out IDiggable diggable))
                {
                    if (col.attachedRigidbody == null || !col.attachedRigidbody.TryGetComponent(out diggable))
                        continue;
                }

                float distSq = ((Vector2)col.ClosestPoint(center) - center).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = diggable;
                }
            }
            return best;
        }

        private void PlaySwingVisual(bool aimDown, float facingSign)
        {
            if (visual == null) return;
            KillSwing();

            float targetZ = aimDown ? -swingAngle * 1.3f : -swingAngle * facingSign;
            Vector3 punch = aimDown
                ? Vector3.down * swingPunchDistance
                : Vector3.right * (facingSign * swingPunchDistance);

            swingSeq = DOTween.Sequence().SetLink(visual.gameObject);
            swingSeq.Append(visual.DOLocalRotate(new Vector3(0f, 0f, targetZ), swingDuration * 0.45f).SetEase(Ease.OutQuad));
            swingSeq.Join(visual.DOPunchPosition(punch, swingDuration, 1, 0f));
            swingSeq.Append(visual.DOLocalRotate(visualRestRot.eulerAngles, swingDuration * 0.55f).SetEase(Ease.InQuad));
        }

        private void KillSwing()
        {
            if (swingSeq != null) { swingSeq.Kill(); swingSeq = null; }
            if (visual == null) return;
            visual.localPosition = visualRestPos;
            visual.localRotation = visualRestRot;
        }
    }
}
