using System.Collections.Generic;
using MemeClash.Data;
using UnityEngine;

namespace MemeClash.Core
{
    /// <summary>
    /// Loads our real Gemini-generated & cartoon-vector PNG sprites from Resources/UI/
    /// paired with crisp procedural comic VFX overlays (Crescent Slash, Horizontal Hit Flare,
    /// 4-Streak Claw Marks, Starburst, Pain Shock Lines, Stun Halo, Ground Crack, Power Aura).
    /// </summary>
    public static class SpriteArt2D
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite GetShoveHand() => GetOrLoadProp("wpn_shove_hand", new Vector2(0.45f, 0.50f), 125f);
        public static Sprite GetDogeFist() => GetOrLoadProp("wpn_doge_fist", new Vector2(0.45f, 0.50f), 125f);
        public static Sprite GetTeaGlass() => GetOrLoadProp("wpn_tea_glass", new Vector2(0.50f, 0.50f), 135f);
        public static Sprite GetTeaTray() => GetOrLoadProp("wpn_tea_tray", new Vector2(0.50f, 0.50f), 115f);
        public static Sprite GetMicBlast() => GetOrLoadProp("wpn_mic_blast", new Vector2(0.45f, 0.50f), 125f);
        public static Sprite GetGebesTurtle() => GetOrLoadProp("wpn_gebes_turtle", new Vector2(0.50f, 0.50f), 108f);
        public static Sprite GetPickupTruck() => GetOrLoadProp("vfx_truck", new Vector2(0.5f, 0.5f), 154f);
        public static Sprite GetTireSkid() => GetOrBuild("vfx_tire_skid", BuildTireSkidSprite);
        public static Sprite GetDustPuff() => GetOrBuild("vfx_dust_puff", BuildDustPuffSprite);

        public static Sprite GetCrescentSlash() => GetOrBuild("vfx_slash", BuildCrescentSlashSprite);
        public static Sprite GetHitFlare() => GetOrBuild("vfx_hitflare", BuildHitFlareSprite);
        public static Sprite GetClawMarks() => GetOrBuild("vfx_claws", BuildClawMarksSprite);
        public static Sprite GetStarburst() => GetOrBuild("vfx_burst", BuildStarburstSprite);
        public static Sprite GetAuraFlame() => GetOrBuild("vfx_aura", BuildAuraFlameSprite);
        public static Sprite GetRingShockwave() => GetOrBuild("vfx_ring", BuildRingSprite);
        public static Sprite GetPainLines() => GetOrBuild("vfx_pain", BuildPainLinesSprite);
        public static Sprite GetGroundCrack() => GetOrBuild("vfx_crack", BuildGroundCrackSprite);
        public static Sprite GetStunHalo() => GetOrBuild("vfx_halo", BuildStunHaloSprite);
        public static Sprite GetPixelSquare() => GetOrBuild("vfx_px", BuildPixelSquareSprite);
        public static Sprite GetRangeRing() => GetOrBuild("vfx_range_ring", BuildRangeRingSprite);
        public static Sprite GetTelegraphArrow() => GetOrBuild("vfx_telegraph_arrow", BuildTelegraphArrowSprite);
        public static Sprite GetTargetZoneCircle() => GetOrBuild("vfx_target_zone", BuildTargetZoneCircleSprite);
        public static Sprite GetConeTelegraph() => GetOrBuild("vfx_cone_telegraph", BuildConeTelegraphSprite);
        public static Sprite GetBloodDrop() => GetOrBuild("vfx_blood_drop", BuildBloodDropSprite);
        public static Sprite GetBloodSplat() => GetOrBuild("vfx_blood_splat", BuildBloodSplatSprite);
        public static Sprite GetSpotlightHalo() => GetOrBuild("vfx_spotlight_halo", BuildSpotlightHaloSprite);

