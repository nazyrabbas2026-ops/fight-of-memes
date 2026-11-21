using System;
using UnityEngine;

namespace FightOfMemes
{
    internal enum FighterKind { Road, Doge }
    internal enum MoveKind { Strike, Ultimate }
    internal enum MatchPhase { Ready, Fighting, Finished }

    internal readonly struct Move
    {
        internal readonly float Duration, FirstHit, SecondHit, Cooldown, Range, Push;
        internal readonly int Damage, SecondDamage;

        internal Move(float duration, float firstHit, float cooldown, float range, int damage, float push,
            float secondHit = 0, int secondDamage = 0)
        {
            Duration = duration;
            FirstHit = firstHit;
            Cooldown = cooldown;
            Range = range;
            Damage = damage;
            Push = push;
            SecondHit = secondHit;
            SecondDamage = secondDamage;
        }

        internal static Move For(FighterKind fighter, MoveKind kind)
        {
            if (fighter == FighterKind.Road)
                return kind == MoveKind.Strike
                    ? new Move(0.40f, 0.21f, 0.92f, 0.39f, 12, 0.20f)
                    : new Move(1.30f, 0.89f, 8.2f, 0.85f, 34, 0.73f);

            return kind == MoveKind.Strike
                ? new Move(0.31f, 0.15f, 0.66f, 0.34f, 9, 0.12f)
                : new Move(0.79f, 0.32f, 7.3f, 0.55f, 13, 0.09f, 0.52f, 25);
        }
    }

    internal sealed class Fighter
    {
        internal FighterKind Kind { get; private set; }
        internal int Health { get; private set; }
        internal int Level { get; private set; } = 1;
        internal int MaxHealth => HealthAt(Kind, Level);
        internal Vector2 Position { get; set; }
        internal Vector2 Facing { get; set; }
        internal float StrikeWait { get; private set; }
        internal float UltimateWait { get; private set; }
        internal float MoveTime { get; private set; }
        internal float Stagger => Mathf.Max(0f, pushDuration - pushTime);
        internal MoveKind? ActiveMove { get; private set; }
        internal bool IsLeftSlot { get; private set; }
        internal bool CanAct => ActiveMove == null && Stagger <= 0f && Health > 0;
        private Vector2 pushFrom, pushTo;
        private float pushTime, pushDuration;

        internal static int HealthAt(FighterKind kind, int level) =>
            (kind == FighterKind.Road ? 124 : 114) + (level - 1) * 5;

        internal static int DamageAt(int baseDamage, int level) => baseDamage + level - 1;

        internal void Reset(FighterKind kind, bool left, int level = 1)
        {
            Kind = kind;
            Level = level;
            Health = MaxHealth;
            IsLeftSlot = left;
            Position = new Vector2(left ? -0.50f : 0.50f, left ? -0.07f : 0.10f);
            Facing = left ? Vector2.right : Vector2.left;
            StrikeWait = MoveTime = pushTime = pushDuration = 0f;
            UltimateWait = 5.4f;
            ActiveMove = null;
        }

        internal float Wait(MoveKind kind) => kind == MoveKind.Strike ? StrikeWait : UltimateWait;

        internal bool Begin(MoveKind kind, Vector2 target)
        {
            if (!CanAct || Wait(kind) > 0f)
                return false;

            var move = Move.For(Kind, kind);
            ActiveMove = kind;
            MoveTime = 0f;
            Vector2 direction = target - Position;
            if (direction.sqrMagnitude > 0.0001f)
                Facing = direction.normalized;

            if (kind == MoveKind.Strike)
                StrikeWait = move.Cooldown;
            else
                UltimateWait = move.Cooldown;

            return true;
        }

