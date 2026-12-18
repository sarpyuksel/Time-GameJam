# CLAUDE.md — Proje Anayasası (Game Jam: ZAMAN)

> Her oturumun başında bu dosyayı ve `ARCHITECTURE.md`'yi oku. İkisi çelişirse `ARCHITECTURE.md` kazanır.
> Bu kurallar pazarlığa açık değildir. Bir kuralı çiğnemeden görevi yapamıyorsan **dur ve raporla**.

## 0. Proje tek paragrafta
Unity 6 LTS + URP (3D şablon). Oyuncu, saatin `01:29`'da donduğu retro PS1 görünümlü 3D ofiste (FPS) dolaşır ve 3 adet 2D VHS kasete girer (Basketbol / Resim / Arkeoloji). Her kasette tek bir zaman mekaniği var. Modüller birbirini tanımaz. İletişim yalnızca `ScriptableObject` event kanallarıyla (`GameEventSO`) kurulur. Hikâyenin tek doğruluk kaynağı `TimelineStateSO.CurrentBeat`.

## 1. Kesin yasaklar
1. **Arama ve singleton yasak:** `FindObjectOfType`, `FindFirstObjectByType`, `FindObjectsByType`, `GameObject.Find*` ve `static Instance` singleton kullanılmaz. Referanslar `[SerializeField]` ile Inspector'dan ya da SO event/state asset'lerinden gelir.
2. **Modül sınırı:** `Jam.Office3D`, `Jam.Cassettes2D` ve `Jam.Shell` yalnızca `Jam.Core`'a referans verir. Bu kural asmdef ile zorlanır. Başka modülden bir şeye ihtiyacın varsa referans ekleme, event kanalı iste (bkz. §6).
3. **Metin gömme yasak:** Diyalog ve SMS metinleri yalnızca `Assets/_Project/Data/Dialogue/*.json` dosyalarında olur; kodda sadece konuşma ID'si (`"a1_coworker"`) geçer. Kısa UI/etkileşim etiketleri (`"[E] Mühürle"`) Inspector alanına yazılır, `.cs` içine yazılmaz.
4. **Silme/taşıma yasak:** Mevcut dosya ya da klasör silinmez, taşınmaz, yeniden adlandırılmaz (`.meta` GUID'leri kırılır). Yeni script'ler yalnızca `Assets/_Project/Scripts/<Modül>/` altına eklenir.
5. **Unity YAML yasak:** `.unity`, `.prefab`, `.asset`, `.mat`, `.controller`, `.anim`, `.inputactions`, `.mixer`, `ProjectSettings/*` dosyaları metin olarak düzenlenmez. Sahne ve prefab bağlantısını insan yapar; sen "Inspector Kurulumu" adımlarını yazarsın.
6. **Core kilitli:** `Assets/_Project/Scripts/Core/` altındaki dosyalara dokunulmaz. Değişiklik gerekiyorsa kod yazma; `CORE DEĞİŞİKLİK TALEBİ` başlığıyla gerekçeyi ve önerilen imzayı yaz, dur. Onayı Sarp verir.
7. **Kapsam dışına çıkma:** Görevde adı geçmeyen dosyaya dokunma. Gördüğün sorunu düzeltme, rapordaki "Notlar" bölümüne yaz.
8. **Eski API yasak:** `Input.GetKey*`/`Input.GetAxis` yerine yalnızca New Input System (`InputActionReference`) kullanılır. `Rigidbody2D.velocity` yerine `linearVelocity` kullanılır. `CinemachineVirtualCamera` yerine Cinemachine 3 (`Unity.Cinemachine.CinemachineCamera`) kullanılır.
9. **`Time.timeScale` yalnızca Pause'ta değişir.** Zaman mekanikleri (dondurma, geri sarma, çağ değiştirme) sadece hedef objeleri etkiler, global zamanı değiştirmez.

## 2. Dosya sahipliği
Başkasının alanına yazma. Sahne ya da asset başkasınınsa açabilirsin ama **kaydetme**.

| Alan | Sahibi |
|---|---|
| `Scripts/Core/`, `ScriptableObjects/Events/`, `ScriptableObjects/State/`, `ProjectSettings/` (layer, tag, sorting layer) | Mimari. Değişiklik için Sarp onayı gerekir. |
| `Office_3D.unity`, `Cassette_3.unity`, `Sandbox_Sarp.unity`, `Scripts/Office3D/`, `Scripts/Cassettes2D/C3/`, `Prefabs/Office3D/`, `Settings/Rendering/`, `Settings/Input/Controls_3D` | Sarp |
| `_Boot.unity`, `MainMenu.unity`, `Cassette_1/2.unity`, `Test_UI.unity`, `Sandbox_Bilge.unity`, `Scripts/Cassettes2D/`, `Scripts/Shell/`, `Prefabs/UI\|Cassettes2D\|Systems/`, `Settings/Input/Controls_2D_UI`, `Audio/Mixers/` | Bilge |
| `Art/`, `Prefabs/Environment/` (`ENV_*`, `LVL_*_Art`), `Data/Dialogue/*.json`, `Audio/` (klip dosyaları), `Video/`, `Sandbox_Faruk.unity` | Faruk |

Faruk sahnelere doğrudan yerleşim yapmaz. Kendi prefab'ını günceller; sahnenin sahibi o prefab'ı sahneye bir kez koyar.

**ENV_Office:** İlk giydirme geçişi Sarp'ın oturumudur (**Jam > Setup > 14 - Ofisi Giydir**, `Prefabs/Environment/ENV_Office.prefab` üretir). Sonrası Faruk'undur: prefab'ı ve `Settings/Rendering/PS1/Materials` tonlarını Faruk düzenler. Menü 14'ü yeniden çalıştırırken "Yeniden üret" yerine "Yalnız bağla" seçilir, yoksa Faruk'un değişiklikleri gider.

## 3. Kod standardı
- Namespace'ler: `Jam.Core`, `Jam.Office3D`, `Jam.Cassettes2D`, `Jam.Shell`. Tip ve üye isimleri İngilizce olur, yorumlar Türkçe olabilir.
- Alanlar `[SerializeField] private` olur, public alan kullanılmaz. Config SO'larında `[field: SerializeField] public float X { get; private set; }` kullanılır. Tek istisna JSON DTO'larıdır (`JsonUtility` public alan ister).
- Sınıflar varsayılan olarak `sealed` olur. Her MonoBehaviour tek bir sorumluluk taşır; 150 satırı geçerse bölünür.
- Event'lere `OnEnable` içinde abone olunur, `OnDisable` içinde abonelikten çıkılır. Bunu atlamak asset üzerinde bellek sızıntısı ve "MissingReference" hatası demektir.
- Dinleyiciler idempotent olmalı: `OnEnable`'da mevcut durumu (`CurrentBeat`) bir kez uygular, sonra yalnızca değişimleri dinler.
- `Update` yalnızca input, fizik ve animasyon için kullanılır. Durum değişikliği event ile gelir; her frame sorgulama yapılmaz.
- DOTween: her tween'e `.SetLink(gameObject)` eklenir, sonsuz döngülü tween'ler `OnDisable`'da kill edilir.
- Sihirli sayı kullanılmaz: ayarlar `*ConfigSO` ya da `[SerializeField]` alanlarından gelir.
- Eksik Inspector referansı sessizce geçilmez: `Awake` içinde `Debug.LogError($"{name}: X atanmamış", this)` ile uyarı verilir.
- Sahne adları string olarak yalnızca `SceneNames` sabitlerinde ve `CassetteDefinitionSO.SceneName` alanında geçer.
- Her `ScriptableObject` ve `MonoBehaviour` sınıfı, sınıf adıyla aynı adlı kendi `.cs` dosyasında olur (Unity aksi halde asset'e bağlayamaz).
- UI canvas'ları Screen Space - Overlay ve 1920×1080 referanslıdır; 480×270 RenderTexture'a asla girmez (`ARCHITECTURE.md` §10).
- Ofiste çalan her `AudioSource` `OfficeRoot` altında olur; ofis askıdayken `OfficeSceneRoot` hepsini mute eder (`ARCHITECTURE.md` §6.1).

## 4. Çıktı formatı
Her görevin sonunda yalnızca aşağıdaki çıktı verilir; başka bir şey yazılmaz:
```
## Dosyalar
- [YENİ] Assets/_Project/Scripts/...cs
- [DEĞİŞTİ] ...
## Kod
(yalnızca yeni/değişen dosyaların TAM içeriği)
## Inspector Kurulumu
1. Sahne > Obje > Bileşen > Alan ← Asset (adım adım)
## Test
1. Play → şunu yap → beklenen sonuç
## Notlar / Core Talebi
(yoksa "Yok")
```
Uzun açıklama, alternatif tasarım tartışması ve özür yazılmaz.

## 5. Takvim kuralları
- **20 Aralık Pazar 23:00 Feature Freeze:** Bu saatten sonra yeni mekanik eklenmez; yalnızca bug fix, ses, ışık ve polish yapılır.
- **21 Aralık Pazartesi 21:00:** Build teslim edilir. 23:59 son sınırdır.

## 6. Yeni event mi lazım?
`ARCHITECTURE.md` §5.2'deki katalogda olmayan bir kanala ihtiyaç varsa: aynı tipteki mevcut bir SO sınıfından yeni bir **asset** oluşturmak serbesttir (kodla değil, insan Inspector'dan oluşturur). Kataloğa satır eklenmesini Sarp'a bildir. Yeni bir event **tipi** (yeni C# sınıfı) gerekiyorsa bu bir Core talebidir.

## 7. Git
- Herkes kendi dalında çalışır: `sarp/*`, `bilge/*`, `faruk/*`. `main`'e küçük ve sık merge yapılır.
- Commit öncesi Unity'de Ctrl+S yapılır ve Console'da kırmızı hata olmaması kontrol edilir.
- Başkasının sahnesi açıldıysa kaydetmeden kapatılır.

## 8. Harici varlık ve kaynakça
- Projeye giren her harici varlığın (model, sprite, tile, font, ses, müzik, kod paketi) kökteki `CREDITS.md`'de satırı olur: Varlık | Yazar | Kaynak URL | Lisans | Projede nerede | Eklenme tarihi. **Satırı olmayan varlık commit'lenmez.**
- Lisans önceliği **CC0 > CC-BY (atıfla)**. NC, ND, "kişisel kullanım", lisansı belirsiz, başka oyunlardan alınmış ve **Unity Asset Store** varlıkları kullanılmaz (DOTween istisnadır, zaten projede).
- Lisans varlığın kendi sayfasından doğrulanır. Varlık lisans dosyasıyla (LICENSE/License.txt) birlikte `Assets/ThirdParty/<PaketAdı>/` altına konur.
- **İndirmeden önce Sarp'a sorulur:** ad, URL ve lisans gösterilir, onay beklenir. Aday ve onay listesi: `docs/ASSET_LIST.md`.
- Oyunda yapay zekâ araçları (Claude, Antigravity) kullanıldığı `CREDITS.md`'de ayrı bölümde yazar. `CREDITS.md` değişince **Jam > Setup > 8 - Jenerik Metnini Üret** çalıştırılır (oyundaki jenerik ekranı onu okur).
