# CASSETTE_DESIGN.md — Kaset Level Çizim Rehberi (Faruk için)

> Kaynak: `STORYBOARD.md` §3 (hikâye, atmosfer, ödüller) + `HANDOFF.md` §5 (oda tasarımı). Bu belge ikisine **aykırı bir şey eklemez**, yalnızca ölçü ve çizim kurallarını verir.
> Kod yazmazsın. Sen **çizer ve prefab'a yerleştirirsin**; oyun objelerini (düşman, top, platform) sahnenin sahibi (K1/K2: Bilge, K3: Sarp) senin eskizine göre koyar.
> Soru olursa: K1/K2 → Bilge, K3 → Sarp.

---

## 0. Altın kurallar (her kaset için)

| Kural | Değer | Neden |
|---|---|---|
| Tile boyutu | **16×16 px**, Pixels Per Unit **16** | 1 tile = 1 Unity birimi. Tüm hesaplar buna göre. |
| Ekran | **480×270 px = 30×17 tile** | Pixel Perfect Camera bu çözünürlükte çizer. |
| Oda boyu | Genişlik **2–4 ekran (60–120 tile)**, yükseklik **1–2 ekran (17–34 tile)** | Kamera oda içinde kayar, odanın dışını göstermez. |
| Sprite import | Filter Mode **Point (no filter)**, Compression **None**, PPU **16**, Pivot **Bottom Center** (karakterler) | Bulanık piksel olmasın, ayaklar zemine otursun. |
| Renk | Yalnız `Art/Palette/palette.md`'deki renkler. Kasetler paletin **sıcak** ucu. | Grafik puanı: "tek bütün". |
| Kenar | Oda çerçevesi tamamen kapalı (duvar/tavan) ya da altında ölüm çukuru | Oyuncu haritadan dışarı düşmesin. |

### Oyuncunun fizik sınırları (level'ı bunlara göre çiz)
| Hareket | En fazla | **Rahat çizim değeri** |
|---|---|---|
| Zıplama yüksekliği | 3.2 tile | Basamak/duvar **≤ 3 tile** |
| Koşarak zıplama mesafesi | ~4.3 tile | Boşluk **≤ 3 tile** (4 tile = zor) |
| Oyuncu boyu | 1 × 1.5 tile | Geçitler en az **2 tile** yüksek |
| Donmuş top (K1) | +1 tile basamak | "Topsuz aşılamaz" duvar **4–5 tile** |

**Kural:** Bir engel "yetenek olmadan geçilmemeli" ise fizik sınırının **en az 1 tile** üstünde olsun (ör. duvar 5 tile). "Rahat geçilmeli" ise sınırın **en az 1 tile** altında olsun (ör. boşluk 3 tile).

### Her odada olması gerekenler
1. **Giriş checkpoint'i** (odanın sol başı, düz zemin, en az 3 tile genişlik). Ölünce buraya dönülür.
2. **Oda adı** — sahne sahibi Inspector'a yazar; sen eskizde odaya bir ad ver (ör. "Isınma", "Sekme Sokağı").
3. **İlk tehlike güvenli yerde öğretilir:** ilk gördüğün yeni engelin altında ölüm çukuru olmasın; ikinci kez gördüğünde olsun.
4. **Çıkış** odanın sağında, 2 tile yüksek açıklık.

### Eskiz teslimi (`docs/levels/`)
- Kareli kâğıda çiz, **1 kare = 1 tile**. Telefonla fotoğrafını çek: `docs/levels/K1_oda1.jpg` gibi.
- Eskizde işaretle: `S` = başlangıç/checkpoint · `X` = ölüm çukuru · `E` = çıkış · düşman/obje harfleri aşağıdaki tablolarda.
- **Önce eskiz, sonra çizim.** Eskizi sahne sahibi onaylamadan tilemap boyama.

---

## 1. Prefab yapısı (`Prefabs/Environment/LVL_C1_Art.prefab` gibi)

