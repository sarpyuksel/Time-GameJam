using System.Collections;
using DG.Tweening;
using Jam.Office3D.Director;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>
    /// Kilitlenme anı (S-07): asansör kapıları çarparak kapanır, kamera sarsılır, ışıklar titreyip kısa süre söner,
    /// kilit paneli kırmızı yanar. Kimin yaptığı belli değildir (hayalet ipucu yalnız Fear evresindeki adım/siluettir).
    /// </summary>
    public sealed class LockdownEffect : SequenceEffect
    {
        [SerializeField] private ElevatorDoors elevatorDoors;
        [SerializeField] private LockPanel lockPanel;
        [SerializeField] private AudioSource slamSound;
        [SerializeField] private Transform shakeTarget;
        [SerializeField] private Light[] lights;
        [SerializeField] private float shakeSeconds = 0.45f;
        [SerializeField] private float shakeStrength = 0.05f;
        [SerializeField] private int shakeVibrato = 25;
        [SerializeField] private int blinkCount = 5;
        [SerializeField] private float blinkSeconds = 0.06f;
        [SerializeField] private float blackoutSeconds = 0.9f;
        [SerializeField] private float holdSeconds = 0.6f;

        private float[] baseIntensities;

        private void Awake()
        {
            if (elevatorDoors == null) Debug.LogError($"{name}: elevatorDoors atanmamış", this);
            if (lockPanel == null) Debug.LogError($"{name}: lockPanel atanmamış", this);
            if (slamSound == null) Debug.LogError($"{name}: slamSound atanmamış", this);
            if (shakeTarget == null) Debug.LogError($"{name}: shakeTarget atanmamış", this);
            lights ??= new Light[0];
        }

        private void OnDisable()
        {
            if (shakeTarget != null) shakeTarget.DOKill(true);
            RestoreLights();
        }

        public override IEnumerator Run()
        {
            if (slamSound != null) slamSound.Play();
            if (elevatorDoors != null) elevatorDoors.Close(false);
            if (shakeTarget != null)
            {
                shakeTarget.DOKill(true);
                shakeTarget.DOShakePosition(shakeSeconds, shakeStrength, shakeVibrato).SetLink(shakeTarget.gameObject);
            }

            CaptureLights();
            for (int i = 0; i < blinkCount; i++)
            {
                ScaleLights(0f);
                yield return new WaitForSeconds(blinkSeconds);
                ScaleLights(1f);
                yield return new WaitForSeconds(blinkSeconds);
            }
            ScaleLights(0f);
            yield return new WaitForSeconds(blackoutSeconds);
            RestoreLights();

            if (lockPanel != null) lockPanel.PowerOn();
            yield return new WaitForSeconds(holdSeconds);
        }

        private void CaptureLights()
        {
            baseIntensities = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++) baseIntensities[i] = lights[i] != null ? lights[i].intensity : 0f;
        }

        private void ScaleLights(float scale)
        {
            if (baseIntensities == null) return;
            for (int i = 0; i < lights.Length; i++) if (lights[i] != null) lights[i].intensity = baseIntensities[i] * scale;
        }

        private void RestoreLights()
        {
            ScaleLights(1f);
            baseIntensities = null;
        }
    }
}
