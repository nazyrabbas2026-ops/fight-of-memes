using MemeClash.Data;
using UnityEngine;

namespace MemeClash.Core
{
    /// <summary>
    /// Expressive Fight Me! Crazy Guys Clash-faithful 2D Arena Fighter!
    /// - Billiard-ball autonomous diagonal glide vector (GlideDir) + separate KnockVel impulse!
    /// - Crimson-red hit flash (exact 7:43) + hurt micro-jitter + comic pain lines!
    /// - Diagonal ~32 deg tilt of BOTH sprite AND overhead HP bar + white halo & orbiting golden stars when Wall-Slam Stunned (0:38, 1:34)!
    /// - Crisp overhead numeric HP bar (exact live HP number inside bar) + stun sub-bar + yellow hit-spark!
    /// - Supports giant Boss scaling + Texture-Shatter KO hide!
    /// </summary>
    public class Fighter2D : MonoBehaviour
    {
        public bool IsPlayer { get; private set; }
        public bool IsBoss { get; private set; }
        public FighterConfig Config { get; private set; }
        public int Level { get; private set; }

        public Vector2 Pos;
        public Vector2 GlideDir;    // Normalized diagonal billiard-ball glide direction
        public Vector2 KnockVel;    // Knockback impulse velocity (triggers Wall-Slam Stun on fast wall impact!)
        public bool FacingRight;

        public int Hp;
        public int MaxHp;
        public int Atk;
        public int Def;
        public float MoveSpeed;
        public float CritChance;

        public float Skill1Cd;
        public float Skill1MaxCd;
        public float Skill2Cd;
        public float Skill2MaxCd;

        public float StunTimer;
        public float StunMaxDuration = 1.2f;
        public float StunImmunityTimer;
        public float GoldenAuraTimer;
        public bool HeavyKnockbackActive;
        public float PendingWallStunDur;
        public bool HasUsedRespawn;
        public bool IsFinishHimDizzy;
        public bool HideHpBarForCinema;
        public bool IsShattered;
        public float TrailTick;

        // Multi-part Visual Rig (Clean Bare-Handed / Leather-Gloved Meme Brawlers — NO awkward glued props!)
        private Transform _bodyRoot;
        private SpriteRenderer _mainSprite;
        private readonly SpriteRenderer[] _outlineSprites = new SpriteRenderer[8];
        private SpriteRenderer _pedestalGlow;
        private SpriteRenderer _powerAura;
        private SpriteRenderer _rangeRing;
        private SpriteRenderer _aimSight;
        private Transform _stunRig;

        // Overhead Floating HP Bar + Stun Sub-Bar (Battle ONLY; crisp numeric label rendered by GameUIManager uGUI!)
        private Transform _hpBarRoot;
        private SpriteRenderer _hpFillRend;
        private SpriteRenderer _hpTrailRend;
        private SpriteRenderer _hpHitSpark;
        private SpriteRenderer _stunSubBarFill;
        private GameObject _stunSubBarBg;
        private float _hpTrailVal = 1f;
        private float _hpSparkTimer;

        // Animation Kinematics (Distinct Melee Strike vs Ranged Throw Whip vs Ult Charge vs Finish Him Dizzy!)
        private Vector2 _lungeOffset;
        private float _weaponSwingTimer;
        private float _throwWhipTimer;
        private float _ultChargeTimer;
        private float _windupTimer;
        private float _hitFlashTimer;
        private float _hurtJitterTimer;
        private float _bobPhase;
        private Vector2 _squash = Vector2.one;
        private float _tiltAngle;
        private bool _isLobbyMode;
        private float _heroBaseScale = 0.44f;

        public Vector2 VisualCenter => Pos + new Vector2(0f, 0.32f);
        public Vector3 OverheadHpBarWorldPos => _hpBarRoot != null ? _hpBarRoot.position : (transform.position + Vector3.up * 1.44f);
        public float TiltAngle => _tiltAngle;
        public Sprite GetHeroSprite() => _mainSprite != null ? _mainSprite.sprite : null;
        public float GetSpriteWorldScale() => _heroBaseScale;