```
LVL_C1_Art                     (pozisyon 0,0,0 — oda 1 sol alt köşesi = 0,0)
├─ Grid                        (Cell Size 1,1,0)
│  ├─ TM_Background            Sorting Layer: Background   (çarpışma YOK)
│  ├─ TM_Ground                Sorting Layer: Ground       Layer: Ground2D  ← ÇARPIŞAN zemin/duvar
│  ├─ TM_Props                 Sorting Layer: Props        (çarpışma YOK, süs)
│  └─ TM_Foreground            Sorting Layer: Foreground   (oyuncunun ÖNÜNDE kalan süs, az kullan)
└─ Parallax                    Sorting Layer: Background, 2–3 katman 480×270 görsel
```

**TM_Ground'a çarpışma ekleme (bir kez, Unity'de menüyle):**
1. Hierarchy'de `TM_Ground`'u seç.
2. Inspector > **Add Component** > `Tilemap Collider 2D` yaz, ekle. *(Tile'lara çarpışma verir.)*
3. Add Component > `Composite Collider 2D` ekle. Unity otomatik bir `Rigidbody 2D` ekler.
4. `Rigidbody 2D` > Body Type: **Static**. *(Zemin hareket etmez.)*
5. `Tilemap Collider 2D` > Composite Operation: **Merge**. *(Tile'ları tek pürüzsüz yüzeye birleştirir; oyuncu tile köşelerine takılmaz.)*
6. Inspector'ın en üstünde **Layer** > `Ground2D`. "Change children?" sorarsa **No**.

**Oda sırası:** Odaları prefab içinde **soldan sağa yan yana** diz, aralarında **4 tile boşluk** bırak (her odanın kendi kamera sınırı var). Oda 1 x=0'dan başlar.

> K3 farklıdır: iki çağ için iki zemin tilemap'i vardır, bkz. §5.

---

## 2. Ortak çizim listesi

| Obje | Boyut (px) | Kare | Not |
|---|---|---|---|
| Oyuncu (3 kasette aynı) | 16×24 | idle 2, run 6, jump 1, fall 1, land 1 | Pivot alt orta. K2'de "fırça sallama" 2 kare (geri sarma pozu) |
| 2D hayalet | 16×24 | görün 3, baş onayı 3, kaybol 3 | Yarı saydam, paletin soğuk ucundan **tek** renk (ofisteki hayaletle aynı). Ödülün yanında belirir. |
| Checkpoint | 16×16 | pasif 1, aktif 2 | Kasete göre: K1 forma askısı, K2 boya kovası, K3 meşale |
| Ölüm/respawn efekti | 32×32 | 4 | VHS bozulması gibi; kod "◀◀ REW" yazısını ayrıca gösterir |
| Collectible (ödül) | 16×16 | parıltı 4 | K1 **kurutulmuş çiçek & bileklik** · K2 **suluboya çiçek portresi** · K3 **kehribar içinde çiçek kolye** |
| Tileset (her kaset) | 16×16 | — | En az: üst kenar ×3, orta dolgu, yan duvar ×2, alt kenar, iç köşe ×4, tek platform ×3 (sol/orta/sağ) = **15 tile** |

Ödüllerin 3D hâlleri ofiste masaya gelir: aynı tasarım olsun (Grafik bütünlüğü).

---

## 3. K1 — Basketbol "Son Saniye" (sahne sahibi: Bilge)

**Atmosfer:** Turuncu gün batımı, eski okul spor salonu / sokak basketbolu sahası.
**Yetenek:** Top at (Sol Tık yöne / J 45°). `[F]` son atılan topu havada dondurur → top **basamak** olur. Tekrar `[F]` → çözülür. En fazla 2 top.

### Çizilecekler
| Obje | Boyut | Kare | Not |
|---|---|---|---|
| Top | 12×12 | dönen 4 | Donmuş hâli: mavi-beyaz kontur (kod renk verir, ayrı çizme) |
| **Savunmacı** (eskizde `D`) | 16×24 | bekle 2, blok 2, sersem 4 | Kollar açık. Sersemken başında dönen yıldız/saat |
| **Koşucu** (`R`) | 16×24 | yürü 4, koş 4, sersem 4 | |
| *Kaptan (bonus, kesilebilir)* (`C`) | 16×24 | at 3 | En son çiz |
| Pota + panya (`H`) | 32×48 | file sallanma 3 | Odanın en tepesinde |
| Şut saati ekranı | 48×16 | — | Duvara asılı dijital tabela; rakamları kod yazar |
| Sekme duvarı (`B`) | tile | — | Normal duvardan farklı renk (turuncu kauçuk). Ayrı tile seti: 3 tile |
| Hareketli platform (`M`) | 48×16 | — | 3 tile genişlik |
| Kalabalık/tribün | parallax | — | Zirvede arka planda |

### Odalar
**Oda 1 — "Isınma" (Öğret)** · 60×17 tile
```
 tavan ████████████████████████████████████████████████████████████
       █                                  ███                      E
       █                                  █D█ ← 4 tile koridor       E
       █ S                ████████        █ █    tavanı alçak       ██
       █████████  XXXXXXX █      █████████   ████████████████████████
               ^7 tile boşluk  ^5 tile duvar
```
- 1. engel: **5 tile duvar** (topsuz aşılmaz) → topu yukarı at, tepede dondur, üstüne çık. *Altında çukur yok (güvenli öğretim).*
- 2. engel: **7 tile çukur** → topu ortasına dondur, iki zıplamayla geç.
- 3. engel: **Savunmacı** alçak tavanlı koridorda; önden atış bloklanır. Tavanın eğik kısmından **sekme** ile arkasına vur → sersem → içinden geç.

**Oda 2 — "Sekme Sokağı" (Kombine)** · 90×24 tile
- Sekme duvarları (`B`) arasında zikzak tırmanış; top tepe noktasında dondurulup basamak yapılır.
- Çukur üstünde **hareketli platform** (`M`) — üstündeyken atış.
- Sonda **Koşucu** (`R`) devriye geziyor: önüne top dondur → toslar, sersemler. Ya da topla vur.

**Oda 3 — "Son Saniye" (Zirve)** · 30×34 tile (2 ekran yüksek kule)
- Kulenin tepesinde **pota** (`H`); ekranda **00:24'ten geri sayan şut saati**.
- Bir topu basamak yap, çık; ikinci topu potaya at. Basket olunca saat **00:01'de donar**, buzzer + kalabalık → ödül (çiçek & bileklik) belirir, yanında 2D hayalet.
- *(Bonus)* Kaptan kulenin dibinde; atışları donmuş topa çarpınca yok olur.

---

## 4. K2 — Resim "Yarım Kalan Tuval" (sahne sahibi: Bilge)

**Atmosfer:** Dev bir eskiz defteri ve canlı boya lekeleri; rengârenk.
**Yetenek:** `[R]` basılı tut → oyuncu yerinde durur, **çevre geri sarılır** (son ~5 sn). Terebentin çubuğu biter; tüplerle dolar.

### Çizilecekler
| Obje | Boyut | Kare | Not |
|---|---|---|---|
| **Islak boya platform** (`W`) | 48×16 | sağlam 1, eriyen 4, damlayan 2 | Eriyen karelerin tersi = geri gelme animasyonu (kod ters oynatır) |
| Silinmiş köprü | 48×16 | silik 1 | Kurşun kalem çizgisi gibi; geri sarınca boyanır |
| **Mürekkep damlası** (`I`) | 16×16 | düşen 2, sıçrama 4 | Üstü düz olsun: geri sarılınca üstünde durulur (asansör) |
| Damla deliği | 32×16 | — | Tavanda, damlanın doğduğu yer |
| **Sarkaç fırça** (`P`) | 16×48 | — | Pivot **üst orta** (asıldığı nokta) |
| **Boya seli** (`F`) | 16×16 tile + ön dalga 32×270 | dalga 4 | Soldan ilerleyen duvar; tek renk dolgu + kabarcıklı ön yüz |
| Terebentin tüpü (`T`) | 8×16 | parıltı 2 | |
| Boş şövale → dolu tablo (`G`) | 32×48 | boş 1, dolma 6 | Son karede tablo = **suluboya çiçek portresi** |
| *Kara leke (bonus)* (`K`) | 16×16 | 4 | En son çiz |
| Geri sarma ekranı | — | — | Kod sepya + ters çizgi efektini verir; çizme |

### Odalar
**Oda 1 — "Islak Köprü" (Öğret)** · 60×17 tile
- Çukur üstünde tek **ıslak boya köprü** (`W`, 3 parça). Üstüne basınca erir → oyuncu karşıya ulaşamaz ama **düşmez** (köprü kısa bir çukurun üstünde, altında güvenli zemin + geri dönüş merdiveni).
- `[R]` ile köprüyü geri getir, bu sefer koşarak geç.
- 2. kez: aynı köprü bu sefer ölüm çukurunun üstünde. 1 terebentin tüpü.

**Oda 2 — "Damla ve Sarkaç" (Kombine)** · 60×34 tile (yukarı tırmanış)
- Tavandan periyodik **mürekkep damlaları** (`I`): değerse ölüm. Damla yere düştükten sonra `[R]` → damla yukarı yükselir, üstünde dur = **asansör**. Yukarıdaki çıkıntıya ulaş.
- **Sarkaç fırçalar** (`P`) geçidi kapatır; geri sarınca ters salınır → geçiş aralığı.
- 2 terebentin tüpü.

**Oda 3 — "Boya Seli" (Zirve)** · 120×17 tile (uzun kovalamaca)
- Soldan ilerleyen **boya seli** (`F`); oyuncu sağa kaçar. Arkada eriyen platformlar, önde silinmiş köprüler.
- Sel de geri sarılabilir → seli geri iter ama terebentin yakar. Tüpler **az**: 3 adet, risk/ödül yerlerinde.
- Sonda **boş şövale** (`G`): dokununca tablo suluboya ile dolar → ödül + 2D hayalet.

---

## 5. K3 — Arkeoloji "Kayıp Harabe" (sahne sahibi: **Sarp**)

**Atmosfer:** Meşale ışıklı antik tapınak, sarmaşıklar, gizemli taş mekanizmalar.
**Yetenek:** `[Q]` → **Antik (sağlam)** ↔ **Yıkık (bugün)** anlık geçiş. Oyuncu hedef çağın duvarının içindeyse geçiş reddedilir.

### İki çağ = iki tile seti, AYNI ızgara
Her yer iki kez çizilir: Antik hâli ve Yıkık hâli. **İkisi üst üste aynı koordinatta durur**, oyunda biri görünür.

```
LVL_C3_Art
├─ Grid
│  ├─ TM_Background_Shared     Sorting: Background            (iki çağda aynı uzak arka plan)
│  ├─ TM_Ground_Shared         Sorting: Ground   Layer: Ground2D    ← iki çağda da var olan zemin
│  ├─ Ancient
│  │  ├─ TM_Ground_Ancient     Sorting: Ground   Layer: EraAncient  ← yalnız Antik'te katı
│  │  └─ TM_Props_Ancient      Sorting: Props    (meşale, sarmaşık, sağlam süs)
│  └─ Ruined
│     ├─ TM_Ground_Ruined      Sorting: Ground   Layer: EraRuined   ← yalnız Yıkık'ta katı
│     └─ TM_Props_Ruined       Sorting: Props    (enkaz, kırık sütun, toz)
└─ Parallax_Ancient / Parallax_Ruined
```
- Çarpışma ekleme adımları §1 ile aynı; her `TM_Ground_*` için ayrı yap ve Layer'ı tablodaki gibi seç.
- **Ortak zemine** (`TM_Ground_Shared`) yalnız iki çağda da gerçekten aynı kalan şeyleri koy (ana taban, dış duvarlar).
- Antik palet: altın/kum/yeşil sarmaşık. Yıkık palet: aynı tonların soluk/gri hâli. Siluetler aynı kalsın ki oyuncu yeri tanısın.

### Çizilecekler
| Obje | Boyut | Kare | Not |
|---|---|---|---|
| Duvar (Antik sağlam / Yıkık enkaz) | tile | — | Antik'te 5 tile yüksek; Yıkık'ta 1–2 tile moloz |
| Köprü (Antik sağlam / Yıkık kopuk) | tile | — | Yıkık'ta ortası yok |
| **İtilebilir taş blok** (`O`) | 32×32 | — | İki çağda aynı sprite, Yıkık'ta yosunlu varyant |
| **Basınç plakası** (`L`) | 32×8 | basılı 1 | Antik'te |
| Gizli geçit (kapalı/açık) | 32×48 | açılma 4 | Açılınca iki çağda da açık kalır |
| **Kazma** (oyuncunun elinde) | 16×16 | savurma 3 | Oyuncu sprite'ına bağlı, yatay + aşağı savurma |
| **Kazılabilir toprak/kaya** (`D`) | 16×16 | çatlak 3 (sağlam→çatlak→kırık) | Antik'te sert (3 vuruş), Yıkık'ta gevrek (1 vuruş). **Fosil saklayanla saklamayan AYNI görünür** (spoiler yok) |
| Kırılma efekti | 16×16 | 4 | Toprak parçacığı; fosil bulunca altın parıltı |
| **4 Fosil** (toplanabilir) | 16×16 | parıltı 3 | 4 farklı siluet: **kabuk (ammonit), diş, kanat/yaprak izi, omurga**. HUD'da da aynı sprite kullanılır |
| **Fosil çubuğu** (HUD) | 4 yuva × 20×20 | — | Köşede 4 yuva. Boşken **fosilin kendi koyu silueti**, bulununca renkli fosil gelir. Bir "bar" çerçevesi çizilir (taş levha) |
| **Fosil Muhafızı** Antik (`M`) | 32×48 | bekle 2, nişan 3, ateş 2 | Taş zırhlı iskelet. Silahı: taş-ok atan arbalet/sapan. Nişan alırken gözü parlar (0.5 sn uyarı) |
| Muhafız Yıkık = **kemik yığını** | 32×16 | — | Aynı yerde yerde yatan iskelet. Üstüne çıkılan platform. Dokunmak zararsız |
| Muhafız mermisi | 8×8 | uçuş 2 | Antik'e aittir: çağ değişince yok olur |
| **Fosil kapısı** (kapalı/açık) | 48×64 | açılma 5 | Üstünde 4 fosil yuvası; toplanan yuvalar dolu görünür |
| **Safari bitki örtüsü** (Antik: yeşil-altın / Yıkık: kuru-ağarmış) | | | **Akasya ağacı** (geniş şemsiye taç, 48×64; dal ucu tek yönlü platform), çalı (16×16, 3 varyant), uzun ot demeti (8×16, sallanır 2 kare), baobab gövdesi (64×96, dekor), kuru ölü ağaç (Yıkık), liana/sarmaşık (dekor) |
| **Kayalar** | 16×16, 32×24, 48×32 | — | Küçük, orta, iri kaya. Dekor ve zemin silueti; üstü basılabilir büyükler |
| **Dikenler** (`T`) | 16×16 | — | Antik'te yoğun dikenli çalı = ölümcül (gür, yeşil-mor). Yıkık'ta kurumuş, **zararsız dekor**. Aynı yer, aynı silüet |
| Savana arka planı | 3 katman | — | Uzak: mesa/tepe + güneş (Antik altın, Yıkık soluk). Orta: akasya silüetleri. Yakın: ot. Parallax için ayrı PNG |
| Çağ geçiş efekti | — | — | Kod beyaz flaş + toz partikülü verir; toz sprite'ı 4×4 px 3 kare çizebilirsin |
| Tapınak içi (Oda 4) | tile | — | Taş zemin/duvar, meşale 2 kare, sarmaşık, kapı, sunak |
| Ödül sunağı | 32×32 | — | Kehribar kolye üstünde parlar |
| Bekçi heykeli `Z`, taş sarkaç, çöken zemin *(KESİLEBİLİR)* | | | Zaman kalırsa Oda 3 için |

### Yeni oynanış (v1.4) — K3 daha uzun ve derin
**Atmosfer:** Oda 1–3 açık hava **safari harabesi** (sarmaşıklı kalıntılar savananın içinde: akasya ağaçları, çalılar, kayalar, dikenli çalılıklar, uzun otlar), Oda 4 meşale ışıklı **tapınak içi** (STORYBOARD'daki tapınak atmosferi). Antik = canlı, yeşil/altın; Yıkık = kurumuş, ağarmış.
**Kazma:** Oyuncu `[E]` / sol tık ile bakılan yöne (ya da `S` basılıyken aşağı) kazma savurur. Kazılabilir toprak/kaya vuruş sayısı kadar dayanır. Antik'te sert, Yıkık'ta gevrek: aynı duvara hangi çağda vurduğun maliyeti değiştirir.
**Gizli fosiller:** Haritada **4 fosil** gömülü (her odada 1), **hiçbir işaret yok**. Kazılabilir duvarların bir kısmı fosil saklar; fosil saklayan duvara vurunca farklı bir "tink" sesi ve küçük parıltı çıkar (adil ipucu: yalnız yakında duyulur). **Hepsi gerekli:** 4 fosil toplanmadan Oda 4'ün içindeki sunak kapısı açılmaz.
**Fosil çubuğu:** Ekranın köşesinde 4 yuvalı bir çubuk durur; her yuvada o fosilin **koyu gölgesi** vardır. Fosil bulununca kazı noktasından **yukarı doğru yükselir**, çubuktaki yuvasına uçar ve gölgenin yerine renkli fosil gelir.
**Muhafızlar:** Fosillerin koruyucusu. **Antik'te** silahlı ve canlı (nişan alır, 0.5 sn parlar, ok atar; ok değerse ölürsün), **Yıkık'ta** aynı noktada ölü kemik yığını (zararsız platform). Antik'e geçince ve bir ok uçuyorsa ok yok olur: çağ değiştirmek hem kaçış hem tehlike. Oyuncuyu **öldüremezsin**, silahın kazma. Kalkan: taş blok oku keser.
**Dikenler ve ağaçlar:** Antik'te dikenli çalılık ölümcüldür; Yıkık'ta kurumuştur ve geçilir (çağ = geçit). Akasya dalları tek yönlü platformdur (alttan zıpla, üstünde dur). Ağaç dalı ve kayalar yükseklik değiştirir.

### Odalar (4 oda, toplam hedef 8–10 dk; her odada orta noktada checkpoint)
**Oda 1 — "Savana Girişi" (Öğret)** · 110×20 tile · güneşli açık hava
- Sırayla öğretir: (a) **5 tile antik duvar** → `[Q]` → Yıkık'ta moloz, geç. (b) **Kopuk köprü** → `[Q]` → Antik'te geç (altta güvenli zemin). (c) **Dikenli çalılık** (Antik'te yolu kapatır) → `[Q]` → Yıkık'ta kurumuş, yürü geç (öğretim: *Antik çalı ölür, Yıkık geç*). (d) **Kazma öğretisi:** yolu kapatan toprak duvarı; Antik'te 3 vuruş, Yıkık'ta 1 vuruş. (e) Antik'te **silahsız muhafız** ayakta bekler, Yıkık'ta kemikleri yatar (ileriyi haber verir).
- **Fosil 1:** (d)'deki duvarın yanındaki dar nişte görünüşte aynı toprakla örtülü. Çukur/ölüm: yalnız diken (ilk çalılıkta altında güvenli yol var).

**Oda 2 — "Vadi ve Kazı" (Kombine)** · 100×34 tile (dikey), kanyon + akasya ormanı
- Aşağı kazma (`S`+vuruş) ile katmanlı zemin: üst kat → alt kat. Antik sert, Yıkık gevrek: hızlı inmek için Yıkık'a geç. Yukarı çıkış için **akasya dal platformları** (tek yönlü).
- **Blok + basınç plakası:** blok Antik'in orta platformunda; plakaya it, gizli geçit açılır (iki çağda açık). Yıkık'ta platform kayboluyorsa blok **alt kata düşer**, ikinci plaka başka bir yol açar (iki çözüm: biri kazarak).
- **Fosil 2:** alt katta blok düşünce açılan nişte. İlk **silahlı muhafız** (tek, ateşi yavaş, siperli).

**Oda 3 — "Dikenli Çalılık ve Muhafızlar" (Zirve)** · 120×20 tile
- Yoğun Antik dikenli çalılıklar arasında 3–4 silahlı muhafız çapraz ateş eder; Yıkık'ta dikenler kurur ve muhafızlar kemik platform olur. **Ritim:** Antik'te yürü (ok yağıyor) → ok yaklaşınca `[Q]` ile Yıkık'a geç (ok yok olur, diken yok) → kemik platformlara zıpla → Antik'e dön (altındaki zemin yalnız Antik'te olabilir). Taş blok kalkan.
- **Fosil 3:** bir kemik yığınının içinde (Yıkık'ta kazılır).

**Oda 4 — "Kutsal Oda" (Final)** · 110×28 tile · tapınak içi, meşaleler
- Tapınak girişinden sunağa kısa final parkuru: çağ geçişiyle köprüler, tek muhafız, bir kazı duvarı, dikenli çukur. **Fosil 4** bu odada gizli (kazı duvarı).
- Sunak odası **fosil kapısıyla** kapalı: `4/4` fosil gerekir. Eksikse kapı kapalı, oyuncu geri dönüp aramaya gider (`EVT_OsdTextRequested` ile "n FOSİL DAHA GEREK"). Açılınca sunakta **kehribar içinde çiçek kolye** → ödül + 2D hayalet.

---

## 6. Teslim sırası ve dosya adları

| Sıra | Ne | Dosya |
|---|---|---|
| 1 | Palet | `Art/Palette/palette.png` + `palette.md` |
| 2 | Oyuncu + 2D hayalet + checkpoint | `Art/Cassettes2D/Shared/` |
| 3 | K1 eskiz → tileset → objeler → `LVL_C1_Art.prefab` | `docs/levels/K1_*.jpg`, `Art/Cassettes2D/C1_Basketball/` |
| 4 | K2 aynı sıra | `Art/Cassettes2D/C2_Painting/` |
| 5 | K3 aynı sıra (iki çağ) | `Art/Cassettes2D/C3_Archaeology/` |
| 6 | 3 collectible (2D + ofis için 3D/billboard) | ilgili kaset klasörü |

**Sprite sheet adı:** `<kaset>_<obje>_<anim>.png` → `c1_defender_stun.png`. Tek PNG'de yatay şerit, her kare aynı boyut.
**Dilimleme:** Sprite'ı seç > Inspector > Sprite Mode: **Multiple** > **Sprite Editor** > Slice > Type: **Grid By Cell Size** > kare boyutunu yaz > Slice > Apply.
*(Sprite Editor açılmazsa Sarp `2D Sprite` paketini kuracak.)*

**Kesme sırası** (geride kalırsak bunlar çizilmez): Kaptan → Kara leke → K3 Oda 2 (blok, plaka, geçit).
