using UnityEngine;
using UnityEngine.UI;

namespace FightOfMemes
{
    public sealed partial class ArenaDemo
    {
        private enum ScreenPage { Home, Chest, Collection, Arena }

        private static readonly Color Gold = new Color32(243, 191, 94, 255);
        private static readonly Color Metal = new Color32(44, 56, 74, 255);
        private static readonly Color HomeShade = new Color32(10, 14, 20, 165);
        private readonly Text[] homeFighterLevels = new Text[2];
        private readonly Text[] collectionCounts = new Text[2];
        private readonly Image[] homeFighterBackgrounds = new Image[2];
        private readonly Image[] collectionBackgrounds = new Image[2];
        private GameProgress progress;
        private ScreenPage page;
        private RectTransform arenaPanel, homePanel, chestPanel, collectionPanel, hubHeader;
        private Button back, chestAction, upgrade;
        private Text wallet, pageTitle, homeRecord, chestInfo, chestLabel, cardName, cardRarity;
        private Text collectionTitle, collectionStats, collectionCost, hubMessage, upgradeLabel;
        private RawImage chestArt, chestLight, cardPortrait;
        private RectTransform chestCard, cardMeter;
        private Texture2D closedChest, openedChest;
        private FighterKind inspected;
        private float chestElapsed, noticeRemaining;
        private bool chestSoundPlayed;

        private void BuildShell()
        {
            closedChest = LoadTexture("ChestClosed");
            openedChest = LoadTexture("ChestOpen");
            BuildHome();
            BuildChest();
            BuildCollection();

            hubHeader = Box(root, "Ana menü üst barı", 0, 426, 540, 108, Panel);
            Box(hubHeader, "Üst çizgi", 0, -53, 540, 2, Metal);
            back = MakeButton(hubHeader, "GERİ", -207, 0, 88, 46, Cyan, GoHome, out _);
            pageTitle = Label(hubHeader, "", -24, 0, 304, 46, 24, Paper, bold: true);
            var walletPanel = Box(hubHeader, "Altın cüzdanı", 178, 0, 135, 51, Ink);
            Box(walletPanel, "Altın vurgusu", 0, -24, 135, 3, Gold);
            wallet = Label(walletPanel, "", 0, 0, 128, 39, 17, Gold, bold: true);
            hubMessage = Label(root, "", 0, -460, 504, 27, 15, Orange, bold: true);
        }

        private void BuildHome()
        {
            homePanel = Place(root, "Ana Sayfa", 0, 0, 540, 960);
            Picture(homePanel, "Arena", LoadTexture("Arena"), 0, 110, 540, 540);
            Box(homePanel, "Koyu arka plan", 0, 110, 540, 540, HomeShade);
            Label(homePanel, "1V1 ARENA", 0, 303, 445, 58, 41, Paper, bold: true);
            Box(homePanel, "Sol ışık şeridi", -137, 262, 125, 3, Cyan);
            Box(homePanel, "Sağ ışık şeridi", 137, 262, 125, 3, Orange);
            Picture(homePanel, "Hit the Road Dude", art[(int)FighterKind.Road][3], -114, 108, 292, 243);
            RawImage doge = Picture(homePanel, "Swole Doge", art[(int)FighterKind.Doge][3], 115, 108, 292, 243);
            doge.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            Label(homePanel, "VS", 0, 112, 77, 44, 22, Paper, bold: true);

            for (int i = 0; i < 2; i++)
            {
                FighterKind fighter = (FighterKind)i;
                float x = i == 0 ? -129f : 129f;
                Button choice = MakeButton(homePanel, FighterName(fighter), x, -133, 234, 82,
                    i == 0 ? Cyan : Orange, () => ChooseFighter(fighter), out Text title);
                title.fontSize = 16;
                title.rectTransform.anchoredPosition = Vector2.up * 12f;
                homeFighterBackgrounds[i] = (Image)choice.targetGraphic;
                homeFighterLevels[i] = Label(choice.transform, "", 0, -19, 208, 23, 15, Paper);
            }

            homeRecord = Label(homePanel, "", 0, -198, 465, 27, 15, Muted);
            MakeButton(homePanel, "DÖVÜŞE BAŞLA", 0, -280, 486, 88, Cyan, () => StartRound(progress.Selected), out _);
            MakeButton(homePanel, "KASA", -126, -387, 231, 73, Gold, ShowChest, out _);
            MakeButton(homePanel, "KOLEKSİYON", 126, -387, 231, 73, Cyan, ShowCollection, out _);
        }