        private static Sprite _unitBarSprite;
        private static Sprite GetUnitBarSprite()
        {
            if (_unitBarSprite != null) return _unitBarSprite;
            var t = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var cols = new Color[256];
            for (int i = 0; i < 256; i++) cols[i] = Color.white;
            t.SetPixels(cols);
            t.Apply();
            _unitBarSprite = Sprite.Create(t, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
            return _unitBarSprite;
        }

        public void Initialize(FighterConfig cfg, int level, int levelCap, bool isPlayer, Vector2 startPos, bool lobbyMode = false, bool isBoss = false, float bossHpMult = 1f)
        {
            Config = cfg;
            IsPlayer = isPlayer;
            IsBoss = isBoss;
            _isLobbyMode = lobbyMode;
            Pos = startPos;
            FacingRight = isPlayer;
            IsShattered = false;

            cfg.GetLeveledStats(level, levelCap, out MaxHp, out Atk, out Def, out CritChance, out MoveSpeed, out int eff);
            if (isBoss)
            {
                MaxHp = Mathf.RoundToInt(MaxHp * bossHpMult);
                Atk = Mathf.RoundToInt(Atk * 1.15f);
            }
            Level = eff;
            Hp = MaxHp;

            // Random energetic diagonal billiard glide angle (never purely flat horizontal/vertical!)
            float angDeg = isPlayer ? Random.Range(28f, 62f) * (Random.value > 0.5f ? 1f : -1f)
                                    : Random.Range(118f, 152f) * (Random.value > 0.5f ? 1f : -1f);
            GlideDir = new Vector2(Mathf.Cos(angDeg * Mathf.Deg2Rad), Mathf.Sin(angDeg * Mathf.Deg2Rad)).normalized;

            Skill1MaxCd = cfg.skill1.cooldown;
            Skill2MaxCd = cfg.skill2.cooldown;
            Skill1Cd = 0f;
            Skill2Cd = lobbyMode ? 0f : 5.5f; // Tactical opening buildup so players duke it out with Skill 1 before first Ulti!

            StunTimer = 0f;
            StunMaxDuration = 1.2f;
            StunImmunityTimer = 0f;
            GoldenAuraTimer = 0f;
            HeavyKnockbackActive = false;
            PendingWallStunDur = 0f;
            HasUsedRespawn = false;
            IsFinishHimDizzy = false;
            _throwWhipTimer = 0f;
            _ultChargeTimer = 0f;
            KnockVel = Vector2.zero;
            _hpTrailVal = 1f;
            _tiltAngle = 0f;

            BuildMultiPartRig();
            SyncVisuals();
        }

        private void BuildMultiPartRig()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            Color teamGlow = IsPlayer
                ? new Color(0.20f, 0.98f, 0.44f, 0.92f)
                : (IsBoss ? new Color(1.00f, 0.14f, 0.42f, 0.96f) : new Color(0.98f, 0.20f, 0.24f, 0.92f));

            _heroBaseScale = _isLobbyMode ? 0.86f : (IsBoss ? 0.62f : 0.52f);
            float spriteBaseY = _isLobbyMode ? -0.82f : (IsBoss ? -0.96f : -0.82f);

            // 1. Floor Shadow + Pedestal Spotlight
            var shGo = new GameObject("Shadow");
            shGo.transform.SetParent(transform, false);
            shGo.transform.localPosition = new Vector3(0f, -0.82f, 0f);
            shGo.transform.localScale = new Vector3(_isLobbyMode ? 2.8f : (IsBoss ? 2.6f : 2.1f), _isLobbyMode ? 0.85f : 0.65f, 1f);
            var shSr = shGo.AddComponent<SpriteRenderer>();
            shSr.sprite = VisualFactory.CircleSprite;
            shSr.color = new Color(0f, 0f, 0f, 0.44f);
            shSr.sortingOrder = 4;

            var pedGo = new GameObject("PedestalGlow");
            pedGo.transform.SetParent(transform, false);
            pedGo.transform.localPosition = new Vector3(0f, -0.82f, 0f);
            pedGo.transform.localScale = new Vector3(2.9f, 0.95f, 1f);
            _pedestalGlow = pedGo.AddComponent<SpriteRenderer>();
            _pedestalGlow.sprite = SpriteArt2D.GetRingShockwave();
            _pedestalGlow.color = _isLobbyMode ? new Color(1f, 0.86f, 0.30f, 0.85f) : new Color(teamGlow.r, teamGlow.g, teamGlow.b, IsBoss ? 0.60f : 0.28f);
            _pedestalGlow.sortingOrder = 5;

            // 1b. Tactical Floor Range Indicator (Melee Reach Circle vs Ranged Aim Sightline — Player Battle ONLY!)
            if (!_isLobbyMode && IsPlayer)
            {
                if (Config.rangeClass == CombatRangeClass.Melee)
                {
                    var rrGo = new GameObject("MeleeRangeRing");
                    rrGo.transform.SetParent(transform, false);
                    rrGo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                    rrGo.transform.localScale = Vector3.one * Config.attackRange;
                    _rangeRing = rrGo.AddComponent<SpriteRenderer>();
                    _rangeRing.sprite = SpriteArt2D.GetRangeRing();
                    _rangeRing.color = new Color(0.35f, 0.85f, 1f, 0.26f);
                    _rangeRing.sortingOrder = 6;
                }
                else
                {
                    var aimGo = new GameObject("RangedAimSight");
                    aimGo.transform.SetParent(transform, false);
                    aimGo.transform.localPosition = new Vector3(0f, 0.30f, 0f);
                    aimGo.transform.localScale = new Vector3(4.0f, 1.05f, 1f);
                    _aimSight = aimGo.AddComponent<SpriteRenderer>();
                    _aimSight.sprite = SpriteArt2D.GetTelegraphArrow();
                    _aimSight.color = new Color(1f, 0.72f, 0.28f, 0.24f);
                    _aimSight.sortingOrder = 6;
                }
            }

            // 2. Rising Power Aura Flame (Bosses + Ulti Ready!)
            var auraGo = new GameObject("PowerAura");
            auraGo.transform.SetParent(transform, false);
            auraGo.transform.localPosition = new Vector3(0f, -0.80f, 0f);
            auraGo.transform.localScale = new Vector3(IsBoss ? 1.85f : 1.38f, IsBoss ? 1.95f : 1.48f, 1f);
            _powerAura = auraGo.AddComponent<SpriteRenderer>();
            _powerAura.sprite = SpriteArt2D.GetAuraFlame();
            _powerAura.color = new Color(Config.accentColor.r, Config.accentColor.g, Config.accentColor.b, 0f);
            _powerAura.sortingOrder = 10;

            // 3. Animated Body Root
            var bodyGo = new GameObject("BodyRoot");
            bodyGo.transform.SetParent(transform, false);
            _bodyRoot = bodyGo.transform;

            Sprite heroSprite = VisualFactory.LoadFighterSprite(Config.resourcePath);

            // Crisp tight 8-way Neon Team Outline Silhouette
            float r = 0.055f;
            float d = r * 0.707f;
            Vector2[] offsets =
            {
                new Vector2(-r, 0f), new Vector2(r, 0f), new Vector2(0f, -r), new Vector2(0f, r),
                new Vector2(-d, -d), new Vector2(d, -d), new Vector2(-d, d), new Vector2(d, d)
            };
            for (int i = 0; i < 8; i++)
            {
                var og = new GameObject($"Glow_{i}");
                og.transform.SetParent(_bodyRoot, false);
                og.transform.localPosition = new Vector3(offsets[i].x, spriteBaseY + offsets[i].y, 0f);
                og.transform.localScale = Vector3.one * _heroBaseScale;
                var osr = og.AddComponent<SpriteRenderer>();
                osr.sprite = heroSprite;
                osr.color = _isLobbyMode ? new Color(1f, 0.85f, 0.32f, 0.28f) : teamGlow;
                osr.sortingOrder = 11;
                _outlineSprites[i] = osr;
            }

            // Main Character Sprite
            var mainGo = new GameObject("MainSprite");
            mainGo.transform.SetParent(_bodyRoot, false);
            mainGo.transform.localPosition = new Vector3(0f, spriteBaseY, 0f);
            mainGo.transform.localScale = Vector3.one * _heroBaseScale;
            _mainSprite = mainGo.AddComponent<SpriteRenderer>();
            _mainSprite.sprite = heroSprite;
            _mainSprite.sortingOrder = 12;

            // 4. Overhead Floating HP Bar + Stun Sub-Bar (Battle ONLY!)
            BuildOverheadHpBar();
            if (_hpBarRoot != null) _hpBarRoot.gameObject.SetActive(!_isLobbyMode);

            // 6. Wall-Slam Stun White Halo + 4 Orbiting Golden Stars (exact 0:38 & 1:34!)
            var stunGo = new GameObject("StunRig");
            stunGo.transform.SetParent(transform, false);
            stunGo.transform.localPosition = new Vector3(0f, IsBoss ? 1.40f : 1.08f, 0f);
            _stunRig = stunGo.transform;

            var haloGo = new GameObject("StunHalo");
            haloGo.transform.SetParent(_stunRig, false);
            var hsr = haloGo.AddComponent<SpriteRenderer>();
            hsr.sprite = SpriteArt2D.GetStunHalo();
            hsr.color = new Color(1f, 1f, 1f, 0.88f);
            hsr.sortingOrder = 57;
            haloGo.transform.localScale = Vector3.one * 0.78f;

            for (int i = 0; i < 4; i++)
            {
                var st = new GameObject($"Star_{i}");
                st.transform.SetParent(_stunRig, false);
                var ssr = st.AddComponent<SpriteRenderer>();
                ssr.sprite = SpriteArt2D.GetStarburst();
                ssr.color = VisualFactory.Gold;
                ssr.sortingOrder = 58;
                st.transform.localScale = Vector3.one * 0.24f;
            }
            _stunRig.gameObject.SetActive(false);
        }

