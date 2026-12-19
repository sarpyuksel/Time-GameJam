# ARCHITECTURE.md — Teknik Mimari (v1.5, 19 Aralık)

> Bu belge **sözleşmedir**: imzalar, sorumluluklar ve veri şemaları. Gövde (implementation) yoktur.
> `Core` imzaları değişmeden önce Sarp'ın onayı gerekir. Versiyon notu en alttadır.

---

## 1. Büyük resim

```
                      ┌──────────────────── _Boot.unity (hiç unload edilmez, Bilge) ─────────────────┐
                      │ GameBootstrap · SceneFlowController · VhsTransition · AudioManager             │
                      │ DialogueService · UIRoot (Dialogue, SMS, Prompt, Pause) · EventSystem (TEK)   │
                      └───────────────▲──────────────────────────────▲─────────────────────────────────┘
                                      │  SO Event kanalları          │
           ┌──────────────────────────┴─────┐            ┌───────────┴─────────────────────────┐
           │ Office_3D.unity (Sarp)         │            │ Cassette_N.unity (Bilge)            │
           │ FPS · Interactor · OfficeDir.  │◀──────────▶│ Player2DController + 1 TimeAbility  │
           │ Ghost · BeatVisibility · Video │   (additive│ Freezable/Rewindable/EraVariant     │
           └──────────────┬─────────────────┘    load)   └───────────┬─────────────────────────┘
                          │                                          │
                          └────────────► TimelineStateSO ◀───────────┘
                                         (tek doğruluk kaynağı: CurrentBeat)
```

**Temel ilkeler**
1. **Yayıncı ↔ Kanal ↔ Dinleyici.** Bir sınıf başka bir modülün sınıfını hiç bilmez; yalnızca `Core`'daki SO kanal asset'lerini bilir.
2. **Hikâye lineerdir.** Hikâyenin tamamı `StoryBeat` enum'u ile ifade edilir. Ofis görselleri, hayaletin davranışı ve ses hep bu beat'ten türetilir.
3. **Tek yazar ilkesi.** `TimelineStateSO.AdvanceTo` yalnızca iki "yönetmen" tarafından çağrılır: `OfficeDirector` (Sarp) ve `SceneFlowController` (Bilge). Diğer herkes event yayınlar.
4. **Sahne tasarımında kod yerine data.** Objelerin hangi beat'te görüneceği, ışık ayarları ve metinler Inspector'dan ya da JSON'dan gelir.

---

## 2. Sahne mimarisi (Additive)

| Build # | Sahne | Sahibi | Not |
|---|---|---|---|
| 0 | `_Boot` | Bilge | Kalıcı sistemler. **Tek EventSystem burada.** |
| 1 | `MainMenu` | Bilge | Menü, credits |
| 2 | `Office_3D` | Sarp | Kasete girilince **unload edilmez**, askıya alınır |
| 3–5 | `Cassette_1/2/3` | Bilge (1, 2) · **Sarp (3)** | Additive yüklenir, bitince unload edilir |
| — | `Sandbox/Sandbox_Sarp`, `Sandbox_Bilge`, `Sandbox_Faruk`, `Test_UI` | kişisel | Build'e girmez |

**Kurallar**
- Office ve Cassette sahnelerinde **EventSystem olmaz.**
- Her an **tek bir AudioListener** aktiftir. Office askıya alınınca kendi kamerasını ve dinleyicisini kapatır.
- **Editör kolaylığı:** Herhangi bir sahne doğrudan Play'e basılarak açılırsa `Core/Bootstrap/BootLoader` `_Boot` sahnesini otomatik ekler. `GameBootstrap` yüklü sahneye bakarak başlangıç beat'ini seçer:
  - Office açık → `TimelineStateSO.EditorStartBeat`
  - Cassette_N açık → `StoryBeats.Playing(N)`. Kaset bitince Office yüklü değilse yüklenir.

---

## 3. Klasör yapısı

```
Assets/
├─ _Project/
│  ├─ Art/                         (Faruk)
│  │  ├─ Palette/                  palette.png + palette.md (6–8 HEX)
│  │  ├─ Office3D/{Models,Materials,Textures}
│  │  ├─ Cassettes2D/{Shared,C1_Basketball,C2_Painting,C3_Archaeology}
│  │  ├─ UI/  ├─ Fonts/  └─ VFX/
│  ├─ Audio/                       (klipler: Faruk · Mixers/: Bilge)
│  │  ├─ Music/ ├─ SFX/ ├─ Ambience/ ├─ Voice/ └─ Mixers/
│  ├─ Data/
│  │  └─ Dialogue/                 (Faruk) speakers.json, act1.json, act2.json, act3.json
│  │  └─ Credits/                  (Mimari) credits_roll.txt — CREDITS.md'den Jam > Setup > 8 üretir; elle düzenleme
│  ├─ Video/                       (Faruk) final_cinematic.mp4
│  ├─ Prefabs/
│  │  ├─ Environment/              (Faruk) ENV_Office, LVL_C1_Art, LVL_C2_Art, LVL_C3_Art
│  │  ├─ Office3D/                 (Sarp)
│  │  ├─ Cassettes2D/              (Bilge)
│  │  ├─ UI/  └─ Systems/          (Bilge)
│  ├─ Scenes/
│  │  ├─ _Boot, MainMenu, Office_3D, Cassette_1, Cassette_2, Cassette_3
│  │  └─ Sandbox/                  Sandbox_Sarp, Sandbox_Bilge, Sandbox_Faruk, Test_UI
│  ├─ ScriptableObjects/
│  │  ├─ Events/                   EVT_* (Mimari)
│  │  ├─ State/                    TimelineState, InputLock (Mimari)
│  │  ├─ Cassettes/                CAS_1_Basketball, CAS_2_Painting, CAS_3_Archaeology
│  │  ├─ Config/                   FpsConfig, Player2DConfig, ...
│  │  ├─ Audio/                    CUE_* (Bilge)
│  │  └─ Data/                     DialogueDatabase (Faruk json'ları buraya sürükler)
│  ├─ Settings/
│  │  ├─ Rendering/                (Sarp) URP Asset, Office_Renderer, Cassette_Renderer2D, Volume profilleri
│  │  └─ Input/                    Controls_3D (Sarp), Controls_2D_UI (Bilge)
│  └─ Scripts/
│     ├─ Core/          Jam.Core.asmdef         (Mimari, KİLİTLİ)
│     │  ├─ Events/ ├─ State/ ├─ Interaction/ ├─ Data/ └─ Bootstrap/
│     ├─ Office3D/      Jam.Office3D.asmdef     (Sarp)
│     │  ├─ Player/ ├─ Interactables/ ├─ Director/ ├─ Ghost/ ├─ Rendering/ └─ Debug/
│     ├─ Cassettes2D/   Jam.Cassettes2D.asmdef  (Bilge)
│     │  ├─ Player/ ├─ Abilities/ ├─ World/{C1,C2} └─ Flow/   (Bilge)
│     │  └─ C3/                    K3 Arkeoloji (Sarp)
│     ├─ Shell/         Jam.Shell.asmdef        (Bilge)
│     │  ├─ Flow/ ├─ UI/ ├─ Audio/ └─ Dialogue/
│     └─ Editor/        Jam.Editor.asmdef       (yalnızca Editor platformu; herkes kendi dosyası)
├─ Plugins/Demigiant/              DOTween (yerinden OYNATMA)
└─ ThirdParty/<PaketAdı>/          Onaylı CC0/CC-BY paketler + lisans dosyası (CLAUDE.md §8; satırı CREDITS.md'de). Asset Store YOK.
```

