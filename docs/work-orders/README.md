# İş emirleri dizini

Her dosya **tek başına** Antigravity'ye yapıştırılabilir. Bir kişi aynı anda tek iş emri yürütür.
Akış: dal aç → iş emri → Inspector kurulumu → test → commit/push → PR → Sarp merge eder → herkes `git pull origin main`.

| Kod | Kim | Gün | Başlık | Ön koşul | Nerede |
|---|---|---|---|---|---|
| B-01 | Bilge | Cu | Player2DController | core-v1 | `FAZ0_GOREV_DAGILIMI.md` |
| B-02 | Bilge | Cu | Diyalog + SMS + Prompt | core-v1 | `IS_EMIRLERI_CUMA.md` |
| B-03 | Bilge | Ct sabah | Boot + SceneFlow + VHS + Audio + OSD | B-02 | [B-03.md](B-03.md) |
| B-04 | Bilge | Ct öğle | Ortak dünya sistemleri + K1 top/dondurma | B-01 | [B-04.md](B-04.md) |
| B-05 | Bilge | Ct akşam | K1 rakipler + pota + şut saati + sahne | B-04 | [B-05.md](B-05.md) |
| B-06 | Bilge | Pz sabah | K2 geri sarma + boya dünyası | B-04 | [B-06.md](B-06.md) |
| B-07 | Bilge | Pz akşam | Ana menü + Pause + ses ayarı + jenerik | B-03 | [B-07.md](B-07.md) |
| S-05a | Sarp (Antigravity) | Cu–Ct | K3 çekirdek: çağ sistemi + blok/plaka + oda iskeleti (B-04'ten bağımsız) | — | [S-05.md](S-05.md) |
| S-05c | Sarp (Antigravity) | Ct | K3 genişletme v2: kazma + 4 gizli fosil + fosil çubuğu + muhafızlar + safari haritası (4 oda) | S-05a | [S-05c.md](S-05c.md) |
| S-05b | Sarp (Antigravity) | Ct–Pz | K3 entegrasyon: gerçek oyuncu, Room/Checkpoint/Respawner, CassetteGoal, kasetten çıkış | **B-04 + B-01 merge** | [S-05b.md](S-05b.md) |
| S-07 | Sarp (Claude) | Ct | Açılış kilitlenmesi: kapıyı dene → asansör çarpar, ışıklar söner, 3 kırmızı kilit lambası; her kaset bir lambayı yeşile çevirir (`Jam > Setup > 17`) | S-04 | [../STORY_REVISION.md](../STORY_REVISION.md) §A |
| S-08 | Sarp (Claude) | Pz | 3D Final Chapter "Gerçek Gece": akan saat, patron yüzleşmesi, merdiven, sokakta kavuşma | **Core onayı + Pazar 12:00 kararı** | [../STORY_REVISION.md](../STORY_REVISION.md) §B |

Sarp'ın işleri (S-00…S-06) bu oturumda Claude Code ile yürütülür; plan: [../TESLIM_PLANI.md](../TESLIM_PLANI.md).
**K3 (Arkeoloji) Sarp'ındır (S-05)**; Bilge'nin B-04 ortak API'sine (TimeAbilityBase, Room, PlayerRespawner, CassetteGoal) dayanır.

**Antigravity'de yeni event asset'i gerekirse:** kod yazma, Sarp'a söyle (`Jam > Setup > 3` menüsüne eklenir).
