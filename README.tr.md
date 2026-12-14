# Tower Pop

[English](README.md)

Portföy playable'ı: oyuncak sandığından yükselen silindir kulede 3D match-3.
Blokları halka ya da sütun boyunca eşleştir, kuleyi sandığa geri it, robotu
tavan lambasından 45 saniye uzak tut.

- Tasarım: `docs/superpowers/specs/2026-09-13-tower-pop-design.md`
- Uygulama planı: `docs/superpowers/plans/2026-09-13-tower-pop.md`
- Playworks bulguları ve ölçümler: `docs/playworks-spike.md`

## Gereksinimler

Unity **6000.0.83f1** (Playworks 7.2.0 en fazla 6000.0'ı destekler), Unity CLI
(`unity`), Playworks SDK `../stackrunner-unity/playworks/7.2.0` (manifest'te
`file:` yoluyla bağlı).

## Komutlar

Hepsi bu klasörden ve **Editor kapalıyken**:

| İş | Komut |
|---|---|
| Proje ayarları | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSetup.Configure -logFile TowerPop/Logs/setup.log` |
| Sembol atlası + Block.mat | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpArt.Generate -logFile TowerPop/Logs/art.log` |
| Ana sahne | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpScene.Create -logFile TowerPop/Logs/scene.log` |
| Testler | `unity test TowerPop --mode EditMode --output TowerPop/Logs/tests.xml` |
| Duman testi | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSmoke.Run -logFile TowerPop/Logs/smoke.log` |
| Kompozisyon çekimi | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpCapture.CaptureWorld -logFile TowerPop/Logs/capture.log` |
| asmdef'siz export modu | `powershell -File tools/export-mode.ps1 on` / `off` |

## Mimari

| Katman | Nerede | Not |
|---|---|---|
| Oyun mantığı | `Assets/TowerPop/Logic` | Unity'siz C#: `Board` (8×14 ızgara, satır 0 tepede, **alttan dolum**), `Feeder`, `Rise`, `AdRules`, `AdFlow`, `TutorialBoard` |
| Görünüm | `Runtime/Tower` | `TowerView` mantığın olay listesini fazlar halinde oynatır, tahtayı okumaz |
| Girdi | `Runtime/Tower/TowerInput` | blokta başlayan kaydırma = swap, kule dışında = döndür |
| Dünya ve rig'ler | `Runtime/Art` | prosedürel placeholder'lar, `ModelSlot` |
| Efekt | `Runtime/Fx` | ParticleSystem yok: mesh havuzu |
| HUD | `Runtime/UI` | uGUI, çalışma anında üretilen sprite'lar |
| Oturum | `Runtime/Game/GameRoot` | tek zaman kaynağı, reklam akışı, Playworks çağrıları |

Sahnede yalnızca `GameRoot` var; her şey çalışma anında koddan kurulur.

## Placeholder modeli gerçek modelle değiştirmek

Her model bir `ModelSlot` kökünün `content` çocuğu altında. Gerçek modeli
`content` altına koy, eskisini sil; **aşağıdaki düğüm adları korunursa oyun
kodu değişmez**:

| Slot | Köken | Zorunlu düğümler |
|---|---|---|
| `robot` | ayak tabanı, yüz −Z, yükseklik ≈ 0.83 m | `body`, `head`, `visor`, `eye_l`, `eye_r`, `antenna`, `arm_l`, `arm_r` (omuz pivotu), `foot_l`, `foot_r` |
| `chest` | zemin merkezi, iç yarı genişlik ≥ 1.4 m, ağız y = 1.0 | `lid` (arka menteşe pivotu; açık x = 110°) |
| `lamp` | tavan bağlantısı, ampul altı y = 7.35 | `shade` (sallanma pivotu), `bulb` |
| `shelf`, `bed`, `teddy`, `toy_car`, `block_stack`, `window` | zemin/duvar | — |

Kama bloklar (`WedgeMesh`) değiştirilmez: tam 45° ve yarıçap oyun mantığının parçası.
