using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kasetin sonu (B-04). Aktif ödüle değince: input kilitlenir → ödül pop + ses → 2D hayalet onayı → kilit açılır →
    /// EVT_CassetteCompleted(cassette) bir kez. K1'de ödül, pota başarısında Activate() ile belirir.
    /// Trigger collider bu objede olmalı.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class CassetteGoal : MonoBehaviour
    {
        [SerializeField] private CassetteDefinitionSO cassette;
        [SerializeField] private CassetteEventSO cassetteCompleted;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private Ghost2D ghost;
        [SerializeField] private GameObject rewardVisual;
        [SerializeField] private bool startActive = true;
        [SerializeField] private float popDuration = 0.35f;
        [SerializeField] private AudioCueSO collectSfx;
        [Tooltip("Opsiyonel: ödül alınınca çalan kutlama sesi (alkış, düdük).")]
        [SerializeField] private AudioCueSO celebrationSfx;
        [Tooltip("Opsiyonel: ödül alınınca patlayan konfeti (Play On Awake kapalı).")]
        [SerializeField] private ParticleSystem[] celebration;
        [Tooltip("Opsiyonel: kaset sonu ekranı (hayaletin sözleri + İlerle). Kapanınca kaset biter.")]
        [SerializeField] private CassetteEndScreen endScreen;
        [Tooltip("Hayalet belirip başını salladıktan kaç sn sonra kaset sonu ekranı açılır.")]
        [SerializeField] private float endScreenDelay = 1.2f;
        [SerializeField] private AudioCueEventSO playSfx;

        private bool active;
        private bool collected;
        private Coroutine collectRoutine;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;

            if (cassette == null) Debug.LogError($"{name}: CassetteDefinitionSO atanmamış", this);
            if (cassetteCompleted == null) Debug.LogError($"{name}: EVT_CassetteCompleted atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: InputLockSO atanmamış", this);
            if (ghost == null) Debug.LogError($"{name}: Ghost2D atanmamış", this);
            if (rewardVisual == null) Debug.LogError($"{name}: rewardVisual atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);

            active = startActive;
            if (rewardVisual != null) rewardVisual.SetActive(startActive);
        }

        private void OnDisable()
        {
            // Sahne kapanırken yarıda kaldıysa kilidi bırak.
            if (collectRoutine != null && inputLock != null) inputLock.Release(this);
            collectRoutine = null;
        }

        /// <summary>Ödülü görünür ve alınabilir yapar (K1: basket olunca ShotClock çağırır).</summary>
        public void Activate()
        {
            if (active) return;
            active = true;
            if (rewardVisual == null) return;

            rewardVisual.SetActive(true);
            Transform t = rewardVisual.transform;
            Vector3 scale = t.localScale;
            t.localScale = Vector3.zero;
            t.DOScale(scale, popDuration).SetEase(Ease.OutBack).SetLink(rewardVisual);
        }

        private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);

        // Ödül, oyuncu zaten üstündeyken açılırsa da alınsın.
        private void OnTriggerStay2D(Collider2D other) => TryCollect(other);

        private void TryCollect(Collider2D other)
        {
            if (!active || collected) return;
            if (!PlayerRespawner.TryFrom(other, out PlayerRespawner respawner) || respawner.IsDying) return;

            collected = true;
            collectRoutine = StartCoroutine(CollectRoutine());
        }

        private IEnumerator CollectRoutine()
        {
            if (inputLock != null) inputLock.Acquire(this);

            if (rewardVisual != null)
                rewardVisual.transform.DOPunchScale(Vector3.one * 0.4f, popDuration, 6, 0.6f).SetLink(rewardVisual);
            if (collectSfx != null && playSfx != null) playSfx.Raise(collectSfx);
            Celebrate();

            Tween approval = ghost != null ? ghost.PlayApproval() : null;
            if (endScreen != null)
            {
                yield return new WaitForSeconds(endScreenDelay); // hayalet belirip başını sallasın, sonra konuşsun
                yield return endScreen.Show(cassette);
            }
            if (approval != null && approval.IsActive()) yield return approval.WaitForCompletion();
            else if (approval == null && endScreen == null) yield return new WaitForSeconds(popDuration);

            if (inputLock != null) inputLock.Release(this);
            collectRoutine = null;
            if (cassetteCompleted != null) cassetteCompleted.Raise(cassette);
        }

        private void Celebrate()
        {
            if (celebrationSfx != null && playSfx != null) playSfx.Raise(celebrationSfx);
            if (celebration == null) return;
            for (int i = 0; i < celebration.Length; i++)
                if (celebration[i] != null) celebration[i].Play(true);
        }
    }
}
