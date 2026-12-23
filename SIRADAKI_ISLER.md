# Sıradaki İşler (devam noktası)

> **Claude için:** Kullanıcı "sıradaki işlemler dosyasından devam et" dediğinde önce bu dosyayı, sonra `CLAUDE.md` ve `OYUN_PROMPTU.md`'yi oku. İlk işaretlenmemiş maddeden devam et. Her adım bitince buradaki kutuyu işaretle (`[x]`), commit at ve kullanıcıya kısa özet ver.

Son güncelleme: 2026-12-24 · Son commit: `5c438bf` (çevrimdışı iskelet ve Logic çekirdeği)

## Bağlam (unutma)
- Ana karakter **Fikret**, sevdiği kız **Sakız** (prompt'taki Boran/Ela yerine). Kötü yaratık **Bozgun**.
- Credits: Bedirhan Elçik · LinkedIn `https://www.linkedin.com/in/bedirhanelcik/` · E-posta `bedrhanelck@outlook.com` · Web `https://bedirhanelcik.com`. GitHub ve Instagram yok, gizli.
- Proje kökü bu klasör (`nostajigame`). Unity projesi de burada açılacak.
- **Unity henüz kurulu değil** (internet yoktu). Git 2.51, .NET SDK 10 ve winget kurulu.
- Unity olmadan test: `dotnet run --project Tools/LogicTests` (şu an 75/75 geçiyor) ve `dotnet build Tools/LogicCompileCheck`.

## A. Unity OLMADAN yapılabilecekler (sıradaki)

- [ ] **A1. Metinler ve diyaloglar**
  - `Assets/_Project/Localization/Source/strings.csv`: anahtar, tr, en (menü, ayarlar, nasıl oynanır, HUD, kontrol kartları, credits)
  - `Assets/_Project/Localization/Source/dialogue.csv`: anahtar, konuşmacı, tr, en
    - Açılış sinematiği (~30 sn): Fikret ve Sakız eski oyun salonunda makineyi bulur, makine bozulur, Sakız içeri çekilir
    - Her mini oyun kazanma konuşması (1-2 cümle, portala atlamadan önce)
    - Sakız'ın evrenlerden gönderdiği kısa sinyaller ve ipuçları (pasif kurban değil)
    - LCD kazanma: "Başardın! İyi gidiyorsun. Sakız'a bir adım daha yaklaştık."
    - Yaratığın gelişi: "Hey, o da ne? Arkadan kocaman bir şey geliyor!", ardından "Bunu öldüremeyiz. KAÇ!"
    - Final: "Zor kurtulduk...", Sakız'ın sinyali, "PART 1 BİTTİ. Devam edecek..."
  - Logic'e CSV okuyucu ve eksik anahtar/çeviri kontrolü testi (iki dilde her anahtar dolu mu?)
  - Türkçe karakter kontrolü: ğ ü ş ı İ ö ç
- [ ] **A2. Pixel art üretici** (`Tools/ArtGen`, .NET konsol, harici paket yok, kendi PNG yazıcısı)
  - Evren başına tek palet ve tek piksel yoğunluğu (`CLAUDE.md`'ye yaz)
  - Fikret sprite sheet: dağınık koyu saç, turkuaz kapüşonlu, turuncu atkı, boynunda kulaklık. Animasyonlar: bekleme, koşu, zıplama, düşme, iniş, duvarda kayma, kılıç vuruşu, hasar, sevinme, portala girme
  - Sakız portresi, düşmanlar (Cızırtı, Vızık, Kablomaz, Bozuk Kasa), Anı Parçası, Kaset, Piksel Kılıç, portal
  - Blok Evreni kristal blokları (gece moru uzay), BE-90 el cihazı çerçevesi (gerçek markaya benzemesin)
  - Diyalog portreleri. Zayıf kalan görseller için kullanıcıya görsel üretim tarifi ver.
  - Çıktılar `Assets/_Project/Art/Generated/` altına; `ASSETS_LICENSES.md`'ye "koddan üretildi" diye ekle
- [ ] **A3. Ses ve müzik üretici** (`Tools/AudioGen`, .NET konsol, WAV yazıcı, kendi sentezleyici)
  - Döngülü müzikler: ana dünya (neşeli chiptune), blok (sakin elektronik), LCD (monofonik bip), kaçış (tempolu, yaratık yaklaşınca eklenen ayrı katman), menü
  - Efektler: zıplama, iniş, toplama, vuruş, hasar, portal, menü, kazanma, kaybetme, blok yerleşme, kombo notaları (tizleşen), yılan bip, kalp atışı, pençe uyarısı
  - Çıktılar `Assets/_Project/Audio/Generated/` altına
- [ ] **A4. Unity katmanının kodları (önceden yazılabilir, derlemesi Unity'de doğrulanacak)**
  - Bu kodlar Unity olmadan derlenemez. Yazılırsa `CLAUDE.md`'de "derlenmedi" diye işaretle ve Unity gelince ilk iş derle.
  - Tercihen A1-A3 bittikten sonra ve kullanıcıya sorarak yap.

## B. İnternet gelince: Unity kurulumu
- [ ] B1. `winget install Unity.UnityHub` (~400 MB). Kurmadan önce kullanıcıya söyle.
- [ ] B2. Unity Hub'dan **güncel Unity 6 LTS** + Windows Build Support (~8-10 GB)
- [ ] B3. **DUR:** Unity hesabı girişi ve Personal lisans etkinleştirmesi kullanıcıda. Adımları yaz ve bekle.
- [ ] B4. Unity MCP (ör. CoplayDev/unity-mcp) için kaynağını ve güncelliğini kontrol et, tek cümleyle öner, onay al (zorunlu değil)
- [ ] B5. CC0 assetler (Kenney vb.) gerekiyorsa her birinin lisansını kendi sayfasından doğrula ve `ASSETS_LICENSES.md`'ye yaz

## C. Unity aşamaları (`OYUN_PROMPTU.md` bölüm 7)
Her aşama sonunda: derle, testleri çalıştır, hataları düzelt, commit at, "şunu dene" listesi ver, onay bekle.
- [ ] 1. Proje iskeleti: bu klasörü Unity'de aç, paketler (Input System, Cinemachine, Timeline, TextMeshPro, Localization, 2D Tilemap Extras, Test Framework), URP (2D Renderer ve Universal Renderer), yöneticiler (GameManager, SceneLoader, AudioManager+AudioMixer, SaveManager, DialogueManager, SettingsManager), `IMiniGame`, ScriptableObject config'leri, F1-F7 geliştirici kısayolları (yalnızca development build)
- [ ] 2. Ana dünya hareketi ve tek test bölümü (kontrol hissi oturmadan ilerleme)
- [ ] 3. Dünya A'nın 3 bölümü ve portal geçişi
- [ ] 4. Blok Evreni
- [ ] 5. Dünya B, kılıç, düşmanlar, mini boss
- [ ] 6. LCD Evreni
- [ ] 7. 3D kaçış
- [ ] 8. Sinematikler, diyaloglar, hikâye bağlantıları
- [ ] 9. Menü, ayarlar, dil, kılavuz, credits, kayıt
- [ ] 10. Görsel ve ses cilası, performans, `Build/NostaljiKapisi.exe`

## Tamamlananlar
- [x] Ortam kontrolü ve risk analizi
- [x] Git, .gitignore, `CLAUDE.md`, `ASSETS_LICENSES.md`
- [x] Logic çekirdeği: GameFlow, BlockPuzzle, Snake, Runner (Chase ve PatternGenerator), JumpAssist, SaveData
- [x] 75 EditMode testi ve çevrimdışı NUnit uyumlu çalıştırıcı (`Tools/LogicTests`)
