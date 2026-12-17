# Cuma iş emirleri — S-02 (Sarp) ve B-02 (Bilge)

Ön koşul: S-01 / B-01 merge edildi, `git pull origin main` yapıldı, yeni dal açıldı (`sarp/s02-render`, `bilge/b02-dialogue`).
Aşağıdaki kod bloklarını **olduğu gibi** Antigravity'ye yapıştırın.

---

## S-02 (Sarp)
```
# İŞ EMRİ S-02 — Retro Ekran + Beat'e Bağlı Ofis + Ofis Askıya Alma
Önce CLAUDE.md ve ARCHITECTURE.md'yi oku (özellikle §5.2, §5.3, §6.1 OfficeSceneRoot notu, §10 UI kuralı).
Modül: Jam.Office3D. YALNIZCA şu klasörlere yaz:
  Assets/_Project/Scripts/Office3D/Rendering/ ve Assets/_Project/Scripts/Office3D/Director/
Core'a dokunma. .unity/.prefab/.asset/.mat düzenleme.

## Yazılacaklar
1. Rendering/RetroScreen.cs
   - Inspector: Camera sourceCamera, RawImage target, Vector2Int resolution=(480,270), int depthBits=24.
   - Awake: RenderTexture oluştur (filterMode=Point, antiAliasing=1, useMipMap=false), sourceCamera.targetTexture'a ve target.texture'a ata.
   - OnDestroy: RT'yi Release + Destroy.
   - RawImage'ın canvas'ı Screen Space-Overlay, Sort Order 0 olmalı (Inspector Kurulumu'nda yaz).
   - Public: RenderTexture Texture {get;}.
2. Director/BeatVisibility.cs
   - Inspector: TimelineStateSO timeline, StoryBeatEventSO beatChanged, StoryBeat showFrom, bool useHideFrom, StoryBeat hideFrom,
     GameObject[] targets (boşsa kendi child'ları değil, uyarı ver), float fadeScale=0 (0 = anında, >0 = DOScale ile pop).
   - Görünürlük kuralı: beat >= showFrom && (!useHideFrom || beat < hideFrom).
   - OnEnable: abone ol + timeline.CurrentBeat'i ANINDA uygula (tween yok). OnDisable: abonelikten çık.
   - Değişimde sadece durum DEĞİŞTİYSE uygula; fadeScale>0 ise açılırken Vector3.zero'dan orijinal ölçeğe DOScale(.SetLink).
   - DİKKAT: Bileşen targets dizisindeki objeleri kapatır, KENDİ objesini değil (kendini kapatırsa event dinleyemez).
3. Director/BeatLightPreset.cs
   - [Serializable] struct LightState { StoryBeat fromBeat; Color color; float intensity; float volumeWeight; }
   - Inspector: TimelineStateSO timeline, StoryBeatEventSO beatChanged, Light[] lights,
     UnityEngine.Rendering.Volume warmVolume, LightState[] states (fromBeat'e göre sıralı), float duration=1.5f.
   - Aktif state = fromBeat <= beat olan EN BÜYÜK fromBeat.
   - OnEnable: anında uygula. Değişimde DOTween ile renk/şiddet/volume.weight geçişi (DOTween.To ile weight).
4. Director/OfficeSceneRoot.cs
   - Inspector: BoolEventSO officeActiveChanged, GameObject officeRoot, Behaviour[] disableWhileSuspended
     (FPS controller, PlayerInteractor, Camera, AudioListener, RetroScreen canvas), Canvas retroCanvas.
   - Suspend: disableWhileSuspended hepsini enabled=false, retroCanvas.enabled=false,
     officeRoot.GetComponentsInChildren<AudioSource>(true) her seferinde YENİDEN tara, her birinin mevcut mute değerini
     Dictionary<AudioSource,bool>'a kaydet ve mute=true yap.
   - Resume: hepsini geri aç, kaydedilen mute değerlerini geri yükle (yok edilmiş kaynakları atla), sözlüğü temizle.
   - Pause() KULLANMA. Aynı durumu iki kez uygulama (idempotent).
5. Director/Debug/BeatDebugHud.cs (#if UNITY_EDITOR || DEVELOPMENT_BUILD)
   - F1 ile aç/kapa (InputActionReference toggleAction). OnGUI ile sol üstte CurrentBeat ve GhostStage.
   - Editor'da: PageUp ile bir sonraki tanımlı StoryBeat'e timeline.DebugForceBeat.

## Kabul kriterleri
- Sandbox_Sarp: oyun 480×270 pikselli görünüyor, Overlay UI (test Text) keskin.
- TimelineState.EditorStartBeat değiştirildiğinde BeatVisibility objeleri doğru açılıp kapanıyor.
- PageUp ile beat ilerletince ışık soğuktan sıcağa yumuşak geçiyor.
- EVT_OfficeActiveChanged Inspector'dan false yayınlanınca ofisten hiç ses gelmiyor ve ekran kararıyor; true ile her şey eski hâline dönüyor.
- Find*, singleton, Input.GetKey, başka modül referansı YOK.

## Çıktı: CLAUDE.md §4 formatı.
```

---

