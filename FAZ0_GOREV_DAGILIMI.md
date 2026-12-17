# Faz 0 — Ön Hazırlık (17–18 Aralık)

**Amaç:** Cumartesi 10:00'da üç kişi de aynı Unity sürümünde, aynı repo'yu derleyip açabilsin. Core sözleşmeleri kilitlensin; herkesin kendi sandbox'ında çalışan ilk parçası olsun. Jam'e **sıfır kurulum işiyle** girilsin.

> ⚠️ **Önce bunu kontrol edin:** Jam kuralları önceden yazılmış kodu veya hazır asset'i yasaklıyor mu? Bazı jam'ler yalnızca genel araç ve kütüphanelere izin verir. Yasaklıyorsa Faz 0'daki kod işleri (Core-00, S-01, B-01) Cumartesi 10:00'a kayar; kurulum, sanat araştırması ve JSON taslakları yine bugün yapılır.

## Bağımlılık sırası

```
[Sarp] Proje + Git + klasör + asmdef + ayarlar  ──►  [Mimari] Core-00 (onay sonrası yazacağım)  ──►  S-01 ‖ B-01 (paralel)
[Faruk] Palet · Font · JSON taslakları · asset listesi  (bağımsız, hemen başlar)
[Bilge] Unity kurulumu · Mixer · Input taslağı · UI yerleşimi (kod yok)  (bağımsız, hemen başlar)
```

---

## Perşembe 17 Aralık (bugün)

### Sarp — Altyapı (kritik yol, akşama kadar)
1. **Sürümü kilitle:** Unity Hub'dan bir **Unity 6 LTS** sürümü seç ve tam numarasını (`6000.x.yf1`) gruba yaz. Herkes birebir aynısını kurar.
2. **Projeyi oluştur:** *Universal 3D* şablonu. Paketler:
   - Package Manager: Input System, Cinemachine (3.x), 2D Sprite, 2D Tilemap Editor, Unity UI (TMP içinde gelir)
   - Asset Store: DOTween (free) → Setup → `Create ASMDEF`
   - Window > TextMeshPro > Import TMP Essential Resources
3. **Ayarlar:** ARCHITECTURE §4'teki Editor ve Player ayarları, layer'lar ve sorting layer'lar. Bunları **sadece sen** girersin.
4. **Klasörler ve asmdef'ler:** ARCHITECTURE §3'teki ağaç ve §3.1'deki referanslar. Boş klasörler Git'e girmez; her birine `.keep` koy.
5. **Boş sahneleri oluştur:** Build Settings sırasını kur (§2). Sonra sahneleri sahiplerine devret.
6. **Git kurulumu.** Komutlar PowerShell'de, **Unity projesinin kök klasöründe** (içinde `Assets/` ve `ProjectSettings/` olan klasör) çalıştırılır:
   ```powershell
   git init
   git lfs install
   git lfs track "*.png" "*.psd" "*.fbx" "*.wav" "*.mp3" "*.ogg" "*.mp4" "*.ttf" "*.otf"
   ```
   - GitHub'ın Unity `.gitignore` şablonunu ekle.
   - `.gitattributes` dosyasına LFS satırlarının altına şunu ekle:
     `*.unity merge=unityyamlmerge eol=lf` · `*.prefab merge=unityyamlmerge eol=lf` · `*.asset merge=unityyamlmerge eol=lf`
   - Kök klasöre `CLAUDE.md`, `AGENTS.md`, `ARCHITECTURE.md`, `.claudeignore` ve `.claude/settings.json` dosyalarını koy. İlk commit'i at, push et, branch'leri aç.
7. **Kontrol:** Bilge ve Faruk clone edip Unity'de açtığında **Console'da sıfır hata** olmalı.
8. Core-00 geldiğinde commit et ve `core-v1` tag'ini at.

