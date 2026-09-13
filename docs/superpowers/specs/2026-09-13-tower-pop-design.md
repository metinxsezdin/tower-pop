# Tower Pop — Tasarım

Tarih: 2026-09-13 · Durum: onay bekliyor

## Özet

Portföy / vitrin amaçlı 3D match-3 playable ad. Oyuncak bloklardan yapılmış
silindir bir kule, yerdeki oyuncak sandığından **sürekli yükselir**. Oyuncu
kulenin yüzeyindeki blokları yer değiştirip halka ya da sütun boyunca eşleştirir;
her eşleşme kuleyi sandığa geri iter. Tepede duran robot tavandaki lambaya
çarpmadan 45 saniye dayanırsan kazanırsın.

Öne çıkarılan beceri: **dokunsal his / juice** (ezilip esneme, yaylanarak gömülme,
yalpalama, bıçak kesmesi, konfeti) ve **3D'nin kuralın parçası olması** (arkaya
dolanan halka eşleşmeleri).

## Hedefler ve kapsam dışı

**Hedefler**
- İlk 3 saniyede anlaşılan, 45–55 saniyelik tek oturum.
- Görsel referansla birebir kompozisyon (aşağıda).
- Unity Playworks ile tek dosya export, **≤ 5 MB**.
- Oyun mantığı saf C#, testli, deterministik.