> Brief'te Bilge'nin klasörü `Scripts/UI/` idi. Akış, ses ve diyalog da ona ait olduğu için hepsi tek asmdef'te toplansın diye `Scripts/Shell/` altında birleştirildi.

### 3.1 Assembly Definition referansları

| asmdef | Referanslar |
|---|---|
| `Jam.Core` | (yok, sadece UnityEngine) |
| `Jam.Office3D` | Jam.Core, Unity.InputSystem, Unity.Cinemachine, Unity.RenderPipelines.Universal.Runtime, Unity.RenderPipelines.Core.Runtime, DOTween.Modules |
| `Jam.Cassettes2D` | Jam.Core, Unity.InputSystem, Unity.Cinemachine, DOTween.Modules |
| `Jam.Shell` | Jam.Core, Unity.InputSystem, Unity.TextMeshPro, UnityEngine.UI, DOTween.Modules, Unity.RenderPipelines.Universal.Runtime |
| `Jam.Editor` | Jam.Core (+ihtiyaca göre), **Include Platforms: Editor** |

`DOTween.Modules` asmdef'i otomatik gelmez: önce `Tools > Demigiant > DOTween Utility Panel > Create ASMDEF` çalıştırılmalı. Office3D, Cassettes2D ve Shell **birbirine referans vermez.**

---

## 4. Proje ayarları (sahibi: Sarp, değişiklik talebi Sarp'a)

**Editor:** Version Control → Visible Meta Files · Asset Serialization → Force Text · Enter Play Mode Options → **varsayılan (Domain Reload AÇIK)**.
**Player:** Active Input Handling → *Input System Package (New)*.

