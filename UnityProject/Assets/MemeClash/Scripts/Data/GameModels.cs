using System;
using System.Collections.Generic;
using UnityEngine;

namespace MemeClash.Data
{
    public enum Rarity { Common, Rare, Epic, Legendary, Mythic }
    public enum CrateType { Wooden, Golden, Epic, Legendary, Mythic }
    public enum SkillId { HandShoveBlast, HitTheRoadTruck, DogeMegaFist, WhatTheDogDoinOra, CayciHotTea, CayciTrayTornado, GebesBanaAnlat, GebesKaplumbagaUlt, BroomSweep, BroomSlamUlt, ArifFourElements, ArifUfoAbductUlt }
    public enum ArenaStyle { OctagonCage, WrestlingRing, IceRink, SoccerPitch }
    public enum CombatRangeClass { Melee, Ranged }

    [Serializable]
    public class SkillConfig
    {
        public SkillId id;
        public string name;
        public string shortName;
        public string description;
        public string callout;
        public float cooldown;
        public Color accentColor;
    }

    [Serializable]
    public class FighterConfig
    {
        public string id;
        public string displayName;
        public string subtitle;
        public Rarity rarity;
        public string memeQuote;
        public string resourcePath;
        public Color accentColor;
        public string passiveName;
        public string passiveDesc;

        public int baseHp;
        public int baseAtk;
        public int baseDef;
        public float moveSpeed;
        public float critChance;
        public CombatRangeClass rangeClass;
        public float attackRange;
        public string rangeLabel;

        public SkillConfig skill1;
        public SkillConfig skill2;

        public void GetLeveledStats(int level, int levelCap, out int hp, out int atk, out int def, out float crit, out float spd, out int effLvl)
        {
            effLvl = levelCap > 0 ? Mathf.Min(level, levelCap) : level;
            effLvl = Mathf.Max(1, effLvl);
            float mult = 1f + (effLvl - 1) * 0.085f;
            hp = Mathf.RoundToInt(baseHp * mult);
            atk = Mathf.RoundToInt(baseAtk * mult);
            def = Mathf.RoundToInt(baseDef * (1f + (effLvl - 1) * 0.04f));
            crit = Mathf.Min(0.50f, critChance + (effLvl - 1) * 0.012f);
            spd = Mathf.Min(2.75f, moveSpeed + (effLvl - 1) * 0.04f);
        }
    }

    [Serializable]
    public class OctagonArenaConfig
    {
        public string id;
        public int index;
        public string displayName;
        public string subtitle;
        public ArenaStyle style;
        public int minTrophies;
        public int levelCap;
        public Color bgColor;
        public Color accentColor;
        public int rewardCoins;
        public int rewardGems;
        public CrateType rewardCrate;
    }

    [Serializable]
    public class CrateConfig
    {
        public CrateType type;
        public string displayName;
        public string shortTag;
        public string description;
        public int coinCost;
        public int gemCost;
        public int cardDrops;
        public int goldMin;
        public int goldMax;
        public float gemChance;
        public Color themeColor;
        public float[] rarityWeights;
    }

    [Serializable]
    public class CardProgress
    {
        public string fighterId;
        public int level = 1;
        public int cards = 2;
        public int wins = 0;
    }

    [Serializable]
    public class CrateSlotData
    {
        public bool hasCrate;
        public CrateType crateType;
    }

    [Serializable]
    public class SaveData
    {
        public string playerName = "MemeKrali";
        public int coins = 360;
        public int gems = 70;
        public int trophies = 0;
        public int bestTrophies = 0;
        public int currentStage = 1;
        public string selectedFighterId = "road_uncle";
        public string selectedArenaId = "octagon_cage";
        public int pityEpic = 0;
        public int pityLegendary = 0;
        public int totalWins = 0;
        public int totalMatches = 0;
        public int cratesOpened = 0;
        public bool soundEnabled = true;
        public bool musicEnabled = true;
        public List<CardProgress> collection = new List<CardProgress>();
        public List<CrateSlotData> crateSlots = new List<CrateSlotData>();
        public List<string> claimedArenas = new List<string>();
    }