**Kapsam dışı**
- Birden fazla seviye, meta ilerleme, ses ayarları menüsü.
- Reklam ağı başına ayrı özelleştirme (MRAID varyantları Unity Playworks'e bırakılır).
- Gerçek fizik motoru (PhysX kapalı; her şey ızgara + tween).

## Görsel referans

Onaylanan konsept görseli (dikey 9:16). Birebir korunacaklar:

- Ortada ekranın ~%60'ını kaplayan, **içi boş** silindir kule; hafif alçak 3/4 açı.
- Parlak yumuşak plastik, pahlı kenarlı **kama bloklar**; 5 renk (kırmızı, mavi,
  sarı, yeşil, mor), her renkte kabartma sembol (yıldız, kalp, daire, üçgen, kare).
- Tepede panik halinde, kolları havada küçük robot ve üstünde `!` balonu.
- Arka planda bulanık çocuk odası, sıcak pencere ışığı, pastel mavi-krem.
- Üst HUD hapı: `LEVEL 3` · `0:42` · turuncu-kırmızı bar. Alt banner:
  `SWIPE TO MATCH!`. Beyaz eldivenli tutorial eli + kavisli ok.
- Eşleşme anında `+3` yazıları, konfeti, parıltı, esneyen bloklar.

Görselden **bilinçli farklar**:

| Görselde | Tasarımda | Neden |
|---|---|---|
| Halkalar tuğla gibi şaşırtmalı, bazı bloklar çift genişlik | Hizalı sütunlar, eşit genişlik | Dikey eşleşme ve alttan dolum net okunmalı |
| Altta lav | Altta açık **oyuncak sandığı**, kule ondan çıkıyor | Lav çıkarıldı; tehlike tavan |
| Üst bar ne olduğu belirsiz | **Tavan tehlike barı** | — |
| Tavan görünmüyor | Kadrajın tepesinde sallanan **tavan lambası** | Tehlikenin kaynağı görünmeli |

## Oyun kuralları

### Kule ve ızgara

- Silindir ızgara: **8 sütun** (her blok 45°), sütunlar hizalı.
- Kule tek bir sürekli değer ile tanımlanır: **`h` = sandık ağzının üstünde kalan
  halka sayısı** (ondalıklı). Başlangıç `h = 6`.
- Satırlar **tepeden** numaralanır: satır 0 kulenin en üstü. Izgara `8 × 14`
  (en fazla 10 oynanabilir + 1 önizleme + 3 rezerv).
- **Oynanabilir satırlar:** `0 … floor(h) − 1` — tamamı ağzın üstünde olanlar.
- Satır `floor(h)` **önizleme**: kısmen çıkmış, yarı karanlık, dokunulamaz,
  eşleşmeye girmez.
- Daha alttaki satırlar **rezerv**: sandığın içinde, görünmez. Sütunlar her zaman
  doludur.
- `floor(h)` artınca önizleme satırı oynanabilir olur (`RowEmerged` olayı,
  eşleşme kontrolü tetikler). Geri itmeyle azalınca en alt oynanabilir satır
  bloklarıyla birlikte önizlemeye geri döner; hiçbir blok kaybolmaz.

### Hamle

- Blokta başlayan kaydırma → o blok kaydırma yönündeki komşuyla yer değiştirir.
  Yatay komşu halka üzerinde (8'e göre sarmal), dikey komşu sütunda.
- Hamle yalnızca eşleşme doğuruyorsa kabul edilir; yoksa iki blok yer değiştirip
  geri döner (tatlı bir "hayır" sallantısı). **İstisna:** renk bombası her
  komşuyla yer değiştirebilir.
- Kule dışında başlayan yatay sürükleme → kule döner; bırakınca en yakın sütuna
  yaylanarak oturur.

### Eşleşme ve dolum

- Aynı renkten **3+** blok: halka boyunca (arkaya sarabilir) veya sütun boyunca.
- Eşleşen bloklar silinir. **Yukarıdan hiçbir şey düşmez**: satır `r`'de silinen
  bloğun **altındaki** bloklar (`r+1 … 13`, rezerv dahil) bir satır yukarı kayar,
  satır 13'e `Feeder` yeni blok koyar.
- Kayma sonrası oluşan yeni eşleşmeler zincir (kombo) olarak çözülür; her zincir
  adımı kombo çarpanını 1 artırır.

### Yükselme ve geri itme

- Yükselme: `h` sürekli artar. Başlangıç hızı **1 halka / 4 sn**, 45 saniyede
  **1 halka / 2.5 sn**'ye doğrusal çıkar.
- Geri itme: her çözümde `h -= 0.2 × silinen blok × kombo çarpanı`
  (3'lü eşleşme 0.6 halka; ~2 sn'lik hamle aralığında başlangıç yükselmesi 0.5).
  Kule tek parça halinde, yaylanarak (overshoot) sandığa gömülür.
- `h` alt sınırı **4** (kule hiçbir zaman bundan kısalmaz — oynanabilir alan kalsın).
- **Uyarlanır zorluk:** yükselme hızı `0.6×–1.4×` arasında ölçeklenir; hedef eğri
  `h`'yi 40. saniye civarında tavanın bir halka altına getirir. Amaç: çoğu oyuncu
  son saniyelerde kıl payı kazansın.

> Sayılar başlangıç ayar değerleridir; `Rise` konfigürasyonunda durur ve
> oynanarak ayarlanır.

### Tehlike, zafer, yenilgi

- Tavan: **`h = 10`**. Tehlike barı `(h − 4) / (10 − 4)`.
- Robot en üst halkanın üstünde durur. Tehlikeye göre durum:
  sakin (< %50) · endişeli (%50–80, eğilir, terler) · panik (> %80, kolları
  havada, `!` balonu, lamba sallanır).
- Yalpa **yalnızca görsel**: genliği `h` ile artar; mantığı etkilemez.
- **Zafer:** sayaç 0:45'ten 0'a iner ve `h < 10` → sandığın kapağı kulenin
  üstüne kapanır, robot sevinçten zıplar.
- **Yenilgi:** `h ≥ 10` → robot lambaya çarpar, kule bloklar halinde saçılarak
  devrilir (tween'lerle sahte fizik), robot yatağa seker.

### Özel bloklar

| Tetik | Özel blok | Etkisi |
|---|---|---|
| Tek hatta tam 4 | **Bıçak** (eşleşmenin hamle hücresinde doğar) | Bir eşleşmeye dahil olunca **bütün halkayı** yatay keser (8 blok) |
| Tek hatta 5+ | **Renk bombası** | Herhangi bir komşuyla yer değiştirince o renkteki tüm oynanabilir blokları patlatır |

Çapraz (L/T) şekiller ayrıca ödüllendirilmez; en uzun hat belirleyicidir.

### Feeder kuralları

- Yeni blok, yerleştiği anda **hazır eşleşme oluşturmayacak** renkte seçilir.
- Her çözümden sonra oynanabilir alanda **en az bir geçerli hamle** yoksa
  oynanabilir bloklar zıplayarak karışır; karışım hazır eşleşme bırakmaz ve en
  az bir hamle garanti eder.

## Reklam akışı

| Zaman | Olay |
|---|---|
| 0–3 sn | Yükselme ve sayaç **durur**. Elle kurulmuş başlangıç tahtası; el işareti zincirleme kombo doğuran hamleyi gösterir. İlk hamleyle yükselme ve tur sayacı başlar: tur `min(45, 55 − geçen süre − 2.2)` sn (tutorial ~7.8 sn'den uzun beklerse tur kısalır; zafer outrosu yine 55 sn'ye sığar). |
| Oyun | Serbest oyun. 3 sn hamle yapılmazsa el işareti geçerli bir hamleyi tekrar gösterir. |
| Bitiş | Zafer ya da yenilgi anı (outro 2.2 sn; her zaman 55 sn sınırının içinde biter). |
| Yenilgide | **Bir** tekrar hakkı (aynı başlangıç tahtası, tutorial yok). Tekrar sayacı `min(45, 55 − geçen süre − 2.2)`; bu 15 sn'nin altındaysa tekrar verilmez, doğrudan end card. Tekrar ekranı açıkken bu süre 15 sn'nin altına düşerse de end card'a geçilir. |
| Zaferde | Doğrudan end card. |
| 55 sn (reklam başından) | Durum ne olursa olsun end card zorunlu (güvenlik ağı; normal akışta outro bu andan önce biter). O an zafer outrosundaysa ya da oyuncu yenilmeden oynuyorsa sonuç zafer sayılır. |

**End card:** Tower Pop logosu, stüdyo adı, CTA düğmesi. CTA Unity Playworks'ün
mağaza/URL açma çağrısıyla (`Luna.Unity.Playable.InstallFullGame`) bağlanır;
hedef URL Playworks tarafında ayarlanır.

## HUD (uGUI)

- Üst hap: `LEVEL 3` (sabit metin) · geri sayım · tehlike barı.
- Alt banner: tutorial sırasında `SWIPE TO MATCH!`, sonra gizlenir.
- Dünya uzayına bağlı `+N` yazıları ve kombo metni (`x2`, `x3`).
- Safe-area payı.

## Teknik mimari

### Proje

| | |
|---|---|
| Konum | `D:\Playable_Demos\untitled\TowerPop` |
| Unity | **6000.0 LTS**, **Built-in RP**, WebGL / IL2CPP, lineer renk, Gzip. 6000.6 kullanılamaz: Playworks 7.2.0 (en güncel, 27 Nisan 2026) `supported-packages.json`'da en fazla `6000.0` diyor |
| Paketler | `com.unity.ugui`, `com.unity.test-framework`, `com.unity.playworks.upp` |
| Playworks | 7.2.0; SDK **kopyalanmaz**, `file:` ile `D:\Playable_Demos\stackrunner-unity\playworks\7.2.0\scripts` yoluna bağlanır (yalnızca `scripts`'i kopyalamak eklentiyi bozuyor — bkz. DepoStack `PORT.md`) |
| C# | Unity Playworks (Bridge) sınırı: **C# 7.0**; DLL, DOTS, NavMesh, humanoid animasyon, IMGUI yok |

### Birimler

| Birim | Ne yapar | Bağımlılık |
|---|---|---|
| `Board` | 8 × 14 silindir ızgara (oynanabilir + önizleme + rezerv). `TrySwap`, `SetPlayableRows(n)`, `FindMatches` (halka mod 8, sütun), çöz → alttan dolum → zincir. Çıktı: sıralı **olay listesi** (`Swapped`, `Rejected`, `Matched`, `Shifted`, `Spawned`, `RowEmerged`, `SpecialCreated`, `SpecialFired`, `Shuffled`). | Saf C#, UnityEngine yok; tohumlu RNG |
| `Feeder` | Rezerv için renk üretir; hazır eşleşme yasağı, hamle garantisi. | `Board` okuma |
| `Rise` | `h`, hız eğrisi, geri itme, uyarlanır çarpan, tehlike oranı, zafer/yenilgi tespiti. | Saf C# |
| `TowerView` | Olayları sırayla oynatır: blok havuzu, yukarı kayma, geri itme gömülmesi, görsel yalpa, döndürme ve oturma. | `Board` olayları, tween |
| `TowerInput` | Kaydırma / döndürme ayrımı; ekrandan hücre bulma **ışın–silindir kesişimiyle** (collider yok). | Kamera, `TowerView` açısı |
| `Juice` | Squash-stretch, hitstop (40–60 ms), kamera sarsıntısı, konfeti, bıçak izi, `+N`. | `TowerView` olayları |
| `Robot` | Üç duygu durumu, hop, zafer/yenilgi animasyonu — hepsi **kodla** (parçalı model + tween). | `Rise` |
| `AdFlow` | Durum makinesi: `Tutorial → Play → Win/Lose → Retry → EndCard`; 55 sn sınırı; Playworks yaşam döngüsü (`Luna.Unity.LifeCycle`) ve CTA. | Hepsi |
| `Hud` | Yukarıdaki HUD. | `AdFlow`, `Rise` |

### Veri akışı

```
dokunma ─▶ TowerInput ─▶ Board.TrySwap ─▶ [olay listesi]
                                              │
                         ┌────────────────────┼───────────────────┐
                         ▼                    ▼                   ▼
                     TowerView              Juice            Rise.PushBack
                  (sıralı oynatır)     (olaylara tepki)   (silinen × kombo)
```

- Mantık animasyonu **beklemez**; `Board` anında kararlı duruma geçer.
- Animasyon oynarken gelen dokunma kuyruğa alınır ve olay listesi bitince uygulanır.
- `Rise` her karede `h`'yi ilerletir; `TowerView` kule kökünün y'sini ondan okur.
- Önizleme satırının tam oynanabilir hale gelmesi mantık tarafında bir olaydır
  (`RowEmerged`), eşleşme kontrolü tetikler.

### Grafik varlıkları

| Varlık | Kaynak | Not |
|---|---|---|
| Kama blok | **Prosedürel**, çalışma anında üretilir (8 mesh, önbellekli) | Tam 45° ve iç/dış yarıçap oyun mantığının parçası; pah mesh'te, normaller analitik. Asset olarak kaydedilmez: serileştirme tuzağı yok |
| Semboller | 8 hücreli normal map atlası (1024×128; 5 sembol + düz + bıçak + bomba), editörde üretilir | Tek malzeme (`Block.mat`), renk `MaterialPropertyBlock` ile |
| Robot | **Prosedürel placeholder** (primitive birleşimi): gövde, kafa, vizör, 2 kol, anten | Kollar ayrı düğüm; animasyon düğüm adlarına bağlı |
| Oyuncak sandığı, kapak | Prosedürel placeholder | Kapak ayrı düğüm, menteşe pivotu arkada |
| Tavan lambası | Prosedürel placeholder | Sallanma pivotu üstte |
| Oda dekoru (raf, yatak, ayıcık, küp, araba) | Prosedürel placeholder | Bulanık arka plan; düşük üçgen |

**Model değiştirme sözleşmesi.** Kama blok dışındaki her görsel bir `ModelSlot`
kökü altında kurulur: kök sabit ad, konum, ölçek ve **animasyonun beklediği alt
düğüm adlarını** (`arm_l`, `arm_r`, `head`, `lid`, `shade` …) taşır. Placeholder
bu adlarla üretilir. Gerçek model gelince yalnızca kökün çocukları değişir;
aynı adlı düğümler varsa animasyon ve oyun kodu dokunulmadan çalışır.
| Konfeti, parıltı | Tween'li quad havuzu | ParticleSystem kullanılmaz: Playworks dokümanı partikül desteği konusunda sessiz, risk baştan kaldırıldı |

Aydınlatma: yönlü ışık + yumuşak gölge + ambient/light probe. Arka plan
bulanıklığı post-process ile değil **önceden bulanıklaştırılmış arka plan
dokusu** ile (Playworks'te post-processing stack yok).

### Boyut bütçesi (hedef)

| Kalem | Bütçe |
|---|---|
| Playworks motoru + kod | ~2.0 MB |
| Modeller | ≤ 1.0 MB |
| Dokular (atlas, arka plan, UI) | ≤ 1.2 MB |
| Ses | 0 — bu sürümde ses yok |
| Pay | ~0.8 MB |
| **Toplam** | **≤ 5.0 MB** |

## Doğrulama

1. **EditMode testleri (`Board`, `Feeder`, `Rise`)**
   - halka eşleşmesi 7→0 sarmalında bulunur;
   - sütun eşleşmesi sonrası alttaki bloklar yukarı kayar, rezerv dolar;
   - kayma kaynaklı zincir doğru sırada ve doğru çarpanla çözülür;
   - `Feeder` 10 000 rastgele adımda hiç hazır eşleşme üretmez ve her kararlı
     durumda en az bir hamle vardır;
   - geçersiz hamle `Rejected` üretir ve tahtayı değiştirmez;
   - `Rise`: geri itme `h` alt sınırını aşmaz, `h ≥ 10` yenilgi verir.
2. **Batchmode duman testi:** sahneyi kurar; blok sayısı, kule yarıçapı, kamera
   kadrajı sayılarla kontrol edilir.
3. **Görsel kontrol:** oyun kamerasından ekran görüntüsü alınıp konsept görselle
   yan yana karşılaştırılır (kompozisyon, oranlar, renkler).
4. **Playworks iskelet export'u (ilk iş):** asmdef derlemesi, çalışma anında mesh + Standard malzeme, `Sprite.Create` +
   uGUI; export boyutu ve tarayıcıda çalışma doğrulanır. Mimarinin geri kalanı
   bunun sonucuna göre kesinleşir.

## Riskler

| Risk | Etki | Önlem |
|---|---|---|
| asmdef assembly'leri Playworks'te derlenmiyor | Mantık testleriyle export çakışır | İskelet export'ta ilk gün test; yedek: export öncesi asmdef'ler geçici kaldırılır (mantık Unity'den bağımsız, Assembly-CSharp'a katılır) |
| Kaydırma ile döndürme karışır | Yanlış hamle, sinir | Blokta başlayan hareket her zaman kaydırmadır; dönme yalnızca kule dışında; eşik ve süreler cihazda ayarlanır |
| Arkaya dolanan eşleşme okunmaz | Yenilik görünmez | Konfeti ve sarsıntı arkadaki eşleşmede de görünür; ipucu sistemi hamle arkadaysa kuleyi çevirip gösterir. Zincir sırasında otomatik dönüş **yok** — oyuncunun kendi döndürmesiyle çakışır |
| Prosedürel kama görsel referans kadar "oyuncak" durmaz | Görsel kalite düşer | Pah yarıçapı, üst yüzeyde stud, yumuşak speküler; referansla karşılaştırmalı çekim |
| Boyut 5 MB'ı aşar | Ağlara yüklenemez | İlk export'ta ölçüm, her varlık eklenişinde tekrar ölçüm |

## Karar kaydı

| Karar | Alternatifler | Neden |
|---|---|---|
| 3D match-3 | Meyve bar, demirci, sabun, cam, buz, cep gezegeni, fizik bulmacası, jöle karakter, kaiju | Zanaat/atölye temaları ve ilk dalga fikirler reddedildi |
| Çöken kule | Rubik match, kase, katman küp | Tek bakışta okunur, 3D kuralın parçası |
| Oyuncak bloklar | Jöle, tapınak, kristal | Kullanıcı seçimi |
| Tavan tehlikesi + alttan yükselme | Lav, denge, kedi, köpük, kuleyi yükselt | Lav istenmedi; "yukarıdan düşme olmasın, bloklar alttan yükselsin" kuralına tutarlı tek tehlike |
| Süre ile zafer | Blok hedefi, kuleyi sandığa göm | Görseldeki HUD ile birebir, süre öngörülebilir |
| Unity 6000.0 LTS + Unity Playworks | PlayCanvas, Three.js; Unity 6000.6 | Kullanıcı seçimi; Playworks 7.2.0 DepoStack'te kurulu ve en fazla 6000.0'ı destekliyor |
| Önce prosedürel placeholder, sonra model değiştirme | Tripo'yla baştan üretmek | Kullanıcı kararı: önce oyun, modeller `ModelSlot` üzerinden sonra değişir |
| Zafer/yenilgi outrosu 55 sn sınırının içine sığar: tur ve tekrar süresi `min(45, 55 − geçen − 2.2)`, tekrar hakkı bu süre ≥ 15 sn ise | Sınırı outro kadar uzatmak; outroyu sınırda kesmek | Spec kendi içinde çelişkiliydi (45 sn tur + ~2 sn outro + "55 sn'de durum ne olursa olsun end card"). Tekrar turu `55 − geçen` olunca tur sonu sınırla aynı kareye düşüyor, hayatta kalan oyuncu çöküşsüz "SO CLOSE!" görüyordu (final review, Important 2). Artık outro sınırdan önce biter; sınır yalnızca güvenlik ağıdır ve o anda kazanan/yenilmemiş oyuncunun zaferi korunur. |
| Semboller atlasa yüz en-boy oranıyla (≈1.86) sıkıştırılarak çizilir; blok şekli değişmez | Yüzü kareleştirmek için mesh/UV'yi değiştirmek | Kullanıcı kararı |
