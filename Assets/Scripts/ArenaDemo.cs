using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FightOfMemes
{
    public sealed partial class ArenaDemo : MonoBehaviour
    {
        private const float StepSeconds = 1f / 60f;
        private static readonly Color Ink = new Color32(13, 17, 24, 255);
        private static readonly Color Panel = new Color32(24, 30, 39, 255);
        private static readonly Color Paper = new Color32(242, 233, 214, 255);
        private static readonly Color Muted = new Color32(164, 177, 193, 255);
        private static readonly Color Cyan = new Color32(110, 207, 229, 255);
        private static readonly Color Orange = new Color32(247, 180, 86, 255);

        private readonly Duel duel = new();
        private readonly FighterView[] fighters = new FighterView[2];
        private readonly Texture2D[][] art = new Texture2D[2][];
        private readonly Texture2D[] portraits = new Texture2D[2];
        private Font font;
        private RectTransform root, stage, result;
        private Text message, hint, resultTitle, resultDetail, resultReward, subtitle, matchClock;
        private Button strike, ultimate;
        private Text strikeLabel, ultimateLabel, strikeName, ultimateName;
        private RectTransform strikeMeter, ultimateMeter;
        private AudioSource voice, impacts;
        private AudioClip roadVoice, strikeSound, ultimateSound, readySound;
        private Texture2D shadow, flash, shockRing;
        private float accumulator, subtitleUntil, resultDelay, shakeLeft, shakeStrength;
        private bool resultShown, rewardSaved;
        private int matchGold;
        private Rect lastSafeArea;

        private void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int kind = 0; kind < 2; kind++)
            {
                string label = kind == 0 ? "Road" : "Doge";
                art[kind] = new Texture2D[6];
                for (int frame = 0; frame < 6; frame++)
                    art[kind][frame] = LoadTexture(label + frame);
                portraits[kind] = LoadTexture(label + "Portrait");
            }

            shadow = LoadTexture("Shadow");
            flash = LoadTexture("Flash");
            shockRing = LoadTexture("ShockRing");
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            impacts = gameObject.AddComponent<AudioSource>();
            impacts.playOnAwake = false;
            roadVoice = Resources.Load<AudioClip>("Fight/HitTheRoadDude");
            strikeSound = Resources.Load<AudioClip>("Fight/Strike");
            ultimateSound = Resources.Load<AudioClip>("Fight/Impact");
            readySound = Resources.Load<AudioClip>("Fight/Ready");
            progress = new GameProgress(System.IO.Path.Combine(Application.persistentDataPath, "profile-v1.json"));

            BuildInterface();
            BuildShell();
            duel.MoveStarted += OnMove;
            duel.Hit += OnHit;
            GoHome();
        }

        private void Update()
        {
            Resize();
            Keyboard keys = Keyboard.current;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            if (page != ScreenPage.Arena)
            {
                if (page == ScreenPage.Home && keys?.enterKey.wasPressedThisFrame == true)
                    StartRound(progress.Selected);
                else if (page != ScreenPage.Home && keys?.escapeKey.wasPressedThisFrame == true)
                    GoHome();
                else
                    UpdateShell(dt);
                return;
            }

            if (keys != null)
            {
                if (keys.escapeKey.wasPressedThisFrame)
                {
                    GoHome();
                    return;
                }
                if (resultShown && keys.enterKey.wasPressedThisFrame)
                    StartRound(duel.Player.Kind);
                if (strike.interactable && keys.digit1Key.wasPressedThisFrame)
                    duel.UseMove(duel.Player, MoveKind.Strike);
                if (ultimate.interactable && keys.digit2Key.wasPressedThisFrame)
                    duel.UseMove(duel.Player, MoveKind.Ultimate);
            }

            accumulator += dt;
            while (accumulator >= StepSeconds)
            {
                MatchPhase previous = duel.Phase;
                duel.Step(StepSeconds);
                if (previous == MatchPhase.Ready && duel.Phase == MatchPhase.Fighting)
                    Play(readySound, 0.65f);
                if (previous == MatchPhase.Fighting && duel.Phase == MatchPhase.Finished)
                    SettleMatch();
                accumulator -= StepSeconds;
            }

            shakeLeft = Mathf.Max(0f, shakeLeft - dt);
            float shake = Mathf.Sin(shakeLeft * 121f) * shakeLeft * shakeStrength;
            stage.anchoredPosition = new Vector2(shake, shake * 0.45f);
            DrawFighter(fighters[0], duel.Player, dt);
            DrawFighter(fighters[1], duel.Opponent, dt);
            if (fighters[0].Body.anchoredPosition.y > fighters[1].Body.anchoredPosition.y)
                fighters[0].Body.SetAsFirstSibling();
            else
                fighters[1].Body.SetAsFirstSibling();

            DrawControls();
            if (duel.Phase == MatchPhase.Finished && !resultShown)
            {
                resultDelay += dt;
                if (resultDelay >= 0.70f)
                    PresentResult();
            }
        }

        private void BuildInterface()
        {
            var canvasObject = new GameObject("Maç arayüzü", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var canvasRect = canvas.GetComponent<RectTransform>();

            var events = new GameObject("Dokunma ve fare", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(transform);
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            root = Place(canvasRect, "Dikey görünüm", 0, 0, 540, 960);
            Tint(root, Ink);
            arenaPanel = Place(root, "Dövüş ekranı", 0, 0, 540, 960);
            Label(arenaPanel, "FIGHT OF MEMES", 0, 439, 470, 38, 24, Paper, bold: true);
            MakeHeader(0, -126);
            MakeHeader(1, 126);
            matchClock = Label(arenaPanel, "", 0, 282, 108, 24, 15, Muted, bold: true);

            var stageMask = Box(arenaPanel, "Arena alanı", 0, -7, 540, 540, Ink);
            stageMask.gameObject.AddComponent<RectMask2D>();
            stage = Place(stageMask, "Arena sahnesi", 0, 0, 540, 540);
            Picture(stage, "Arena illüstrasyonu", LoadTexture("Arena"), 0, 0, 540, 540);
            Box(arenaPanel, "Üst çizgi", 0, 263, 540, 2, Panel);
            Box(arenaPanel, "Alt çizgi", 0, -277, 540, 2, Panel);
            var shadows = Place(stage, "Zemin gölgeleri", 0, 0, 1, 1);
            var sprites = Place(stage, "Dövüşçü çizimleri", 0, 0, 1, 1);
            var effects = Place(stage, "Darbe efektleri", 0, 0, 1, 1);
            MakeFighter(0, shadows, sprites, effects);
            MakeFighter(1, shadows, sprites, effects);

            message = Label(arenaPanel, "", 0, 227, 450, 65, 35, Paper, bold: true);
            subtitle = Label(arenaPanel, "", 0, -243, 500, 40, 22, Paper, bold: true);
            hint = Label(arenaPanel, "", 0, -313, 495, 30, 17, Muted);
            strike = MakeButton(arenaPanel, "VURUŞ", -129, -389, 226, 99, Cyan,
                () => duel.UseMove(duel.Player, MoveKind.Strike), out strikeLabel, underline: false);
            ultimate = MakeButton(arenaPanel, "ULTİ", 129, -389, 226, 99, Orange,
                () => duel.UseMove(duel.Player, MoveKind.Ultimate), out ultimateLabel, underline: false);
            strikeLabel.rectTransform.anchoredPosition = Vector2.up * 10;
            ultimateLabel.rectTransform.anchoredPosition = Vector2.up * 10;
            strikeName = Label(strike.transform, "", 0, -22, 210, 20, 13, Muted);
            ultimateName = Label(ultimate.transform, "", 0, -22, 210, 20, 13, Muted);
            strikeMeter = MakeMeter(strike.transform, -46, 226, 5, Cyan);
            ultimateMeter = MakeMeter(ultimate.transform, -46, 226, 5, Orange);

            if (Application.platform is RuntimePlatform.WindowsPlayer or RuntimePlatform.WindowsEditor)
                Label(arenaPanel, "1  Vuruş     ·     2  Ulti     ·     Esc  Ana Sayfa", 0, -457, 440, 23, 14, Muted);

            result = Box(arenaPanel, "Maç sonucu", 0, -7, 476, 330, Panel);
            Box(result, "Sonuç vurgusu", 0, 164, 476, 3, Orange);
            resultTitle = Label(result, "", 0, 94, 440, 70, 36, Paper, bold: true);
            resultDetail = Label(result, "", 0, 51, 440, 29, 16, Muted, bold: true);
            resultReward = Label(result, "", 0, 8, 440, 32, 21, Gold, bold: true);
            MakeButton(result, "RÖVANŞ", -104, -53, 190, 55, Cyan,
                () => StartRound(duel.Player.Kind), out _);
            MakeButton(result, "ANA SAYFA", 104, -53, 190, 55, Gold, GoHome, out _);
            MakeButton(result, "TARAF DEĞİŞTİR", 0, -118, 398, 45, Orange,
                () => StartRound(duel.Opponent.Kind), out _);
        }

        private void Resize()
        {
            Rect area = Screen.safeArea;
            if (area == lastSafeArea)
                return;

            lastSafeArea = area;
            float scale = Mathf.Min(area.width / 540f, area.height / 960f);
            root.localScale = Vector3.one * scale;
            root.anchoredPosition = area.center - new Vector2(Screen.width, Screen.height) * 0.5f;
        }

        private void MakeHeader(int index, float x)
        {
            Color tone = index == 0 ? Cyan : Orange;
            var card = Box(arenaPanel, "Dövüşçü durumu", x, 354, 244, 113, Panel);
            Box(card, "Takım şeridi", 0, 55, 244, 3, tone);
            RawImage portrait = Picture(card, "Portre", null, -82, 1, 67, 94);
            Text name = Label(card, "", 36, 25, 160, 22, 15, Paper, bold: true);
            Text health = Label(card, "", 36, -28, 160, 19, 14, Muted);
            var bar = Box(card, "Can barı", 36, -3, 154, 14, Ink);
            var damageBar = MakeFill(bar, 14, new Color32(163, 79, 73, 255));
            var barFill = MakeFill(bar, 14, tone);
            fighters[index] = new FighterView
            {
                Portrait = portrait, Name = name, Health = health, Bar = barFill, DamageBar = damageBar,
            };
        }

        private void MakeFighter(int index, RectTransform shadows, RectTransform sprites, RectTransform effects)
        {
            var view = fighters[index];
            view.Shadow = Picture(shadows, "Temas gölgesi", shadow, 0, 0, 101, 28);
            view.Ring = Picture(shadows, "Zemin sarsıntısı", shockRing, 0, 0, 130, 60);
            view.Body = Place(sprites, "Dövüşçü", 0, 0, 1, 1);
            view.Sprite = Picture(view.Body, "Kare", null, 0, 76, 199, 166);
            view.Flash = Picture(effects, "Vuruş parlaması", flash, 0, 0, 110, 110);
            view.Damage = Label(effects, "", 0, 0, 130, 50, 29, Paper, bold: true);
        }

        private void StartRound(FighterKind kind)
        {
            voice.Stop();
            impacts.Stop();
            progress.Select(kind);
            duel.Reset(kind, playerLevel: progress.Level(kind));
            accumulator = resultDelay = shakeLeft = 0f;
            resultShown = false;
            matchGold = 0;
            rewardSaved = false;
            subtitleUntil = 0f;
            result.gameObject.SetActive(false);
            SyncHeader(fighters[0], duel.Player);
            SyncHeader(fighters[1], duel.Opponent);
            strikeName.text = kind == FighterKind.Road ? "PRIVATE PROPERTY" : "MUCH MUSCLE";
            ultimateName.text = kind == FighterKind.Road ? "HIT THE ROAD, DUDE!" : "MY DAD AT 17";
            ShowPage(ScreenPage.Arena);
            Resize();
        }

        private void SyncHeader(FighterView view, Fighter fighter)
        {
            view.Name.text = FighterName(fighter.Kind);
            view.Portrait.texture = portraits[(int)fighter.Kind];
            view.ImpactLeft = view.Travel = 0f;
            view.LastGround = Project(fighter.Position);
            view.TrailingHealth = 1f;
        }

        private static Vector2 Project(Vector2 position) => new(position.x * 274f, -12f + position.y * 216f);

        private void DrawFighter(FighterView view, Fighter fighter, float dt)
        {
            Vector2 ground = Project(fighter.Position);
            float depth = 1f - fighter.Position.y * 0.21f;
            Vector2 movement = ground - view.LastGround;
            float speed = dt > 0f ? movement.magnitude / (dt * 125f) : 0f;
            float activeSpeed = fighter.CanAct ? Mathf.Clamp01(speed) : 0f;
            view.Travel = Mathf.MoveTowards(view.Travel, activeSpeed, dt * 9f);
            view.LastGround = ground;
            float walk = Mathf.Sin(duel.Time * (fighter.Kind == FighterKind.Road ? 15f : 19f));
            float breathe = Mathf.Sin(Time.unscaledTime * 3f + (int)fighter.Kind) * 1.25f;
            float lift = fighter.Stagger > 0f ? Mathf.Sin(view.ImpactLeft * 7f) * 5f : 0f;
            float sway = walk * view.Travel * 5.5f + breathe * (1f - view.Travel) + lift;
            view.Body.anchoredPosition = ground;

            Color color = fighter.Health == 0 ? new Color(0.55f, 0.55f, 0.55f, 0.85f) : Color.white;
            view.Sprite.color = Color.Lerp(color, view.Effect, Mathf.Clamp01(fighter.Stagger * 3f) * 0.46f);
            view.Sprite.rectTransform.anchoredPosition = new Vector2(0, 76f * depth + sway) + AttackMotion(fighter);
            view.Sprite.rectTransform.localScale = new Vector3(fighter.Facing.x >= 0 ? depth : -depth, depth, 1);
            float facing = fighter.Facing.x >= 0 ? 1f : -1f;
            float lean = -movement.x * view.Travel + walk * view.Travel * 1.8f;
            float recoil = fighter.Stagger * 61f * facing;
            view.Sprite.rectTransform.localEulerAngles = new Vector3(0, 0,
                fighter.Health == 0 ? 24f * facing : lean + recoil);
            view.Sprite.texture = art[(int)fighter.Kind][Pose(fighter)];

            view.Shadow.rectTransform.anchoredPosition = ground;
            view.Shadow.rectTransform.localScale = Vector3.one * depth;
            view.ImpactLeft = Mathf.Max(0f, view.ImpactLeft - dt);
            float opacity = Mathf.Clamp01(view.ImpactLeft / 0.25f);
            float impactAge = 1f - Mathf.Clamp01(view.ImpactLeft / view.ImpactDuration);
            float flashStrength = Mathf.Clamp01(1f - impactAge * 2.7f) * opacity;
            view.Flash.color = WithAlpha(view.Effect, flashStrength * 0.86f);
            view.Flash.rectTransform.anchoredPosition = view.EffectOrigin;
            view.Flash.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.60f, view.LargeHit ? 1.60f : 1.1f, impactAge);
            view.Ring.color = WithAlpha(view.Effect, view.LargeHit ? opacity * (1f - impactAge) : 0f);
            view.Ring.rectTransform.anchoredPosition = view.EffectOrigin - Vector2.up * 59f;
            view.Ring.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.26f, 2.1f, impactAge);
            view.Damage.color = WithAlpha(view.Effect, opacity);
            view.Damage.rectTransform.anchoredPosition = view.EffectOrigin + Vector2.up * (53f - view.ImpactLeft * 68f);
            view.Damage.fontSize = view.LargeHit ? 37 : 29;
            view.Health.text = $"{fighter.Health} / {fighter.MaxHealth}   ·   SV {fighter.Level}";
            float health = (float)fighter.Health / fighter.MaxHealth;
            view.TrailingHealth = Mathf.MoveTowards(view.TrailingHealth, health, dt * 0.76f);
            SetFill(view.Bar, 154f, health);
            SetFill(view.DamageBar, 154f, view.TrailingHealth);
        }

        private static Vector2 AttackMotion(Fighter fighter)
        {
            if (fighter.ActiveMove is not { } kind || fighter.Health == 0)
                return Vector2.zero;

            Move move = Move.For(fighter.Kind, kind);
            float towardHit = Mathf.Clamp01(fighter.MoveTime / move.FirstHit);
            float windup = Mathf.Sin(towardHit * Mathf.PI) * -4f;
            float first = Mathf.Clamp01(1f - Mathf.Abs(fighter.MoveTime - move.FirstHit) / 0.12f);
            float second = move.SecondDamage > 0 ? Mathf.Clamp01(1f - Mathf.Abs(fighter.MoveTime - move.SecondHit) / 0.12f) : 0f;
            float thrust = windup + Mathf.Max(first, second) * (kind == MoveKind.Ultimate ? 13f : 8f);
            return fighter.Facing * thrust;
        }

        private static int Pose(Fighter fighter)
        {
            if (fighter.ActiveMove == MoveKind.Strike)
                return fighter.MoveTime < Move.For(fighter.Kind, MoveKind.Strike).FirstHit ? 1 : 2;

            if (fighter.ActiveMove == MoveKind.Ultimate)
            {
                Move move = Move.For(fighter.Kind, MoveKind.Ultimate);
                float hit = move.FirstHit;
                if (fighter.Kind == FighterKind.Road)
                    return fighter.MoveTime < hit * 0.78f ? 3 : fighter.MoveTime < hit ? 4 : 5;
                return fighter.MoveTime < hit ? 3 : fighter.MoveTime < move.SecondHit ? 4 : 5;
            }

            return 0;
        }

        private void DrawControls()
        {
            Fighter fighter = duel.Player;
            bool fighting = duel.Phase == MatchPhase.Fighting;
            strike.interactable = fighting && fighter.CanAct && fighter.StrikeWait <= 0f;
            ultimate.interactable = fighting && fighter.CanAct && fighter.UltimateWait <= 0f;
            strikeLabel.text = fighting && fighter.StrikeWait > 0f ? $"VURUŞ  {fighter.StrikeWait:0.0}" : "VURUŞ";
            ultimateLabel.text = fighting && fighter.UltimateWait > 0f ? $"ULTİ  {fighter.UltimateWait:0.0}" : "ULTİ";
            SetFill(strikeMeter, 226f, FillFor(fighter, MoveKind.Strike));
            SetFill(ultimateMeter, 226f, FillFor(fighter, MoveKind.Ultimate));
            message.text = "";
            if (duel.Phase == MatchPhase.Ready)
                message.text = Mathf.CeilToInt(duel.Countdown).ToString();
            else if (fighting && duel.Time < 0.42f)
                message.text = "DÖVÜŞ!";

            int remaining = Mathf.Max(0, Mathf.CeilToInt(Duel.RoundSeconds - duel.Time));
            matchClock.text = $"{remaining / 60:00}:{remaining % 60:00}";
            bool close = Vector2.Distance(fighter.Position, duel.Opponent.Position) <= Move.For(fighter.Kind, MoveKind.Strike).Range;
            hint.text = "";
            hint.color = Muted;
            if (fighting)
            {
                hint.text = close ? "Rakip vuruş menzilinde" : "Dövüşçüler konum alıyor";
                hint.color = close ? Cyan : Muted;
            }
            subtitle.text = voice.isPlaying || (fighting && subtitleUntil > 0f && duel.Time <= subtitleUntil)
                ? "HIT THE ROAD, DUDE!" : "";
        }

        private float FillFor(Fighter fighter, MoveKind move)
        {
            if (duel.Phase != MatchPhase.Fighting)
                return 0f;

            return Mathf.Clamp01(1f - fighter.Wait(move) / Move.For(fighter.Kind, move).Cooldown);
        }

        private void SettleMatch()
        {
            MatchOutcome outcome = duel.Winner == null ? MatchOutcome.Draw :
                duel.Winner == duel.Player ? MatchOutcome.Win : MatchOutcome.Loss;
            matchGold = GameProgress.Reward(outcome);
            rewardSaved = progress.Award(outcome);
        }

        private void PresentResult()
        {
            resultShown = true;
            resultTitle.text = duel.Winner == null ? "BERABERE" : duel.Winner == duel.Player ? "KAZANDIN" : "KAYBETTİN";
            resultDetail.text = duel.Time < Duel.RoundSeconds ? "NAKAVT" : "SÜRE DOLDU";
            resultReward.text = rewardSaved ? $"+{matchGold} ALTIN" : "ÖDÜL KAYDEDİLEMEDİ";
            result.gameObject.SetActive(true);
        }

        private void OnMove(Fighter fighter, MoveKind move)
        {
            if (fighter.Kind != FighterKind.Road || move != MoveKind.Ultimate)
                return;

            subtitleUntil = duel.Time + Move.For(FighterKind.Road, MoveKind.Ultimate).Duration;
            if (roadVoice != null)
                voice.PlayOneShot(roadVoice, 0.95f);
        }

        private void OnHit(Fighter attacker, Fighter defender, int damage, bool special)
        {
            FighterView view = fighters[defender == duel.Player ? 0 : 1];
            view.Damage.text = $"-{damage}";
            view.Effect = special ? attacker.Kind == FighterKind.Road ? Cyan : Orange : Paper;
            view.LargeHit = special;
            view.ImpactLeft = view.ImpactDuration = special ? 0.55f : 0.32f;
            view.EffectOrigin = Project(defender.Position) + Vector2.up * 69f;
            shakeLeft = special ? 0.22f : 0.11f;
            shakeStrength = special ? 30f : 17f;
            Play(special ? ultimateSound : strikeSound, special ? 0.48f : 0.57f);
        }

        private void Play(AudioClip sound, float volume)
        {
            if (sound != null)
                impacts.PlayOneShot(sound, volume);
        }

        private static Texture2D LoadTexture(string name) => Resources.Load<Texture2D>("Fight/" + name);

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        private static RectTransform Place(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        private static Image Tint(RectTransform rect, Color color)
        {
            Image background = rect.gameObject.AddComponent<Image>();
            background.color = color;
            background.raycastTarget = false;
            return background;
        }

        private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            RectTransform rect = Place(parent, name, x, y, w, h);
            Tint(rect, color);
            return rect;
        }

        private static RectTransform MakeMeter(Transform parent, float y, float width, float height, Color color) =>
            MakeFill(Box(parent, "Dolum çubuğu", 0, y, width, height, Ink), height, color);

        private static RectTransform MakeFill(Transform parent, float height, Color color)
        {
            RectTransform fill = Box(parent, "Dolum", 0, 0, 0, height, color);
            fill.anchorMin = fill.anchorMax = fill.pivot = new Vector2(0, 0.5f);
            fill.anchoredPosition = Vector2.zero;
            return fill;
        }

        private static void SetFill(RectTransform fill, float width, float fraction) =>
            fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * fraction);

        private static RawImage Picture(Transform parent, string name, Texture texture, float x, float y, float w, float h)
        {
            var graphic = Place(parent, name, x, y, w, h).gameObject.AddComponent<RawImage>();
            graphic.texture = texture;
            graphic.raycastTarget = false;
            return graphic;
        }

        private Text Label(Transform parent, string value, float x, float y, float w, float h, int size, Color color, bool bold = false)
        {
            Text label = Place(parent, "Yazı", x, y, w, h).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = color;
            label.text = value;
            label.raycastTarget = false;
            return label;
        }

        private Button MakeButton(Transform parent, string value, float x, float y, float w, float h, Color accent,
            Action action, out Text label, bool underline = true)
        {
            RectTransform rect = Box(parent, value, x, y, w, h, Panel);
            Image background = rect.GetComponent<Image>();
            background.raycastTarget = true;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.45f, 1.45f, 1.45f);
            colors.pressedColor = new Color(1.9f, 1.9f, 1.9f);
            colors.disabledColor = new Color(0.62f, 0.62f, 0.62f);
            button.colors = colors;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            if (underline)
                Box(rect, "Vurgu", 0, -h * 0.5f + 2, w, 4, accent);
            label = Label(rect, value, 0, 0, w - 16, h - 12, h > 70 ? 26 : 19, accent, bold: true);
            button.onClick.AddListener(() => action());
            return button;
        }

        private sealed class FighterView
        {
            internal RawImage Portrait, Sprite, Shadow, Ring, Flash;
            internal RectTransform Body, Bar, DamageBar;
            internal Text Name, Health, Damage;
            internal float ImpactLeft, Travel, TrailingHealth;
            internal float ImpactDuration = 1f;
            internal Color Effect;
            internal Vector2 EffectOrigin, LastGround;
            internal bool LargeHit;
        }
    }
}
