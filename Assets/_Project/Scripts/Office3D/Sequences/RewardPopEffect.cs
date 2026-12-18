using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>Ödül (çiçek&bileklik, portre, kolye) masada "pop" ile belirir: 0 → taşarak 1 + ses.</summary>
    public sealed class RewardPopEffect : BeatGatedEffect
    {
        [SerializeField] private GameObject reward;
        [SerializeField] private AudioSource popSound;
        [SerializeField] private float popSeconds = 0.5f;
        [SerializeField] private float overshoot = 2.2f;

        private Vector3 restScale;

        protected override void Awake()
        {
            base.Awake();
            if (reward == null) { Debug.LogError($"{name}: reward atanmamış", this); return; }
            if (popSound == null) Debug.LogError($"{name}: popSound atanmamış", this);
            restScale = reward.transform.localScale;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (reward != null) reward.transform.DOKill();
        }

        public override IEnumerator Run()
        {
            if (reward == null) yield break;
            reward.transform.DOKill();
            reward.transform.localScale = Vector3.zero;
            reward.SetActive(true);
            if (popSound != null) popSound.Play();
            yield return reward.transform.DOScale(restScale, popSeconds).SetEase(Ease.OutBack, overshoot)
                .SetLink(reward).WaitForCompletion();
        }

        protected override void SetFinal(bool on)
        {
            if (reward == null) return;
            reward.transform.DOKill();
            reward.transform.localScale = restScale;
            reward.SetActive(on);
        }
    }
}
