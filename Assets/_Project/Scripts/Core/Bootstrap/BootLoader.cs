using Jam.Core.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Core.Bootstrap
{
    /// <summary>
    /// Hangi sahneyle Play'e basılırsa basılsın _Boot sahnesinin yüklü olmasını sağlar.
    /// Not: AfterSceneLoad, açık sahnenin Awake/OnEnable'ından SONRA çalışır. Bu yüzden sahne
    /// dinleyicileri OnEnable'da CurrentBeat'i uygulamalı ve sonraki ResetRuntime'ı da dinlemelidir.
    /// </summary>
    public static class BootLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootLoaded()
        {
            if (SceneManager.GetSceneByName(SceneNames.Boot).isLoaded) return;

            if (!Application.CanStreamedLevelBeLoaded(SceneNames.Boot))
            {
                Debug.LogError($"[BootLoader] '{SceneNames.Boot}' Build Settings'te yok. File > Build Profiles > Scene List'e ekle (index 0).");
                return;
            }
            SceneManager.LoadScene(SceneNames.Boot, LoadSceneMode.Additive);
        }
    }
}