**Layers**
| # | Layer | Kullanım |
|---|---|---|
| 6 | Interactable | 3D etkileşim raycast'i |
| 7 | Ground2D | 2D zemin (donmuş top da bu layer'a geçer) |
| 8 | Player2D | 2D oyuncu |
| 9 | Freezable2D | Donmamış top |
| 10 | EraAncient | Kaset 3, antik dönem katıları |
| 11 | EraRuined | Kaset 3, yıkık dönem katıları |
| 12 | Hazard2D | KillZone tetikleyicileri |

**Sorting Layers (2D):** Background, Midground, Ground, Props, Player, Foreground, FX, UIWorld.

**Ortak piksel ızgarası (Grafik puanı: "tek bütün")**
- İç çözünürlük her iki tarafta da **480×270**: 3D'de RenderTexture, 2D'de Pixel Perfect Camera. 16:9 oranında 1080p'ye 4× tam sayı ölçekleme verir.
- 2D: **16×16 tile, PPU 16.**
- Renk: Faruk'un tek paleti. 3D ofis paletin soğuk ucunu, kasetler sıcak ucunu kullanır. Final hikâye ofisi sıcak uca taşır.

---

## 5. Core sözleşmeleri (`Jam.Core`)

### 5.1 Event kanalları — `Core/Events/`

```csharp
namespace Jam.Core.Events
{
    /// Parametresiz kanal.
    [CreateAssetMenu(menuName = "Jam/Events/Void Event", fileName = "EVT_")]
    public class GameEventSO : ScriptableObject
    {
        public event System.Action Raised;
        public void Raise();                       // logRaises açıksa Console'a "[EVT] name" yazar
        // [SerializeField] bool logRaises;  (Editor'da debug için)
    }

    /// Tek parametreli kanal tabanı. Unity generic SO'yu serileştiremediği için her T'ye bir alt sınıf açılır.
    public abstract class GameEventSO<T> : ScriptableObject
    {
        public event System.Action<T> Raised;
        public void Raise(T value);
    }

    // Somut tipler (her biri kendi [CreateAssetMenu]'süyle):
    public sealed class BoolEventSO      : GameEventSO<bool> { }
    public sealed class IntEventSO       : GameEventSO<int> { }
    public sealed class FloatEventSO     : GameEventSO<float> { }
    public sealed class StringEventSO    : GameEventSO<string> { }
    public sealed class StoryBeatEventSO : GameEventSO<Jam.Core.State.StoryBeat> { }
    public sealed class CassetteEventSO  : GameEventSO<Jam.Core.Data.CassetteDefinitionSO> { }
    public sealed class AudioCueEventSO  : GameEventSO<Jam.Core.Data.AudioCueSO> { }

    /// Kod yazmadan Inspector'dan tepki bağlamak için (Faruk da kullanabilir).
    public sealed class GameEventListener : MonoBehaviour
    {
        // [SerializeField] GameEventSO channel; [SerializeField] UnityEvent response;
    }
}
```

### 5.2 Kanal kataloğu (`ScriptableObjects/Events/`)

| Asset | Tip | Yayınlayan | Dinleyen | Anlamı |
|---|---|---|---|---|
| `EVT_BeatChanged` | StoryBeatEventSO | **yalnız** TimelineStateSO | OfficeDirector, GhostController, BeatVisibility, AudioManager | Hikâye ilerledi |
| `EVT_DialogueRequested` | StringEventSO | OfficeDirector, DialogueTrigger, Cassette scriptleri | DialogueService | `conversationId` oynat |
| `EVT_DialogueFinished` | StringEventSO | DialogueService | OfficeDirector, (gerekirse) kaset scriptleri | `conversationId` bitti |
| `EVT_InteractPromptChanged` | StringEventSO | PlayerInteractor | InteractPromptView | Gösterilecek metin; `""` = gizle |
| `EVT_CassetteEnterRequested` | CassetteEventSO | CassetteInteractable (Office) | SceneFlowController | Oyuncu kaseti taktı |
| `EVT_CassetteCompleted` | CassetteEventSO | CassetteGoal (Cassette) | SceneFlowController | Kaset bitti (ödül alındı) |
| `EVT_OfficeActiveChanged` | BoolEventSO | SceneFlowController | OfficeSceneRoot | `false` = ofisi askıya al |
| `EVT_NewGameRequested` | GameEventSO | MainMenuController | SceneFlowController | Yeni oyun |
| `EVT_GameFinished` | GameEventSO | FinalVideoController | SceneFlowController | Video bitti, menüye dön |
| `EVT_CreditsRequested` | GameEventSO | SceneFlowController (final akışının sonu) | MainMenuController | Menü açıldı, jeneriği otomatik oynat (v1.3) |
| `EVT_TimeWarp` | FloatEventSO | TimeAbility'ler, OfficeDirector | AudioManager, post-FX | Hedef pitch (1 = normal) |
| `EVT_TimeFreezeToggled` | BoolEventSO | TimeFreezeAbility | Freezable | Kaset 1 |
| `EVT_RewindToggled` | BoolEventSO | TimeRewindAbility | Rewindable | Kaset 2 (`true` = geri sarılıyor) |
| `EVT_EraChanged` | BoolEventSO | EraShiftAbility | EraVariant, DiggableWall | Kaset 3 (`true` = Antik) |
| `EVT_FossilCollected` *(v1.4)* | IntEventSO | FossilTracker | FossilGate, FossilBarHud | Kaset 3: bulunan fosilin indeksi (0..3) |
| `EVT_PlaySfx` | AudioCueEventSO | herkes (2D/UI sesleri) | AudioManager | Konumsuz SFX |
| `EVT_MusicVolumeChanged` *(v1.6)* | FloatEventSO | AudioSettingsPanel (B-07) | AudioManager | Müzik ses düzeyi, doğrusal 0..1. Mikser yokken AudioSource.volume'a, mikser gelince `MusicVolume` parametresine uygulanır |
| `EVT_SfxVolumeChanged` *(v1.6)* | FloatEventSO | AudioSettingsPanel (B-07) | AudioManager | SFX ses düzeyi, doğrusal 0..1 (aynı kural, `SfxVolume`) |
| `EVT_PlayMusic` | AudioCueEventSO | SceneFlow, OfficeDirector | AudioManager | `null` = müziği kıs |
| `EVT_RewindEnergyChanged` *(v1.2)* | FloatEventSO | RewindEnergy (K2) | RewindEnergyHud | Terebentin oranı 0..1 |
| `EVT_OsdTextRequested` *(v1.2)* | StringEventSO | Room, PlayerRespawner (kasetler) | OsdView | VHS köşe yazısı (oda adı, "◀◀ REW"); metin Inspector'dan |

### 5.3 Durum — `Core/State/`

```csharp
namespace Jam.Core.State
{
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

    /// Beat yardımcıları (CassetteId 1..3).
    public static class StoryBeats
    {
        public static StoryBeat Ready(CassetteId id);    // 30 + 10*id
        public static StoryBeat Playing(CassetteId id);  // Ready + 1
        public static StoryBeat Return(CassetteId id);   // Ready + 2
        public static GhostStage GhostStageOf(StoryBeat b);
        public static int CompletedCassettes(StoryBeat b);
    }

    [CreateAssetMenu(menuName = "Jam/State/Timeline State")]
    public sealed class TimelineStateSO : ScriptableObject
    {
        public const string FrozenClock = "01:29";

        // [SerializeField] StoryBeatEventSO beatChanged;
        // [SerializeField] StoryBeat editorStartBeat = StoryBeat.A1_Elevator;
        // Runtime alanlar [System.NonSerialized] — asset'e YAZILMAZ.

        public StoryBeat CurrentBeat { get; }
        public GhostStage GhostStage { get; }          // CurrentBeat'ten türetilir
        public StoryBeat EditorStartBeat { get; }

        public void ResetRuntime(StoryBeat startBeat);  // Yalnız GameBootstrap çağırır. beatChanged yayınlar.
        public bool AdvanceTo(StoryBeat next);          // Yalnız İLERİ. Geri/aynı → false + LogWarning.
                                                        // Yalnız OfficeDirector ve SceneFlowController çağırır.
#if UNITY_EDITOR
        public void DebugForceBeat(StoryBeat beat);     // Test kısayolu; kuralları atlar
#endif
    }

    /// Birden fazla sistemin aynı anda input kilitlemesini güvenle yönetir (diyalog + geçiş + pause).
    [CreateAssetMenu(menuName = "Jam/State/Input Lock")]
    public sealed class InputLockSO : ScriptableObject
    {
        public event System.Action<bool> Changed;       // Yalnız kilit durumu DEĞİŞİNCE
        public bool IsLocked { get; }
        public void Acquire(Object owner);              // owner = çağıran bileşen (this)
        public void Release(Object owner);
        public void ResetRuntime();                     // GameBootstrap çağırır
    }
}
```

**Beat → Hayalet tablosu (`StoryBeats.GhostStageOf`)**
| Beat aralığı | GhostStage | Ofiste davranış (Sarp) |
|---|---|---|
| None … A1_Coworker | Hidden | Yok |
| A1_Chores … A2_C1_Playing | Fear | Floresan titrer, arkadan adım sesi, koridorda siluet belirip kaybolur |
| A2_C1_Return … A2_C2_Playing | Silent | Korku sesleri kesilir, hayalet görünmez |
| A2_C2_Return … A2_C3_Return | Support | Lambayı yakar, uzakta sakin durur |
| A3_Confrontation | Waiting | Kapının önünde bekler, yaklaşınca yüzü görünür |
| A3_Ending | Hidden | Video oynar |

> **Kasetlerde hayalet kuralı (Bilge):** 2D hayalet ipucu **vermez**, yolu kolaylaştırmaz. Yalnızca `CassetteGoal` tetiklendikten sonra ödülün yanında belirir, sessizce onay verir ve kaybolur.

### 5.4 Etkileşim — `Core/Interaction/`

```csharp
namespace Jam.Core.Interaction
{
    /// 3D ofisteki HER etkileşimli obje bunu uygular (kapı, otomat, mühür, telefon, kaset, hayalet).
    public interface IInteractable
    {
        string Prompt { get; }                          // Inspector'dan gelir. Örn. "[E] Mühürle"
        bool CanInteract(GameObject interactor);        // Beat'e/duruma göre uygun mu?
        void Interact(GameObject interactor);
    }
}
```

### 5.5 Veri — `Core/Data/`

```csharp
namespace Jam.Core.Data
{
    public enum CassetteId { None = 0, Basketball = 1, Painting = 2, Archaeology = 3 }

    public static class SceneNames
    {
        public const string Boot = "_Boot", MainMenu = "MainMenu", Office = "Office_3D";
    }

    [CreateAssetMenu(menuName = "Jam/Data/Cassette Definition", fileName = "CAS_")]
    public sealed class CassetteDefinitionSO : ScriptableObject
    {
        public CassetteId Id { get; }
        public string SceneName { get; }                // "Cassette_1"
        public string Title { get; }                    // "Son Saniye"
        public string CollectibleName { get; }          // "Kurutulmuş Çiçek & Bileklik"
        public Sprite VhsLabel { get; }
        public Color AccentColor { get; }
        public AudioCueSO Music { get; }
    }

    [CreateAssetMenu(menuName = "Jam/Audio/Audio Cue", fileName = "CUE_")]
    public sealed class AudioCueSO : ScriptableObject
    {
        public AudioClip[] Clips { get; }
        public float Volume { get; }                    // 0..1
        public Vector2 PitchRange { get; }              // (1,1) = sabit
        public bool Loop { get; }
        public UnityEngine.Audio.AudioMixerGroup Output { get; }
        public AudioClip PickClip();                    // Rastgele seçim
    }

    [CreateAssetMenu(menuName = "Jam/Data/Dialogue Database")]
    public sealed class DialogueDatabaseSO : ScriptableObject
    {
        public TextAsset[] Files { get; }               // Faruk tüm json'ları buraya sürükler
    }

    // ---- JSON DTO'ları (JsonUtility uyumlu: public alan, dizi, sözlük YOK) ----
    [System.Serializable] public sealed class DialogueFile     { public int version; public SpeakerData[] speakers; public ConversationData[] conversations; }
    [System.Serializable] public sealed class SpeakerData      { public string id; public string displayName; public string color; }
    [System.Serializable] public sealed class ConversationData { public string id; public string type; public string contact; public string clock; public LineData[] lines; }
    [System.Serializable] public sealed class LineData         { public string speaker; public string text; public float delay; }
}
```

### 5.6 Önyükleme — `Core/Bootstrap/`

```csharp
namespace Jam.Core.Bootstrap
{
    /// Hangi sahneyle Play'e basılırsa basılsın _Boot yüklü olur.
    public static class BootLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnsureBootLoaded();                 // _Boot yüklü değilse Additive yükle
    }
}
```

---

## 6. Modül sözleşmeleri (yalnız sorumluluklar ve public API)

### 6.1 `Jam.Office3D` (Sarp)

| Sınıf | Sorumluluk | Bağımlılıklar (Inspector) |
|---|---|---|
| `FirstPersonController` | CharacterController ile yürüme ve bakma, hafif head-bob. `InputLockSO` kilitliyken durur. API: `SetInputEnabled(bool)`, `CameraPivot`. | FpsConfigSO, InputActionReference×2, InputLockSO |
| `FpsConfigSO` | Hız, hassasiyet, yerçekimi, bob ayarları | — |
| `PlayerInteractor` | Kameradan SphereCast atar, `IInteractable` bulur. Prompt'u **değiştiğinde** yayınlar, E'ye basılınca `Interact` çağırır. | EVT_InteractPromptChanged, InputLockSO |
| `InteractableBase` (abstract) | `IInteractable` + Inspector'dan `prompt` alanı + odak vurgusu (emission/outline) | — |
| `ChoreInteractable` | Otomat, mühür, telefon. Bittiğinde `OfficeDirector`'a C# event ile değil, **UnityEvent** ile bildirir (aynı sahne). | TimelineStateSO (okuma) |
| `CassetteInteractable` | `CanInteract` = `CurrentBeat == StoryBeats.Ready(id)`; `Interact` → EVT_CassetteEnterRequested | CassetteDefinitionSO, TimelineStateSO |
| `DialogueTrigger` | Trigger hacmine girilince ve beat uygunsa bir kez `conversationId` ister | EVT_DialogueRequested |
| `OfficeDirector` | Perde 1 sırası, 3 görev sayacı, dönüş sekansları, final. **AdvanceTo çağırabilen 1. yönetmen.** | TimelineStateSO, EVT_BeatChanged, EVT_DialogueFinished, EVT_DialogueRequested |
| `BeatVisibility` | `showFrom` / `hideFrom` beat aralığında objeyi açar/kapatır. Kod yazmadan ofisi aşamalı değiştirmenin aracı (çiçek solgun/canlı, ödüller, portre, Excel). | EVT_BeatChanged, TimelineStateSO |
| `BeatLightPreset` | Beat'e göre ışık rengi/şiddeti ve Volume ağırlığını DOTween ile geçirir (soğuk → sıcak) | EVT_BeatChanged |
| `GhostController` | `GhostStage`'e göre davranış (titreme, adım sesi, siluet, kapıda bekleme). Ses konumsaldır (kendi AudioSource'u). | EVT_BeatChanged, TimelineStateSO |
| `OfficeSceneRoot` | EVT_OfficeActiveChanged(false) → oyuncu girişini, Office kamerasını, `RetroScreen` canvas'ını ve AudioListener'ı kapatır **ve ofisteki tüm `AudioSource`'ları susturur** (aşağıdaki not). true → hepsini geri açar. | EVT_OfficeActiveChanged |

