namespace Jam.Core.State
{
    /// <summary>
    /// Hikâyenin tamamı bu enum ile ifade edilir. Değerler SIRALIDIR: AdvanceTo yalnızca büyük değere gider.
    /// Sayıları değiştirme; StoryBeats yardımcıları (Ready/Playing/Return) bu sayılara dayanır.
    /// </summary>
    public enum StoryBeat
    {
        None             = 0,
        A1_Elevator      = 10,  // Kaset kutusu elde, ilk SMS
        A1_Coworker      = 20,  // İş arkadaşı diyaloğu, saat 01:29'da donar
        A1_Chores        = 30,  // 3 monoton görev, hayalet: KORKU
        A2_C1_Ready      = 40,  // Masada Kaset 1
        A2_C1_Playing    = 41,
        A2_C1_Return     = 42,  // Fatura buruşturulur, çiçek canlanır, ödül masada
        A2_C2_Ready      = 50,
        A2_C2_Playing    = 51,
        A2_C2_Return     = 52,  // Excel'e sert geçiş, portre, SMS-2, lamba yanar
        A2_C3_Ready      = 60,
        A2_C3_Playing    = 61,
        A2_C3_Return     = 62,  // Ofis sıcak ışıkla dolar, saat hâlâ 01:29
        A3_Confrontation = 70,  // Hayalet kapıda bekler
        A3_Ending        = 80   // Final MP4
    }

    public enum GhostStage { Hidden, Fear, Silent, Support, Waiting }
}
