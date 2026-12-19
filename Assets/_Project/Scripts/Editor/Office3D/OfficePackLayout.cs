using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Office_Asset_Pack yerleşimi (Bilge): ENV_Office'teki bazı Kenney modellerinin yerine pakettekiler + yeni detaylar.
    /// Paket modelleri metre ölçeğinde, pivot alt-orta, ön yüz -X. Konumlar dünya uzayında (pivot noktası), Yaw derece.
    /// Ölçüler OfficeGrayboxLayout ile aynı: oda x[-5,5] z[-2,6] tavan 3; masa üstü y = 0.75.
    /// Hikâye objelerine (Vending, Papers, Phone, CassettePlayer, OfficeDoor, DeskLamp) dokunulmaz.
    /// </summary>
    internal static class OfficePackLayout
    {
        /// <summary>Ön yüzün bakacağı yön → Yaw.</summary>
        public const float FaceMinusX = 0f, FacePlusZ = 90f, FaceMinusZ = -90f, FacePlusX = 180f;

        internal readonly struct Item
        {
            public readonly string Name;
            public readonly string Mesh;
            public readonly Vector3 Position;
            public readonly float Yaw;
            public readonly Vector3 Scale;
            public readonly bool Collider;

            public Item(string name, string mesh, Vector3 position, float yaw, Vector3 scale = default, bool collider = false)
            {
                Name = name;
                Mesh = mesh;
                Position = position;
                Yaw = yaw;
                Scale = scale == default ? Vector3.one : scale;
                Collider = collider;
            }
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private const float Top = 0.75f; // masa üstü
        /// <summary>Paketteki klavye ~0.8 m, masaya göre iri → ~0.48 m.</summary>
        private static readonly Vector3 KeyboardScale = new Vector3(0.6f, 0.6f, 0.6f);
        /// <summary>Raf (SM_Rack_Type_1) raf katları: alt, 1., 2. kat üst yüzeyleri (görüntüden ölçüldü).</summary>
        private const float Shelf0 = 0.02f, Shelf1 = 0.47f, Shelf2 = 0.92f, ShelfZ = 5.8f;

        /// <summary>Props/{Name} tutucusunun Visual'ı bu modelle değişir (tutucu, collider ve bağlantılar yerinde kalır).</summary>
        public static readonly Item[] Swaps =
        {
            // Masalar 2.0×1.1 → 1.6×0.8 (cubicle'a sığsın), yükseklik aynı (0.754).
            new Item("Desk",     "SM_Table_Type_1_001", V(0f, 0f, 2.5f),  FacePlusZ, V(0.8f, 1f, 0.727f), true),
            new Item("Desk2",    "SM_Table_Type_1_001", V(-3f, 0f, 0.5f), FacePlusZ, V(0.8f, 1f, 0.727f), true),
            new Item("Desk3",    "SM_Table_Type_1_001", V(3f, 0f, 0.5f),  FacePlusZ, V(0.8f, 1f, 0.727f), true),
            new Item("Desk4",    "SM_Table_Type_1_001", V(3f, 0f, 4.2f),  FacePlusZ, V(0.8f, 1f, 0.727f), true),
            new Item("Chair",    "SM_Office_Chair_001", V(0f, 0f, 1.7f),     FacePlusZ, default, true),
            new Item("Chair2",   "SM_Office_Chair_001", V(-3f, 0f, -0.3f),   FacePlusZ + 20f, default, true),
            new Item("Chair3",   "SM_Office_Chair_001", V(3f, 0f, -0.3f),    FacePlusZ - 15f, default, true),
            new Item("Chair4",   "SM_Office_Chair_001", V(3.2f, 0f, 3.35f),  FacePlusZ + 30f, default, true),
            // CRT'ler oturana (-Z) bakar; gövde arkaya taşar.
            new Item("Monitor",  "SM_CRT_Monitor_001",  V(0f, Top, 2.72f),     FaceMinusZ),
            new Item("Monitor2", "SM_CRT_Monitor_001",  V(-3.4f, Top, 0.72f),  FaceMinusZ + 10f),
            new Item("Monitor3", "SM_CRT_Monitor_001",  V(3f, Top, 0.72f),     FaceMinusZ),
            new Item("Monitor4", "SM_CRT_Monitor_001",  V(3f, Top, 4.42f),     FaceMinusZ - 10f),
            new Item("Keyboard", "SM_Keyboard_001",     V(-0.06f, Top, 2.2f),  FaceMinusZ, KeyboardScale),
            new Item("Mouse",    "SM_Computer_Mouse_001", V(0.34f, Top, 2.18f), FaceMinusZ),
            new Item("Bookcase", "SM_Rack_Type_1_001",  V(-2.6f, 0f, 5.8f),    FaceMinusZ, default, true),
            new Item("Box1",     "SM_ArchiveBox_001",   V(-4.5f, 0f, -1.45f),  FacePlusX + 10f, default, true),
            new Item("Box2",     "SM_ArchiveBox_001",   V(-4.45f, 0.23f, -1.4f), FacePlusX - 15f),
            new Item("CoatRack", "SM_Valet_001",        V(4.5f, 0f, -1.5f),    FaceMinusX, default, true),
            // Papers (mühürleme) Sarp'ın beyaz kâğıt yığını olarak kalır: paketteki siyah top kâğıt okunmuyor.
            // Görevli nesneler: tutucu ve etkileşim kutusu yerinde kalır, sadece görünüş değişir (solma bağlantısı yeniden kurulur).
            new Item("Phone",    "SM_Landline_Phone",   V(-3f, Top, 0.5f),      FaceMinusZ),
            // Kapı modeli pivotu ortada (y) ve menteşe kenarında (z): 2.1 m × 1.06 m kapı boşluğuna (z 2.47..3.53) oturtulur.
            new Item("OfficeDoor", "SM_Door_Type_1_001", V(4.99f, 1.05f, 3.53f), FaceMinusX, V(1f, 1.066f, 0.95f)),
        };

        /// <summary>ENV_Office/PackDressing altına eklenen yeni parçalar.</summary>
        public static readonly Item[] Extras =
        {
            // Oyuncunun masası
            new Item("PenHolder",       "SM_Pen_Holder_001",      V(-0.42f, Top, 2.74f), FaceMinusZ),
            new Item("Pen",             "SM_Pen_001",             V(-0.42f, Top + 0.02f, 2.74f), FaceMinusZ),
            new Item("Cup",             "SM_Plastic_Cup_001",     V(0.3f, Top, 2.66f),   FaceMinusZ),
            new Item("StickyNote",      "SM_Square_Note_001",     V(-0.28f, Top, 2.6f),  FaceMinusZ + 12f),
            new Item("Diskette",        "SM_Diskette_001",        V(0.3f, Top, 2.58f),   FaceMinusZ - 20f),
            new Item("PcCase",          "SM_Computer_Case_001",   V(0.55f, 0f, 2.7f),    FaceMinusZ, default, true),
            // Masa 2 (telefon zaten var)
            new Item("Keyboard2",       "SM_Keyboard_001",        V(-3.4f, Top, 0.28f),  FaceMinusZ + 10f, KeyboardScale),
            new Item("Binder2",         "SM_Binder_001",          V(-2.35f, Top, 0.78f), FaceMinusZ),
            new Item("Stapler2",        "SM_Stapler_001",         V(-2.55f, Top, 0.3f),  FaceMinusZ + 25f),
            new Item("Calendar2",       "SM_Tent_Calendar_001",   V(-2.8f, Top, 0.75f),  FaceMinusZ - 15f),
            new Item("PcCase2",         "SM_Computer_Case_001",   V(-2.45f, 0f, 0.7f),   FaceMinusZ, default, true),
            // Masa 3
            new Item("Keyboard3",       "SM_Keyboard_001",        V(3f, Top, 0.28f),     FaceMinusZ, KeyboardScale),
            new Item("Mouse3",          "SM_Computer_Mouse_001",  V(3.36f, Top, 0.28f),  FaceMinusZ),
            new Item("Fax3",            "SM_Fax_001",             V(2.45f, Top, 0.6f),   FaceMinusZ),
            new Item("Cup3",            "SM_Plastic_Cup_001",     V(3.6f, Top, 0.3f),    FaceMinusZ),
            // Masa 4
            new Item("Keyboard4",       "SM_Keyboard_001",        V(3f, Top, 3.98f),     FaceMinusZ - 10f, KeyboardScale),
            new Item("Phone4",          "SM_Landline_Phone",      V(2.45f, Top, 4.2f),   FaceMinusZ + 15f),
            new Item("PaperPack4",      "SM_Paper_Pack_001",      V(3.6f, Top, 4.05f),   FaceMinusZ + 5f),
            new Item("DocHolder4",      "SM_Vertical_Document_Holder_001", V(3.62f, Top, 4.45f), FaceMinusZ),
            // Arka duvardaki raf: klasörler (sırtı odaya), arşiv kutuları
            new Item("ShelfBinder1",    "SM_Binder_001",          V(-3.55f, Shelf1, ShelfZ), FaceMinusX),
            new Item("ShelfBinder2",    "SM_Binder_001",          V(-3.48f, Shelf1, ShelfZ), FaceMinusX),
            new Item("ShelfBinder3",    "SM_Binder_001",          V(-3.41f, Shelf1, ShelfZ), FaceMinusX),
            new Item("ShelfBinder4",    "SM_Binder_001",          V(-3.3f, Shelf1, ShelfZ),  FaceMinusX + 12f),
            new Item("ShelfBinder5",    "SM_Binder_001",          V(-2.45f, Shelf2, ShelfZ), FaceMinusX),
            new Item("ShelfBinder6",    "SM_Binder_001",          V(-2.38f, Shelf2, ShelfZ), FaceMinusX),
            new Item("ShelfBinder7",    "SM_Binder_001",          V(-1.85f, Shelf1, ShelfZ), FaceMinusX),
            new Item("ShelfBinder8",    "SM_Binder_001",          V(-1.78f, Shelf1, ShelfZ), FaceMinusX),
            new Item("ShelfBox1",       "SM_ArchiveBox_001",      V(-2.875f, Shelf0, ShelfZ), FaceMinusZ),
            new Item("ShelfBox2",       "SM_ArchiveBox_001",      V(-1.775f, Shelf0, ShelfZ), FaceMinusZ),
            new Item("ShelfBox3",       "SM_ArchiveBox_001",      V(-3.425f, Shelf2, ShelfZ),  FaceMinusZ),
            new Item("ShelfPaper",      "SM_Paper_Pack_001",      V(-2.32f, Shelf1, ShelfZ),  FaceMinusZ),
            // Mühürleme görevinin yanına mühür + ıstampa
            new Item("InkPad",          "SM_Ink_Pad_001",         V(-0.68f, Top, 2.3f),  FaceMinusZ + 6f),
            new Item("Stamp",           "SM_Stamp_001",           V(-0.68f, Top, 2.47f), FaceMinusZ),
            // Pencere pervazı (sol duvar, pencere altı y = 0.9)
            new Item("Windowsill1",     "SM_Windowsill_Type_1_001", V(-5f, 0.9f, 0.34f), FacePlusX),
            new Item("Windowsill2",     "SM_Windowsill_Type_1_001", V(-5f, 0.9f, 2.46f), FacePlusX),
            // Sağ duvar: beyaz tahta, klima, su sebili, ışık anahtarı (kapının yanında)
            new Item("Whiteboard",      "SM_Whiteboard_001",      V(4.99f, 1.0f, 0f),    FaceMinusX),
            new Item("AirCon",          "SM_Air_Con_001",         V(4.87f, 2.45f, 0f),   FaceMinusX),
            new Item("WaterCooler",     "SM_Water_Cooler_001",    V(4.82f, 0f, 1.55f),   FaceMinusX, default, true),
            new Item("LightSwitch",     "SM_Light_Switch_001",    V(4.995f, 1.1f, 2.25f), FaceMinusX),
            // Arka duvar: ayaklı yazıcı, duvar takvimi, priz
            new Item("StandingPrinter", "SM_Standing_Printer_001", V(1.6f, 0f, 5.55f),   FaceMinusZ, default, true),
            new Item("WallCalendar",    "SM_Wall_Calendar_001",   V(-1.05f, 1.25f, 5.995f), FaceMinusZ),
            new Item("SocketBack",      "SM_Double_Socket_001",   V(2.6f, 0.3f, 5.995f), FaceMinusZ),
            // Ön duvar (girişin solu): raf + arşiv kutuları, girişin sağında ışık anahtarı
            new Item("FrontRack",       "SM_Rack_Type_2_001",     V(-3.1f, 0f, -1.73f),  FacePlusZ, default, true),
            new Item("ArchiveBox3",     "SM_ArchiveBox_001",      V(-2.2f, 0f, -1.7f),   FacePlusZ + 5f, default, true),
            new Item("ArchiveLid3",     "SM_ArchiveBox_Lid_001",  V(-2.2f, 0.23f, -1.7f), FacePlusZ + 5f),
            new Item("EntrySwitch",     "SM_Light_Switch_001",    V(1.45f, 1.1f, -1.995f), FacePlusZ),
            new Item("SocketLeft",      "SM_Single_Socket_001",   V(-4.995f, 0.3f, -1.2f), FacePlusX),
            // Tavan havalandırma ızgaraları + koridorda güvenlik kamerası
            new Item("Vent_Room1",      "SM_Ventilation_001",     V(0f, 2.98f, 4.6f),    FaceMinusX),
            new Item("Vent_Room2",      "SM_Ventilation_001",     V(0f, 2.98f, 0.4f),    FaceMinusX),
            new Item("Vent_Corridor",   "SM_Ventilation_001",     V(0f, 2.78f, -7.25f),  FaceMinusX),
            new Item("CCTV_Corridor",   "SM_CCTV_Camera_001",     V(1.12f, 2.5f, -9.6f), FaceMinusZ),
        };

        /// <summary>Cubicle bölmeleri: kutu duvarların görünüşü kapanır (collider kalır), yerine paket bölmesi.</summary>
        public const string PartitionMesh = "SM_Office_Partition_001";
        public const float PartitionHeight = 1.5f, PartitionLength = 2f, CubicleHeight = 1.3f;
        public static readonly string[] CubicleBoxes = { "Back", "BackTrim", "SideL", "SideR", "SideTrimL", "SideTrimR" };

        /// <summary>CRT ekranlarına eklenen hafif parlayan yüz (karanlık ofiste ekran ışığı). CRT yerel uzayı: ön -X.</summary>
        public static readonly string[] GlowingMonitors = { "Monitor", "Monitor2", "Monitor3", "Monitor4" };
        public static readonly Vector3 CrtScreenLocal = V(-0.155f, 0.25f, 0f);
        public static readonly Vector2 CrtScreenSize = V(0.34f, 0.27f, 0f);
    }
}
