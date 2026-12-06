# Meme Clash Online — Gerçek Fotoğraflı & Orijinal Sesli Unity 6 Sürümü

**Unity 6 (`6000.6.8f1`)** ile geliştirilen 9:16 dikey 2D arena dövüş oyunu. Gerçek fotoğraf kesimleri, orijinal viral meme sesleri, Mortal Kombat Best-of-3 raund/Fatality akışı, 4 arena, kart yükseltme ve sandık sistemi içerir.

## Dövüşçü Kadrosu (6 Karakter)

1. **Hit The Road Amca** *(Destansı · Yakıncı 2.8m)* — `El İtişi` + Beyaz Pikaplı `Hit The Road, Dude!` Ulti + Fatality
2. **Swole Doge** *(Efsanevi · Yakıncı 2.6m)* — `Kaslı Yumruk` + `What The Dog Doin?! / ORA ORA!` Ulti + Fatality
3. **Çaycı Hüseyin** *(Efsanevi · Uzakçı 6.4m)* — `Sıcak Çay` + `Çaylarrr!!` Tepsi Ulti + *Ölmedim!* 1 kez dirilme pasifi + Fatality
4. **Gebeş Kaplumbağa** *(Destansı · Uzakçı 5.4m)* — `Bana Anlat!` Mikrofon + Gökten Düşen `Gebeş Kaplumbağa!!` Ulti + Fatality
5. **Oğlum Bak Git** *(Nadir · Yakıncı 3.2m)* — `Süpürge Vuruşu` + Dev Sokak Süpürgesi `Oğlum Bak Git!` Ulti + Fatality
6. **Arif Işık (G.O.R.A.)** *(Efsanevi · Uzakçı 5.8m)* — `4 Element: Tahta!` (her 3. atış garanti kritik TAHTA!) + G.O.R.A. UFO `Bir Cisim Yaklaşıyor!` Ulti + `G.O.R.A. Kaçırılma` Fatality

## Başka Bilgisayarda Kurulum & Geliştirme

1. Repoyu klonla:
   ```bash
   git clone https://github.com/nazyrabbas2026-ops/fight-of-memes.git
   ```
2. **Unity Hub** üzerinden **Unity `6000.6.8f1`** kurulu olduğundan emin ol (veya uyumlu Unity 6 sürümü).
3. Unity Hub'da **Add project from disk** diyerek repo içindeki **`UnityProject`** klasörünü seç ve aç.
   - İlk açılışta Unity `Library/` önbelleğini otomatik oluşturur (1–2 dk).
   - Tüm C# kodları, sahne (`Assets/MemeClash/Scenes/MainOctagonScene.unity`), 6 gerçek karakter sprite'ı, 4 arena, tüm UI/skill/silah görselleri ve 41 WAV ses dosyası eksiksiz dahildir.
4. **Windows `.exe` derlemek için:**
   - Unity üst menüsünden **`Meme Clash → Build Windows 64-bit EXE`** tıkla (veya batchmode ile `-executeMethod MemeClash.Editor.MemeClashSceneBuilder.BuildWindowsExe` çalıştır).
   - Çıktı otomatik olarak `Build/MemeClashOnline.exe` klasörüne oluşur; `OYUNU_BASLAT.bat` ile tek tıkla açılır.

## Kontroller
- **1** veya ekran sol butonu: Yetenek 1
- **2** veya ekran sağ butonu: Ulti / Finish Him Fatality
- **Otomatik canlı QA testi:** `Build\MemeClashOnline.exe -qa-test`

## Proje Yapısı
- `UnityProject/Assets/MemeClash/Scripts/Data/GameModels.cs` — Karakterler, yetenekler, arenalar, sandık ve kayıt modelleri
- `UnityProject/Assets/MemeClash/Scripts/Core/` — `CombatDirector.cs`, `Fighter2D.cs`, `Arena2D.cs`, `Vfx2D.cs`, `AudioManager.cs`, `SpriteArt2D.cs`, `SaveManager.cs`, `QaPlaytestRunner.cs`
- `UnityProject/Assets/MemeClash/Scripts/UI/GameUIManager.cs` — 9:16 yayın HUD, lobi, kartlar, mağaza, arenalar, sandık açılışı
- `UnityProject/Assets/MemeClash/Scripts/Editor/MemeClashSceneBuilder.cs` — Sahne oluşturma, sprite import ve Windows EXE build
- `UnityProject/Assets/MemeClash/Resources/` — `Fighters/`, `Arenas/`, `UI/`, `Audio/` (tüm görsel ve sesler)
