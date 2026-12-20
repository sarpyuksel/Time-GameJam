using System.Collections;
using Jam.Office3D.Interactables;
using UnityEngine;

namespace Jam.Office3D.Ghost
{
    /// <summary>
    /// Görevler sırasında duvarlardan gelen tıkırtı: triggers listesindeki bir görev bitince delay saniye sonra
    /// spots'tan birinde knockCount kez vurulur. İç ses tepkisi görevin kendi konuşmasındadır (gecikmeli satır).
    /// </summary>
    public sealed class KnockingSound : MonoBehaviour
    {
        [SerializeField] private ChoreInteractable[] triggers;
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip[] clips;
        [SerializeField] private Transform[] spots;
        [SerializeField] private float delay = 1.4f;
        [SerializeField] private int knockCount = 3;
        [SerializeField] private float knockGap = 0.32f;

        private void Awake()
        {
            if (source == null) Debug.LogError($"{name}: source atanmamış", this);
            if (clips == null || clips.Length == 0) Debug.LogError($"{name}: clips boş", this);
            triggers ??= new ChoreInteractable[0];
            spots ??= new Transform[0];
        }

        private void OnEnable()
        {
            foreach (ChoreInteractable chore in triggers) if (chore != null) chore.Completed.AddListener(OnCompleted);
        }

        private void OnDisable()
        {
            foreach (ChoreInteractable chore in triggers) if (chore != null) chore.Completed.RemoveListener(OnCompleted);
            StopAllCoroutines();
        }

        private void OnCompleted(ChoreInteractable chore) => StartCoroutine(Knock());

        private IEnumerator Knock()
        {
            yield return new WaitForSeconds(delay);
            if (source == null || clips == null || clips.Length == 0) yield break;
            if (spots.Length > 0)
            {
                Transform spot = spots[Random.Range(0, spots.Length)];
                if (spot != null) source.transform.position = spot.position;
            }
            for (int i = 0; i < knockCount; i++)
            {
                source.PlayOneShot(clips[Random.Range(0, clips.Length)]);
                yield return new WaitForSeconds(knockGap * Random.Range(0.85f, 1.2f));
            }
        }
    }
}