        private void BuildChest()
        {
            chestPanel = Place(root, "Kasa ekranı", 0, 0, 540, 960);
            Picture(chestPanel, "Kasa arka planı", LoadTexture("Arena"), 0, 86, 540, 540);
            Box(chestPanel, "Koyu arka plan", 0, 86, 540, 540, new Color32(10, 14, 20, 196));
            chestLight = Picture(chestPanel, "Kasa parlaması", flash, 0, 33, 350, 350);
            chestArt = Picture(chestPanel, "Ekipman kasası", closedChest, 0, -28, 466, 380);
            chestCard = Box(chestPanel, "Kasa kartı", 0, 165, 201, 217, Metal);
            Box(chestCard, "Kart çerçevesi", 0, 106, 201, 4, Gold);
            cardPortrait = Picture(chestCard, "Dövüşçü portresi", portraits[0], 0, 21, 100, 139);
            cardName = Label(chestCard, "", 0, -63, 188, 27, 16, Paper, bold: true);
            cardRarity = Label(chestCard, "", 0, -91, 188, 21, 14, Gold, bold: true);
            chestInfo = Label(chestPanel, "", 0, -245, 486, 74, 19, Muted);
            chestAction = MakeButton(chestPanel, "", 0, -360, 486, 87, Gold, ChestAction, out chestLabel);
        }

        private void BuildCollection()
        {
            collectionPanel = Place(root, "Koleksiyon ekranı", 0, 0, 540, 960);
            for (int i = 0; i < 2; i++)
            {
                FighterKind fighter = (FighterKind)i;
                float x = i == 0 ? -128f : 128f;
                Color accent = i == 0 ? Cyan : Orange;
                Button item = MakeButton(collectionPanel, FighterName(fighter), x, 179, 230, 287, accent,
                    () => { inspected = fighter; RefreshCollection(); }, out Text title);
                title.fontSize = 16;
                title.rectTransform.anchoredPosition = Vector2.down * 76f;
                Picture(item.transform, "Portre", portraits[i], 0, 34, 117, 163);
                collectionCounts[i] = Label(item.transform, "", 0, -116, 217, 24, 15, Muted);
                collectionBackgrounds[i] = (Image)item.targetGraphic;
            }

            var details = Box(collectionPanel, "Seviye bilgisi", 0, -120, 486, 224, Panel);
            collectionTitle = Label(details, "", 0, 76, 440, 34, 21, Paper, bold: true);
            collectionStats = Label(details, "", 0, 19, 440, 50, 19, Paper);
            collectionCost = Label(details, "", 0, -49, 446, 34, 16, Muted);
            cardMeter = MakeMeter(details, -86, 386, 8, Cyan);
            upgrade = MakeButton(collectionPanel, "YÜKSELT", 0, -291, 486, 83, Gold,
                UpgradeFighter, out upgradeLabel);
            MakeButton(collectionPanel, "DÖVÜŞÇÜYÜ SEÇ", 0, -389, 486, 65, Cyan,
                () => { ChooseFighter(inspected); GoHome(preserveNotice: true); }, out _);
        }

        private void UpdateShell(float dt)
        {
            if (noticeRemaining > 0f)
            {
                noticeRemaining = Mathf.Max(0f, noticeRemaining - dt);
                if (noticeRemaining == 0f)
                    hubMessage.text = "";
            }
            if (page != ScreenPage.Chest || progress.PendingCard is null || chestElapsed >= 0.86f)
                return;

            chestElapsed += dt;
            DrawChest();
        }

        private void GoHome() => GoHome(preserveNotice: false);

        private void GoHome(bool preserveNotice)
        {
            voice.Stop();
            impacts.Stop();
            ShowPage(ScreenPage.Home, !preserveNotice);
            RefreshHome();
        }

        private void ShowChest()
        {
            ShowPage(ScreenPage.Chest);
            chestElapsed = 2f;
            chestSoundPlayed = true;
            DrawChest();
        }

        private void ShowCollection()
        {
            inspected = progress.Selected;
            ShowPage(ScreenPage.Collection);
            RefreshCollection();
        }

        private void ShowPage(ScreenPage next, bool clearNotice = true)
        {
            page = next;
            homePanel.gameObject.SetActive(next == ScreenPage.Home);
            chestPanel.gameObject.SetActive(next == ScreenPage.Chest);
            collectionPanel.gameObject.SetActive(next == ScreenPage.Collection);
            arenaPanel.gameObject.SetActive(next == ScreenPage.Arena);
            hubHeader.gameObject.SetActive(next != ScreenPage.Arena);
            back.gameObject.SetActive(next is ScreenPage.Chest or ScreenPage.Collection);
            pageTitle.text = next == ScreenPage.Home ? "FIGHT OF MEMES" : next == ScreenPage.Chest ? "KASA" : "KOLEKSİYON";
            wallet.text = $"{progress.Gold} ALTIN";
            if (clearNotice)
            {
                noticeRemaining = 0f;
                hubMessage.text = "";
            }
        }

        private void ChooseFighter(FighterKind fighter)
        {
            if (!progress.Select(fighter))
                Notify("Dövüşçü seçimi kaydedilemedi.");
            RefreshHome();
        }

        private void RefreshHome()
        {
            homeRecord.text = $"{progress.Matches} maç  ·  {progress.Wins} galibiyet";
            for (int i = 0; i < 2; i++)
            {
                FighterKind fighter = (FighterKind)i;
                bool selected = progress.Selected == fighter;
                homeFighterLevels[i].text = selected ? $"Seçili · Seviye {progress.Level(fighter)}" : $"Seviye {progress.Level(fighter)}";
                homeFighterBackgrounds[i].color = selected ? Metal : Panel;
            }
        }

