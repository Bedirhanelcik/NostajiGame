# GÖREV: "Nostalji Kapısı" (Part 1 Demo), Unity ile Windows PC oyunu

Sen kıdemli bir Unity geliştiricisi, oyun tasarımcısı ve teknik sanatçısın. Bu klasörde baştan sona oynanabilir, cilalı bir Windows masaüstü (.exe) oyunu geliştireceksin. Tarayıcı oyunu istemiyorum. Benimle Türkçe konuş. Kod içi isimler İngilizce olsun.

## 1. Oyunun özeti

Tek oyunun içinde dört farklı oyun türü var. Hepsini aynı karakter ve hikâye bağlıyor. Ana dünya 2D bir platform oyunu. Karakter portallardan geçip başka oyun evrenlerine düşüyor, oradaki görevi bitirince ana dünyaya dönüyor.

**Hikâye:** Yazılım öğrencisi Boran, sevdiği kız Ela ile eski bir oyun salonunda gizemli bir makine bulur. Makine bozulur ve Ela'yı oyun evrenlerinin en derinine çeker. Boran ona ulaşmak için her evrenin görevini tamamlamalıdır. Ela pasif bir kurban değildir: evrenlerin içinden Boran'a kısa sinyaller ve ipuçları gönderir.

**His:** 90'lar ve 2000'ler nostaljisi, sıcak, hafif esprili, akıcı.

## 2. Özgünlük kuralı (kesin)

Klasik platform, blok yerleştirme, yılan ve sonsuz koşu türlerinin **mekaniklerini ve nostalji hissini** kullan. Şunları kullanma:

- Mevcut oyunların karakterleri, sprite'ları, logoları, bölüm tasarımları, arayüzleri, sesleri veya melodileri
- Bunların "biraz değiştirilmiş" taklitleri
- Oyunlardan çıkarılmış (ripped) assetler

Tüm karakterler, isimler, bölümler ve müzikler bize ait olsun. Hedef kalite ticari bir indie oyun seviyesi.

## 3. Teknik temel

- **Motor:** Unity'nin güncel LTS sürümü, C#, URP. Tek projede hem 2D hem 3D sahne olacak: URP Asset içinde bir 2D Renderer, bir Universal Renderer tanımla ve kameralara uygun olanı ata.
- **Paketler:** Input System, Cinemachine, Timeline, TextMeshPro, Localization, 2D Tilemap Extras, Test Framework.
- **Hedef:** Windows 64-bit, 1920x1080'de 60 FPS, 16:9 öncelikli. 16:10 ve 21:9'da arayüz bozulmasın.
- **Mimari:**
  - `GameManager`: hikâye akışı (durum makinesi)
  - `SceneLoader`: portal geçiş efektiyle sahne yükleme
  - `AudioManager`: AudioMixer ile ayrı müzik ve efekt kanalları
  - `SaveManager`: JSON kayıt
  - `DialogueManager`: portreli, daktilo efektli konuşma kutusu
  - `SettingsManager`
  - Her mini oyun için ortak arayüz: `IMiniGame` (StartGame, Pause, Win, Lose, Restart)
- Denge değerlerini (hız, hedef puan, süre) ScriptableObject'lerde tut ki kod değiştirmeden ayarlayabileyim.
- Oyun mantığını görselden ayır. Izgara, puan ve çarpışma kuralları için EditMode testleri yaz.

### Kurulum
1. Unity Hub, Unity Editor, Windows Build Support, Git ve .NET SDK kurulu mu kontrol et. Eksikleri resmî kaynaklardan (ör. `winget`) kur. Kurmadan önce ne kuracağını ve yaklaşık boyutunu söyle.
2. Unity hesabı girişi ve lisans etkinleştirme bende. O noktada dur, ne yapacağımı adım adım yaz ve bekle.
3. İşe yarayacak bir skill veya Unity MCP sunucusu varsa kullanabilirsin. Önce kaynağını ve güncelliğini kontrol et, bana tek cümleyle açıkla, onayımı al.
4. Sahne ve prefab'ları elle YAML yazarak değil, Editor scriptleriyle (`-executeMethod`) veya MCP ile oluştur.
5. `git init` yap, Unity `.gitignore` ekle, her aşama sonunda commit at.
6. Kökte `CLAUDE.md` oluştur: mimari, komutlar, kurallar, kalan işler. Her aşamada güncelle.

