# ART_DIRECTION.md — Görsel Yön, Sahne Tasarımı ve Varlık Kaynakları

> Hedef: Jüri ilk 10 saniyede "bu ekip bir stil seçmiş ve sonuna kadar tutarlı" desin. Grafik puanı (25) model kalitesinden çok **tutarlılık, ışık ve renk** ile kazanılır.
> Sahibi: Faruk (nihai karar). İlk geçişleri Sarp'ın oturumu yapar, Faruk paletle ince ayar yapar.
> Kural: Yalnız CC0 (zorunluysa CC-BY + atıf). Her varlık CREDITS.md'ye girmeden commit'lenmez.

---

## 1. Tek cümlelik stil
**"Soğuk, sisli bir PS1 gece ofisi; içine gömülü sıcak, canlı pixel-art anılar."**
İki dünya aynı 480×270 piksel ızgarasını ve aynı ana paletin iki ucunu paylaşır: ofis paletin **soğuk** ucunu, kasetler **sıcak** ucunu kullanır. Hikâye ilerledikçe ofis sıcak uca kayar; final iki dünyanın birleştiği andır.

## 2. Ana palet (öneri — Faruk onaylar/değiştirir)
| Rol | HEX | Nerede |
|---|---|---|
| Gece laciverti (en koyu) | `#0E1420` | Ofis gölgeleri, UI arka plan |
| Çelik gri | `#2A3644` | Ofis duvar/metal |
| Floresan mavi-gri | `#6F8DA3` | Ofis ışık rengi (başlangıç) |
| Soluk floresan | `#C9D7DE` | Işık parlaması, UI metin |
| Koyu sıcak ahşap | `#3B2519` | Masa, kasetçalar, sıcak gölge |
| Kehribar | `#F0A04B` | Masa lambası, final ışığı, vurgu |
| Gün batımı turuncusu | `#E2683C` | K1 ana renk, ödül vurguları |
| Sıcak krem | `#FFE6B8` | Kaset ışıkları, sıcak metin |
Kaset başına **en fazla 3 ek aksan rengi** serbest (bkz. §4). Bunun dışında renk yok.

## 3. 3D Ofis — PS1 görünümünün 6 katmanı (önem sırasıyla)
1. **Işık (en önemli):** Tavan floresanları = emissive tüp + Point Light, `#6F8DA3`. 1–2 tanesi rastgele titrer (Perde 1). Koridor ucu karanlık. Sıcak lamba yalnız A2_C2_Return sonrası. Gerçek zamanlı ışık sayısı ≤ 8.
2. **Sis:** URP Fog (Exponential Squared), renk `#0E1420`, koridorda yoğun, odada hafif. Sis = derinlik + korku + düşük poligon kusurlarını saklar.
3. **Post-Processing:** Bloom (threshold ~0.9, scatter 0.7), Color Grading (Lift soğuk; sıcak profil için Gain kehribar), Vignette 0.3, Film Grain hafif, Chromatic Aberration çok hafif. Kaset dönüşünde 0.3 sn "VHS tracking" kayması.
4. **PS1 shader (Shader Graph "PS1_Lit"):** vertex snapping (ekran uzayında 160×90 ızgaraya yuvarlama, şiddet ayarlı), Point filtreli doku, 4×4 Bayer dithering, ışık vertex başına (Gouraud hissi).
5. **Doku:** 64–128 px, Point filter, mipmap kapalı. Fotoğraf dokuları (ambientCG/Poly Haven) küçültülüp palete yakın tonlara itilir (Color Grading zaten yapar).
6. **Modeller:** Kenney Furniture Kit (düz renkli low-poly) + PS1_Lit + doku = tutarlı görünüm. Eksikler (otomat, kasetçalar, asansör, duvar saati) ProBuilder ya da basit mesh + doku ile.