> **Ofis sesi susturma kuralı (v1.1):** Ofis askıdayken yalnız AudioListener'ı kapatmak yetmez. Kaset sahnesinin listener'ı devreye girince ofisteki 3D sesler (floresan vızıltısı, hayalet) uzaktan duyulmaya devam eder. `OfficeSceneRoot` askıya alırken kendi hiyerarşisindeki (`GetComponentsInChildren<AudioSource>(true)`, her askıya almada yeniden taranır) tüm kaynaklara `mute = true` yazar ve önceki `mute` değerlerini saklar. Geri açılırken saklanan değerleri geri yükler. `Pause()` kullanılmaz: askıdayken `Play()` çağrılırsa duraklatılmış kaynak yeniden çalar, `mute` ise buna dayanıklıdır. **Kural:** Ofiste ses çalan her obje (dinamik oluşturulanlar dahil) `OfficeSceneRoot`'un altındaki tek bir `OfficeRoot` objesinin çocuğu olmalı.
| `RetroScreen` | Kamerayı 480×270 Point-filter RenderTexture'a çizer, tam ekran RawImage'da gösterir | Camera, RawImage |
| `FinalVideoController` | A3_Ending'de VideoPlayer'ı oynatır; bitince EVT_GameFinished | EVT_BeatChanged, VideoPlayer |

