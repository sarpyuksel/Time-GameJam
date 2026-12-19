# ASSET_LIST — Harici Varlık Adayları ve Ofis Ölçüleri

> Kural: CLAUDE.md §8. **CC0 > CC-BY.** NC/ND/"kişisel kullanım"/belirsiz/başka oyundan/Asset Store **yasak**.
> Bu listedeki hiçbir şey **Sarp onaylamadan indirilmez.** Onaylanınca: indir → `Assets/ThirdParty/<PaketAdı>/` (lisans dosyasıyla) → `CREDITS.md` satırı → commit.
> Lisanslar 18.12.2026'da paketlerin kendi sayfasından doğrulandı. İndirirken sayfadaki lisans yazısına bir kez daha bak.

Durum (18.12 01:40: M1, T1, F1, F2, A1, A2 onaylandı ve indirildi; 19.12: C2, C3, C5 onaylandı, indirme ertelendi): ⏳ Öneri (onay bekliyor) · ✅ Onaylandı · ⬇️ İndirildi + CREDITS'te · ❌ Reddedildi

---

## 1. Office_3D graybox ölçüleri (Faruk → `ENV_Office`)

Graybox'ı **Jam > Setup > 9 - Office_3D Graybox Kur** kurar (kaynak: `Scripts/Editor/Office3D/OfficeGrayboxLayout.cs`).
Birim **metre** (1 Unity birimi = 1 m). Zemin y = 0. **+Z** = asansörden ofise doğru, **+X** = sağ.

### Mekân

| Bölge | X aralığı | Z aralığı | Tavan | Not |
|---|---|---|---|---|
| Asansör kabini | -1 … 1 | -12 … -10 | 2.6 | Kapı boşluğu 1.2 × 2.1, z = -10 (iki kanatlı, sürgülü) |
| Koridor | -1.2 … 1.2 | -10 … -2 | 2.8 | İş arkadaşı z ≈ -5'te karşılaşır, hayalet z ≈ -9.3'te görünür |
| Ofis odası | -5 … 5 | -2 … 6 | 3.0 | Koridor ağzı ön duvarda ortada (2.4 genişlik) |
| Ofis kapısı | x = 5 (sağ duvar) | 2.5 … 3.5 | 2.1 | Finalde hayalet önünde bekler (z = 3, x = 4.3) |

Duvar kalınlığı 0.1. Göz yüksekliği 1.6, oyuncu kapsülü 1.8 × r 0.3 → **geçitler en az 0.9 m** olmalı.

### `ENV_Office` başlangıç listesi (graybox adı → modelin karşılığı)

Her objenin **pivotu alt orta**, ölçeği 1, ön yüzü belirtilen yöne baksın. Merkez = graybox kutusunun merkezi; modeli bu kutunun içine sığdır.

| Graybox | Merkez (x, y, z) | Boyut (G × Y × D) | Hikâyedeki işi | Öncelik |
|---|---|---|---|---|
| GB_Desk | (0, 0.375, 2.5) | 1.6 × 0.75 × 0.8 | Oyuncunun masası, üst yüzey 0.75 | 1 |
| GB_Monitor | (0, 0.95, 2.8) | 0.55 × 0.4 × 0.05 | Excel ekranı, ön yüz -Z | 1 |
| GB_CassettePlayer | (0.55, 0.82, 2.45) | 0.35 × 0.14 × 0.25 | **[E]** kaset takma, kamera yaklaşır | 1 |
| GB_Papers | (-0.45, 0.77, 2.35) | 0.3 × 0.04 × 0.22 | **[E]** mühürleme görevi (+ ayrı mühür objesi) | 1 |
| GB_Vending | (-4.55, 0.95, 4.8) | 0.8 × 1.9 × 0.9 | **[E]** içecek görevi, ön yüz +X | 1 |
| GB_Phone | (-3, 0.8, 0.5) | 0.22 × 0.1 × 0.18 | **[E]** çalan telefon görevi | 1 |
| GB_Desk2 | (-3, 0.375, 0.5) | 1.6 × 0.75 × 0.8 | Yan masa (telefon bunun üstünde) | 2 |
| GB_WallClock | (0, 2.3, 5.97) | 0.6 × 0.25 × 0.05 | Dijital saat `01:29`, ön yüz -Z. Rakamları kod yazar → ekran yüzü boş/koyu | 1 |
| GB_OfficeDoor | (5, 1.05, 3) | 0.05 × 2.1 × 1.0 | Final kapısı, iç yüz -X | 1 |
| GB_ElevatorDoor_L/R | kapalı: (±0.3, 1.05, -10.12) | 0.6 × 2.1 × 0.05 | Sürgülü kapı kanatları (ayrı obje, kod açar) | 1 |
| GB_Plant | (-0.7, 0.9, 2.75) | 0.18 × 0.3 × 0.18 | Saksı: **solgun** ve **canlı** iki sürüm (BeatVisibility) | 1 |
| GB_DeskLamp | (0.7, 0.95, 2.75) | 0.15 × 0.4 × 0.15 | Sıcak masa lambası (K2 dönüşünde yanar) | 2 |
| GB_Trash | (1.0, 0.2, 2.0) | 0.3 × 0.4 × 0.3 | Çöp kutusu (fatura atılır) | 2 |
| Asansör kabini iç kaplaması | — | 2 × 2.6 × 2 | Panel, düğmeler, tavan lambası | 2 |
| Tavan floresanları | (±2.5, 2.9, 2), koridor (0, 2.7, -6) | 1.2 × 0.1 × 0.3 | Işık kaynağı yerleri (ışığı kod verir) | 2 |
| Dolgu: dolap, ikinci sandalye, pano, saksılar | — | — | Odayı doldurmak; geçitleri kapatmasın | 3 |

