using TMPro;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Tutorial satırı: soldaki tuş çipleri (şablondan çoğaltılır) + açıklama.</summary>
    public sealed class TutorialRowView : MonoBehaviour
    {
        [SerializeField] private RectTransform keysRoot;
        [SerializeField] private TMP_Text keyTemplate;
        [SerializeField] private TMP_Text text;

        private void Awake()
        {
            if (keysRoot == null || keyTemplate == null || text == null) Debug.LogError($"{name}: keysRoot / keyTemplate / text atanmamış", this);
        }

        public void Fill(CassetteTutorialSO.Row row)
        {
            // Şablon çip kendi kutusunun (parent) içindeki yazıdır; kutu çoğaltılır.
            GameObject chip = keyTemplate.transform.parent.gameObject;
            chip.SetActive(false);
            text.text = row.text;
            if (row.keys == null) return;
            foreach (string key in row.keys)
            {
                GameObject clone = Instantiate(chip, keysRoot);
                clone.SetActive(true);
                clone.GetComponentInChildren<TMP_Text>(true).text = key;
            }
        }
    }
}
