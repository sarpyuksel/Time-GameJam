using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Shell
{
    /// <summary>Additive sahne yükleme/boşaltma yardımcıları (coroutine). Sahne adları SceneNames / CassetteDefinitionSO'dan gelir.</summary>
    internal static class SceneOps
    {
        public static bool IsLoaded(string sceneName) =>
            !string.IsNullOrEmpty(sceneName) && SceneManager.GetSceneByName(sceneName).isLoaded;

        public static IEnumerator Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName) || IsLoaded(sceneName)) yield break;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[SceneFlow] '{sceneName}' Build Settings'te yok (File > Build Profiles > Scene List).");
                yield break;
            }
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        public static IEnumerator Unload(string sceneName)
        {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (!scene.isLoaded) yield break;
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        public static void SetActive(string sceneName)
        {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (scene.isLoaded) SceneManager.SetActiveScene(scene);
        }

        /// <summary>
        /// Kaset sahnesi yüklü değilse (kaset bir Sandbox sahnesinden test ediliyorsa) aktif sahnenin adı;
        /// o da _Boot / ofis / menü ise null.
        /// </summary>
        public static string CassetteSceneOrActive(CassetteDefinitionSO cassette)
        {
            if (cassette != null && IsLoaded(cassette.SceneName)) return cassette.SceneName;
            string active = SceneManager.GetActiveScene().name;
            return active == SceneNames.Boot || active == SceneNames.Office || active == SceneNames.MainMenu ? null : active;
        }

        /// <summary>Tween'i bekler; null ise beklemeden geçer (ör. VHS atanmamış).</summary>
        public static IEnumerator Wait(Tween tween)
        {
            if (tween != null && tween.IsActive()) yield return tween.WaitForCompletion();
        }
    }
}