        internal void Tick(float dt, Action<Fighter, Move, int> impact)
        {
            StrikeWait = Mathf.Max(0f, StrikeWait - dt);
            UltimateWait = Mathf.Max(0f, UltimateWait - dt);
            if (ActiveMove is not { } kind)
                return;

            Move move = Move.For(Kind, kind);
            float previous = MoveTime;
            MoveTime += dt;
            if (previous < move.FirstHit && MoveTime >= move.FirstHit)
                impact(this, move, move.Damage);
            if (move.SecondDamage > 0 && previous < move.SecondHit && MoveTime >= move.SecondHit)
                impact(this, move, move.SecondDamage);
            if (MoveTime >= move.Duration)
                ActiveMove = null;
        }

        internal void Receive(int damage, Vector2 push)
        {
            Health = Mathf.Max(0, Health - damage);
            pushFrom = Position;
            pushTo = Duel.KeepInside(Position + push);
            pushTime = 0f;
            pushDuration = Mathf.Lerp(0.12f, 0.29f, push.magnitude / 0.73f);
        }

        internal void AdvancePush(float dt)
        {
            if (Stagger <= 0f)
                return;

            pushTime = Mathf.Min(pushDuration, pushTime + dt);
            float remaining = 1f - pushTime / pushDuration;
            Position = Vector2.Lerp(pushFrom, pushTo, 1f - remaining * remaining);
        }
    }

    internal sealed class Duel
    {
        internal const float RoundSeconds = 60f;
        internal Fighter Player { get; } = new();
        internal Fighter Opponent { get; } = new();
        internal MatchPhase Phase { get; private set; }
        internal float Time { get; private set; }
        internal float Countdown { get; private set; }
        internal Fighter Winner { get; private set; }

        internal event Action<Fighter, MoveKind> MoveStarted;
        internal event Action<Fighter, Fighter, int, bool> Hit;
        private float botWait;
        private bool botEnabled;

        internal void Reset(FighterKind playingAs, bool useBot = true, int playerLevel = 1)
        {
            Player.Reset(playingAs, true, playerLevel);
            Opponent.Reset(playingAs == FighterKind.Road ? FighterKind.Doge : FighterKind.Road, false);
            botEnabled = useBot;
            botWait = 0.40f;
            Phase = MatchPhase.Ready;
            Countdown = 2.5f;
            Time = 0f;
            Winner = null;
        }

        internal bool UseMove(Fighter fighter, MoveKind move)
        {
            if (Phase != MatchPhase.Fighting || !fighter.Begin(move, Other(fighter).Position))
                return false;

            MoveStarted?.Invoke(fighter, move);
            return true;
        }

        internal void Step(float dt)
        {
            if (Phase == MatchPhase.Finished)
            {
                Player.AdvancePush(dt);
                Opponent.AdvancePush(dt);
                return;
            }

            if (Phase == MatchPhase.Ready)
            {
                Countdown = Mathf.Max(0f, Countdown - dt);
                if (Countdown == 0f)
                    Phase = MatchPhase.Fighting;
                return;
            }

            Time += dt;
            Player.AdvancePush(dt);
            Opponent.AdvancePush(dt);
            MoveAround(Player, Opponent, dt);
            MoveAround(Opponent, Player, dt);
            SeparateFighters();
            Player.Tick(dt, ApplyImpact);
            Opponent.Tick(dt, ApplyImpact);

            if (Player.Health == 0 || Opponent.Health == 0 || Time >= RoundSeconds)
            {
                float playerHealth = (float)Player.Health / Player.MaxHealth;
                float opponentHealth = (float)Opponent.Health / Opponent.MaxHealth;
                Winner = Mathf.Approximately(playerHealth, opponentHealth)
                    ? null
                    : playerHealth > opponentHealth ? Player : Opponent;
                Phase = MatchPhase.Finished;
                return;
            }

            if (botEnabled)
                PlayBot(dt);
        }