        private void BuildOverheadHpBar()
        {
            var root = new GameObject("OverheadHP");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(0f, IsBoss ? 1.78f : 1.44f, 0f);
            _hpBarRoot = root.transform;

            // Thick black frame + crisp white inner rim + dark depleted backing
            AddBarQuad(root.transform, "InkRim", new Vector3(2.04f, 0.42f, 1f), new Color(0.04f, 0.05f, 0.09f), 49);
            AddBarQuad(root.transform, "OuterRim", new Vector3(1.94f, 0.34f, 1f), Color.white, 50);
            AddBarQuad(root.transform, "DarkBg", new Vector3(1.84f, 0.26f, 1f), new Color(0.07f, 0.08f, 0.13f), 51);

            var trailPivot = new GameObject("TrailPivot");
            trailPivot.transform.SetParent(root.transform, false);
            trailPivot.transform.localPosition = new Vector3(-0.90f, 0f, 0f);
            _hpTrailRend = AddBarQuad(trailPivot.transform, "Trail", new Vector3(1.80f, 0.22f, 1f), new Color(1f, 0.96f, 0.75f), 52, 0.90f);

            var fillPivot = new GameObject("FillPivot");
            fillPivot.transform.SetParent(root.transform, false);
            fillPivot.transform.localPosition = new Vector3(-0.90f, 0f, 0f);
            _hpFillRend = AddBarQuad(fillPivot.transform, "Fill", new Vector3(1.80f, 0.22f, 1f), IsPlayer ? new Color(0.26f, 0.95f, 0.24f) : new Color(0.98f, 0.24f, 0.16f), 53, 0.90f);

            // Yellow comic starburst spark on HP bar edge when struck!
            var sparkGo = new GameObject("HpHitSpark");
            sparkGo.transform.SetParent(root.transform, false);
            sparkGo.transform.localScale = Vector3.one * 0.50f;
            _hpHitSpark = sparkGo.AddComponent<SpriteRenderer>();
            _hpHitSpark.sprite = SpriteArt2D.GetStarburst();
            _hpHitSpark.color = new Color(1f, 0.85f, 0.12f, 0f);
            _hpHitSpark.sortingOrder = 56;

            // Thin Stun Duration Sub-Bar right beneath HP bar!
            _stunSubBarBg = new GameObject("StunSubBar");
            _stunSubBarBg.transform.SetParent(root.transform, false);
            _stunSubBarBg.transform.localPosition = new Vector3(0f, -0.28f, 0f);
            AddBarQuad(_stunSubBarBg.transform, "SubBg", new Vector3(1.54f, 0.12f, 1f), new Color(0.05f, 0.07f, 0.14f), 51);
            var subPivot = new GameObject("SubPivot");
            subPivot.transform.SetParent(_stunSubBarBg.transform, false);
            subPivot.transform.localPosition = new Vector3(-0.74f, 0f, 0f);
            _stunSubBarFill = AddBarQuad(subPivot.transform, "SubFill", new Vector3(1.48f, 0.08f, 1f), VisualFactory.Sky, 53, 0.74f);
            _stunSubBarBg.SetActive(false);
        }