**Hikâye objeleri (ayrı prefab, `BeatVisibility` açıp kapatır):** buruşuk fatura, kurutulmuş çiçek & bileklik, suluboya portre (monitörün kenarına yaslı), kehribar kolye (kasetçaların yanında), kaset kutusu. Bunlar Faruk'un kendi çizimi/modeli; ölçü 0.1–0.3 m.

---

## 2. 3D model adayları (ofis)

| # | Paket | Yazar | URL | Lisans | Neden | Durum |
|---|---|---|---|---|---|---|
| M1 | Furniture Kit (140 model) | Kenney | https://kenney.nl/assets/furniture-kit | CC0 | Masa, sandalye, dolap, lamba, bitki, bilgisayar. Low-poly, PS1 görünüme uyar | ⬇️ |
| M2 | Furniture Pack (23 model, FBX/OBJ) | Quaternius | https://quaternius.com/packs/furniture.html | CC0 | M1'de eksik kalan büyük mobilyalar için yedek | — (şimdilik yok) |

Otomat, asansör, kasetçalar ve dijital saat bu paketlerde büyük olasılıkla yok → Faruk küplerden basit model yapar (en hızlısı) ya da OpenGameArt'ta **CC0 filtresiyle** arar.
**Önerim:** yalnız M1 ile başla. PS1 görünümünde 480×270'te detay zaten kaybolur; tek paket = tutarlı stil.

## 3. 2D tile set adayları (kasetler, Faruk → `LVL_C*_Art`)

Kural: **16×16 tile, PPU 16** (`docs/CASSETTE_DESIGN.md`). Faruk kendi çizer; bunlar **yedek / yer tutucu**.
Kenney *Pixel Platformer* serisi **18×18**, bizim ızgaraya uymaz → listeye alınmadı.

| # | Paket | Yazar | URL | Lisans | Boyut | Hangi kaset | Durum |
|---|---|---|---|---|---|---|---|
| T1 | 1-Bit Platformer Pack (400) | Kenney | https://kenney.nl/assets/1-bit-platformer-pack | CC0 | 16×16 | Üç kaset için yer tutucu. **Beyaz + şeffaf** sheet alındı, `kenney_1bit_000..399` olarak dilimli (Jam > Setup > 12); SpriteRenderer/Tilemap rengiyle palete boyanır | ⬇️ |
| T2 | Tiny Dungeon (130) | Kenney | https://kenney.nl/assets/tiny-dungeon | CC0 | 16×16 | K3 Arkeoloji — Yıkık çağ (taş, kırık duvar) | — (şimdilik yok) |
| T3 | Tiny Town (130) | Kenney | https://kenney.nl/assets/tiny-town | CC0 | 16×16 | K3 Antik çağ dekor / K2 atölye dekor | — (şimdilik yok) |

## 4. Fontlar (Google Fonts, OFL; hepsinde `latin-ext` = ğ ş ı İ ç ö ü var)

| # | Font | Yazar | URL | Lisans | Kullanım | Durum |
|---|---|---|---|---|---|---|
| F1 | VT323 | Peter Hull | https://fonts.google.com/specimen/VT323 | SIL OFL 1.1 | VHS OSD, saat, SMS — terminal/VHS havası | ⬇️ |
| F2 | Pixelify Sans | Stefie Justprince | https://fonts.google.com/specimen/Pixelify+Sans | SIL OFL 1.1 | Diyalog ve menü gövde metni (okunaklı piksel) | ⬇️ |
| F3 | Press Start 2P | CodeMan38 | https://fonts.google.com/specimen/Press+Start+2P | SIL OFL 1.1 | Yalnız başlıklar (küçük boyutta okunmaz) | — (şimdilik yok) |