        public static Sprite GetSkillIcon(SkillId id)
        {
            switch (id)
            {
                case SkillId.HandShoveBlast: return VisualFactory.LoadUiSprite("skill_shove") ?? GetStarburst();
                case SkillId.HitTheRoadTruck: return VisualFactory.LoadUiSprite("skill_truck") ?? GetStarburst();
                case SkillId.DogeMegaFist: return VisualFactory.LoadUiSprite("skill_doge_punch") ?? GetStarburst();
                case SkillId.WhatTheDogDoinOra: return VisualFactory.LoadUiSprite("skill_muscle_smash") ?? GetStarburst();
                case SkillId.CayciHotTea: return VisualFactory.LoadUiSprite("skill_tea_throw") ?? GetStarburst();
                case SkillId.CayciTrayTornado: return VisualFactory.LoadUiSprite("skill_tea_tornado") ?? GetStarburst();
                case SkillId.GebesBanaAnlat: return VisualFactory.LoadUiSprite("skill_bana_anlat") ?? GetStarburst();
                case SkillId.BroomSweep: return VisualFactory.LoadUiSprite("skill_broom_sweep") ?? GetStarburst();
                case SkillId.BroomSlamUlt: return VisualFactory.LoadUiSprite("skill_broom_slam") ?? GetStarburst();
                case SkillId.ArifFourElements: return VisualFactory.LoadUiSprite("skill_arif_elements") ?? GetStarburst();
                case SkillId.ArifUfoAbductUlt: return VisualFactory.LoadUiSprite("skill_arif_ufo") ?? GetStarburst();
                case SkillId.GebesKaplumbagaUlt: return VisualFactory.LoadUiSprite("skill_gebes_turtle") ?? GetStarburst();
                default: return GetStarburst();
            }
        }

        public static Sprite GetStreetBroom() => GetOrLoadProp("wpn_oglum_broom", new Vector2(0.5f, 0.5f), 210f);
        public static Sprite GetTahtaPlank() => GetOrLoadProp("wpn_tahta", new Vector2(0.5f, 0.5f), 145f);
        public static Sprite GetGoraUfo() => GetOrLoadProp("wpn_gora_ufo", new Vector2(0.5f, 0.5f), 165f);

        public static Sprite GetChestIcon(CrateType t)
        {
            switch (t)
            {
                case CrateType.Wooden: return VisualFactory.LoadUiSprite("chest_wooden");
                case CrateType.Golden: return VisualFactory.LoadUiSprite("chest_golden");
                case CrateType.Epic: return VisualFactory.LoadUiSprite("chest_epic");
                case CrateType.Legendary:
                case CrateType.Mythic: return VisualFactory.LoadUiSprite("chest_open");
                default: return VisualFactory.LoadUiSprite("chest_wooden");
            }
        }

        private static Sprite GetOrLoadProp(string uiName, Vector2 pivot, float ppu)
        {
            if (Cache.TryGetValue(uiName, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>($"UI/{uiName}");
            if (tex != null)
            {
                s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu);
                Cache[uiName] = s;
                return s;
            }
            return GetStarburst();
        }

        private static Sprite GetOrBuild(string key, System.Func<Sprite> builder)
        {
            if (Cache.TryGetValue(key, out var s) && s != null) return s;
            s = builder();
            Cache[key] = s;
            return s;
        }

        private static Texture2D NewTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(new Color32[w * h]);
            return tex;
        }

