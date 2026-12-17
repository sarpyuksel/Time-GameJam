# SPRINT PLANI — Time-GameJam (18–21 Aralık)

> Kural: Her iş emri bitince **test → commit → PR → merge → herkes `git pull origin main`**. Bir kişi aynı anda tek iş emri yürütür.
> Kesin tarihler: **Pazar 20 Aralık 23:00 Feature Freeze** · **Pazartesi 21 Aralık 21:00 build teslim**.
> Kesme sırası (geride kalınırsa bu sırayla kesilir): K1 Kaptan → K2 Kara Leke → K3 Oda 2 (blok) → final kamerası dolly → PS1 vertex titremesi.

---

## 0. Oyun özeti (kilitli)
- Perde 1: 3D ofis, saat 01:29 donuk, 3 monoton görev, hayalet KORKU.
- Perde 2: 3 kaset × 3 oda (**öğret → kombine → zirve**), her biri 3–4 dk. Kaset sonu → ofise dönüş sekansı.
- Perde 3: Kapıda hayalet → final MP4.
- Toplam oynanış hedefi: **15–20 dakika**.

### Kaset tasarımı (kilitli)
| | Yetenek | Tehlike / düşman | Oda 1 (öğret) | Oda 2 (kombine) | Oda 3 (zirve) |
|---|---|---|---|---|---|
| **K1 Basketbol** | Top at (Mouse0/J) + `[F]` dondur. Maks 2 top; 3. atış en eskiyi çözer. | **Savunmacı** (yerinde, düz topu bloklar; vurulunca 3 sn sersem) · **Koşucu** (devriye/kovala; topla vur ya da donmuş topa toslat) · *Kaptan (bonus)* | Tek Savunmacı + geniş boşluk | Sekme duvarı + hareketli platform + Koşucu | Pota kulesi, ekranda **00:24 → 00:01** saat |
| **K2 Resim** | `[R]` basılı: çevreyi geri sar. **Terebentin çubuğu** boşalır, tüplerle dolar. | Eriyen ıslak boya · **mürekkep damlası** (sarınca yükselen basamak) · **sarkaç fırça** · *kara leke (bonus)* | Islak köprü | Damla basamakları + sarkaç | **Yükselen boya seli** kovalamacası → şövale |
| **K3 Arkeoloji** | `[Q]` Antik ↔ Yıkık. Katıyla çakışıyorsa geçiş reddedilir. | **Bekçi heykeli** (yalnız Antik'te canlı) · taş sarkaç · iki çağda kalıcı **blok** | Duvar (Yıkık) + köprü (Antik) | Blok bulmacası *(kesilebilir)* | Bekçi koridoru, çağ ritmi → kehribar çiçek |

**Ortak tat katmanı:** ölünce <1 sn checkpoint'e dönüş · yetenek anında VHS glitch + pitch düşüşü (`EVT_TimeWarp`) · küçük ekran sarsıntısı · hayalet asla ipucu vermez, sadece ödülde belirir.
**Can sistemi yok.** Tehlikeye değmek = son checkpoint.

---

## 1. Kim ne yapar (özet)
| Kişi | Ana sorumluluk | Antigravity iş emirleri (sırayla) |
|---|---|---|
| **Sarp** | 3D ofis, render, hikâye yönetmeni, final, build | S-01 → S-02 → S-03 → S-04 → S-05 → S-06 |
| **Bilge** | Shell (diyalog, geçiş, ses, menü) + 3 kaset kodu | B-01 → B-02 → B-03 → B-04 → B-05 → B-06 → B-07 |
| **Faruk** | Palet, tüm sanat, level yerleşimi (prefab), JSON metinler, ses toplama, final MP4 | — (kod yok) |

Bilge'nin yükü en ağır. **Sarp, S-04 bittikten sonra K3 (B-07) iş emrini Bilge'den devralır** (Cassettes2D modülünde ama ayrı klasör: `Scripts/Cassettes2D/C3/`). Sahne `Cassette_3.unity` o andan itibaren Sarp'ındır.

---

## 2. Günlük takvim

### Cuma 18 Aralık — Hazırlık günü (akşam en geç 23:00)
| Saat | Sarp | Bilge | Faruk |
|---|---|---|---|
| Sabah | Antigravity ayarı (Tool Permissions → File access deny: Library, Temp, ProjectSettings). Sandbox_Sarp sahnesi oluştur. **S-01** | Repo clone, Unity aç, Console temiz. Prototipini Export Package ile paketle. **B-01** | Palet (6–8 HEX) + Türkçe destekli pixel font seç → repo'ya |
| Öğleden sonra | S-01 Inspector + test + PR. **S-02** (render) | B-01 test + PR. Prototip sprite/tile'larını `Art/Cassettes2D/` altına import | K1 tile seti (16×16, PPU16), oyuncu sprite (idle/run/jump, 4–6 kare) |
| Akşam | Graybox ofis (küplerle: asansör, koridor, masa, otomat, kapı) | **B-02** (diyalog + SMS) | `speakers.json` + `act1.json` + K1/K2/K3 oda eskizleri (kâğıt, fotoğrafı repo `docs/levels/`) |
| 22:00 | **Entegrasyon:** herkes merge, Sarp temiz clone açıp Console kontrol | | |

### Cumartesi 19 Aralık — Jam başlar (10:00)
| Blok | Sarp | Bilge | Faruk |
|---|---|---|---|
| 10–14 | **S-03** OfficeDirector Perde 1 + görevler | **B-03** Boot/SceneFlow/VHS geçiş | Ofis asset yerleşimi `ENV_Office.prefab` |
| 14–19 | **S-04** Hayalet + aşamalı ofis + dönüş sekansları | **B-04** K1 mekanik (top, dondur) | K1 level art `LVL_C1_Art.prefab`, rakip sprite'ları |
| 19–24 | Perde 1 baştan sona oynanır hâle getir | **B-05** K1 düşmanlar + 3 oda + pota/saat | `act2.json`, `act3.json`, K2 tile seti |
| 23:00 | **Kontrol noktası:** Perde 1 + K1 oynanıyor mu? Değilse K3 Oda 2 kesilir. | | |

### Pazar 20 Aralık — Feature Freeze 23:00
| Blok | Sarp | Bilge | Faruk |
|---|---|---|---|
| 10–15 | **S-05** K3 mekanik + 3 oda (devraldı) | **B-06** K2 rewind + terebentin + sel | K2 + K3 level art, bekçi heykeli sprite |
| 15–20 | **S-06** Final yüzleşme + VideoPlayer + menüye dönüş | B-06 bitir, B-03 polish (VHS efekt) | Müzik/SFX listesi Mixer'a bağlanmak üzere Bilge'ye, final MP4 |
| 20–23 | Tam oyun ilk baştan sona oynanış | Ana menü + Pause + ses ayarı | MP4 son hâl + jenerik |
| **23:00** | **FREEZE.** Bundan sonra yeni mekanik yok. | | |

### Pazartesi 21 Aralık — Polish + teslim
| Blok | Herkes |
|---|---|
| 10–15 | Bug listesi (GitHub Issues), ses ve ışık polish, zorluk ayarı (Config SO değerleri) |
| 15–18 | 3 kişi ayrı ayrı baştan sona oynar, not alır |
| 18–20 | Son düzeltmeler. **Sarp: Windows build** (File > Build Profiles > Windows) |
| **21:00** | Build zip + itch.io/teslim sayfası. 23:59 son sınır. |

---

## 3. Faruk'un tam listesi (kod yok)
1. **Palet** `Art/Palette/palette.png` + `palette.md` (6–8 HEX; soğuk uç ofis, sıcak uç kasetler).
2. **Font:** Türkçe karakter destekli pixel font + gövde fontu (lisansı uygun). Bilge'ye ver.
3. **Ofis:** low-poly paket seç (Sarp ile), `Assets/ThirdParty/`'e import, `Prefabs/Environment/ENV_Office.prefab` olarak yerleştir (Sarp'ın graybox ölçüsüne göre). Ayrıca: solgun çiçek, canlı çiçek, fatura, Excel monitör, portre, masa lambası objeleri (Sarp `BeatVisibility` ile açıp kapatır).
4. **Kasetler:** her kaset için tile seti (16×16, PPU 16) + `LVL_C1/C2/C3_Art.prefab`. Oyuncu sprite (ortak), K1 rakipler (Savunmacı, Koşucu), top; K2 damla, sarkaç fırça, sel, terebentin tüpü, şövale; K3 bekçi heykeli (Antik canlı/Yıkık enkaz), blok, iki çağ tile seti; 3 collectible; 2D hayalet.
5. **Metinler:** `speakers.json`, `act1.json`, `act2.json`, `act3.json` (şema ARCHITECTURE §8, zorunlu ID listesi). jsonlint ile kontrol.
6. **Ses:** CC0 müzik (menü, ofis ambiyans, 3 kaset), SFX (adım, floresan vızıltı, otomat, mühür, telefon, SMS, VHS tape, top, boya, taş). `Audio/` altına.
7. **Final MP4:** 4 kare motion comic, 1920×1080, 30 fps, H.264 + AAC, ~40–60 sn. `Video/final_cinematic.mp4`.

