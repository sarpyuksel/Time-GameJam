using System.Collections;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>K2 dönüşü: renkli dünyadan gri Excel ekranına SERT geçiş. Objeleri anında aç/kapatır, ekran ışığı kısa parlar.</summary>
    public sealed class ScreenCutEffect : SequenceEffect
    {
        [SerializeField] private GameObject[] hide;
        [SerializeField] private GameObject[] show;
        [SerializeField] private Light flashLight;
        [SerializeField] private AudioSource cutSound;
        [SerializeField] private float flashIntensity = 3f;
        [SerializeField] private float flashSeconds = 0.12f;
        [SerializeField] private float holdSeconds = 0.8f;

        private void Awake()
        {
            if (show == null || show.Length == 0) Debug.LogError($"{name}: show boş", this);
            if (cutSound == null) Debug.LogError($"{name}: cutSound atanmamış", this);
        }

        public override IEnumerator Run()
        {
            if (cutSound != null) cutSound.Play();
            Set(hide, false);
            Set(show, true);
            if (flashLight != null)
            {
                bool wasEnabled = flashLight.enabled;
                float baseIntensity = flashLight.intensity;
                flashLight.intensity = flashIntensity;
                flashLight.enabled = true;
                yield return new WaitForSeconds(flashSeconds);
                flashLight.intensity = baseIntensity;
                flashLight.enabled = wasEnabled;
            }
            yield return new WaitForSeconds(holdSeconds);
        }

        private static void Set(GameObject[] targets, bool active)
        {
            if (targets == null) return;
            foreach (GameObject t in targets) if (t != null) t.SetActive(active);
        }
    }
}
