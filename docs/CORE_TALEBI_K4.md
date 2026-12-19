# CORE DEĞİŞİKLİK TALEBİ — Kaset 4 (GardenEscape / "Eski Ben")

Onay: Sarp. Core kilitli olduğu için kod yazılmadı; yalnızca öneri.

## Sorun
`StoryBeats.Ready(id) = 30 + 10*id` formülü id=4 için `70` verir. Bu değer `A3_Confrontation = 70` ile çakışır
(Playing=71, Return=72 de boş değil: A3_Ending=80 sonrası ama sıra bozulur).

## Öneri
1. `CassetteId`: `Ghost = 4` ekle ("Eski Ben" son kaseti).
2. `StoryBeat`: şu sıraya geç (sayılar yalnızca bu enum'da değişir, hâlâ sıralı):
   `A2_C4_Ready = 70, A2_C4_Playing = 71, A2_C4_Return = 72, A3_Confrontation = 80, A3_Ending = 90`
   Formül `30 + 10*id` id=4 için 70'i verdiğinden `Ready/Playing/Return` değişmez.
3. `StoryBeats.GhostStageOf`: `A2_C4_Return` ve sonrası için `Support` kalır (değişiklik gerekmez; `>= A2_C2_Return` zaten kapsar).
4. `StoryBeats.CompletedCassettes`: `>= Return(Ghost)` için 4 döndür.
5. Sahne adı: `Cassette_4` (`SceneNames` değil, `CassetteDefinitionSO.SceneName`).

## Core dışı etkiler (sahipleri bilgilendirilecek)
- `OfficeDirector` (Sarp): `Return(n)` sonrası `n == 3` ise `A3_Confrontation` yerine `Ready(4)`; `n == 4` ise `A3_Confrontation`.
- `SceneFlowController` (Bilge): değişiklik gerekmez (CassetteDefinitionSO'dan yükler).
- `SetupScenes/JamSetupPaths.BuildScenes`: `Cassette_4` eklenir.
- Ofiste 4. kaset için `CassetteInteractable` + `CAS_Ghost.asset` (Inspector).
- Hikâye metnindeki "etiketsiz son kaset" masada A2_C3_Return'dan sonra belirir.
