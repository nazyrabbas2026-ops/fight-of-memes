using System;
using System.Collections.Generic;
using System.IO;
using MemeClash.Data;
using UnityEngine;

namespace MemeClash.Core
{
    public struct CrateDropResult
    {
        public FighterConfig fighter;
        public int amount;
    }

    public class CrateRewardBundle
    {
        public CrateConfig crate;
        public int coins;
        public int gems;
        public List<CrateDropResult> drops = new List<CrateDropResult>();
    }

    public class SaveManager
    {
        public const int EpicPityLimit = 10;
        public const int LegendaryPityLimit = 30;

        public SaveData Data { get; private set; }
        private string SavePath => Path.Combine(Application.persistentDataPath, "meme_clash_unity_save_v2.json");

        public SaveManager()
        {
            Load();
        }

        public void Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    var loaded = JsonUtility.FromJson<SaveData>(json);
                    if (loaded != null && loaded.collection != null && loaded.collection.Count > 0)
                    {
                        Data = loaded;
                        EnsureDefaults();
                        return;
                    }
                }
            }
            catch { }

            Data = CreateDefault();
            Save();
        }

        private SaveData CreateDefault()
        {
            var s = new SaveData
            {
                playerName = "MemeKrali",
                coins = 360,
                gems = 70,
                trophies = 0,
                bestTrophies = 0,
                selectedFighterId = "road_uncle",
                selectedArenaId = "octagon_cage",
                soundEnabled = true,
                musicEnabled = true
            };
            s.collection.Add(new CardProgress { fighterId = "road_uncle", level = 1, cards = 2, wins = 0 });
            s.collection.Add(new CardProgress { fighterId = "swole_doge", level = 1, cards = 2, wins = 0 });
            s.collection.Add(new CardProgress { fighterId = "cayci_reis", level = 1, cards = 2, wins = 0 });
            s.collection.Add(new CardProgress { fighterId = "gebes_kaplumbaga", level = 1, cards = 2, wins = 0 });
            s.collection.Add(new CardProgress { fighterId = "oglum_bak_git", level = 1, cards = 2, wins = 0 });
            s.collection.Add(new CardProgress { fighterId = "arif_isik", level = 1, cards = 2, wins = 0 });
            s.crateSlots.Add(new CrateSlotData { hasCrate = true, crateType = CrateType.Wooden });
            s.crateSlots.Add(new CrateSlotData { hasCrate = true, crateType = CrateType.Golden });
            s.crateSlots.Add(new CrateSlotData { hasCrate = false, crateType = CrateType.Wooden });
            s.crateSlots.Add(new CrateSlotData { hasCrate = false, crateType = CrateType.Wooden });
            return s;
        }

        private void EnsureDefaults()
        {
            if (Data.currentStage < 1) Data.currentStage = 1;
            while (Data.crateSlots.Count < 4)
                Data.crateSlots.Add(new CrateSlotData { hasCrate = false, crateType = CrateType.Wooden });

            foreach (var f in GameCatalog.Fighters)
            {
                if (GetProgress(f.id) == null)
                    Data.collection.Add(new CardProgress { fighterId = f.id, level = 1, cards = 2 });
            }

            // Ensure selected fighter & arena exist in current catalog
            bool validFighter = false;
            foreach (var f in GameCatalog.Fighters)
                if (f.id == Data.selectedFighterId) validFighter = true;
            if (!validFighter) Data.selectedFighterId = GameCatalog.Fighters[0].id;

            bool validArena = false;
            foreach (var a in GameCatalog.Arenas)
                if (a.id == Data.selectedArenaId) validArena = true;
            if (!validArena) Data.selectedArenaId = GameCatalog.Arenas[0].id;
        }

        public void Save()
        {
            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(Data, true));
            }
            catch { }
        }

        public CardProgress GetProgress(string fighterId)
        {
            foreach (var c in Data.collection)
                if (c.fighterId == fighterId) return c;
            return null;
        }

        public bool CanUpgrade(string fighterId)
        {
            var p = GetProgress(fighterId);
            if (p == null || p.level >= GameCatalog.MaxCardLevel) return false;
            return p.cards >= GameCatalog.GetCardsForNextLevel(p.level)
                && Data.coins >= GameCatalog.GetCoinsForNextLevel(p.level);
        }

        public bool TryUpgradeCard(string fighterId)
        {
            if (!CanUpgrade(fighterId)) return false;
            var p = GetProgress(fighterId);
            Data.coins -= GameCatalog.GetCoinsForNextLevel(p.level);
            p.cards -= GameCatalog.GetCardsForNextLevel(p.level);
            p.level += 1;
            Save();
            return true;
        }

        public CrateRewardBundle OpenCrate(CrateType type, bool payCoins, bool payGems, int slotIndex = -1)
        {
            var cfg = GameCatalog.GetCrate(type);
            if (payCoins && cfg.coinCost > 0) Data.coins = Mathf.Max(0, Data.coins - cfg.coinCost);
            if (payGems && cfg.gemCost > 0) Data.gems = Mathf.Max(0, Data.gems - cfg.gemCost);

            var bundle = new CrateRewardBundle
            {
                crate = cfg,
                coins = UnityEngine.Random.Range(cfg.goldMin, cfg.goldMax + 1),
                gems = UnityEngine.Random.value < cfg.gemChance ? UnityEngine.Random.Range(4, 13) : 0
            };

            Data.coins += bundle.coins;
            Data.gems += bundle.gems;

            for (int i = 0; i < cfg.cardDrops; i++)
            {
                Rarity rolled = RollRarity(cfg);
                var candidates = new List<FighterConfig>();
                foreach (var f in GameCatalog.Fighters)
                    if (f.rarity == rolled) candidates.Add(f);
                FighterConfig chosen = candidates.Count > 0
                    ? candidates[UnityEngine.Random.Range(0, candidates.Count)]
                    : GameCatalog.Fighters[UnityEngine.Random.Range(0, GameCatalog.Fighters.Length)];

                int amount = rolled >= Rarity.Legendary ? 3 : (rolled == Rarity.Epic ? 2 : UnityEngine.Random.Range(1, 3));
                var prog = GetProgress(chosen.id);
                if (prog != null) prog.cards += amount;

                bundle.drops.Add(new CrateDropResult { fighter = chosen, amount = amount });

                if (rolled >= Rarity.Legendary) { Data.pityLegendary = 0; Data.pityEpic = 0; }
                else if (rolled == Rarity.Epic) { Data.pityEpic = 0; Data.pityLegendary++; }
                else { Data.pityEpic++; Data.pityLegendary++; }
            }

            if (slotIndex >= 0 && slotIndex < Data.crateSlots.Count)
                Data.crateSlots[slotIndex].hasCrate = false;

            Data.cratesOpened++;
            Save();
            return bundle;
        }

        private Rarity RollRarity(CrateConfig cfg)
        {
            if (Data.pityLegendary + 1 >= LegendaryPityLimit)
                return UnityEngine.Random.value < 0.35f ? Rarity.Mythic : Rarity.Legendary;
            if (Data.pityEpic + 1 >= EpicPityLimit)
                return UnityEngine.Random.value < 0.3f ? Rarity.Legendary : Rarity.Epic;

            float roll = UnityEngine.Random.Range(0f, 100f);
            for (int i = 0; i < 5; i++)
            {
                roll -= cfg.rarityWeights[i];
                if (roll <= 0f) return (Rarity)i;
            }
            return Rarity.Common;
        }

        public CrateType? AwardVictoryCrate()
        {
            for (int i = 0; i < Data.crateSlots.Count; i++)
            {
                if (!Data.crateSlots[i].hasCrate)
                {
                    float r = UnityEngine.Random.value;
                    CrateType awarded = r < 0.08f ? CrateType.Legendary
                        : r < 0.25f ? CrateType.Epic
                        : r < 0.65f ? CrateType.Golden
                        : CrateType.Wooden;
                    Data.crateSlots[i].hasCrate = true;
                    Data.crateSlots[i].crateType = awarded;
                    Save();
                    return awarded;
                }
            }
            return null;
        }
    }
}
