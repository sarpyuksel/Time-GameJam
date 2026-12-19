# STORYBOARD.md — Game Jam: ZAMAN

> **Tek Doğruluk Kaynağı (Hikâye & Akış):** Bu belge; Sarp, Bilge, Faruk ve AI ajanlarının (Claude / Antigravity) tüm sahneleri, diyalog ID'lerini, `StoryBeat` durumlarını ve görsel/işitsel geçişleri birebir aynı dilde uygulaması için hazırlanmıştır.

---

## 1. Genel Bakış

- **Logline (Tek Cümlelik Özet):** Çocukluk hayallerini (Basketbol, Sanat, Arkeoloji) geride bırakıp sevdiği kadına iyi bir hayat sunmak adına muhasebeci olmuş genç bir adam, gece yarısı `01:29`'da donmuş ofisinde gizemli kasetlerle tutkularını yeniden yaşar; başta korktuğu hayaletin kendi bastırılmış benliği olduğunu anlayıp onunla birleşerek istifa eder ve sevdiği kadına mağazadan değil, kendi tutkularından doğan hediyelerle döner.
- **Ana Fikir:** Geçmişe takılıp kalmak ya da hayallerini erteleyip ruhunu öldüren bir rutine hapsolmak bugünü dondurur. Zaman, ancak kendi benliğinle bütünleşip bugünü yaşamaya karar verdiğinde akmaya başlar.
- **Hedef Oynanış Süresi:** 5–7 dakika (Jüri temposu için kesintisiz, sıkı kurgu).

### Görsel ve İşitsel Kontrast Tablosu

| Boyut | Kamera & Çözünürlük | Renk & Işık | Ses & Atmosfer |
| :--- | :--- | :--- | :--- |
| **3D Ofis (Şimdiki Zaman)** | 1. Şahıs (FPS), 480×270 Retro PS1 RenderTexture + URP Bloom | Başta soğuk mavi/gri floresan; kasetler bittikçe kademeli olarak sıcak/nostaljik tona ısınır. | Sürekli floresan vızıltısı, boğuk adım sesleri, başta ürkütücü fısıltılar; saat hep `01:29`. |
| **2D Kasetler (Hayaller)** | 2D Platformer (Pixel Perfect 480×270, 16×16 Tilemap) | Her kasette sıcak, canlı ve yüksek kontrastlı özel renk paleti. | VHS takma/sarma cızırtısı, dinamik ve enerjik dönem müzikleri, zaman bükülmesinde Audio Pitch kayması. |
| **UI (SMS / Diyalog / Menü)** | 1920×1080 Keskin Overlay Canvas | Yüksek okunurluklu Türkçe destekli TMP fontlar. | Telefon titreşimi/bildirim sesi, daktilo/metin sesi, DOTween tepkileri. |

---

## 2. Perde 1: Açılış ve Donmuş Rutin (3D Ofis)

### Sahne 1 — Asansör ve İlk SMS
- **StoryBeat:** `A1_Elevator`
- **Hayalet Durumu:** `Hidden`
- **Mekan / Boyut:** 3D Retro Asansör (1. Şahıs).
- **Görsel & Ses:** Loş, titrek asansör ışığı; mekanik uğultu. Karakterin elinde isimsiz, gizemli birinden gelen eski bir kaset kutusu vardır.
- **Akış & Oynanış:**
  1. Asansör çıkarken telefon titrer ve ekrana **SMS Arayüzü** (`a1_elevator_sms`, saat: `23:47`) açılır.
  2. **Yazışma Özeti:** Karakter yine mesaiye kaldığı için kız arkadaşından özür diler: *"Çiçekçiler kapanmıştır ama söz, hafta sonu sana en güzel çiçekleri ve o beğendiğin hediyeyi alacağım."*
  3. **Kız Arkadaşın Cevabı:** *"Pahalı hediyeler istemiyorum. Gözlerin parlayarak hayallerinden bahsettiğin eski seni özlüyorum."*
  4. SMS kapanır, asansör *ding* sesiyle durur ve kapılar açılır.

