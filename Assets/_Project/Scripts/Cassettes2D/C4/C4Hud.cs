using TMPro;
using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>K4 köşe yazısı: sarılma, gölge sayısı, sonraki gölgeye kalan süre, yakalanma. Metin kalıpları Inspector'dan.</summary>
    public sealed class C4Hud : MonoBehaviour
    {
        [SerializeField] private C4Target target;
        [SerializeField] private C4ShadowRecorder recorder;
        [SerializeField] private C4PlayerController player;
        [SerializeField] private TMP_Text label;
        [Tooltip("{0} = sarılma, {1} = hedef, {2} = gölge, {3} = üst sınır, {4} = kalan sn")]
        [SerializeField] private string format = "{0}/{1}   {2}/{3}   {4}";
        [SerializeField] private string caughtText = "";

        private int hugs;
        private int shadows;
        private int seconds;

        private void Awake()
        {
            if (target == null) Debug.LogError($"{name}: target atanmamış", this);
            if (recorder == null) Debug.LogError($"{name}: recorder atanmamış", this);
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (label == null) Debug.LogError($"{name}: label atanmamış", this);
        }

        private void OnEnable()
        {
            if (target != null) { target.HugsChanged += OnHugs; hugs = target.Hugs; }
            if (recorder != null)
            {
                recorder.ShadowCountChanged += OnShadows;
                recorder.CountdownChanged += OnSeconds;
                shadows = recorder.ActiveCount;
            }
            if (player != null) player.Caught += OnCaught;
            Refresh();
        }

        private void OnDisable()
        {
            if (target != null) target.HugsChanged -= OnHugs;
            if (recorder != null)
            {
                recorder.ShadowCountChanged -= OnShadows;
                recorder.CountdownChanged -= OnSeconds;
            }
            if (player != null) player.Caught -= OnCaught;
        }

        private void OnHugs(int value) { hugs = value; Refresh(); }
        private void OnShadows(int value) { shadows = value; Refresh(); }
        private void OnSeconds(int value) { seconds = value; Refresh(); }
        private void OnCaught() { if (label != null) label.text = caughtText; }

        private void Refresh()
        {
            if (label == null || target == null || recorder == null) return;
            label.text = string.Format(format, hugs, target.RequiredHugs, shadows, recorder.MaxShadows, seconds);
        }
    }
}
