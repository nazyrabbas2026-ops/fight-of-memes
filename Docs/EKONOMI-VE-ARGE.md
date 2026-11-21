# Ekonomi ve araştırma

## Referanslar

- Fight Me! Crazy Guys Clash videoda 2:50 civarında kart ve gelişim verilerini, 5:12'de maç ödülünü, 6:15'te paketleri gösteriyor. Buradan aldığımız ürün fikri, maç sonucunu bir sonraki karakter hedefine bağlamak. [Oynanış videosu](https://www.youtube.com/watch?v=mJhe7IOF4yA)
- Meme Wars kısa PvP maçlarıyla birlikte kasa ve bot antrenmanı sunuyor. Bizde iki tuşlu maç döngüsü ana ölçüm. [Yayıncı SSS](https://memewars.gg/faq)
- Yerel profil için Unity'nin kalıcı veri klasörü ve JSON serileştirmesi kullanılıyor. Ana dosya bozulduğunda bir önceki sürüm okunabiliyor. [Unity veri yolu](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/application/persistentdatapath) · [Unity JSON](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/jsonutility)

## v0.3 test ayarları

| Kalem | Değer |
| --- | --- |
| Başlangıç altını | 60 |
| Galibiyet / beraberlik / mağlubiyet | 50 / 25 / 15 |
| Kasa | 100 altın, 1 kart |
| İlk kasa | Swole Doge kartı |
| Sonraki kasalar | %70 Hit the Road Dude, %30 Swole Doge |
| İlk seviye yükseltme | Aynı dövüşçüden 2 kart ve 50 altın |
| Seviye başına artış | +5 can, isabet başına +1 hasar |
| Üst sınır | 5. seviye |

Başlangıçtan ilk kasa bir galibiyet, iki beraberlik veya üç mağlubiyet alır. İlk açılıştan sonra yalnızca galibiyetle iki maç bir kasa kazandırır. İlk nadir kart garantili. Sonraki nadir kart için ortalama yaklaşık 3,3 kasa gerekir. Gerçek açılış sayısı rastlantıya bağlı. Testte nadir kart çok geç gelirse eşiği veya oranı yeniden ölç.

İki dövüşçü de testte baştan oynanabilir. Kartlar bu sürümde seviyeye gider. Yeni dövüşçüler kadroya girince kartla açılma eklenir. Kasa yalnızca oynayarak kazanılan altınla açılır.

## Ölçülecekler

- İlk maçtan sonra kaç kişi rövanş, kaç kişi kasa ekranını seçiyor.
- Kazanılan altın ile yükseltme için eksik kart/altın oyuncu tarafından okunabiliyor mu.
- Açılış sırasında uygulamayı kapatınca aynı ödül ekrana geliyor mu ve cüzdan ikinci kez eksilmiyor mu.