Faruk **sahnelere yerleşim yapmaz**; prefab günceller, sahne sahibi bir kez koyar.

---

## 4. İş emri kataloğu
| Kod | Kim | Gün | Başlık | Bağımlı |
|---|---|---|---|---|
| S-01 | Sarp | Cu | FPS + etkileşim ışını | core-v1 |
| S-02 | Sarp | Cu | RetroScreen + BeatVisibility + BeatLightPreset + OfficeSceneRoot | S-01 |
| S-03 | Sarp | Ct | OfficeDirector Perde 1 + Chore/Cassette/DialogueTrigger | S-02, B-02 |
| S-04 | Sarp | Ct | GhostController + dönüş sekansları | S-03 |
| S-05 | Sarp | Pz | K3: EraShiftAbility + EraVariant + blok + bekçi | B-01, B-03 |
| S-06 | Sarp | Pz | Final: kapı yüzleşmesi + FinalVideoController | S-04 |
| B-01 | Bilge | Cu | Player2DController | core-v1 |
| B-02 | Bilge | Cu | DialogueService + DialogueView + SmsView + InteractPromptView | core-v1 |
| B-03 | Bilge | Ct | GameBootstrap + SceneFlowController + VhsTransition + AudioManager | B-02 |
| B-04 | Bilge | Ct | K1 mekanik: BallThrower, TimeFreezeAbility, Freezable, KillZone/Checkpoint, CassetteGoal | B-01 |
| B-05 | Bilge | Ct | K1 düşmanlar + BasketHoop + geri sayan saat | B-04 |
| B-06 | Bilge | Pz | K2: TimeRewindAbility, Rewindable, DissolvingPlatform, terebentin, sel | B-04 |
| B-07 | Bilge | Pz | MainMenu + PauseMenu + ses ayarları | B-03 |

S-01, B-01: `FAZ0_GOREV_DAGILIMI.md` içinde. S-02 ve B-02: `IS_EMIRLERI_CUMA.md` içinde. Diğerleri bir önceki merge edilince yazılır.