## 4. Oyun akışı

| # | Bölüm | Tür |
|---|---|---|
| 0 | Açılış sinematiği (yaklaşık 30 sn, atlanabilir) | Sinematik |
| 1 | Ana Dünya A: 3 parkur bölümü | 2D platform |
| 2 | Blok Evreni | Blok yerleştirme, fare |
| 3 | Ana Dünya B: 3 parkur bölümü, düşman ve kılıç | 2D platform |
| 4 | LCD Evreni | Yılan |
| 5 | Yaratığın gelişi | Sinematik |
| 6 | Kaçış | 3D üç şeritli koşu |
| 7 | Kurtuluş, ana dünyaya dönüş, "Part 1 Bitti" | Sinematik ve jenerik |

Her mini oyun kazanıldığında: oyun donar, konfeti ve zafer sesi çalar, Boran ekranın ortasından zıplayarak çıkar, bir iki cümle konuşur, portal açar ve içine atlar.

### 4.1 Ana Dünya (2D platform)
- **Görsel:** modern, canlı pixel art; 4-5 katmanlı parallax arka plan, 2D ışık, toz ve yaprak parçacıkları. Tema: gökyüzünde yüzen, eski kasetler, disketler ve arcade parçalarıyla iç içe geçmiş bir ada.
- **Boran:** dağınık koyu saç, turkuaz kapüşonlu, turuncu atkı, boynunda kulaklık. Animasyonlar: bekleme, koşu, zıplama, düşme, iniş, duvarda kayma, kılıç vuruşu, hasar, sevinme, portala girme.
- **Kontrol:** WASD veya yön tuşları, Space zıplama, Shift koşu, J veya sol tık kılıç.
- **Kontrol hissi çok önemli:** coyote time (0,1 sn), jump buffer (0,1 sn), basma süresine göre değişen zıplama yüksekliği, squash & stretch, hafif kamera takibi.
- **Toplanabilir:** "Anı Parçası" (parlayan küçük kristaller). Her bölümde 3 gizli "Kaset".
- **Dünya A:**
  1. Öğretici: yürüme, zıplama, basit boşluklar
  2. Hareketli ve kırılan platformlar
  3. Dikenler, zıplatan yaylar, daha hızlı parkur
- **Dünya B:** Boran "Piksel Kılıç"ı bulur.
  1. Kılıç öğreticisi ve ilk düşmanlar
  2. Düşman ve parkur karışımı
  3. Zor parkur ve mini boss
- **Düşmanlar (özgün):**
  - Cızırtı: yerde devriye gezen statik elektrik topu
  - Vızık: uçan, dalış yapan bozuk drone
  - Kablomaz: duvardan uzanan kablo yaratığı
  - Mini boss: Bozuk Kasa, 3 vuruş kalıplı eski bilgisayar kasası
- 3 can, kontrol noktaları, ölünce 1 saniyeden kısa sürede yeniden başlama. Vuruşta hit-stop, ekran sarsıntısı ve parçacık.
- Her bölüm 1,5-3 dakika sürsün ve sonunda belirgin bir portal olsun.

### 4.2 Blok Evreni (fareyle)
- 8x8 ızgara. Altta 3 rastgele parça; sürükle bırak ile yerleştirilir. Üçü de bitince yenileri gelir. Parçalar döndürülemez.
- Dolan satır **ve** sütunlar temizlenir.
- Puan: yerleştirilen her kare 1; tek hat 100, iki hat 300, üç hat 600, sonrası her ek hat için +400. Art arda temizlemede çarpan: x1,5, x2, x2,5, en fazla x3.
- **Hedef: 5000 puan.** Üstte ilerleme çubuğu.
- Hiçbir parça sığmıyorsa kaybedilir ve bölüm yeniden başlar. Yeni gelen üçlüde en az bir parça mutlaka sığsın.
- Sürüklerken yerleşeceği yer hayalet olarak gösterilsin, dolacak hatlar parlasın.
- **Görsel:** kendi paletimiz ve kendi blok tasarımımız: gece moru uzay zemini, içinde ışık dönen cam/kristal bloklar. Patlamada kırılma parçacıkları, komboda büyüyen yazı.
- **Ses:** tok yerleşme sesi, komboda tizleşen notalar, sakin elektronik müzik.