        private SpriteRenderer AddBarQuad(Transform parent, string name, Vector3 scale, Color col, int order, float xOffset = 0f)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(xOffset, 0f, 0f);
            g.transform.localScale = scale;
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = GetUnitBarSprite();
            sr.color = col;
            sr.sortingOrder = order;
            return sr;
        }

        public void TriggerAttackSwing(Vector2 dir, float lungeDist = 0.45f, bool hideWeaponBriefly = false)
        {
            TriggerMeleeAttack(dir, lungeDist);
        }

        /// <summary>Explosive close-quarters melee lunge animation (forward lean + horizontal stretch smash!).</summary>
        public void TriggerMeleeAttack(Vector2 dir, float lungeDist = 0.52f)
        {
            _weaponSwingTimer = 0.28f;
            _lungeOffset = dir * lungeDist;
            _squash = new Vector2(1.30f, 0.78f);
        }

        /// <summary>Distinct ranged throwing animation (rear wind-up tilt -> whip-forward snap!).</summary>
        public void TriggerThrowAttack(Vector2 dir)
        {
            _throwWhipTimer = 0.32f;
            _lungeOffset = dir * 0.24f;
            _squash = new Vector2(0.84f, 1.22f);
        }

        /// <summary>Energetic vibrating power-up charge during Ultimate Telegraph!</summary>
        public void TriggerUltCharge(float dur)
        {
            _ultChargeTimer = Mathf.Max(_ultChargeTimer, dur);
        }

