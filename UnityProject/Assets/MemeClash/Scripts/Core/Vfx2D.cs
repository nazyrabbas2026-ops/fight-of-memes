using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MemeClash.Core
{
    /// <summary>
    /// Explosive Fight Me! Crazy Guys Clash-faithful 2D Combat VFX Engine!
    /// Features:
    /// - REAL TEXTURE-SAMPLED SPRITE SHATTER K.O. EXPLOSION (64 real textured chunks from the defeated fighter's PNG!)
    /// - Horizontal crimson-gold hit flares, directional pixel droplets, comic pain lines, ground cracks,
    ///   screen-dim focus overlay, giant white GMC pickup truck, and crisp motion trail ribbons!
    /// </summary>
    public class Vfx2D : MonoBehaviour
    {
        public static Vfx2D Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void SpawnSlashSweep(Vector2 pos, Vector2 dir, Color tint, float scale = 1.45f)
            => StartCoroutine(SlashSweepRoutine(pos, dir, tint, scale));

        private IEnumerator SlashSweepRoutine(Vector2 pos, Vector2 dir, Color tint, float scale)
        {
            var go = new GameObject("SlashSweep2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0f, 0f, ang);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetCrescentSlash();
            sr.sortingOrder = 75;

            float dur = 0.20f, t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                go.transform.localScale = Vector3.one * Mathf.Lerp(scale * 0.72f, scale * 1.28f, p);
                go.transform.rotation = Quaternion.Euler(0f, 0f, ang + Mathf.Lerp(-36f, 36f, p));
                sr.color = new Color(tint.r, tint.g, tint.b, (1f - p) * 0.95f);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnHitFlare(Vector2 pos, float scale = 1.15f)
            => StartCoroutine(HitFlareRoutine(pos, scale));

        private IEnumerator HitFlareRoutine(Vector2 pos, float scale)
        {
            var go = new GameObject("HitFlare2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-18f, 18f));
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetHitFlare();
            sr.sortingOrder = 80;

            float dur = 0.16f, t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                go.transform.localScale = new Vector3(Mathf.Lerp(scale * 0.6f, scale * 1.5f, p), Mathf.Lerp(scale, scale * 0.35f, p), 1f);
                sr.color = new Color(1f, 1f, 1f, 1f - p);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnPainLines(Vector2 headPos, float scale = 1.0f)
            => StartCoroutine(PainLinesRoutine(headPos, scale));

        private IEnumerator PainLinesRoutine(Vector2 pos, float scale)
        {
            var go = new GameObject("PainLines2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetPainLines();
            sr.sortingOrder = 84;

            float dur = 0.28f, t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                go.transform.localScale = Vector3.one * Mathf.Lerp(scale * 0.75f, scale * 1.25f, p);
                sr.color = new Color(1f, 1f, 1f, 1f - p);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnGroundCrack(Vector2 pos, float scale = 1.2f)
            => StartCoroutine(GroundCrackRoutine(pos, scale));

        private IEnumerator GroundCrackRoutine(Vector2 pos, float scale)
        {
            var go = new GameObject("GroundCrack2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetGroundCrack();
            sr.sortingOrder = 2;

            float dur = 2.0f, t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float a = t < 1.2f ? 0.85f : Mathf.Lerp(0.85f, 0f, (t - 1.2f) / 0.8f);
                sr.color = new Color(1f, 1f, 1f, a);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnScreenDim(float duration = 0.40f, float maxAlpha = 0.48f)
            => StartCoroutine(ScreenDimRoutine(duration, maxAlpha));

        private IEnumerator ScreenDimRoutine(float dur, float maxA)
        {
            var go = new GameObject("ScreenDim2D");
            go.transform.position = Vector3.zero;
            go.transform.localScale = new Vector3(26f, 26f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetPixelSquare();
            sr.sortingOrder = 6;

            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float a = p < 0.25f ? Mathf.Lerp(0f, maxA, p / 0.25f) : Mathf.Lerp(maxA, 0f, (p - 0.25f) / 0.75f);
                sr.color = new Color(0.02f, 0.03f, 0.08f, a);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnDirectionalSparks(Vector2 pos, Vector2 dir, Color col, int count = 10)
            => StartCoroutine(SparksRoutine(pos, dir, col, count));

        /// <summary>
        /// Stylized Mortal Kombat Arcade Light Blood Splatter!
        /// Arcing crimson droplets with gravity + subtle fading arena floor blood marks so hits feel punchy & readable!
        /// </summary>
        public void SpawnBloodSplatter(Vector2 pos, Vector2 impactDir, bool heavy, bool fatality = false)
            => StartCoroutine(BloodSplatterRoutine(pos, impactDir, heavy, fatality));

        private IEnumerator BloodSplatterRoutine(Vector2 pos, Vector2 dir, bool heavy, bool fatality)
        {
            if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
            dir.Normalize();

            int dropCount = fatality ? 22 : (heavy ? 11 : 6);
            var drops = new List<(Transform tr, SpriteRenderer sr, Vector2 vel, float grav, float rotSpd)>(dropCount);
            Sprite dropSp = SpriteArt2D.GetBloodDrop();

            for (int i = 0; i < dropCount; i++)
            {
                var g = new GameObject("BloodDrop2D");
                g.transform.position = new Vector3(pos.x + Random.Range(-0.18f, 0.18f), pos.y + Random.Range(-0.14f, 0.22f), 0f);
                float sc = fatality ? Random.Range(0.24f, 0.52f) : (heavy ? Random.Range(0.18f, 0.36f) : Random.Range(0.14f, 0.26f));
                g.transform.localScale = Vector3.one * sc;
                var sr = g.AddComponent<SpriteRenderer>();
                sr.sprite = dropSp;
                sr.color = Color.Lerp(new Color(0.92f, 0.06f, 0.10f, 0.96f), new Color(0.58f, 0.02f, 0.05f, 0.92f), Random.value);
                sr.sortingOrder = 84;

                float spread = fatality ? Random.Range(-Mathf.PI, Mathf.PI) : Random.Range(-0.92f, 0.92f);
                Vector2 v = new Vector2(
                    dir.x * Mathf.Cos(spread) - dir.y * Mathf.Sin(spread),
                    dir.x * Mathf.Sin(spread) + dir.y * Mathf.Cos(spread)
                ) * Random.Range(fatality ? 3.5f : 2.4f, fatality ? 8.8f : (heavy ? 6.4f : 4.6f));
                v.y += Random.Range(1.2f, fatality ? 4.4f : 2.6f);
                drops.Add((g.transform, sr, v, Random.Range(10.5f, 15.0f), Random.Range(-420f, 420f)));
            }

            // Spawn 1..3 subtle fading crimson splatter marks on the arena floor
            int splatCount = fatality ? 3 : (heavy ? 2 : 1);
            for (int s = 0; s < splatCount; s++)
            {
                Vector2 land = pos + dir * Random.Range(0.15f, fatality ? 1.15f : 0.65f) + new Vector2(Random.Range(-0.45f, 0.45f), Random.Range(-0.62f, -0.18f));
                StartCoroutine(FloorBloodSplatRoutine(land, fatality ? Random.Range(0.72f, 1.18f) : (heavy ? Random.Range(0.45f, 0.72f) : Random.Range(0.32f, 0.50f)), fatality ? 5.2f : 3.6f));
            }

            float dur = fatality ? 0.62f : 0.44f, t = 0f;
            while (t < dur)
            {
                float dt = Time.deltaTime;
                t += dt;
                float p = Mathf.Clamp01(t / dur);
                for (int i = 0; i < drops.Count; i++)
                {
                    var d = drops[i];
                    if (d.tr == null) continue;
                    d.vel.y -= d.grav * dt;
                    d.tr.position += new Vector3(d.vel.x * dt, d.vel.y * dt, 0f);
                    float ang = Mathf.Atan2(d.vel.y, d.vel.x) * Mathf.Rad2Deg - 90f;
                    d.tr.rotation = Quaternion.Euler(0f, 0f, ang);
                    Color c = d.sr.color;
                    d.sr.color = new Color(c.r, c.g, c.b, Mathf.Clamp01((1f - p) * 1.45f));
                    drops[i] = d;
                }
                yield return null;
            }
            foreach (var d in drops) if (d.tr != null) Destroy(d.tr.gameObject);
        }

        private IEnumerator FloorBloodSplatRoutine(Vector2 pos, float scale, float life)
        {
            var go = new GameObject("BloodSplatFloor");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetBloodSplat();
            sr.sortingOrder = 3;

            float t = 0f;
            while (t < life)
            {
                t += Time.deltaTime;
                float a = t < 0.08f
                    ? Mathf.Lerp(0f, 0.58f, t / 0.08f)
                    : (t < life * 0.55f ? 0.58f : Mathf.Lerp(0.58f, 0f, (t - life * 0.55f) / (life * 0.45f)));
                sr.color = new Color(1f, 1f, 1f, a);
                yield return null;
            }
            Destroy(go);
        }

        private IEnumerator SparksRoutine(Vector2 pos, Vector2 dir, Color col, int count)
        {
            if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
            dir.Normalize();

            var items = new List<(Transform tr, SpriteRenderer sr, Vector2 vel, float rotSpd)>(count);
            for (int i = 0; i < count; i++)
            {
                var g = new GameObject("SparkPx");
                g.transform.position = new Vector3(pos.x, pos.y, 0f);
                float s = Random.Range(0.11f, 0.24f);
                g.transform.localScale = Vector3.one * s;
                var sr = g.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteArt2D.GetPixelSquare();
                sr.color = i % 3 == 0 ? Color.white : col;
                sr.sortingOrder = 83;

                float spread = Random.Range(-1.15f, 1.15f);
                Vector2 v = new Vector2(
                    dir.x * Mathf.Cos(spread) - dir.y * Mathf.Sin(spread),
                    dir.x * Mathf.Sin(spread) + dir.y * Mathf.Cos(spread)
                ) * Random.Range(3.2f, 8.8f);
                items.Add((g.transform, sr, v, Random.Range(-520f, 520f)));
            }

            float dur = 0.36f, t = 0f;
            while (t < dur)
            {
                float dt = Time.deltaTime;
                t += dt;
                float p = Mathf.Clamp01(t / dur);
                for (int i = 0; i < items.Count; i++)
                {
                    var it = items[i];
                    if (it.tr == null) continue;
                    it.tr.position += new Vector3(it.vel.x * dt, it.vel.y * dt, 0f);
                    it.tr.Rotate(0f, 0f, it.rotSpd * dt);
                    Color c = it.sr.color;
                    it.sr.color = new Color(c.r, c.g, c.b, 1f - p);
                    it.vel *= Mathf.Pow(0.06f, dt);
                    items[i] = it;
                }
                yield return null;
            }
            foreach (var it in items) if (it.tr != null) Destroy(it.tr.gameObject);
        }

        public void SpawnTrailDot(Vector2 pos, Color col, float scale = 0.28f, float life = 0.26f)
            => StartCoroutine(TrailDotRoutine(pos, col, scale, life));

        private IEnumerator TrailDotRoutine(Vector2 pos, Color col, float scale, float life)
        {
            var g = new GameObject("TrailDot");
            g.transform.position = new Vector3(pos.x, pos.y, 0f);
            g.transform.localScale = Vector3.one * scale;
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = VisualFactory.CircleSprite;
            sr.color = col;
            sr.sortingOrder = 5;

            float t = 0f;
            while (t < life)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / life);
                sr.color = new Color(col.r, col.g, col.b, col.a * (1f - p));
                g.transform.localScale = Vector3.one * Mathf.Lerp(scale, scale * 0.2f, p);
                yield return null;
            }
            Destroy(g);
        }

        public void SpawnStarburst(Vector2 pos, Color tint, float scale = 1.2f)
            => StartCoroutine(StarburstRoutine(pos, tint, scale));

        private IEnumerator StarburstRoutine(Vector2 pos, Color tint, float scale)
        {
            var go = new GameObject("ImpactBurst2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetStarburst();
            sr.sortingOrder = 82;

            float dur = 0.26f, t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float s = p < 0.25f ? Mathf.Lerp(0.3f, scale, p / 0.25f) : Mathf.Lerp(scale, scale * 1.32f, (p - 0.25f) / 0.75f);
                go.transform.localScale = Vector3.one * s;
                sr.color = new Color(tint.r, tint.g, tint.b, 1f - p);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnClawMarks(Vector2 pos, float scale = 1.55f)
            => StartCoroutine(ClawMarksRoutine(pos, scale));

        private IEnumerator ClawMarksRoutine(Vector2 pos, float scale)
        {
            var go = new GameObject("ClawMarks2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetClawMarks();
            sr.sortingOrder = 86;

            float dur = 0.44f, t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                go.transform.localScale = Vector3.one * Mathf.Lerp(scale * 0.5f, scale * 1.18f, Mathf.Min(1f, p * 3f));
                sr.color = new Color(1f, 1f, 1f, 1f - p);
                yield return null;
            }
            Destroy(go);
        }

        public void SpawnShockwaveRing(Vector2 pos, Color color, float maxScale = 3.8f, float dur = 0.44f)
            => StartCoroutine(RingRoutine(pos, color, maxScale, dur));

        /// <summary>
        /// High-visibility Fight Me! style Ultimate Telegraph Danger Corridor & Arrow painted on the arena floor
        /// BEFORE the Ultimate fires so players see the exact trajectory and can time dodges/punishes!
        /// </summary>
        public void SpawnUltTelegraphLane(Vector2 origin, Vector2 dir, float length, float width, Color tint, float duration = 0.64f)
            => StartCoroutine(UltTelegraphRoutine(origin, dir, length, width, tint, duration));

        private IEnumerator UltTelegraphRoutine(Vector2 origin, Vector2 dir, float length, float width, Color tint, float dur)
        {
            if (dir.sqrMagnitude < 0.001f) dir = Vector2.right;
            dir.Normalize();
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            var root = new GameObject("UltTelegraphLane");
            root.transform.position = new Vector3(origin.x, origin.y, 0f);
            root.transform.rotation = Quaternion.Euler(0f, 0f, ang);

            // Outer glowing hazard arrow outline (SpriteArt2D.GetTelegraphArrow is 1.0u in X, 0.5u in Y at scale 1)
            var baseGo = new GameObject("ArrowOutline");
            baseGo.transform.SetParent(root.transform, false);
            baseGo.transform.localScale = new Vector3(length, width * 2.0f, 1f);
            var baseSr = baseGo.AddComponent<SpriteRenderer>();
            baseSr.sprite = SpriteArt2D.GetTelegraphArrow();
            baseSr.sortingOrder = 7;

            // Inner charge-up fill growing from 0 -> 100% length so players feel the exact strike moment!
            var fillGo = new GameObject("ArrowChargeFill");
            fillGo.transform.SetParent(root.transform, false);
            var fillSr = fillGo.AddComponent<SpriteRenderer>();
            fillSr.sprite = SpriteArt2D.GetTelegraphArrow();
            fillSr.sortingOrder = 8;

            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float pulse = 0.72f + 0.28f * Mathf.Sin(t * (p > 0.65f ? 42f : 18f));
                Color c = Color.Lerp(tint, new Color(1f, 0.92f, 0.35f), p * 0.45f);
                baseSr.color = new Color(c.r, c.g, c.b, 0.85f * pulse);
                fillGo.transform.localScale = new Vector3(Mathf.Max(0.15f, length * p), width * 1.65f, 1f);
                fillSr.color = new Color(1f, 0.96f, 0.65f, (0.35f + 0.55f * p) * pulse);
                yield return null;
            }
            Destroy(root);
        }

        /// <summary>Distinct Swole Doge Ultimate Telegraph: Expanding Golden Punch Cone!</summary>
        public void SpawnUltTelegraphCone(Vector2 origin, Vector2 dir, float length, float spreadWidth, Color tint, float duration = 0.72f)
            => StartCoroutine(UltConeRoutine(origin, dir, length, spreadWidth, tint, duration));

        private IEnumerator UltConeRoutine(Vector2 origin, Vector2 dir, float length, float spreadWidth, Color tint, float dur)
        {
            if (dir.sqrMagnitude < 0.001f) dir = Vector2.right;
            dir.Normalize();
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            var root = new GameObject("UltConeTelegraph");
            root.transform.position = new Vector3(origin.x, origin.y, 0f);
            root.transform.rotation = Quaternion.Euler(0f, 0f, ang);

            var outGo = new GameObject("ConeBase");
            outGo.transform.SetParent(root.transform, false);
            outGo.transform.localScale = new Vector3(length, spreadWidth, 1f);
            var outSr = outGo.AddComponent<SpriteRenderer>();
            outSr.sprite = SpriteArt2D.GetConeTelegraph();
            outSr.sortingOrder = 7;

            var fillGo = new GameObject("ConeFill");
            fillGo.transform.SetParent(root.transform, false);
            var fillSr = fillGo.AddComponent<SpriteRenderer>();
            fillSr.sprite = SpriteArt2D.GetConeTelegraph();
            fillSr.sortingOrder = 8;

            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float pulse = 0.72f + 0.28f * Mathf.Sin(t * (p > 0.6f ? 40f : 18f));
                outSr.color = new Color(tint.r, tint.g, tint.b, 0.82f * pulse);
                fillGo.transform.localScale = new Vector3(Mathf.Max(0.2f, length * p), spreadWidth * Mathf.Lerp(0.45f, 0.96f, p), 1f);
                fillSr.color = new Color(1f, 0.95f, 0.55f, (0.28f + 0.52f * p) * pulse);
                yield return null;
            }
            Destroy(root);
        }

        /// <summary>
        /// Distinct Ground Target Landing Circle (+ optional Throw Flight Path from caster to zone!)
        /// Used by Çaycı Hüseyin's Tea Tray Toss & Gebeş Kaplumbağa's Sky Turtle Smash!
        /// </summary>
        public void SpawnUltTargetZone(Vector2 casterPos, Vector2 landPos, float radius, Color tint, float duration = 0.78f, bool drawThrowPath = true)
            => StartCoroutine(UltTargetZoneRoutine(casterPos, landPos, radius, tint, duration, drawThrowPath));

        private IEnumerator UltTargetZoneRoutine(Vector2 casterPos, Vector2 landPos, float radius, Color tint, float dur, bool drawPath)
        {
            var root = new GameObject("UltTargetZone");
            root.transform.position = new Vector3(landPos.x, landPos.y, 0f);

            var ringGo = new GameObject("ZoneOuter");
            ringGo.transform.SetParent(root.transform, false);
            ringGo.transform.localScale = Vector3.one * radius;
            var ringSr = ringGo.AddComponent<SpriteRenderer>();
            ringSr.sprite = SpriteArt2D.GetTargetZoneCircle();
            ringSr.sortingOrder = 7;

            var fillGo = new GameObject("ZoneCharge");
            fillGo.transform.SetParent(root.transform, false);
            var fillSr = fillGo.AddComponent<SpriteRenderer>();
            fillSr.sprite = VisualFactory.CircleSprite;
            fillSr.sortingOrder = 8;

            GameObject pathGo = null;
            SpriteRenderer pathSr = null;
            if (drawPath)
            {
                Vector2 delta = landPos - casterPos;
                float len = Mathf.Max(0.4f, delta.magnitude);
                float ang = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
                pathGo = new GameObject("ThrowPathPreview");
                pathGo.transform.position = new Vector3(casterPos.x, casterPos.y, 0f);
                pathGo.transform.rotation = Quaternion.Euler(0f, 0f, ang);
                pathGo.transform.localScale = new Vector3(len, 1.35f, 1f);
                pathSr = pathGo.AddComponent<SpriteRenderer>();
                pathSr.sprite = SpriteArt2D.GetTelegraphArrow();
                pathSr.sortingOrder = 6;
            }

            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float pulse = 0.76f + 0.24f * Mathf.Sin(t * (p > 0.65f ? 42f : 18f));
                ringGo.transform.Rotate(0f, 0f, 95f * Time.deltaTime);
                ringSr.color = new Color(tint.r, tint.g, tint.b, 0.92f * pulse);
                fillGo.transform.localScale = Vector3.one * (radius * 1.95f * p);
                fillSr.color = new Color(tint.r, tint.g, tint.b, (0.14f + 0.34f * p) * pulse);
                if (pathSr != null) pathSr.color = new Color(1f, 0.85f, 0.32f, 0.52f * pulse);
                yield return null;
            }
            if (pathGo != null) Destroy(pathGo);
            Destroy(root);
        }

        /// <summary>Çaycı Hüseyin Ultimate visual: Parabolic 2.5D spinning silver tea tray tossed directly onto the telegraphed zone!</summary>
        public void SpawnThrowArcTray(Vector2 startPos, Vector2 landPos, float dur = 0.32f)
            => StartCoroutine(ThrowArcTrayRoutine(startPos, landPos, dur));

        private IEnumerator ThrowArcTrayRoutine(Vector2 startPos, Vector2 landPos, float dur)
        {
            var go = new GameObject("ArcTeaTray2D");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetTeaTray();
            sr.sortingOrder = 90;

            float t = 0f, trailT = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float arc = Mathf.Sin(p * Mathf.PI) * 1.65f;
                Vector2 cur = Vector2.Lerp(startPos, landPos, p);
                go.transform.position = new Vector3(cur.x, cur.y + arc, 0f);
                go.transform.localScale = Vector3.one * (1.28f + Mathf.Sin(p * Mathf.PI) * 0.58f);
                go.transform.Rotate(0f, 0f, -1080f * Time.deltaTime);
                trailT += Time.deltaTime;
                if (trailT >= 0.03f)
                {
                    trailT = 0f;
                    SpawnTrailDot(cur + new Vector2(0f, arc), new Color(1f, 0.42f, 0.16f, 0.72f), 0.38f, 0.24f);
                }
                yield return null;
            }
            SpawnShockwaveRing(landPos, new Color(1f, 0.40f, 0.16f), 4.2f, 0.45f);
            SpawnGroundCrack(landPos, 1.25f);
            Destroy(go);
        }

        /// <summary>Oğlum Bak Git Skill 1 visual: Sweeping wooden municipal street broom slashing across a wide arc!</summary>
        public void SpawnBroomSweep(Vector2 origin, Vector2 dir, float reach = 1.95f)
            => StartCoroutine(BroomSweepRoutine(origin, dir, reach));

        private IEnumerator BroomSweepRoutine(Vector2 origin, Vector2 dir, float reach)
        {
            var go = new GameObject("StreetBroomSweep2D");
            Destroy(go, 0.42f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetStreetBroom();
            sr.sortingOrder = 91;

            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            float startAng = baseAng - 68f;
            float endAng = baseAng + 68f;
            float dur = 0.24f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float ease = 1f - (1f - p) * (1f - p);
                float ang = Mathf.Lerp(startAng, endAng, ease);
                float rad = ang * Mathf.Deg2Rad;
                Vector2 sweepDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                go.transform.position = new Vector3(origin.x + sweepDir.x * (reach * 0.56f), origin.y + sweepDir.y * (reach * 0.56f), 0f);
                go.transform.rotation = Quaternion.Euler(0f, 0f, ang);
                go.transform.localScale = Vector3.one * Mathf.Lerp(1.10f, 1.38f, Mathf.Sin(p * Mathf.PI));
                sr.color = new Color(1f, 1f, 1f, p > 0.72f ? Mathf.Lerp(1f, 0f, (p - 0.72f) / 0.28f) : 1f);
                yield return null;
            }
            Destroy(go);
        }

        /// <summary>Oğlum Bak Git Ultimate visual: Massive overhead street broom slamming straight onto the telegraphed zone!</summary>
        public void SpawnGiantBroomSlam(Vector2 landPos, float dur = 0.28f)
            => StartCoroutine(GiantBroomSlamRoutine(landPos, dur));

        private IEnumerator GiantBroomSlamRoutine(Vector2 landPos, float dur)
        {
            var shGo = new GameObject("BroomSlamShadow");
            shGo.transform.position = new Vector3(landPos.x, landPos.y - 0.14f, 0f);
            var shSr = shGo.AddComponent<SpriteRenderer>();
            shSr.sprite = VisualFactory.CircleSprite;
            shSr.sortingOrder = 9;

            var go = new GameObject("GiantStreetBroom2D");
            Destroy(go, dur + 0.35f);
            Destroy(shGo, dur + 0.35f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetStreetBroom();
            sr.sortingOrder = 93;

            Vector2 skyStart = landPos + new Vector2(-0.65f, 5.4f);
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float ease = p * p;
                Vector2 cur = Vector2.Lerp(skyStart, landPos, ease);
                go.transform.position = new Vector3(cur.x, cur.y + 0.55f, 0f);
                go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-32f, -88f, ease));
                go.transform.localScale = Vector3.one * Mathf.Lerp(2.15f, 1.85f, ease);
                shGo.transform.localScale = new Vector3(Mathf.Lerp(0.9f, 3.8f, ease), Mathf.Lerp(0.3f, 1.3f, ease), 1f);
                shSr.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.15f, 0.62f, ease));
                yield return null;
            }
            go.transform.localScale = new Vector3(2.25f, 1.45f, 1f);
            SpawnShockwaveRing(landPos, new Color(1.0f, 0.54f, 0.14f), 4.8f, 0.48f);
            SpawnShockwaveRing(landPos, VisualFactory.Gold, 3.2f, 0.34f);
            SpawnGroundCrack(landPos, 1.50f);
            SpawnDirectionalSparks(landPos, Vector2.up, new Color(1.0f, 0.68f, 0.18f), 18);
            yield return new WaitForSeconds(0.22f);
            if (shGo != null) Destroy(shGo);
            if (go != null) Destroy(go);
        }

        /// <summary>Arif Işık Ultimate visual: Retro G.O.R.A. UFO descends over the target zone firing a blinding emerald-cyan tractor beam!</summary>
        public void SpawnGoraUfoDrop(Vector2 landPos, float dur = 0.34f)
            => StartCoroutine(GoraUfoDropRoutine(landPos, dur));

        private IEnumerator GoraUfoDropRoutine(Vector2 landPos, float dur)
        {
            var shGo = new GameObject("UfoDropShadow");
            shGo.transform.position = new Vector3(landPos.x, landPos.y - 0.14f, 0f);
            var shSr = shGo.AddComponent<SpriteRenderer>();
            shSr.sprite = VisualFactory.CircleSprite;
            shSr.sortingOrder = 9;

            var beamGo = new GameObject("UfoTractorBeam");
            beamGo.transform.position = new Vector3(landPos.x, landPos.y + 1.45f, 0f);
            var beamSr = beamGo.AddComponent<SpriteRenderer>();
            beamSr.sprite = VisualFactory.CircleSprite;
            beamSr.color = new Color(0.20f, 0.98f, 0.72f, 0f);
            beamSr.sortingOrder = 89;

            var ufoGo = new GameObject("GoraUfo2D");
            Destroy(ufoGo, dur + 0.45f);
            Destroy(beamGo, dur + 0.45f);
            Destroy(shGo, dur + 0.45f);
            var sr = ufoGo.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetGoraUfo();
            sr.sortingOrder = 94;

            Vector2 skyStart = landPos + new Vector2(-1.8f, 6.2f);
            Vector2 hoverPos = landPos + new Vector2(0f, 2.35f);
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float ease = 1f - (1f - p) * (1f - p);
                Vector2 cur = Vector2.Lerp(skyStart, hoverPos, ease);
                ufoGo.transform.position = new Vector3(cur.x, cur.y, 0f);
                ufoGo.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-18f, 4f, ease));
                ufoGo.transform.localScale = Vector3.one * Mathf.Lerp(1.25f, 1.85f, ease);
                shGo.transform.localScale = new Vector3(Mathf.Lerp(0.8f, 4.1f, ease), Mathf.Lerp(0.3f, 1.5f, ease), 1f);
                shSr.color = new Color(0.08f, 0.92f, 0.64f, Mathf.Lerp(0.10f, 0.42f, ease));
                yield return null;
            }

            // Blinding emerald-cyan tractor beam slam onto landPos!
            beamGo.transform.localScale = new Vector3(2.85f, 4.4f, 1f);
            beamSr.color = new Color(0.24f, 1.0f, 0.74f, 0.68f);
            SpawnShockwaveRing(landPos, new Color(0.22f, 0.98f, 0.72f), 5.2f, 0.48f);
            SpawnShockwaveRing(landPos, VisualFactory.Gold, 3.4f, 0.34f);
            SpawnGroundCrack(landPos, 1.55f);
            SpawnDirectionalSparks(landPos, Vector2.up, new Color(0.28f, 1.0f, 0.78f), 20);

            float hold = 0.28f, ht = 0f;
            while (ht < hold)
            {
                ht += Time.deltaTime;
                float q = Mathf.Clamp01(ht / hold);
                beamSr.color = new Color(0.24f, 1.0f, 0.74f, Mathf.Lerp(0.68f, 0f, q));
                ufoGo.transform.position = new Vector3(hoverPos.x + q * 2.2f, hoverPos.y + q * 4.8f, 0f);
                yield return null;
            }
            if (shGo != null) Destroy(shGo);
            if (beamGo != null) Destroy(beamGo);
            if (ufoGo != null) Destroy(ufoGo);
        }

        /// <summary>Gebeş Kaplumbağa Ultimate visual: Giant sunglasses turtle plummeting from the sky straight onto the target zone!</summary>
        public void SpawnSkyTurtleDrop(Vector2 landPos, float dur = 0.30f)
            => StartCoroutine(SkyTurtleDropRoutine(landPos, dur));

        private IEnumerator SkyTurtleDropRoutine(Vector2 landPos, float dur)
        {
            var shGo = new GameObject("TurtleDropShadow");
            shGo.transform.position = new Vector3(landPos.x, landPos.y - 0.15f, 0f);
            var shSr = shGo.AddComponent<SpriteRenderer>();
            shSr.sprite = VisualFactory.CircleSprite;
            shSr.sortingOrder = 9;

            var go = new GameObject("GiantGebesTurtle2D");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetGebesTurtle();
            sr.sortingOrder = 92;

            Vector2 skyStart = landPos + new Vector2(0f, 7.2f);
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                float ease = p * p; // Accelerating gravity slam!
                Vector2 cur = Vector2.Lerp(skyStart, landPos, ease);
                go.transform.position = new Vector3(cur.x, cur.y, 0f);
                go.transform.localScale = Vector3.one * Mathf.Lerp(2.25f, 1.55f, ease);
                shGo.transform.localScale = new Vector3(Mathf.Lerp(0.8f, 3.6f, ease), Mathf.Lerp(0.3f, 1.3f, ease), 1f);
                shSr.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.15f, 0.62f, ease));
                yield return null;
            }
            // Brief comic squash on landing + huge emerald shockwave!
            go.transform.localScale = new Vector3(2.2f, 1.0f, 1f);
            SpawnShockwaveRing(landPos, new Color(0.24f, 0.96f, 0.46f), 5.0f, 0.52f);
            SpawnShockwaveRing(landPos, VisualFactory.Gold, 3.4f, 0.38f);
            SpawnGroundCrack(landPos, 1.55f);
            SpawnDirectionalSparks(landPos, Vector2.up, new Color(0.26f, 0.96f, 0.48f), 18);
            yield return new WaitForSeconds(0.22f);
            Destroy(shGo);
            Destroy(go);
        }

        // =====================================================================
        // BESPOKE PER-FIGHTER MORTAL KOMBAT CINEMATIC FATALITY CHOREOGRAPHIES!
        // =====================================================================
        public void PlayFighterFatality(string killerId, Vector2 killerPos, Transform victimTransform, Vector2 victimPos, System.Action onShatterImpact)
            => StartCoroutine(FighterFatalityRoutine(killerId, killerPos, victimTransform, victimPos, onShatterImpact));

        private IEnumerator FighterFatalityRoutine(string killerId, Vector2 killerPos, Transform victimTr, Vector2 vPos, System.Action onShatterImpact)
        {
            // 1. DRAMATIC MORTAL KOMBAT ARENA BLACKOUT (deep obsidian-crimson darkness + focused spotlight on victim!)
            AudioManager.Instance?.PlayFatalityDarkness();
            SpawnScreenDim(2.15f, 0.86f);

            var haloGo = new GameObject("FatalitySpotlightHalo");
            haloGo.transform.position = new Vector3(vPos.x, vPos.y, 0f);
            haloGo.transform.localScale = Vector3.one * 4.4f;
            var haloSr = haloGo.AddComponent<SpriteRenderer>();
            haloSr.sprite = SpriteArt2D.GetSpotlightHalo();
            haloSr.color = new Color(1f, 0.16f, 0.14f, 0.45f);
            haloSr.sortingOrder = 7;

            // Glowing crimson-gold floor spotlight ring locked under the helpless dizzy victim!
            var spotGo = new GameObject("FatalitySpotlight");
            spotGo.transform.position = new Vector3(vPos.x, vPos.y - 0.15f, 0f);
            spotGo.transform.localScale = Vector3.one * 2.35f;
            var spotSr = spotGo.AddComponent<SpriteRenderer>();
            spotSr.sprite = SpriteArt2D.GetTargetZoneCircle();
            spotSr.color = new Color(1f, 0.18f, 0.16f, 0.94f);
            spotSr.sortingOrder = 8;

            // Brief eerie blackout anticipation pause before killer's deep-bass Fatality Ultimate booms!
            yield return new WaitForSeconds(0.24f);

            if (killerId == "road_uncle")
            {
                // 1. HIT THE ROAD AMCA — "PRIVATE PROPERTY EXPRESS!" (Deep-Bass Ultimate Voice synced with Triple Pickup Smash!)
                AudioManager.Instance?.PlayDeepFatalityUltVoice("road_uncle");
                yield return new WaitForSeconds(0.26f);

                // Left + Right twin GMC Pickups slam simultaneously into the victim!
                AudioManager.Instance?.PlayTruckHorn();
                SpawnGiantPickupTruck(vPos, true);
                SpawnGiantPickupTruck(vPos, false);
                yield return new WaitForSeconds(0.24f);

                // Pancake-squash the victim between the two trucks + stylized arcade blood!
                if (victimTr != null) victimTr.localScale = new Vector3(1.55f, 0.32f, 1f);
                SpawnBloodSplatter(vPos, Vector2.up, true, false);
                SpawnShockwaveRing(vPos, VisualFactory.Gold, 4.6f, 0.42f);
                SpawnGroundCrack(vPos, 1.45f);
                AudioManager.Instance?.PlayBloodHit();
                yield return new WaitForSeconds(0.32f);

                // Third COLOSSAL 2.15x Center Pickup blasts through right at voice climax!
                var bigTruck = new GameObject("ColossalFatalityTruck");
                var bsr = bigTruck.AddComponent<SpriteRenderer>();
                bsr.sprite = SpriteArt2D.GetPickupTruck();
                bsr.sortingOrder = 95;
                bigTruck.transform.localScale = Vector3.one * 2.15f;
                Vector2 st = new Vector2(-7.5f, vPos.y), en = new Vector2(7.5f, vPos.y);
                bool hitDone = false;
                float dur = 0.48f, t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float p = Mathf.Clamp01(t / dur);
                    bigTruck.transform.position = Vector2.Lerp(st, en, p);
                    if (!hitDone && p >= 0.46f)
                    {
                        hitDone = true;
                        Destroy(spotGo);
                        Destroy(haloGo);
                        onShatterImpact?.Invoke();
                    }
                    yield return null;
                }
                Destroy(bigTruck);
                yield break;
            }
            else if (killerId == "swole_doge")
            {
                // 2. SWOLE DOGE — "OMEGA ORA-ORA METEOR!" (Deep-Bass ORA ORA synced with 8-Way Fist Blitz + Sky Fist!)
                AudioManager.Instance?.PlayDeepFatalityUltVoice("swole_doge");
                spotSr.color = new Color(1f, 0.82f, 0.14f, 0.94f);
                haloSr.color = new Color(1f, 0.72f, 0.12f, 0.45f);

                for (int k = 0; k < 8; k++)
                {
                    float ang = (k * 45f) * Mathf.Deg2Rad;
                    Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 1.9f;
                    var fGo = new GameObject("FatalityOraFist");
                    fGo.transform.position = vPos + off;
                    fGo.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-off.y, -off.x) * Mathf.Rad2Deg);
                    fGo.transform.localScale = Vector3.one * 1.25f;
                    var fsr = fGo.AddComponent<SpriteRenderer>();
                    fsr.sprite = SpriteArt2D.GetDogeFist();
                    fsr.sortingOrder = 93;
                    StartCoroutine(MoveAndDestroy(fGo, vPos + off, vPos, 0.11f));

                    SpawnHitFlare(vPos + Random.insideUnitCircle * 0.45f, 1.35f);
                    SpawnClawMarks(vPos, 1.35f);
                    if (k % 2 == 0) SpawnBloodSplatter(vPos, -off.normalized, false, false);
                    AudioManager.Instance?.PlayBloodHit();
                    if (victimTr != null) victimTr.localScale = new Vector3(Random.Range(0.75f, 1.35f), Random.Range(0.70f, 1.25f), 1f);
                    yield return new WaitForSeconds(0.095f);
                }

                // Colossal 3.1x Sky Golden Fist slam + VINE BOOM!
                var mega = new GameObject("ColossalDogeFist");
                var msr = mega.AddComponent<SpriteRenderer>();
                msr.sprite = SpriteArt2D.GetDogeFist();
                msr.sortingOrder = 96;
                mega.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
                mega.transform.localScale = Vector3.one * 3.0f;
                float dt2 = 0.24f, t2 = 0f;
                while (t2 < dt2)
                {
                    t2 += Time.deltaTime;
                    float p = Mathf.Clamp01(t2 / dt2);
                    mega.transform.position = Vector2.Lerp(vPos + Vector2.up * 6.5f, vPos, p * p);
                    yield return null;
                }
                AudioManager.Instance?.PlayVineBoom();
                SpawnGroundCrack(vPos, 1.85f);
                SpawnShockwaveRing(vPos, VisualFactory.Gold, 5.8f, 0.55f);
                Destroy(spotGo);
                Destroy(haloGo);
                onShatterImpact?.Invoke();
                yield return new WaitForSeconds(0.22f);
                Destroy(mega);
                yield break;
            }
            else if (killerId == "cayci_reis")
            {
                // 3. ÇAYCI HÜSEYİN — "SON ÇAYLARRR!! KAYNAR KAZAN!" (Deep-Bass ÇAYLARRR!! synced with Vortex + Sky Tray!)
                AudioManager.Instance?.PlayDeepFatalityUltVoice("cayci_reis");
                spotSr.color = new Color(1f, 0.34f, 0.14f, 0.94f);
                haloSr.color = new Color(1f, 0.36f, 0.12f, 0.46f);

                var glasses = new List<Transform>();
                for (int k = 0; k < 8; k++)
                {
                    var g = new GameObject("RitualTeaGlass");
                    var gsr = g.AddComponent<SpriteRenderer>();
                    gsr.sprite = SpriteArt2D.GetTeaGlass();
                    gsr.sortingOrder = 92;
                    g.transform.localScale = Vector3.one * 1.15f;
                    glasses.Add(g.transform);
                }

                float spinDur = 0.76f, st = 0f;
                while (st < spinDur)
                {
                    st += Time.deltaTime;
                    float p = Mathf.Clamp01(st / spinDur);
                    float rad = Mathf.Lerp(2.85f, 0.25f, p * p);
                    for (int k = 0; k < glasses.Count; k++)
                    {
                        float a = (k / 8f) * Mathf.PI * 2f + p * 8.5f;
                        glasses[k].position = new Vector3(vPos.x + Mathf.Cos(a) * rad, vPos.y + Mathf.Sin(a) * rad, 0f);
                        glasses[k].Rotate(0f, 0f, -720f * Time.deltaTime);
                    }
                    yield return null;
                }
                foreach (var tr in glasses) if (tr != null) Destroy(tr.gameObject);
                SpawnBloodSplatter(vPos, Vector2.up, true, false);

                // Colossal 2.65x Spinning Silver Tea Tray slams straight down from above!
                var bigTray = new GameObject("ColossalTeaTray");
                var tsr = bigTray.AddComponent<SpriteRenderer>();
                tsr.sprite = SpriteArt2D.GetTeaTray();
                tsr.sortingOrder = 96;
                bigTray.transform.localScale = Vector3.one * 2.65f;
                float td = 0.26f, tt = 0f;
                while (tt < td)
                {
                    tt += Time.deltaTime;
                    float p = Mathf.Clamp01(tt / td);
                    bigTray.transform.position = Vector2.Lerp(vPos + Vector2.up * 6.8f, vPos, p * p);
                    bigTray.transform.Rotate(0f, 0f, -1200f * Time.deltaTime);
                    yield return null;
                }
                AudioManager.Instance?.PlayWallSlam();
                SpawnShockwaveRing(vPos, new Color(1f, 0.34f, 0.14f), 5.8f, 0.56f);
                SpawnGroundCrack(vPos, 1.80f);
                Destroy(spotGo);
                Destroy(haloGo);
                onShatterImpact?.Invoke();
                yield return new WaitForSeconds(0.22f);
                Destroy(bigTray);
                yield break;
            }
            else if (killerId == "oglum_bak_git")
            {
                // OĞLUM BAK GİT — "SÜPÜRGE FIRTINASI FATALITY!" (Deep-Bass "OĞLUM BAK GİT!" + 3 Rapid Whacks + Colossal Overhead Slam!)
                AudioManager.Instance?.PlayDeepFatalityUltVoice("oglum_bak_git");
                spotSr.color = new Color(1.0f, 0.50f, 0.12f, 0.94f);
                haloSr.color = new Color(1.0f, 0.55f, 0.14f, 0.48f);

                for (int k = 0; k < 3; k++)
                {
                    Vector2 side = (k % 2 == 0) ? Vector2.right : Vector2.left;
                    SpawnBroomSweep(vPos - side * 1.15f, side, 2.25f);
                    SpawnHitFlare(vPos + Random.insideUnitCircle * 0.35f, 1.45f);
                    SpawnBloodSplatter(vPos, side, true, false);
                    SpawnDirectionalSparks(vPos, side, new Color(1.0f, 0.68f, 0.18f), 12);
                    AudioManager.Instance?.PlayBroomBonk();
                    AudioManager.Instance?.PlayBloodHit();
                    if (victimTr != null) victimTr.localScale = new Vector3(1.38f, 0.58f - k * 0.10f, 1f);
                    yield return new WaitForSeconds(0.24f);
                }

                // Colossal Overhead Street Broom Finale -> 64-Piece Shatter!
                SpawnGiantBroomSlam(vPos, 0.26f);
                yield return new WaitForSeconds(0.26f);
                AudioManager.Instance?.PlayBroomBonk();
                AudioManager.Instance?.PlayWallSlam();
                if (victimTr != null) victimTr.localScale = new Vector3(1.75f, 0.24f, 1f);
                Destroy(spotGo);
                Destroy(haloGo);
                onShatterImpact?.Invoke();
                yield break;
            }
            else if (killerId == "arif_isik")
            {
                // ARİF IŞIK (G.O.R.A.) — "G.O.R.A. KAÇIRILMA FATALITY!" (Deep-Bass "BİR CİSİM YAKLAŞIYOR!" + UFO Tractor Beam Abduction + Slam!)
                AudioManager.Instance?.PlayDeepFatalityUltVoice("arif_isik");
                spotSr.color = new Color(0.20f, 0.98f, 0.70f, 0.94f);
                haloSr.color = new Color(0.18f, 0.96f, 0.68f, 0.52f);

                var ufo = new GameObject("ColossalGoraFatalityUfo");
                var usr = ufo.AddComponent<SpriteRenderer>();
                usr.sprite = SpriteArt2D.GetGoraUfo();
                usr.sortingOrder = 96;
                ufo.transform.localScale = Vector3.one * 2.35f;

                var beam = new GameObject("FatalityTractorBeam");
                var bsr = beam.AddComponent<SpriteRenderer>();
                bsr.sprite = VisualFactory.CircleSprite;
                bsr.color = new Color(0.22f, 1.0f, 0.74f, 0.56f);
                bsr.sortingOrder = 90;
                beam.transform.position = new Vector3(vPos.x, vPos.y + 1.6f, 0f);
                beam.transform.localScale = new Vector3(3.1f, 5.2f, 1f);

                // UFO glides into hover above victim
                Vector2 uStart = vPos + new Vector2(-5.5f, 4.6f);
                Vector2 uHover = vPos + new Vector2(0f, 3.05f);
                float td = 0.36f, tt = 0f;
                while (tt < td)
                {
                    tt += Time.deltaTime;
                    float p = Mathf.Clamp01(tt / td);
                    ufo.transform.position = Vector2.Lerp(uStart, uHover, 1f - (1f - p) * (1f - p));
                    yield return null;
                }

                // Tractor beam lifts & spins victim 3 times in mid-air!
                Vector3 origPos = victimTr != null ? victimTr.position : (Vector3)vPos;
                float liftDur = 0.68f, lt = 0f;
                while (lt < liftDur)
                {
                    lt += Time.deltaTime;
                    float p = Mathf.Clamp01(lt / liftDur);
                    if (victimTr != null)
                    {
                        victimTr.position = origPos + new Vector3(Mathf.Sin(p * 18f) * 0.18f, Mathf.Lerp(0f, 2.25f, p), 0f);
                        victimTr.rotation = Quaternion.Euler(0f, 0f, p * 1080f);
                    }
                    yield return null;
                }

                // High-velocity slam straight back into arena floor -> 64-Piece Shatter!
                float slamDur = 0.16f, st = 0f;
                while (st < slamDur)
                {
                    st += Time.deltaTime;
                    float p = Mathf.Clamp01(st / slamDur);
                    if (victimTr != null)
                    {
                        victimTr.position = Vector3.Lerp(origPos + Vector3.up * 2.25f, origPos, p * p);
                        victimTr.localScale = new Vector3(Mathf.Lerp(1f, 1.72f, p), Mathf.Lerp(1f, 0.28f, p), 1f);
                    }
                    yield return null;
                }
                if (victimTr != null) victimTr.rotation = Quaternion.identity;
                AudioManager.Instance?.PlayWallSlam();
                AudioManager.Instance?.PlayVineBoom();
                SpawnShockwaveRing(vPos, new Color(0.22f, 1.0f, 0.72f), 6.0f, 0.56f);
                SpawnGroundCrack(vPos, 1.90f);
                Destroy(beam);
                Destroy(spotGo);
                Destroy(haloGo);
                onShatterImpact?.Invoke();
                yield return new WaitForSeconds(0.24f);
                Destroy(ufo);
                yield break;
            }
            else
            {
                // 4. GEBEŞ KAPLUMBAĞA — "GEBEŞ METEOR YAĞMURU!" (Deep-Bass GEBEŞ KAPLUMBAĞA!! synced with Orbital Meteor Turtle!)
                AudioManager.Instance?.PlayDeepFatalityUltVoice("gebes_kaplumbaga");
                spotSr.color = new Color(0.24f, 0.96f, 0.46f, 0.94f);
                haloSr.color = new Color(0.18f, 0.92f, 0.44f, 0.44f);

                Vector2[] corners = { new Vector2(-2.2f, 1.8f), new Vector2(2.2f, 1.8f), new Vector2(-2.2f, -1.8f), new Vector2(2.2f, -1.8f) };
                foreach (var c in corners)
                {
                    var mGo = new GameObject("FatalityMic");
                    var msr = mGo.AddComponent<SpriteRenderer>();
                    msr.sprite = SpriteArt2D.GetMicBlast();
                    msr.sortingOrder = 92;
                    mGo.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-c.y, -c.x) * Mathf.Rad2Deg);
                    mGo.transform.localScale = Vector3.one * 1.25f;
                    StartCoroutine(MoveAndDestroy(mGo, vPos + c, vPos, 0.48f));
                }
                yield return new WaitForSeconds(0.48f);
                SpawnShockwaveRing(vPos, new Color(0.62f, 0.48f, 1f), 3.6f, 0.35f);
                SpawnBloodSplatter(vPos, Vector2.up, false, false);

                // Colossal 3.4x Aviator-Sunglasses Boss Gebeş Kaplumbağa drops from orbit!
                var megaTurtle = new GameObject("ColossalGebesMeteor");
                var gsr = megaTurtle.AddComponent<SpriteRenderer>();
                gsr.sprite = SpriteArt2D.GetGebesTurtle();
                gsr.sortingOrder = 96;
                float dropDur = 0.34f, dt3 = 0f;
                while (dt3 < dropDur)
                {
                    dt3 += Time.deltaTime;
                    float p = Mathf.Clamp01(dt3 / dropDur);
                    float ease = p * p;
                    megaTurtle.transform.position = Vector2.Lerp(vPos + Vector2.up * 7.8f, vPos, ease);
                    megaTurtle.transform.localScale = Vector3.one * Mathf.Lerp(3.2f, 2.35f, ease);
                    yield return null;
                }
                if (victimTr != null) victimTr.localScale = new Vector3(1.85f, 0.14f, 1f);
                megaTurtle.transform.localScale = new Vector3(2.9f, 1.5f, 1f);
                AudioManager.Instance?.PlayTurtleSmash();
                SpawnShockwaveRing(vPos, new Color(0.24f, 0.98f, 0.46f), 6.2f, 0.60f);
                SpawnGroundCrack(vPos, 2.0f);
                yield return new WaitForSeconds(0.14f);
                Destroy(spotGo);
                Destroy(haloGo);
                onShatterImpact?.Invoke();
                yield return new WaitForSeconds(0.22f);
                Destroy(megaTurtle);
                yield break;
            }
        }

        private IEnumerator MoveAndDestroy(GameObject go, Vector2 a, Vector2 b, float dur)
        {
            float t = 0f;
            while (t < dur && go != null)
            {
                t += Time.deltaTime;
                go.transform.position = Vector2.Lerp(a, b, Mathf.Clamp01(t / dur));
                yield return null;
            }
            if (go != null) Destroy(go);
        }

        private IEnumerator RingRoutine(Vector2 pos, Color color, float maxScale, float dur)
        {
            var go = new GameObject("Shockwave2D");
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetRingShockwave();
            sr.sortingOrder = 72;

            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                go.transform.localScale = Vector3.one * Mathf.Lerp(0.4f, maxScale, 1f - Mathf.Pow(1f - p, 2.2f));
                sr.color = new Color(color.r, color.g, color.b, (1f - p) * 0.92f);
                yield return null;
            }
            Destroy(go);
        }

        /// <summary>
        /// SIGNATURE FIGHT ME! CRAZY GUYS CLASH DEATH/K.O. ANIMATION (0:53.7 & 3:44):
        /// Shatters the defeated fighter's ACTUAL PNG texture into 64 real textured chunks blasting 360 deg +
        /// giant expanding translucent white shockwave ring + sparkle dust!
        /// </summary>
        public void SpawnSpriteShatter(Vector2 centerPos, Sprite sourceSprite, float worldScale, bool flipX)
            => StartCoroutine(SpriteShatterRoutine(centerPos, sourceSprite, worldScale, flipX));

        private IEnumerator SpriteShatterRoutine(Vector2 centerPos, Sprite sourceSprite, float worldScale, bool flipX)
        {
            // Giant translucent white shockwave ring from KO center!
            SpawnShockwaveRing(centerPos, Color.white, 5.6f, 0.72f);
            SpawnShockwaveRing(centerPos, VisualFactory.Gold, 3.8f, 0.48f);
            SpawnDirectionalSparks(centerPos, Vector2.up, Color.white, 18);

            if (sourceSprite == null || sourceSprite.texture == null) yield break;

            Texture2D tex = sourceSprite.texture;
            int grid = 8; // 8x8 = up to 64 real textured pixel/sprite chunks!
            float cellW = tex.width / (float)grid;
            float cellH = tex.height / (float)grid;
            float ppu = sourceSprite.pixelsPerUnit;
            float worldW = (tex.width / ppu) * worldScale;
            float worldH = (tex.height / ppu) * worldScale;
            bool canRead = tex.isReadable;

            var chunks = new List<(Transform tr, SpriteRenderer sr, Vector2 vel, float rotSpd)>(grid * grid);

            for (int gy = 0; gy < grid; gy++)
            {
                for (int gx = 0; gx < grid; gx++)
                {
                    if (canRead)
                    {
                        Color centerPx = tex.GetPixel(Mathf.Clamp((int)((gx + 0.5f) * cellW), 0, tex.width - 1), Mathf.Clamp((int)((gy + 0.5f) * cellH), 0, tex.height - 1));
                        if (centerPx.a < 0.12f) continue; // Skip empty transparent corners!
                    }

                    Rect sub = new Rect(gx * cellW, gy * cellH, cellW, cellH);
                    Sprite piece = Sprite.Create(tex, sub, new Vector2(0.5f, 0.5f), ppu);

                    float relX = ((gx + 0.5f) / grid - 0.5f) * worldW * (flipX ? -1f : 1f);
                    float relY = ((gy + 0.5f) / grid - 0.45f) * worldH;
                    Vector2 spawnPos = centerPos + new Vector2(relX, relY);

                    var cg = new GameObject("KoShard");
                    cg.transform.position = new Vector3(spawnPos.x, spawnPos.y, 0f);
                    cg.transform.localScale = new Vector3(worldScale * (flipX ? -1f : 1f), worldScale, 1f);

                    var sr = cg.AddComponent<SpriteRenderer>();
                    sr.sprite = piece;
                    sr.sortingOrder = 88;

                    Vector2 outDir = (spawnPos - centerPos);
                    if (outDir.sqrMagnitude < 0.01f) outDir = Random.insideUnitCircle.normalized;
                    else outDir = (outDir.normalized + Random.insideUnitCircle * 0.35f).normalized;

                    Vector2 vel = outDir * Random.Range(3.2f, 9.6f);
                    chunks.Add((cg.transform, sr, vel, Random.Range(-640f, 640f)));
                }
            }

            float dur = 1.25f, t = 0f;
            while (t < dur)
            {
                float dt = Time.unscaledDeltaTime; // Runs smoothly even during dramatic KO slow-mo!
                t += dt;
                float p = Mathf.Clamp01(t / dur);
                for (int i = 0; i < chunks.Count; i++)
                {
                    var c = chunks[i];
                    if (c.tr == null) continue;
                    c.tr.position += new Vector3(c.vel.x * dt, c.vel.y * dt, 0f);
                    c.tr.Rotate(0f, 0f, c.rotSpd * dt);
                    c.vel *= Mathf.Pow(0.18f, dt);
                    float a = p < 0.55f ? 1f : Mathf.Lerp(1f, 0f, (p - 0.55f) / 0.45f);
                    c.sr.color = new Color(1f, 1f, 1f, a);
                    chunks[i] = c;
                }
                yield return null;
            }

            foreach (var c in chunks)
                if (c.tr != null) Destroy(c.tr.gameObject);
        }

        /// <summary>Distinct Coral-Red radial wall impact flash + dark crack lines for Wall-Slam readability (Concept 06)!</summary>
        public void SpawnWallImpactBurst(Vector2 pos, Vector2 bounceNormal)
            => StartCoroutine(WallImpactBurstRoutine(pos, bounceNormal));

        private IEnumerator WallImpactBurstRoutine(Vector2 pos, Vector2 normal)
        {
            SpawnShockwaveRing(pos, VisualFactory.Coral, 2.85f, 0.34f);
            SpawnDirectionalSparks(pos, normal, VisualFactory.Coral, 10);
            SpawnGroundCrack(pos - normal * 0.35f, 1.05f);
            yield return null;
        }

        /// <summary>Road Uncle Ultimate: Ring-angled 3/4 White Pickup Truck with short tire skids, warm dust puffs, and quick clean pass!</summary>
        public void SpawnGiantPickupTruck(Vector2 targetPos, bool movingRight)
            => StartCoroutine(GiantPickupRoutine(targetPos, movingRight));

        private IEnumerator GiantPickupRoutine(Vector2 targetPos, bool movingRight)
        {
            var go = new GameObject("GiantPickupTruck2D");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetPickupTruck();
            sr.sortingOrder = 64; // Cleanly above ring floor & silhouettes, never covers UI damage/HUD!
            sr.flipX = !movingRight;
            go.transform.localScale = Vector3.one * 1.18f;

            float dir = movingRight ? 1f : -1f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, -dir * 2.5f);
            Vector2 start = new Vector2(-dir * 6.8f, targetPos.y - 0.14f);
            Vector2 end = new Vector2(dir * 6.8f, targetPos.y - 0.14f);

            float dur = 0.48f, t = 0f, skidTick = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                Vector2 pos = Vector2.Lerp(start, end, p);
                go.transform.position = new Vector3(pos.x, pos.y + Mathf.Sin(p * 28f) * 0.05f, 0f);
                skidTick += Time.deltaTime;
                if (skidTick >= 0.065f)
                {
                    skidTick = 0f;
                    // Short fading dual tire skid mark on the ring mat!
                    StartCoroutine(TireSkidFadeRoutine(pos - new Vector2(dir * 0.65f, 0.36f), 0.95f));
                    // Controlled warm dust puff behind rear wheels
                    StartCoroutine(DustPuffRoutine(pos - new Vector2(dir * 1.45f, 0.32f), -dir));
                }
                yield return null;
            }
            Destroy(go);
        }

        private IEnumerator TireSkidFadeRoutine(Vector2 pos, float life)
        {
            var g = new GameObject("TireSkid2D");
            g.transform.position = new Vector3(pos.x, pos.y, 0f);
            g.transform.localScale = new Vector3(1.15f, 0.72f, 1f);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetTireSkid();
            sr.sortingOrder = 4;

            float t = 0f;
            while (t < life)
            {
                t += Time.deltaTime;
                float a = Mathf.Clamp01(1f - (t / life)) * 0.72f;
                sr.color = new Color(1f, 1f, 1f, a);
                yield return null;
            }
            Destroy(g);
        }

        private IEnumerator DustPuffRoutine(Vector2 pos, float backDir)
        {
            var g = new GameObject("TruckDust2D");
            g.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteArt2D.GetDustPuff();
            sr.sortingOrder = 60;

            float dur = 0.38f, t = 0f;
            float baseScale = Random.Range(0.55f, 0.88f);
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                g.transform.position += new Vector3(backDir * 1.1f * Time.deltaTime, 0.55f * Time.deltaTime, 0f);
                g.transform.localScale = Vector3.one * Mathf.Lerp(baseScale * 0.65f, baseScale * 1.45f, p);
                sr.color = new Color(1f, 1f, 1f, (1f - p) * 0.72f);
                yield return null;
            }
            Destroy(g);
        }
    }
}
