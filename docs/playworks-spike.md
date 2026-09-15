# Unity Playworks deneme export'u — 2026-09-13

| Varsayım | Sonuç | Not |
|---|---|---|
| asmdef assembly'leri derlendi (`TowerPop.Logic`, `TowerPop.Runtime`) | pending — requires Editor GUI (user) | derleme logundaki ilgili satır |
| Çalışma anında Mesh + Resources Standard malzeme görünüyor | pending — requires Editor GUI (user) | küp dış yüzü mü görünüyor (sarım) |
| Sprite.Create + 9-slice Image | pending — requires Editor GUI (user) | |
| Yerleşik LegacyRuntime font ile Text | pending — requires Editor GUI (user) | |
| Develop build boyutu | pending — requires Editor GUI (user) | KB, dosya adı |

## Kararlar
- asmdef başarısızsa: Task 17 Step 1 yedek yolu — export öncesi `powershell -File tools/export-mode.ps1 on`: `TowerPop.Logic.asmdef`, `TowerPop.Runtime.asmdef`, `TowerPop.Editor.asmdef` ve `Tests` klasörü **yerinde `~` son ekiyle yeniden adlandırılır** (meta dosyaları da `X.asmdef.meta~` / `Tests.meta~` olur, böylece Unity sahipsiz meta görmez). Export sonrası `off` adları birebir geri verir.
- Font başarısızsa: Task 14'te `Hud` için `Font` asset'i gerekir; kullanıcıya lisanslı font sorulur.

## Son export — Tower Pop

| Ölçüm | Değer |
|---|---|
| Smoke: renderer / üçgen / malzeme | 106 / 18688 / 28 |
| Develop build çalışıyor (tutorial, swap, dönme, zafer, yenilgi+tekrar, CTA) | pending — requires Editor GUI (user) |
| Gerçek zamanlı gölge export'ta | pending — requires Editor GUI (user) |
| Ağ | pending — requires Editor GUI (user) |
| Playable dosya boyutu | pending — requires Editor GUI (user) — bütçe ≤ 5000 KB |
| asmdef yedek yolu kullanıldı mı | pending — requires Editor GUI (user) |

### Export ayarları (kullanıcı, Playworks penceresi)

| Ayar | Değer | Neden |
|---|---|---|
| `Assets/TowerPop/Resources/Textures/symbols_n.png` için doku override'ı | Kullanıcı Playworks penceresinden ayarladı: `assets.rules.texture.overrides[]` içinde bu doku için max genişlik **1024**, format `png32` | Sembol normal map atlası 1024×128. `luna.json` varsayılanı (`maxWidth/maxHeight 512`, `quantSize`) atlası 512×64'e küçültüp quantize eder, kabartmalar bozulur. `name` anahtarının proje dokuları için biçimi belgelenmemişti (dosyadaki tek örnek yerleşik `Resources/unity_builtin_extra/Default-Particle`); kullanıcı pencereden ekleyerek çözdü. |
| `enableRealtimeShadows` | Kullanıcı Playworks penceresinden **true** yaptı | Spec aydınlatması "yönlü ışık + yumuşak gölge"; varsayılan `false` açılmadan export'ta gölge çıkmıyordu. |

