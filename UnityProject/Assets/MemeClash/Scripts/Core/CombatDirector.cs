using System;
using System.Collections;
using System.Collections.Generic;
using MemeClash.Data;
using UnityEngine;

namespace MemeClash.Core
{
    public struct BattleHudState
    {
        public bool inBattle;
        public bool buttonsVisible;
        public int stageNumber;
        public bool isBossStage;
        public string bossTitle;
        public string arenaName;
        public int roundNumber;
        public int playerRoundsWon;
        public int enemyRoundsWon;
        public bool inFinishHim;
        public string countdownLabel;
        public FighterConfig playerConfig;
        public FighterConfig enemyConfig;
        public string enemyPlayerName;
        public int playerLevel;
        public int enemyLevel;
        public int playerHp;
        public int playerMaxHp;
        public float skill1Cd;
        public float skill1MaxCd;
        public float skill2Cd;
        public float skill2MaxCd;
        public int enemyHp;
        public int enemyMaxHp;
        public bool playerStunned;
        public bool enemyStunned;
        public Vector3 playerHpBarWorldPos;
        public float playerTilt;
        public Vector3 enemyHpBarWorldPos;
        public float enemyTilt;
        public int wallSlams;
        public bool playerInRange;
        public bool ultTelegraphActive;
    }

    public struct MatchSummary
    {
        public bool won;
        public int stageNumber;
        public bool isBossStage;
        public int trophyDelta;
        public int coinsEarned;
        public int enemyRemainingHpPct;
        public int wallSlams;
        public FighterConfig winnerConfig;
        public CrateType? awardedCrate;
    }

    internal class ActiveProjectile
    {
        public GameObject go;
        public SpriteRenderer sr;
        public Fighter2D owner;
        public Fighter2D target;
        public Vector2 pos;
        public Vector2 vel;
        public float dmgMult;
        public float knockForce;
        public bool heavyKnock;
        public float wallStunDur;
        public bool spinVisual;
        public bool orientToVelocity;
        public int bouncesLeft;
        public float life;
        public float trailTick;
        public Color trailColor;
        public bool vineBoomOnCrit;
        public bool vineBoomAlways;
        public float maxDistance;
        public float traveled;
        public bool reportWhiff;
        public bool isUltProjectile;
    }

    /// <summary>
    /// Mortal Kombat Best-of-3 × Fight Me! Crazy Guys Clash × Viral Meme Combat Director!
    /// - Best-of-3 Rounds (ROUND 1 -> ROUND 2 -> FINAL ROUND) with authentic MK Announcer Voices!
    /// - Genuine FINISH HIM! dizzy phase (3.8s, instant ready Ulti!) -> FATALITY! + 64-chunk Sprite Shatter + TOASTY! pop-in!
    /// - Balanced tactical speed (35% calmer), shorter non-spam stuns (0.60s / 1.15s + 4.5s immunity),
    ///   true Melee vs Ranged reach & whiffing ("ISKA!"), and distinct per-skill Ultimate Telegraphs!
    /// - 4 Full Meme Fighters: Hit The Road Amca, Swole Doge, Çaycı Hüseyin, and Gebeş Kaplumbağa!
    /// </summary>
    public class CombatDirector : MonoBehaviour
    {
        public SaveManager Save { get; private set; }
        public Arena2D Arena { get; private set; }

        public event Action<BattleHudState> OnHudUpdated;
        public event Action<Vector3, string, Color, float> OnFloatingText;
        public event Action<FighterConfig, string, Color, bool> OnCutIn;
        public event Action<string, Color> OnCenterBanner;
        public event Action<string, Color> OnFatalityCinema;
        public event Action<FighterConfig> OnToasty;
        public event Action<MatchSummary> OnMatchFinished;

        private Fighter2D _player;
        private Fighter2D _enemy;
        private readonly List<ActiveProjectile> _projectiles = new List<ActiveProjectile>();
        private string _enemyDisplayName = "SwoleKral";

        // Match & Best-of-3 Round State
        private FighterConfig _matchPCfg;
        private FighterConfig _matchECfg;
        private int _matchPLvl;
        private int _matchELvl;
        private int _arifPlayerShots;
        private int _arifEnemyShots;
        private int _matchLevelCap;
        private int _roundNumber = 1;
        private int _playerRoundsWon;
        private int _enemyRoundsWon;
        private bool _betweenRounds;
        private float _roundTransitionTimer;
        private float _roundIntroTimer;
        private bool _shownFightBanner;

        // Mortal Kombat FINISH HIM! State
        private bool _inFinishHim;
        private bool _inFatalityCinematic;
        private float _finishHimTimer;
        private Fighter2D _finishHimVictim;
        private Fighter2D _finishHimKiller;

        private bool _inBattle;
        private bool _battleEnded;
        private bool _isBossStage;
        private int _stageNumber = 1;
        private float _endTimer;
        private float _hitStopTimer;
        private float _cutInTimer;
        private float _slowMoTimer;
        private float _shakeIntensity;
        private float _zoomOffset;
        private float _koZoomTarget;
        private Vector2 _koFocusPos;
        private float _aiSkill1Timer;
        private float _aiSkill2Timer;
        private int _wallSlams;

        private Fighter2D _pendingUltCaster;
        private Fighter2D _pendingUltTarget;
        private SkillId _pendingUltId;
        private bool _hasPendingUlt;
        private int _activeUltTelegraphs;

        private static readonly string[] RivalNames =
        {
            "PikapliAmca34", "CayciHuseyin_TR", "GebesKral06", "SwoleDoge99", "WallSlamPro", "MemeLord_07"
        };

        public void Initialize(SaveManager save, Arena2D arena)
        {
            Save = save;
            Arena = arena;
            AudioManager.Instance?.SetSettings(Save.Data.soundEnabled, Save.Data.musicEnabled);
            ApplySelectedArena();
            EnterLobbyShowcase();
        }

        public void ApplySelectedArena()
        {
            var cfg = GameCatalog.GetArena(Save.Data.selectedArenaId);
            Arena.ApplyTheme(cfg);
        }

        public void EnterLobbyShowcase()
        {
            StopAllCoroutines();
            _inBattle = false;
            _battleEnded = false;
            _betweenRounds = false;
            _inFinishHim = false;
            _inFatalityCinematic = false;
            _koZoomTarget = 0f;
            _activeUltTelegraphs = 0;
            AudioManager.Instance?.StopMusic();

            ClearCombatObjects();
            var cfg = GameCatalog.GetFighter(Save.Data.selectedFighterId);
            var prog = Save.GetProgress(cfg.id);
            _player = SpawnFighter("LobbyHero", cfg, prog?.level ?? 1, 99, true, Arena2D.ArenaCenter + new Vector2(0f, 0.25f), true, false, 1f);
            _player.FacingRight = true;
        }

        public void StartOctagonBattle()
        {
            StopAllCoroutines();
            ClearCombatObjects();

            _stageNumber = Mathf.Max(1, Save.Data.currentStage);
            _isBossStage = (_stageNumber % 5 == 0);

            var arenaCfg = GameCatalog.GetArena(Save.Data.selectedArenaId);
            Arena.ApplyTheme(arenaCfg);

            _matchPCfg = GameCatalog.GetFighter(Save.Data.selectedFighterId);
            var pProg = Save.GetProgress(_matchPCfg.id);
            _matchPLvl = pProg?.level ?? 1;

            var others = new List<FighterConfig>();
            foreach (var f in GameCatalog.Fighters)
                if (f.id != _matchPCfg.id) others.Add(f);
            _matchECfg = others.Count > 0 ? others[UnityEngine.Random.Range(0, others.Count)] : _matchPCfg;

            _matchLevelCap = arenaCfg.levelCap;
            _matchELvl = Mathf.Clamp(_matchPLvl + (_stageNumber / 4), 1, _matchLevelCap);
            _enemyDisplayName = _isBossStage ? $"BOSS {_matchECfg.displayName.ToUpper()}" : RivalNames[UnityEngine.Random.Range(0, RivalNames.Length)];

            _playerRoundsWon = 0;
            _enemyRoundsWon = 0;
            _wallSlams = 0;
            _inBattle = true;
            _battleEnded = false;

            // Start rotating Mortal Kombat-style fight track for this match!
            AudioManager.Instance?.StartArenaMusic();
            BeginRound(1);
        }

        private void BeginRound(int roundNum)
        {
            StopAllCoroutines();
            ClearCombatObjects();

            _roundNumber = roundNum;
            _betweenRounds = false;
            _inFinishHim = false;
            _inFatalityCinematic = false;
            _finishHimVictim = null;
            _finishHimKiller = null;
            _hasPendingUlt = false;
            _activeUltTelegraphs = 0;
            _hitStopTimer = 0f;
            _cutInTimer = 0f;
            _slowMoTimer = 0f;
            _shakeIntensity = 0f;
            _zoomOffset = 0f;
            _koZoomTarget = 0f;

            _player = SpawnFighter("PlayerFighter", _matchPCfg, _matchPLvl, _matchLevelCap, true, Arena2D.ArenaCenter + new Vector2(-1.85f, 0f), false, false, 1f);
            _enemy = SpawnFighter("EnemyFighter", _matchECfg, _matchELvl, _matchLevelCap, false, Arena2D.ArenaCenter + new Vector2(1.85f, 0f), false, _isBossStage, _isBossStage ? 1.42f : 1f);

            _aiSkill1Timer = 1.65f;
            _aiSkill2Timer = 6.2f;

            // Authentic Mortal Kombat Round Intro synced precisely to tight MK Announcer clips!
            _roundIntroTimer = roundNum == 1 ? 1.85f : (roundNum == 2 ? 1.72f : 1.80f);
            _shownFightBanner = false;
            string roundTitle = roundNum >= 3 ? "FİNAL RAUND!" : $"RAUND {roundNum}";
            OnCenterBanner?.Invoke(roundTitle, VisualFactory.CopperBright);
            AudioManager.Instance?.PlayMkRound(roundNum);
            PushHud();
        }

