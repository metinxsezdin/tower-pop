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
| `Assets/TowerPop/Resources/Textures/symbols_n.png` için doku override'ı | Textures ayarlarında bu doku için override ekle: max genişlik **1024**, max yükseklik ≥ **128**, compression **none** (varsayılan `quantSize` değil), format `png32` | Sembol normal map atlası 1024×128. `luna.json` varsayılanı (`maxWidth/maxHeight 512`, `quantSize`) atlası 512×64'e küçültüp quantize eder, kabartmalar bozulur. `luna.json` içinde `assets.rules.texture.overrides[]` dizisi var ama `name` anahtarının proje dokuları için biçimi belgelenmemiş (dosyadaki tek örnek yerleşik `Resources/unity_builtin_extra/Default-Particle`); tahminle elle yazılmadı, override pencereden eklenmeli. |
| `enableRealtimeShadows` | **true** (Playworks penceresinde gerçek zamanlı gölgeleri aç) | Spec aydınlatması "yönlü ışık + yumuşak gölge"; `luna.json`'da şu an `false`, açılmazsa export'ta gölge çıkmaz. |

### Play mode kontrol listesi (kullanıcı)

- [ ] Üst hap `LEVEL 3 · 0:45 · bar` ekranın üstünde; banner `SWIPE TO MATCH!` altta.
- [ ] El işareti ön sütunda (0,3)→(0,2) yukarı kaydırmayı gösteriyor; hamle zincir 2 + `COMBO x2` + konfeti üretiyor.
- [ ] Bloğa kaydırma swap yapıyor; kule dışında sürükleme döndürüyor ve bırakınca sütuna oturuyor.
- [ ] Hamle yapmayınca 3 sn sonra kule gerekirse dönüp ipucu gösteriyor.
- [ ] Beklemede kule yükseliyor, robot endişeli → panik, lamba sallanıyor; tavanda çöküş + robot yatağa uçuyor + `TRY AGAIN`.
- [ ] 45 sn dayanınca kule sandığa gömülüyor, kapak kapanıyor, robot zıplıyor, end card `ROBOT RESCUED!`.