    public static class GameCatalog
    {
        public const int MaxCardLevel = 13;
        public static readonly int[] CardsRequired = { 2, 4, 8, 14, 22, 34, 50, 70, 95, 125, 160, 200 };
        public static readonly int[] UpgradeCoinCost = { 40, 85, 150, 240, 360, 520, 720, 960, 1250, 1600, 2000, 2500 };

        public static Color GetRarityColor(Rarity r)
        {
            switch (r)
            {
                case Rarity.Common: return new Color(0.76f, 0.82f, 0.89f);
                case Rarity.Rare: return new Color(0.22f, 0.74f, 0.97f);
                case Rarity.Epic: return new Color(0.75f, 0.52f, 0.99f);
                case Rarity.Legendary: return new Color(0.98f, 0.75f, 0.14f);
                case Rarity.Mythic: return new Color(0.96f, 0.45f, 0.71f);
                default: return Color.white;
            }
        }

        public static string GetRarityLabel(Rarity r)
        {
            switch (r)
            {
                case Rarity.Common: return "SIRADAN";
                case Rarity.Rare: return "NADİR";
                case Rarity.Epic: return "DESTANSI";
                case Rarity.Legendary: return "EFSANEVİ";
                case Rarity.Mythic: return "MİTİK";
                default: return "SIRADAN";
            }
        }

