# Nostalji Kapısı (Part 1 Demo)

Unity (URP, C#) Windows PC oyunu. Tasarım dokümanı: `OYUN_PROMPTU.md`. Kullanıcıyla Türkçe konuşulur, kod içi isimler İngilizce.

## Prompt'a göre değişiklikler (kullanıcı kararı, öncelikli)
- Ana karakter **Fikret** (prompt'ta Boran), sevdiği kız **Sakız** (prompt'ta Ela). Hiçbir yerde Boran/Ela kullanma.
- Credits linkleri: LinkedIn `https://www.linkedin.com/in/bedirhanelcik/`, e-posta `bedrhanelck@outlook.com`, web `https://bedirhanelcik.com`. GitHub ve Instagram boş, bu yüzden gizli.
- Proje kökü bu klasör (OneDrive içinde). Unity açıkken OneDrive senkronizasyonunu duraklatmak önerilir; `Library/` binlerce dosya içerir.

## Mimari
- `Assets/_Project/Scripts/Logic/`: **Unity'den bağımsız** saf C# oyun kuralları (`NostaljiKapisi.Logic.asmdef`, `noEngineReferences: true`). C# 9 ve .NET Standard 2.1 ile sınırlı: record, init, file-scoped namespace ve global using kullanılmaz.
  - `Core/`: `GridPos`, `IRandomSource` (testte deterministik rastgelelik), `MiniGameState`
  - `Flow/GameFlow`: hikâye durum makinesi (`GameStage` sırası = oyun akışı)
  - `BlockPuzzle/`: 8x8 ızgara, parça kütüphanesi, garanti sığan el dağıtımı, puan ve kombo
  - `Snake/`: adım tabanlı yılan, giriş kuyruğu, bonus yem, hızlanma
  - `Runner/`: kaçış zaman çizelgesi (`RunnerChase`), geçilebilir yol üretici (`RunnerPatternGenerator`)
  - `Platformer/JumpAssist`: coyote time, jump buffer, değişken zıplama
  - `Save/SaveData`: JsonUtility uyumlu (sözlük yok, List kullanılır) kayıt ve ayar modeli
  - `*Rules` sınıfları `[Serializable]`. Unity tarafında ScriptableObject config'leri bunları sarar, böylece denge değerleri koddan bağımsız ayarlanır.
- Unity katmanı (henüz yazılmadı): GameManager, SceneLoader, AudioManager, SaveManager, DialogueManager, SettingsManager, `IMiniGame`. Bunlar Logic'i sarar ve görsel ile sesi yönetir.
- `Assets/Tests/EditMode/`: NUnit testleri (Unity Test Framework).

## Komutlar
```
# Logic'in Unity API kapsamında (netstandard2.1, C# 9) derlendiğini doğrula
dotnet build Tools/LogicCompileCheck

# EditMode testlerini Unity olmadan çalıştır (Tools/LogicTests/NUnitShim, NUnit yerine geçer)
dotnet run --project Tools/LogicTests [-- filtre]
```
Unity kurulunca testler ayrıca `Unity.exe -batchmode -runTests -testPlatform EditMode` ile çalıştırılacak. Shim yalnızca kullanılan Assert'leri içerir; yeni Assert gerekirse shim'e de ekle.

## Kurallar
- Sahne ve prefab'lar elle YAML yazılarak değil, Editor scriptleriyle (`-executeMethod`) üretilir.
- Oyun mantığı Logic'te kalır, MonoBehaviour'lar yalnızca girdi, görsel ve sesle ilgilenir. Yeni kurala test yaz.
- Her aşama sonunda: derle, testleri çalıştır, commit at, kullanıcıya "şunu dene" listesi ver.
- Harici asset yalnızca lisansı doğrulanmış CC0 ise kullanılır ve `ASSETS_LICENSES.md`'ye yazılır.

## Verilen küçük tasarım kararları
- Blok kombo: aynı yerleştirmede temizlenen satırlar ve sütunlar tek hat sayısıdır. Art arda temizleyen yerleştirmeler serisi x1, x1,5, x2, x2,5, x3 (tavan) olarak gider ve temizlemeyen bir yerleştirme seriyi sıfırlar. Çarpan yalnızca hat puanına uygulanır, kare puanına uygulanmaz. Yuvarlama sıfırdan uzağa yapılır.
- Blok: hedef puana ulaşınca, kaybetme kontrolünden önce kazanılır.
- Yılan: tahta 20x14, her 5 normal yemde bir 5 saniyelik bonus yem çıkar. Kuyruğun boşalttığı hücreye girmek serbesttir.
- Kaçış: satırlar arasında oyuncu en fazla 1 şerit kayabilir varsayılır. Üretici, her satırda bir önceki satırdan ulaşılabilir ve geçilebilir bir şerit bırakır. Engel türleri: alçak (zıpla), yüksek (kay), blok (şerit değiştir). Çarpma sonrası 6 saniye içindeki ikinci çarpma yakalanma demektir. Pençeler yalnızca 50-65 sn arasında, 1,2 saniye önceden işaretlenerek iner.

## Durum ve kalan işler
Ayrıntılı devam listesi: `SIRADAKI_ISLER.md` (kullanıcı "sıradaki işlemler dosyasından devam et" dediğinde buradan devam et).
- [x] Git, .gitignore, klasör yapısı
- [x] Logic çekirdeği ve 75 EditMode testi (çevrimdışı çalıştırıcıyla geçiyor)
- [ ] **Unity kurulumu** (internet bekleniyor): Unity Hub, Unity 6 LTS ve Windows Build Support. Lisans girişini kullanıcı yapar.
- [ ] Aşama 1: Unity projesini aç, paketler (Input System, Cinemachine, Timeline, TMP, Localization, 2D Tilemap Extras, Test Framework), URP (2D ve Universal renderer), yöneticiler
- [ ] Aşama 2–10: `OYUN_PROMPTU.md` bölüm 7'deki sırayla
