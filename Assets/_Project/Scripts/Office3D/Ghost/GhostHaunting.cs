using System.Collections;
using UnityEngine;

namespace Jam.Office3D.Ghost
{
    /// <summary>
    /// Fear evresi: rastgele aralıklarla ışık titrer, oyuncunun ARKASINDAN adım sesi gelir, koridorda siluet kısa belirir.
    /// Oyuncu siluete doğrudan bakarsa siluet hemen kaybolur (ART_DIRECTION: yalnız periferide).
    /// GhostController enabled'ı yönetir; kapanınca her şey sıfırlanır.
    /// </summary>
    public sealed class GhostHaunting : MonoBehaviour
    {
        [SerializeField] private GameObject visual;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Transform playerCamera;
        [SerializeField] private AudioSource stepsSource;
        [SerializeField] private AudioClip[] stepClips;
        [SerializeField] private Light[] flickerLights;
        [SerializeField] private Vector2 intervalSeconds = new Vector2(8f, 18f);
        [SerializeField] private float visibleSeconds = 1f;
        [SerializeField] private float minVisibleSeconds = 0.15f;
        [SerializeField, Range(0f, 1f)] private float lookAwayDot = 0.85f;
        [SerializeField] private float stepsBehindDistance = 2.5f;
        [SerializeField] private int stepCount = 4;
        [SerializeField] private float stepInterval = 0.5f;
        [SerializeField] private int blinkCount = 3;
        [SerializeField] private float blinkSeconds = 0.07f;
        [SerializeField, Range(0f, 1f)] private float blinkDim = 0.1f;

        private float[] baseIntensities;

        private void Awake()
        {
            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            if (spawnPoints == null || spawnPoints.Length == 0) Debug.LogError($"{name}: spawnPoints boş", this);
            if (playerCamera == null) Debug.LogError($"{name}: playerCamera atanmamış", this);
            if (stepsSource == null) Debug.LogError($"{name}: stepsSource atanmamış", this);
            if (stepClips == null || stepClips.Length == 0) Debug.LogError($"{name}: stepClips boş", this);
            flickerLights ??= new Light[0];
        }

        private void OnEnable() => StartCoroutine(Loop());

        private void OnDisable()
        {
            StopAllCoroutines();
            if (visual != null) visual.SetActive(false);
            if (stepsSource != null) stepsSource.Stop();
            RestoreLights();
        }

        private IEnumerator Loop()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(intervalSeconds.x, intervalSeconds.y));
                StartCoroutine(Steps());
                yield return Blink();
                yield return Appear();
            }
        }

        private IEnumerator Appear()
        {
            if (visual == null || spawnPoints.Length == 0 || playerCamera == null) yield break;
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            visual.transform.SetPositionAndRotation(point.position, point.rotation);
            visual.SetActive(true);
            float shown = 0f;
            while (shown < visibleSeconds)
            {
                shown += Time.deltaTime;
                Vector3 toGhost = (visual.transform.position - playerCamera.position).normalized;
                if (shown > minVisibleSeconds && Vector3.Dot(playerCamera.forward, toGhost) > lookAwayDot) break;
                yield return null;
            }
            visual.SetActive(false);
        }

        private IEnumerator Steps()
        {
            if (stepsSource == null || stepClips.Length == 0 || playerCamera == null) yield break;
            Vector3 behind = -playerCamera.forward;
            behind.y = 0f;
            stepsSource.transform.position = playerCamera.position + behind.normalized * stepsBehindDistance;
            for (int i = 0; i < stepCount; i++)
            {
                stepsSource.PlayOneShot(stepClips[Random.Range(0, stepClips.Length)]);
                yield return new WaitForSeconds(stepInterval);
            }
        }

        private IEnumerator Blink()
        {
            baseIntensities = new float[flickerLights.Length];
            for (int i = 0; i < flickerLights.Length; i++) baseIntensities[i] = flickerLights[i] != null ? flickerLights[i].intensity : 0f;
            for (int n = 0; n < blinkCount; n++)
            {
                SetLights(blinkDim);
                yield return new WaitForSeconds(blinkSeconds);
                SetLights(1f);
                yield return new WaitForSeconds(blinkSeconds);
            }
            baseIntensities = null;
        }

        private void SetLights(float scale)
        {
            for (int i = 0; i < flickerLights.Length; i++) if (flickerLights[i] != null) flickerLights[i].intensity = baseIntensities[i] * scale;
        }

        private void RestoreLights()
        {
            if (baseIntensities != null) SetLights(1f);
            baseIntensities = null;
        }
    }
}
