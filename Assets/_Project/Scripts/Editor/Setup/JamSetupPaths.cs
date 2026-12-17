namespace Jam.Editor.Setup
{
    /// <summary>
    /// S-00 kurulum komutlarının kullandığı yollar ve isimler. Yalnız Editor araçları içindir;
    /// oyun kodu sahne adlarını SceneNames / CassetteDefinitionSO.SceneName'den okur.
    /// </summary>
    internal static class JamSetupPaths
    {
        public const string Root = "Assets/_Project";
        public const string Events = Root + "/ScriptableObjects/Events";
        public const string State = Root + "/ScriptableObjects/State";
        public const string Cassettes = Root + "/ScriptableObjects/Cassettes";
        public const string Data = Root + "/ScriptableObjects/Data";
        public const string Scenes = Root + "/Scenes";
        public const string SandboxScenes = Scenes + "/Sandbox";

        public const string TimelineState = State + "/TimelineState.asset";
        public const string InputLock = State + "/InputLock.asset";
        public const string DialogueDatabase = Data + "/DialogueDatabase.asset";

        /// <summary>ARCHITECTURE §3 klasör ağacı (Core alt klasörleri zaten var).</summary>
        public static readonly string[] Folders =
        {
            Root + "/Art/Palette",
            Root + "/Art/Office3D/Models", Root + "/Art/Office3D/Materials", Root + "/Art/Office3D/Textures",
            Root + "/Art/Cassettes2D/Shared", Root + "/Art/Cassettes2D/C1_Basketball",
            Root + "/Art/Cassettes2D/C2_Painting", Root + "/Art/Cassettes2D/C3_Archaeology",
            Root + "/Art/UI", Root + "/Art/Fonts", Root + "/Art/VFX",
            Root + "/Audio/Music", Root + "/Audio/SFX", Root + "/Audio/Ambience", Root + "/Audio/Voice", Root + "/Audio/Mixers",
            Root + "/Data/Dialogue",
            Root + "/Video",
            Root + "/Prefabs/Environment", Root + "/Prefabs/Office3D", Root + "/Prefabs/Cassettes2D",
            Root + "/Prefabs/UI", Root + "/Prefabs/Systems",
            Scenes, SandboxScenes,
            Events, State, Cassettes, Root + "/ScriptableObjects/Config", Root + "/ScriptableObjects/Audio", Data,
            Root + "/Settings/Rendering", Root + "/Settings/Input",
            Root + "/Scripts/Office3D/Player", Root + "/Scripts/Office3D/Interactables", Root + "/Scripts/Office3D/Director",
            Root + "/Scripts/Office3D/Ghost", Root + "/Scripts/Office3D/Rendering", Root + "/Scripts/Office3D/Debug",
            Root + "/Scripts/Cassettes2D/Player", Root + "/Scripts/Cassettes2D/Abilities", Root + "/Scripts/Cassettes2D/World",
            Root + "/Scripts/Cassettes2D/Flow", Root + "/Scripts/Cassettes2D/C3",
            Root + "/Scripts/Shell/Flow", Root + "/Scripts/Shell/UI", Root + "/Scripts/Shell/Audio", Root + "/Scripts/Shell/Dialogue",
            "Assets/ThirdParty"
        };

        /// <summary>Build sırası ARCHITECTURE §2 ile aynı.</summary>
        public static readonly string[] BuildScenes =
        {
            "_Boot", "MainMenu", "Office_3D", "Cassette_1", "Cassette_2", "Cassette_3"
        };

        public static readonly string[] SandboxSceneNames =
        {
            "Sandbox_Sarp", "Sandbox_Bilge", "Sandbox_Faruk", "Test_UI"
        };

        /// <summary>ARCHITECTURE §4. Dizi indeksi = layer numarası - 6.</summary>
        public static readonly string[] Layers =
        {
            "Interactable", "Ground2D", "Player2D", "Freezable2D", "EraAncient", "EraRuined", "Hazard2D"
        };
        public const int FirstLayerIndex = 6;

        public static readonly string[] SortingLayers =
        {
            "Background", "Midground", "Ground", "Props", "Player", "Foreground", "FX", "UIWorld"
        };
    }
}