        public void QuitToLobby()
        {
            EnterLobbyShowcase();
        }

        /// <summary>Interactive Lobby Hero Tap: bounce & speak signature viral meme voice quote!</summary>
        public void TriggerLobbyHeroTap()
        {
            if (_inBattle || _player == null) return;
            _player.TriggerMeleeAttack(Vector2.up, 0.18f);
            Vfx2D.Instance?.SpawnShockwaveRing(_player.VisualCenter, VisualFactory.Gold, 2.6f, 0.36f);
            AudioManager.Instance?.PlayLobbyFighterQuote(_player.Config.id);
        }

        public void TriggerPlayerEmote(string text)
        {
            if (!_inBattle || _player == null) return;
            OnFloatingText?.Invoke(new Vector3(_player.Pos.x, _player.Pos.y + 1.65f, 0f), text, Color.white, 1.05f);
            if (text.Contains("HIT THE ROAD")) AudioManager.Instance?.PlayHitTheRoadUltimate();
            else if (text.Contains("OĞLUM") || text.Contains("BAK GİT")) AudioManager.Instance?.PlayOglumBakGitShort();
            else if (text.Contains("TAHTA") || text.Contains("ELEMENT")) AudioManager.Instance?.PlayArifElements();
            else if (text.Contains("CİSİM")) AudioManager.Instance?.PlayArifUfoUlt();
            else if (text.Contains("ÇAYLAR")) AudioManager.Instance?.PlayCaylarUltimate();
            else if (text.Contains("BANA ANLAT")) AudioManager.Instance?.PlayGebesBanaAnlat();
            else if (text.Contains("GEBEŞ")) AudioManager.Instance?.PlayGebesUlt();
            else if (text.Contains("DOG DOIN")) AudioManager.Instance?.PlayWhatTheDogDoin();
            else if (text.Contains("ORA")) AudioManager.Instance?.PlayDogeOraBarrage();
            else AudioManager.Instance?.PlayUiClick();
        }

        public bool TriggerPlayerSkill(int slot)
        {
            if (!_inBattle || _battleEnded || _betweenRounds || _roundIntroTimer > 0f || _player == null || _enemy == null)
                return false;
            if (_inFinishHim && _finishHimKiller != _player)
                return false;
            return CastSkill(_player, _enemy, slot);
        }

        public void QaFastForwardUltReady()
        {
            if (_player != null) { _player.Skill1Cd = 0f; _player.Skill2Cd = 0f; }
        }

        public void QaSimulateMatchPointFinishHim()
        {
            if (_player == null || _enemy == null) return;
            _playerRoundsWon = 1;
            _enemy.HasUsedRespawn = true;
            _enemy.Hp = 0;
            CheckBattleEnd();
        }

        public void QaForceRoundKo(bool playerWinsRound)
        {
            if (_player == null || _enemy == null) return;
            _playerRoundsWon = 0;
            _enemyRoundsWon = 0;
            var loser = playerWinsRound ? _enemy : _player;
            loser.HasUsedRespawn = true;
            loser.Hp = 0;
            CheckBattleEnd();
        }

        public string QaGetLiveSnapshot()
        {
            if (_player == null || _enemy == null) return "NO_FIGHTERS";
            return $"R{_roundNumber} score={_playerRoundsWon}-{_enemyRoundsWon} finishHim={_inFinishHim} p={_player.Config.id}(hp={_player.Hp}/{_player.MaxHp},pos={_player.Pos.x:0.0},{_player.Pos.y:0.0}) e={_enemy.Config.id}(hp={_enemy.Hp}/{_enemy.MaxHp},pos={_enemy.Pos.x:0.0},{_enemy.Pos.y:0.0})";
        }

        private Fighter2D SpawnFighter(string goName, FighterConfig cfg, int lvl, int cap, bool isPlayer, Vector2 pos, bool lobbyMode, bool isBoss, float bossHpMult)
        {
            var go = new GameObject(goName);
            var fc = go.AddComponent<Fighter2D>();
            fc.Initialize(cfg, lvl, cap, isPlayer, pos, lobbyMode, isBoss, bossHpMult);
            return fc;
        }

        private void ClearCombatObjects()
        {
            if (_player != null) Destroy(_player.gameObject);
            if (_enemy != null) Destroy(_enemy.gameObject);
            _player = null;
            _enemy = null;
            foreach (var pr in _projectiles)
                if (pr.go != null) Destroy(pr.go);
            _projectiles.Clear();
        }

