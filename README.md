# Fight of Memes

Unity 6.6.8f1 ile hazırlanan çevrimdışı 2,5D düello prototipi.

## Oynama

Unity Hub üzerinden projeyi aç. `Assets/Scenes/Arena.unity` sahnesinde Play'e bas.
Windows demosunda ZIP'i bir klasöre çıkar ve `FightOfMemes.exe` dosyasını çalıştır.

Dövüşe Başla düğmesiyle veya Enter ile maçı başlat. Dövüşçüler kendi konum alır. Vuruş için 1, Ulti için 2 tuşuna ya da ekrandaki düğmelere bas.
Yetenek adları ve dolum çubukları tuşlarda görünür. Ulti dolum süresi dolunca açılır. Maç sonunda rövanş alabilir veya taraf değiştirebilirsin.

## İçerik

- Sekizgen arena, Hit the Road Dude ve Swole Doge.
- Ayrı can, hız, hasar ve hamle süreleri. Can sıfırlanınca maç biter.
- Hit the Road Dude'un ultisinde orijinal replik çalar. Savurma, zemin halkası ve hasar, “dude” anına ayarlanır.
- [Orijinal paylaşım](https://www.tiktok.com/@bird28thegr8/video/7541156735361289485) ve [kaynak kayıt](https://hittheroadpets.com/what-is-hit-the-road-dude).

## Kontrol ve sonraki adım

EditMode'daki `DuelTests` hareketi, vuruş zamanını, Ulti dolumunu, iki ultiyi, arena sınırını, dövüşçü mesafesini ve kazanılabilen maç döngüsünü kontrol eder.
İlk cihaz testi Android'de yapılacak. Sonraki aşamalar online 1v1, kasa ve kartla yükseltme.