### 6.2 `Jam.Cassettes2D` (Bilge)

```csharp
namespace Jam.Cassettes2D
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class Player2DController : MonoBehaviour   // 3 kasette AYNI prefab
    {
        // [SerializeField] Player2DConfigSO config; InputActionReference move, jump; InputLockSO inputLock;
        public bool IsGrounded { get; }
        public Vector2 Velocity { get; }
        public int Facing { get; }                       // -1 / +1
        public event System.Action Jumped;
        public event System.Action Landed;
        public void SetInputEnabled(bool enabled);
        public void Teleport(Vector2 worldPosition);     // Respawn / checkpoint
        public void AddImpulse(Vector2 impulse);         // Trambolin, itme
    }

    public sealed class Player2DConfigSO : ScriptableObject
    {
        // MoveSpeed, Acceleration, Deceleration, AirControl,
        // JumpHeight, TimeToApex, FallGravityMultiplier, MaxFallSpeed, JumpCutMultiplier,
        // CoyoteTime, JumpBufferTime, GroundMask, GroundCheckDistance
    }

    /// Kasete özel zaman yeteneği. Player prefab'ına kasete göre TEK BİR TANE eklenir. (v1.2: tam imza B-04'te)
    public abstract class TimeAbilityBase : MonoBehaviour
    {
        // [SerializeField] InputActionReference action; InputLockSO inputLock; FloatEventSO timeWarp;
        // CinemachineImpulseSource impulse; AudioCueEventSO playSfx; string displayName;
        public string DisplayName { get; }               // HUD (Inspector'dan)
        public bool IsActive { get; protected set; }
        protected abstract void OnPressed();
        protected virtual void OnReleased() { }
        protected void PlayFeedback(float warpPitch, AudioCueSO sfx);   // EVT_TimeWarp + impulse + ses
        protected void ResetWarp();                                     // EVT_TimeWarp(1)
    }
    // TimeFreezeAbility   (Kaset 1, [F])   → EVT_TimeFreezeToggled
    // TimeRewindAbility   (Kaset 2, [R] basılı tut) → EVT_RewindToggled
    // EraShiftAbility     (Kaset 3, [Q])   → EVT_EraChanged. Oyuncu hedef çağın katısıyla çakışıyorsa geçişi REDDEDER.
}
```

