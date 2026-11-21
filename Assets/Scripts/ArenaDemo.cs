using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FightOfMemes
{
    public sealed class ArenaDemo : MonoBehaviour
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
        private RectTransform root, result;
        private Text message, hint, resultTitle, subtitle, matchClock;
        private Button strike, ultimate;
        private Text strikeLabel, ultimateLabel;
        private AudioSource voice, impacts;
        private AudioClip roadVoice, strikeSound, ultimateSound, readySound;
        private Texture2D shadow, flash;
        private float accumulator, subtitleUntil;
        private bool resultShown;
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

            BuildInterface();
            duel.MoveStarted += OnMove;
            duel.Hit += OnHit;
            StartRound(FighterKind.Road);
        }

        private void Update()
        {
            Resize();
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                if (duel.Phase == MatchPhase.Finished && keys.enterKey.wasPressedThisFrame)
                    StartRound(duel.Player.Kind);
                if (keys.digit1Key.wasPressedThisFrame)
                    duel.UseMove(duel.Player, MoveKind.Strike);
                if (keys.digit2Key.wasPressedThisFrame)
                    duel.UseMove(duel.Player, MoveKind.Ultimate);
            }

            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            accumulator += dt;
            while (accumulator >= StepSeconds)
            {
                MatchPhase previous = duel.Phase;
                duel.Step(StepSeconds);
                if (previous == MatchPhase.Ready && duel.Phase == MatchPhase.Fighting)
                    Play(readySound, 0.65f);
                accumulator -= StepSeconds;
            }

            DrawFighter(fighters[0], duel.Player, dt);
            DrawFighter(fighters[1], duel.Opponent, dt);
            if (fighters[0].Body.anchoredPosition.y > fighters[1].Body.anchoredPosition.y)
                fighters[0].Body.SetAsFirstSibling();
            else
                fighters[1].Body.SetAsFirstSibling();

            DrawControls();
            if (duel.Phase == MatchPhase.Finished && !resultShown)
                PresentResult();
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
            Label(root, "FIGHT OF MEMES", 0, 439, 470, 38, 24, Paper, bold: true);
            MakeHeader(0, -126);
            MakeHeader(1, 126);
            matchClock = Label(root, "", 0, 282, 108, 24, 15, Muted, bold: true);

            Picture(root, "Arena illüstrasyonu", LoadTexture("Arena"), 0, -7, 540, 540);
            Box(root, "Üst çizgi", 0, 263, 540, 2, Panel);
            Box(root, "Alt çizgi", 0, -277, 540, 2, Panel);
            var shadows = Place(root, "Zemin gölgeleri", 0, 0, 1, 1);
            var sprites = Place(root, "Dövüşçü çizimleri", 0, 0, 1, 1);
            var effects = Place(root, "Darbe efektleri", 0, 0, 1, 1);
            MakeFighter(0, shadows, sprites, effects);
            MakeFighter(1, shadows, sprites, effects);

            message = Label(root, "", 0, 227, 450, 65, 35, Paper, bold: true);
            subtitle = Label(root, "", 0, -243, 500, 40, 22, Paper, bold: true);
            hint = Label(root, "", 0, -313, 495, 30, 17, Muted);
            strike = MakeButton(root, "VURUŞ", -129, -389, 226, 99, Cyan,
                () => duel.UseMove(duel.Player, MoveKind.Strike), out strikeLabel);
            ultimate = MakeButton(root, "ULTİ", 129, -389, 226, 99, Orange,
                () => duel.UseMove(duel.Player, MoveKind.Ultimate), out ultimateLabel);

            if (Application.platform is RuntimePlatform.WindowsPlayer or RuntimePlatform.WindowsEditor)
                Label(root, "1  Vuruş     ·     2  Ulti", 0, -457, 440, 23, 14, Muted);

            result = Box(root, "Maç sonucu", 0, -7, 476, 330, Panel);
            Box(result, "Sonuç vurgusu", 0, 164, 476, 3, Orange);
            resultTitle = Label(result, "", 0, 94, 440, 70, 36, Paper, bold: true);
            MakeButton(result, "RÖVANŞ", 0, -20, 365, 61, Cyan,
                () => StartRound(duel.Player.Kind), out _);
            MakeButton(result, "TARAF DEĞİŞTİR", 0, -99, 365, 61, Orange,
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
            var card = Box(root, "Dövüşçü durumu", x, 354, 244, 113, Panel);
            Box(card, "Takım şeridi", 0, 55, 244, 3, tone);
            RawImage portrait = Picture(card, "Portre", null, -82, 1, 67, 94);
            Text name = Label(card, "", 36, 25, 160, 22, 15, Paper, bold: true);
            Text health = Label(card, "", 36, -28, 160, 19, 14, Muted);
            var bar = Box(card, "Can barı", 36, -3, 154, 14, Ink);
            var fill = Box(bar, "Kalan can", 0, 0, 0, 14, tone);
            fill.anchorMin = new Vector2(0, 0.5f);
            fill.anchorMax = new Vector2(0, 0.5f);
            fill.pivot = new Vector2(0, 0.5f);
            fill.anchoredPosition = Vector2.zero;
            fighters[index] = new FighterView { Portrait = portrait, Name = name, Health = health, Bar = fill };
        }

        private void MakeFighter(int index, RectTransform shadows, RectTransform sprites, RectTransform effects)
        {
            var view = fighters[index];
            view.Shadow = Picture(shadows, "Temas gölgesi", shadow, 0, 0, 101, 28);
            view.Body = Place(sprites, "Dövüşçü", 0, 0, 1, 1);
            view.Sprite = Picture(view.Body, "Kare", null, 0, 76, 199, 166);
            view.Flash = Picture(effects, "Vuruş parlaması", flash, 0, 0, 110, 110);
            view.Damage = Label(effects, "", 0, 0, 130, 50, 29, Paper, bold: true);
        }

        private void StartRound(FighterKind kind)
        {
            voice.Stop();
            impacts.Stop();
            duel.Reset(kind);
            accumulator = 0f;
            resultShown = false;
            subtitleUntil = 0f;
            result.gameObject.SetActive(false);
            foreach (FighterView view in fighters)
                view.ImpactLeft = 0;
            SyncHeader(fighters[0], duel.Player);
            SyncHeader(fighters[1], duel.Opponent);
            Resize();
        }

        private void SyncHeader(FighterView view, Fighter fighter)
        {
            view.Name.text = fighter.Kind == FighterKind.Road ? "HIT THE ROAD DUDE" : "SWOLE DOGE";
            view.Portrait.texture = portraits[(int)fighter.Kind];
        }

        private static Vector2 Project(Vector2 position) => new(position.x * 274f, -19f + position.y * 216f);

        private void DrawFighter(FighterView view, Fighter fighter, float dt)
        {
            Vector2 ground = Project(fighter.Position);
            float depth = 1f - fighter.Position.y * 0.21f;
            float walk = Mathf.Sin(duel.Time * (fighter.Kind == FighterKind.Road ? 15f : 19f));
            float sway = fighter.CanAct && duel.Phase == MatchPhase.Fighting ? walk * 2.1f : 0f;
            view.Body.anchoredPosition = ground;

            Color color = fighter.Health == 0 ? new Color(0.55f, 0.55f, 0.55f, 0.85f) : Color.white;
            view.Sprite.color = view.ImpactLeft > 0.20f ? Color.Lerp(color, Orange, 0.38f) : color;
            view.Sprite.rectTransform.anchoredPosition = new Vector2(0, 76f * depth + sway);
            view.Sprite.rectTransform.localScale = new Vector3(fighter.Facing.x >= 0 ? depth : -depth, depth, 1);
            view.Sprite.rectTransform.localEulerAngles = new Vector3(0, 0, fighter.Health == 0
                ? (fighter.Facing.x >= 0 ? 22 : -22)
                : fighter.CanAct ? walk * 1.5f : 0f);
            view.Sprite.texture = art[(int)fighter.Kind][Pose(fighter)];

            view.Shadow.rectTransform.anchoredPosition = ground;
            view.Shadow.rectTransform.localScale = Vector3.one * depth;
            view.ImpactLeft = Mathf.Max(0f, view.ImpactLeft - dt);
            float opacity = Mathf.Clamp01(view.ImpactLeft / 0.20f);
            view.Flash.color = new Color(view.Effect.r, view.Effect.g, view.Effect.b, opacity * 0.67f);
            view.Flash.rectTransform.anchoredPosition = view.EffectOrigin;
            view.Damage.color = new Color(view.Effect.r, view.Effect.g, view.Effect.b, opacity);
            view.Damage.rectTransform.anchoredPosition = view.EffectOrigin + Vector2.up * (53f - view.ImpactLeft * 68f);
            view.Damage.fontSize = view.LargeHit ? 37 : 29;
            view.Health.text = $"{fighter.Health} / {fighter.MaxHealth}";
            view.Bar.sizeDelta = new Vector2(154f * fighter.Health / fighter.MaxHealth, 14);
        }

        private static int Pose(Fighter fighter)
        {
            if (fighter.ActiveMove == MoveKind.Strike)
                return fighter.MoveTime < Move.For(fighter.Kind, MoveKind.Strike).FirstHit ? 1 : 2;

            if (fighter.ActiveMove == MoveKind.Ultimate)
            {
                float hit = Move.For(fighter.Kind, MoveKind.Ultimate).FirstHit;
                if (fighter.Kind == FighterKind.Road)
                    return fighter.MoveTime < hit * 0.78f ? 3 : fighter.MoveTime < hit ? 4 : 5;
                return fighter.MoveTime < hit ? 3 : fighter.MoveTime < 0.52f ? 4 : 5;
            }

            return 0;
        }

        private void DrawControls()
        {
            Fighter fighter = duel.Player;
            bool fighting = duel.Phase == MatchPhase.Fighting;
            strike.interactable = fighting && fighter.CanAct && fighter.StrikeWait <= 0f;
            ultimate.interactable = fighting && fighter.CanAct && fighter.UltimateWait <= 0f;
            strikeLabel.text = fighter.StrikeWait > 0f ? $"VURUŞ  {fighter.StrikeWait:0.0}" : "VURUŞ";
            ultimateLabel.text = fighter.UltimateWait > 0f ? $"ULTİ  {fighter.UltimateWait:0.0}" : "ULTİ";
            message.text = duel.Phase == MatchPhase.Ready ? Mathf.CeilToInt(duel.Countdown).ToString() : "";
            int remaining = Mathf.Max(0, Mathf.CeilToInt(Duel.RoundSeconds - duel.Time));
            matchClock.text = $"{remaining / 60:00}:{remaining % 60:00}";
            bool close = Vector2.Distance(fighter.Position, duel.Opponent.Position) <= Move.For(fighter.Kind, MoveKind.Strike).Range;
            hint.text = fighting ? close ? "Rakip vuruş menzilinde" : "Dövüşçüler konum alıyor" : "";
            hint.color = close && fighting ? Cyan : Muted;
            subtitle.text = subtitleUntil > 0 && duel.Time <= subtitleUntil ? "HIT THE ROAD, DUDE!" : "";
        }

        private void PresentResult()
        {
            resultShown = true;
            resultTitle.text = duel.Winner == null ? "BERABERE" : duel.Winner == duel.Player ? "KAZANDIN" : "KAYBETTİN";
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
            view.Effect = special ? Orange : Paper;
            view.LargeHit = special;
            view.ImpactLeft = special ? 0.50f : 0.31f;
            view.EffectOrigin = Project(defender.Position - attacker.Facing * (special ? 0.10f : 0.05f))
                + Vector2.up * 71f;
            Play(special ? ultimateSound : strikeSound, special ? 0.48f : 0.57f);
        }

        private void Play(AudioClip sound, float volume)
        {
            if (sound != null)
                impacts.PlayOneShot(sound, volume);
        }

        private static Texture2D LoadTexture(string name) => Resources.Load<Texture2D>("Fight/" + name);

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
            Action action, out Text label)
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
            Box(rect, "Vurgu", 0, -h * 0.5f + 2, w, 4, accent);
            label = Label(rect, value, 0, 0, w - 16, h - 12, h > 70 ? 26 : 19, accent, bold: true);
            button.onClick.AddListener(() => action());
            return button;
        }

        private sealed class FighterView
        {
            internal RawImage Portrait, Sprite, Shadow, Flash;
            internal RectTransform Body, Bar;
            internal Text Name, Health, Damage;
            internal float ImpactLeft;
            internal Color Effect;
            internal Vector2 EffectOrigin;
            internal bool LargeHit;
        }
    }
}