### Export denemesi 1 — Build ID `77b99c23-ada2-4810-9bc9-c400c65c6106`

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| **LP3016** | Build'i durdurdu | MSBuild: `.NETFramework,Version=v4.7` referans derlemeleri yok. Playworks 7.2.0 derleyici projesi `Scripts.csproj`'u her build'de `pipeline/templates/LunaCompiler/Scripts/Scripts.csproj.template`'ten üretiyor ve şablon `v4.7` hedefliyor; makinede 4.6.2, 4.7.1, 4.7.2, 4.8 var, 4.7 yok (winget'te 4.7 Developer Pack da yok). | Ortak SDK'da (`stackrunner-unity/playworks/7.2.0`, bu reponun dışında) `Scripts.csproj.template`, `Diagnostics.csproj.template` ve üretilmiş `Scripts.csproj` içinde `v4.7` → `v4.7.2` (4.7'nin API üst kümesi). Yedekler aynı klasörde `*.bak`. Geri almak için `.bak` dosyalarını geri kopyala. Depo Stack export'unu da aynı şekilde etkiler. |
| **LP1001** | Uyarı | Sahnede sis ve/veya lightmap verisi var; shader stripping gerekli varyantları atabilir. | `TpSetup.SetShaderStripping`: Graphics → Lightmap Modes ve Fog Modes = Custom, bütün modlar dahil (`GraphicsSettings.asset`). |
| LP3007 | Öneri | Özel analitik olayı (custom event) kullanılmıyor. | Şimdilik yok — portföy demosu; istenirse tutorial/zafer/yenilgi/CTA olayları eklenebilir. |
| LP3011 | Öneri | `LunaPlaygroundFields` kullanılmıyor. | Şimdilik yok — istenirse yükselme hızı, tur süresi gibi ayarlar Playground'dan değiştirilebilir hâle getirilebilir. |

### Export denemesi 2

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| Core functionality (578) | Build'i durdurdu | `The type or namespace name 'NUnit' could not be found` ve `Test`/`SetUp`/`TearDown` öznitelikleri (CS0246). Playworks, `unity.scripts.excludes` listesinde olmayan her klasörü derliyor; `TowerPop.Tests.asmdef`'in yalnızca-Editor platform ayarını dikkate almıyor. Derlenen kaynaklar: `Logic`, `Runtime/*` ve `Tests/EditMode` — `Editor` klasörü zaten hariç. | `luna.json` → `unity.scripts.excludes` listesine `**/TowerPop/Tests/` eklendi. Oyun asmdef'leri (`TowerPop.Logic`, `TowerPop.Runtime`) Playworks'te derleniyor; `export-mode.ps1` yedek yoluna gerek yok. |

### Export denemesi 3

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| Core functionality | Build'i durdurdu | `'Light' does not contain a definition for 'type'` — Playworks UnityEngine API'sinde `Light.type` yok (`WorldBuilder` directional ışığı koddan kuruyordu). | Directional `Key` ışığı artık `Main.unity`'ye kaydediliyor (`TpScene`); `WorldBuilder` sahne kökündeki `Key`'i kullanıyor, yoksa (testler, editör çekimi) kendisi oluşturuyor ve tür atamasını `#if !UNITY_LUNA` ile Playworks derlemesinin dışında tutuyor. Işık ayarları `WorldBuilder.ConfigureKey`'de. |
| Core functionality (2) | Build'i durdurdu | `The non-generic method 'Resources.GetBuiltinResource(Type, string)' cannot be used with type arguments` — `Hud` ve `SpikeProbe` generic `GetBuiltinResource<Font>` kullanıyordu. | `(Font)Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf")`. Yerleşik fontun Playworks'te görünüp görünmediği hâlâ export'ta doğrulanacak. |

### Export denemesi 4

Build hatasız bitti ama önizleme simsiyah kaldı. Tarayıcı konsolu: `Uncaught SyntaxError: missing ) after argument list`.

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| Çalışma anı (JS sözdizimi) | Oyun hiç başlamıyor | `node --check` ile `LunaTemp/stage4/develop/engine/unity/bin/UnityScriptsCompiler.js` tarandı: Develop build'in izleme kodu `TRACE( "TowerPop.Logic.Cell#IsEmpty"#get", this )` ve `TRACE( "TowerPop.TowerInput#Interacting"#get", this )` üretmiş. Bozulan yalnızca adı `I` ile başlayan property getter'ları. Aynı harfle başlayan metotlar (`Init`, `Index`, `IsStillValid`) ve diğer getter'lar sorunsuz. | `Cell.IsEmpty` → `IsEmpty()`, `TowerInput.Interacting` → `IsInteracting()` metoda çevrildi. `PlayworksNamingTests.NoPropertyNameStartsWithI` bu kuralı `TowerPop.Logic` ve `TowerPop.Runtime` için koruyor. |

### Export denemesi 5

Denemesi 4'ün düzeltmesiyle JS sözdizimi hatası gitti, build dört aşamayı da bitirdi. Önizleme yine siyah: konsolda 1300 hata var.

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| `materials/base missing in exported Resources` | Oyun başlamıyor | Playworks, `Resources` klasöründeki dosyalardan yalnızca sahnede kullanılanları pakete koyuyor. `Mats`/`TowerView` malzemeleri runtime'da `Resources.Load` ile yüklüyor → `null` → `new Material(null)` (`null.handle`) → `GameRoot.Boot` yarıda kalıyor, sonra her karede `null.Tick`. | `luna.json` → `unity.assets.includes` listesine `Materials/Base.mat`, `BaseEmissive.mat`, `Block.mat` ve `Textures/symbols_n.png` eklendi. Editör kapalıyken düzenlendi: açıkken Playworks penceresi dosyayı yeniden yazıyor. |
| `Changing Shadow Type in runtime is not supported by Luna.` | Hata logu | `WorldBuilder.ConfigureKey` ışığın `shadows` alanını runtime'da ayarlıyordu. | Bu atama `#if !UNITY_LUNA` içinde. Export'ta `Main.unity`'deki `Key` ışığı zaten Soft. |

### Export denemesi 6

Malzemeler pakete girdi. Önizleme hâlâ siyah: konsolda 2482 hata var.

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| `The method "Resources.GetBuiltinResource(Type, String)" is not implemented` | Oyun başlamıyor | Playworks derleyicisi bu metodu kabul ediyor ama runtime'da uygulanmamış. `Hud` constructor'ı ilk satırda patlıyor → `hud` null → her karede `null.SetTimer`. | Yerleşik font yerine `Assets/TowerPop/Resources/Fonts/Fredoka-Bold.ttf` (SIL OFL 1.1, lisans `Fredoka-OFL.txt`). Google Fonts'ta yalnızca değişken sürüm (`wght` 300–700, varsayılan 300) var; `fontTools.varLib.instancer` ile `wght=700 wdth=100` statik kopya üretildi. `Hud` ve `SpikeProbe` `Resources.Load<Font>("Fonts/Fredoka-Bold")` kullanıyor; dosya `luna.json` → `unity.assets.includes` listesinde. Font zaten kalın olduğu için `fontStyle` Normal. `HudFontTests` fontun yüklendiğini ve HUD yazılarının onu kullandığını doğruluyor. |

### Export denemesi 7

Script hataları gitti; oyun kodu çalışıyor. Önizleme yine siyah: render her karede çöküyor.

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| `Cannot read properties of undefined (reading 'getVariant')` — `getShaderVariant / collectShadows / render` | Hiçbir kare çizilmiyor | Motor, ekran-uzayı gölge pass'ını `Hidden/Internal-ScreenSpaceShadows` içindeki `ShadowmapFilter` etiketinden seçiyor (`HardShadow` ya da `PCF_SOFT`). Mod = min(kalite ayarı, ışığın modu). Export edilen shader'ın iki pass'ı da `HardShadow` etiketli, `PCF_SOFT` yok. Soft ışıkta pass `undefined` → çökme. Kalite seviyesi 5 (`shadows: 2`) sorun değil; belirleyici olan ışık. | Key ışığı her yerde `LightShadows.Hard` (`WorldBuilder.ConfigureKey`); `Main.unity` `TpScene.Create` ile yeniden üretildi. `KeyLightTests` Hard bekliyor. Yumuşak gölge Playworks'te yok. |

### Export denemesi 8

Oyun ilk kez açıldı: konsol temiz, performans "Good". İki sorun var: blok renkleri yanlış, gölge sert.

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| Blok renkleri (hepsi aynı renk) | Oynanış bozuk | Playworks motorunda `setPropertyBlock(e,t){ … this.model._materialPropertyBlocks[t]=e.handle … }`: değerler kopyalanmıyor, `MaterialPropertyBlock` referansı saklanıyor. `BlockView` tek bir `static` blok kullanıyordu → bütün bloklar son ayarlanan rengi gösteriyor. Unity kopyaladığı için editörde görünmüyordu. | `BlockView.props` blok başına instance alanı. `BlockViewPropsTests.EachBlockHasOwnPropertyBlock` paylaşımı yakalıyor. |
| Yumuşak gölge (deneme) | Görsel | Unity'nin `Internal-ScreenSpaceShadows`'unda 4 SubShader var: `HardShadow`, `HardShadow_FORCE_INV_PROJECTION_IN_PS`, `PCF_SOFT` ve `PCF_SOFT_FORCE_INV_PROJECTION_IN_PS`; son ikisi `#pragma target 3.0` istiyor. Stage1 export'unda yalnızca 2 pass var, ikisi de `HardShadow`. Motorun `PCF_SOFT` dalı var. Hipotez: exporter target 3.0 SubShader'larını atıyor (doğrulanmadı). | `Assets/TowerPop/Shaders/TpScreenSpaceShadows.shader`: aynı isimli kopya; yumuşak SubShader target 3.0 istemiyor (PCF3x3), `ShadowmapFilter` etiketi hem SubShader hem Pass seviyesinde. `TpSetup.SetScreenSpaceShadowShader` Graphics → Screen Space Shadows'a atıyor. Işık şimdilik Hard: önce export'ta `PCF_SOFT` pass'ının çıktığı görülecek, sonra Soft'a geçilecek. |

### Export denemesi 9

Blok renkleri düzeldi (kullanıcı export'ta doğruladı). Gölge denemesinin sonucu:

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| Gölge shader'ı: yalnızca ilk SubShader | Görsel | `TpScreenSpaceShadows` export'a girdi: bundle -1, id 580. Yerleşik `Hidden/Internal-ScreenSpaceShadows` bundle -2'den çıktı: aynı isim yeterli, Graphics Settings ataması gerekmedi. Ama iki pass birebir aynı: etiket `HardShadow`, programlar 15/16–18. Stage1'de `PCF_SOFT` metni yok. Exporter yalnızca ilk SubShader'ı okuyup kopyalıyor, pass seviyesindeki etiketleri de dikkate almıyor. Yerleşik sürümde iki `HardShadow` görünmesinin sebebi de bu. | `PCF_SOFT` SubShader'ı ilk sıraya alındı; export'ta yalnızca yumuşak pass olacak. Key ışığı yeniden Soft (Hard ışık Playworks'te pass bulamaz). `HardShadow` SubShader'ı editör için ikinci sırada. |

### Export denemesi 10

Bu build'de sahne yeniden üretilmemişti: ışık hâlâ Hard, export edilen gölge shader'ı eski sırada (`HardShadow`/`HardShadow`). Gölge denemesi bu build'de test edilmedi. Tur sonunda yeni bir hata çıktı:

| Kod | Önem | Bulgu | Çözüm |
|---|---|---|---|
| `Unable to cast type UnityEngine.Transform to type UnityEngine.RectTransform` — `Hud.ShowEndCard` | End card açılmıyor | Playworks'te `transform.Find(...)` düz bir `Transform` döndürüyor ve `(RectTransform)` cast'i patlıyor. `go.transform` (`typeof(RectTransform)` ile oluşturulan GameObject) gerçek RectTransform döndürdüğü için diğer cast'ler çalışıyor. Retry ekranında da aynı desen vardı. | `Hud` retry/CTA butonlarını ve RectTransform'larını, end card panelini ve alt başlığını kurulumda alanlara yazıyor; `transform.Find` kalmadı. `PlayworksTransformFindTests` Runtime kodunda `transform.Find(` desenini yasaklıyor (RED: `Hud.cs` içinde 6 satır). |

`Main.unity` batchmode'da yeniden üretildi: Key ışığı Soft (`m_Type: 2`). Sonraki build hem end card düzeltmesini hem `PCF_SOFT` ilk sıradaki gölge shader'ını test edecek.

### Export denemesi 11 — yumuşak gölge denemesi kapatıldı

`PCF_SOFT` ilk sırada ve ışık Soft iken render yine `getShaderVariant / collectShadows` içinde çöktü.

| Kanıt | Değer |
|---|---|
| Export edilen etiketler (bundle -1, id 580) | `HardShadow`, `HardShadow`: shader'daki `PCF_SOFT` etiketi yok sayıldı |
| Stage1 `580.json` içinde `PCF_SOFT` | yok |
| Stage1 programında `_ShadowMapTexture_TexelSize` (yalnızca PCF kodu kullanır) | 0 geçiş; `unity_WorldToShadow` 88 geçiş: program sert toplayıcı |
| Stage1 dosya boyutu | 51380 → 51382 bayt: SubShader sırasını değiştirmek programı değiştirmedi |

Sonuç: exporter, ekran-uzayı gölge toplayıcısını SubShader sırasından ve etiketlerden bağımsız olarak sert modda derliyor. Aynı isimli shader yerleşik olanın yerine geçse bile bu yoldan yumuşak gölge çıkmıyor. Deneme `git revert` ile geri alındı: Key ışığı Hard, özel shader silindi. Yumuşaklık gerekirse sert gölgenin üstüne blob gölge dokusu gibi Playworks'ten bağımsız bir yol denenmeli.

### Export denemesi 12: Shadowmask Mode

[Playworks Realtime Shadows dokümanı](https://docs.lunalabs.io/docs/playable/getting-started/supported-features/plugin-rts/) Hard ve Soft gölgenin desteklendiğini söylüyor ve Quality ayarları için şunları istiyor: Shadowmask Mode = Shadowmask, Shadows = Hard and Soft, Projection = Stable Fit. Dokümandan tek sapmamız High/Very High/Ultra seviyelerindeki Distance Shadowmask'tı. `TpSetup.SetShadowmaskMode` bütün seviyeleri Shadowmask yaptı; ışık Hard kaldı.

| Kanıt | Değer |
|---|---|
| Export edilen etiketler (bundle -2, yerleşik shader) | `HardShadow`, `HardShadow` |
| Stage1 `8.json` | 51380 bayt (ilk export'la birebir aynı), `PCF_SOFT` yok, `_ShadowMapTexture_TexelSize` 0 |

Sonuç: Shadowmask Mode exporter'ın gölge toplayıcısını değiştirmiyor. Dokümana uygun kurulumda bile bu projede export'a yalnızca sert toplayıcı giriyor. Ayar dokümana uygun olduğu için yerinde bırakıldı. Yumuşak görünüm için Playworks gölge sisteminden bağımsız bir yol (blob ya da planar gölge) gerekiyor.

### Export denemesi 13 — yumuşak gölgenin kök nedeni: Runtime Analysis varyant stripping'i

Önceki "exporter yalnızca sert toplayıcı derliyor" sonucu yanlıştı. Asıl sebep shader varyant seçimi:

| Kanıt | Değer |
|---|---|
| `SVC_Luna.asset` → `_shaderVariants` (projede toplanan) | `Internal-ScreenSpaceShadows` (`fileID: 64`) için `subShaderIndex` 0, 1, 2, 3; yumuşak (2, 3) dahil |
| `SVC_Luna.asset` → `_usedByLunaBuild` (export'a giden) | `fileID: 64` için yalnızca `subShaderIndex: 0` (HardShadow), `SHADOWS_SINGLE_CASCADE` + `SHADOWS_SPLIT_SPHERES`, platform 5 ve 9. Export'taki iki özdeş `HardShadow` pass'ı buradan geliyor |
| `luna.json` | `optimiseShaderVariantsExport: true` |
| [Playworks: Optimising Shaders](https://docs.lunalabs.io/docs/playable/optimise-your-builds/optimising-assets/optimising-shaders/) | "The next build exports only those variants captured by Runtime Analysis." |
| [Playworks: Runtime Analysis](https://docs.lunalabs.io/docs/playable/optimise-your-builds/runtime-analysis/) | Runtime Analysis develop build tarayıcıda test edilince çalışır. Shaders sekmesinde "Disable Shader Stripping" kutusu var |
| Exporter DLL | `AddVariantToUsedByLuna`, `AddVariantToIncludes`, `ShaderVariantsTracingData`, `_includedShaderVariants` |

Döngü: ışık Hard → tarayıcıda yalnızca SubShader 0 kullanılıyor ve kaydediliyor → sonraki build'de yumuşak varyant yok → Soft ışık çöküyor → yumuşak varyant hiçbir zaman kaydedilemiyor. Özel shader denemesi de aynı yüzden sonuç vermedi (`_usedByLunaBuild`'de onun da yalnızca SubShader 0'ı var).

Çözüm: Key ışığı yeniden Soft (`WorldBuilder.ConfigureKey`, `KeyLightTests`). Playworks penceresinde Runtime Analysis → Shaders → **Disable Shader Stripping** açılacak; böylece `_shaderVariants`'taki bütün varyantlar pakete girer. Soft build tarayıcıda oynandıktan sonra yumuşak varyant `_usedByLunaBuild`'e kaydedilir; stripping boyut için yeniden açılabilir.

İlk denemede pencerede işaretlenen kutu kaydedilmedi: build sonrası `luna.json` → `disableRuntimeAnalysisForShaders` hâlâ `false`, `_includedShaderVariants` boş ve export yine yalnızca `HardShadow` (Soft ışıkta siyah ekran). Exporter DLL'de bu kutuya karşılık gelen tek ad `disableRuntimeAnalysisForShaders`. Ayarlar editör kapalıyken doğrudan dosyalara yazıldı:

- `luna.json` → `disableRuntimeAnalysisForShaders: true`.
- `SVC_Luna.asset` → `_includedShaderVariants`: `_usedByLunaBuild`'deki `fileID: 64` / `subShaderIndex: 0` kayıtlarının birebir kopyası, `subShaderIndex: 2` (`PCF_SOFT`) olarak; platform 5 ve 9, `SHADOWS_SINGLE_CASCADE` + `SHADOWS_SPLIT_SPHERES`.

### Export denemesi 14: URP'ye geçiş

Proje URP 17.0.4'e geçti (`UrpSetup`): ana ışık gölgesi ve yumuşak gölge (High) açık, Renderer Feature yok, malzemeler URP/Lit, renk `_BaseColor`. Umbra Soft Shadows kullanılmıyor: Playworks URP çizimini kendi JS motorunda yapıyor ve `script1.js` içinde `rendererFeatures` / `ScriptableRenderPass` / `RenderGraph` / `_MAIN_LIGHT_SHADOWS_SCREEN` hiç geçmiyor. `**/UmbraSoftShadows/` Playworks derlemesinden hariç.

İlk URP build'i açıldı ve renkler doğru, ama hiç gölge yok.

| Kanıt | Değer |
|---|---|
| Motorun gölge koşulu | `device.webgl2 && urpAsset.SupportsMainLightShadows && enableRealtimeShadows && quality.shadows > 0`; anahtar kelimeler için ek olarak `ShadowCascadeCount != 0` |
| `graphicsConstraint: 24` | WebGL2 bağlamı önce deneniyor; sebep WebGL1 değil |
| `luna.json` kod Runtime Analysis listesi | 13 URP girişi `excluded: true`: `Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset`, `ScriptableRendererData`, `UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset`, `ShadowQuality`, `ShadowResolution`, `ShadowCascadesOption`, `universalRenderPipelineAsset#get` ve diğerleri |
| Motor varsayılanları (asset yüklenmezse) | `SupportsMainLightShadows=false`, `SupportsSoftShadows=false`, `ShadowCascadeCount=0` |

Sebep: liste Built-in döneminde kaydedildi. URP sınıfları o zaman hiç kullanılmadığı için stripping'e takıldılar; yüklenemedikleri için de hiçbir zaman "kullanıldı" diye kaydedilemiyorlar. Çözüm: bu girişler `excluded: false` yapıldı; doğrulama build'i için `disableRuntimeAnalysisForCode` ve `disableRuntimeAnalysisForShaders` `true`. Playworks penceresinin bu bayrakları build sonrası geri yazdığı görüldü; build öncesi kontrol edilmeli.

### Export denemesi 15: runtime'da oluşturulan nesneler gölge vermiyor (layerMask)

URP sınıfları stripping'den çıkarıldıktan sonra da gölge yoktu. Önizlemede motor canlı incelendi (`pc.Application.getApplication()`):

| Kanıt | Değer |
|---|---|
| `urpAsset` | `SupportsMainLightShadows`, `SupportsSoftShadows` true, `ShadowCascadeCount` 1, `SoftShadowQualityValue` 3 |
| Renderer | `isUrp` true, `webgl2` true, `settings.shadowsEnabled` true |
| Işık | Directional, `shadowsMode` 2, `castShadows` true, `cullingMask` -1 |
| `renderShadowMap` / `shadowRenderer.render` | her karede çağrılıyor (169 mesh örneği), sonuç üretiyor |
| URP/Lit varyantları | ForwardLit'te `_MAIN_LIGHT_SHADOWS`, `_SHADOWS_SOFT` dahil 70 varyant; ShadowCaster pass'ı var |
| Mesh örnekleri | 169 örnekten 167'sinde `layerMask: 0`; yalnızca sahnedeki `Playworks_Shader_Keep1/2`'de 1 |

Sebep: Playworks motorunda düğüm `_cullingLayer=0, layerMask=0` ile oluşuyor. `layerMask` yalnızca `set cullingLayer(e){ this.layerMask = 1<<e }` ile doluyor. Sahneden yüklenen nesnelerde deserializer bu setter'ı çağırıyor, `new GameObject` ile runtime'da oluşturulanlarda çağrılmıyor. Gölge vereni seçen kod `(_shaderDefs & CAST_SHADOWS) && (light.cullingMask & layerMask) != 0` koşuluna bakıyor; `-1 & 0 = 0` olduğu için bütün oyun nesneleri gölge haritasının dışında kalıyordu. Gölge haritası çiziliyor ama boş kalıyor, hata da çıkmıyor.

Canlı doğrulama: önizlemede `layerMask` değeri 0 olan 712 düğüme `cullingLayer` yeniden atandı. `layerMask` 0 olan mesh kalmadı ve gölgeler ekranda göründü. Playworks'te `GameObject.layer` setter'ı koşulsuz (`this.lNa$.cullingLayer = t`); yani C#'ta `gameObject.layer = 0` atamak yetiyor.

Sonraki adım: editörü açıp aynı ayarlarla Develop build'i yeniden al; yukarıdaki "Son export" tablosunu sonuçlarla doldur.

### Play mode kontrol listesi (kullanıcı)

- [ ] Üst hap `LEVEL 3 · 0:45 · bar` ekranın üstünde; banner `SWIPE TO MATCH!` altta.
- [ ] El işareti ön sütunda (0,3)→(0,2) yukarı kaydırmayı gösteriyor; hamle zincir 2 + `COMBO x2` + konfeti üretiyor.
- [ ] Bloğa kaydırma swap yapıyor; kule dışında sürükleme döndürüyor ve bırakınca sütuna oturuyor.
- [ ] Hamle yapmayınca 3 sn sonra kule gerekirse dönüp ipucu gösteriyor.
- [ ] Beklemede kule yükseliyor, robot endişeli → panik, lamba sallanıyor; tavanda çöküş + robot yatağa uçuyor + `TRY AGAIN`.
- [ ] 45 sn dayanınca kule sandığa gömülüyor, kapak kapanıyor, robot zıplıyor, end card `ROBOT RESCUED!`.