### Bilge — Kurulum ve kodsuz hazırlık
1. Sarp'ın kilitlediği Unity sürümünü kur; akşam clone edip projeyi aç.
2. `Settings/Input/Controls_2D_UI.inputactions` dosyasını oluştur; map ve action isimleri birebir ARCHITECTURE §9'daki gibi olsun.
3. `Audio/Mixers/MainMixer`: gruplar Master/Music/SFX/Ambience/Voice. `MusicPitch`, `SfxPitch`, `MusicVolume`, `SfxVolume` parametrelerini **expose** et.
4. `Test_UI.unity` sahnesinde kod yazmadan yerleşim yap: diyalog bandı, telefon (SMS) ekranı, prompt etiketi. Canvas Scaler → Scale With Screen Size, 1920×1080.
5. **Türkçe font tuzağı:** TMP'nin varsayılan fontunda `ğ ş ı İ Ğ Ş` yok; ekranda kare olarak görünür. Faruk'un seçtiği fonttan *Font Asset Creator* ile ASCII + `çÇğĞıİöÖşŞüÜ` karakterlerini içeren bir asset üret (ya da Dynamic atlas kullan). Test metni: **"Işığı söndür, çiğ şüpheli ağaç."**
6. VHS geçişi için 2–3 görsel referans topla (statik, tracking çizgisi, renk kayması).

### Faruk — Sanat yönü ve içerik (bugün başlar, kimseyi beklemez)
1. **Palet:** 6–8 renk. Soğuk uç ofis için, sıcak uç kasetler için. Lospec'ten başlanabilir. `Art/Palette/palette.png` + `palette.md` (HEX listesi). Bu dosya Sarp ve Bilge için de referans.
2. **Font:** Türkçe karakterleri destekleyen bir pixel font ve bir okunur gövde fontu. Lisansı ticari olmayan kullanıma ve jam'e uygun olmalı.
3. **Asset listesi:** Low-poly ofis paketi adayları (link + lisans). Sarp'la birlikte seç. İndirdikten sonra Unity içinden `Assets/ThirdParty/` altına sürükle.
4. **JSON:** `speakers.json` ve `act1.json` (`a1_elevator_sms`, `a1_coworker`, 3 görev iç sesi, `a1_cassette1_appears`). Şema için ARCHITECTURE §8'e bak; jsonlint ile kontrol et.

---

## Cuma 18 Aralık

| Kim | İş | Bitti sayılır |
|---|---|---|
| Sarp | **S-01** (Antigravity, aşağıda) | Sandbox'ta yürü, bak, E ile etkileşim |
| Sarp | Render: Renderer list, `RT_Retro` 480×270, Bloom Volume (Inspector işi) + `RetroScreen` için S-02 | Sandbox'ta PS1 görünümü + neon bloom |
| Sarp | Office graybox: koridor, masa, otomat, asansör kutuları (Faruk'un ENV prefab'ı gelince değişir) | Ölçek ve yerleşim onaylı |
| Bilge | **B-01** (Antigravity, aşağıda) | Sandbox'ta koşma ve zıplama "iyi hissettiriyor" |
| Bilge | B-02 başlığı: DialogueService + DialogueView + SmsView (prompt'unu Cuma sabahı yazarım) | Faruk'un `a1_*` JSON'u Test_UI'da oynuyor |
| Faruk | `ENV_Office.prefab` taslağı `Sandbox_Faruk`'ta (Sarp'ın graybox ölçeğine göre) | Sarp sahneye koyabiliyor |
| Faruk | Kaset 1 tile seti (16×16, PPU 16) + basket potası, top, saha | Sandbox'ta tilemap boyanabiliyor |
| Faruk | `act2.json`, `act3.json` · CC0 ses/müzik listesi · final 4 kare storyboard eskizi | Dosyalar repo'da |

**Cuma 22:00 entegrasyon kontrolü (15 dk):** Herkes kendi dalını `main`'e merge eder. Sarp temiz bir clone açar; Console sıfır hata olmalı.

---

## Antigravity iş emirleri

Ön koşul: `core-v1` tag'i repo'da (Core-00 commit edilmiş). Prompt'ları olduğu gibi kopyala.