### Sahne sahne ofis
| Sahne / Beat | Kompozisyon | Işık & renk | Ses atmosferi | Akılda kalacak detay |
|---|---|---|---|---|
| **Asansör** (A1_Elevator) | Dar kutu, metal panel dokusu, kat göstergesi | Tek titrek tepe ışığı, yeşilimsi | Mekanik uğultu, *ding* | Kat göstergesi sayıları değil, saat gösterir: 23:47 → 01:29 |
| **Koridor** (A1_Coworker) | Uzun, tavanda tekrar eden floresan sırası, sonunda karanlık | Soğuk, sis yoğun | Floresan vızıltısı, uzak klima | İş arkadaşı silueti karşıdan gelir, asansöre biner, kapı kapanır |
| **Ofis odası** (A1_Chores) | Bölmeli masalar (cubicle), ortada senin masan; pencerede gece şehri | Soğuk; tek masa üstü ışıksız | Klavye yok, sadece vızıltı + saat tik | Duvar saati kırmızı 7-segment **01:29**; tik sesi var ama saniye ilerlemiyor |
| **Hayalet korku** (Fear) | Koridor ucunda yarı saydam siluet | Floresan bir anlığına söner | Arkadan adım, fısıltı | Siluet yalnız periferide; bakınca kaybolur |
| **Dönüş 1** (A2_C1_Return) | Masa yakın plan | Hâlâ soğuk, bir ton yumuşak | Korku sesleri kesilir | Solgun çiçek dikleşir; bileklik masada |
| **Dönüş 2** (A2_C2_Return) | Monitörde gri Excel (sert kesme) | **Masa lambası kendiliğinden yanar** → ilk sıcak ışık havuzu | Telefon titreşimi | Portre monitöre yaslı; ekran ışığı soğuk, lamba sıcak — kontrast |
| **Dönüş 3** (A2_C3_Return) | Geniş plan | Tüm ofis kehribar; sis inceltilir | Vızıltı azalır, uzak müzik kutusu | Kehribar kolye kasetçaların yanında hafif parlar |
| **Yüzleşme** (A3_Confrontation) | Kapı önünde hayalet, Cinemachine yavaş dolly | Sıcak ofis + hayaletin soğuk neon konturu | Sessizlik + tek kalp atışı | Yaklaşınca hayaletin yüzü oyuncunun yüzü (aynı model, soluk) |

## 4. 2D Kasetler — sanat yönü
Ortak: 16×16 tile, PPU 16, Pixel Perfect Camera 480×270, **3 katman parallax** (uzak siluet / orta dekor / oyun katmanı), oyuncu sprite'ı her kasette aynı (kıyafet rengi kasetin aksanı). Ekranın köşesinde VHS OSD yazısı ("PLAY ▶" + sayaç). Hafif CRT tarama çizgisi ve köşe kararması (post-process veya overlay).

| Kaset | Atmosfer | Aksan renkleri (+ ana palet sıcak ucu) | Parallax | Okunabilirlik kuralı |
|---|---|---|---|---|
| **K1 Son Saniye** | Gün batımında okul/sokak basket sahası; tel örgü, tribün, uzakta şehir | `#7A3E9D` mor gökyüzü, `#2E8B8B` saha çizgisi, turuncu | Gün batımı gradyanı / şehir silueti / tribün ve tel örgü | Tehlikeler (rakipler) mor-siyah; donmuş top buz-beyazı parıltı |
| **K2 Yarım Kalan Tuval** | Dev eskiz defteri: krem kâğıt zemin, kurşun kalem çizgili platformlar, ıslak boya lekeleri | `#E8457A` magenta, `#2FB5A8` turkuaz, `#F5C842` sarı | Kâğıt dokusu / dev kalem ve fırçalar / oyun katmanı | Islak (eriyen) boya parlak ve damlayan; kuru zemin kalem çizgisi; sel koyu mürekkep |
| **K3 Kayıp Harabe** | Meşale ışıklı tapınak; Antik = yeşil-altın sağlam taş, Yıkık = gri, sarmaşık, enkaz | `#3E8E5E` yeşim, `#C9A14A` altın, `#6B6B73` taş grisi | Mağara derinliği / sütunlar / oyun katmanı | Çağ değişince palet de değişir (Antik sıcak-doygun, Yıkık soğuk-soluk); 2D Light ile meşale titrer |