        public void TriggerHit(Vector2 knockVel, bool heavyKnockback, float wallStunDur = 1.15f)
        {
            _hitFlashTimer = 0.16f;
            _hurtJitterTimer = 0.16f;
            _hpSparkTimer = 0.26f;
            _squash = new Vector2(0.78f, 1.26f);
            KnockVel += knockVel;
            if (heavyKnockback)
            {
                HeavyKnockbackActive = true;
                PendingWallStunDur = Mathf.Max(PendingWallStunDur, wallStunDur);
            }
        }

        public void ApplyStun(float duration)
        {
            StunMaxDuration = StunTimer <= 0.01f ? duration : Mathf.Max(StunMaxDuration, duration);
            StunTimer = Mathf.Max(StunTimer, duration);
            StunImmunityTimer = duration + 4.5f; // Prevents chain-stunning!
            HeavyKnockbackActive = false;
            PendingWallStunDur = 0f;
        }

        /// <summary>Hides intact sprite immediately when Texture-Shatter K.O. Explosion spawns!</summary>
        public void TriggerShatterDeath()
        {
            IsShattered = true;
            if (_bodyRoot != null) _bodyRoot.gameObject.SetActive(false);
            if (_hpBarRoot != null) _hpBarRoot.gameObject.SetActive(false);
            if (_powerAura != null) _powerAura.gameObject.SetActive(false);
            if (_stunRig != null) _stunRig.gameObject.SetActive(false);
            if (_pedestalGlow != null) _pedestalGlow.gameObject.SetActive(false);
            if (_rangeRing != null) _rangeRing.gameObject.SetActive(false);
            if (_aimSight != null) _aimSight.gameObject.SetActive(false);
            var sh = transform.Find("Shadow");
            if (sh != null) sh.gameObject.SetActive(false);
        }

