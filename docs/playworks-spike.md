# Unity Playworks deneme export'u — 2026-09-13

| Varsayım | Sonuç | Not |
|---|---|---|
| asmdef assembly'leri derlendi (`TowerPop.Logic`, `TowerPop.Runtime`) | pending — requires Editor GUI (user) | derleme logundaki ilgili satır |
| Çalışma anında Mesh + Resources Standard malzeme görünüyor | pending — requires Editor GUI (user) | küp dış yüzü mü görünüyor (sarım) |
| Sprite.Create + 9-slice Image | pending — requires Editor GUI (user) | |
| Yerleşik LegacyRuntime font ile Text | pending — requires Editor GUI (user) | |
| Develop build boyutu | pending — requires Editor GUI (user) | KB, dosya adı |

## Kararlar
- asmdef başarısızsa: Task 17 Step 1 yedek yolu (export öncesi `TowerPop.Logic.asmdef` ve `TowerPop.Runtime.asmdef` geçici olarak `~` uzantılı klasöre taşınır).
- Font başarısızsa: Task 14'te `Hud` için `Font` asset'i gerekir; kullanıcıya lisanslı font sorulur.
