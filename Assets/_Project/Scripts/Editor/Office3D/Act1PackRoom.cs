using UnityEngine;
using P = Jam.Editor.Office3D.OfficePack;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Ofis odası ve koridorun duvar/tavan/zemin ayrıntıları (CC0 ofis paketi). Oda x[-8,8] z[-2,10] tavan 3.0;
    /// koridor x[-1.2,1.2] z[-10,-2] tavan 2.8. Konumlar ayak ucu (parçanın alt-ortası), yön = ön yüzün baktığı yer.
    /// </summary>
    internal static class Act1PackRoom
    {
        private static readonly Vector3 East = Vector3.right, West = Vector3.left, North = Vector3.forward, South = Vector3.back;
        private const float RoomCeiling = 3f;
        private const float CorridorCeiling = 2.8f;
        private const float CorridorHalf = 1.2f;
        private static readonly float[] LeftDoorsZ = { -7.9f, -4.6f };
        private static readonly float[] RightDoorsZ = { -6.6f, -3.7f };
        private static readonly Vector3[] Vents = { new Vector3(-6f, 0f, 9f), new Vector3(-1.5f, 0f, 0f), new Vector3(2.5f, 0f, 4.6f), new Vector3(6.5f, 0f, 7f), new Vector3(-6.5f, 0f, -0.8f) };

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Build(Transform g)
        {
            Clear(g);
            // Sol arka köşe: otomatın yanında su sebili.
            P.Place(g, "SM_Water_Cooler_001", V(-7.72f, 0f, 7.9f), East, 1f, null, true);
            // Arka duvar: ayakta yazıcı + üst üste arşiv kutuları.
            P.Place(g, "SM_Standing_Printer_001", V(3f, 0f, 9.55f), South, 1f, null, true);
            Box(g, V(3.95f, 0f, 9.7f), 2);
            Box(g, V(4.32f, 0f, 9.72f), 1);
            P.Place(g, "SM_Single_Socket_001", V(-0.8f, 0.3f, 9.995f), South);
            P.Place(g, "SM_Air_Con_001", V(-0.2f, 2.35f, 9.87f), South);
            // Sağ duvar (kırmızı kapı z=3): beyaz tahta, takvim, ışık anahtarı, prizler, klima.
            P.Place(g, "SM_Whiteboard_001", V(7.94f, 0.9f, 7.2f), West);
            P.Place(g, "SM_Wall_Calendar_001", V(7.995f, 1.25f, 4.6f), West);
            P.Place(g, "SM_Light_Switch_001", V(7.995f, 1.05f, 3.75f), West);
            P.Place(g, "SM_Double_Socket_001", V(7.995f, 0.3f, 5.6f), West);
            P.Place(g, "SM_Air_Con_001", V(7.87f, 2.35f, 0.6f), West);
            // Ön duvar (koridor ağzı): takvim + anahtar.
            P.Place(g, "SM_Wall_Calendar_001", V(-2.4f, 1.3f, -1.995f), North);
            P.Place(g, "SM_Light_Switch_001", V(1.5f, 1.05f, -1.995f), North);
            // Tavan: köşede güvenlik kamerası, aralarda havalandırma ızgaraları.
            P.Place(g, "SM_CCTV_Camera_001", V(7.85f, RoomCeiling - 0.1f, -1.85f), West + North);
            foreach (Vector3 v in Vents) P.Place(g, "SM_Ventilation_001", V(v.x, RoomCeiling - 0.025f, v.z), East);
        }

        public static void Corridor(Transform g)
        {
            Clear(g);
            float wall = CorridorHalf - 0.045f;
            foreach (float z in LeftDoorsZ) P.Place(g, "SM_Door_Type_1_001", V(-wall, 0f, z), East, 1f, null, true);
            foreach (float z in RightDoorsZ) P.Place(g, "SM_Door_Type_1_001", V(wall, 0f, z), West, 1f, null, true);
            for (float z = -9.5f; z <= -2.4f; z += 1f)
            {
                if (!NearDoor(LeftDoorsZ, z)) P.Place(g, "SM_Baseboard_Type_1_001", V(-CorridorHalf + 0.03f, 0f, z), East);
                if (!NearDoor(RightDoorsZ, z)) P.Place(g, "SM_Baseboard_Type_1_001", V(CorridorHalf - 0.03f, 0f, z), West);
            }
            P.Place(g, "SM_Light_Switch_001", V(-CorridorHalf + 0.005f, 1.05f, -9.6f), East);
            P.Place(g, "SM_Double_Socket_001", V(CorridorHalf - 0.005f, 0.3f, -5.2f), West);
            P.Place(g, "SM_CCTV_Camera_001", V(1.08f, CorridorCeiling - 0.1f, -9.85f), North + West * 0.3f);
        }

        private static bool NearDoor(float[] doors, float z)
        {
            foreach (float d in doors) if (Mathf.Abs(d - z) < 1.05f) return true;
            return false;
        }

        private static void Box(Transform g, Vector3 floor, int count)
        {
            for (int i = 0; i < count; i++)
            {
                GameObject box = P.Place(g, "SM_ArchiveBox_001", floor + Vector3.up * (i * 0.28f), South + East * (i * 0.15f));
                if (box != null) P.Place(g, "SM_ArchiveBox_Lid_001", floor + Vector3.up * (P.Bounds(box).max.y - floor.y), South + East * (i * 0.15f));
            }
        }

        private static void Clear(Transform g)
        {
            for (int i = g.childCount - 1; i >= 0; i--) Object.DestroyImmediate(g.GetChild(i).gameObject);
        }
    }
}