| Dünya bileşeni | Sorumluluk |
|---|---|
| `BallThrower` (K1) | Topu fareyle ya da J ile 45° atar. **En fazla 2 top** (v1.2); 3. atış en eskiyi yok eder |
| `Freezable` (K1) | Donunca: `bodyType = Kinematic`, hız sıfır, layer Ground2D. Çözülünce eski haline döner. |
| `Rewindable` (K2) | Ring buffer (`pos`, `rot`, `active`, `customFloat`) kaydeder, geri sarılırken oynatır. Islak boya: `customFloat` = erime oranı. |
| `DissolvingPlatform` (K2) | Basılınca erir; durumunu `Rewindable`'a `customFloat` olarak verir |
| `EraVariant` (K3) | `ancientRoot` / `ruinedRoot` arasında geçiş yapar |
| `KillZone` / `Checkpoint` / `PlayerRespawner` / `Room` | Tehlike = <1 sn'de son checkpoint + oda reset (`IRoomResettable`). Room: Cinemachine oda kamerası + OSD oda adı (v1.2, B-04) |
| `CassetteGoal` | Ödül alınınca: input kilitlenir → 2D hayalet onay animasyonu → EVT_CassetteCompleted |
| `BasketHoop` + `ShotClock` (K1) | Şut saati 00:24'ten sayar; basket → saat `00:01`'de donar → `CassetteGoal.Activate()` |
| `EraShiftAbility` / `EraVariant` (K3, **Sarp**) | `Scripts/Cassettes2D/C3/`, S-05. Oynanış: `docs/CASSETTE_DESIGN.md` §5 |
| `PickaxeTool` / `DiggableWall` / `FossilPickup` / `FossilTracker` / `FossilGate` (K3, **Sarp**, v1.4) | Kazma, çağa göre dayanıklı kazılabilir duvar (Antik 3 / Yıkık 1 vuruş), gizli fosil (4 adet, hepsi sunak kapısını açar), `FossilBarHud` köşe çubuğu (gölge → fosil). Zaman mekaniği değildir; K3'ün ek mekaniği. |
| `FossilGuardian` / `GuardianBolt` / `C3PlayerHitReceiver` (K3, **Sarp**, v1.4) | Antik'te ok atan muhafız (havuz mermisi), Yıkık'ta aynı yerde zararsız kemik yığını. Çağ değişince uçan ok yok olur. |

> **Kaset oynanış tasarımı (v1.2):** Her kaset 3 oda (Öğret → Kombine → Zirve). Ayrıntı ve ölçüler `docs/CASSETTE_DESIGN.md`, iş emirleri `docs/work-orders/`.

### 6.3 `Jam.Shell` (Bilge)

| Sınıf | Sorumluluk |
|---|---|
| `GameBootstrap` | `_Boot`: `TimelineStateSO.ResetRuntime` + `InputLockSO.ResetRuntime`; hangi sahnelerin yüklü olduğuna bakarak başlangıç akışını seçer |
| `SceneFlowController` | Menü → ofis, ofis ↔ kaset, final → menü geçişleri. **AdvanceTo çağırabilen 2. yönetmen.** |
| `VhsTransition` | Tam ekran VHS efekti (statik, tracking çizgisi, tape sesi). API: `Tween PlayInsert()`, `Tween PlayRewind()`, `Tween PlayReveal()` |
| `DialogueService` | Boot'ta `DialogueDatabaseSO`'daki tüm JSON'ları `Dictionary<string, ConversationData>`'ya yükler. İstek gelince türüne göre View'a yönlendirir, input'u kilitler, bitince EVT_DialogueFinished yayınlar. Bilinmeyen ID → LogError + anında Finished. |
| `DialogueView` | Alt bant diyalog kutusu, TMP typewriter (DOTween), Space/E ile ilerler |
| `SmsView` | Telefon arayüzü: baloncuklar (player sağda), "yazıyor..." göstergesi, bildirim sesi, saat = `clock` |
| `InteractPromptView` | EVT_InteractPromptChanged → prompt'u göster/gizle (fade) |
| `PauseMenu` | Esc → `timeScale` 0, InputLock, mixer snapshot |
| `MainMenuController` | Başla / Ayarlar (ses) / Çıkış |
| `AudioManager` | Mixer grupları: Master, Music, SFX, Ambience, Voice. EVT_TimeWarp → `MusicPitch`/`SfxPitch` exposed parametrelerini DOTween ile kaydırır. EVT_PlaySfx/PlayMusic oynatır. Diyalog sırasında müziği kısar (ducking). |

**Ses kuralı:** Konumsal 3D sesler (hayalet adımı, otomat) sahibinin kendi `AudioSource`'undan çalınır, Output = `Mixer/SFX`. Konumsuz sesler (UI, 2D, müzik) `EVT_PlaySfx`/`EVT_PlayMusic` ile çalınır.

---

## 7. Akış senaryoları

### 7.1 Kasete giriş
```
CassetteInteractable.Interact → EVT_CassetteEnterRequested(CAS_n)
SceneFlowController:
  1. inputLock.Acquire(this)
  2. await VhsTransition.PlayInsert()             (ekran karlanır, EVT_TimeWarp(0.6))
  3. EVT_OfficeActiveChanged(false)
  4. LoadSceneAsync(CAS_n.SceneName, Additive) → SetActiveScene
  5. timeline.AdvanceTo(StoryBeats.Playing(n))
  6. EVT_PlayMusic(CAS_n.Music) · await PlayReveal() · EVT_TimeWarp(1)
  7. inputLock.Release(this)
```
### 7.2 Kasetten dönüş
```
CassetteGoal → (2D hayalet onayı biter) → EVT_CassetteCompleted(CAS_n)
SceneFlowController:
  1. Acquire · await PlayRewind() (geri sarma sesi, pitch düşer)
  2. UnloadSceneAsync(CAS_n) · (Office yüklü değilse yükle) · SetActiveScene(Office)
  3. EVT_OfficeActiveChanged(true)
  4. timeline.AdvanceTo(StoryBeats.Return(n))
  5. await PlayReveal() · Release
OfficeDirector (Return beat'ini duyar) → dönüş sekansını oynatır → sonunda
  AdvanceTo(StoryBeats.Ready(n+1))   veya n==3 ise   AdvanceTo(A3_Confrontation)
```
### 7.3 Diyalog / SMS
```
Herhangi biri → EVT_DialogueRequested("a1_coworker")
DialogueService: inputLock.Acquire → View oynatır → inputLock.Release → EVT_DialogueFinished("a1_coworker")
OfficeDirector: Finished'ı duyar, ID'ye göre sonraki adıma geçer.
```