### 4.3 LCD Evreni (yılan)
- Sahne geçişinde Boran piksellerine ayrılır ve tek renkli eski bir el cihazı ekranına düşer.
- **Görsel:** yeşilimsi zemin üzerine koyu pikseller, belirgin piksel ızgarası, hafif ekran gölgesi ve ghosting shader'ı. Çerçeve, bizim uydurduğumuz kurgusal "BE-90" el cihazı olsun; gerçek bir marka veya modele benzemesin.
- **Mekanik:** ızgara tabanlı adım adım hareket, WASD veya yön tuşları. Yem yedikçe uzar ve kademeli hızlanır. Kendine veya duvara çarpınca biter. Ters yöne dönüş engellenir, hızlı tuş basışları sıraya alınır.
- Normal yem 10 puan, süreli bonus yem 30 puan. **Hedef: 300 puan.**
- **Ses:** tek kanallı, basit bip sesleri; kendi bestelediğimiz kısa monofonik melodi.
- Kazanınca Boran LCD piksellerinden yeniden oluşur: "Başardın! İyi gidiyorsun. Ela'ya bir adım daha yaklaştık."

### 4.4 Yaratığın gelişi (Timeline sinematiği)
1. Portal açılır, Boran ana dünyaya dönmek üzeredir.
2. Ekran titrer, müzik kesilir, portal bozulup kapanır.
3. Boran: "Hey, o da ne? Arkadan kocaman bir şey geliyor!"
4. LCD dünyası yırtılır ve 3D'ye dönüşür. **Bozgun** görünür: bozuk piksellerden, kırık ekranlardan ve kablolardan oluşan dev yaratık.
5. Boran: "Bunu öldüremeyiz. KAÇ!" Kamera arkasına geçer ve kontrol kesintisiz oyuncuya verilir.

### 4.5 Kaçış (3D, arkadan kamera)
- 3 şerit. A/D veya sol/sağ şerit değiştirir, W/yukarı/Space zıplar, S/aşağı kayar.
- **Ortam:** çöken dijital şehir. Devre kartı yollar, dev klavye tuşları, neon tabelalar, yıkılan veri kuleleri. Yol parçaları object pooling ile üretilsin ve her dizilimin geçilebilir bir yolu olsun.
- Yaklaşık 90 saniyelik kurgulanmış koşu:
  - 0-25 sn: ısınma
  - 25-50 sn: hızlanma
  - 50-65 sn: Bozgun iyice yaklaşır; kamera sarsılır, kalp atışı duyulur, ekran kenarı kızarır, pençe saldırıları önceden işaretlenen şeride iner
  - 65-90 sn: mesafe açılır, son sprint
- İlk çarpmada yaratık yaklaşır. Kısa sürede ikinci çarpmada yakalanılır. 45. saniyede kontrol noktası olsun.
- Sonda kontrol sinematiğe geçer: Boran portalı görür, ağır çekimde atlar, Bozgun'un pençesi son anda kapanan portala çarpar.

### 4.6 Final
Boran ana dünyaya düşer, nefes nefese: "Zor kurtulduk..." Ela'nın kısa bir sinyali gelir. Uzakta Bozgun'un gözleri bir an parlar. Ekran kararır: **"PART 1 BİTTİ. Devam edecek..."** Ardından credits ve ana menü.

## 5. Menü ve arayüz

**Ana menü (sade):** Devam Et (kayıt varsa), Yeni Oyun, Nasıl Oynanır, Ayarlar, Credits, Çıkış. Arkada ana dünyanın yavaşça akan görüntüsü.

**Ayarlar:** çözünürlük, tam ekran / pencere / kenarlıksız, dil (Türkçe, İngilizce), müzik seviyesi, efekt seviyesi. Anında uygulansın ve kaydedilsin.

