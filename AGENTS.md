# Fight of Memes ajan yönergeleri

- Her zaman kısa ve sade Türkçe yaz. Başlamadan bu dosyayı, `CLAUDE.md` ve [devir notunu](Docs/DEVIR.md) oku.
- Yalnızca bu projede çalış. Önce `git status --short --branch` ile değişiklikleri ve açık Unity oturumunu kontrol et. Kullanıcı veya başka ajan değişikliklerini geri alma.
- Sürümü `ProjectSettings/ProjectVersion.txt` dosyasından al. Unity CLI/Pipeline komutlarını tam proje yoluyla hedefle. Göreve uygun Unity becerisine ve [proje becerisine](.agents/skills/fight-of-memes-development/SKILL.md) bak.
- Tasarım sabitleri, dikey 2,5D, otomatik hareket, 1v1 ve yalnızca Vuruş ile Ulti. Amca'nın Ulti sesi orijinal klipten gelir. “Dude!” ile hasar ve savurma aynı vuruş anına bağlıdır.
- Dövüş kuralları `Duel.cs`, yerel ilerleme `GameProgress.cs`, maç arayüzü `ArenaDemo.cs`, ana sayfa ve koleksiyon `ArenaShell.cs`. Kasa ve ödül işlemlerinde altın ile kartı tek kayıt güncellemesinde işle.
- Güncel kapsam için [geliştirme planına](Docs/GELISTIRME-PLANI.md) bak. Ekonomi değerleri ve varsayımlar [ekonomi notunda](Docs/EKONOMI-VE-ARGE.md).
- Değişiklikle orantılı EditMode, Play Mode ve gerekiyorsa Windows derlemesi çalıştır. Görünür değişiklikte gerçek oyun görüntüsünü kontrol et. Teslimde yapılanları, testleri ve kalanları devir notuna ekle.
- Yerel kayıtları, kimlik bilgilerini, Unity önbelleğini ve geçici derlemeleri Git'e koyma. Depo görünürlüğünü, mevcut Claude veya Unity bağlantılarını kendi başına değiştirme.
