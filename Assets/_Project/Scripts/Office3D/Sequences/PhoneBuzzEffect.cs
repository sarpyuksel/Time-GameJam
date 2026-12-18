using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>Telefon masada titrer (SMS gelmeden hemen önce). Titreşim sesi süre boyunca çalar.</summary>
    public sealed class PhoneBuzzEffect : SequenceEffect
    {
        [SerializeField] private Transform phone;
        [SerializeField] private AudioSource buzzSound;
        [SerializeField] private float seconds = 2f;
        [SerializeField] private float strength = 0.01f;
        [SerializeField] private int vibrato = 40;

        private void Awake()
        {
            if (phone == null) Debug.LogError($"{name}: phone atanmamış", this);
            if (buzzSound == null) Debug.LogError($"{name}: buzzSound atanmamış", this);
        }

        private void OnDisable()
        {
            if (phone != null) phone.DOKill();
            if (buzzSound != null) buzzSound.Stop();
        }

        public override IEnumerator Run()
        {
            if (phone == null) yield break;
            if (buzzSound != null) buzzSound.Play();
            yield return phone.DOShakePosition(seconds, strength, vibrato).SetLink(phone.gameObject).WaitForCompletion();
            if (buzzSound != null) buzzSound.Stop();
        }
    }
}
