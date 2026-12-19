using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>K1 dönüşü: elde buruşuk fatura belirir, kısa beklenir, çöp kutusuna yay çizerek atılır.</summary>
    public sealed class TrashThrowEffect : SequenceEffect
    {
        [SerializeField] private Transform bill;
        [SerializeField] private Transform handPoint;
        [SerializeField] private Transform trash;
        [SerializeField] private AudioSource thudSound;
        [SerializeField] private float holdSeconds = 0.9f;
        [SerializeField] private float arcHeight = 0.5f;
        [SerializeField] private float throwSeconds = 0.6f;

        private void Awake()
        {
            if (bill == null) Debug.LogError($"{name}: bill atanmamış", this);
            if (handPoint == null) Debug.LogError($"{name}: handPoint atanmamış", this);
            if (trash == null) Debug.LogError($"{name}: trash atanmamış", this);
            if (thudSound == null) Debug.LogError($"{name}: thudSound atanmamış", this);
        }

        private void OnDisable()
        {
            if (bill != null) bill.DOKill();
        }

        public override IEnumerator Run()
        {
            if (bill == null || handPoint == null || trash == null) yield break;
            bill.DOKill();
            bill.position = handPoint.position;
            bill.gameObject.SetActive(true);
            yield return new WaitForSeconds(holdSeconds);
            yield return bill.DOJump(trash.position, arcHeight, 1, throwSeconds).SetEase(Ease.Linear)
                .SetLink(bill.gameObject).WaitForCompletion();
            if (thudSound != null) thudSound.Play();
            bill.gameObject.SetActive(false);
        }
    }
}
