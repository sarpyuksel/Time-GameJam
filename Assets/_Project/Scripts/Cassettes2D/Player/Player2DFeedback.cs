using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Controller'ın Jumped/Landed olaylarını dinler, yalnızca görsel tepki verir (B-01).
    /// Controller'a geri referans vermez.
    /// </summary>
    public sealed class Player2DFeedback : MonoBehaviour
    {
        [SerializeField] private Player2DController controller;
        [SerializeField] private Transform visual;
        [SerializeField] private SpriteRenderer spriteRenderer;

        [SerializeField] private Vector3 jumpStretch = new Vector3(0.85f, 1.2f, 1f);
        [SerializeField] private Vector3 landSquash = new Vector3(1.25f, 0.8f, 1f);
        [SerializeField] private float stretchDuration = 0.08f;
        [SerializeField] private float recoverDuration = 0.14f;
        [Tooltip("Opsiyonel: zıplarken ve inerken ayaklardan çıkan toz (sahnede paylaşılan FX_Dust).")]
        [SerializeField] private FxBurst dust;
        [Tooltip("Ayakların merkeze göre konumu (kapsül 1.5 boy → -0.75).")]
        [SerializeField] private float feetOffset = -0.75f;

        private void Awake()
        {
            if (controller == null) Debug.LogError($"{name}: Player2DController atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: Visual Transform atanmamış", this);
            if (spriteRenderer == null) Debug.LogError($"{name}: SpriteRenderer atanmamış", this);
        }

        private void OnEnable()
        {
            if (controller == null) return;
            controller.Jumped += OnJumped;
            controller.Landed += OnLanded;
        }

        private void OnDisable()
        {
            if (controller != null)
            {
                controller.Jumped -= OnJumped;
                controller.Landed -= OnLanded;
            }
            if (visual != null) visual.DOKill();
        }

        private void Update()
        {
            if (controller != null && spriteRenderer != null)
                spriteRenderer.flipX = controller.Facing < 0;
        }

        private void OnJumped() { Squash(jumpStretch); Dust(); }

        private void OnLanded() { Squash(landSquash); Dust(); }

        private void Dust()
        {
            if (dust != null && controller != null) dust.Play(controller.transform.position + Vector3.up * feetOffset);
        }

        private void Squash(Vector3 peak)
        {
            if (visual == null) return;

            visual.DOKill();
            visual.localScale = Vector3.one;
            DOTween.Sequence()
                .Append(visual.DOScale(peak, stretchDuration))
                .Append(visual.DOScale(Vector3.one, recoverDuration))
                .SetLink(gameObject);
        }
    }
}