        public static readonly FighterConfig[] Fighters =
        {
            new FighterConfig
            {
                id = "road_uncle",
                displayName = "Hit The Road Amca",
                subtitle = "Private Property!",
                rarity = Rarity.Epic,
                memeQuote = "\"Hit the road, dude! This is private property!\"",
                resourcePath = "Fighters/road_uncle",
                accentColor = new Color(0.98f, 0.52f, 0.14f),
                passiveName = "Özel Mülk Geri Tepmesi",
                passiveDesc = "El itişi rakibi duvara savurursa ekstra Duvar Çarpması hasarı ve kısa sersemleme verir!",
                baseHp = 275,
                baseAtk = 23,
                baseDef = 15,
                moveSpeed = 2.05f,
                critChance = 0.18f,
                rangeClass = CombatRangeClass.Melee,
                attackRange = 2.75f,
                rangeLabel = "YAKINCI (2.8m)",
                skill1 = new SkillConfig
                {
                    id = SkillId.HandShoveBlast,
                    name = "Git Buradan! (El İtişi)",
                    shortName = "EL İTİŞİ",
                    description = "Yakın menzilde (2.8m) çıplak elle sert geri tepme darbesi atar! Uzaktan basarsan ISKA gider!",
                    callout = "PRIVATE PROPERTY!",
                    cooldown = 1.65f,
                    accentColor = new Color(0.24f, 0.78f, 0.98f)
                },
                skill2 = new SkillConfig
                {
                    id = SkillId.HitTheRoadTruck,
                    name = "Hit The Road, Dude!",
                    shortName = "HIT THE ROAD!",
                    description = "Yatay kırmızı-altın Pikap Şeridi açılır, ardından 'Hit the road, dude!' ile Beyaz GMC Pikap o hattan geçer!",
                    callout = "HIT THE ROAD, DUDE!",
                    cooldown = 11.2f,
                    accentColor = new Color(1.00f, 0.78f, 0.14f)
                }
            },
            new FighterConfig
            {
                id = "swole_doge",
                displayName = "Swole Doge",
                subtitle = "What The Dog Doin?!",
                rarity = Rarity.Legendary,
                memeQuote = "\"Much muscle. Very punch. Wow.\"",
                resourcePath = "Fighters/swole_doge",
                accentColor = new Color(1.00f, 0.76f, 0.14f),
                passiveName = "Altın Kas Öfkesi",
                passiveDesc = "Kritik yumrukları VINE BOOM ile patlar; ulti sırasında 3sn Altın Süper Aura ve hız kazanır!",
                baseHp = 295,
                baseAtk = 22,
                baseDef = 17,
                moveSpeed = 2.28f,
                critChance = 0.22f,
                rangeClass = CombatRangeClass.Melee,
                attackRange = 2.55f,
                rangeLabel = "YAKINCI (2.6m)",
                skill1 = new SkillConfig
                {
                    id = SkillId.DogeMegaFist,
                    name = "Kaslı Yumruk",
                    shortName = "KASLI YUMRUK",
                    description = "Yakın menzilde (2.6m) dev eldivenli kaslı yumruk indirir (kritikte VINE BOOM)! Uzaktan basarsan ISKA gider!",
                    callout = "MUCH PUNCH!",
                    cooldown = 1.50f,
                    accentColor = new Color(0.98f, 0.62f, 0.12f)
                },
                skill2 = new SkillConfig
                {
                    id = SkillId.WhatTheDogDoinOra,
                    name = "What The Dog Doin?! (ORA ORA!)",
                    shortName = "ORA ORA ULTİ!",
                    description = "Geniş altın yumruk konisi kilitlenir, ardından 'ORA ORA!' ile o alana 5 dev yumruk + VINE BOOM yağar!",
                    callout = "WHAT THE DOG DOIN?!",
                    cooldown = 11.6f,
                    accentColor = new Color(0.98f, 0.34f, 0.24f)
                }
            },
            new FighterConfig
            {
                id = "cayci_reis",
                displayName = "Çaycı Hüseyin",
                subtitle = "ÇAYLARRR!! & Ölümsüz",
                rarity = Rarity.Legendary,
                memeQuote = "\"ÇAYLARRR!! Merak etmeyin, yine ölmedim!\"",
                resourcePath = "Fighters/cayci_reis",
                accentColor = new Color(0.95f, 0.22f, 0.18f),
                passiveName = "Yine Ölmedi! (Dirilme)",
                passiveDesc = "Round başına 1 kez canı 0'a inince ölmez — Undertaker çanı çalar, %22 canla dirilip 3 çay fırlatır!",
                baseHp = 255,
                baseAtk = 22,
                baseDef = 13,
                moveSpeed = 2.30f,
                critChance = 0.20f,
                rangeClass = CombatRangeClass.Ranged,
                attackRange = 6.40f,
                rangeLabel = "UZAKÇI (6.4m)",
                skill1 = new SkillConfig
                {
                    id = SkillId.CayciHotTea,
                    name = "Kaynar İnce Belli Çay",
                    shortName = "KAYNAR ÇAY",
                    description = "Uzak menzilli düz hat atışı! Buharı tüten çay bardağı fırlatır — yanlış açıyla atarsan ISKA gider!",
                    callout = "ÇAYLAR!",
                    cooldown = 1.58f,
                    accentColor = new Color(0.96f, 0.36f, 0.14f)
                },
                skill2 = new SkillConfig
                {
                    id = SkillId.CayciTrayTornado,
                    name = "ÇAYLARRR!! Tepsi Bombası",
                    shortName = "ÇAYLARRR!!",
                    description = "Önce tepsinin düşeceği hedef çemberi ve atış yolu çıkar, ardından dev tepsi o alana inip 6 çay patlatır!",
                    callout = "ÇAYLARRR!!",
                    cooldown = 11.4f,
                    accentColor = new Color(1.00f, 0.68f, 0.12f)
                }
            },
            new FighterConfig
            {
                id = "gebes_kaplumbaga",
                displayName = "Gebeş Kaplumbağa",
                subtitle = "Bana Anlat!!",
                rarity = Rarity.Epic,
                memeQuote = "\"Bana anlat! Bana anlat! GEBEŞ KAPLUMBAĞA!!\"",
                resourcePath = "Fighters/gebes_kaplumbaga",
                accentColor = new Color(0.24f, 0.88f, 0.44f),
                passiveName = "Sokak Röportajı Baskısı",
                passiveDesc = "'Bana anlat!' mikrofon şoku rakibi geri savurur; ulti gökten dev Gebeş Kaplumbağa indirip yeri sarsar!",
                baseHp = 280,
                baseAtk = 23,
                baseDef = 15,
                moveSpeed = 2.18f,
                critChance = 0.21f,
                rangeClass = CombatRangeClass.Ranged,
                attackRange = 5.40f,
                rangeLabel = "UZAKÇI (5.4m)",
                skill1 = new SkillConfig
                {
                    id = SkillId.GebesBanaAnlat,
                    name = "Bana Anlat! (Mikrofon Şoku)",
                    shortName = "BANA ANLAT!",
                    description = "Gerçek 'Bana anlat!' sesiyle sokak mikrofonu ses dalgası fırlatır (5.4m)! Rakip kaçarsa ISKA gider!",
                    callout = "BANA ANLAT!",
                    cooldown = 1.52f,
                    accentColor = new Color(0.56f, 0.42f, 0.98f)
                },
                skill2 = new SkillConfig
                {
                    id = SkillId.GebesKaplumbagaUlt,
                    name = "GEBEŞ KAPLUMBAĞA!!",
                    shortName = "GEBEŞ KAPLUMBAĞA",
                    description = "Hedef iniş dairesi belirir, ardından 'GEBEŞ KAPLUMBAĞA!!' narasıyla gökten dev kaplumbağa o alana çakılır!",
                    callout = "GEBEŞ KAPLUMBAĞA!!",
                    cooldown = 11.2f,
                    accentColor = new Color(0.22f, 0.90f, 0.46f)
                }
            },
            new FighterConfig
            {
                id = "oglum_bak_git",
                displayName = "Oğlum Bak Git",
                subtitle = "Süpürge Ustası!",
                resourcePath = "Fighters/oglum_bak_git",
                rarity = Rarity.Rare,
                memeQuote = "\"Oğlum bak git! Yemin ederim bak git, tamam mı?!\"",
                accentColor = new Color(0.98f, 0.48f, 0.10f),
                baseHp = 278,
                baseAtk = 23,
                baseDef = 16,
                moveSpeed = 2.15f,
                critChance = 0.20f,
                rangeClass = CombatRangeClass.Melee,
                attackRange = 3.20f,
                rangeLabel = "YAKINCI (3.2m)",
                passiveName = "Sabır Taştı! (Süpürge İtişi)",
                passiveDesc = "Uzun saplı sokak süpürgesi 3.2m mesafeden sertçe geri savurur; duvara çarpan rakibi sersemletir!",
                skill1 = new SkillConfig
                {
                    id = SkillId.BroomSweep,
                    name = "Oğlum Bak Git! (Süpürge Vuruşu)",
                    shortName = "SÜPÜRGE VURUŞU",
                    description = "Uzun menzilde (3.2m) ahşap sokak süpürgesini savurup rakibi geri iter! Uzaktan basarsan ISKA gider!",
                    callout = "OĞLUM BAK GİT!",
                    cooldown = 1.55f,
                    accentColor = new Color(0.20f, 0.80f, 0.86f)
                },
                skill2 = new SkillConfig
                {
                    id = SkillId.BroomSlamUlt,
                    name = "Oğlum Bak Git! (Dev Süpürge)",
                    shortName = "OĞLUM BAK GİT!",
                    description = "Turuncu hedef alanı kilitlenir, ardından 'Oğlum bak git!' narasıyla dev sokak süpürgesi inip rakibi duvara savurur!",
                    callout = "OĞLUM BAK GİT LA!!",
                    cooldown = 11.0f,
                    accentColor = new Color(0.98f, 0.50f, 0.12f)
                }
            },
            new FighterConfig
            {
                id = "arif_isik",
                displayName = "Arif Işık",
                subtitle = "Halı Kilim Travel!",
                resourcePath = "Fighters/arif_isik",
                rarity = Rarity.Legendary,
                memeQuote = "\"Ateş, su, toprak, tahta! Halı, kilim, travel!\"",
                accentColor = new Color(0.96f, 0.24f, 0.26f),
                baseHp = 268,
                baseAtk = 24,
                baseDef = 14,
                moveSpeed = 2.22f,
                critChance = 0.24f,
                rangeClass = CombatRangeClass.Ranged,
                attackRange = 5.80f,
                rangeLabel = "UZAKÇI (5.8m)",
                passiveName = "Halı Kilim Travel (Tahta Garantisi)",
                passiveDesc = "Her 3. atış garanti TAHTA! (%100 Kritik + komik tahta BONK ve ekstra geri tepme!)",
                skill1 = new SkillConfig
                {
                    id = SkillId.ArifFourElements,
                    name = "4 Element: Tahta!",
                    shortName = "4 ELEMENT!",
                    description = "5.8m menzilden Ateş, Su, Toprak veya TAHTA fırlatır! Her 3. atış garanti kritik TAHTA!",
                    callout = "ATEŞ, SU, TOPRAK, TAHTA!",
                    cooldown = 1.55f,
                    accentColor = new Color(0.24f, 0.84f, 0.98f)
                },
                skill2 = new SkillConfig
                {
                    id = SkillId.ArifUfoAbductUlt,
                    name = "Bir Cisim Yaklaşıyor!",
                    shortName = "BİR CİSİM!",
                    description = "Yeşil UFO iniş alanı kilitlenir, ardından 'Bir cisim yaklaşıyor efendim!' ile G.O.R.A. UFO ışın patlaması indirir!",
                    callout = "BİR CİSİM YAKLAŞIYOR!!",
                    cooldown = 11.2f,
                    accentColor = new Color(0.22f, 0.96f, 0.68f)
                }
            }
        };