        private static void FillCircle(Texture2D tex, float cx, float cy, float r, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - r));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + r));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - r));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + r));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) <= r)
                        tex.SetPixel(x, y, col);
        }

        private static void DrawThickLine(Texture2D tex, Vector2 a, Vector2 b, float radius, Color col)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = Vector2.Lerp(a, b, steps == 0 ? 0f : (float)i / steps);
                FillCircle(tex, p.x, p.y, radius, col);
            }
        }

        private static Sprite BuildPixelSquareSprite()
        {
            var t = NewTex(16, 16);
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                    t.SetPixel(x, y, Color.white);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildHitFlareSprite()
        {
            var t = NewTex(192, 96);
            for (int y = 0; y < 96; y++)
            {
                float ny = Mathf.Abs((y - 48f) / 48f);
                for (int x = 0; x < 192; x++)
                {
                    float nx = Mathf.Abs((x - 96f) / 96f);
                    float env = Mathf.Clamp01(1f - nx) * Mathf.Clamp01(1f - ny / Mathf.Max(0.08f, (1f - nx) * 0.72f));
                    if (env > 0.05f)
                    {
                        Color col = env > 0.55f ? new Color(1f, 0.98f, 0.78f, env) : new Color(1f, 0.32f, 0.14f, env);
                        t.SetPixel(x, y, col);
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 192, 96), new Vector2(0.5f, 0.5f), 85f);
        }

        private static Sprite BuildPainLinesSprite()
        {
            var t = NewTex(192, 192);
            Color ink = new Color(0.06f, 0.06f, 0.10f, 0.9f);
            Color white = new Color(1f, 0.98f, 0.85f, 1f);
            Vector2 c = new Vector2(96, 96);
            float[] angles = { 28f, 65f, 115f, 152f, 205f, 335f };
            foreach (float deg in angles)
            {
                float rad = deg * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                Vector2 a = c + dir * 48f;
                Vector2 b = c + dir * 86f;
                DrawThickLine(t, a, b, 5.5f, ink);
                DrawThickLine(t, a, b, 2.8f, white);
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 192, 192), new Vector2(0.5f, 0.5f), 90f);
        }

        private static Sprite BuildGroundCrackSprite()
        {
            var t = NewTex(256, 256);
            Color crack = new Color(0.08f, 0.07f, 0.10f, 0.88f);
            Color rim = new Color(0.95f, 0.90f, 0.76f, 0.45f);
            Vector2 c = new Vector2(128, 128);
            for (int k = 0; k < 7; k++)
            {
                float a = (k / 7f) * Mathf.PI * 2f + 0.2f;
                Vector2 p1 = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 45f;
                Vector2 p2 = c + new Vector2(Mathf.Cos(a + 0.18f), Mathf.Sin(a + 0.18f)) * 96f;
                DrawThickLine(t, c + Vector2.up * 2f, p1 + Vector2.up * 2f, 4.5f, rim);
                DrawThickLine(t, c, p1, 3.6f, crack);
                DrawThickLine(t, p1, p2, 2.2f, crack);
            }
            FillCircle(t, 128, 128, 14f, crack);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 256, 256), new Vector2(0.5f, 0.5f), 95f);
        }

        private static Sprite BuildStunHaloSprite()
        {
            var t = NewTex(160, 80);
            for (int y = 0; y < 80; y++)
            {
                for (int x = 0; x < 160; x++)
                {
                    float nx = (x - 80f) / 68f;
                    float ny = (y - 40f) / 26f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r >= 0.78f && r <= 1.0f)
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, 0.92f));
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 160, 80), new Vector2(0.5f, 0.5f), 90f);
        }

        private static Sprite BuildCrescentSlashSprite()
        {
            var t = NewTex(256, 256);
            Vector2 c = new Vector2(118, 128);
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    float dx = x - c.x, dy = y - c.y;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    if (Mathf.Abs(ang) > 1.38f) continue;

                    float angFade = 1f - Mathf.Pow(Mathf.Abs(ang) / 1.38f, 1.7f);
                    float outerR = 114f;
                    float innerR = 64f + (1f - angFade) * 34f;
                    if (r >= innerR && r <= outerR)
                    {
                        float radial = (r - innerR) / Mathf.Max(1f, outerR - innerR);
                        float core = Mathf.Sin(radial * Mathf.PI);
                        float alpha = Mathf.Clamp01(core * angFade * 1.45f);
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 256, 256), new Vector2(0.45f, 0.5f), 85f);
        }

        private static Sprite BuildClawMarksSprite()
        {
            var t = NewTex(192, 192);
            Color outer = new Color(1f, 0.42f, 0.08f, 0.92f);
            Color core = new Color(1f, 0.96f, 0.72f, 1f);
            for (int k = 0; k < 4; k++)
            {
                float off = (k - 1.5f) * 28f;
                Vector2 a = new Vector2(36 + off * 0.55f, 34 - off * 0.45f);
                Vector2 b = new Vector2(154 + off * 0.55f, 154 - off * 0.45f);
                DrawThickLine(t, a, b, 9.5f, outer);
                DrawThickLine(t, a, b, 4.2f, core);
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 192, 192), new Vector2(0.5f, 0.5f), 90f);
        }

        private static Sprite BuildStarburstSprite()
        {
            var t = NewTex(160, 160);
            Vector2 c = new Vector2(80, 80);
            for (int y = 0; y < 160; y++)
            {
                for (int x = 0; x < 160; x++)
                {
                    float dx = x - c.x, dy = y - c.y;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float wave = Mathf.Abs(Mathf.Cos(ang * 5f));
                    float maxR = Mathf.Lerp(32f, 74f, wave);
                    if (r <= maxR)
                    {
                        Color col = r < maxR * 0.55f
                            ? new Color(1f, 0.98f, 0.75f, 1f)
                            : (r > maxR - 5f ? new Color(0.08f, 0.06f, 0.12f, 1f) : new Color(1f, 0.72f, 0.12f, 1f));
                        t.SetPixel(x, y, col);
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 160, 160), new Vector2(0.5f, 0.5f), 95f);
        }

        private static Sprite BuildAuraFlameSprite()
        {
            var t = NewTex(192, 192);
            for (int y = 0; y < 192; y++)
            {
                float ny = y / 192f;
                for (int x = 0; x < 192; x++)
                {
                    float nx = (x - 96f) / 96f;
                    float flameW = Mathf.Lerp(0.88f, 0.18f, ny) + Mathf.Sin(ny * 12f + nx * 6f) * 0.12f;
                    float d = Mathf.Abs(nx) / Mathf.Max(0.05f, flameW);
                    if (d < 1f)
                    {
                        float a = Mathf.Clamp01((1f - d) * Mathf.Sin(ny * Mathf.PI) * 1.4f);
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 192, 192), new Vector2(0.5f, 0.15f), 80f);
        }

        private static Sprite BuildRingSprite()
        {
            var t = NewTex(160, 160);
            for (int y = 0; y < 160; y++)
            {
                for (int x = 0; x < 160; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(80, 80));
                    if (d >= 58f && d <= 76f)
                    {
                        float a = Mathf.Sin(((d - 58f) / 18f) * Mathf.PI);
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 160, 160), new Vector2(0.5f, 0.5f), 80f);
        }

        /// <summary>Tactical dashed melee reach ring drawn on the arena floor (radius = 1 world unit at scale 1).</summary>
        private static Sprite BuildRangeRingSprite()
        {
            const int S = 256;
            var t = NewTex(S, S);
            float c = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x - c, dy = y - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r >= 114f && r <= 125f)
                    {
                        float ang = Mathf.Atan2(dy, dx);
                        if (ang < 0f) ang += Mathf.PI * 2f;
                        float seg = (ang / (Mathf.PI * 2f)) * 28f;
                        float frac = seg - Mathf.Floor(seg);
                        if (frac < 0.62f)
                        {
                            float edge = 1f - Mathf.Abs((r - 119.5f) / 5.5f);
                            t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(edge * 1.4f)));
                        }
                    }
                    else if (r < 114f)
                    {
                        float soft = Mathf.Pow(r / 114f, 3.2f) * 0.14f;
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, soft));
                    }
                }
            }
            t.Apply();
            // PPU=120 => radius 120px == exactly 1.0 world unit at localScale = 1!
            return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 120f);
        }

        /// <summary>Bold Fight Me! style directional hazard arrow & lane (pivot left-center, 1.0u length x 1.0u width at scale 1).</summary>
        private static Sprite BuildTelegraphArrowSprite()
        {
            const int W = 256, H = 128;
            var t = NewTex(W, H);
            for (int y = 0; y < H; y++)
            {
                float ny = Mathf.Abs((y - H * 0.5f) / (H * 0.5f)); // 0 center .. 1 edge
                for (int x = 0; x < W; x++)
                {
                    float nx = x / (float)(W - 1); // 0 tail .. 1 tip
                    if (nx <= 0.78f)
                    {
                        // Corridor body: crisp glowing rails + subtle fill + forward chevron stripes!
                        float halfW = 0.68f;
                        if (ny <= halfW)
                        {
                            bool rail = ny >= halfW - 0.11f || nx <= 0.03f;
                            float chevPhase = ((nx * 7.5f) - ny * 1.15f);
                            bool chevron = (chevPhase - Mathf.Floor(chevPhase)) < 0.24f && ny < halfW - 0.14f;
                            float a = rail ? 0.96f : (chevron ? 0.55f : 0.22f);
                            t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                        }
                    }
                    else
                    {
                        // Bold triangular arrowhead (nx 0.78 .. 1.0)
                        float p = (nx - 0.78f) / 0.22f;
                        float halfW = Mathf.Lerp(0.98f, 0.0f, p);
                        if (ny <= halfW)
                        {
                            bool edge = (halfW - ny) < 0.13f || (nx < 0.81f && ny > 0.64f);
                            t.SetPixel(x, y, new Color(1f, 1f, 1f, edge ? 0.98f : 0.48f));
                        }
                    }
                }
            }
            t.Apply();
            // PPU W=256 => 1 world unit wide in X at scaleX=1; H=128 => 0.5 world unit tall at scaleY=1!
            return Sprite.Create(t, new Rect(0, 0, W, H), new Vector2(0.0f, 0.5f), 256f);
        }

        /// <summary>Distinct Target Landing Zone Bullseye Circle for Cayci Tray Toss & Gebes Sky Turtle Drop (radius=1u at scale 1).</summary>
        private static Sprite BuildTargetZoneCircleSprite()
        {
            const int S = 256;
            var t = NewTex(S, S);
            float c = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x - c, dy = y - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 124f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    if (ang < 0f) ang += Mathf.PI * 2f;
                    bool outerRing = r >= 110f && r <= 123f;
                    bool innerRing = r >= 58f && r <= 66f;
                    bool crosshair = (Mathf.Abs(dx) <= 4f || Mathf.Abs(dy) <= 4f) && r >= 22f && r <= 112f;
                    bool centerDot = r <= 16f;
                    if (outerRing)
                    {
                        float seg = (ang / (Mathf.PI * 2f)) * 18f;
                        bool dash = (seg - Mathf.Floor(seg)) < 0.72f;
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, dash ? 0.96f : 0.25f));
                    }
                    else if (innerRing || crosshair || centerDot)
                    {
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, 0.85f));
                    }
                    else
                    {
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, 0.16f + (r / 124f) * 0.14f));
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 120f);
        }

        /// <summary>Distinct Expanding Fan/Cone Telegraph for Swole Doge's 5-Fist ORA ORA Barrage (pivot left-center).</summary>
        private static Sprite BuildConeTelegraphSprite()
        {
            const int W = 256, H = 256;
            var t = NewTex(W, H);
            for (int y = 0; y < H; y++)
            {
                float dy = (y - H * 0.5f) / (H * 0.5f); // -1..1
                for (int x = 0; x < W; x++)
                {
                    float nx = x / (float)(W - 1); // 0..1
                    float maxHalf = Mathf.Lerp(0.14f, 0.94f, nx);
                    float ady = Mathf.Abs(dy);
                    if (ady <= maxHalf)
                    {
                        bool rim = (maxHalf - ady) < 0.08f || nx >= 0.94f;
                        float wave = nx * 6.0f;
                        bool stripe = (wave - Mathf.Floor(wave)) < 0.22f;
                        float a = rim ? 0.94f : (stripe ? 0.45f : 0.18f);
                        t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, W, H), new Vector2(0.0f, 0.5f), 256f);
        }

        /// <summary>Stylized Mortal Kombat arcade crimson blood droplet with glossy specular dot.</summary>
        private static Sprite BuildBloodDropSprite()
        {
            const int S = 64;
            var t = NewTex(S, S);
            for (int y = 0; y < S; y++)
            {
                float ny = (y - 32f) / 26f;
                for (int x = 0; x < S; x++)
                {
                    float nx = (x - 32f) / 22f;
                    // Teardrop tapered towards top (+y)
                    float widthAtY = Mathf.Lerp(1.05f, 0.22f, Mathf.Clamp01((ny + 0.8f) * 0.55f));
                    float d = Mathf.Sqrt((nx / Mathf.Max(0.18f, widthAtY)) * (nx / Mathf.Max(0.18f, widthAtY)) + ny * ny);
                    if (d <= 1.0f)
                    {
                        float edge = Mathf.Clamp01((1.0f - d) * 6f);
                        bool rim = d > 0.82f;
                        bool spec = Vector2.Distance(new Vector2(x, y), new Vector2(26f, 24f)) < 5.2f;
                        Color c = spec
                            ? new Color(1.0f, 0.72f, 0.72f, edge)
                            : (rim ? new Color(0.32f, 0.02f, 0.04f, edge) : new Color(0.84f, 0.05f, 0.09f, edge));
                        t.SetPixel(x, y, c);
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 96f);
        }

        /// <summary>Subtle organic stylized crimson floor blood splatter decal (fades cleanly).</summary>
        private static Sprite BuildBloodSplatSprite()
        {
            const int S = 128;
            var t = NewTex(S, S);
            Color deep = new Color(0.56f, 0.02f, 0.05f, 0.82f);
            Color mid = new Color(0.76f, 0.04f, 0.08f, 0.88f);
            FillCircle(t, 64f, 64f, 22f, deep);
            FillCircle(t, 62f, 66f, 16f, mid);
            Vector3[] blobs =
            {
                new Vector3(40f, 74f, 11f), new Vector3(88f, 58f, 12f), new Vector3(54f, 40f, 9f),
                new Vector3(82f, 84f, 8f), new Vector3(32f, 50f, 6f), new Vector3(98f, 72f, 5.5f),
                new Vector3(66f, 96f, 6.5f), new Vector3(44f, 92f, 4.5f)
            };
            foreach (var b in blobs)
            {
                DrawThickLine(t, new Vector2(64f, 64f), new Vector2(b.x, b.y), b.z * 0.42f, deep);
                FillCircle(t, b.x, b.y, b.z, mid);
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 110f);
        }

        /// <summary>Soft circular arena spotlight glow used during MK Fatality blackout.</summary>
        private static Sprite BuildSpotlightHaloSprite()
        {
            const int S = 192;
            var t = NewTex(S, S);
            float c = (S - 1) * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), 1.75f);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 96f);
        }

        /// <summary>Short twin dark-rubber tire skid strip for Hit The Road pickup truck pass.</summary>
        private static Sprite BuildTireSkidSprite()
        {
            const int W = 128, H = 64;
            var t = NewTex(W, H);
            for (int y = 0; y < H; y++)
            {
                bool track = (y >= 10 && y <= 22) || (y >= 40 && y <= 52);
                if (!track) continue;
                for (int x = 0; x < W; x++)
                {
                    float nx = x / (float)(W - 1);
                    float fade = Mathf.Sin(nx * Mathf.PI);
                    bool tread = ((x / 6) % 2 == 0);
                    float a = fade * (tread ? 0.62f : 0.34f);
                    t.SetPixel(x, y, new Color(0.08f, 0.11f, 0.18f, a));
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 96f);
        }

        /// <summary>Warm dusty cloud puff kicked up behind the pickup truck's rear tires.</summary>
        private static Sprite BuildDustPuffSprite()
        {
            const int S = 96;
            var t = NewTex(S, S);
            Vector3[] puffs =
            {
                new Vector3(48f, 46f, 26f), new Vector3(30f, 42f, 20f),
                new Vector3(66f, 44f, 19f), new Vector3(48f, 60f, 18f)
            };
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float best = 0f;
                    foreach (var p in puffs)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(p.x, p.y)) / p.z;
                        if (d < 1f) best = Mathf.Max(best, Mathf.Pow(1f - d, 0.9f));
                    }
                    if (best > 0.02f)
                        t.SetPixel(x, y, new Color(0.92f, 0.87f, 0.76f, best * 0.78f));
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 96f);
        }
    }
}
