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

## Son export — Tower Pop

| Ölçüm | Değer |
|---|---|
| Smoke: renderer / üçgen / malzeme | 106 / 18688 / 28 |
| Develop build çalışıyor (tutorial, swap, dönme, zafer, yenilgi+tekrar, CTA) | pending — requires Editor GUI (user) |
| Gerçek zamanlı gölge export'ta | pending — requires Editor GUI (user) |
| Ağ | pending — requires Editor GUI (user) |
| Playable dosya boyutu | pending — requires Editor GUI (user) — bütçe ≤ 5000 KB |
| asmdef yedek yolu kullanıldı mı | pending — requires Editor GUI (user) |

### Play mode kontrol listesi (kullanıcı)

- [ ] Üst hap `LEVEL 3 · 0:45 · bar` ekranın üstünde; banner `SWIPE TO MATCH!` altta.
- [ ] El işareti ön sütunda (0,3)→(0,2) yukarı kaydırmayı gösteriyor; hamle zincir 2 + `COMBO x2` + konfeti üretiyor.
- [ ] Bloğa kaydırma swap yapıyor; kule dışında sürükleme döndürüyor ve bırakınca sütuna oturuyor.
- [ ] Hamle yapmayınca 3 sn sonra kule gerekirse dönüp ipucu gösteriyor.
- [ ] Beklemede kule yükseliyor, robot endişeli → panik, lamba sallanıyor; tavanda çöküş + robot yatağa uçuyor + `TRY AGAIN`.
- [ ] 45 sn dayanınca kule sandığa gömülüyor, kapak kapanıyor, robot zıplıyor, end card `ROBOT RESCUED!`.
