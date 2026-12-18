using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 Zirve odasının şut saati (B-05). StartClock ile 00:24'ten geri sayar, son 5 sn tik sesi.
    /// 0 olursa oyuncu ölür ve oda baştan başlar (saat respawn'da yeniden başlar).
    /// OnScored: saat kalan süreden bağımsız "00:01"de donar, buzzer + kalabalık, ödül belirir.
    /// </summary>
    public sealed class ShotClock : MonoBehaviour, IRoomResettable
    {
        [Tooltip("Kaset sahnesindeki HUD canvas'ında (Overlay, Sort Order 50).")]
        [SerializeField] private TMP_Text display;
        [SerializeField] private float startSeconds = 24f;
        [SerializeField] private string format = "00:{0:00}";
        [Tooltip("Basket olunca donup kalacağı saniye (temanın \"son saniye\" anı).")]
        [SerializeField] private int scoredDisplaySeconds = 1;
        [SerializeField] private int tickFromSeconds = 5;
        [SerializeField] private AudioCueSO tickSfx;
        [SerializeField] private AudioCueSO buzzerSfx;
        [SerializeField] private AudioCueSO crowdSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private PlayerRespawner respawner;
        [SerializeField] private CassetteGoal goal;

        private Coroutine countdown;
        private float remaining;
        private bool armed;   // oda en az bir kez başladı: ölümden sonra saat kendiliğinden yeniden başlar
        private bool scored;
        private int lastShown = -1;

        private void Awake()
        {
            if (display == null) Debug.LogError($"{name}: display TMP_Text atanmamış", this);
            if (respawner == null) Debug.LogError($"{name}: PlayerRespawner atanmamış", this);
            if (goal == null) Debug.LogError($"{name}: CassetteGoal atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);
            Rewind();
        }

        private void OnEnable()
        {
            if (respawner != null) respawner.Respawned += OnRespawned;
        }

        private void OnDisable()
        {
            if (respawner != null) respawner.Respawned -= OnRespawned;
            StopCountdown();
            if (display != null) display.transform.DOKill();
        }

        /// <summary>Room 3'ün onEntered'ına bağlanır. Çalışıyorsa ya da basket olduysa yok sayılır.</summary>
        public void StartClock()
        {
            if (scored || countdown != null) return;
            if (remaining <= 0f) Rewind(); // ShotClock oda resettables'ına eklenmemişse de sonsuz ölüm döngüsü olmasın
            armed = true;
            countdown = StartCoroutine(Countdown());
        }

        /// <summary>BasketHoop.onScored'a bağlanır.</summary>
        public void OnScored()
        {
            if (scored) return;
            scored = true;
            StopCountdown();
            Show(scoredDisplaySeconds);
            if (display != null) display.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 8, 0.5f).SetLink(gameObject);
            Play(buzzerSfx);
            Play(crowdSfx);
            if (goal != null) goal.Activate();
        }

        public void ResetRoom()
        {
            if (scored) return; // basketten sonra ölünse de saat 00:01'de kalır, ödül açık kalır
            StopCountdown();
            Rewind();
        }

        private void OnRespawned()
        {
            if (armed && !scored) StartClock();
        }

        private IEnumerator Countdown()
        {
            while (remaining > 0f)
            {
                yield return null;
                remaining = Mathf.Max(0f, remaining - Time.deltaTime);
                int shown = Mathf.CeilToInt(remaining);
                if (shown != lastShown && shown > 0 && shown <= tickFromSeconds) Play(tickSfx);
                Show(shown);
            }

            countdown = null;
            Play(buzzerSfx);
            if (respawner != null) respawner.Kill();
        }

        private void Rewind()
        {
            remaining = startSeconds;
            Show(Mathf.CeilToInt(startSeconds));
        }

        private void StopCountdown()
        {
            if (countdown == null) return;
            StopCoroutine(countdown);
            countdown = null;
        }

        private void Show(int seconds)
        {
            lastShown = seconds;
            if (display != null) display.text = string.Format(format, seconds);
        }

        private void Play(AudioCueSO cue)
        {
            if (cue != null && playSfx != null) playSfx.Raise(cue);
        }
    }
}