        /// <summary>Updates the live floor reach ring (Melee) or ranged throw sightline (Ranged) for the player!</summary>
        public void UpdateRangeIndicator(Vector2 rivalVisualCenter, bool active)
        {
            if (IsShattered || _isLobbyMode || !IsPlayer) return;
            Vector2 delta = rivalVisualCenter - VisualCenter;
            float dist = delta.magnitude;
            bool s1Ready = Skill1Cd <= 0f && StunTimer <= 0f;

            if (_rangeRing != null)
            {
                _rangeRing.gameObject.SetActive(active && Hp > 0);
                if (active && Hp > 0)
                {
                    bool inReach = dist <= Config.attackRange;
                    float pulse = 0.82f + 0.18f * Mathf.Sin(Time.time * (inReach ? 11f : 4f));
                    _rangeRing.color = inReach
                        ? (s1Ready ? new Color(0.24f, 1.0f, 0.48f, 0.52f * pulse) : new Color(1.0f, 0.85f, 0.28f, 0.30f))
                        : new Color(0.45f, 0.78f, 1.0f, 0.20f);
                }
            }

            if (_aimSight != null)
            {
                _aimSight.gameObject.SetActive(active && Hp > 0);
                if (active && Hp > 0)
                {
                    float ang = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
                    _aimSight.transform.localRotation = Quaternion.Euler(0f, 0f, ang);
                    float visLen = Mathf.Clamp(dist, 2.2f, 5.2f);
                    _aimSight.transform.localScale = new Vector3(visLen, 1.0f, 1f);
                    _aimSight.color = s1Ready
                        ? new Color(1.0f, 0.62f, 0.22f, 0.34f)
                        : new Color(0.75f, 0.82f, 0.92f, 0.14f);
                }
            }
        }