        internal static Vector2 KeepInside(Vector2 point)
        {
            const float diagonal = 0.99f;
            point.x = Mathf.Clamp(point.x, -0.69f, 0.69f);
            point.y = Mathf.Clamp(point.y, -0.62f, 0.62f);
            float overshoot = (Mathf.Abs(point.x) + Mathf.Abs(point.y) - diagonal) * 0.5f;
            if (overshoot > 0f)
                point -= new Vector2(Mathf.Sign(point.x), Mathf.Sign(point.y)) * overshoot;
            return point;
        }

        private static Vector2 Perpendicular(Vector2 direction) => new(-direction.y, direction.x);
        private Fighter Other(Fighter fighter) => fighter == Player ? Opponent : Player;

        private void MoveAround(Fighter fighter, Fighter other, float dt)
        {
            if (fighter.Health == 0 || fighter.Stagger > 0f)
                return;

            Vector2 relative = other.Position - fighter.Position;
            float distance = relative.magnitude;
            Vector2 towards = distance > 0.001f ? relative / distance : fighter.Facing;

            if (fighter.ActiveMove is { } move)
            {
                if (fighter.Kind == FighterKind.Doge && move == MoveKind.Ultimate && distance > 0.24f)
                    fighter.Position = KeepInside(fighter.Position + fighter.Facing * (0.66f * dt));
                return;
            }

            if (Mathf.Abs(towards.x) > 0.10f)
                fighter.Facing = towards;

            float offset = fighter.IsLeftSlot ? 0f : 1.7f;
            float rhythm = Mathf.Sin(Time * 2.25f + offset);
            float spacing = 0.29f + 0.065f * Mathf.Max(0f, rhythm);
            float approach = Mathf.Clamp((distance - spacing) * 5f, -0.75f, 1f);
            float sideStep = 0.19f * rhythm;
            float speed = fighter.Kind == FighterKind.Road ? 0.58f : 0.70f;
            Vector2 velocity = towards * approach + Perpendicular(towards) * sideStep;
            fighter.Position = KeepInside(fighter.Position + velocity * (speed * dt));
        }

        private void SeparateFighters()
        {
            const float spacing = 0.23f;
            Vector2 offset = Opponent.Position - Player.Position;
            float distance = offset.magnitude;
            if (distance >= spacing || Player.Stagger > 0f || Opponent.Stagger > 0f)
                return;

            Vector2 direction = distance > 0.001f ? offset / distance : Player.Facing;
            Vector2 correction = direction * ((spacing - distance) * 0.5f);
            Player.Position = KeepInside(Player.Position - correction);
            Opponent.Position = KeepInside(Opponent.Position + correction);
        }

        private void ApplyImpact(Fighter attacker, Move move, int damage)
        {
            Fighter defender = Other(attacker);
            Vector2 delta = defender.Position - attacker.Position;
            float distance = delta.magnitude;
            Vector2 direction = distance > 0.001f ? delta / distance : attacker.Facing;
            if (defender.Health == 0 || distance > move.Range || Vector2.Dot(attacker.Facing, direction) < 0.05f)
                return;

            bool ultimate = attacker.ActiveMove == MoveKind.Ultimate;
            int appliedDamage = Fighter.DamageAt(damage, attacker.Level);
            defender.Receive(appliedDamage, direction * move.Push);
            Hit?.Invoke(attacker, defender, appliedDamage, ultimate);
        }

        private void PlayBot(float dt)
        {
            botWait -= dt;
            if (botWait > 0f || !Opponent.CanAct)
                return;

            float distance = Vector2.Distance(Player.Position, Opponent.Position);
            if (distance < Move.For(Opponent.Kind, MoveKind.Ultimate).Range * 0.82f &&
                UseMove(Opponent, MoveKind.Ultimate))
            {
                botWait = 0.95f;
                return;
            }

            if (distance < Move.For(Opponent.Kind, MoveKind.Strike).Range * 0.98f &&
                UseMove(Opponent, MoveKind.Strike))
                botWait = 1.07f + 0.30f * Mathf.Abs(Mathf.Sin(Time * 3f));
            else
                botWait = 0.10f;
        }
    }
}
