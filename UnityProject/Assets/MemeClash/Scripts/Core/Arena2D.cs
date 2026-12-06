using MemeClash.Data;
using UnityEngine;

namespace MemeClash.Core
{
    public struct ArenaClampInfo
    {
        public Vector2 pos;
        public bool hitWall;
        public Vector2 bounceNormal;
    }

    /// <summary>
    /// Renders our REAL full-screen 9:16 painted Stadium Arena PNGs (Octagon Cage, Wrestling Ring, Ice Octagon, Stadium Soccer)
    /// matching our Golden Master Art Bible (01_lobby_ui.jpg & 02_battle_arena.jpg),
    /// with strict inner floor boundary clamping so fighters NEVER step outside the painted cage or ropes!
    /// </summary>
    public class Arena2D : MonoBehaviour
    {
        // Matched precisely to the painted center arena floor inside our 720x1280 9:16 backdrops!
        public static readonly Vector2 ArenaCenter = new Vector2(0f, 0.28f);
        public const float FighterInnerLimitX = 2.55f;
        public const float FighterInnerLimitY = 2.25f;
        public const float ProjectileWallLimitX = 3.28f;
        public const float ProjectileWallLimitY = 2.82f;
        private static readonly float OctApothem = Mathf.Cos(Mathf.PI / 8f); // ~0.92388

        public OctagonArenaConfig CurrentConfig { get; private set; }

        private SpriteRenderer _backdropRend;
        private SpriteRenderer _ambientFillRend;
        private SpriteRenderer _flashOverlayRend;
        private float _wallFlashTimer;

        public void Initialize()
        {
            // Wide darkened ambient stadium fill behind 9:16 portrait frame so 16:9 desktop never shows dead solid black bars!
            var ambGo = new GameObject("AmbientStadiumFrame");
            ambGo.transform.SetParent(transform, false);
            ambGo.transform.position = Vector3.zero;
            ambGo.transform.localScale = new Vector3(3.15f, 1.55f, 1f);
            _ambientFillRend = ambGo.AddComponent<SpriteRenderer>();
            _ambientFillRend.color = new Color(0.18f, 0.22f, 0.34f, 0.72f);
            _ambientFillRend.sortingOrder = -25;

            var bgGo = new GameObject("PaintedArenaBackdrop");
            bgGo.transform.SetParent(transform, false);
            bgGo.transform.position = Vector3.zero;
            _backdropRend = bgGo.AddComponent<SpriteRenderer>();
            _backdropRend.sortingOrder = -20;

            var flashGo = new GameObject("ArenaWallFlash");
            flashGo.transform.SetParent(transform, false);
            flashGo.transform.position = new Vector3(ArenaCenter.x, ArenaCenter.y, 0f);
            _flashOverlayRend = flashGo.AddComponent<SpriteRenderer>();
            _flashOverlayRend.sprite = SpriteArt2D.GetRingShockwave();
            _flashOverlayRend.transform.localScale = new Vector3(4.2f, 3.8f, 1f);
            _flashOverlayRend.sortingOrder = 3;
            _flashOverlayRend.color = new Color(1f, 0.88f, 0.18f, 0f);

            ApplyTheme(GameCatalog.Arenas[0]);
        }

        public void ApplyTheme(OctagonArenaConfig cfg)
        {
            CurrentConfig = cfg;
            if (Camera.main != null)
                Camera.main.backgroundColor = new Color(0.04f, 0.06f, 0.11f);

            string assetName = "arena_octagon";
            switch (cfg.style)
            {
                case ArenaStyle.OctagonCage: assetName = "arena_octagon"; break;
                case ArenaStyle.WrestlingRing: assetName = "arena_wrestling"; break;
                case ArenaStyle.IceRink: assetName = "arena_ice"; break;
                case ArenaStyle.SoccerPitch: assetName = "arena_soccer"; break;
            }

            var sp = VisualFactory.LoadArenaBackdrop(assetName);
            _backdropRend.sprite = sp;
            if (_ambientFillRend != null)
            {
                _ambientFillRend.sprite = sp;
                _ambientFillRend.color = Color.Lerp(new Color(0.10f, 0.13f, 0.22f, 0.78f), cfg.accentColor * 0.28f, 0.35f);
            }
        }

        public void TriggerWallFlash()
        {
            _wallFlashTimer = 0.28f;
        }

        private void Update()
        {
            if (_wallFlashTimer > 0f && _flashOverlayRend != null)
            {
                _wallFlashTimer = Mathf.Max(0f, _wallFlashTimer - Time.deltaTime);
                float a = (_wallFlashTimer / 0.28f) * 0.72f;
                _flashOverlayRend.color = new Color(1f, 0.86f, 0.18f, a);
            }
        }

        /// <summary>
        /// Keeps every pixel of every fighter strictly INSIDE the painted Octagon fence / Wrestling ropes!
        /// </summary>
        public ArenaClampInfo ClampFighter(Vector2 worldPos)
            => ClampToBounds(worldPos, FighterInnerLimitX, FighterInnerLimitY);

        /// <summary>Clamps thrown signs & ricochet bats directly onto the real painted fence / ring ropes!</summary>
        public ArenaClampInfo ClampProjectile(Vector2 worldPos)
            => ClampToBounds(worldPos, ProjectileWallLimitX, ProjectileWallLimitY);

        private ArenaClampInfo ClampToBounds(Vector2 worldPos, float limX, float limY)
        {
            Vector2 rel = worldPos - ArenaCenter;
            bool isOctagon = CurrentConfig != null &&
                (CurrentConfig.style == ArenaStyle.OctagonCage || CurrentConfig.style == ArenaStyle.IceRink);

            if (isOctagon)
            {
                float nx = rel.x / limX;
                float ny = rel.y / limY;
                bool hit = false;
                Vector2 normal = Vector2.zero;

                for (int k = 0; k < 8; k++)
                {
                    float theta = k * Mathf.PI / 4f;
                    float ux = Mathf.Cos(theta);
                    float uy = Mathf.Sin(theta);
                    float dist = nx * ux + ny * uy;
                    if (dist > OctApothem)
                    {
                        float excess = dist - OctApothem;
                        nx -= ux * excess;
                        ny -= uy * excess;
                        hit = true;
                        normal = new Vector2(-ux, -uy);
                    }
                }

                return new ArenaClampInfo
                {
                    pos = ArenaCenter + new Vector2(nx * limX, ny * limY),
                    hitWall = hit,
                    bounceNormal = normal
                };
            }
            else
            {
                bool hit = false;
                Vector2 normal = Vector2.zero;
                if (rel.x < -limX) { rel.x = -limX; hit = true; normal = Vector2.right; }
                else if (rel.x > limX) { rel.x = limX; hit = true; normal = Vector2.left; }
                if (rel.y < -limY) { rel.y = -limY; hit = true; normal = Vector2.up; }
                else if (rel.y > limY) { rel.y = limY; hit = true; normal = Vector2.down; }

                return new ArenaClampInfo
                {
                    pos = ArenaCenter + rel,
                    hitWall = hit,
                    bounceNormal = normal
                };
            }
        }
    }
}
