# CREDITS — Kaynakça

> **Kural (CLAUDE.md §8):** Projeye giren her harici varlığın (model, sprite, tile, font, ses, müzik, kod paketi) satırı burada olmadan o varlık commit'lenmez.
> Lisans önceliği **CC0 > CC-BY (atıfla)**. NC, ND, "kişisel kullanım", lisansı belirsiz, başka oyundan alınmış ve Unity Asset Store varlıkları **yasak**.
> Lisans dosyası varlıkla birlikte `Assets/ThirdParty/<PaketAdı>/` altında durur.
>
> Bu dosya oyundaki jenerik ekranını da besler: değiştirdikten sonra **Jam > Setup > 8 - Jenerik Metnini Üret** çalıştır.
> `## ` başlıkları jenerikte bölüm olur. Tablolarda "Projede nerede" ve "Eklenme tarihi" sütunları jeneriğe girmez.

## Ekip

| Rol | Kişi |
|---|---|
| Mimari, 3D Ofis, Kaset 3 | Sarp Yüksel |
| 2D Kasetler, UI, Ses | Bilge |
| Sanat, Metin, Video | Faruk |

## Yazılım ve Kod Paketleri

| Varlık | Yazar | Kaynak URL | Lisans | Projede nerede | Eklenme tarihi |
|---|---|---|---|---|---|
| Unity 6 (6000.6.12f1) | Unity Technologies | https://unity.com | Unity Editor Software Terms | Oyun motoru | 2026-12-17 |
| Universal Render Pipeline 17.6.0 | Unity Technologies | https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.6 | Unity Companion License | `Packages/manifest.json`, `Settings/Rendering/` | 2026-12-17 |
| Input System 1.20.2 | Unity Technologies | https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20 | Unity Companion License | `Packages/manifest.json`, `Settings/Input/` | 2026-12-17 |
| Cinemachine 6.6.0 | Unity Technologies | https://docs.unity3d.com/Packages/com.unity.cinemachine@6.6 | Unity Companion License | `Packages/manifest.json` | 2026-12-17 |
| uGUI 2.6.0 + TextMeshPro | Unity Technologies | https://docs.unity3d.com/Packages/com.unity.ugui@2.6 | Unity Companion License | `Packages/manifest.json`, `Assets/TextMesh Pro/` | 2026-12-18 |
| 2D Sprite + 2D Tilemap | Unity Technologies | https://docs.unity3d.com/Manual/2d-features.html | Unity Companion License | `Packages/manifest.json` | 2026-12-18 |
| DOTween (ücretsiz sürüm) | Daniele Giardini — Demigiant | https://dotween.demigiant.com | DOTween License (ücretsiz, ticari kullanım serbest; değiştirilmiş sürüm dağıtılamaz) | `Assets/Plugins/Demigiant/DOTween/` (lisans: `readme.txt` + sitedeki metin) | 2026-12-17 |
| Liberation Sans (TMP varsayılan fontu) | Red Hat, Inc. | https://github.com/liberationfonts/liberation-fonts | SIL Open Font License 1.1 | `Assets/TextMesh Pro/Fonts/` (lisans: `LiberationSans - OFL.txt`) | 2026-12-18 |
| Unity .gitignore şablonu | GitHub | https://github.com/github/gitignore | CC0 1.0 | `.gitignore` | 2026-12-17 |

## Sanat, Ses ve Fontlar

