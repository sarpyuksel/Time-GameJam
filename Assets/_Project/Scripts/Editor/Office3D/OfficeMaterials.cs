using UnityEngine;
using P = Jam.Editor.Office3D.OfficePalette;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>Ofisin adlandırılmış PS1 materyalleri (ART_DIRECTION §2 paleti ile tonlanmış).</summary>
    internal static class OfficeMaterials
    {
        public const string CityTexturePath = L.GeneratedFolder + "/T_CityNight.png";

        public static Material Get(string key)
        {
            switch (key)
            {
                case "Carpet": return L.Ensure(key, new L.Spec(L.Carpet, P.FluorescentBlue, 0.6f));
                case "Wall": return L.Ensure(key, new L.Spec(L.Plaster, P.PaleFluorescent, 0.4f));
                case "Ceiling": return L.Ensure(key, new L.Spec(L.Ceiling, P.PaleFluorescent, 0.5f));
                case "Wood": return L.Ensure(key, new L.Spec(L.Wood, P.WarmCream, 1.2f));
                case "ElevatorFloor": return L.Ensure(key, new L.Spec(L.Tiles, P.FluorescentBlue, 0.8f));
                case "ElevatorPanel": return L.Ensure(key, new L.Spec(L.MetalPanel, P.PaleFluorescent, 0.8f));
                case "Metal": return L.Ensure(key, new L.Spec(L.Metal, P.FluorescentBlue, 1.5f));
                case "Marble": return L.Ensure(key, new L.Spec(L.Marble, P.PaleFluorescent, 0.5f));
                case "Partition": return L.Ensure(key, new L.Spec(L.Carpet, P.SteelGray, 1.5f));
                case "DarkPlastic": return L.Flat(key, P.SteelGray);
                case "Paper": return L.Flat(key, P.PaleFluorescent);
                case "Housing": return L.Flat(key, P.NightNavy);
                case "Tube": return L.Glow(key, P.PaleFluorescent, 2.2f);
                case "TubeElevator": return L.Glow(key, new Color(0.72f, 0.92f, 0.78f), 1.8f);
                case "VendingGlow": return L.Glow(key, P.WarmCream, 1.4f);
                case "LampBulb": return L.Glow(key, P.Amber, 3f);
                case "MonitorScreen": return L.Glow(key, P.FluorescentBlue, 0.9f);
                case "ClockSegment": return L.Ensure(key, new L.Spec(null, P.NightNavy, 0f, P.Hdr(P.SunsetOrange, 2.5f)));
                case "City": return L.Ensure(key, new L.Spec(null, Color.black, 0f, P.Hdr(Color.white, 1.3f), true, CityTexturePath));
                default: return L.Flat(key, P.SteelGray);
            }
        }
    }
}
