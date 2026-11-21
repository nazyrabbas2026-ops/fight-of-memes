using System;
using System.IO;
using UnityEngine;

namespace FightOfMemes
{
    internal enum MatchOutcome { Win, Draw, Loss }

    internal sealed class GameProgress
    {
        internal const int ChestPrice = 100;
        internal const int MaxLevel = 5;
        internal const int InitialGold = 60;
        internal const float RoadChestOdds = 0.70f;

        private const int MaxCounter = 999999;
        private readonly string savePath;
        private Profile data;

        internal GameProgress(string savePath)
        {
            this.savePath = savePath;
            data = Read(savePath) ?? Read(savePath + ".bak") ?? new Profile();
        }

        internal int Gold => data.gold;
        internal int ChestsOpened => data.chests;
        internal int Matches => data.matches;
        internal int Wins => data.wins;
        internal FighterKind Selected => (FighterKind)data.selected;
        internal FighterKind? PendingCard => data.pendingCard < 0 ? null : (FighterKind)data.pendingCard;

        internal int Cards(FighterKind fighter) => fighter == FighterKind.Road ? data.roadCards : data.dogeCards;
        internal int Level(FighterKind fighter) => fighter == FighterKind.Road ? data.roadLevel : data.dogeLevel;
        internal int UpgradeCards(FighterKind fighter) => Level(fighter) + 1;
        internal int UpgradeGold(FighterKind fighter) => Level(fighter) * 50;

        internal static int Reward(MatchOutcome outcome) => outcome switch
        {
            MatchOutcome.Win => 50,
            MatchOutcome.Draw => 25,
            _ => 15,
        };

        internal bool Select(FighterKind fighter)
        {
            if (Selected == fighter)
                return true;

            Profile next = data.Copy();
            next.selected = (int)fighter;
            return Commit(next);
        }

        internal bool Award(MatchOutcome outcome)
        {
            Profile next = data.Copy();
            next.gold = Add(next.gold, Reward(outcome));
            next.matches = Add(next.matches, 1);
            if (outcome == MatchOutcome.Win)
                next.wins = Add(next.wins, 1);
            return Commit(next);
        }

        internal bool OpenChest(float roll)
        {
            if (Gold < ChestPrice || PendingCard is not null)
                return false;

            FighterKind fighter = ChestsOpened == 0 || roll >= RoadChestOdds ? FighterKind.Doge : FighterKind.Road;
            Profile next = data.Copy();
            next.gold -= ChestPrice;
            next.chests = Add(next.chests, 1);
            next.pendingCard = (int)fighter;
            if (fighter == FighterKind.Road)
                next.roadCards = Add(next.roadCards, 1);
            else
                next.dogeCards = Add(next.dogeCards, 1);
            return Commit(next);
        }

        internal bool AcknowledgeChest()
        {
            if (PendingCard is null)
                return true;

            Profile next = data.Copy();
            next.pendingCard = -1;
            return Commit(next);
        }

        internal bool CanUpgrade(FighterKind fighter) =>
            Level(fighter) < MaxLevel && Cards(fighter) >= UpgradeCards(fighter) && Gold >= UpgradeGold(fighter);

        internal bool Upgrade(FighterKind fighter)
        {
            if (!CanUpgrade(fighter))
                return false;

            Profile next = data.Copy();
            next.gold -= UpgradeGold(fighter);
            if (fighter == FighterKind.Road)
            {
                next.roadCards -= UpgradeCards(fighter);
                next.roadLevel++;
            }
            else
            {
                next.dogeCards -= UpgradeCards(fighter);
                next.dogeLevel++;
            }
            return Commit(next);
        }

        private bool Commit(Profile next)
        {
            string temporary = savePath + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(savePath));
                File.WriteAllText(temporary, JsonUtility.ToJson(next, true));
                if (File.Exists(savePath))
                    File.Replace(temporary, savePath, savePath + ".bak");
                else
                    File.Move(temporary, savePath);
                data = next;
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private static Profile Read(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                Profile found = JsonUtility.FromJson<Profile>(File.ReadAllText(path));
                return found is { version: 1 } && found.gold >= 0 &&
                    found.roadLevel is >= 1 and <= MaxLevel && found.dogeLevel is >= 1 and <= MaxLevel &&
                    found.roadCards >= 0 && found.dogeCards >= 0 && found.chests >= 0 &&
                    found.matches >= found.wins && found.wins >= 0 &&
                    found.selected is 0 or 1 && found.pendingCard is >= -1 and <= 1
                    ? found
                    : null;
            }
            catch (IOException) { return null; }
            catch (ArgumentException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        private static int Add(int value, int amount) => (int)Math.Min(MaxCounter, (long)value + amount);

        [Serializable]
        private sealed class Profile
        {
            public int version = 1;
            public int gold = InitialGold;
            public int roadLevel = 1;
            public int dogeLevel = 1;
            public int roadCards;
            public int dogeCards;
            public int selected;
            public int pendingCard = -1;
            public int chests;
            public int matches;
            public int wins;

            internal Profile Copy() => (Profile)MemberwiseClone();
        }
    }
}
