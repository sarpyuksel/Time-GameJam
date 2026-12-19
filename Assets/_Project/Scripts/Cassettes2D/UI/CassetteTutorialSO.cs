using System;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset başı "Nasıl oynanır" içeriği: sayfalar, her sayfada tuş + açıklama satırları. Metinler burada değil,
    /// asset'te (Jam > Tutorial menüsü TutorialContent'ten yazar). CassetteTutorial gösterir.
    /// </summary>
    [CreateAssetMenu(menuName = "Jam/Cassette/Tutorial", fileName = "TUT_Cassette")]
    public sealed class CassetteTutorialSO : ScriptableObject
    {
        [Serializable]
        public struct Row
        {
            [Tooltip("Tuş çipleri (boşsa satır yalnız açıklama).")]
            public string[] keys;
            [TextArea] public string text;
        }

        [Serializable]
        public struct Page
        {
            public string title;
            public Row[] rows;
        }

        [SerializeField] private string header;
        [SerializeField] private Page[] pages;
        [Tooltip("Son sayfa dışında alttaki ipucu (ör. devam).")]
        [SerializeField] private string nextHint;
        [Tooltip("Son sayfada alttaki ipucu (ör. başla).")]
        [SerializeField] private string startHint;
        [Tooltip("{0} = sayfa no, {1} = sayfa sayısı.")]
        [SerializeField] private string pageFormat;

        public string Header => header;
        public int PageCount => pages != null ? pages.Length : 0;
        public Page GetPage(int index) => pages[index];
        public string NextHint => nextHint;
        public string StartHint => startHint;
        public string PageFormat => pageFormat;

#if UNITY_EDITOR
        public void EditorAssign(string header, Page[] pages, string nextHint, string startHint, string pageFormat)
        {
            this.header = header;
            this.pages = pages;
            this.nextHint = nextHint;
            this.startHint = startHint;
            this.pageFormat = pageFormat;
        }
#endif
    }
}
