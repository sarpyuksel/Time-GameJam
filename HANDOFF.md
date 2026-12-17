# HANDOFF.md — Projeyi devralan AI oturumu için tam bağlam

> Bu dosya, mimariyi kuran önceki oturumun bildiği HER ŞEYİ içerir. Devralan oturum (Claude Code, Sarp'ın bilgisayarında, Local) bu dosyayı okuyunca kaldığı yerden devam edebilmelidir.
> Okuma sırası: **HANDOFF.md → CLAUDE.md → ARCHITECTURE.md → STORYBOARD.md → SPRINT_PLANI.md → IS_EMIRLERI_CUMA.md → FAZ0_GOREV_DAGILIMI.md**
> Çelişki olursa öncelik: Hikâye/akış için **STORYBOARD.md**; kod/mimari için **ARCHITECTURE.md**; kasetlerin oynanış detayı için **bu dosyanın §5'i** (STORYBOARD'u genişletir, ona aykırı değildir).

---

## 1. Kim, ne, nerede
- **Kullanıcı:** Sarp (GitHub `sarpyuksel`). Türkçe konuşur. Windows + PowerShell. **Unity'yi yeni öğreniyor** → Unity içi adımları menü yoluyla, tek tek, çok basit anlat; "neden"ini bir cümleyle söyle. Her terminal komutunda **hangi klasörde** çalıştırılacağını yaz.
- **Ekip:** Sarp (3D ofis, render, hikâye yönetmeni, final, build + **Kaset 3**), Bilge (Shell: diyalog/SMS/geçiş/ses/menü + **Kaset 1 ve 2**; Antigravity kullanır), Faruk (tasarımcı: sanat, level prefab'ları, JSON metinler, ses toplama, final MP4; kod yazmaz).
- **Proje:** `C:\Users\sarpy\UnityProjects\Time-GameJam` · Repo: `https://github.com/sarpyuksel/Time-GameJam` (private) · `main` + `core-v1` tag'i push edildi.
- **Motor:** Unity 6 LTS, Universal 3D (URP) şablonu. Kesin sürüm numarasını `ProjectSettings/ProjectVersion.txt`'den oku ve Sarp'a Bilge/Faruk'a iletmesi için söyle.
- **Takvim:** Bugün Cuma 18 Aralık hazırlık. Jam: Cmt 19 Ara 10:00 → Pzt 21 Ara 23:59. **Pazar 20 Ara 23:00 Feature Freeze. Pazartesi 21:00 hedef teslim.**
- **Tema:** ZAMAN. **Puanlama:** Grafik 25 (tüm görseller tek bütün), Oyun Tasarımı 25, Tema 20, Teknoloji 20 (Unity teknolojilerinin çeşitli kullanımı), Ses 10.
- **Kontrol edilmemiş risk:** Jam kuralları önceden yazılmış kodu yasaklıyor mu bilinmiyor. Sarp'a bir kez hatırlat.

## 2. Repo'nun şu anki durumu (17 Aralık gecesi)
- Kökte: `CLAUDE.md`, `AGENTS.md` (Antigravity için, @CLAUDE.md ve @ARCHITECTURE.md'yi referanslar), `ARCHITECTURE.md` (v1.1), `.claudeignore`, `.claude/settings.json` (Read/Edit deny kuralları: Unity YAML, ikili dosyalar, Library vb. ve **Core klasörüne Edit yasağı**), `FAZ0_GOREV_DAGILIMI.md`, `SPRINT_PLANI.md`, `IS_EMIRLERI_CUMA.md`, `STORYBOARD.md`, `HANDOFF.md`. `.gitignore` Unity şablonu, `.gitattributes` LFS (png/psd/fbx/wav/mp3/ogg/mp4/ttf/otf).
- `Assets/Plugins/Demigiant/DOTween/` kurulu, Setup yapıldı, **`DOTween.Modules.asmdef` oluşturuldu**. `Assets/Resources/DOTweenSettings.asset` var.
- **Core-00 yazıldı ve derleniyor** (`Assets/_Project/Scripts/Core/`): GameEventSO, GameEventSO<T>, Bool/Int/Float/String/StoryBeat/Cassette/AudioCueEventSO, GameEventListener, StoryBeat + GhostStage enum, StoryBeats yardımcıları, TimelineStateSO, InputLockSO, IInteractable, CassetteId, SceneNames, CassetteDefinitionSO, AudioCueSO (+PickPitch), DialogueDatabaseSO, DialogueDtos (+ConversationTypes), BootLoader. asmdef'ler: Jam.Core, Jam.Office3D, Jam.Cassettes2D, Jam.Shell, Jam.Editor (Editor-only, şu an sadece Jam.Core'a referans verir; gerekirse UnityEditor + diğer modüller eklenebilir ama Jam.Editor'u hiçbir runtime asmdef referanslamaz).
- **Doğrulanmamış:** Input System / Cinemachine / 2D Tilemap / 2D Sprite paketleri kurulu mu? Active Input Handling "Input System Package (New)" mi? Layer'lar, sorting layer'lar, sahneler, klasör ağacının geri kalanı, ScriptableObject asset'leri (EVT_*, TimelineState, InputLock) oluşturuldu mu? → **İlk iş bunları kontrol et** (`Packages/manifest.json`, `ProjectSettings/ProjectSettings.asset` içinde `activeInputHandler`, `ProjectSettings/TagManager.asset`; okumak serbest, düzenlemek yasak).
- **Bilge'nin ayrı bir prototip projesi ve reposu var** (K1/K2 için basit temel). Kanonik repo Sarp'ınki. Bilge prototipini Export Package → Import Package ile `_Project` altına taşıyacak; repo'lar birleştirilmeyecek. Prototipteki eski `Input.GetKey` kodları B-01 sonrası ortak controller'a taşınacak.

## 3. Çalışma kuralları (CLAUDE.md'nin özü + bu oturuma özel)
- CLAUDE.md kurallarının tamamı geçerli: Find*/singleton yasak, modüller yalnız Jam.Core'a referans verir, metin JSON'da, silme/taşıma yok, **Unity YAML dosyalarını metin olarak düzenleme yok**, Core kilitli (değişiklik = `CORE DEĞİŞİKLİK TALEBİ`, Sarp onaylar), New Input System, `linearVelocity`, Cinemachine 3 (`Unity.Cinemachine`), `Time.timeScale` yalnız Pause'ta, her SO/MonoBehaviour kendi dosyasında, DOTween'de `.SetLink(gameObject)`.
- **Bu oturuma özel hızlandırıcı — Editor otomasyonu:** Sahne/asset dosyalarını metinle düzenlemek yasak ama **Unity Editor script'leri (`Assets/_Project/Scripts/Editor/`) ile `MenuItem` komutları yazmak serbest ve teşvik edilir.** Sarp'ın elle yapacağı tıklama işlerini (asset oluşturma, layer ekleme, sandbox sahnesi kurma, prefab iskeleti, Build Settings sırası) `Jam/Setup/...` menü komutlarına çevir; Sarp tek tıkla çalıştırsın. Bu, Unity'nin kendi API'siyle (AssetDatabase, EditorSceneManager, SerializedObject, PrefabUtility) yapıldığı için `.meta`/GUID güvenlidir. Her komut **idempotent** olmalı (varsa tekrar oluşturmaz, eksikleri tamamlar) ve Console'a ne yaptığını yazmalı.
- Git: Sarp'ın dallarında (`sarp/*`) commit ve push serbest. `main`'e merge ve tag için **önce Sarp'a sor**. Commit öncesi Sarp Unity'de Ctrl+S yapmış ve Console temiz olmalı; `.meta` dosyaları mutlaka commit'e girer. Silme, `reset --hard`, force push, geçmiş yeniden yazma = önce sor.
- Sarp'ın Unity içinde yapması gerekenleri **numaralı, menü yoluyla** ver. Mümkünse ekran kontrolü yoksa onu bekleme; kodu yaz, adımları ver, test sonucunu iste.
- Bilge için iş emirlerini `docs/work-orders/B-0X.md` olarak yaz (format: FAZ0'daki S-01/B-01 örneği; Antigravity'ye kopyalanabilir, bağımsız, kabul kriterli, CLAUDE.md §4 çıktı formatlı). Sarp bunları Bilge'ye iletir.

## 4. Mimari özeti (ARCHITECTURE.md'nin hafızası)
- **Sahneler:** `_Boot` (kalıcı, tek EventSystem, Shell sistemleri, UI) · `MainMenu` · `Office_3D` (kasete girilince unload edilmez, askıya alınır) · `Cassette_1/2/3` (Additive). Her sahne tek başına Play'e basılınca BootLoader `_Boot`'u ekler; GameBootstrap yüklü sahneye göre başlangıç beat'ini seçer (Office → EditorStartBeat; Cassette_N → Playing(N)).
- **Hikâye durumu:** `TimelineStateSO.CurrentBeat` (StoryBeat enum, 10'luk adımlar). **AdvanceTo'yu yalnızca OfficeDirector (Sarp) ve SceneFlowController (Bilge) çağırır.** Dinleyiciler OnEnable'da CurrentBeat'i anında uygular, sonra EVT_BeatChanged'i dinler.
- **Hayalet evreleri:** Hidden (≤A1_Coworker) → Fear (A1_Chores..A2_C1_Playing) → Silent (A2_C1_Return..A2_C2_Playing) → Support (A2_C2_Return..A2_C3_Return) → Waiting (A3_Confrontation) → Hidden (A3_Ending).
- **Input kilidi:** InputLockSO çok sahipli; diyalog, geçiş, pause aynı anda kilitleyebilir.
- **Görsel:** İç çözünürlük **480×270** her iki tarafta (3D: RenderTexture Point filter; 2D: Pixel Perfect Camera, 16×16 tile, PPU 16). URP Asset renderer list: [0] Office_Renderer (Universal), [1] Cassette_Renderer2D (2D). **Tüm UI Screen Space-Overlay, Canvas Scaler 1920×1080 Match 0.5, RT'ye asla girmez.** Sort order: RetroScreen 0, Diyalog/SMS/Prompt 100, VHS 200, Pause 300. Ofis askıdayken RetroScreen canvas'ı kapanır.
- **Ses:** Mixer grupları Master/Music/SFX/Ambience/Voice; exposed `MusicPitch`, `SfxPitch`, `MusicVolume`, `SfxVolume`. Konumsal sesler kendi AudioSource'undan (Output = SFX); konumsuzlar EVT_PlaySfx/PlayMusic. **Ofis askıdayken OfficeSceneRoot, OfficeRoot altındaki tüm AudioSource'ları mute eder, önceki mute değerlerini saklar, dönüşte geri yükler (Pause değil).**
- **Layer'lar:** 6 Interactable, 7 Ground2D, 8 Player2D, 9 Freezable2D, 10 EraAncient, 11 EraRuined, 12 Hazard2D. **Sorting:** Background, Midground, Ground, Props, Player, Foreground, FX, UIWorld.
- **Input:** Controls_3D (Player3D: Move, Look, Interact=E) · Controls_2D_UI (Player2D: Move, Jump, Throw, Freeze=F, Rewind=R hold, EraShift=Q; UI: Pause=Esc, Advance=Space/E/Mouse0).
- **Bilinen tuzaklar:** TMP varsayılan fontunda ğ ş ı İ yok → Türkçe destekli font asset şart. Tek EventSystem (_Boot'ta), tek aktif AudioListener. DOTween.Modules asmdef'i olmadan 3 modül derlenmez. Domain Reload açık kalsın (SO runtime alanları NonSerialized). BootLoader AfterSceneLoad'da çalışır → sahne Awake/OnEnable'ından sonra; dinleyiciler idempotent olmalı.

## 5. Kaset tasarımı — STORYBOARD'un geliştirilmiş hâli (kilitli öneri)
**Değişmeyenler (STORYBOARD'dan):** kaset adları, atmosferleri, tuşlar ([F], [R] basılı, [Q]), collectible'lar, 2D hayalet kuralı (asla ipucu vermez; yalnız CassetteGoal anında ödülün yanında belirir, başıyla onaylar, kaybolur), ofis dönüş sekansları.
**Geliştirilenler:** Her kaset **3 kısa oda: Öğret → Kombine → Zirve**. Her oda bir yeni fikir. Öğretim level yerleşimiyle yapılır (ilk oda güvenli, tek çıkış yolu mekaniği kullanmaktır).
**Süre:** STORYBOARD 5–7 dk diyor. 3 oda ile kaset başına ~1.5–2 dk, toplam ~8–10 dk çıkar. **Sarp'a sor:** 5–7 dk kesinse her kaset 2 oda (Öğret + Zirve) olur, Kombine odaları kesilir.
**Ortak tat katmanı:** Can sistemi yok; tehlikeye/düşmana değmek = <1 sn'de son checkpoint (her oda başı checkpoint). Yetenek kullanılınca VHS glitch + EVT_TimeWarp ile pitch kayması + küçük ekran sarsıntısı (Cinemachine Impulse). Odaya girişte oda adı VHS OSD yazısı gibi köşede belirir ("PLAY ▶ 00:01:12"). Ölümde kısa "◀◀ REW" efekti (tema!).
**Oda ölçüsü:** Ekran 480×270 = 30×~17 tile. Oda 2–4 ekran genişliğinde, Cinemachine follow + Confiner2D.

### K1 — Basketbol "Son Saniye" (Bilge)
- **Atış:** Mouse0 → imleç yönüne sabit hızda; J → baktığı yöne 45°. Top PhysicsMaterial2D (bounciness ~0.7). **En fazla 2 top**; 3. atış en eski topu yok eder (puf efekti). Yerdeki donmamış topa yürüyünce top geri alınır.
- **[F]:** En son atılan donmamış topu dondurur (Kinematic, hız 0, layer Ground2D, mavi-beyaz parıltı + saat tik sesi). Tekrar [F] → tüm donmuş toplar çözülür ve kaldıkları hızla devam eder (zamanın gerçekten durduğu hissi). Donmuş top: basamak + barikat + rakip atışını engelleyen kalkan.
- **Rakipler:** *Savunmacı* (yerinde, kollar açık, önden gelen topu bloklar; üstten/arkadan sekme ile vurulursa 3 sn sersem ve içinden geçilebilir). *Koşucu* (devriye; görünce koşar; topla vurulursa veya donmuş topa çarparsa sersem). *Kaptan (bonus, kesilebilir)*: kulenin dibinde sana top atar; atışları donmuş topa çarpınca yok olur.
- **Odalar:** 1) Tek Savunmacı + geniş boşluk (dondur-basamak ve sekme-vuruş öğretir). 2) Sekme duvarları + hareketli platform + Koşucu (topu tepe noktasında dondurmak, donmuş topu barikat yapmak). 3) **Zirve:** Pota kulesi, ekranda **00:24'ten geri sayan şut saati**. Bir topu basamak yap, çık, diğerini potaya at. Basket olunca saat **00:01'de donar**, buzzer + kalabalık sesi → CassetteGoal. Süre biterse oda baştan.

### K2 — Resim "Yarım Kalan Tuval" (Bilge)
- **[R] basılı:** Oyuncu yerinde sabit kalır (hareket edemez; fırça sallama pozu), çevredeki tüm `Rewindable`'lar geriye oynar (son ~5 sn halka tampon). Pitch düşer, ekran sepya + ters akan VHS çizgileri.
- **Terebentin çubuğu:** Sarma 3 sn'lik enerji harcar. Haritadaki terebentin tüpleri +1 sn; checkpoint fulller. Boşken sarma durur. Yeni event asset: `EVT_RewindEnergyChanged` (FloatEventSO, 0..1) → HUD.
- **Tehlikeler (hepsi Rewindable):** Islak boya platform (basınca 1 sn'de erir). *Mürekkep damlası* (tavandan düşer; değerse ölüm; geri sarılırken yukarı yükselir → **üstüne binilen asansör**). *Sarkaç fırça* (salınır; sarılınca ters salınır → geçiş aralığı). *Kara leke (bonus)*: yavaş devriye. *Boya seli*: Zirvede soldan ilerleyen öldürücü duvar; **o da Rewindable** → sarmak seli geri iter ama terebentin yakar.
- **Odalar:** 1) Islak Köprü (köprü erir, [R] ile geri getir). 2) Damlalar + sarkaç (damla asansörüyle yükseğe çık). 3) **Zirve:** Boya Seli kovalamacası; arkanda eriyen platformlar, önünde silinmiş köprüler, terebentin kıtlığı. Sonda boş şövale → oyuncu dokununca tablo suluboya ile dolar → CassetteGoal.

