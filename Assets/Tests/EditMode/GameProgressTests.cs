using System;
using System.IO;
using NUnit.Framework;

namespace FightOfMemes.Tests
{
    public sealed class GameProgressTests
    {
        private string folder, savePath;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "FightOfMemesTests", Guid.NewGuid().ToString("N"));
            savePath = Path.Combine(folder, "profile.json");
            Directory.CreateDirectory(folder);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (string file in Directory.EnumerateFiles(folder))
                File.Delete(file);
            if (Directory.Exists(savePath))
                Directory.Delete(savePath);
            Directory.Delete(folder);
        }

        [Test]
        public void MatchRewardsAndSelectionPersist()
        {
            var profile = new GameProgress(savePath);
            Assert.That(profile.Gold, Is.EqualTo(60));
            Assert.That(profile.Award(MatchOutcome.Win), Is.True);
            Assert.That(profile.Award(MatchOutcome.Draw), Is.True);
            Assert.That(profile.Award(MatchOutcome.Loss), Is.True);
            Assert.That(profile.Select(FighterKind.Doge), Is.True);

            var loaded = new GameProgress(savePath);
            Assert.That(loaded.Gold, Is.EqualTo(150));
            Assert.That(loaded.Matches, Is.EqualTo(3));
            Assert.That(loaded.Wins, Is.EqualTo(1));
            Assert.That(loaded.Selected, Is.EqualTo(FighterKind.Doge));
        }

        [Test]
        public void FirstChestGrantsDogeAndRemainsClaimableAcrossRestart()
        {
            var profile = new GameProgress(savePath);
            Assert.That(profile.OpenChest(0f), Is.False);
            Assert.That(profile.Award(MatchOutcome.Win), Is.True);
            Assert.That(profile.OpenChest(0f), Is.True);
            var loaded = new GameProgress(savePath);
            Assert.That(loaded.Gold, Is.EqualTo(10));
            Assert.That(loaded.PendingCard, Is.EqualTo(FighterKind.Doge));
            Assert.That(loaded.Cards(FighterKind.Doge), Is.EqualTo(1));
            Assert.That(loaded.ChestsOpened, Is.EqualTo(1));
            Assert.That(loaded.Award(MatchOutcome.Win), Is.True);
            Assert.That(loaded.Award(MatchOutcome.Win), Is.True);
            Assert.That(loaded.OpenChest(1f), Is.False);
            Assert.That(loaded.AcknowledgeChest(), Is.True);

            var after = new GameProgress(savePath);
            Assert.That(after.PendingCard, Is.Null);
            Assert.That(after.Gold, Is.EqualTo(110));
            Assert.That(after.Cards(FighterKind.Doge), Is.EqualTo(1));
            Assert.That(after.OpenChest(0f), Is.True);
            Assert.That(after.PendingCard, Is.EqualTo(FighterKind.Road));
            Assert.That(after.Cards(FighterKind.Road), Is.EqualTo(1));
        }

        [Test]
        public void LevelUpSpendsTheExactCardsAndGold()
        {
            var profile = new GameProgress(savePath);
            for (int i = 0; i < 4; i++)
                Assert.That(profile.Award(MatchOutcome.Win), Is.True);
            Assert.That(profile.Upgrade(FighterKind.Doge), Is.False);
            Assert.That(profile.OpenChest(0f), Is.True);
            Assert.That(profile.AcknowledgeChest(), Is.True);
            Assert.That(profile.OpenChest(GameProgress.RoadChestOdds), Is.True);
            Assert.That(profile.AcknowledgeChest(), Is.True);

            Assert.That(profile.Upgrade(FighterKind.Doge), Is.True);
            Assert.That(profile.Upgrade(FighterKind.Doge), Is.False);
            var loaded = new GameProgress(savePath);
            Assert.That(loaded.Gold, Is.EqualTo(10));
            Assert.That(loaded.Cards(FighterKind.Doge), Is.Zero);
            Assert.That(loaded.Level(FighterKind.Doge), Is.EqualTo(2));
            Assert.That(loaded.Level(FighterKind.Road), Is.EqualTo(1));
        }

        [Test]
        public void DamagedMainFileUsesPreviousSave()
        {
            var profile = new GameProgress(savePath);
            Assert.That(profile.Award(MatchOutcome.Win), Is.True);
            Assert.That(profile.Award(MatchOutcome.Draw), Is.True);
            File.WriteAllText(savePath, "invalid-json");
            var restored = new GameProgress(savePath);
            Assert.That(restored.Gold, Is.EqualTo(110));
            Assert.That(restored.Matches, Is.EqualTo(1));
        }

        [Test]
        public void FailedSaveDoesNotMutateWallet()
        {
            Directory.CreateDirectory(savePath);
            var profile = new GameProgress(savePath);
            Assert.That(profile.Award(MatchOutcome.Win), Is.False);
            Assert.That(profile.Gold, Is.EqualTo(60));
            Assert.That(profile.Matches, Is.Zero);
        }
    }
}
