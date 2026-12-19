using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 2 baskı oyununun bütün ekran yazıları (B-06). Kodda metin yok: hepsi bu asset'ten okunur.
    /// "{0}" gibi yerler string.Format ile doldurulur.
    /// </summary>
    [CreateAssetMenu(menuName = "Jam/Kaset 2/Baskı Yazıları", fileName = "PressTexts")]
    public sealed class PressTextsSO : ScriptableObject
    {
        [Header("Uyarı şeridi (başlık + metin)")]
        [field: SerializeField] public string SetupKicker { get; private set; }
        [field: SerializeField] public string SetupText { get; private set; }
        [field: SerializeField] public string PickInkKicker { get; private set; }
        [field: SerializeField] public string PickInkText { get; private set; }
        [field: SerializeField] public string PickStencilKicker { get; private set; }
        [field: SerializeField] public string PickStencilText { get; private set; }
        [field: SerializeField] public string SheetFullKicker { get; private set; }
        [field: SerializeField] public string ReadyKicker { get; private set; }
        [field: SerializeField] public string DeliverText { get; private set; }
        [field: SerializeField] public string WrongColorKicker { get; private set; }
        [field: SerializeField] public string WrongStencilKicker { get; private set; }
        [field: SerializeField] public string WrongLayerKicker { get; private set; }
        [Tooltip("{0} renk adı, {1} kalıp adı")]
        [field: SerializeField] public string NeedFormat { get; private set; }
        [field: SerializeField] public string ClearedKicker { get; private set; }
        [field: SerializeField] public string ClearedText { get; private set; }
        [field: SerializeField] public string EmptyKicker { get; private set; }
        [field: SerializeField] public string EmptyText { get; private set; }
        [field: SerializeField] public string FirstLayerKicker { get; private set; }
        [field: SerializeField] public string LoadedKicker { get; private set; }
        [field: SerializeField] public string TimeUpKicker { get; private set; }
        [field: SerializeField] public string TimeUpText { get; private set; }
        [field: SerializeField] public string MemoryKicker { get; private set; }
        [field: SerializeField] public string MemoryText { get; private set; }
        [Tooltip("{0} renk adı, {1} kalıp adı")]
        [field: SerializeField] public string PairFormat { get; private set; }

        [Header("Sonuç")]
        [field: SerializeField] public string CleanName { get; private set; }
        [field: SerializeField] public string PerfectName { get; private set; }
        [field: SerializeField] public string ShortName { get; private set; }
        [field: SerializeField] public string LateName { get; private set; }
        [Tooltip("{0} katman puanı, {1} bonus, {2} ceza")]
        [field: SerializeField] public string ResultDetailFormat { get; private set; }
        [Tooltip("{0} çarpan")]
        [field: SerializeField] public string StreakFormat { get; private set; }

        [Header("Üst bilgi ve bilet")]
        [Tooltip("{0} tur no, {1} tur sayısı, {2} tur adı, {3} kağıt no, {4} kağıt sayısı")]
        [field: SerializeField] public string TopBarFormat { get; private set; }
        [Tooltip("{0} toplam puan")]
        [field: SerializeField] public string TotalFormat { get; private set; }
        [Tooltip("{0} doğru teslim, {1} gereken")]
        [field: SerializeField] public string ProgressFormat { get; private set; }
        [Tooltip("Görev bandı: {0} biten resim, {1} toplam resim")]
        [field: SerializeField] public string TaskCounterFormat { get; private set; }
        [Tooltip("{0} hatalı baskı sayısı")]
        [field: SerializeField] public string MistakesFormat { get; private set; }
        [Tooltip("Dock başlığı: {0} başlık, {1} seçili ad")]
        [field: SerializeField] public string HeaderSelectedFormat { get; private set; }
        [field: SerializeField] public string InksHeader { get; private set; }
        [field: SerializeField] public string StencilsHeader { get; private set; }

        [Header("Kartlar")]
        [Tooltip("{0} tur no")]
        [field: SerializeField] public string RoundHeaderFormat { get; private set; }
        [Tooltip("{0} sipariş sayısı, {1} geçmek için gereken, {2} sipariş süresi")]
        [field: SerializeField] public string RoundInfoFormat { get; private set; }
        [field: SerializeField] public string RoundPassed { get; private set; }
        [field: SerializeField] public string RoundFailed { get; private set; }
        [Tooltip("{0} doğru teslim, {1} sipariş sayısı, {2} tur puanı")]
        [field: SerializeField] public string RoundSummaryFormat { get; private set; }
        [field: SerializeField] public string ContinueLabel { get; private set; }
        [field: SerializeField] public string RetryLabel { get; private set; }
    }
}