---

## 8. Diyalog ve SMS JSON şeması (Faruk)

**Konum:** `Assets/_Project/Data/Dialogue/`. Dosyalar: `speakers.json`, `act1.json`, `act2.json`, `act3.json`.
**Kodlama:** UTF-8. Türkçe karakterler doğrudan yazılır (ç ğ ı İ ö ş ü).
Her dosya aynı kök yapıyı kullanır; loader hepsini birleştirir.

```json
{
  "version": 1,
  "speakers": [
    { "id": "player",     "displayName": "Ben",           "color": "#E8D9B5" },
    { "id": "girlfriend", "displayName": "Ela",           "color": "#F2A07B" },
    { "id": "coworker",   "displayName": "Murat",         "color": "#9FB4C7" }
  ],
  "conversations": [
    {
      "id": "a1_elevator_sms",
      "type": "sms",
      "contact": "girlfriend",
      "clock": "23:47",
      "lines": [
        { "speaker": "player",     "text": "Mesaiye kaldım. Hafta sonu sana güzel bir hediye alacağım, söz.", "delay": 0.0 },
        { "speaker": "girlfriend", "text": "Pahalı hediyeler istemiyorum. Hayallerinden bahseden eski seni özlüyorum.", "delay": 2.0 }
      ]
    },
    {
      "id": "a1_coworker",
      "type": "dialogue",
      "contact": "",
      "clock": "",
      "lines": [
        { "speaker": "coworker", "text": "Hâlâ burada mısın? Ben kaçıyorum.", "delay": 0.0 },
        { "speaker": "player",   "text": "Birinin şu faturaları bitirmesi lazım.", "delay": 0.0 }
      ]
    }
  ]
}
```
> İsimler (Ela, Murat) örnektir; Faruk istediği gibi değiştirir. `speakers` dizisi yalnızca `speakers.json`'da dolu olur, diğer dosyalarda `[]` kalır.

**Alan kuralları**
| Alan | Zorunlu | Kural |
|---|---|---|
| `id` | ✔ | küçük harf, `perde_sahne_konu` biçiminde. Kod bu ID'yi kullanır, **sonradan değiştirilmez.** |
| `type` | ✔ | `"dialogue"` (alt bant kutusu) ya da `"sms"` (telefon ekranı) |
| `contact` | sms'te ✔ | Telefonun başlığındaki kişinin `speaker id`'si. Diyalogda `""` |
| `clock` | sms'te ✔ | Telefonda görünen saat. `01:29` sonrası hep `"01:29"` |
| `lines[].speaker` | ✔ | `speakers` içindeki bir id. SMS'te `player` sağ balonda görünür |
| `lines[].text` | ✔ | Diyalogda ≤ 90, SMS'te ≤ 120 karakter. TMP etiketleri serbest: `<i>`, `<b>`, `<color=#hex>` |
| `lines[].delay` | ✔ | Satırdan önce bekleme (sn). SMS'te bu süre boyunca "yazıyor..." görünür. `0` = varsayılan |

**Zorunlu ID listesi (kod bunlara bağlanacak)**
| ID | Tür | Nerede |
|---|---|---|
| `a1_elevator_sms` | sms | Asansör |
| `a1_coworker` | dialogue | Ofis girişi |
| `a1_chore_vending`, `a1_chore_stamp`, `a1_chore_phone` | dialogue | Her görevden sonra kısa iç ses (1–2 satır) |
| `a1_cassette1_appears` | dialogue | Masada Kaset 1 belirince |
| `a2_c1_return` | dialogue | Fatura buruşturma anı |
| `a2_c2_return_sms` | sms | "Hâlâ ofiste misin?" |
| `a2_c3_return` | dialogue | Ofis ısınınca iç ses |
| `a3_door` | dialogue | Hayalete yaklaşınca (video öncesi son satır) |

Son SMS ("Mesai bitti. İstifa ettim...") **MP4'ün içindedir**, JSON'da yer almaz.

**Kontrol:** Kaydetmeden önce dosyayı jsonlint.com'a yapıştır. Sondaki fazla virgül `JsonUtility`'yi sessizce bozar.

---

## 9. Input haritaları

| Asset (sahibi) | Map | Action | Tip | Varsayılan tuş |
|---|---|---|---|---|
| `Controls_3D` (Sarp) | Player3D | Move | Value/Vector2 | WASD |
| | | Look | Value/Vector2 | Mouse delta |
| | | Interact | Button | E |
| `Controls_2D_UI` (Bilge) | Player2D | Move | Value/Vector2 | A/D, ←/→ |
| | | Jump | Button | Space, W |
| | | Throw | Button | Mouse0, J (K1) |
| | | Freeze | Button | F (K1) |
| | | Rewind | Button (Hold) | R (K2) |
| | | EraShift | Button | Q (K3) |
| | UI | Pause | Button | Esc |
| | | Advance | Button | Space, E, Mouse0 |

---

## 10. Render