        public void TickVisuals(float dt, Arena2D arena, bool isLobby)
        {
            if (IsShattered) return;
            _isLobbyMode = isLobby;
            _bobPhase += dt * (isLobby ? 3.4f : 7.0f);
            _lungeOffset = Vector2.Lerp(_lungeOffset, Vector2.zero, Mathf.Clamp01(dt * 15f));
            _squash = Vector2.Lerp(_squash, Vector2.one, Mathf.Clamp01(dt * 14f));

            if (_windupTimer > 0f) _windupTimer -= dt;
            if (_weaponSwingTimer > 0f) _weaponSwingTimer -= dt;
            if (_throwWhipTimer > 0f) _throwWhipTimer -= dt;
            if (_ultChargeTimer > 0f) _ultChargeTimer -= dt;
            if (StunImmunityTimer > 0f) StunImmunityTimer = Mathf.Max(0f, StunImmunityTimer - dt);
            if (GoldenAuraTimer > 0f) GoldenAuraTimer = Mathf.Max(0f, GoldenAuraTimer - dt);
            if (_hitFlashTimer > 0f) _hitFlashTimer -= dt;
            if (_hurtJitterTimer > 0f) _hurtJitterTimer -= dt;
            if (_hpSparkTimer > 0f) _hpSparkTimer -= dt;

            float targetPct = MaxHp > 0 ? Mathf.Clamp01((float)Hp / MaxHp) : 0f;
            _hpTrailVal = Mathf.MoveTowards(_hpTrailVal, targetPct, dt * 0.60f);

            // Mortal Kombat FINISH HIM dizzy sway OR Wall-Slam Stun tilt!
            float desiredTilt = IsFinishHimDizzy
                ? Mathf.Sin(Time.time * 5.2f) * 20f
                : ((!isLobby && StunTimer > 0f) ? (FacingRight ? -28f : 28f) : 0f);
            _tiltAngle = Mathf.Lerp(_tiltAngle, desiredTilt, Mathf.Clamp01(dt * 14f));

            Vector2 jitter = (_hurtJitterTimer > 0f ? Random.insideUnitCircle * 0.14f : Vector2.zero)
                + (_ultChargeTimer > 0f ? Random.insideUnitCircle * 0.07f : Vector2.zero);

            if (!isLobby && arena != null)
            {
                var visualClamped = arena.ClampFighter(Pos + _lungeOffset);
                transform.position = new Vector3(visualClamped.pos.x + jitter.x, visualClamped.pos.y + jitter.y, 0f);
            }
            else
            {
                transform.position = new Vector3(Pos.x, Pos.y, 0f);
            }

            SyncVisuals();
        }