| Varlık | Yazar | Kaynak URL | Lisans | Projede nerede | Eklenme tarihi |
|---|---|---|---|---|---|
| Furniture Kit (3D, FBX) | Kenney | https://kenney.nl/assets/furniture-kit | CC0 1.0 | `Assets/ThirdParty/Kenney_FurnitureKit/` (lisans: `License.txt`) | 2026-12-18 |
| 1-Bit Platformer Pack (16×16 tile, yer tutucu) | Kenney | https://kenney.nl/assets/1-bit-platformer-pack | CC0 1.0 | `Assets/ThirdParty/Kenney_1BitPlatformer/` (lisans: `License.txt`) | 2026-12-18 |
| Interface Sounds | Kenney | https://kenney.nl/assets/interface-sounds | CC0 1.0 | `Assets/ThirdParty/Kenney_InterfaceSounds/` (lisans: `License.txt`) | 2026-12-18 |
| Impact Sounds | Kenney | https://kenney.nl/assets/impact-sounds | CC0 1.0 | `Assets/ThirdParty/Kenney_ImpactSounds/` (lisans: `License.txt`) | 2026-12-18 |
| Hayalet uğultusu (AMB_GhostDrone, ffmpeg ile sentezlendi) | Bilge (ekip, kendi üretimi) | - | Ekibin kendi işi | `Assets/_Project/Audio/Ambience/AMB_GhostDrone.wav` (oda kilitlenince çalar) | 2026-12-20 |
| Kaset 1 oyuncu animasyonları (durma 2, yürüme 8, zıplama 14 kare) ve basketbol topu | Ekip (Bilge'nin paylaştığı çizimler) | - | Ekibin kendi işi | `Assets/_Project/Art/Cassettes2D/C1_Basketball/` (Jam > Kaset 1 > Karakter Animasyonlarini Kur) | 2026-12-20 |
| VT323 (font) | Peter Hull | https://fonts.google.com/specimen/VT323 | SIL Open Font License 1.1 | `Assets/ThirdParty/GoogleFonts_VT323/` (lisans: `OFL.txt`) | 2026-12-18 |
| Pixelify Sans (font) | Stefie Justprince | https://fonts.google.com/specimen/Pixelify+Sans | SIL Open Font License 1.1 | `Assets/ThirdParty/GoogleFonts_PixelifySans/` (lisans: `OFL.txt`) | 2026-12-18 |
| Carpet016 (doku, ofis halısı) | ambientCG (Lennart Demes) | https://ambientcg.com/view?id=Carpet016 | CC0 1.0 | `Assets/ThirdParty/AmbientCG_OfficeTextures/T_Carpet016.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| PaintedPlaster017 (doku, duvar) | ambientCG (Lennart Demes) | https://ambientcg.com/view?id=PaintedPlaster017 | CC0 1.0 | `Assets/ThirdParty/AmbientCG_OfficeTextures/T_PaintedPlaster017.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| OfficeCeiling001 (doku, tavan karosu) | ambientCG (Lennart Demes) | https://ambientcg.com/view?id=OfficeCeiling001 | CC0 1.0 | `Assets/ThirdParty/AmbientCG_OfficeTextures/T_OfficeCeiling001.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| Wood049 (doku, masa ahşabı) | ambientCG (Lennart Demes) | https://ambientcg.com/view?id=Wood049 | CC0 1.0 | `Assets/ThirdParty/AmbientCG_OfficeTextures/T_Wood049.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| Tiles101 (doku, asansör önü fayans) | ambientCG (Lennart Demes) | https://ambientcg.com/view?id=Tiles101 | CC0 1.0 | `Assets/ThirdParty/AmbientCG_OfficeTextures/T_Tiles101.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| MetalPlates006 (doku, asansör paneli) | ambientCG (Lennart Demes) | https://ambientcg.com/view?id=MetalPlates006 | CC0 1.0 | `Assets/ThirdParty/AmbientCG_OfficeTextures/T_MetalPlates006.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| metal_plate (doku, otomat/metal) | Rob Tuytel / Poly Haven | https://polyhaven.com/a/metal_plate | CC0 1.0 | `Assets/ThirdParty/PolyHaven_OfficeTextures/T_MetalPlate.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| marble_01 (doku, asansör önü mermer) | Rob Tuytel / Poly Haven | https://polyhaven.com/a/marble_01 | CC0 1.0 | `Assets/ThirdParty/PolyHaven_OfficeTextures/T_Marble01.png` (lisans: `LICENSE.txt`) | 2026-12-18 |
| Office Props Pack (3D, OBJ) | crazyshroomz (Sketchfab) | https://sketchfab.com/3d-models/office-props-pack-260ff7a37a674505903708a0dc513e7e | CC BY 4.0 (atıf zorunlu) | `Assets/ThirdParty/Sketchfab_OfficePropsPack/` — `Office_3D` ofis eşyaları ve dekor (lisans: `LICENSE.txt`) | 2026-12-18 |
| Man in Suit (Low Poly) (3D, FBX) | ikillchris (Sketchfab) | https://sketchfab.com/3d-models/man-in-suit-low-poly-789d9f3519a346cf88b19a28e65ed76a | CC BY 4.0 (atıf zorunlu) | `Assets/ThirdParty/Sketchfab_ManInSuit/` — `Office_3D` FPS oyuncu gövde modeli (lisans: `LICENSE.txt`) | 2026-12-18 |
| Japanese Otaku City (3D, şehir) | ZENRIN CO., LTD. (Unity Asset Store) | https://assetstore.unity.com/packages/3d/environments/urban/japanese-otaku-city-20359 | Unity Asset Store Standart EULA (ücretsiz). **Kural istisnası, Sarp onayı bekliyor; repoya girmez, herkes kendi hesabından içe aktarır.** | `Assets/ZRNAssets/` — `Office_3D` pencere dışındaki gece şehri (`Prefabs/Environment/ENV_City.prefab`, PS1 kopya malzemeleri `ENV_City_Materials`) | 2026-12-19 |
| Game Ready Office Asset Pack (3D, FBX + 2 doku) | Oxygen (oxygen3d, itch.io) | https://oxygen3d.itch.io/game-ready-office-pack | CC0 1.0 (itch.io "Asset license" alanı) | `Assets/ThirdParty/Oxygen_OfficePack/` — `Office_3D` duvar/zemin detayları, tüplü monitör, masa telefonu, mühür, sandalye, masa, yazıcı, su sebili, kamera vb. (lisans: `LICENSE.txt`) | 2026-12-20 |
| Big Oak Tree FREE (3D, ağaç) | ALP8310 / Objective Environment (Unity Asset Store) | https://assetstore.unity.com/packages/3d/vegetation/trees/big-oak-tree-free-273449 | Unity Asset Store Standart EULA (ücretsiz). **Kural istisnası, Sarp onayı bekliyor; repoya girmez, herkes kendi hesabından içe aktarır.** | `Assets/ALP_Assets/Big Oak Tree FREE/` — `Cassette_4` bahçe çevresindeki meşe ormanı (URP kopya malzemeleri `Prefabs/Cassettes2D/C4/Generated`) | 2026-12-19 |

## Yapay Zekâ Araçları

| Varlık | Yazar | Kaynak URL | Lisans | Projede nerede | Eklenme tarihi |
|---|---|---|---|---|---|
| Claude (Claude Code) | Anthropic | https://claude.com/claude-code | Anthropic kullanım koşulları | Kod, Editor kurulum menüleri, belgeler ve iş emirleri yazımında yardımcı | 2026-12-17 |
| Antigravity | Google | https://antigravity.google | Google kullanım koşulları | Bilge'nin kodlama iş emirlerinde yardımcı | 2026-12-17 |
