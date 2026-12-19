using Jam.Core.Data;
using Jam.Core.Events;
using UnityEditor;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// B-03/B-07 kabul testleri (yalnız Play'de): kasete giriş/dönüş, final → jenerik, zaman bükülmesi, OSD, art arda iki geçiş.
    /// Ofisteki kaset objesi ya da kasetin sonu yerine olayları elle tetikler.
    /// </summary>
    internal static class TestFlowMenu
    {
        private const string Menu = U.Menu + "Test (Play'de)/";
        private const string Cassette1 = U.Root + "/ScriptableObjects/Cassettes/CAS_1_Basketball.asset";

        [MenuItem(Menu + "Akış: Kaset 1'e gir", priority = 100)]
        private static void Enter() => Raise("EVT_CassetteEnterRequested");

        [MenuItem(Menu + "Akış: Kaset 1 bitti (ofise dön)", priority = 101)]
        private static void Complete() => Raise("EVT_CassetteCompleted");

        [MenuItem(Menu + "Akış: Art arda iki geçiş (ikincisi reddedilmeli)", priority = 102)]
        private static void Twice()
        {
            Raise("EVT_CassetteEnterRequested");
            Raise("EVT_CassetteEnterRequested");
        }

        [MenuItem(Menu + "Akış: Oyun bitti (final → menü → jenerik)", priority = 103)]
        private static void Finish()
        {
            if (SetupTestUi.InPlayMode()) U.Evt<GameEventSO>("EVT_GameFinished")?.Raise();
        }

        [MenuItem(Menu + "Ses: Zaman yavaşla (0.6)", priority = 120)]
        private static void WarpSlow() => Warp(0.6f);

        [MenuItem(Menu + "Ses: Zaman normal (1)", priority = 121)]
        private static void WarpNormal() => Warp(1f);

        [MenuItem(Menu + "OSD: Oda 1", priority = 140)]
        private static void Osd()
        {
            if (SetupTestUi.InPlayMode()) U.Evt<StringEventSO>("EVT_OsdTextRequested")?.Raise("ODA 1");
        }

        private static void Raise(string channel)
        {
            if (!SetupTestUi.InPlayMode()) return;
            var cassette = U.Load<CassetteDefinitionSO>(Cassette1);
            U.Log($"{channel} ← {(cassette != null ? cassette.name : "null")}");
            U.Evt<CassetteEventSO>(channel)?.Raise(cassette);
        }

        private static void Warp(float pitch)
        {
            if (SetupTestUi.InPlayMode()) U.Evt<FloatEventSO>("EVT_TimeWarp")?.Raise(pitch);
        }
    }
}