        private void Update()
        {
            float dt = Mathf.Min(0.05f, Time.deltaTime);

            if (_inBattle && !_battleEnded && !_betweenRounds && _roundIntroTimer <= 0f)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Q)) TriggerPlayerSkill(1);
                if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) TriggerPlayerSkill(2);
            }

            if (!_inBattle)
            {
                UpdateCamera2D(dt, true);
                if (_player != null) _player.TickVisuals(dt, Arena, true);
                return;
            }

            UpdateCamera2D(dt, false);

            if (_cutInTimer > 0f)
            {
                _cutInTimer -= dt;
                if (_cutInTimer <= 0f && _hasPendingUlt)
                {
                    _hasPendingUlt = false;
                    if (_pendingUltCaster != null && _pendingUltTarget != null && _pendingUltCaster.Hp > 0 && _pendingUltTarget.Hp > 0)
                        ExecuteSkill(_pendingUltCaster, _pendingUltTarget, _pendingUltId, true);
                }
                return;
            }
            if (_hitStopTimer > 0f)
            {
                _hitStopTimer -= dt;
                return;
            }

            float simDt = _slowMoTimer > 0f ? dt * 0.24f : dt;
            if (_slowMoTimer > 0f) _slowMoTimer -= dt;

            // Round Intro ("ROUND 1" -> "FIGHT!")
            if (_roundIntroTimer > 0f)
            {
                _roundIntroTimer -= dt;
                if (!_shownFightBanner && _roundIntroTimer <= 0.55f)
                {
                    _shownFightBanner = true;
                    OnCenterBanner?.Invoke("DÖVÜŞ!", VisualFactory.AmberBright);
                }
                if (_player != null) _player.TickVisuals(dt, Arena, false);
                if (_enemy != null) _enemy.TickVisuals(dt, Arena, false);
                PushHud();
                return;
            }

            // Transition pause between Round 1 -> Round 2 -> Final Round!
            if (_betweenRounds)
            {
                if (_player != null) _player.TickVisuals(simDt, Arena, false);
                if (_enemy != null) _enemy.TickVisuals(simDt, Arena, false);
                _roundTransitionTimer -= dt;
                if (_roundTransitionTimer <= 0f)
                    BeginRound(_roundNumber + 1);
                PushHud();
                return;
            }

            // Match Final KO / Fatality Zoom-In End!
            if (_battleEnded)
            {
                if (_player != null) _player.TickVisuals(simDt, Arena, false);
                if (_enemy != null) _enemy.TickVisuals(simDt, Arena, false);
                if (!_inFatalityCinematic)
                {
                    _endTimer += dt;
                    if (_endTimer >= 2.0f)
                        FinishMatchAndSettle();
                }
                return;
            }

            // Mortal Kombat FINISH HIM! Dizzy Window Countdown
            if (_inFinishHim)
            {
                _finishHimTimer -= dt;
                // If AI is the killer, unleash its bespoke cinematic Fatality after 1.1s!
                if (_finishHimKiller == _enemy && _finishHimTimer <= 3.1f && _enemy != null)
                {
                    StartBespokeFatality(_enemy, _player);
                    return;
                }
                else if (_finishHimTimer <= 0f && _finishHimVictim != null)
                {
                    // Victim collapses if player did not execute Fatality in time
                    ExecuteFatalityKo(_finishHimVictim, false);
                    return;
                }
            }

            StepFighterBilliard(_player, _enemy, simDt);
            StepFighterBilliard(_enemy, _player, simDt);
            ResolveFighterBodyBounce();
            StepProjectiles(simDt);

            if (!_battleEnded && !_inFinishHim)
                StepEnemyAi(simDt);

            if (_player != null)
            {
                _player.TickVisuals(simDt, Arena, false);
                if (_enemy != null) _player.UpdateRangeIndicator(_enemy.VisualCenter, !_battleEnded && !_betweenRounds);
            }
            if (_enemy != null) _enemy.TickVisuals(simDt, Arena, false);

            CheckBattleEnd();
            PushHud();
        }

        private void StepFighterBilliard(Fighter2D self, Fighter2D opp, float dt)
        {
            if (self == null || opp == null || self.Hp <= 0) return;

            self.Skill1Cd = Mathf.Max(0f, self.Skill1Cd - dt);
            self.Skill2Cd = Mathf.Max(0f, self.Skill2Cd - dt);
            self.FacingRight = opp.Pos.x >= self.Pos.x;

            float knockSpd = self.KnockVel.magnitude;
            if (knockSpd > 0.05f)
            {
                self.Pos += self.KnockVel * dt;
                self.KnockVel *= Mathf.Pow(0.015f, dt);
            }

            // Dizzy Finish Him victim wobbles helplessly in place!
            if (self.IsFinishHimDizzy)
            {
                self.Pos = Arena.ClampFighter(self.Pos).pos;
                return;
            }

            if (self.StunTimer > 0f)
            {
                self.StunTimer = Mathf.Max(0f, self.StunTimer - dt);
            }
            else
            {
                float spdBoost = self.GoldenAuraTimer > 0f ? 1.24f : 1.0f;
                self.Pos += self.GlideDir * self.MoveSpeed * spdBoost * dt;
                self.TrailTick += dt;
                if (self.TrailTick >= 0.075f)
                {
                    self.TrailTick = 0f;
                    Color tc = self.GoldenAuraTimer > 0f ? new Color(1f, 0.85f, 0.18f, 0.50f) : new Color(1f, 1f, 1f, 0.20f);
                    Vfx2D.Instance?.SpawnTrailDot(self.Pos - new Vector2(0f, 0.55f), tc, self.GoldenAuraTimer > 0f ? 0.34f : 0.24f, 0.30f);
                }
            }

            var clamp = Arena.ClampFighter(self.Pos);
            self.Pos = clamp.pos;

            if (clamp.hitWall)
            {
                if (clamp.bounceNormal.sqrMagnitude > 0.01f)
                {
                    Vector2 n = clamp.bounceNormal.normalized;
                    if (Vector2.Dot(self.GlideDir, n) < 0f)
                        self.GlideDir = Vector2.Reflect(self.GlideDir, n).normalized;

                    if (Mathf.Abs(self.GlideDir.x) < 0.25f) self.GlideDir.x = Mathf.Sign(self.GlideDir.x == 0f ? 1f : self.GlideDir.x) * 0.35f;
                    if (Mathf.Abs(self.GlideDir.y) < 0.25f) self.GlideDir.y = Mathf.Sign(self.GlideDir.y == 0f ? 1f : self.GlideDir.y) * 0.35f;
                    self.GlideDir.Normalize();
                }

                // Balanced Wall-Slam: Shorter stun (0.60s / 1.15s) + respects 4.5s StunImmunityTimer so no chain-stuns!
                if (self.HeavyKnockbackActive && knockSpd > 3.8f && self.Hp > 0 && !_inFinishHim)
                {
                    float stunDur = Mathf.Clamp(self.PendingWallStunDur > 0.1f ? self.PendingWallStunDur : 0.60f, 0.55f, 1.25f);
                    self.PendingWallStunDur = 0f;
                    self.HeavyKnockbackActive = false;

                    int slamDmg = Mathf.Max(12, Mathf.RoundToInt(opp.Atk * 0.45f));
                    self.Hp = Mathf.Max(0, self.Hp - slamDmg);
                    if (self.StunImmunityTimer <= 0f)
                        self.ApplyStun(stunDur);

                    self.KnockVel = clamp.bounceNormal * 3.4f;
                    _wallSlams++;
                    Arena.TriggerWallFlash();
                    _shakeIntensity = Mathf.Max(_shakeIntensity, 0.44f);
                    _hitStopTimer = Mathf.Max(_hitStopTimer, 0.05f);
                    AudioManager.Instance?.PlayWallSlam();
                    Vfx2D.Instance?.SpawnWallImpactBurst(self.VisualCenter, clamp.bounceNormal);
                    Vfx2D.Instance?.SpawnPainLines(self.Pos + new Vector2(0f, 0.72f), 1.10f);
                    Vfx2D.Instance?.SpawnBloodSplatter(self.VisualCenter, clamp.bounceNormal, true, false);
                    OnFloatingText?.Invoke(new Vector3(self.Pos.x, self.Pos.y + 1.65f, 0f), $"DUVAR! -{slamDmg}", VisualFactory.Coral, 1.18f);
                }
                else
                {
                    self.HeavyKnockbackActive = false;
                    self.PendingWallStunDur = 0f;
                }
            }
            else if (knockSpd < 2.2f)
            {
                self.HeavyKnockbackActive = false;
                self.PendingWallStunDur = 0f;
            }
        }

        private void ResolveFighterBodyBounce()
        {
            if (_player == null || _enemy == null || _player.Hp <= 0 || _enemy.Hp <= 0) return;
            Vector2 delta = _enemy.Pos - _player.Pos;
            float dist = delta.magnitude;
            float minDist = (_enemy.IsBoss ? 1.55f : 1.32f);
            if (dist < minDist && dist > 0.001f)
            {
                Vector2 n = delta / dist;
                float overlap = (minDist - dist) * 0.52f;
                if (!_player.IsFinishHimDizzy) _player.Pos -= n * overlap;
                if (!_enemy.IsFinishHimDizzy) _enemy.Pos += n * overlap;
                _player.GlideDir = Vector2.Reflect(_player.GlideDir, -n).normalized;
                _enemy.GlideDir = Vector2.Reflect(_enemy.GlideDir, n).normalized;
                Vfx2D.Instance?.SpawnDirectionalSparks((_player.VisualCenter + _enemy.VisualCenter) * 0.5f, n, Color.white, 5);
            }
        }

        private void StepEnemyAi(float dt)
        {
            if (_enemy == null || _player == null || _enemy.StunTimer > 0f || _enemy.Hp <= 0 || _enemy.IsFinishHimDizzy) return;

            _aiSkill2Timer -= dt;
            if (_aiSkill2Timer <= 0f && _enemy.Skill2Cd <= 0f)
            {
                _aiSkill2Timer = UnityEngine.Random.Range(3.6f, 5.8f);
                CastSkill(_enemy, _player, 2);
                return;
            }

            _aiSkill1Timer -= dt;
            if (_aiSkill1Timer <= 0f && _enemy.Skill1Cd <= 0f)
            {
                float dist = Vector2.Distance(_enemy.VisualCenter, _player.VisualCenter);
                bool melee = _enemy.Config.rangeClass == CombatRangeClass.Melee;
                if (!melee || dist <= _enemy.Config.attackRange + 0.75f || UnityEngine.Random.value < 0.16f)
                {
                    _aiSkill1Timer = UnityEngine.Random.Range(_isBossStage ? 1.65f : 1.85f, _isBossStage ? 2.25f : 2.65f);
                    CastSkill(_enemy, _player, 1);
                }
                else
                {
                    _aiSkill1Timer = 0.25f;
                }
            }
        }

        private bool CastSkill(Fighter2D caster, Fighter2D target, int slot)
        {
            if (caster.StunTimer > 0f || caster.Hp <= 0 || caster.IsFinishHimDizzy) return false;

            // Pressing [1] or [2] during FINISH HIM! immediately triggers the killer's bespoke Cinematic Fatality!
            if (_inFinishHim && caster == _finishHimKiller && target == _finishHimVictim)
            {
                StartBespokeFatality(caster, target);
                return true;
            }

            SkillConfig skill = slot == 2 ? caster.Config.skill2 : caster.Config.skill1;

            if (slot == 1)
            {
                if (caster.Skill1Cd > 0f) return false;
                caster.Skill1Cd = caster.Skill1MaxCd;
                ExecuteSkill(caster, target, skill.id, false);
                return true;
            }

            if (slot == 2)
            {
                if (caster.Skill2Cd > 0f) return false;
                caster.Skill2Cd = caster.Skill2MaxCd;

                // Single-slot prioritized viral meme voice shout (NEVER overlaps!)
                if (skill.id == SkillId.HitTheRoadTruck)
                    AudioManager.Instance?.PlayHitTheRoadUltimate();
                else if (skill.id == SkillId.WhatTheDogDoinOra)
                    AudioManager.Instance?.PlayWhatTheDogDoin();
                else if (skill.id == SkillId.CayciTrayTornado)
                    AudioManager.Instance?.PlayCaylarUltimate();
                else if (skill.id == SkillId.GebesKaplumbagaUlt)
                    AudioManager.Instance?.PlayGebesUlt();
                else if (skill.id == SkillId.BroomSlamUlt)
                    AudioManager.Instance?.PlayOglumBakGitUlt();
                else if (skill.id == SkillId.ArifUfoAbductUlt)
                    AudioManager.Instance?.PlayArifUfoUlt();
                else
                    AudioManager.Instance?.PlayUltimate();

                OnFloatingText?.Invoke(new Vector3(caster.Pos.x, caster.Pos.y + 1.85f, 0f), skill.callout, VisualFactory.Gold, 1.24f);
                _cutInTimer = 0.26f;
                _zoomOffset = 0.68f;
                _shakeIntensity = Mathf.Max(_shakeIntensity, 0.34f);
                Vfx2D.Instance?.SpawnScreenDim(0.42f, 0.38f);
                OnCutIn?.Invoke(caster.Config, skill.callout, skill.accentColor, caster.IsPlayer);

                _pendingUltCaster = caster;
                _pendingUltTarget = target;
                _pendingUltId = skill.id;
                _hasPendingUlt = true;
                return true;
            }

            return false;
        }

        private void ExecuteSkill(Fighter2D caster, Fighter2D target, SkillId id, bool isUlt)
        {
            Vector2 delta = target.VisualCenter - caster.VisualCenter;
            float dist = delta.magnitude;
            Vector2 dir = dist > 0.001f ? delta / dist : (caster.FacingRight ? Vector2.right : Vector2.left);
            float tierMult = 1f + (caster.Level >= 6 ? 0.14f : caster.Level >= 3 ? 0.07f : 0f);

            if (isUlt)
            {
                StartCoroutine(TelegraphedUltimateRoutine(caster, target, id, tierMult));
                return;
            }

            switch (id)
            {
                case SkillId.HandShoveBlast:
                    // MELEE (2.75u): Explosive forward shove lunge + air-whoosh swing SFX!
                    caster.TriggerMeleeAttack(dir, 0.54f);
                    AudioManager.Instance?.PlaySwingMelee();
                    if (caster.IsPlayer && UnityEngine.Random.value < 0.28f) AudioManager.Instance?.PlayPrivatePropertyShout();
                    Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + dir * 0.72f, dir, new Color(0.45f, 0.96f, 1f), 1.50f);
                    Vfx2D.Instance?.SpawnShockwaveRing(caster.VisualCenter + dir * 0.65f, new Color(0.45f, 0.96f, 1f), 2.15f, 0.28f);
                    if (dist <= 1.65f)
                        DealDamage(caster, target, 1.0f * tierMult, true, 14.5f, true, 0.60f, false, false, false);
                    else
                        SpawnProjectile(caster, target, caster.VisualCenter + dir * 0.48f, dir * 11.8f, SpriteArt2D.GetShoveHand(), 0.92f, 1.0f * tierMult, 14.2f, true, 0.60f, false, true, 0, new Color(0.45f, 0.96f, 1f), false, false, caster.Config.attackRange - 0.35f, true, false);
                    break;

                case SkillId.DogeMegaFist:
                    // MELEE (2.55u): Brutal gloved fist punch lunge + crisp martial-arts swing!
                    caster.TriggerMeleeAttack(dir, 0.56f);
                    AudioManager.Instance?.PlaySwingMelee();
                    Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + dir * 0.72f, dir, VisualFactory.Gold, 1.42f);
                    if (dist <= 1.65f)
                        DealDamage(caster, target, 1.0f * tierMult, false, 7.6f, false, 0f, true, false, false);
                    else
                        SpawnProjectile(caster, target, caster.VisualCenter + dir * 0.48f, dir * 12.0f, SpriteArt2D.GetDogeFist(), 0.90f, 1.0f * tierMult, 7.6f, false, 0f, false, true, 0, VisualFactory.Gold, true, false, caster.Config.attackRange - 0.35f, true, false);
                    break;

                case SkillId.CayciHotTea:
                    // RANGED (6.4u): Expressive whip-throw animation + flick-throw swoosh!
                    caster.TriggerThrowAttack(dir);
                    AudioManager.Instance?.PlaySwingThrow();
                    if (caster.IsPlayer && UnityEngine.Random.value < 0.36f) AudioManager.Instance?.PlayCaylarShort();
                    Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + dir * 0.65f, dir, new Color(1.0f, 0.42f, 0.16f), 1.24f);
                    SpawnProjectile(caster, target, caster.VisualCenter + dir * 0.55f, dir * 10.6f, SpriteArt2D.GetTeaGlass(), 0.88f, 1.0f * tierMult, 7.8f, false, 0f, true, false, 0, new Color(0.98f, 0.28f, 0.16f), false, false, caster.Config.attackRange, true, false);
                    break;

                case SkillId.GebesBanaAnlat:
                    // RANGED (5.4u): Expressive street-interview mic thrust + throw swoosh + "Bana anlat!" shout!
                    caster.TriggerThrowAttack(dir);
                    AudioManager.Instance?.PlaySwingThrow();
                    if (caster.IsPlayer) AudioManager.Instance?.PlayGebesBanaAnlat();
                    Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + dir * 0.68f, dir, new Color(0.62f, 0.48f, 1.0f), 1.32f);
                    SpawnProjectile(caster, target, caster.VisualCenter + dir * 0.55f, dir * 10.8f, SpriteArt2D.GetMicBlast(), 0.94f, 1.02f * tierMult, 10.5f, false, 0f, false, true, 0, new Color(0.62f, 0.48f, 1.0f), false, false, caster.Config.attackRange, true, false);
                    break;

                case SkillId.BroomSweep:
                    // LONG-REACH MELEE (3.20u): Wide municipal street broom sweep + strong knockback + "Oğlum bak git!" shout!
                    caster.TriggerMeleeAttack(dir, 0.52f);
                    AudioManager.Instance?.PlaySwingMelee();
                    if (caster.IsPlayer && UnityEngine.Random.value < 0.45f) AudioManager.Instance?.PlayOglumBakGitShort();
                    Vfx2D.Instance?.SpawnBroomSweep(caster.VisualCenter, dir, 2.05f);
                    Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + dir * 0.85f, dir, new Color(1.0f, 0.62f, 0.18f), 1.52f);
                    if (dist <= caster.Config.attackRange)
                    {
                        AudioManager.Instance?.PlayBroomBonk();
                        DealDamage(caster, target, 1.02f * tierMult, true, 15.2f, true, 0.68f, false, false, false);
                        CheckBattleEnd();
                    }
                    else
                    {
                        AudioManager.Instance?.PlayWhiff();
                        OnFloatingText?.Invoke(new Vector3(caster.Pos.x, caster.Pos.y + 1.45f, 0f), "ISKA! (YAKLAŞ)", new Color(0.84f, 0.90f, 1f), 0.95f);
                    }
                    break;

                case SkillId.ArifFourElements:
                    // RANGED (5.8m): 4 Elements — Ateş, Su, Toprak, TAHTA! Every 3rd shot is GUARANTEED TAHTA (100% Crit + Bonk + Knockback)!
                    caster.TriggerThrowAttack(dir);
                    AudioManager.Instance?.PlaySwingThrow();
                    int shotNum = caster.IsPlayer ? (++_arifPlayerShots) : (++_arifEnemyShots);
                    int elem = (shotNum % 3 == 0) ? 3 : UnityEngine.Random.Range(0, 4);
                    bool isTahta = (elem == 3);
                    if (caster.IsPlayer && (isTahta || UnityEngine.Random.value < 0.38f))
                        AudioManager.Instance?.PlayArifElements();

                    Color elemCol;
                    Sprite projSpr;
                    string elemTag;
                    float dmgM = 1.0f * tierMult;
                    float kb = 9.2f;
                    bool heavyKb = false;
                    float wallSt = 0f;

                    if (isTahta)
                    {
                        elemCol = new Color(0.98f, 0.72f, 0.24f);
                        projSpr = SpriteArt2D.GetTahtaPlank();
                        elemTag = "TAHTA!!";
                        dmgM = 1.38f * tierMult; // Guaranteed TAHTA! crit burst!
                        kb = 14.8f;
                        heavyKb = true;
                        wallSt = 0.65f;
                        AudioManager.Instance?.PlayBonk();
                    }
                    else if (elem == 0)
                    {
                        elemCol = new Color(1.0f, 0.36f, 0.14f);
                        projSpr = SpriteArt2D.GetAuraFlame();
                        elemTag = "ATEŞ!";
                        dmgM = 1.12f * tierMult;
                    }
                    else if (elem == 1)
                    {
                        elemCol = new Color(0.22f, 0.84f, 1.0f);
                        projSpr = SpriteArt2D.GetStarburst();
                        elemTag = "SU!";
                        kb = 12.6f;
                    }
                    else
                    {
                        elemCol = new Color(0.76f, 0.56f, 0.30f);
                        projSpr = SpriteArt2D.GetGroundCrack();
                        elemTag = "TOPRAK!";
                        dmgM = 1.08f * tierMult;
                        kb = 10.8f;
                    }

                    OnFloatingText?.Invoke(new Vector3(caster.Pos.x, caster.Pos.y + 1.48f, 0f), elemTag, elemCol, isTahta ? 1.15f : 0.92f);
                    Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + dir * 0.65f, dir, elemCol, 1.28f);
                    SpawnProjectile(caster, target, caster.VisualCenter + dir * 0.55f, dir * (isTahta ? 11.4f : 10.6f), projSpr, isTahta ? 0.96f : 0.78f, dmgM, kb, heavyKb, wallSt, true, false, 0, elemCol, isTahta, false, caster.Config.attackRange, true, false);
                    break;
            }
        }

        /// <summary>
        /// BESPOKE PER-SKILL ULTIMATE TELEGRAPHS! Every fighter paints a DIFFERENT tactical danger zone before firing:
        /// - Hit The Road Amca -> Horizontal Red-Gold Highway Road Lane
        /// - Swole Doge        -> Expanding Golden Punch Cone
        /// - Çaycı Hüseyin     -> Dotted Throw Arc Path + Ground Target Landing Circle
        /// - Gebeş Kaplumbağa  -> Giant Emerald-Gold Sky-Drop Impact Circle!
        /// </summary>
        private IEnumerator TelegraphedUltimateRoutine(Fighter2D caster, Fighter2D target, SkillId id, float tierMult)
        {
            if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0)
                yield break;

            _activeUltTelegraphs++;
            AudioManager.Instance?.PlayTelegraphLock();

            Vector2 delta = target.VisualCenter - caster.VisualCenter;
            Vector2 lockedDir = delta.sqrMagnitude > 0.001f ? delta.normalized : (caster.FacingRight ? Vector2.right : Vector2.left);
            Color warnCol = caster.IsPlayer ? new Color(1.0f, 0.74f, 0.14f) : new Color(1.0f, 0.22f, 0.24f);

            // 1. HIT THE ROAD AMCA: Horizontal Highway Road Lane!
            if (id == SkillId.HitTheRoadTruck)
            {
                float teleDur = _inFinishHim ? 0.34f : 0.76f;
                float lockedLaneY = Mathf.Clamp(target.VisualCenter.y, -2.55f, 2.55f);
                bool movingRight = target.VisualCenter.x >= caster.VisualCenter.x;
                Vector2 laneOrigin = new Vector2(movingRight ? -3.65f : 3.65f, lockedLaneY);
                Vector2 laneDir = movingRight ? Vector2.right : Vector2.left;

                caster.TriggerUltCharge(teleDur);
                Vfx2D.Instance?.SpawnUltTelegraphLane(laneOrigin, laneDir, 7.3f, 1.95f, warnCol, teleDur);
                OnFloatingText?.Invoke(new Vector3(0f, lockedLaneY + 0.9f, 0f), "PİKAP ŞERİDİ!", warnCol, 1.02f);

                yield return new WaitForSeconds(teleDur);
                _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0) yield break;

                caster.TriggerMeleeAttack(laneDir, 0.65f);
                AudioManager.Instance?.PlayTruckHorn();
                Vfx2D.Instance?.SpawnGiantPickupTruck(new Vector2(0f, lockedLaneY), movingRight);
                StartCoroutine(DelayedTruckImpactRoutine(caster, target, lockedLaneY, tierMult));
                yield break;
            }

            // 2. SWOLE DOGE: Expanding Golden Fist-Barrage Cone!
            if (id == SkillId.WhatTheDogDoinOra)
            {
                float teleDur = _inFinishHim ? 0.32f : 0.68f;
                caster.TriggerUltCharge(teleDur);
                Vfx2D.Instance?.SpawnUltTelegraphCone(caster.VisualCenter, lockedDir, 5.4f, 2.75f, warnCol, teleDur);

                yield return new WaitForSeconds(teleDur);
                _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0) yield break;

                caster.GoldenAuraTimer = 3.2f;
                AudioManager.Instance?.PlayDogeOraBarrage();
                Vfx2D.Instance?.SpawnShockwaveRing(caster.VisualCenter, VisualFactory.Gold, 3.6f, 0.42f);
                StartCoroutine(DogeOraBarrageRoutine(caster, target, lockedDir, tierMult));
                yield break;
            }

            // 3. ÇAYCI HÜSEYİN: Target Landing Circle + Throw Flight Preview Path -> Parabolic Tray Toss + 6 Tea Burst!
            if (id == SkillId.CayciTrayTornado)
            {
                float teleDur = _inFinishHim ? 0.34f : 0.76f;
                // Predict slightly ahead of target's slow glide vector (exact spot when dizzy!)
                Vector2 predictedSpot = target.Pos + (target.IsFinishHimDizzy ? Vector2.zero : target.GlideDir * target.MoveSpeed * 0.42f);
                Vector2 landSpot = Arena.ClampFighter(predictedSpot).pos;

                caster.TriggerUltCharge(teleDur);
                Vfx2D.Instance?.SpawnUltTargetZone(caster.VisualCenter, landSpot, 1.78f, new Color(1.0f, 0.36f, 0.14f), teleDur, true);
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.1f, 0f), "TEPSİ ALANI!", new Color(1f, 0.56f, 0.18f), 0.96f);

                yield return new WaitForSeconds(teleDur);
                _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0) yield break;

                caster.GoldenAuraTimer = 2.4f;
                caster.TriggerThrowAttack((landSpot - caster.VisualCenter).normalized);
                AudioManager.Instance?.PlayTeaSplash();
                Vfx2D.Instance?.SpawnThrowArcTray(caster.VisualCenter, landSpot, 0.32f);
                StartCoroutine(DelayedTrayLandingRoutine(caster, target, landSpot, tierMult));
                yield break;
            }

            // 4. GEBEŞ KAPLUMBAĞA: Giant Emerald Sky-Drop Impact Circle -> Falling Sunglasses Turtle Smash!
            if (id == SkillId.GebesKaplumbagaUlt)
            {
                float teleDur = _inFinishHim ? 0.36f : 0.80f;
                Vector2 predictedSpot = target.Pos + (target.IsFinishHimDizzy ? Vector2.zero : target.GlideDir * target.MoveSpeed * 0.45f);
                Vector2 landSpot = Arena.ClampFighter(predictedSpot).pos;

                caster.TriggerUltCharge(teleDur);
                Vfx2D.Instance?.SpawnUltTargetZone(caster.VisualCenter, landSpot, 1.98f, new Color(0.24f, 0.94f, 0.44f), teleDur, false);
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.15f, 0f), "KAPLUMBAĞA DÜŞÜYOR!", new Color(0.32f, 0.98f, 0.52f), 1.0f);

                yield return new WaitForSeconds(teleDur);
                _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0) yield break;

                caster.TriggerThrowAttack((landSpot - caster.VisualCenter).normalized);
                Vfx2D.Instance?.SpawnSkyTurtleDrop(landSpot, 0.30f);
                StartCoroutine(DelayedTurtleLandingRoutine(caster, target, landSpot, tierMult));
                yield break;
            }

            // 5. OĞLUM BAK GİT: Giant Orange Target Zone -> Massive Overhead Municipal Broom Slam!
            if (id == SkillId.BroomSlamUlt)
            {
                float teleDur = _inFinishHim ? 0.34f : 0.74f;
                Vector2 predictedSpot = target.Pos + (target.IsFinishHimDizzy ? Vector2.zero : target.GlideDir * target.MoveSpeed * 0.42f);
                Vector2 landSpot = Arena.ClampFighter(predictedSpot).pos;

                caster.TriggerUltCharge(teleDur);
                Vfx2D.Instance?.SpawnUltTargetZone(caster.VisualCenter, landSpot, 2.02f, new Color(1.0f, 0.50f, 0.12f), teleDur, true);
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.15f, 0f), "SÜPÜRGE ALANI!", new Color(1.0f, 0.62f, 0.18f), 1.02f);

                yield return new WaitForSeconds(teleDur);
                _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0) yield break;

                caster.TriggerMeleeAttack((landSpot - caster.VisualCenter).normalized, 0.62f);
                Vfx2D.Instance?.SpawnGiantBroomSlam(landSpot, 0.28f);
                StartCoroutine(DelayedBroomSlamRoutine(caster, target, landSpot, tierMult));
                yield break;
            }

            // 6. ARİF IŞIK (G.O.R.A.): Emerald-Cyan UFO Landing Zone -> G.O.R.A. UFO Tractor Beam Blast!
            if (id == SkillId.ArifUfoAbductUlt)
            {
                float teleDur = _inFinishHim ? 0.34f : 0.76f;
                Vector2 predictedSpot = target.Pos + (target.IsFinishHimDizzy ? Vector2.zero : target.GlideDir * target.MoveSpeed * 0.42f);
                Vector2 landSpot = Arena.ClampFighter(predictedSpot).pos;

                caster.TriggerUltCharge(teleDur);
                Vfx2D.Instance?.SpawnUltTargetZone(caster.VisualCenter, landSpot, 2.08f, new Color(0.22f, 0.98f, 0.70f), teleDur, false);
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.18f, 0f), "BİR CİSİM YAKLAŞIYOR!", new Color(0.28f, 1.0f, 0.76f), 1.04f);

                yield return new WaitForSeconds(teleDur);
                _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0) yield break;

                caster.TriggerThrowAttack((landSpot - caster.VisualCenter).normalized);
                Vfx2D.Instance?.SpawnGoraUfoDrop(landSpot, 0.34f);
                StartCoroutine(DelayedUfoLandingRoutine(caster, target, landSpot, tierMult));
                yield break;
            }

            _activeUltTelegraphs = Mathf.Max(0, _activeUltTelegraphs - 1);
        }

        private IEnumerator DelayedUfoLandingRoutine(Fighter2D caster, Fighter2D target, Vector2 landSpot, float tierMult)
        {
            yield return new WaitForSeconds(0.34f);
            if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || target.Hp <= 0) yield break;

            AudioManager.Instance?.PlayWallSlam();
            AudioManager.Instance?.PlayVineBoom();
            _shakeIntensity = 0.85f;

            if (Vector2.Distance(target.VisualCenter, landSpot) <= 2.22f)
            {
                DealDamage(caster, target, 2.25f * tierMult, true, 19.8f, true, 1.15f, false, false, true);
                CheckBattleEnd();
            }
            else
            {
                AudioManager.Instance?.PlayWhiff();
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.0f, 0f), "CİSİM ISKA!", new Color(0.74f, 0.98f, 0.88f), 1.02f);
            }
        }

        private IEnumerator DelayedBroomSlamRoutine(Fighter2D caster, Fighter2D target, Vector2 landSpot, float tierMult)
        {
            yield return new WaitForSeconds(0.28f);
            if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || target.Hp <= 0) yield break;

            AudioManager.Instance?.PlayBroomBonk();
            AudioManager.Instance?.PlayWallSlam();
            _shakeIntensity = 0.82f;

            if (Vector2.Distance(target.VisualCenter, landSpot) <= 2.15f)
            {
                DealDamage(caster, target, 2.20f * tierMult, true, 19.5f, true, 1.15f, false, false, true);
                CheckBattleEnd();
            }
            else
            {
                AudioManager.Instance?.PlayWhiff();
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.0f, 0f), "ISKA! KAÇTI!", new Color(0.84f, 0.90f, 1f), 1.02f);
            }
        }

        private IEnumerator DelayedTrayLandingRoutine(Fighter2D caster, Fighter2D target, Vector2 landSpot, float tierMult)
        {
            yield return new WaitForSeconds(0.32f);
            if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || target.Hp <= 0) yield break;

            AudioManager.Instance?.PlayWallSlam();
            _shakeIntensity = 0.65f;

            // Direct hit if opponent is inside the telegraphed tea-tray landing zone!
            if (Vector2.Distance(target.VisualCenter, landSpot) <= 1.92f)
            {
                DealDamage(caster, target, 1.55f * tierMult, true, 17.5f, true, 1.15f, false, false, true);
                CheckBattleEnd();
            }
            else
            {
                AudioManager.Instance?.PlayWhiff();
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 0.9f, 0f), "TEPSİ ISKA!", new Color(0.82f, 0.90f, 1f), 0.95f);
            }

            // Splash 6 steaming spinning tea glasses radially from the crashed tray!
            for (int k = 0; k < 6; k++)
            {
                float rad = (k * 60f) * Mathf.Deg2Rad;
                Vector2 sdir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                SpawnProjectile(caster, target, landSpot + sdir * 0.45f, sdir * 10.8f, SpriteArt2D.GetTeaGlass(), 0.84f, 0.42f * tierMult, 6.2f, false, 0f, true, false, 1, new Color(0.98f, 0.32f, 0.16f), false, false, 5.2f, false, true);
            }
        }

        private IEnumerator DelayedTurtleLandingRoutine(Fighter2D caster, Fighter2D target, Vector2 landSpot, float tierMult)
        {
            yield return new WaitForSeconds(0.30f);
            if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || target.Hp <= 0) yield break;

            AudioManager.Instance?.PlayTurtleSmash();
            _shakeIntensity = 0.85f;

            if (Vector2.Distance(target.VisualCenter, landSpot) <= 2.15f)
            {
                DealDamage(caster, target, 2.25f * tierMult, true, 19.0f, true, 1.15f, false, false, true);
                CheckBattleEnd();
            }
            else
            {
                AudioManager.Instance?.PlayWhiff();
                OnFloatingText?.Invoke(new Vector3(landSpot.x, landSpot.y + 1.0f, 0f), "ISKA! KAÇTI!", new Color(0.82f, 0.90f, 1f), 1.02f);
            }
        }

        private IEnumerator DogeOraBarrageRoutine(Fighter2D caster, Fighter2D target, Vector2 lockedDir, float tierMult)
        {
            for (int k = 0; k < 5; k++)
            {
                if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || caster.Hp <= 0 || target.Hp <= 0)
                    yield break;

                bool isFinisher = (k == 4);
                float spreadRad = isFinisher ? 0f : UnityEngine.Random.Range(-11f, 11f) * Mathf.Deg2Rad;
                Vector2 shotDir = new Vector2(lockedDir.x * Mathf.Cos(spreadRad) - lockedDir.y * Mathf.Sin(spreadRad), lockedDir.x * Mathf.Sin(spreadRad) + lockedDir.y * Mathf.Cos(spreadRad)).normalized;

                caster.TriggerMeleeAttack(shotDir, isFinisher ? 0.72f : 0.36f);
                Vfx2D.Instance?.SpawnSlashSweep(caster.VisualCenter + shotDir * 0.8f, shotDir, isFinisher ? new Color(1f, 0.35f, 0.18f) : VisualFactory.Gold, isFinisher ? 1.85f : 1.15f);

                SpawnProjectile(
                    caster, target,
                    caster.VisualCenter + shotDir * 0.55f,
                    shotDir * (isFinisher ? 13.8f : 12.8f),
                    SpriteArt2D.GetDogeFist(),
                    isFinisher ? 1.40f : 0.88f,
                    (isFinisher ? 1.05f : 0.42f) * tierMult,
                    isFinisher ? 18.2f : 4.2f,
                    isFinisher,
                    1.15f,
                    false, true, 0,
                    isFinisher ? new Color(1f, 0.35f, 0.15f) : VisualFactory.Gold,
                    false, isFinisher,
                    5.6f, isFinisher, true
                );

                yield return new WaitForSeconds(0.11f);
            }
        }

        private IEnumerator DelayedTruckImpactRoutine(Fighter2D caster, Fighter2D target, float lockedLaneY, float tierMult)
        {
            yield return new WaitForSeconds(0.24f);
            if (!_inBattle || _battleEnded || _betweenRounds || caster == null || target == null || target.Hp <= 0) yield break;

            if (Mathf.Abs(target.VisualCenter.y - lockedLaneY) <= 1.42f)
            {
                Vfx2D.Instance?.SpawnShockwaveRing(target.VisualCenter, VisualFactory.Gold, 4.8f, 0.52f);
                Vfx2D.Instance?.SpawnGroundCrack(target.Pos, 1.40f);
                DealDamage(caster, target, 2.30f * tierMult, true, 19.0f, true, 1.15f, false, false, true);
                _shakeIntensity = 0.78f;
                CheckBattleEnd();
            }
            else
            {
                AudioManager.Instance?.PlayWhiff();
                OnFloatingText?.Invoke(new Vector3(target.Pos.x, target.Pos.y + 1.55f, 0f), "ISKA! KAÇTI!", new Color(0.85f, 0.92f, 1f), 1.05f);
            }
        }

        private void SpawnProjectile(Fighter2D owner, Fighter2D target, Vector2 startPos, Vector2 vel, Sprite sp, float visualScale, float dmgMult, float knockForce, bool heavyKnock, float wallStunDur, bool spinVisual, bool orientToVel, int bounces, Color trailCol, bool vineOnCrit, bool vineAlways, float maxDistance = 12f, bool reportWhiff = false, bool isUltProj = false)
        {
            var go = new GameObject("ArenaProj2D");
            go.transform.position = new Vector3(startPos.x, startPos.y, 0f);
            go.transform.localScale = Vector3.one * visualScale;
            if (orientToVel && vel.sqrMagnitude > 0.01f)
            {
                float ang = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
                go.transform.rotation = Quaternion.Euler(0f, 0f, ang);
                if (vel.x < 0f) go.transform.localScale = new Vector3(visualScale, -visualScale, 1f);
            }
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = 78;

            _projectiles.Add(new ActiveProjectile
            {
                go = go,
                sr = sr,
                owner = owner,
                target = target,
                pos = startPos,
                vel = vel,
                dmgMult = dmgMult,
                knockForce = knockForce,
                heavyKnock = heavyKnock,
                wallStunDur = wallStunDur,
                spinVisual = spinVisual,
                orientToVelocity = orientToVel,
                bouncesLeft = bounces,
                life = 2.6f,
                trailColor = trailCol,
                vineBoomOnCrit = vineOnCrit,
                vineBoomAlways = vineAlways,
                maxDistance = maxDistance,
                traveled = 0f,
                reportWhiff = reportWhiff,
                isUltProjectile = isUltProj
            });
        }

        private void StepProjectiles(float dt)
        {
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var p = _projectiles[i];
                if (p.go == null) { _projectiles.RemoveAt(i); continue; }

                p.life -= dt;
                if (p.life <= 0f)
                {
                    Destroy(p.go);
                    _projectiles.RemoveAt(i);
                    continue;
                }

                Vector2 step = p.vel * dt;
                p.pos += step;
                p.traveled += step.magnitude;
                p.go.transform.position = new Vector3(p.pos.x, p.pos.y, 0f);
                if (p.spinVisual)
                    p.go.transform.Rotate(0f, 0f, -860f * dt);

                p.trailTick += dt;
                if (p.trailTick >= 0.025f)
                {
                    p.trailTick = 0f;
                    Vfx2D.Instance?.SpawnTrailDot(p.pos, new Color(p.trailColor.r, p.trailColor.g, p.trailColor.b, 0.72f), 0.28f, 0.20f);
                }

                if (p.target != null && p.target.Hp > 0 && Vector2.Distance(p.pos, p.target.VisualCenter) <= (p.target.IsBoss ? 1.25f : 1.05f))
                {
                    if (p.vineBoomAlways)
                    {
                        Vfx2D.Instance?.SpawnClawMarks(p.target.VisualCenter, 1.65f);
                        Vfx2D.Instance?.SpawnGroundCrack(p.target.Pos, 1.35f);
                        _shakeIntensity = 0.75f;
                    }
                    DealDamage(p.owner, p.target, p.dmgMult, p.heavyKnock, p.knockForce, p.heavyKnock, p.wallStunDur, p.vineBoomOnCrit, p.vineBoomAlways, p.isUltProjectile);
                    Destroy(p.go);
                    _projectiles.RemoveAt(i);
                    continue;
                }

                if (p.traveled >= p.maxDistance)
                {
                    if (p.reportWhiff)
                    {
                        AudioManager.Instance?.PlayWhiff();
                        Vfx2D.Instance?.SpawnTrailDot(p.pos, new Color(0.85f, 0.90f, 1f, 0.65f), 0.55f, 0.28f);
                        OnFloatingText?.Invoke(new Vector3(p.pos.x, p.pos.y + 0.55f, 0f), "ISKA!", new Color(0.76f, 0.84f, 0.96f), 0.82f);
                    }
                    Destroy(p.go);
                    _projectiles.RemoveAt(i);
                    continue;
                }

                var clamp = Arena.ClampProjectile(p.pos);
                if (clamp.hitWall)
                {
                    if (p.bouncesLeft > 0)
                    {
                        p.bouncesLeft--;
                        p.pos = clamp.pos;
                        if (clamp.bounceNormal.sqrMagnitude > 0.01f)
                            p.vel = Vector2.Reflect(p.vel, clamp.bounceNormal.normalized);
                        AudioManager.Instance?.PlayRicochet();
                        Vfx2D.Instance?.SpawnStarburst(p.pos, Color.white, 0.65f);
                    }
                    else
                    {
                        Vfx2D.Instance?.SpawnStarburst(p.pos, p.trailColor, 0.75f);
                        if (p.reportWhiff)
                        {
                            AudioManager.Instance?.PlayWhiff();
                            OnFloatingText?.Invoke(new Vector3(p.pos.x, p.pos.y + 0.55f, 0f), "ISKA!", new Color(0.76f, 0.84f, 0.96f), 0.82f);
                        }
                        Destroy(p.go);
                        _projectiles.RemoveAt(i);
                        continue;
                    }
                }
            }
        }

        private void DealDamage(Fighter2D attacker, Fighter2D target, float mult, bool heavy, float knockForce, bool heavyKnockback, float wallStunDur, bool vineOnCrit, bool vineAlways, bool fromUlt)
        {
            if (attacker == null || target == null || target.Hp <= 0) return;

            // Delivering the lethal blow during Mortal Kombat FINISH HIM! -> Instant FATALITY!
            if (_inFinishHim && target == _finishHimVictim)
            {
                target.Hp = 0;
                ExecuteFatalityKo(target, fromUlt);
                return;
            }

            bool isCrit = UnityEngine.Random.value < attacker.CritChance;
            float raw = attacker.Atk * mult * (isCrit ? 1.65f : 1.0f);
            float defFactor = 100f / (100f + Mathf.Max(0, target.Def));
            int dmg = Mathf.Max(1, Mathf.RoundToInt(raw * defFactor));

            target.Hp = Mathf.Max(0, target.Hp - dmg);
            Vector2 dir = target.Pos - attacker.Pos;
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector2.right;
            target.TriggerHit(dir * knockForce, heavyKnockback, wallStunDur);

            if (vineAlways)
            {
                AudioManager.Instance?.PlayVineBoom();
                _hitStopTimer = Mathf.Max(_hitStopTimer, 0.06f);
                _shakeIntensity = Mathf.Max(_shakeIntensity, 0.52f);
                Vfx2D.Instance?.SpawnPainLines(target.Pos + new Vector2(0f, 0.72f), 1.3f);
            }
            else if (isCrit)
            {
                if (vineOnCrit) AudioManager.Instance?.PlayVineBoom();
                else AudioManager.Instance?.PlayCrit();
                // Classic MK TOASTY! easter egg occasionally pops on brutal heavy crits!
                if (heavy && UnityEngine.Random.value < 0.25f)
                {
                    AudioManager.Instance?.PlayMkToasty();
                    OnToasty?.Invoke(attacker.Config);
                }
                _hitStopTimer = Mathf.Max(_hitStopTimer, 0.05f);
                _shakeIntensity = Mathf.Max(_shakeIntensity, 0.36f);
                Vfx2D.Instance?.SpawnPainLines(target.Pos + new Vector2(0f, 0.72f), 1.15f);
            }
            else
            {
                if (heavy) AudioManager.Instance?.PlayBloodHit();
                else AudioManager.Instance?.PlayHit(false);
                if (heavy) _hitStopTimer = Mathf.Max(_hitStopTimer, 0.035f);
                _shakeIntensity = Mathf.Max(_shakeIntensity, heavy ? 0.26f : 0.14f);
            }

            Color numCol = isCrit ? new Color(1.0f, 0.36f, 0.12f) : Color.white;
            string label = isCrit ? $"{dmg}!" : dmg.ToString();
            Vfx2D.Instance?.SpawnHitFlare(target.VisualCenter, isCrit ? 1.48f : 1.08f);
            Vfx2D.Instance?.SpawnBloodSplatter(target.VisualCenter, dir, heavy || isCrit, false);
            Vfx2D.Instance?.SpawnDirectionalSparks(target.VisualCenter, dir, isCrit ? VisualFactory.Gold : VisualFactory.Crimson, isCrit ? 12 : 6);
            if (isCrit || heavy)
                Vfx2D.Instance?.SpawnStarburst(target.VisualCenter, VisualFactory.Gold, isCrit ? 1.38f : 1.02f);

            OnFloatingText?.Invoke(new Vector3(target.Pos.x + UnityEngine.Random.Range(-0.58f, 0.58f), target.Pos.y + UnityEngine.Random.Range(1.22f, 1.68f), 0f), label, numCol, isCrit ? 1.40f : 1.06f);
        }

        private bool TryTriggerCayciRespawn(Fighter2D victim, Fighter2D attacker)
        {
            if (victim == null || victim.Hp > 0 || victim.Config == null || victim.Config.id != "cayci_reis" || victim.HasUsedRespawn)
                return false;

            victim.HasUsedRespawn = true;
            int heal = Mathf.Max(30, Mathf.RoundToInt(victim.MaxHp * 0.22f));
            victim.Hp = heal;
            victim.StunTimer = 0f;
            victim.KnockVel = Vector2.zero;
            victim.HeavyKnockbackActive = false;
            victim.PendingWallStunDur = 0f;
            victim.GoldenAuraTimer = 3.2f;

            _hitStopTimer = 0.14f;
            _shakeIntensity = 0.65f;
            Vfx2D.Instance?.SpawnScreenDim(0.40f, 0.34f);
            Vfx2D.Instance?.SpawnShockwaveRing(victim.VisualCenter, VisualFactory.Gold, 5.0f, 0.54f);
            Vfx2D.Instance?.SpawnShockwaveRing(victim.VisualCenter, new Color(1.0f, 0.32f, 0.16f), 3.4f, 0.40f);
            AudioManager.Instance?.PlayCayciRespawn();
            OnCenterBanner?.Invoke("YİNE ÖLMEDİ!!", VisualFactory.Gold);
            OnFloatingText?.Invoke(new Vector3(victim.Pos.x, victim.Pos.y + 1.85f, 0f), $"ÖLMEDİM! +{heal} CAN", VisualFactory.Gold, 1.34f);

            if (attacker != null && attacker.Hp > 0)
            {
                Vector2 push = (attacker.VisualCenter - victim.VisualCenter);
                push = push.sqrMagnitude > 0.001f ? push.normalized : Vector2.right;
                attacker.TriggerHit(push * 10.5f, false, 0f);

                for (int i = -1; i <= 1; i++)
                {
                    float rad = i * 24f * Mathf.Deg2Rad;
                    Vector2 sdir = new Vector2(push.x * Mathf.Cos(rad) - push.y * Mathf.Sin(rad), push.x * Mathf.Sin(rad) + push.y * Mathf.Cos(rad)).normalized;
                    SpawnProjectile(victim, attacker, victim.VisualCenter + sdir * 0.55f, sdir * 11.2f, SpriteArt2D.GetTeaGlass(), 0.85f, 0.48f, 6.8f, false, 0f, true, false, 1, VisualFactory.Gold, false, false, 5.5f, false, false);
                }
            }
            return true;
        }

        private void CheckBattleEnd()
        {
            if (_battleEnded || _betweenRounds || _inFinishHim || _player == null || _enemy == null) return;

            if (_player.Hp <= 0 && TryTriggerCayciRespawn(_player, _enemy)) return;
            if (_enemy.Hp <= 0 && TryTriggerCayciRespawn(_enemy, _player)) return;

            if (_enemy.Hp <= 0 || _player.Hp <= 0)
            {
                bool playerWonRound = _enemy.Hp <= 0;
                Fighter2D loser = playerWonRound ? _enemy : _player;
                Fighter2D winner = playerWonRound ? _player : _enemy;

                int projectedWins = (playerWonRound ? _playerRoundsWon : _enemyRoundsWon) + 1;

                // MATCH-POINT DECIDING ROUND (2nd win) -> ENTER MORTAL KOMBAT "FINISH HIM!" PHASE!
                if (projectedWins >= 2)
                {
                    _inFinishHim = true;
                    _finishHimTimer = 4.2f;
                    _finishHimVictim = loser;
                    _finishHimKiller = winner;

                    loser.Hp = 1;
                    loser.IsFinishHimDizzy = true;
                    loser.StunTimer = 0f;
                    loser.KnockVel = Vector2.zero;

                    // Give the victor instant Skill 1 & Skill 2 Ulti for an epic MEME FATALITY!
                    winner.Skill1Cd = 0f;
                    winner.Skill2Cd = 0f;
                    winner.StunTimer = 0f;

                    // Clear stale projectiles so killer gets to deliver the clean finishing blow!
                    foreach (var pr in _projectiles)
                        if (pr.go != null) Destroy(pr.go);
                    _projectiles.Clear();

                    _hitStopTimer = 0.12f;
                    _shakeIntensity = 0.55f;
                    Vfx2D.Instance?.SpawnScreenDim(0.85f, 0.50f);
                    Vfx2D.Instance?.SpawnShockwaveRing(loser.VisualCenter, VisualFactory.Crimson, 4.4f, 0.52f);
                    AudioManager.Instance?.PlayMkFinishHim();
                    OnCenterBanner?.Invoke("FINISH HIM!", new Color(1.0f, 0.18f, 0.18f));
                    PushHud();
                    return;
                }

                // NON-DECIDING ROUND (1-0 or 1-1) -> Score Round Orb & Launch Next Round!
                if (playerWonRound) _playerRoundsWon++;
                else _enemyRoundsWon++;

                _betweenRounds = true;
                _roundTransitionTimer = 1.85f;
                _hitStopTimer = 0.08f;
                _slowMoTimer = 0.45f;
                _shakeIntensity = 0.52f;

                Vfx2D.Instance?.SpawnSpriteShatter(loser.VisualCenter, loser.GetHeroSprite(), loser.GetSpriteWorldScale(), !loser.FacingRight);
                loser.TriggerShatterDeath();
                AudioManager.Instance?.PlayKoBlast();
                // Show broadcast round result ribbon slightly AFTER impact/shatter so explosion takes visual priority!
                StartCoroutine(DelayedRoundEndBannerRoutine(playerWonRound ? $"RAUND {_roundNumber} SENİN" : $"RAUND {_roundNumber} RAKİBİN", playerWonRound ? VisualFactory.Turquoise : VisualFactory.Coral));
                PushHud();
            }
        }

        private IEnumerator DelayedRoundEndBannerRoutine(string msg, Color col)
        {
            yield return new WaitForSecondsRealtime(0.24f);
            OnCenterBanner?.Invoke(msg, col);
        }

        /// <summary>Launches each fighter's bespoke 2D Mortal Kombat Cinematic Fatality choreography!</summary>
        private void StartBespokeFatality(Fighter2D killer, Fighter2D victim)
        {
            if (killer == null || victim == null || _inFatalityCinematic || _battleEnded) return;
            _inFinishHim = false;
            _inFatalityCinematic = true;
            _battleEnded = true;
            _endTimer = 0f;
            _hasPendingUlt = false;

            foreach (var pr in _projectiles)
                if (pr.go != null) Destroy(pr.go);
            _projectiles.Clear();

            string fTitle;
            Color fCol;
            switch (killer.Config.id)
            {
                case "road_uncle":
                    fTitle = "PRIVATE PROPERTY FATALITY!";
                    fCol = new Color(1.0f, 0.72f, 0.14f);
                    break;
                case "swole_doge":
                    fTitle = "OMEGA ORA-ORA FATALITY!";
                    fCol = VisualFactory.Gold;
                    break;
                case "cayci_reis":
                    fTitle = "SON ÇAYLARRR!! FATALITY!";
                    fCol = new Color(1.0f, 0.34f, 0.14f);
                    break;
                case "oglum_bak_git":
                    fTitle = "OĞLUM BAK GİT FATALITY!";
                    fCol = new Color(1.0f, 0.50f, 0.12f);
                    break;
                case "arif_isik":
                    fTitle = "G.O.R.A. KAÇIRILMA FATALITY!";
                    fCol = new Color(0.22f, 0.98f, 0.70f);
                    break;
                default:
                    fTitle = "GEBEŞ METEOR FATALITY!";
                    fCol = new Color(0.24f, 0.96f, 0.46f);
                    break;
            }

            _koFocusPos = victim.VisualCenter;
            _koZoomTarget = 1.35f; // Cinema medium zoom during choreography, then tight 2.85x zoom on shatter!
            killer.HideHpBarForCinema = true;
            victim.HideHpBarForCinema = true;
            OnFatalityCinema?.Invoke(fTitle, fCol);
            PushHud();

            Vfx2D.Instance?.PlayFighterFatality(killer.Config.id, killer.VisualCenter, victim.transform, victim.VisualCenter, () =>
            {
                _inFatalityCinematic = false;
                ExecuteFatalityKo(victim, true);
            });
        }

        private void ExecuteFatalityKo(Fighter2D loser, bool wasUltFinisher)
        {
            _inFinishHim = false;
            _inFatalityCinematic = false;
            _battleEnded = true;
            _endTimer = 0f;
            _hitStopTimer = 0.10f;
            _slowMoTimer = 0.72f;
            _shakeIntensity = 0.78f;

            bool playerWon = (loser == _enemy);
            if (playerWon) _playerRoundsWon = 2;
            else _enemyRoundsWon = 2;

            loser.Hp = 0;
            loser.IsFinishHimDizzy = false;
            _koFocusPos = loser.VisualCenter;
            _koZoomTarget = 2.85f;

            Sprite loserSprite = loser.GetHeroSprite();
            float loserScale = loser.GetSpriteWorldScale();
            bool flipX = !loser.FacingRight;
            loser.TriggerShatterDeath();

            Vfx2D.Instance?.SpawnBloodSplatter(_koFocusPos, Vector2.up, true, true);
            Vfx2D.Instance?.SpawnSpriteShatter(_koFocusPos, loserSprite, loserScale, flipX);
            Vfx2D.Instance?.SpawnScreenDim(1.15f, 0.62f);
            OnCenterBanner?.Invoke("FATALITY!", new Color(1.0f, 0.18f, 0.18f));
            StartCoroutine(DelayedFatalityAnnouncerRoutine(wasUltFinisher, playerWon));
            PushHud();
        }

        private IEnumerator DelayedFatalityAnnouncerRoutine(bool wasUltFinisher, bool playerWon)
        {
            // Give the killer's deep-bass Fatality Ult shout ~0.26s to ring cleanly at impact, then drop MK "FATALITY!" + "TOASTY!!"
            yield return new WaitForSecondsRealtime(wasUltFinisher ? 0.26f : 0.05f);
            AudioManager.Instance?.PlayMkFatality();
            if (wasUltFinisher)
            {
                yield return new WaitForSecondsRealtime(0.45f);
                AudioManager.Instance?.PlayMkToasty();
                OnToasty?.Invoke((playerWon ? _player : _enemy)?.Config);
            }
        }

        private void FinishMatchAndSettle()
        {
            StopAllCoroutines();
            _inBattle = false;
            _hasPendingUlt = false;
            _betweenRounds = false;
            _inFinishHim = false;
            foreach (var pr in _projectiles)
                if (pr.go != null) Destroy(pr.go);
            _projectiles.Clear();
            AudioManager.Instance?.StopMusic();

            bool won = _playerRoundsWon >= 2;
            int enemyRemPct = (_enemy != null && _enemy.MaxHp > 0) ? Mathf.RoundToInt(((float)_enemy.Hp / _enemy.MaxHp) * 100f) : 0;

            int trophyDelta = won ? (_isBossStage ? 50 : 30) : -10;
            int coinsEarned = won
                ? (_isBossStage ? 500 : 140 + _stageNumber * 14) + _wallSlams * 10
                : Mathf.Max(30, Mathf.RoundToInt((100 - enemyRemPct) * 1.15f) + _playerRoundsWon * 35);

            Save.Data.trophies = Mathf.Max(0, Save.Data.trophies + trophyDelta);
            Save.Data.bestTrophies = Mathf.Max(Save.Data.bestTrophies, Save.Data.trophies);
            Save.Data.coins += coinsEarned;
            Save.Data.totalMatches++;
            if (won)
            {
                Save.Data.totalWins++;
                Save.Data.currentStage = _stageNumber + 1;
                var prog = Save.GetProgress(Save.Data.selectedFighterId);
                if (prog != null) prog.wins++;
                AudioManager.Instance?.PlayVictory();
            }
            else
            {
                AudioManager.Instance?.PlayDefeat();
            }

            CrateType? crate = won ? Save.AwardVictoryCrate() : null;
            Save.Save();

            OnMatchFinished?.Invoke(new MatchSummary
            {
                won = won,
                stageNumber = _stageNumber,
                isBossStage = _isBossStage,
                trophyDelta = trophyDelta,
                coinsEarned = coinsEarned,
                enemyRemainingHpPct = enemyRemPct,
                wallSlams = _wallSlams,
                winnerConfig = won ? _matchPCfg : _matchECfg,
                awardedCrate = crate
            });
        }

        private void UpdateCamera2D(float dt, bool isLobby)
        {
            var cam = Camera.main;
            if (cam == null) return;
            cam.orthographic = true;

            _shakeIntensity = Mathf.Max(0f, _shakeIntensity - dt * 2.4f);
            _zoomOffset = Mathf.Lerp(_zoomOffset, 0f, dt * 4.8f);

            float minOrthoForWidth = 4.78f / Mathf.Max(0.35f, cam.aspect);
            float baseOrtho = Mathf.Max(8.50f, minOrthoForWidth);

            float targetOrtho = isLobby
                ? baseOrtho
                : Mathf.Max(5.2f, baseOrtho - _zoomOffset - _koZoomTarget);
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetOrtho, dt * (_koZoomTarget > 0.1f ? 6.5f : 8f));

            Vector3 desired;
            if (isLobby)
                desired = new Vector3(0f, -0.55f, -10f);
            else if (_koZoomTarget > 0.1f)
                desired = new Vector3(_koFocusPos.x * 0.65f, _koFocusPos.y * 0.65f, -10f);
            else
                desired = new Vector3(0f, 0.0f, -10f);

            if (!isLobby && _shakeIntensity > 0.01f)
            {
                desired += new Vector3(
                    UnityEngine.Random.Range(-_shakeIntensity, _shakeIntensity),
                    UnityEngine.Random.Range(-_shakeIntensity, _shakeIntensity),
                    0f
                );
            }

            cam.transform.position = Vector3.Lerp(cam.transform.position, desired, dt * 10f);
            cam.transform.rotation = Quaternion.identity;
        }

        private void PushHud()
        {
            if (_player == null || _enemy == null) return;

            OnHudUpdated?.Invoke(new BattleHudState
            {
                inBattle = _inBattle,
                buttonsVisible = !_battleEnded && !_betweenRounds && _roundIntroTimer <= 0f,
                stageNumber = _stageNumber,
                isBossStage = _isBossStage,
                bossTitle = _enemyDisplayName,
                arenaName = Arena.CurrentConfig.displayName,
                roundNumber = _roundNumber,
                playerRoundsWon = _playerRoundsWon,
                enemyRoundsWon = _enemyRoundsWon,
                inFinishHim = _inFinishHim,
                countdownLabel = "",
                playerConfig = _player.Config,
                enemyConfig = _enemy.Config,
                enemyPlayerName = _enemyDisplayName,
                playerLevel = _player.Level,
                enemyLevel = _enemy.Level,
                playerHp = _player.Hp,
                playerMaxHp = _player.MaxHp,
                skill1Cd = _player.Skill1Cd,
                skill1MaxCd = _player.Skill1MaxCd,
                skill2Cd = _player.Skill2Cd,
                skill2MaxCd = _player.Skill2MaxCd,
                enemyHp = _enemy.Hp,
                enemyMaxHp = _enemy.MaxHp,
                playerStunned = _player.StunTimer > 0f,
                enemyStunned = _enemy.StunTimer > 0f,
                playerHpBarWorldPos = _player.OverheadHpBarWorldPos,
                playerTilt = _player.TiltAngle,
                enemyHpBarWorldPos = _enemy.OverheadHpBarWorldPos,
                enemyTilt = _enemy.TiltAngle,
                wallSlams = _wallSlams,
                playerInRange = Vector2.Distance(_player.VisualCenter, _enemy.VisualCenter) <= _player.Config.attackRange,
                ultTelegraphActive = _activeUltTelegraphs > 0
            });
        }
    }
}