### K3 — Arkeoloji "Kayıp Harabe" (**Sarp, S-05**)
- **[Q]:** Antik ↔ Yıkık anlık geçiş (EVT_EraChanged). Oyuncu hedef çağın katısıyla çakışıyorsa (Physics2D.OverlapBox, hedef era layer) **reddedilir**: kırmızı titreme + taş sesi. Geçişte kısa beyaz flaş + toz partikülü + müzik katmanı değişir (Antik: tam enstrüman; Yıkık: aynı parçanın boğuk/rüzgarlı hali).
- **EraVariant:** Her obje ancientRoot/ruinedRoot. **Paylaşılan durum** (ör. açılmış gizli geçit) iki çağda da geçerli.
- **Blok:** İtilebilir taş (Dynamic, yalnız X serbest, yüksek kütle). İki çağda da aynı konumda. Antik'te **basınç plakasına** itilirse gizli geçit açılır ve bu geçit Yıkık çağda da açık kalır (STORYBOARD: "geçmişte itip bugünde gizli geçit açar"). Yıkık çağda altında zemin yoksa düşer → alt katta basamak olur.
- **Bekçi heykeli:** Yalnız Antik'te canlı (altından geçeni ezer, ritmik). Yıkık'ta enkaz = **üstüne çıkılabilir platform**. *Taş sarkaç:* Antik'te sallanır, Yıkık'ta kırık ve durgun.
- **Odalar:** 1) Duvar (Yıkık'ta aş) + köprü (Antik'te geç). 2) Blok + basınç plakası *(kesilebilir)*. 3) **Zirve:** Bekçi koridoru + çöken zemin; ritmik çağ değiştirerek ilerle → kehribar çiçek kolye → CassetteGoal.

