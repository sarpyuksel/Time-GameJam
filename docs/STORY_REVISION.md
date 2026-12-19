# STORY_REVISION.md — Büyük Hikâye Revizyonu (v2, 19 Aralık)

> Bu belge `STORYBOARD.md`'nin üstüne yazılır; çeliştiği yerde **bu belge** kazanır.
> İki parça var: **A) Açılış kilitlenmesi** (kodlandı, S-07, Sarp) ve **B) 3D Final Chapter** (tasarım, S-08, Core onayı + kapsam kararı bekliyor).

---

## A) Açılış: "Kapılar kilitlendi" (S-07 — kodlandı)

**Amaç:** Oyuncu kaset oynamayı "kendiliğinden gelen bir mini oyun" diye değil, **dışarı çıkıp kız arkadaşına kavuşmanın tek yolu** diye görsün. Kilitleyenin hayalet olduğu hemen anlaşılmasın.

### Yeni akış (`A1_Chores` içinde, beat eklemeden)
1. 3 görev biter → iç ses **`a1_ready_to_leave`** ("Tamam, bu kadar. Eve gidiyorum, söz verdim.").
2. Ofis kapısında (`GB_OfficeDoor`) **`[E] Kapıyı dene`** belirir. Oyuncu kapıya gider.
3. Kapıya basınca **kilitlenme sekansı** (`LockdownEffect`, input kilitli):
   - Arkadaki **asansör kapıları çarparak kapanır** (yüksek "slam"), kamera sarsılır.
   - Ofis ışıkları titreyip ~1 sn tamamen söner.
   - Işıklar dönünce kapının yanındaki **3 lambalı kilit paneli kırmızı** yanar.
   - İç ses **`a1_lockdown`** ("Ne oluyor? Kilitli mi? ... Asansör de mi?! Biri mi var burada?").
4. Ardından eskisi gibi `A2_C1_Ready` + **`a1_cassette1_appears`** — ama metni değişir: kaset kutusunda bir not çıkar,
   *"Kapıyı açmak istiyorsan hatırla."* Kasetçaların ekranında 1/3 yazar. → Oyuncu kasetin kapıyla ilişkili olduğunu düşünür.
5. **Her kasetten dönüşte** (dönüş sekansının son adımı) paneldeki bir lamba **yeşile döner** + "klonk" sesi (`LockUnlockEffect`).
6. Kilitliyken kapı denenirse kapı sarsılır, ilk seferde kısa iç ses **`a1_door_locked`** ("Hâlâ kilitli. Lambalar... kasetler mi?").
7. 3/3 yeşil (`A3_Confrontation`) → kapı açılmıştır ama **önünde hayalet bekler** (zaten S-04'te `GhostSpot_Door`). Böylece "kapıları kilitleyen oydu, ama beni hapsetmek için değil, kendimi hatırlatmak için" fikri yüzleşmede ortaya çıkar.

**İpucu dozajı:** Kilitlenmede hayalet GÖRÜNMEZ. Yalnız `Fear` evresindeki adım sesleri/siluet sürer; oyuncu "biri var" diye ürker, ama kimin kilitlediğini yüzleşmede öğrenir (`a3_door` metnine bir satır: *"Kapıyı ben kilitledim. Gitmeden önce kim olduğunu hatırlaman gerekiyordu."*).

### Faruk için yeni/değişen diyaloglar (`act1.json` / `act3.json`)
| ID | Tür | Not |
|---|---|---|
| `a1_ready_to_leave` | iç ses, 1–2 satır | YENİ. Eve gitme kararlılığı. |
| `a1_lockdown` | iç ses, 2–3 satır | YENİ. Panik, "biri mi var?". |
| `a1_door_locked` | iç ses, 1 satır | YENİ. Lambalar ↔ kaset bağlantısını sezdirir. |
| `a1_cassette1_appears` | iç ses | DEĞİŞTİ: kutudaki not *"Kapıyı açmak istiyorsan hatırla."* |
| `a2_c1_return` / `a2_c2_return_sms` / `a2_c3_return` | | Sonuna yarım satır: "Bir lamba daha yeşil." (isteğe bağlı) |
| `a3_door` | | DEĞİŞTİ: kilitleyenin hayalet olduğunun itirafı. |

JSON yoksa `DialogueStub` ID'yi gösterir ve geçer; akış kırılmaz.

---

## B) 3D Final Chapter — "Gerçek Gece" (S-08 — öneri, karar bekliyor)

**Ton:** Kasetler hayaldi ve basitti; final **gerçek hayat**: oyun mekaniği yok, zaman mekaniği yok, yalnız yürüme, yüzleşme, bir seçim ve **akan saat**. Tema cümlesi: *Zaman, ancak kendine dönünce akar.*

### Akış
**1. Birleşme (mevcut `A3_Confrontation`, kısaltılmış):** Kapıda hayalet; `a3_door` → hayalet ışığa dönüşüp oyuncuya akar (MP4 yerine sahne içi kısa efekt: ekran beyazlar, ışık presetleri sıcağa sabitlenir).
**Saat `01:29 → 01:30`.** Floresan vızıltısı kesilir. Telefon titrer — kız arkadaş: *"Aşağıdayım. 02:00'de son otobüs, bekleyemem."* Ekranın köşesinde **gerçek akan saat** belirir (01:30 → 02:00, gerçek zamanda ~6–7 dk; bölümün süresi).

**2. Patron (yeni beat `A3_Boss`):** Asansörün *ding* sesi — kapılar ilk kez açılır ve **patron** iner (kendisi de geç saatte rapor için dönmüş). Ofis çıkışının önünü keser. Yüzleşme **3 tur diyalog seçimi** (`DialogueView` seçenekli değil → basit çözüm: masadaki 3 hediyeden birini [E] ile alıp ona göstermek bir "cevap" sayılır):
   - Patron: *"Takım oyuncusu değilsin."* → **Kurutulmuş çiçek & bileklik** (basketbol: "Son saniyede pes etmeyen bir takımdım.")
   - Patron: *"Sanatla karın doymaz."* → **Suluboya portre** ("Doyurmadı, ama beni yaşattı.")
   - Patron: *"Geçmişe bakan geride kalır."* → **Kehribar kolye** ("Geçmişten bugünü çıkardım.")
   Her cevaptan sonra patron bir adım geri çekilir, ofis biraz daha ısınır. Sonunda oyuncu **yaka kartını masaya bırakır** ([E] "İstifa et"). Patron kenara çekilir (`a3_boss_*` diyalogları).

**3. İniş (yeni beat `A3_Descent`):** Asansör yine çalışmaz (bu sefer bilinçli: "Merdivenden ineceğim, acelem var"). **Yangın merdiveni** (3 kat, ~40 sn): her sahanlıkta bir anı sesi (top sekmesi, fırça, kazma "tink") — kasetlerin ofise sızan yankısı. Lobi: güvenlik turnikesi kilitli → yaka kartını bıraktığın için açılmaz → yan kapıdan çıkış (küçük "hayatın yeni kapısı" anı).

**4. Sokak (yeni beat `A3_Street`):** Islak asfalt, sokak lambası, uzakta kız arkadaşın silueti. Saat 01:5x. Oyuncu yürür, hediyeler [E] ile verilir (tek etkileşim). Son SMS yerine yüz yüze tek satır: *"Mağazadan değil, benden."* → `A3_Ending` → mevcut final sinematiği (kısaltılmış: yalnız Kare 3–4) ya da doğrudan jenerik.

**Saat yetişmezse:** 02:00'yi geçerse kız arkadaş gitmez — telefonla arar: *"Otobüsü kaçırdım. Ama seni bekledim."* (ceza yok; jam'de kötü son riski alınmaz, saat yalnızca tempo verir).