### Sahne 2 — Ofis Girişi ve İş Arkadaşı Diyaloğu
- **StoryBeat:** `A1_Coworker`
- **Hayalet Durumu:** `Hidden`
- **Mekan / Boyut:** 3D Ofis Koridoru / Giriş.
- **Akış & Oynanış:**
  1. Oyuncu asansörden çıkıp ofise doğru yürür. Çıkmak üzere olan iş arkadaşıyla karşılaşır (`a1_coworker`).
  2. **Diyalog Özeti:** Muhasebe işinin bunaltıcılığından, çocukluk hayallerinin yarım kalmasından ama hayat şartları yüzünden burada kalmak zorunda olduklarından bahsedilir.
  3. İş arkadaşı *"Çok geçe kalma"* deyip çıkar. Ofiste tamamen yalnız kalınır. Duvardaki dijital saat **`01:29`**'da donmuştur.

### Sahne 3 — Monoton Rutin ve İlk Ürperti
- **StoryBeat:** `A1_Chores` → `A2_C1_Ready`
- **Hayalet Durumu:** `Fear` (Korkutucu Yabancı)
- **Mekan / Boyut:** 3D Ofis Odası (Çalışma masası, PC/Excel ekranı, kasetçalar, solmuş çiçekli saksı, telefon, otomat, duvar saati: `01:29`).
- **Akış & Oynanış:**
  1. Oyuncu elindeki kaset kutusunu masasına bırakır.
  2. Bunaltıcı ofis rutinini hissettiren **3 kısa görev** (`IInteractable`) sırayla veya serbest sırayla yapılır:
     - **Otomattan içecek alma** → İç ses (`a1_chore_vending`).
     - **Masadaki evrakları mühürleme** → İç ses (`a1_chore_stamp`).
     - **Çalan ofis telefonuna bakma** → İç ses (`a1_chore_phone`).
  3. **Hayalet Teması (Korku):** Görevler sırasında floresan lamba anlık titrer, arkadan hafif adım sesleri gelir ve koridorun ucunda soluk/yarı saydam bir siluet 1 saniyeliğine görünüp kaybolur. Karakter ürker.
  4. 3 görev bitince masadaki kasetçaların yanında **1. Kaset** belirir (`a1_cassette1_appears`). Oyuncu `[E]` ile kaseti takar.
  5. **(v2, S-07)** Kasetten önce: oyuncu eve gitmek ister, ofis kapısını dener → asansör çarparak kapanır, ışıklar söner, kapının yanında **3 kırmızı kilit lambası** yanar. Her kaset bir lambayı yeşile çevirir. Ayrıntı: `docs/STORY_REVISION.md` §A.

---

## 3. Perde 2: Kasetler — Yarım Kalan Hayaller (2D ↔ 3D Döngüsü)

> **Geçiş Kuralı:** Kaset takıldığında `VhsTransition` (statik + tracking çizgisi + tape sesi + Audio Pitch düşüşü) oynar. `Office_3D` kapatılmaz, askıya alınır (3D floresan/ortam sesleri susturulur) ve ilgili `Cassette_N` sahnesi Additive yüklenir.
>
> **2D Hayalet Kuralı:** Hayalet 2D parkur sırasında **ASLA ipucu vermez veya bulmacayı kolaylaştırmaz.** Sadece oyuncu parkuru kendi emeğiyle bitirdiğinde, `CassetteGoal` anında Collectible ödülün yanında belirip sessizce başıyla onay verir ve kaybolur.

### Sahne 4 — Kaset 1: Basketbol (*"Son Saniye"*) ve 3D Dönüş
- **StoryBeat:** `A2_C1_Playing` → `A2_C1_Return` → `A2_C2_Ready`
- **Hayalet Durumu:** Kaset içinde onay → Ofise dönüşte `Silent` (Korku sesleri kesilir).
- **2D Atmosfer:** Turuncu gün batımı, eski okul spor salonu / sokak basketbolu sahası.
- **Bulmacalı Parkur Mekaniği (Zamanı Dondurma — `[F]`):**
  - Oyuncu elindeki basketbol topunu havaya veya duvara fırlatır (`Sol Tık / J`).
  - `[F]` tuşuyla **topun zamanını havada dondurur**. Donan top `Ground2D` katmanına geçip fiziksel bir platforma dönüşür.
  - Oyuncu kendi dondurduğu topun üstüne zıplayarak yüksek tribün/engelleri aşar, zamanı çözüp topu tekrar alır ve parkurun tepesinden son saniyede (`00:01`) basketi atar.