### S-01 (Sarp)
```
# İŞ EMRİ S-01 — FPS Kontrol + Etkileşim Işını
Önce CLAUDE.md ve ARCHITECTURE.md'yi oku (özellikle §5.3 InputLockSO, §5.4 IInteractable, §6.1, §9).
Modül: Jam.Office3D. YALNIZCA şu klasörlere yaz:
  Assets/_Project/Scripts/Office3D/Player/ ve Assets/_Project/Scripts/Office3D/Debug/
Core'a dokunma. .inputactions / .unity / .prefab / .asset dosyalarını düzenleme.

## Yazılacaklar
1. FpsConfigSO.cs — [CreateAssetMenu(menuName="Jam/Config/FPS Config")]
   Alanlar ([field: SerializeField] public X {get; private set;}):
   WalkSpeed=2.2, LookSensitivity=0.08, PitchClamp=80, Gravity=-20,
   BobAmplitude=0.03, BobFrequency=7.
2. FirstPersonController.cs — [RequireComponent(typeof(CharacterController))]
   - Inspector: FpsConfigSO config, Transform cameraPivot,
     InputActionReference moveAction, lookAction, InputLockSO inputLock.
   - Yaw gövdede, pitch cameraPivot'ta (±PitchClamp). Hareket sırasında sinüs head-bob.
   - OnEnable: action'ları Enable et, inputLock.Changed'e abone ol ve mevcut durumu uygula.
     OnDisable: abonelikten çık, action'ları Disable et.
   - Kilitliyken: hareket ve bakış durur, Cursor serbest. Değilken Cursor.lockState = Locked.
   - Public API: void SetInputEnabled(bool), Transform CameraPivot {get;}.
3. PlayerInteractor.cs
   - Inspector: Transform rayOrigin, float maxDistance=2f, float radius=0.05f,
     LayerMask interactableMask, InputActionReference interactAction,
     StringEventSO promptChanged, InputLockSO inputLock.
   - Her Update: SphereCast → hit.collider.GetComponentInParent<IInteractable>().
     Odaktaki hedef ya da CanInteract sonucu DEĞİŞTİYSE promptChanged.Raise(CanInteract ? Prompt : "").
     Hedef yoksa ya da kilitliyse "". Aynı değeri tekrar yayınlama.
   - interactAction.performed && !kilitli && hedef.CanInteract(gameObject) → hedef.Interact(gameObject).
4. Debug/DebugInteractable.cs — MonoBehaviour, IInteractable.
   [SerializeField] string prompt = "[E] Test"; CanInteract → true;
   Interact → Debug.Log + transform.DOPunchScale(Vector3.one*0.15f, 0.25f).SetLink(gameObject).

## Kabul kriterleri
- Sandbox_Sarp: zemin + DebugInteractable küpü (layer Interactable). Yürünüyor ve bakılıyor.
- Küpe bakınca EVT_InteractPromptChanged bir kez "[E] Test", uzaklaşınca bir kez "" yayınlıyor (logRaises açıkken).
- E ile küp zıplıyor. InputLock Inspector'dan Acquire edilince her şey duruyor.
- Find*, singleton, Input.GetKey, başka modüle referans YOK.

## Çıktı: CLAUDE.md §4 formatı.
Inspector Kurulumu bölümünde Controls_3D.inputactions içinde açılacak action'ları da listele
(Player3D: Move Vector2 WASD, Look Vector2 Mouse delta, Interact Button E). Dosyayı ben açacağım.
```