        private void SyncVisuals()
        {
            if (IsShattered) return;
            int depthOrder = 10 + Mathf.RoundToInt((4f - Pos.y) * 3f);

            if (_bodyRoot != null)
            {
                float hop = _isLobbyMode ? Mathf.Sin(_bobPhase) * 0.05f : Mathf.Sin(_bobPhase) * 0.04f;
                float breath = Mathf.Sin(_bobPhase) * 0.025f;
                _bodyRoot.localPosition = new Vector3(0f, hop, 0f);

                float flip = FacingRight ? 1f : -1f;
                _bodyRoot.localScale = new Vector3(_squash.x * flip, _squash.y + breath, 1f);
                // Expressive Melee Slam Lean vs Ranged Rear-Windup-To-Whip Throw Rotation!
                float meleeLean = _weaponSwingTimer > 0f ? (-18f * flip * (_weaponSwingTimer / 0.28f)) : 0f;
                float throwAngle = 0f;
                if (_throwWhipTimer > 0f)
                {
                    float tp = 1f - (_throwWhipTimer / 0.32f); // 0 -> 1
                    throwAngle = tp < 0.32f
                        ? Mathf.Lerp(0f, 22f * flip, tp / 0.32f)
                        : Mathf.Lerp(-20f * flip, 0f, (tp - 0.32f) / 0.68f);
                }
                _bodyRoot.localRotation = Quaternion.Euler(0f, 0f, _tiltAngle + meleeLean + throwAngle);
            }

            // Hit Flash OR Mortal Kombat FINISH HIM crimson-dazed tint!
            if (_mainSprite != null)
            {
                _mainSprite.sortingOrder = depthOrder + 2;
                if (_hitFlashTimer > 0.11f)
                    _mainSprite.color = new Color(2.2f, 2.2f, 2.2f, 1f);
                else if (_hitFlashTimer > 0f)
                    _mainSprite.color = new Color(1.0f, 0.50f, 0.46f, 1f);
                else if (IsFinishHimDizzy)
                    _mainSprite.color = Color.Lerp(new Color(0.85f, 0.42f, 0.42f, 1f), new Color(1.0f, 0.80f, 0.80f, 1f), 0.5f + 0.5f * Mathf.Sin(Time.time * 10f));
                else
                    _mainSprite.color = Color.white;
            }

            foreach (var osr in _outlineSprites)
                if (osr != null) osr.sortingOrder = depthOrder + 1;

            if (_pedestalGlow != null && _isLobbyMode)
            {
                float p = 0.85f + 0.15f * Mathf.Sin(Time.time * 4f);
                _pedestalGlow.color = new Color(1f, 0.86f, 0.30f, 0.72f * p);
            }

            // Blazing Power Aura when Golden Super-Aura Active, Ulti Skill 2 is Ready, OR Fighter is a Boss!
            if (_powerAura != null)
            {
                _powerAura.sortingOrder = depthOrder;
                bool goldenSuper = !_isLobbyMode && Hp > 0 && GoldenAuraTimer > 0f;
                bool showAura = goldenSuper || (!_isLobbyMode && Hp > 0 && (IsBoss || Skill2Cd <= 0f));
                float pulse = 0.65f + 0.35f * Mathf.Sin(Time.time * (goldenSuper ? 18f : 12f));
                Color ac = goldenSuper ? new Color(1.0f, 0.88f, 0.14f) : (IsBoss ? new Color(1.0f, 0.18f, 0.32f) : Config.accentColor);
                _powerAura.color = showAura ? new Color(ac.r, ac.g, ac.b, (goldenSuper ? 0.92f : (IsBoss ? 0.78f : 0.62f)) * pulse) : Color.clear;
                _powerAura.transform.localScale = Vector3.one * (goldenSuper ? (1.72f + pulse * 0.22f) : (IsBoss ? 1.85f : 1.38f));
            }

            if (_hpBarRoot != null)
            {
                _hpBarRoot.gameObject.SetActive(!_isLobbyMode && !HideHpBarForCinema && Hp > 0);
                if (!_isLobbyMode && !HideHpBarForCinema && Hp > 0)
                {
                    // Tilt HP bar together with stunned fighter (exact 0:38 & 1:34!)
                    _hpBarRoot.localRotation = Quaternion.Euler(0f, 0f, _tiltAngle * 0.75f);

                    float pct = MaxHp > 0 ? Mathf.Clamp01((float)Hp / MaxHp) : 0f;
                    if (_hpFillRend != null) _hpFillRend.transform.parent.localScale = new Vector3(pct, 1f, 1f);
                    if (_hpTrailRend != null) _hpTrailRend.transform.parent.localScale = new Vector3(Mathf.Max(pct, _hpTrailVal), 1f, 1f);

                    if (_hpHitSpark != null)
                    {
                        float sa = Mathf.Clamp01(_hpSparkTimer / 0.26f);
                        _hpHitSpark.color = new Color(1f, 0.85f, 0.12f, sa);
                        _hpHitSpark.transform.localPosition = new Vector3(Mathf.Lerp(-0.90f, 0.90f, pct), 0f, 0f);
                        _hpHitSpark.transform.localScale = Vector3.one * (0.36f + sa * 0.28f);
                    }

                    if (_stunSubBarBg != null)
                    {
                        bool st = StunTimer > 0f;
                        _stunSubBarBg.SetActive(st);
                        if (st && _stunSubBarFill != null)
                            _stunSubBarFill.transform.parent.localScale = new Vector3(Mathf.Clamp01(StunTimer / Mathf.Max(0.1f, StunMaxDuration)), 1f, 1f);
                    }
                }
            }

            if (_stunRig != null)
            {
                bool st = !_isLobbyMode && (StunTimer > 0f || IsFinishHimDizzy) && Hp > 0;
                _stunRig.gameObject.SetActive(st);
                if (st)
                {
                    _stunRig.localRotation = Quaternion.Euler(0f, 0f, _tiltAngle * 0.5f);
                    for (int i = 1; i < _stunRig.childCount; i++) // child 0 is StunHalo
                    {
                        float a = Time.time * 7.2f + (i - 1) * (Mathf.PI * 0.5f);
                        _stunRig.GetChild(i).localPosition = new Vector3(Mathf.Cos(a) * 0.68f, Mathf.Sin(a) * 0.24f, 0f);
                    }
                }
            }
        }
    }
}