- **Collectible 1 (Ödül):** **Saha Kenarından Kurutulmuş Çiçek & Bileklik.**
- **3D Ofise Dönüş (`A2_C1_Return`):**
  - VHS geri sarma efektiyle soğuk ofise keskin dönüş. Karakterin elinde basketbol topu değil, buruşturulmuş bir fatura vardır; çöp kutusuna atar (`a2_c1_return`).
  - **Ofisteki Değişim (`BeatVisibility`):** Masadaki solmuş çiçek hafifçe canlanmıştır; toplanan çiçek & bileklik masaya yerleşmiştir. Korku sesleri artık yoktur. Masada **2. Kaset** belirir.

### Sahne 5 — Kaset 2: Resim / Sanat (*"Yarım Kalan Tuval"*) ve 3D Dönüş
- **StoryBeat:** `A2_C2_Playing` → `A2_C2_Return` → `A2_C3_Ready`
- **Hayalet Durumu:** Ofise dönüşte `Support` (Sessiz Destekçi).
- **2D Atmosfer:** Dev bir eskiz defteri ve canlı boya lekelerinden oluşan rengârenk dünya.
- **Bulmacalı Parkur Mekaniği (Çevreyi Geri Sarma / `Ctrl+Z` — `[R]` Basılı Tut):**
  - Sahnedeki "ıslak boya" köprüleri ve platformlar üstüne basıldığında 1 saniye içinde akıp erir; bazı yollar ise silinmiştir.
  - Oyuncu kendi konumu sabit kalırken `[R]` tuşuna basılı tutarak **etraftaki boya platformlarının zamanını geri sarar** (Audio Pitch düşer).
  - Eriyen köprüleri geri getirip veya sırayla dondurup/sararak parkurun sonundaki boş şövaleye ulaşır ve tabloyu tamamlar.
- **Collectible 2 (Ödül):** **Kendi Çizdiği Suluboya Çiçek Portresi.**
- **3D Ofise Dönüş (`A2_C2_Return`):**
  - 2D'deki renk patlamasından aniden monitördeki gri, ruhsuz **Excel muhasebe tablosuna** sert geçiş.
  - **Ofisteki Değişim:** Suluboya portre monitörün kenarına yaslanmıştır.
  - **2. SMS (`a2_c2_return_sms`, saat: `01:29`):** Telefon titrer. Kız arkadaştan mesaj gelir: *"Hâlâ ofiste misin? Saat çok geç oldu."* Karakter duvara bakar; saat hâlâ **`01:29`**'dadır.
  - **Hayalet Desteği:** Ofisteki sıcak masa lambası kendiliğinden yanar (oda hafifçe ısınır) ve **3. Kaset** ortaya çıkar.

### Sahne 6 — Kaset 3: Arkeoloji (*"Kayıp Harabe"*) ve 3D Dönüş
- **StoryBeat:** `A2_C3_Playing` → `A2_C3_Return` → `A3_Confrontation`
- **Hayalet Durumu:** `Support` → `Waiting`.
- **2D Atmosfer:** Meşale ışıklı antik tapınak, sarmaşıklar, gizemli taş mekanizmalar.
- **Bulmacalı Parkur Mekaniği (Çağ Değiştirme — `[Q]`):**
  - Oyuncu `[Q]` tuşuyla haritanın zamanını **Antik Dönem (Sağlam)** ve **Günümüz (Yıkık)** arasında anlık değiştirir (oyuncu hedef çağın duvarıyla çakışıyorsa geçiş reddedilir).
  - Geçilmez antik duvarları Günümüz'de yıkık enkaz halindeyken aşar; kopuk köprüleri Antik Dönem'de sağlamken geçer; taş blokları geçmişte itip bugünde gizli geçitleri açar.
  - Tapınağın kalbindeki antik hazineye ulaşır.
- **Collectible 3 (Ödül):** **Kehribar (Amber) İçinde Fosilleşmiş Çiçek Kolye** (zaman geçse de solmayan hediye).
- **3D Ofise Dönüş (`A2_C3_Return`):**
  - Karakter iç sesle mırıldanır (`a2_c3_return`): *"Antik kalıntı aramak isterken bu klasörlerin altında kendim fosilleştim."*
  - **Ofisteki Değişim:** Kehribar kolye kasetçaların yanında parlar. Ofis ışıkları (`BeatLightPreset`) artık tamamen sıcak ve nostaljiktir, ancak duvar saati hâlâ **`01:29`**'da donuktur.