        public static readonly OctagonArenaConfig[] Arenas =
        {
            new OctagonArenaConfig
            {
                id = "octagon_cage", index = 1,
                displayName = "Oktagon Kafes Ringi", subtitle = "8 Köşeli Şampiyonluk Kafesi",
                style = ArenaStyle.OctagonCage, minTrophies = 0, levelCap = 5,
                bgColor = new Color(0.05f, 0.08f, 0.14f), accentColor = new Color(0.98f, 0.75f, 0.14f),
                rewardCoins = 120, rewardGems = 15, rewardCrate = CrateType.Wooden
            },
            new OctagonArenaConfig
            {
                id = "wrestling_ring", index = 2,
                displayName = "Boks & Güreş Ringi", subtitle = "Klasik 3 İpli Şampiyona Ringi",
                style = ArenaStyle.WrestlingRing, minTrophies = 120, levelCap = 7,
                bgColor = new Color(0.06f, 0.08f, 0.15f), accentColor = new Color(0.94f, 0.27f, 0.27f),
                rewardCoins = 220, rewardGems = 30, rewardCrate = CrateType.Golden
            },
            new OctagonArenaConfig
            {
                id = "ice_rink", index = 3,
                displayName = "Buz Pisti Oktagonu", subtitle = "Çatlak Buz Arenası",
                style = ArenaStyle.IceRink, minTrophies = 300, levelCap = 10,
                bgColor = new Color(0.08f, 0.15f, 0.26f), accentColor = new Color(0.22f, 0.80f, 0.98f),
                rewardCoins = 350, rewardGems = 55, rewardCrate = CrateType.Epic
            },
            new OctagonArenaConfig
            {
                id = "soccer_pitch", index = 4,
                displayName = "Stadyum Yeşil Saha", subtitle = "Çizgili Derbi Arenası",
                style = ArenaStyle.SoccerPitch, minTrophies = 600, levelCap = 13,
                bgColor = new Color(0.08f, 0.12f, 0.10f), accentColor = new Color(0.22f, 0.85f, 0.42f),
                rewardCoins = 600, rewardGems = 100, rewardCrate = CrateType.Legendary
            }
        };