**Önerim:** F1 + F2. Türkçe karakterler TMP font asset'i üretilirken "Character Set: Unicode Range" ile `20-7E,A0-17F` verilerek eklenir (B-02).

## 5. Ses adayları

| # | Paket | Yazar | URL | Lisans | Kullanım | Durum |
|---|---|---|---|---|---|---|
| A1 | Interface Sounds (100) | Kenney | https://kenney.nl/assets/interface-sounds | CC0 | Menü tıklama, SMS bildirimi, OSD | ⬇️ |
| A2 | Impact Sounds (130) | Kenney | https://kenney.nl/assets/impact-sounds | CC0 | Adım, top sekmesi, mühür, kapı | ⬇️ |

Floresan vızıltısı, asansör "ding", fısıltı, gece rüzgârı: **Freesound'da yalnız "Creative Commons 0" filtresiyle** ara. Her ses için tek tek URL + yazar bu tabloya eklenir ve onaya sunulur. **CC-BY** seçersen yazar adı CREDITS'e zorunlu.
Müzik: OpenGameArt'ta CC0 filtresi. Bulunan her parça ayrı satır.

---

## 6. 3D cila ve final adayları (Seçenek A "Premium PS1", 19.12)

Lisanslar 19.12.2026'da paketlerin kendi sayfasından doğrulandı. **Sarp onayladı ama indirme ertelendi:** önce S-05c kapanışı ve S-07 testi; C2/C3 asıl olarak S-08'de (Core onayı + SceneFlow main'e girince) gerekir.

| # | Paket | Yazar | URL | Lisans | İçerik | Ne için | Durum |
|---|---|---|---|---|---|---|---|
| C2 | Downtown City MegaKit | Quaternius | https://quaternius.com/packs/downtowncitymegakit.html | CC0 1.0 | 315 modüler şehir parçası (bina, sokak), FBX / glTF / Blend, dokulu | S-08 sokak + lobi; ofis penceresinden görünen şehir | ✅ (indirilmedi) |
| C3 | Universal Base Characters | Quaternius | https://quaternius.com/packs/universalbasecharacters.html | CC0 1.0 | 6 temel karakter (erkek/kadın, 3 oran), 20 saç, ~13k üçgen, Humanoid rig, FBX / OBJ / glTF / Blend, animasyonsuz | Patron, kız arkadaş, iş arkadaşı | ✅ (indirilmedi) |
| C5 | Clarens Night 01 (HDRI) | Dimitrios Savva, Jarod Guest / Poly Haven | https://polyhaven.com/a/clarens_night_01 | CC0 1.0 | Ay ışıklı tepe, vadide kasaba ışıkları, bulut + yıldız; 1K–24K HDR/EXR | Gece gökyüzü (skybox) ve ortam ışığı | ✅ (indirilmedi) |

Notlar:
- **C2 / C3:** Ücretsiz "Standard" sürüm paketin **bir kısmıdır**; Unity URP projesi, özel shader'lar ve rig'li .blend yalnız ücretli "Source" sürümünde (Patreon/itch). **Ücretsiz Standard FBX yeter**: PS1 materyallerimizi zaten kendimiz atıyoruz. Ücretli sürüm alınacaksa karar Sarp'ın. İndirmeden önce Standard paketin hangi modelleri içerdiğine bak.
- **C3:** Animasyon yok; Humanoid rig olduğu için Quaternius "Universal Animation Library" (ayrı paket, ayrıca lisans kontrolü) ya da basit idle yeter. Mixamo **kullanılmaz** (CC lisansı değil, §8).
- **C5:** Sahne bir **tepe / kasaba**, şehir sokağı değil. Gökyüzü ve uzak ışıklar için uygun; "şehir içi" görünümü C2 binalarıyla verilir. 480×270/640×360'ta **1K ya da 2K** yeter (build boyutu).
- Poly Haven: atıf zorunlu değil, ama CREDITS satırı yine yazılır (§8).

---

## Onay sonrası iş akışı (Faruk/Bilge)
1. Paketi sayfasından indir (zip). **Lisans dosyasını silme.**
2. Unity içinde `Assets/ThirdParty/<PaketAdı>/` klasörüne yalnız kullanacağın dosyaları + `License.txt`'yi sürükle (tüm paketi değil: build şişmesin).
3. `CREDITS.md` → ilgili tabloya satır ekle (Projede nerede = klasör yolu).
4. **Jam > Setup > 8 - Jenerik Metnini Üret** çalıştır.
5. Bu dosyada durumu ⬇️ yap. Aynı commit'te: varlık + CREDITS.md + credits_roll.txt.