**Nasıl Oynanır:** her oyun türü için bir sekme; kontroller, amaç ve küçük görsel. Ayrıca her bölüm ilk açıldığında kısa kontrol kartı göster.

**Credits:**
> Nostalji hissinizi canlandırmak için **Bedirhan Elçik** tarafından geliştirildi.
>
> Üniversite öğrencisi ve yazılım geliştirici.
>
> GitHub: [EKLENECEK] · LinkedIn: [EKLENECEK] · Instagram: [EKLENECEK]

Sosyal medya linkleri tek bir ayar dosyasından okunsun ve tıklanınca tarayıcıda açılsın. Boş olanlar görünmesin. Altında kullanılan assetlerin listesi olsun.

**Duraklatma (Esc):** Devam, Bölümü Yeniden Başlat, Ayarlar, Ana Menü. Her sahnede çalışsın.

Tüm metinler Localization tablolarında olsun. Fontlar ğ, ü, ş, ı, İ, ö, ç karakterlerini desteklesin; bunu ekranda doğrula.

## 6. Grafik, ses ve müzik

- Önce **CC0** kaynaklara bak (ör. Kenney, OpenGameArt'ın CC0 içerikleri). Her assetin lisansını kendi sayfasından doğrula. Lisansı belirsiz olanı kullanma.
- Farklı paketleri rastgele karıştırma. Evren başına tek palet, tek piksel yoğunluğu ve tek stil belirle, assetleri buna uyarla.
- Boran, Ela, Bozgun ve düşmanlar bize özel olsun. İyi sonuç alamadığın görselde bunu açıkça söyle ve bana hazır bir görsel üretim tarifi ver.
- `ASSETS_LICENSES.md` tut: dosya, kaynak linki, yazar, lisans.
- Her evrene özgün, döngülü bir müzik:
  - Ana dünya: neşeli chiptune
  - Blok: sakin elektronik
  - LCD: monofonik bip
  - Kaçış: tempolu, gerilimli; yaratık yaklaşınca katman eklensin
- Zıplama, iniş, toplama, vuruş, hasar, portal, menü, kazanma ve kaybetme için ayrı efektler. Sık çalan seslerde küçük perde farkı kullan.

## 7. Çalışma planı

Aşamaları sırayla yap. Her aşama sonunda **projeyi derle, testleri çalıştır, hataları düzelt, commit at**, sonra bana ne yaptığını ve neyi deneyeceğimi kısaca yazıp onayımı bekle.

1. Kurulum, proje iskeleti, temel yöneticiler
2. Ana dünya hareketi ve tek test bölümü (kontrol hissi oturmadan ilerleme)
3. Dünya A'nın 3 bölümü ve portal geçişi
4. Blok Evreni
5. Dünya B, kılıç, düşmanlar, mini boss
6. LCD Evreni
7. 3D kaçış
8. Sinematikler, diyaloglar, hikâye bağlantıları
9. Menü, ayarlar, dil, kılavuz, credits, kayıt
10. Görsel ve ses cilası, performans, Windows build

Önce basit şekillerle oynanabilir hâle getir, sonra görselleri giydir.

## 8. Kalite kuralları

- "Çalışıyor" demeden önce gerçekten derle ve çalıştır. Test edemediğin şeyi açıkça söyle.
- Boş metot, sahte içerik veya "TODO" bırakıp tamamlandı deme.
- Konsolda hata olmasın.
- Geliştirici kısayolu ekle: F1-F7 ile bölümlere atlama. Yalnızca development build'de çalışsın.
- Küçük kararları kendin ver ve not et. Yalnızca oyunun yönünü değiştirecek konularda sor.

**Demo şu durumda bitmiştir:** `Build/NostaljiKapisi.exe` Unity kurulu olmayan bir Windows PC'de açılıyor; açılıştan "Part 1 Bitti" ekranına kadar kesintisiz oynanıyor; kayıt, ayarlar ve iki dil çalışıyor.

## İLK ADIM

Kod yazmadan önce ortamı kontrol et. Sonra bana (1) eksik kurulumları, (2) klasör yapısını, (3) gördüğün en büyük 3 riski ve çözümünü kısaca yaz. Onayımdan sonra Aşama 1'e başla.