### B-01 (Bilge)
```
# İŞ EMRİ B-01 — Ortak 2D Oyuncu Kontrolcüsü
Önce CLAUDE.md ve ARCHITECTURE.md'yi oku (özellikle §4 layer'lar, §5.3 InputLockSO, §6.2, §9).
Modül: Jam.Cassettes2D. YALNIZCA şu klasöre yaz: Assets/_Project/Scripts/Cassettes2D/Player/
Core'a dokunma. Zaman yeteneği (TimeAbility) YAZMA; bu görev sadece ortak hareket.
Bu controller 3 kasette aynen kullanılacak; kasete özel kod içermemeli.

## Yazılacaklar
1. Player2DConfigSO.cs — [CreateAssetMenu(menuName="Jam/Config/Player2D Config")]
   [field: SerializeField] public X {get; private set;} stili:
   MoveSpeed=7, Acceleration=70, Deceleration=80, AirControl=0.65,
   JumpHeight=3.2, TimeToApex=0.36, FallGravityMultiplier=1.9, MaxFallSpeed=18,
   JumpCutMultiplier=0.5, CoyoteTime=0.1, JumpBufferTime=0.12,
   GroundMask (Ground2D), GroundCheckDistance=0.06.
2. Player2DController.cs — [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
   - Public API birebir ARCHITECTURE §6.2'deki gibi: IsGrounded, Velocity, Facing,
     event Jumped, event Landed, SetInputEnabled, Teleport, AddImpulse.
   - Fizik: Rigidbody2D Dynamic, Interpolate, Continuous, freezeRotation.
     Yerçekimi ve zıplama hızı JumpHeight/TimeToApex'ten hesaplanır:
       g = 2h/t², v0 = g*t → gravityScale = g / |Physics2D.gravity.y|.
     Düşerken gravityScale *= FallGravityMultiplier; düşüş hızı MaxFallSpeed ile sınırlı.
     Hız ataması Rigidbody2D.linearVelocity ile (velocity DEĞİL).
   - Yatay: MoveTowards ile hızlanma/yavaşlama; havada AirControl çarpanı.
   - Zıplama: Coyote time + jump buffer. Tuş erken bırakılırsa yukarı hız *= JumpCutMultiplier.
   - Zemin kontrolü: Rigidbody2D.Cast(Vector2.down, ContactFilter2D(GroundMask), hits, GroundCheckDistance).
     Donmuş top Ground2D layer'ına geçeceği için otomatik zemin sayılmalı.
   - Input: InputActionReference moveAction, jumpAction (Controls_2D_UI → Player2D/Move, Player2D/Jump).
     Input Update'te okunur, fizik FixedUpdate'te uygulanır.
   - InputLockSO: OnEnable'da Changed'e abone ol + mevcut durumu uygula; kilitliyken yatay giriş 0,
     zıplama yok, yerçekimi devam eder. OnDisable'da abonelikten çık.
3. Player2DFeedback.cs — ayrı bileşen (SRP). Controller'ın Jumped/Landed event'lerini dinler,
   sprite child'ına DOTween squash & stretch uygular (.SetLink(gameObject)).
   Facing'e göre sprite'ı çevirir (flipX). Controller'a geri referans vermez.

## Kabul kriterleri
- Sandbox_Bilge: Tilemap zemin (Ground2D) + 2 platform + 1 çukur. Oyuncu (Player2D layer) kapsül/kare sprite.
- Koşma tepkili; kısa basış = alçak, uzun basış = yüksek zıplama.
  Kenardan düştükten sonraki 0.1 sn içinde hâlâ zıplanabiliyor.
  Yere değmeden hemen önce basılan zıplama yere inince çalışıyor.
- Jumped/Landed squash-stretch görünüyor. InputLock Acquire edilince oyuncu duruyor.
- Time.timeScale, Find*, singleton, Input.GetKey, Office3D/Shell referansı YOK.

## Çıktı: CLAUDE.md §4 formatı.
Inspector Kurulumu'nda Player prefab hiyerarşisini de ver
(Player2D [Rigidbody2D, CapsuleCollider2D, Controller, Feedback] > Visual [SpriteRenderer]).
```

---

## Sonraki iş emirleri (Cuma/Cumartesi, onay sonrası yazacağım)
| Kod | Kim | Başlık |
|---|---|---|
| Core-00 | Mimari → Sarp commit | Core sözleşmelerinin gerçek kodu |
| S-02 | Sarp | RetroScreen + BeatVisibility + BeatLightPreset |
| S-03 | Sarp | OfficeDirector (Perde 1) + ChoreInteractable + CassetteInteractable |
| B-02 | Bilge | DialogueService + DialogueView + SmsView |
| B-03 | Bilge | GameBootstrap + SceneFlowController + VhsTransition |
| B-04 | Bilge | TimeFreezeAbility + BallThrower + Freezable (Kaset 1) |
