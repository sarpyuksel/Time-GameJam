using System.Collections;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// SceneFlowController'ın geçiş adımları (coroutine): VHS kapat/aç, ofisi aç, kasete gir (§7.1), kasetten dön (§7.2).
    /// Kilit ve "tek geçiş" kuralı çağıranda kalır.
    /// </summary>
    internal sealed class FlowSteps
    {
        private readonly TimelineStateSO timeline;
        private readonly VhsTransition vhs;
        private readonly BoolEventSO officeActiveChanged;
        private readonly FloatEventSO timeWarp;
        private readonly AudioCueEventSO playMusic;

        public FlowSteps(TimelineStateSO timeline, VhsTransition vhs, BoolEventSO officeActiveChanged,
                         FloatEventSO timeWarp, AudioCueEventSO playMusic)
        {
            this.timeline = timeline;
            this.vhs = vhs;
            this.officeActiveChanged = officeActiveChanged;
            this.timeWarp = timeWarp;
            this.playMusic = playMusic;
        }

        public IEnumerator Insert() => SceneOps.Wait(vhs != null ? vhs.PlayInsert() : null);

        public IEnumerator Reveal(AudioCueSO music)
        {
            if (playMusic != null) playMusic.Raise(music);
            yield return SceneOps.Wait(vhs != null ? vhs.PlayReveal() : null);
        }

        public IEnumerator OpenOffice()
        {
            yield return SceneOps.Load(SceneNames.Office);
            SceneOps.SetActive(SceneNames.Office);
            if (officeActiveChanged != null) officeActiveChanged.Raise(true);
        }

        /// <summary>§7.1: kar + pitch düşer → ofis askıya → kaset additive + aktif → Playing(n) → müzik + açılış → pitch normal.</summary>
        public IEnumerator EnterCassette(CassetteDefinitionSO cassette, float warpPitch)
        {
            if (timeWarp != null) timeWarp.Raise(warpPitch);
            yield return Insert();
            if (officeActiveChanged != null) officeActiveChanged.Raise(false);
            yield return SceneOps.Load(cassette.SceneName);
            SceneOps.SetActive(cassette.SceneName);
            timeline.AdvanceTo(StoryBeats.Playing(cassette.Id));
            yield return Reveal(cassette.Music);
            if (timeWarp != null) timeWarp.Raise(1f);
        }

        /// <summary>§7.2: geri sarma → kaset boşalır → ofis (yüklü değilse yüklenir) aktif → Return(n) → açılış.</summary>
        public IEnumerator ReturnFromCassette(CassetteDefinitionSO cassette, AudioCueSO officeMusic)
        {
            yield return SceneOps.Wait(vhs != null ? vhs.PlayRewind() : null);
            string cassetteScene = SceneOps.CassetteSceneOrActive(cassette);
            if (cassetteScene != null) yield return SceneOps.Unload(cassetteScene);

            // Ofis yeni yüklenecekse beat önce ilerlesin: ofis açılırken doğrudan dönüş hâliyle kurulur.
            bool officeWasLoaded = SceneOps.IsLoaded(SceneNames.Office);
            if (!officeWasLoaded) timeline.AdvanceTo(StoryBeats.Return(cassette.Id));
            yield return OpenOffice();
            if (officeWasLoaded) timeline.AdvanceTo(StoryBeats.Return(cassette.Id));
            yield return Reveal(officeMusic);
        }
    }
}
