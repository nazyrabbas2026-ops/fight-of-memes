using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FightOfMemes.Tests
{
    public sealed class ArenaFlowTests
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private string directory;
        private float previousScale;

        [SetUp]
        public void SetUp()
        {
            previousScale = Time.timeScale;
            directory = Path.Combine(Path.GetTempPath(), "FightOfMemesTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = previousScale;
            foreach (string file in Directory.EnumerateFiles(directory))
                File.Delete(file);
            Directory.Delete(directory);
        }

        [UnityTest]
        public IEnumerator MainMenuMatchRewardsAndChestSurviveReload()
        {
            yield return SceneManager.LoadSceneAsync("Arena");
            ArenaDemo game = UnityEngine.Object.FindAnyObjectByType<ArenaDemo>();
            Assert.That(game, Is.Not.Null);
            string path = Path.Combine(directory, "playmode.json");
            var progress = new GameProgress(path);
            typeof(ArenaDemo).GetField("progress", PrivateInstance).SetValue(game, progress);
            typeof(ArenaDemo).GetMethod("GoHome", PrivateInstance, null, Type.EmptyTypes, null).Invoke(game, null);
            Duel duel = Field<Duel>(game, "duel");
            Button chestAction = Field<Button>(game, "chestAction");
            Time.timeScale = 6f;

            Assert.That(Wallet(), Is.EqualTo("60 ALTIN"));
            NamedButton("KASA").onClick.Invoke();
            Assert.That(chestAction.interactable, Is.False);
            NamedButton("GERİ").onClick.Invoke();

            for (int match = 1; match <= 3; match++)
            {
                NamedButton("DÖVÜŞE BAŞLA").onClick.Invoke();
                Assert.That(duel.Phase, Is.EqualTo(MatchPhase.Ready));
                duel.Player.Receive(duel.Player.MaxHealth, Vector2.zero);
                yield return Until(() => GameObject.Find("ANA SAYFA") != null);
                Assert.That(progress.Matches, Is.EqualTo(match));
                Assert.That(progress.Gold, Is.EqualTo(60 + 15 * match));
                NamedButton("ANA SAYFA").onClick.Invoke();
            }

            Assert.That(Wallet(), Is.EqualTo("105 ALTIN"));
            NamedButton("KASA").onClick.Invoke();
            Assert.That(chestAction.interactable, Is.True);
            chestAction.onClick.Invoke();
            Assert.That(chestAction.interactable, Is.False);
            yield return Until(() => chestAction.interactable);
            Assert.That(GameObject.Find("Kasa kartı"), Is.Not.Null);
            Assert.That(Wallet(), Is.EqualTo("5 ALTIN"));
            Assert.That(new GameProgress(path).PendingCard, Is.EqualTo(FighterKind.Doge));
            chestAction.onClick.Invoke();

            NamedButton("KOLEKSİYON").onClick.Invoke();
            Assert.That(Field<Button>(game, "upgrade").interactable, Is.False);
            var loaded = new GameProgress(path);
            Assert.That(loaded.Gold, Is.EqualTo(5));
            Assert.That(loaded.PendingCard, Is.Null);
            Assert.That(loaded.Cards(FighterKind.Doge), Is.EqualTo(1));
            Assert.That(loaded.Matches, Is.EqualTo(3));
        }

        private static IEnumerator Until(Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 8f;
            while (!condition() && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(condition(), Is.True, "Ekran beklenen duruma geçmedi.");
        }

        private static T Field<T>(ArenaDemo game, string name) =>
            (T)typeof(ArenaDemo).GetField(name, PrivateInstance).GetValue(game);

        private static Button NamedButton(string name) => GameObject.Find(name).GetComponent<Button>();

        private static string Wallet() => GameObject.Find("Altın cüzdanı").GetComponentInChildren<Text>().text;
    }
}