---

## 4. Perde 3: Yüzleşme, Birleşme ve İstifa (Final)

> **v2:** 3D Final Chapter önerisi (patron yüzleşmesi, akan saat, sokakta kavuşma) `docs/STORY_REVISION.md` §B'de. Pazar 12:00 kararına kadar aşağıdaki plan geçerli.

### Sahne 7 — Kapıdaki Yüzleşme (3D Oynanış)
- **StoryBeat:** `A3_Confrontation` → `A3_Ending`
- **Hayalet Durumu:** `Waiting`
- **Mekan / Boyut:** 3D Ofis.
- **Akış & Oynanış:**
  1. Hayalet artık kaçmaz ve gölgelerde saklanmaz; başından beri kilitli sandığımız **ofis kapısının önünde** sakince bizi beklemektedir.
  2. Oyuncu yürüyüp yaklaştığında (Cinemachine odaklanır) hayaletin yüzünün **kendi yüzü** olduğunu fark eder—hayallerini ertelediği için bu ofiste sıkışıp kalmış buruk diğer yarısıdır.
  3. Kısa son iç ses (`a3_door`) oynar ve oyuncu `[E]` ile etkileşime girdiği an final sinematiği (`final_cinematic.mp4`) başlar.

### Sahne 8 — Final Sinematiği (4 Karelik Motion Comic MP4 + Seslendirme)
- **StoryBeat:** `A3_Ending`
- **Format:** 1920×1080, 30 fps, H.264 MP4 (`VideoPlayer` — Camera Near Plane).
- **Kare Kare Akış:**
  1. **Kare 1 — Birleşme:** Loş ofiste muhasebeci karakterimiz ve karşısındaki solgun/neon hayalet birbirine elini uzatır. Dokundukları an hayalet sıcak, parlak bir ışığa dönüşüp karakterin göğsüne akar. İkiye bölünmüş benlik artık **hedeflerinin peşinde, kararlı bir bütün** olmuştur.
  2. **Kare 2 — İstifa ve Hediyeler:** Karakter masasına döner. Yaka kartını ve istifa notunu soğuk Excel ekranının önüne bırakır. Masada biriken **3 Collectible hediyeyi** (kurutulmuş çiçek & bileklik, suluboya tablo, kehribar kolye) özenle alır.
  3. **Kare 3 — Zamanın Akması:** Ofis kapısını açıp dışarı adım atar. Kamera duvardaki saate yaklaşır: **`01:29` → `01:30`** olur. Floresan vızıltısı tamamen kesilir, yerini sıcak bir gece rüzgarı ve huzurlu bir müzik alır.
  4. **Kare 4 — Son SMS ve Kavuşma:** Ekrana telefon düşer. Karakter son mesajını gönderir:
     > *"Mesai bitti. İstifa ettim. Sana mağazadan değil, benden bir şeyler getirdim. Aşağıdayım."*
     Uzakta, sokak lambasının altında bekleyen kız arkadaşın siluetine doğru yürürken ekran kararır, jenerik (Credits) akar ve Ana Menü'ye dönülür.

---

## 5. Teknik ve Üretim Özet Tablosu

| Bölüm | Sarp (3D Ofis & Mimari) | Bilge (2D Kasetler, UI & Ses) | Faruk (Sanat, Metin & Video) |
| :--- | :--- | :--- | :--- |
| **Perde 1** | Asansör + 3D ofis FPS kontrolü, 3 görev (`ChoreInteractable`), hayalet korku tetikleyicileri | SMS arayüzü (`SmsView`), Diyalog kutusu (`DialogueView`), korku SFX bağlantıları | `ENV_Office` 3D yerleşim, `speakers.json` + `act1.json` |
| **Perde 2** | Kasetçalar etkileşimi, `BeatVisibility` ile 3 hediyenin masada açılması, `BeatLightPreset` ısınması | `Player2DController`, 3 zaman yeteneği (Freeze, Rewind, EraShift), `VhsTransition`, 2. SMS | 3 kaset 16×16 tilemap/çizimler, 3 Collectible objesi, `act2.json`, müzik/SFX |
| **Perde 3** | Kapıdaki hayalet etkileşimi, `FinalVideoController` (`VideoPlayer`) | Ana Menü, Pause UI, `AudioManager` miksajı | `act3.json`, 4 karelik `final_cinematic.mp4` + seslendirme |