### Ofis tarafı işleniş iyileştirmeleri (STORYBOARD'a sadık, küçük)
- Kaset takma: kasetçalara yaklaşınca prompt "[E] Kaseti Tak"; basınca kamera kasetçalara kısa Cinemachine yakınlaşma → VHS geçişi.
- Dönüşte ödül masaya DOTween ile "pop" eder; yeni kaset belirirken hafif ışık parlaması.
- Görevler serbest sırada; tamamlanan görevin objesi soluklaşır, prompt kaybolur.
- Duvar saati her bakışta 01:29; final MP4'te 01:30'a akar.

## 6. Görev dağılımı ve sıra (SPRINT_PLANI.md'nin özü)
**Sarp (bu oturum yürütür):**
- **S-00 (yeni, ilk iş):** `Jam/Setup/...` Editor menüleri: (a) eksik klasör ağacını kur (ARCHITECTURE §3), (b) layer ve sorting layer'ları ekle, (c) tüm EVT_* asset'lerini ARCHITECTURE §5.2 kataloğuna göre + `EVT_RewindEnergyChanged` oluştur, TimelineState ve InputLock oluştur ve TimelineState.beatChanged'e EVT_BeatChanged'i bağla, (d) CAS_1/2/3 asset'lerini doldur (Id, SceneName, Title, CollectibleName), (e) boş sahneleri oluştur ve Build Settings sırasını kur (_Boot, MainMenu, Office_3D, Cassette_1..3), (f) Sandbox_Sarp sahnesi. Ayrıca paket/Active Input Handling durumunu raporla; eksik paket varsa Sarp'a Package Manager adımlarını ver (manifest'i elle düzenleme).
- S-01 FPS + etkileşim ışını (FAZ0'da) → S-02 RetroScreen + BeatVisibility + BeatLightPreset + OfficeSceneRoot + BeatDebugHud (IS_EMIRLERI_CUMA'da) → graybox ofis için Editor komutu (küplerle asansör, koridor, masa, otomat, kasetçalar, kapı, saat) → S-03 OfficeDirector Perde 1 + ChoreInteractable + CassetteInteractable + DialogueTrigger → S-04 GhostController + dönüş sekansları → **S-05 K3** → S-06 Final yüzleşme + FinalVideoController → Pazartesi Windows build.
**Bilge (Antigravity; iş emirlerini bu oturum yazar):** B-01 Player2DController (FAZ0'da) → B-02 Dialogue/SMS/Prompt (IS_EMIRLERI_CUMA'da) → B-03 GameBootstrap + SceneFlowController + VhsTransition + AudioManager → B-04 K1 mekanik → B-05 K1 rakipler + şut saati → B-06 K2 → B-07 MainMenu + Pause + ses ayarları.
**Faruk:** palet → font → ofis asset yerleşimi (`ENV_Office.prefab` + BeatVisibility objeleri: solmuş/canlı çiçek, fatura, Excel monitör, portre, masa lambası, 3 collectible) → K1/K2/K3 tile setleri ve sprite'lar (oyuncu, rakipler, damla, sarkaç, sel, tüp, şövale, bekçi, blok, 2D hayalet) → act1/2/3.json + speakers.json → ses/müzik → final MP4. Faruk için oda başına çizim rehberi = `docs/CASSETTE_DESIGN.md` (bu oturum yazar, §5'ten).
**Kesme sırası:** K1 Kaptan → K2 Kara Leke → K3 Oda 2 → final dolly kamera → PS1 vertex titremesi.
**Kontrol noktaları:** Cuma 22:00 entegrasyon (temiz clone, Console temiz) · Cumartesi 23:00 (Perde 1 + K1 oynanıyor mu?) · Pazar 23:00 Freeze.

