using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Ofis kapısının yanındaki 3 lambalı kilit paneli (S-07). Kilitlenmeyle kırmızı yanar; her kasetten dönüşte bir lamba
    /// yeşile döner (LockUnlockEffect). 3/3'te kapı açıktır ama önünde hayalet bekler.
    /// İdempotent: Return(n) beat'inde o kasetin lambası sekans oynayana kadar kırmızı kalır.
    /// </summary>
    public sealed class LockPanel : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private Renderer[] lamps;
        [SerializeField] private AudioSource clunkSound;
        [SerializeField] private StoryBeat poweredFrom = StoryBeat.A2_C1_Ready;
        [SerializeField] private Color offColor = new Color(0.08f, 0.08f, 0.08f);
        [SerializeField] private Color lockedColor = new Color(1f, 0.15f, 0.1f);
        [SerializeField] private Color openColor = new Color(0.2f, 1f, 0.35f);
        [SerializeField] private float emissionIntensity = 2f;
        [SerializeField] private float unlockPunch = 0.4f;
        [SerializeField] private float unlockSeconds = 0.5f;

        private MaterialPropertyBlock block;
        private bool powered;
        private int unlocked;

        public float UnlockSeconds => unlockSeconds;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (lamps == null || lamps.Length == 0) Debug.LogError($"{name}: lamps boş", this);
            if (clunkSound == null) Debug.LogError($"{name}: clunkSound atanmamış", this);
            lamps ??= new Renderer[0];
            block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += Sync;
            if (timeline != null) Sync(timeline.CurrentBeat);
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= Sync;
            foreach (Renderer lamp in lamps) if (lamp != null) lamp.transform.DOKill(true);
        }

        /// <summary>Kilitlenme anı: lambalar kırmızı yanar.</summary>
        public void PowerOn()
        {
            powered = true;
            Refresh();
            for (int i = 0; i < lamps.Length; i++) Punch(i);
        }

        /// <summary>count. lambaya kadar yeşil (bir kasetten dönüş).</summary>
        public void Unlock(int count)
        {
            count = Mathf.Clamp(count, 0, lamps.Length);
            if (count <= unlocked) return;
            unlocked = count;
            powered = true;
            Refresh();
            Punch(count - 1);
            if (clunkSound != null) clunkSound.Play();
        }

        private void Sync(StoryBeat beat)
        {
            if (beat >= poweredFrom) powered = true;
            else if (beat < StoryBeat.A1_Chores) powered = false;
            int completed = StoryBeats.CompletedCassettes(beat) - (IsReturnBeat(beat) ? 1 : 0);
            unlocked = Mathf.Clamp(completed, 0, lamps.Length);
            Refresh();
        }

        private static bool IsReturnBeat(StoryBeat beat)
        {
            return beat == StoryBeats.Return(CassetteId.Basketball)
                || beat == StoryBeats.Return(CassetteId.Painting)
                || beat == StoryBeats.Return(CassetteId.Archaeology);
        }

        private void Refresh()
        {
            for (int i = 0; i < lamps.Length; i++)
            {
                if (lamps[i] == null) continue;
                Color c = !powered ? offColor : i < unlocked ? openColor : lockedColor;
                lamps[i].GetPropertyBlock(block);
                block.SetColor(BaseColorId, c);
                block.SetColor(EmissionId, powered ? c * emissionIntensity : Color.black);
                lamps[i].SetPropertyBlock(block);
            }
        }

        private void Punch(int index)
        {
            if (index < 0 || index >= lamps.Length || lamps[index] == null) return;
            Transform t = lamps[index].transform;
            t.DOKill(true);
            t.DOPunchScale(t.localScale * unlockPunch, unlockSeconds).SetLink(t.gameObject);
        }
    }
}