### Teknik kapsam (Sarp, `Office_3D` içinde — yeni sahne YOK, SceneFlow'a dokunmaz)
| Parça | Sınıflar (öneri, `Jam.Office3D`) | Not |
|---|---|---|
| Akan saat | `RunningClock` (01:30'dan başlar, `WallClockDisplay` + HUD) | `TimelineStateSO.FrozenClock` sabit kalır; yalnız final beat'lerinde akan saat. |
| Patron | `BossNpc`, `BossConfrontation` (3 soru, hediye göster), `GiftInteractable` | Patron modeli: kapsül + Faruk'tan 1 karakter (CC0/CC-BY). |
| İstifa | `ResignInteractable` (yaka kartı) | |
| Merdiven + lobi + sokak | `ENV_Final` (graybox menü 18), `AmbientEchoTrigger` | Ofis graybox'ına bitişik yeni alan; render aynı 480×270. |
| Kavuşma | `GirlfriendNpc`, `FinalHandOver` | Siluet + sokak lambası. |
| Yönetmen | `FinalDirector` (yeni beat'lerde `AdvanceTo` — **ARCHITECTURE: AdvanceTo yetkisi**) | OfficeDirector 150 satırı geçmesin diye ayrı sınıf. |

### CORE DEĞİŞİKLİK TALEBİ (Sarp onayı gerekir)
`Assets/_Project/Scripts/Core/State/StoryBeat.cs` — yeni değerler (mevcut sayılar değişmez, kayıtlar bozulmaz):
```csharp
A3_Confrontation = 70,
A3_Boss          = 72,   // YENİ: patron yüzleşmesi
A3_Descent       = 74,   // YENİ: merdiven + lobi
A3_Street        = 76,   // YENİ: sokak, kavuşma
A3_Ending        = 80,
```
`StoryBeats.GhostStageOf`: şu an yalnız `A3_Ending == Hidden`; yeni beat'ler (72–76) `>= A2_C2_Return` kuralına düşüp yanlışlıkla `Support` olur. İlk satır değişir (hayalet artık oyuncunun içinde):
```csharp
if (b > StoryBeat.A3_Confrontation) return GhostStage.Hidden;   // eskisi: if (b == StoryBeat.A3_Ending)
```
**Gerekçe:** Final akışı beat'e bağlı (idempotent dinleyiciler, debug "sonraki beat" N tuşu, `BeatLightPreset`). Beat eklemeden yapmak, durumu bir MonoBehaviour'da gizlemek demek → "tek doğruluk kaynağı" ilkesi bozulur. Etkisi: Bilge'nin `SceneFlowController`'ı `A3_Ending`'i dinliyorsa değişmez; ara beat'ler yalnız `Office_3D` içinde.
**Yetki:** `AdvanceTo`'yu çağıran 3. sınıf `FinalDirector` olur (ARCHITECTURE §5 tablosuna satır).

### Takvim ve kesme kuralı
- **Karar kapısı: Pazar 12:00.** Şu üçü main'de ve oynanır değilse S-08 iptal, plandaki S-06 (MP4 final) kalır: SceneFlow (B-03), K1, K3.
- S-08 tahmini: graybox + akan saat + patron + iniş + sokak ≈ 8–10 saat Sarp/Claude işi + Faruk'tan 1 patron, 1 kız arkadaş modeli, 3–4 ses.
- Kesme sırası (en son kesilen en önemli): merdiven anı sesleri → lobi turnikesi → hediye gösterme (tek "istifa" etkileşimine iner) → patron (yalnız telefonla arar) → **akan saat + sokak kavuşması hiç kesilmez.**