## 7. Bu oturumun ilk saatte yapacakları
1. Tüm belgeleri oku. `git status`, `git log --oneline -5`, `ProjectVersion.txt`, `Packages/manifest.json`, `activeInputHandler` kontrol et ve Sarp'a 5 satırlık durum raporu ver.
2. Kökteki yeni/güncellenmiş belgeleri (STORYBOARD.md, HANDOFF.md, SPRINT_PLANI.md, IS_EMIRLERI_CUMA.md, CLAUDE.md) `main`'e commit + push için Sarp'tan onay al.
3. Bir kez sor: "Oynanış 5–7 dk mı (kaset başına 2 oda) yoksa 8–10 dk mı (3 oda)?" ve "Jam kuralları önceden yazılmış koda izin veriyor mu?" Cevap gelmezse 3 oda ile devam et.
4. `sarp/s00-setup` dalı → S-00'ı yaz → Sarp menüleri çalıştırsın → Console temiz → commit/push.
5. `docs/CASSETTE_DESIGN.md` ve `docs/work-orders/B-03.md`'yi yaz (Bilge B-01/B-02'yi bitirince hazır olsun). ARCHITECTURE.md'yi v1.2 yap: K3 sahipliği Sarp'ta (`Scripts/Cassettes2D/C3/`, `Cassette_3.unity`), yeni event asset'leri kataloğa, §5 kaset tasarımı referansı.
6. S-01 → S-02 sırasıyla devam. Her biri: dal → kod → Sarp'a Inspector/menü adımları → test → commit/push → PR (gh varsa) → merge için Sarp'a sor.