**Hayalet (2D):** Tüm kasetlerde aynı: yarı saydam, soğuk neon kontur (`#6F8DA3` + glow), hareketsiz, yalnız ödül anında belirir. Ofisteki hayaletle aynı renk = görsel bağ.

## 5. UI
- Fontlar: **VT323** (VHS OSD, saat, HUD) + **Pixelify Sans** (diyalog, SMS). İkisi OFL, Türkçe karakter kontrol edildi.
- SMS ekranı: 2000'ler tuşlu/ilk akıllı telefon havası; koyu ekran, baloncuklar palet içi (player = kehribar, kız arkadaş = krem).
- Diyalog bandı: ekran altı, %80 opak lacivert, ince kehribar çerçeve, daktilo efekti.
- Her UI geçişi DOTween ile (0.12–0.25 sn), asla anlık.

## 6. Varlık kaynakları (lisansları doğrulandı — indirmeden önce sayfayı tekrar kontrol et)
| Kaynak | Ne için | Lisans |
|---|---|---|
| kenney.nl — Furniture Kit (140 model) | Ofis mobilyası | CC0 |
| kenney.nl — diğer kitler (1-Bit Platformer, UI/Interface/Impact sesleri) | Yer tutucu tile, UI sesi | CC0 |
| quaternius.com | Eksik low-poly modeller | CC0 |
| ambientcg.com | Duvar, halı, tavan karosu, metal, ahşap dokuları; ayrıca decal'ler | CC0 1.0 (ticari kullanım ve dağıtım dahil) |
| polyhaven.com | Doku, birkaç model, HDRI (gece şehri için) | CC0 |
| itch.io / OpenGameArt — **yalnız CC0 filtresiyle** | 16×16 tile setleri: VEXED "Retro Lines" ve "Block Land" (CC0), RottingPixels cave/nature 16×16 (CC0, K3 için iyi aday) | CC0 (sayfada "Asset license" satırını kontrol et) |
| freesound.org — CC0 filtresi | Floresan vızıltısı, adım, kaset, VHS, telefon | CC0 |
| Google Fonts | VT323, Pixelify Sans | OFL |
**Kaçın:** FreePBR (ticari kullanım ücretli), lisansı yazmayan itch.io sayfaları, "free for personal use", NC/ND, Asset Store.

## 7. Bugünün varlık iş akışı (2 saatte bitir)
1. **Faruk (15:00–16:00):** Paleti onayla. Kaset başına bir referans moodboard (her biri 5 görsel, sadece ilham, oyuna girmez).
2. **Sarp'ın oturumu (15:00–16:00):** ambientCG/Poly Haven'dan 8 doku + Kenney Furniture Kit → ThirdParty, CREDITS.md. "Ofisi Giydir" menüsü.
3. **Faruk (16:00–18:00):** K1 tile'ları: Retro Lines/Block Land'i taban alıp paletine boya **ya da** kendi çizimi. Oyuncu sprite'ı (idle 2, run 4, jump 1, fall 1 kare). Top (1 kare + donmuş hâli).
4. **Bilge:** Faruk'tan tile gelmeden yer tutucu (1-Bit, tint) ile mekanik geliştirir; sanat gelince prefab değişir, kod değişmez.

## 8. Kalite kontrol listesi (her sahne için "bitti" demeden önce)
- [ ] Ekranda palet dışı renk var mı? (Color Grading sonrası)
- [ ] Oyuncu ile tehlike 1 saniyede ayırt ediliyor mu?
- [ ] Sahnenin tek bir "akılda kalan detayı" var mı? (§3 tablosu)
- [ ] Ses: ortam sesi + en az 3 etkileşim sesi var mı?
- [ ] Ekran görüntüsü `docs/screens/`'e alındı mı? (jüri sayfası ve itch.io için de lazım)
