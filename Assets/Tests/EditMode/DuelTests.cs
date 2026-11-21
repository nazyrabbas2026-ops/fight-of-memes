using NUnit.Framework;
using UnityEngine;

namespace FightOfMemes.Tests
{
    public sealed class DuelTests
    {
        private const float Tick = 1f / 60f;

        [Test]
        public void CountdownAndMovementDoNotCauseAutomaticPlayerDamage()
        {
            var duel = new Duel();
            duel.Reset(FighterKind.Road, useBot: false);
            Assert.That(duel.UseMove(duel.Player, MoveKind.Strike), Is.False);
            var startingPosition = duel.Player.Position;
            Advance(duel, 4f);
            Assert.That(duel.Phase, Is.EqualTo(MatchPhase.Fighting));
            Assert.That(Vector2.Distance(duel.Player.Position, startingPosition), Is.GreaterThan(0.10f));
            Assert.That(duel.Opponent.Health, Is.EqualTo(duel.Opponent.MaxHealth));
        }

        [Test]
        public void StrikeResolvesDamageOnImpactAndCannotBeSpammed()
        {
            Duel duel = StartDuel();
            Assert.That(duel.UseMove(duel.Player, MoveKind.Strike), Is.True);
            Assert.That(duel.UseMove(duel.Player, MoveKind.Strike), Is.False);
            Advance(duel, 0.15f);
            Assert.That(duel.Opponent.Health, Is.EqualTo(114));
            Advance(duel, 0.10f);
            Assert.That(duel.Opponent.Health, Is.EqualTo(102));
            Advance(duel, 0.25f);
            Assert.That(duel.UseMove(duel.Player, MoveKind.Strike), Is.False);
        }

        [Test]
        public void RoadUltimateUsesOriginalVoiceWindowAndPushesOnlyOnCue()
        {
            Duel duel = StartDuel();
            Assert.That(duel.UseMove(duel.Player, MoveKind.Ultimate), Is.False);
            Advance(duel, 5.5f);
            Vector2 hitFrom = duel.Player.Position;
            Assert.That(duel.UseMove(duel.Player, MoveKind.Ultimate), Is.True);
            Move ultimate = Move.For(FighterKind.Road, MoveKind.Ultimate);
            AudioClip voice = Resources.Load<AudioClip>("Fight/HitTheRoadDude");
            Assert.That(voice, Is.Not.Null);
            Assert.That(ultimate.FirstHit, Is.InRange(0.86f, 0.92f));
            Assert.That(voice.length, Is.GreaterThan(ultimate.FirstHit));
            Advance(duel, 0.81f);
            Assert.That(duel.Opponent.Health, Is.EqualTo(114));
            Vector2 positionBeforePush = duel.Opponent.Position;
            Advance(duel, 0.13f);
            Assert.That(duel.Opponent.Health, Is.EqualTo(80));
            float partialPush = Vector2.Distance(duel.Opponent.Position, positionBeforePush);
            Assert.That(partialPush, Is.GreaterThan(0.02f));
            Assert.That(duel.Opponent.Stagger, Is.GreaterThan(0f));
            Advance(duel, 0.25f);
            Assert.That(Vector2.Distance(duel.Opponent.Position, hitFrom), Is.GreaterThan(0.47f));
            Assert.That(Vector2.Distance(duel.Opponent.Position, positionBeforePush), Is.GreaterThan(partialPush));
        }

        [Test]
        public void DogeUltimateHasTwoSeparateHits()
        {
            Duel duel = StartDuel(FighterKind.Doge);
            Advance(duel, 5.5f);
            Assert.That(duel.UseMove(duel.Player, MoveKind.Ultimate), Is.True);
            Advance(duel, 0.39f);
            Assert.That(duel.Opponent.Health, Is.EqualTo(111));
            Advance(duel, 0.22f);
            Assert.That(duel.Opponent.Health, Is.EqualTo(86));
        }

        [Test]
        public void ArenaBoundaryClampsPositionAndDoesNotAlterInsidePoint()
        {
            Vector2 clamped = Duel.KeepInside(new Vector2(8f, -5f));
            Assert.That(Mathf.Abs(clamped.x) + Mathf.Abs(clamped.y), Is.EqualTo(0.99f).Within(0.0001f));
            Vector2 inside = new(0.12f, -0.24f);
            Assert.That(Duel.KeepInside(inside), Is.EqualTo(inside));
        }

        [Test]
        public void CloseFightersSeparateWithinTheArena()
        {
            Duel duel = StartDuel();
            duel.Player.Position = Vector2.zero;
            duel.Opponent.Position = Vector2.zero;
            Advance(duel, 0.1f);
            Assert.That(Vector2.Distance(duel.Player.Position, duel.Opponent.Position), Is.GreaterThan(0.22f));
        }

        [Test]
        public void WellTimedPlayerCanWinAFightAgainstTheBot()
        {
            var duel = new Duel();
            duel.Reset(FighterKind.Road);
            Advance(duel, 2.6f);
            for (int i = 0; i < 60 * 61 && duel.Phase == MatchPhase.Fighting; i++)
            {
                float gap = Vector2.Distance(duel.Player.Position, duel.Opponent.Position);
                bool useUltimate = gap < 0.60f && duel.UseMove(duel.Player, MoveKind.Ultimate);
                if (!useUltimate && gap < 0.35f)
                    duel.UseMove(duel.Player, MoveKind.Strike);
                duel.Step(Tick);
            }

            Assert.That(duel.Phase, Is.EqualTo(MatchPhase.Finished));
            Assert.That(duel.Winner, Is.SameAs(duel.Player));
        }

        [Test]
        public void BotCanDealDamageFinishMatchAndRestartClearsState()
        {
            var duel = new Duel();
            duel.Reset(FighterKind.Road);
            Advance(duel, 50f);
            Assert.That(duel.Phase, Is.EqualTo(MatchPhase.Finished));
            Assert.That(duel.Winner, Is.SameAs(duel.Opponent));
            Assert.That(duel.Player.Health, Is.Zero);
            duel.Reset(FighterKind.Doge);
            Assert.That(duel.Phase, Is.EqualTo(MatchPhase.Ready));
            Assert.That(duel.Player.Kind, Is.EqualTo(FighterKind.Doge));
            Assert.That(duel.Player.Health, Is.EqualTo(114));
            Assert.That(duel.Winner, Is.Null);
        }

        [Test]
        public void TimerCanFinishAnEvenMatch()
        {
            Duel duel = StartDuel();
            Advance(duel, Duel.RoundSeconds + 0.5f);
            Assert.That(duel.Phase, Is.EqualTo(MatchPhase.Finished));
            Assert.That(duel.Winner, Is.Null);
        }

        private static Duel StartDuel(FighterKind fighter = FighterKind.Road)
        {
            var duel = new Duel();
            duel.Reset(fighter, useBot: false);
            Advance(duel, 3.7f);
            return duel;
        }

        private static void Advance(Duel duel, float seconds)
        {
            for (int i = 0; i < Mathf.RoundToInt(seconds / Tick); i++)
                duel.Step(Tick);
        }
    }
}