## B-02 (Bilge)
```
# İŞ EMRİ B-02 — Diyalog + SMS + Etkileşim Yazısı
Önce CLAUDE.md ve ARCHITECTURE.md'yi oku (özellikle §5.2, §5.3 InputLockSO, §5.5 DTO'lar, §6.3, §8 JSON şeması, §10 UI kuralı).
Modül: Jam.Shell. YALNIZCA şu klasörlere yaz:
  Assets/_Project/Scripts/Shell/Dialogue/ ve Assets/_Project/Scripts/Shell/UI/
Core'a dokunma. .unity/.prefab/.asset/.json düzenleme.

## Yazılacaklar
1. Dialogue/DialogueRepository.cs (MonoBehaviour değil, düz sealed class)
   - Ctor(DialogueDatabaseSO db): her TextAsset'i JsonUtility.FromJson<DialogueFile> ile oku.
     Dictionary<string,ConversationData> ve Dictionary<string,SpeakerData> doldur.
   - Bozuk JSON → LogError(dosya adı) ve o dosyayı atla. Tekrarlanan id → LogWarning, ilki kalır.
   - API: bool TryGetConversation(string id, out ConversationData c); SpeakerData GetSpeaker(string id) (yoksa id'yi isim yapan yedek);
     static Color ParseColor(string hex, Color fallback).
2. Dialogue/IConversationView.cs
   - interface: string Type {get;}  // ConversationTypes.Dialogue veya Sms
     IEnumerator Play(ConversationData c, DialogueRepository repo);  // bitince döner
     void HideImmediate();
3. Dialogue/DialogueService.cs
   - Inspector: DialogueDatabaseSO database, StringEventSO dialogueRequested, StringEventSO dialogueFinished,
     InputLockSO inputLock, MonoBehaviour[] views (IConversationView uygulayanlar; Awake'te cast et, uygulamayanı LogError),
     AudioCueEventSO playSfx (opsiyonel).
   - Awake: repository'yi kur.
   - İstek gelince: bir konuşma oynuyorsa Queue<string>'e ekle. Değilse coroutine:
     inputLock.Acquire(this) → türe uygun view.Play → inputLock.Release(this) → dialogueFinished.Raise(id) → kuyruktan sıradaki.
   - Bilinmeyen id veya uygun view yok → LogError ve ANINDA dialogueFinished.Raise(id) (akış kilitlenmesin).
   - OnDisable: oynuyorsa durdur, view.HideImmediate, inputLock.Release(this).
4. UI/DialogueView.cs : MonoBehaviour, IConversationView (Type = "dialogue")
   - Inspector: CanvasGroup group, TMP_Text speakerName, TMP_Text body, GameObject continueIcon,
     InputActionReference advanceAction, float charsPerSecond=45, AudioCueSO typeBlip (opsiyonel), AudioCueEventSO playSfx.
   - Her satır: delay bekle → isim + renk → body.text = text, maxVisibleCharacters 0'dan DOTween ile artır.
     Advance basılırsa yazım bitmemişse anında tamamla, bitmişse sonraki satır. continueIcon yazım bitince yanıp söner (DOFade loop, OnDisable'da kill).
   - Açılış/kapanış group.DOFade 0.2 sn. Yazarken her 2 karakterde bir typeBlip (varsa).
   - advanceAction OnEnable'da Enable edilir (InputLock kilitliyken de çalışmalı: kilit oyuncuyu durdurur, diyaloğu değil).
5. UI/SmsView.cs : MonoBehaviour, IConversationView (Type = "sms")
   - Inspector: CanvasGroup group, RectTransform phonePanel, TMP_Text contactName, TMP_Text clockText,
     RectTransform bubbleContainer (VerticalLayoutGroup), GameObject incomingBubblePrefab, GameObject outgoingBubblePrefab
     (prefab'ta TMP_Text child), GameObject typingIndicator, InputActionReference advanceAction,
     AudioCueSO notifySound, AudioCueEventSO playSfx, float autoAdvanceAfter=0 (0 = tuş bekle).
   - Açılış: telefon aşağıdan DOAnchorPosY ile kayar. contact/clock yazılır, eski baloncuklar temizlenir.
   - Her satır: delay>0 ise typingIndicator görünür ve delay kadar bekler; balon (speaker=="player" → outgoing sağda, değilse incoming solda)
     DOScale(0→1, .15) ile eklenir, karşı taraftan gelen mesajda notifySound. Satırdan sonra Advance bekle.
   - Son satırdan sonra Advance → telefon aşağı kayar.
6. UI/InteractPromptView.cs
   - Inspector: StringEventSO promptChanged, TMP_Text label, CanvasGroup group.
   - "" → fade out; değilse metni yaz ve fade in (0.12 sn). Aynı metinde tekrar tween başlatma.

## Kabul kriterleri
- Test_UI sahnesinde (Canvas: Screen Space-Overlay, Scaler 1920×1080 Match 0.5, Sort Order 100):
  Faruk'un act1.json'u (yoksa kendin geçici bir test.json yaz ama commit'leme) ile
  "a1_elevator_sms" SMS ekranında, "a1_coworker" alt bantta oynuyor.
- Türkçe karakterler (ğ ş ı İ) kare değil düzgün görünüyor.
- Space/E: yazım sürerken tamamlıyor, bitince sonraki satır.
- Konuşma sırasında InputLock kilitli, bitince açık; Finished event'i doğru id ile bir kez geliyor.
- Peş peşe iki istek gelince ikisi sırayla oynuyor. Bilinmeyen id akışı kilitlemiyor.
- Find*, singleton, Input.GetKey, Office3D/Cassettes2D referansı YOK. Metin .cs içinde YOK.

## Çıktı: CLAUDE.md §4 formatı.
Inspector Kurulumu'nda Test_UI canvas hiyerarşisini de ver (DialogueRoot, SmsRoot, PromptRoot ve prefab'lar).
Controls_2D_UI'da UI/Advance action'ının (Space, E, Mouse0) olması gerektiğini hatırlat.
```

---

## Commit
İş bitince (proje kök klasöründe):
```powershell
git add .
git commit -m "S-02: retro ekran ve beat'e bagli ofis"
git push -u origin sarp/s02-render
```
Bilge kendi dal adıyla aynısını yapar. PR'ları Sarp merge eder.
