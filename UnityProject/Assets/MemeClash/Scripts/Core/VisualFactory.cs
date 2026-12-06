using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MemeClash.Core
{
    /// <summary>
    /// Championship Boxing Broadcast Design System Hub!
    /// Single source of truth for palette tokens, chamfered cut-corner 9-slice panels/banners/buttons,
    /// circular portrait frames, radial cooldown rings, typography, and safe PNG loaders.
    /// Semantic signals:
    /// - Deep Navy + Burnished Copper + Warm Off-White = Broadcast chrome & hierarchy
    /// - Turquoise (#16D3C9) = Player, Primary Skill [1], In-Range
    /// - Coral (#EE4B4B)     = Opponent, Out-of-Range, Danger / Risk / Exit
    /// - Amber (#F59E0B)     = Ultimate [2], Primary Screen CTA
    /// </summary>
    public static class VisualFactory
    {
        // === CHAMPIONSHIP BOXING BROADCAST PALETTE TOKENS ===
        public static readonly Color NavyDeep = new Color(0.045f, 0.082f, 0.155f, 0.98f);
        public static readonly Color NavyPanel = new Color(0.068f, 0.125f, 0.228f, 0.97f);
        public static readonly Color NavyElevated = new Color(0.105f, 0.184f, 0.315f, 0.98f);
        public static readonly Color NavyRecessed = new Color(0.032f, 0.062f, 0.118f, 0.96f);

        public static readonly Color Copper = new Color(0.79f, 0.46f, 0.19f, 1f);
        public static readonly Color CopperBright = new Color(0.94f, 0.65f, 0.34f, 1f);
        public static readonly Color CopperDark = new Color(0.38f, 0.21f, 0.08f, 0.96f);

        public static readonly Color Turquoise = new Color(0.09f, 0.82f, 0.78f, 1f);
        public static readonly Color TurquoiseDeep = new Color(0.05f, 0.42f, 0.48f, 0.98f);
        public static readonly Color PlayerHpGreen = new Color(0.10f, 0.84f, 0.54f, 1f);
        public static readonly Color Coral = new Color(0.92f, 0.28f, 0.28f, 1f);
        public static readonly Color CoralDeep = new Color(0.56f, 0.12f, 0.14f, 0.98f);
        public static readonly Color AmberPrimary = new Color(0.96f, 0.62f, 0.06f, 1f);
        public static readonly Color AmberBright = new Color(1.00f, 0.78f, 0.18f, 1f);
        public static readonly Color WarmWhite = new Color(0.975f, 0.950f, 0.895f, 1f);
        public static readonly Color WarmMuted = new Color(0.66f, 0.74f, 0.84f, 1f);

        // Legacy color aliases cleanly mapped to the Championship Broadcast palette
        public static readonly Color BgNavy = NavyDeep;
        public static readonly Color HeaderMetallic = NavyPanel;
        public static readonly Color PanelSlate = NavyPanel;
        public static readonly Color PanelElevated = NavyElevated;
        public static readonly Color DockRecessed = NavyRecessed;
        public static readonly Color BorderCool = new Color(0.30f, 0.45f, 0.66f, 1f);

        public static readonly Color Gold = AmberBright;
        public static readonly Color GoldButton = AmberPrimary;
        public static readonly Color GoldDeep = Copper;
        public static readonly Color Emerald = PlayerHpGreen;
        public static readonly Color Crimson = Coral;
        public static readonly Color Sky = Turquoise;
        public static readonly Color Violet = new Color(0.62f, 0.28f, 0.92f, 1f);
        public static readonly Color TextWhite = WarmWhite;
        public static readonly Color TextMuted = WarmMuted;
        public static readonly Color DarkInk = new Color(0.03f, 0.05f, 0.09f, 1f);

        private static Sprite _chamferPanel;
        private static Sprite _chamferBanner;
        private static Sprite _chamferButton;
        private static Sprite _circleRing;
        private static Sprite _bevelButton;
        private static Sprite _metallicPanel;
        private static Sprite _recessedSlot;
        private static Sprite _cardFrame;
        private static Sprite _heroCardFrame;
        private static Sprite _glossyBar;
        private static Sprite _plainOverlay;
        private static Sprite _roundedPill;
        private static Sprite _circleSprite;
        private static Texture2D _softGlowTex;
        private static Font _boldFont;
        private static Font _bodyFont;

        private static readonly Dictionary<string, Sprite> FighterSprites = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> UiSprites = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> ArenaSprites = new Dictionary<string, Sprite>();

        public static Font BoldFont
        {
            get
            {
                if (_boldFont == null)
                    _boldFont = TryCreateOsFont(new[] { "Segoe UI Black", "Bahnschrift Bold", "Arial Black", "Segoe UI Bold" }, 38);
                return _boldFont;
            }
        }

        public static Font BodyFont
        {
            get
            {
                if (_bodyFont == null)
                    _bodyFont = TryCreateOsFont(new[] { "Segoe UI Semibold", "Segoe UI Bold", "Segoe UI", "Arial" }, 28);
                return _bodyFont;
            }
        }

        private static Font TryCreateOsFont(string[] candidates, int size)
        {
            try
            {
                var f = Font.CreateDynamicFontFromOSFont(candidates, size);
                if (f != null) return f;
            }
            catch { }
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        /// <summary>Cut-corner octagonal Broadcast Panel 9-slice (tints cleanly with Navy/Copper/Team colors!).</summary>
        public static Sprite ChamferPanelSprite => _chamferPanel ?? (_chamferPanel = BuildChamferPanelSprite(128, 128, 18, 4, 4, false));

        /// <summary>Hexagonal pointed-ends Championship Broadcast Banner (SAVAŞÇI SEÇİMİ, RAUND 1, DÖVÜŞ!, MAÇ SONU, AYARLAR).</summary>
        public static Sprite ChamferBannerSprite => _chamferBanner ?? (_chamferBanner = BuildHexBannerSprite(192, 84));

        /// <summary>Cut-corner 3D-Beveled Championship Broadcast Button (SAVAŞA GİR!, SAVAŞA BAŞLA, TEKRAR DENE, ÇIK, EMOTE).</summary>
        public static Sprite ChamferButtonSprite => _chamferButton ?? (_chamferButton = BuildChamferButtonSprite(128, 96, 18, 4));

        /// <summary>Crisp metallic circular ring for Player Turquoise / Opponent Coral top-HUD portraits.</summary>
        public static Sprite CircleRingSprite => _circleRing ?? (_circleRing = BuildCircleRingSprite(128));

        public static Sprite BevelButtonSprite => _bevelButton ?? (_bevelButton = ChamferButtonSprite);
        public static Sprite MetallicPanelSprite => _metallicPanel ?? (_metallicPanel = ChamferPanelSprite);
        public static Sprite RecessedSlotSprite => _recessedSlot ?? (_recessedSlot = BuildChamferPanelSprite(96, 96, 14, 3, 2, true));
        public static Sprite CardFrameSprite => _cardFrame ?? (_cardFrame = BuildHeroCardFrameSprite());
        public static Sprite HeroCardFrameSprite => _heroCardFrame ?? (_heroCardFrame = BuildHeroCardFrameSprite());
        public static Sprite GlossyBarSprite => _glossyBar ?? (_glossyBar = BuildGlossyBarSprite());
        public static Sprite PlainOverlaySprite => _plainOverlay ?? (_plainOverlay = BuildPlainOverlaySprite());
        public static Sprite RoundedRectSprite => ChamferPanelSprite;
        public static Sprite PillSprite => _roundedPill ?? (_roundedPill = BuildGlossyPillSprite());
        public static Sprite CircleSprite => _circleSprite ?? (_circleSprite = BuildCircleSprite(64));
        public static Texture2D SoftGlowTexture => _softGlowTex ?? (_softGlowTex = BuildRadialGlow(64));

        /// <summary>
        /// Loads the EXACT untouched original Fighter PNG from Resources/Fighters/ with zero modification.
        /// Preserves aspect ratio and readable texture reference for 64-chunk K.O. shatter.
        /// </summary>
        public static Sprite LoadFighterSprite(string resourcePath)
        {
            if (FighterSprites.TryGetValue(resourcePath, out var cached) && cached != null)
                return cached;

            var tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return CircleSprite;

            var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.04f), 128f);
            FighterSprites[resourcePath] = sp;
            return sp;
        }

        public static Sprite LoadUiSprite(string name)
        {
            if (UiSprites.TryGetValue(name, out var cached)) return cached;
            var tex = Resources.Load<Texture2D>($"UI/{name}");
            if (tex == null) { UiSprites[name] = null; return null; }
            var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            UiSprites[name] = sp;
            return sp;
        }

        public static Sprite LoadArenaBackdrop(string name)
        {
            if (ArenaSprites.TryGetValue(name, out var cached)) return cached;
            var tex = Resources.Load<Texture2D>($"Arenas/{name}");
            if (tex == null) { ArenaSprites[name] = null; return null; }
            float ppu = tex.height / 17.2f;
            var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
            ArenaSprites[name] = sp;
            return sp;
        }

        /// <summary>Format integers with Turkish thousand separator (e.g. 8640 -> "8.640").</summary>
        public static string FormatNumber(int value)
        {
            return value.ToString("#,0").Replace(',', '.');
        }

        /// <summary>Format cooldowns in Turkish seconds style (e.g. 1.9f -> "1,9 sn").</summary>
        public static string FormatSeconds(float sec)
        {
            return $"{sec:0.0} sn".Replace('.', ',');
        }

        // Signed distance to chamfered octagon rectangle (45-degree cut corners!)
        private static float ChamferBoxSdf(float x, float y, float w, float h, float cut)
        {
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float ax = Mathf.Abs(x - cx) - (cx - 1f);
            float ay = Mathf.Abs(y - cy) - (cy - 1f);
            float boxD = Mathf.Max(ax, ay);
            float diagD = ((Mathf.Abs(x - cx) - (cx - 1f - cut)) + (Mathf.Abs(y - cy) - (cy - 1f - cut))) * 0.7071f - cut * 0.7071f;
            return Mathf.Max(boxD, diagD);
        }

        private static Sprite BuildChamferPanelSprite(int w, int h, float cut, float ink, float rim, bool recessed)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float sdf = ChamferBoxSdf(x, y, w, h, cut);
                    float alpha = Mathf.Clamp01(0.75f - sdf);
                    if (alpha <= 0.01f) { px[y * w + x] = Color.clear; continue; }

                    if (sdf > -ink)
                    {
                        px[y * w + x] = new Color(0.03f, 0.05f, 0.09f, alpha);
                        continue;
                    }
                    if (sdf > -(ink + rim))
                    {
                        // Subtle raised metallic rim (brighter on top edge, deeper on lower edge)
                        float bevel = recessed ? Mathf.Lerp(1.10f, 0.68f, ny) : Mathf.Lerp(0.78f, 1.32f, ny);
                        px[y * w + x] = new Color(Mathf.Min(1f, bevel), Mathf.Min(1f, bevel), Mathf.Min(1f, bevel), alpha);
                        continue;
                    }

                    float body = recessed
                        ? (ny > 0.82f ? 0.72f : Mathf.Lerp(0.96f, 0.82f, ny))
                        : Mathf.Lerp(0.78f, 1.08f, ny);
                    px[y * w + x] = new Color(Mathf.Min(1f, body), Mathf.Min(1f, body), Mathf.Min(1f, body), alpha);
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            int b = Mathf.RoundToInt(cut + ink + rim + 4);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        private static Sprite BuildHexBannerSprite(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];
            float tip = h * 0.44f;
            float ink = 4f;
            float rim = 4.5f;

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                float dy = Mathf.Abs(y - (h - 1) * 0.5f);
                float halfH = (h - 1) * 0.5f;
                float sideInset = (dy / Mathf.Max(1f, halfH)) * tip;

                for (int x = 0; x < w; x++)
                {
                    float distLeft = x - sideInset;
                    float distRight = (w - 1 - x) - sideInset;
                    float distTop = (h - 1 - y);
                    float distBot = y;
                    float inside = Mathf.Min(Mathf.Min(distLeft, distRight), Mathf.Min(distTop, distBot));
                    float alpha = Mathf.Clamp01(inside + 0.75f);
                    if (alpha <= 0.01f) { px[y * w + x] = Color.clear; continue; }

                    if (inside < ink)
                    {
                        px[y * w + x] = new Color(0.03f, 0.05f, 0.09f, alpha);
                    }
                    else if (inside < ink + rim)
                    {
                        float bv = Mathf.Lerp(0.84f, 1.28f, ny);
                        px[y * w + x] = new Color(Mathf.Min(1f, bv), Mathf.Min(1f, bv), Mathf.Min(1f, bv), alpha);
                    }
                    else
                    {
                        float body = Mathf.Lerp(0.76f, 1.08f, ny);
                        px[y * w + x] = new Color(Mathf.Min(1f, body), Mathf.Min(1f, body), Mathf.Min(1f, body), alpha);
                    }
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(48, 22, 48, 22));
        }

        private static Sprite BuildChamferButtonSprite(int w, int h, float cut, float ink)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float sdf = ChamferBoxSdf(x, y, w, h, cut);
                    float alpha = Mathf.Clamp01(0.75f - sdf);
                    if (alpha <= 0.01f) { px[y * w + x] = Color.clear; continue; }

                    if (sdf > -ink)
                    {
                        px[y * w + x] = new Color(0.04f, 0.05f, 0.10f, alpha);
                        continue;
                    }

                    float shade;
                    if (ny < 0.14f) shade = 0.62f; // Chunky 3D broadcast bevel ledge
                    else if (ny > 0.87f) shade = 1.26f; // Specular metallic top highlight
                    else if (ny > 0.52f) shade = Mathf.Lerp(1.02f, 1.15f, (ny - 0.52f) / 0.35f);
                    else shade = Mathf.Lerp(0.84f, 0.99f, (ny - 0.14f) / 0.38f);

                    if (sdf > -(ink + 3.2f) && ny > 0.16f) shade *= 1.09f;
                    float v = Mathf.Min(1f, shade);
                    px[y * w + x] = new Color(v, v, v, alpha);
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            int b = Mathf.RoundToInt(cut + ink + 6);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        private static Sprite BuildCircleRingSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[size * size];
            float c = (size - 1) * 0.5f;
            float outer = c - 1f;
            float inkOut = outer - 4.5f;
            float ringIn = outer - 12.5f;
            float inkIn = outer - 15.5f;

            for (int y = 0; y < size; y++)
            {
                float ny = (float)y / (size - 1);
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    if (d > outer + 1f || d < inkIn - 1f) { px[y * size + x] = Color.clear; continue; }
                    float a = Mathf.Clamp01(outer - d + 0.8f) * Mathf.Clamp01(d - inkIn + 0.8f);
                    if (d > inkOut || d < ringIn)
                    {
                        px[y * size + x] = new Color(0.03f, 0.05f, 0.09f, a);
                    }
                    else
                    {
                        float bv = Mathf.Lerp(0.82f, 1.24f, ny);
                        px[y * size + x] = new Color(Mathf.Min(1f, bv), Mathf.Min(1f, bv), Mathf.Min(1f, bv), a);
                    }
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildHeroCardFrameSprite()
        {
            int w = 128, h = 128, r = 20, ink = 5;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float nx = (float)x / (w - 1);
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = Mathf.Max(0f, Mathf.Max(r - y, y - (h - 1 - r)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(r - d + 0.8f);
                    if (alpha <= 0.01f) { px[y * w + x] = Color.clear; continue; }

                    if (d > r - ink)
                    {
                        px[y * w + x] = new Color(0.03f, 0.05f, 0.09f, alpha);
                        continue;
                    }
                    float diag = Mathf.Abs((nx * 0.7f + ny * 0.9f) - 1.15f);
                    float sheen = Mathf.Clamp01(1f - diag * 3.8f) * 0.20f;
                    float bevel = d > r - ink - 5f ? (ny > 0.38f ? 1.28f : 0.76f) : Mathf.Lerp(0.76f, 1.14f, ny);
                    float v = Mathf.Min(1f, bevel + sheen);
                    px[y * w + x] = new Color(v, v, v, alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(28, 28, 28, 28));
        }

        private static Sprite BuildGlossyBarSprite()
        {
            int w = 64, h = 48, r = 10;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = Mathf.Max(0f, Mathf.Max(r - y, y - (h - 1 - r)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(r - d + 0.8f);
                    float shade;
                    if (ny > 0.76f) shade = 1.24f;
                    else if (ny > 0.50f) shade = 1.08f;
                    else if (ny < 0.18f) shade = 0.72f;
                    else shade = Mathf.Lerp(0.84f, 0.98f, (ny - 0.18f) / 0.32f);
                    float v = Mathf.Min(1f, shade);
                    px[y * w + x] = new Color(v, v, v, a);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(12, 12, 12, 12));
        }

        private static Sprite BuildPlainOverlaySprite()
        {
            int w = 64, h = 64, r = 12;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = Mathf.Max(0f, Mathf.Max(r - y, y - (h - 1 - r)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(r - d + 0.8f);
                    px[y * w + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildGlossyPillSprite()
        {
            int w = 64, h = 64, r = 28;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = Mathf.Max(0f, Mathf.Max(r - y, y - (h - 1 - r)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(r - d + 0.8f);
                    float gloss = ny > 0.55f ? 1.12f : Mathf.Lerp(0.76f, 0.96f, ny / 0.55f);
                    px[y * w + x] = new Color(Mathf.Min(1f, gloss), Mathf.Min(1f, gloss), Mathf.Min(1f, gloss), a);
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(28, 28, 28, 28));
        }

        private static Sprite BuildCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float c = (size - 1) * 0.5f;
            float r = c - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    float a = Mathf.Clamp01(r - d + 0.8f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Texture2D BuildRadialGlow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), 1.8f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        public static Text StyleText(Text txt, int fontSize, Color color, bool bold = true, bool outline = true, TextAnchor align = TextAnchor.MiddleCenter)
        {
            txt.font = bold ? BoldFont : BodyFont;
            txt.fontSize = fontSize;
            txt.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;

            if (outline)
            {
                var ol = txt.gameObject.GetComponent<Outline>() ?? txt.gameObject.AddComponent<Outline>();
                ol.effectColor = new Color(0.02f, 0.04f, 0.08f, 0.92f);
                ol.effectDistance = new Vector2(2.0f, -2.0f);
            }
            var sh = txt.gameObject.GetComponent<Shadow>() ?? txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.58f);
            sh.effectDistance = new Vector2(0f, -3f);
            return txt;
        }
    }
}