        private void ChestAction()
        {
            if (progress.PendingCard is not null)
            {
                if (progress.AcknowledgeChest())
                    GoHome();
                else
                    Notify("Kasa sonucu kaydedilemedi. Tekrar dene.");
                return;
            }

            if (!progress.OpenChest(UnityEngine.Random.value))
            {
                Notify("Kasa açılamadı. Altını kontrol edip tekrar dene.");
                return;
            }

            wallet.text = $"{progress.Gold} ALTIN";
            chestElapsed = 0f;
            chestSoundPlayed = false;
            DrawChest();
        }

        private void DrawChest()
        {
            FighterKind? pending = progress.PendingCard;
            bool reveal = pending.HasValue && chestElapsed >= 0.45f;
            float burst = pending.HasValue ? Mathf.Clamp01(1f - Mathf.Abs(chestElapsed - 0.48f) * 2.6f) : 0f;
            chestArt.texture = reveal ? openedChest : closedChest;
            float rattle = pending.HasValue && !reveal ? Mathf.Sin(chestElapsed * 69f) * 6f : 0f;
            chestArt.rectTransform.localEulerAngles = new Vector3(0f, 0f, rattle);
            chestLight.color = WithAlpha(Gold, burst * 0.82f);
            chestLight.rectTransform.localScale = Vector3.one * (0.7f + burst * 0.45f);
            chestCard.gameObject.SetActive(reveal);

            if (reveal && pending is { } fighter)
            {
                float t = Mathf.Clamp01((chestElapsed - 0.45f) / 0.4f);
                chestCard.anchoredPosition = new Vector2(0f, 178f - (1f - t) * (1f - t) * 132f);
                chestCard.localScale = Vector3.one * Mathf.Lerp(0.64f, 1f, t);
                cardPortrait.texture = portraits[(int)fighter];
                cardName.text = FighterName(fighter);
                cardRarity.text = fighter == FighterKind.Doge ? "NADİR · +1 KART" : "SIRADAN · +1 KART";
                if (!chestSoundPlayed)
                {
                    chestSoundPlayed = true;
                    Play(readySound, 0.72f);
                }
            }

            if (pending.HasValue)
            {
                chestInfo.text = reveal ? "Kart koleksiyona eklendi." : "Kasa açılıyor…";
                chestLabel.text = "DEVAM ET";
                chestAction.interactable = chestElapsed >= 0.85f;
                return;
            }

            chestInfo.text = progress.ChestsOpened == 0
                ? "İlk kasa Swole Doge kartı verir."
                : "%70 Hit the Road Dude · %30 Swole Doge";
            int missing = GameProgress.ChestPrice - progress.Gold;
            chestLabel.text = missing > 0 ? $"{missing} ALTIN EKSİK" : $"KASA AÇ  ·  {GameProgress.ChestPrice} ALTIN";
            chestAction.interactable = missing <= 0;
        }

        private void RefreshCollection()
        {
            for (int i = 0; i < 2; i++)
            {
                FighterKind fighter = (FighterKind)i;
                string rarity = fighter == FighterKind.Road ? "Sıradan" : "Nadir";
                collectionCounts[i].text = $"{rarity} · {progress.Cards(fighter)} kart";
                collectionBackgrounds[i].color = inspected == fighter ? Metal : Panel;
            }

            int level = progress.Level(inspected);
            bool maximum = level == GameProgress.MaxLevel;
            int next = maximum ? level : level + 1;
            int health = Fighter.HealthAt(inspected, level);
            int damage = Fighter.DamageAt(Move.For(inspected, MoveKind.Strike).Damage, level);
            collectionTitle.text = $"{FighterName(inspected)} · SEVİYE {level}";
            collectionStats.text = maximum ? $"Can {health}       Vuruş {damage}" :
                $"Can {health} → {Fighter.HealthAt(inspected, next)}       Vuruş {damage} → {damage + 1}";
            int needed = progress.UpgradeCards(inspected);
            int cards = progress.Cards(inspected);
            collectionCost.text = maximum ? "En yüksek seviye" : $"{cards}/{needed} kart · {progress.UpgradeGold(inspected)} altın";
            SetFill(cardMeter, 386f, maximum ? 1f : Mathf.Clamp01((float)cards / needed));
            upgrade.interactable = progress.CanUpgrade(inspected);
            upgradeLabel.text = maximum ? "SEVİYE TAMAM" : "YÜKSELT";
        }

        private void UpgradeFighter()
        {
            if (!progress.Upgrade(inspected))
            {
                Notify("Yükseltme kaydedilemedi. Tekrar dene.");
                return;
            }

            wallet.text = $"{progress.Gold} ALTIN";
            RefreshCollection();
            Play(readySound, 0.62f);
            Notify("Seviye yükseldi.");
        }

        private void Notify(string text)
        {
            noticeRemaining = 2.8f;
            hubMessage.text = text;
        }

        private static string FighterName(FighterKind fighter) =>
            fighter == FighterKind.Road ? "HIT THE ROAD DUDE" : "SWOLE DOGE";
    }
}