- **URP Asset → Renderer List:** `[0] Office_Renderer` (Universal), `[1] Cassette_Renderer2D` (Renderer 2D). Her kamera kendi index'ini seçer.
- **Office:** Kamera → `RT_Retro` (480×270, Filter: Point, Depth 24) → `RetroScreen` RawImage. Bloom + Color Grading ve Vignette için Office Volume kullanılır. İsteğe bağlı: Shader Graph ile vertex snapping (PS1 titremesi).
  - *Yedek plan:* RT sorun çıkarırsa URP Asset → Render Scale 0.25 + Upscaling Filter: Nearest-Neighbor.
- **Cassette:** Pixel Perfect Camera (Ref. 480×270, PPU 16), Cinemachine follow + Confiner2D, 2D Light ile sıcak ton.
- **UI her zaman keskin 1920×1080 (v1.1):** Tüm UI (SMS, diyalog, menü, prompt, pause, VHS geçişi) **Screen Space - Overlay** canvas'tır ve 480×270 RenderTexture'a **asla girmez.** Canvas Scaler: Scale With Screen Size, referans 1920×1080, Match 0.5. `RetroScreen`'in RawImage canvas'ı Office sahnesindedir ve **Sort Order 0**'dır. `_Boot`'taki UI canvas'ları: Diyalog/SMS/Prompt = 100, VHS geçişi = 200, Pause = 300. Böylece piksel görüntü altta, UI üstte keskin kalır. Office askıya alınınca `RetroScreen` canvas'ı da kapanır (aksi halde 2D kasetin üstünü örter).
- **Cinemachine kullanımı:** Ofiste FPS kamerası, kapıdaki yüzleşmede dolly'li kamera, kasetlerde takip kamerası.
- **Video:** `final_cinematic.mp4` (H.264, 1920×1080, 30 fps, AAC ses). VideoPlayer → Render Mode: Camera Near Plane.

---

## 11. Debug kancaları

- `TimelineStateSO.EditorStartBeat`: Office doğrudan açılınca bu beat'ten başlar. Örneğin Kaset 2 dönüşünü test etmek için `A2_C2_Return` seçilir.
- `GameEventSO.logRaises`: Her kanal asset'inde açılabilir.
- `Jam.Editor` menüsü: `Jam/Jump To Beat/...` (DebugForceBeat), `Jam/Validate Dialogue JSON`.
- **`Jam/Setup/...` (v1.2, S-00):** klasörler, layer/sorting layer + Physics2D matrisi, EVT_*/State/CAS asset'leri, sahneler + build sırası, durum raporu. Hepsi Unity API'siyle çalışır (YAML elle düzenlenmez) ve idempotenttir. Kod: `Scripts/Editor/Setup/`.
- Development build'de `F1`: beat HUD'u (`#if UNITY_EDITOR || DEBUG`; Unity 6.6 DEVELOPMENT_BUILD sembolünü eskimiş sayıyor).

---

## 12. Değişiklik günlüğü
| Sürüm | Tarih | Değişiklik |
|---|---|---|
| v1 | 17.12 | İlk sözleşme |
| v1.1 | 17.12 | Core-00 yazıldı (`core-v1`). UI canvas'ları 1920×1080 keskin (§10). `OfficeSceneRoot` ofis seslerini mute eder (§6.1). `AudioCueSO.PickPitch()` eklendi. `ConversationTypes` sabitleri eklendi. Her `ScriptableObject`/`MonoBehaviour` sınıfı kendi dosyasında (Unity kuralı). |
| v1.2 | 17.12 | K3 sahipliği Sarp'a (`Cassette_3`, `Scripts/Cassettes2D/C3/`). Yeni kanallar `EVT_RewindEnergyChanged`, `EVT_OsdTextRequested`. TimeAbilityBase imzası genişledi (Core değil). BallThrower 2 top. `Jam/Setup` menüleri. Kaset tasarımı → `docs/CASSETTE_DESIGN.md`. |
| v1.3 | 18.12 | Harici varlık kuralı (CLAUDE.md §8): CC0 > CC-BY, Asset Store yasak, `CREDITS.md` zorunlu. `ThirdParty/<PaketAdı>/` lisans dosyasıyla. `Data/Credits/credits_roll.txt` jenerik metni (B-07 `CreditsRoll` okur). Yeni kanal `EVT_CreditsRequested` (final video → menü → jenerik). Office_3D graybox `Jam > Setup > 9`. |
| v1.4 | 18.12 | K3 genişledi (4 oda, ~8–10 dk): kazma + 4 gizli fosil (HUD çubuğu) + safari teması (ağaç/çalı/kaya/diken) + Antik'te silahlı/Yıkık'ta kemik muhafızlar. Yeni kanal `EVT_FossilCollected` (IntEventSO, mevcut tipten asset: Core değişikliği yok). Tasarım `docs/CASSETTE_DESIGN.md` §5, iş emri `docs/work-orders/S-05c.md`. |
| v1.5 | 19.12 | S-07 açılış kilitlenmesi: `Act1Exit`, `ExitDoorInteractable`, `LockPanel`, `LockdownEffect`, `LockUnlockEffect`; `ElevatorDoors.Close`; `OfficeDirector.act1Exit` (boşsa eski akış). Beat eklenmedi. 3D final önerisi ve Core talebi (`A3_Boss/Descent/Street`) `docs/STORY_REVISION.md` §B — onay bekliyor. |
| v1.6 | 19.12 | B-07 (Bilge): yeni kanallar `EVT_MusicVolumeChanged`, `EVT_SfxVolumeChanged` (FloatEventSO, mevcut tipten asset: Core değişikliği yok). Projede `MainMixer` henüz yok: ses düzeyi doğrudan uygulanır. `Controls_2D_UI` ilerleme tuşuna Enter eklendi (jenerik atla + diyalog ilerletir); Pause açıkken diyalog ilerlemez. |
