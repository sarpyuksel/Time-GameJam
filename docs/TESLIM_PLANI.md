# TESLİM PLANI — 17 Aralık gece → 21 Aralık 21:00

> `SPRINT_PLANI.md`'nin güncel, saatlik hâli. Çelişki olursa **bu dosya** geçerlidir (K3 Sarp'ta, iş emri numaraları `docs/work-orders/README.md`'deki gibi).
> Kararlar (17.12 gece, Sarp): kaset başına **3 oda** (Öğret → Kombine → Zirve) · jam kuralları **önceden yazılmış koda izin veriyor** · STORYBOARD.md hikâye için tek kaynak.

## Sabitler
- Unity **6000.6.12f1** (Bilge ve Faruk birebir bu sürümü kurar) · Repo `sarpyuksel/Time-GameJam` · Kod dalları `sarp/*`, `bilge/*`, `faruk/*`.
- **Pazar 20 Aralık 23:00 Feature Freeze** · **Pazartesi 21 Aralık 21:00 build teslim** (23:59 son sınır).
- Kesme sırası (geride kalınırsa): K1 Kaptan → K2 Kara Leke → K3 Oda 2 → final dolly kamera → PS1 vertex titremesi.

## Sarp'ın işleri (Claude Code yürütür; her biri: dal → kod → Jam menüsü/Inspector adımları → Sarp test eder → commit/push → PR → merge onayı)

| Kod | Ne | Jam menüsü (tıklama yerine) | Ne zaman | Bitti sayılır |
|---|---|---|---|---|
| **S-00** | Kurulum: klasör, layer/sorting, EVT_* + State + CAS asset'leri, sahneler + build sırası, durum raporu | `Jam > Setup > Hepsini Çalıştır` | Cu 09:00–09:30 | Rapor "✔ SORUN YOK" |
| **S-01** | FPS + etkileşim ışını + `Controls_3D` | `Jam > Setup > Sandbox_Sarp Kur` (zemin, test küpü, oyuncu rig'i), `Controls_3D` üretimi | Cu 09:30–12:00 | Sandbox'ta yürü, bak, E ile küp zıplar |
| **S-02** | RetroScreen (480×270) + BeatVisibility + BeatLightPreset + OfficeSceneRoot + F1 HUD | `Jam > Setup > Retro Ekran Kur` (RT, canvas, renderer listesi kontrolü) | Cu 13:00–17:00 | PS1 görünüm + UI keskin + PageUp ile ışık ısınır |
| **Graybox** | Küplerle asansör, koridor, ofis odası, masa, otomat, telefon, kasetçalar, çöp kutusu, kapı, saat | `Jam > Office > Graybox Oluştur` | Cu 17:00–21:00 | Ölçek onaylı; Faruk ENV_Office'i buna göre yapar |
| ⏱ | **Cu 22:00 entegrasyon:** herkes merge, temiz clone, Console sıfır hata | | | |
| **S-03** | OfficeDirector Perde 1 (asansör SMS → iş arkadaşı → 01:29 → 3 görev → Kaset 1), ChoreInteractable, CassetteInteractable (kamera kasetçalara yakınlaşır), DialogueTrigger | | Ct 10:00–14:00 | Perde 1 baştan sona oynanıyor (B-02 ile) |
| **S-04** | GhostController (Korku/Sessiz/Destek/Bekleme) + 3 dönüş sekansı (fatura çöpe · Excel sert geçiş + SMS-2 + lamba · ofis ısınır + kolye) + ödül "pop" | | Ct 14:00–19:00 | Beat'i ileri alınca ofis STORYBOARD'daki gibi değişiyor |
| ⏱ | **Ct 23:00 kontrol:** Perde 1 + K1 oynanıyor mu? Değilse K3 Oda 2 kesilir. | | | |
| **S-05** | **K3 "Kayıp Harabe":** EraShiftAbility (reddetme dahil), EraVariant, itilebilir blok + basınç plakası + gizli geçit, bekçi heykeli, taş sarkaç, Cassette_3 sahnesi | `Jam > K3 > Oda İskeleti` | Pz 10:00–16:00 | 3 oda oynanıyor, ofise dönülüyor |
| **S-06** | Final: hayalet kapıda (Cinemachine odak) → `a3_door` → [E] → FinalVideoController → menü | | Pz 16:00–20:00 | Oyun baştan sona bitiyor |
| ⏱ | **Pz 20:00–23:00** herkes baştan sona oynar · **23:00 FREEZE** | | | |
| **Build** | Polish (ışık, ses, zorluk = Config SO değerleri), Windows build | `File > Build Profiles > Windows > Build` | Pzt 10:00–20:00 | Zip + teslim sayfası 21:00 |

## Bilge (Antigravity) — `docs/work-orders/`
Cu: B-01 → B-02 · Ct: B-03 (sabah) → B-04 (öğle) → B-05 (akşam) · Pz: B-06 (sabah–öğle) → B-07 (akşam) · Pzt: bug + ses miksajı.
Kritik bağımlılık: **Sarp'ın S-05'i B-04'ün ortak API'sine bağlı** → B-04 Cumartesi 19:00'a kadar merge edilmeli.

## Faruk — `docs/CASSETTE_DESIGN.md` + `SPRINT_PLANI.md` §3
Cu: palet + font + oyuncu/hayalet sprite + K1 eskizi · Ct: `ENV_Office.prefab` (graybox ölçüsü), `LVL_C1_Art`, `act1/2/3.json` · Pz: `LVL_C2_Art`, `LVL_C3_Art` (iki çağ), ses/müzik listesi, final MP4 · Pzt: MP4 son hâl + jenerik.

## Merge protokolü
1. Dal sahibi: Unity'de Ctrl+S → Console kırmızı yok → `git add` (`.meta`'lar dahil) → commit → push → PR.
2. Sarp (Claude ile) PR'ı inceler, **Sarp onaylayınca** `main`'e merge.
3. Herkes: `git pull origin main` (proje kök klasöründe: `C:\Users\<ad>\UnityProjects\Time-GameJam`).
4. Başkasının sahnesi açıldıysa **kaydetmeden** kapatılır.

## Riskler
| Risk | Önlem |
|---|---|
| Bilge'nin yükü (7 iş emri) | K3 Sarp'ta; B-05 Kaptan ve B-06 Kara Leke bonus; geride kalırsa B-07 ayarlar paneli sadeleşir |
| Sahne birleştirme çatışması | Her sahnenin tek sahibi; Faruk prefab günceller, sahneye koymaz |
| TMP Türkçe karakter | Faruk'un fontu + Bilge'nin font asset'i Cuma bitmeli (B-02 kabul kriteri) |
| 2D Sprite paketi yok | Sarp Cuma sabahı kurar (`Jam > Setup > 0` raporu gösterir) |
| Additive sahnede iki AudioListener / EventSystem | ARCHITECTURE §2 kuralı; Cu 22:00 entegrasyonda kontrol |
| Süre (3 oda × 3 kaset ≈ 8–10 dk; STORYBOARD 5–7 dk diyor) | Ct 23:00 kontrolünde Kombine odalar kesilebilir |