        public static readonly CrateConfig[] Crates =
        {
            new CrateConfig
            {
                type = CrateType.Wooden, displayName = "Tahta Oktagon Kutusu", shortTag = "TAHTA",
                description = "Hızlı başlangıç paketi — 2 kart + Altın.",
                coinCost = 80, gemCost = 0, cardDrops = 2, goldMin = 35, goldMax = 70, gemChance = 0.35f,
                themeColor = new Color(0.85f, 0.47f, 0.02f),
                rarityWeights = new[] { 55f, 30f, 12f, 2.5f, 0.5f }
            },
            new CrateConfig
            {
                type = CrateType.Golden, displayName = "Altın Kafes Sandığı", shortTag = "ALTIN",
                description = "3 kart + yüksek kart yükseltme şansı!",
                coinCost = 180, gemCost = 0, cardDrops = 3, goldMin = 75, goldMax = 140, gemChance = 0.65f,
                themeColor = new Color(0.98f, 0.75f, 0.14f),
                rarityWeights = new[] { 34f, 38f, 21f, 5.5f, 1.5f }
            },
            new CrateConfig
            {
                type = CrateType.Epic, displayName = "Viral Destansı Sandık", shortTag = "DESTANSI",
                description = "Destansı garantili 4 kartlı viral paket!",
                coinCost = 340, gemCost = 35, cardDrops = 4, goldMin = 130, goldMax = 240, gemChance = 0.85f,
                themeColor = new Color(0.66f, 0.33f, 0.97f),
                rarityWeights = new[] { 10f, 34f, 42f, 11f, 3f }
            },
            new CrateConfig
            {
                type = CrateType.Legendary, displayName = "Efsanevi Sandık", shortTag = "EFSANEVİ",
                description = "5 güçlü kart + kesin Elmas ödülü!",
                coinCost = 0, gemCost = 75, cardDrops = 5, goldMin = 240, goldMax = 420, gemChance = 1.0f,
                themeColor = new Color(0.96f, 0.62f, 0.04f),
                rarityWeights = new[] { 0f, 20f, 44f, 28f, 8f }
            },
            new CrateConfig
            {
                type = CrateType.Mythic, displayName = "Mitik Meme Sandığı", shortTag = "MİTİK",
                description = "6 kart + %18 Mitik & %42 Efsanevi ihtimali!",
                coinCost = 0, gemCost = 135, cardDrops = 6, goldMin = 380, goldMax = 620, gemChance = 1.0f,
                themeColor = new Color(0.93f, 0.29f, 0.60f),
                rarityWeights = new[] { 0f, 0f, 40f, 42f, 18f }
            }
        };

        public static FighterConfig GetFighter(string id)
        {
            foreach (var f in Fighters) if (f.id == id) return f;
            return Fighters[0];
        }

        public static OctagonArenaConfig GetArena(string id)
        {
            foreach (var a in Arenas) if (a.id == id) return a;
            return Arenas[0];
        }

        public static CrateConfig GetCrate(CrateType t)
        {
            foreach (var c in Crates) if (c.type == t) return c;
            return Crates[0];
        }

        public static int GetCardsForNextLevel(int level)
        {
            if (level >= MaxCardLevel) return 0;
            return CardsRequired[Mathf.Clamp(level - 1, 0, CardsRequired.Length - 1)];
        }

        public static int GetCoinsForNextLevel(int level)
        {
            if (level >= MaxCardLevel) return 0;
            return UpgradeCoinCost[Mathf.Clamp(level - 1, 0, UpgradeCoinCost.Length - 1)];
        }
    }
}
