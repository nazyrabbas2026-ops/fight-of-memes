using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MemeClash.Data;
using MemeClash.UI;
using UnityEngine;

namespace MemeClash.Core
{
    /// <summary>
    /// Built-in Automated Live Playtest & Visual QA Harness (activated ONLY via "-qa-test" CLI flag).
    /// Covers all 13 Championship Boxing Broadcast reference screens & flows:
    /// Lobby -> Selection Poster -> Match Start (DÖVÜŞ!) -> Live Fight -> Attack/Cooldown ->
    /// Ulti Ready -> Pickup Truck Pass -> Real 64-Piece Round KO -> Post-Match (Win & Defeat) ->
    /// Fighter Cards (real upgrade test!) -> Settings (toggle & save persistence check!).
    /// </summary>
    public class QaPlaytestRunner : MonoBehaviour
    {
        private SaveManager _save;
        private CombatDirector _director;
        private GameUIManager _ui;
        private string _outDir;
        private readonly List<string> _errors = new List<string>();
        private readonly StringBuilder _log = new StringBuilder();

        public void Begin(SaveManager save, CombatDirector director, GameUIManager ui, string outDir)
        {
            _save = save;
            _director = director;
            _ui = ui;
            _outDir = outDir;
            Directory.CreateDirectory(_outDir);
            Application.logMessageReceived += OnUnityLog;
            StartCoroutine(RunFullPlaytest());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnUnityLog;
        }

        private void OnUnityLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                _errors.Add($"[{type}] {condition}\n{stackTrace}");
        }

        private IEnumerator Capture(string fileName)
        {
            yield return new WaitForEndOfFrame();
            string path = Path.Combine(_outDir, fileName);
            ScreenCapture.CaptureScreenshot(path);
            yield return null;
            yield return null;
            _log.AppendLine($"CAPTURED: {fileName}");
        }

        private void AuditAssets()
        {
            _log.AppendLine("=== ASSET AUDIT ===");
            foreach (var f in GameCatalog.Fighters)
            {
                var sp = VisualFactory.LoadFighterSprite(f.resourcePath);
                var s1 = SpriteArt2D.GetSkillIcon(f.skill1.id);
                var s2 = SpriteArt2D.GetSkillIcon(f.skill2.id);
                bool readable = sp != null && sp.texture != null && sp.texture.isReadable;
                _log.AppendLine($"Fighter {f.id} ({f.displayName}): sprite={(sp != null ? "OK" : "MISSING")}, isReadable={readable}, s1={(s1 != null ? "OK" : "MISSING")}, s2={(s2 != null ? "OK" : "MISSING")}");
                if (sp == null || !readable || s1 == null || s2 == null)
                    _errors.Add($"Invalid/missing fighter asset or unreadable texture for {f.id}");
            }

            string[] requiredUi =
            {
                "icon_vs_copper", "icon_wall_crack", "icon_range_pin", "icon_music_note",
                "icon_speaker_sfx", "icon_monitor", "icon_cross_red", "icon_reroll",
                "icon_star_spark", "icon_portrait_mask", "icon_ring_progress", "icon_check_cyan",
                "vfx_truck", "skill_shove", "skill_truck", "skill_bana_anlat", "skill_gebes_turtle"
            };
            int okUi = 0;
            foreach (string u in requiredUi)
            {
                if (VisualFactory.LoadUiSprite(u) != null) okUi++;
                else _errors.Add($"Missing Broadcast UI sprite: Resources/UI/{u}");
            }
            _log.AppendLine($"Broadcast UI sprites loaded: {okUi}/{requiredUi.Length}");
        }

        private IEnumerator RunFullPlaytest()
        {
            yield return new WaitForSeconds(0.45f);
            AuditAssets();

            // 1. Ref 01: Lobby (Hit The Road Amca + Gebeş)
            _ui.QaSelectFighter("road_uncle");
            yield return new WaitForSeconds(0.30f);
            yield return Capture("qa_01_lobby.png");

            // 2. Ref 13: Settings Modal + Real Persistence Verification!
            _ui.QaOpenSettings();
            yield return new WaitForSeconds(0.30f);
            yield return Capture("qa_13_settings.png");

            bool origMusic = _save.Data.musicEnabled;
            _save.Data.musicEnabled = !origMusic;
            _save.Save();
            var verifySave = new SaveManager();
            bool persistedOk = verifySave.Data.musicEnabled == !origMusic;
            _log.AppendLine($"SETTINGS_PERSISTENCE_CHECK={(persistedOk ? "PASS" : "FAIL")} (toggled musicEnabled -> {verifySave.Data.musicEnabled})");
            if (!persistedOk) _errors.Add("Settings persistence check failed!");
            _save.Data.musicEnabled = origMusic;
            _save.Save();
            _ui.QaCloseModal();

            // 3. Ref 12: Fighter Cards Modal + Real Upgrade Condition Verification!
            var progTest = _save.GetProgress("road_uncle");
            int reqCards = GameCatalog.GetCardsForNextLevel(progTest.level);
            int reqCoins = GameCatalog.GetCoinsForNextLevel(progTest.level);
            // Case A: Insufficient cards -> CanUpgrade MUST be false
            progTest.cards = Mathf.Max(0, reqCards - 1);
            bool canBefore = _save.CanUpgrade("road_uncle");
            // Case B: Sufficient cards & coins -> CanUpgrade MUST be true & TryUpgradeCard increments level!
            progTest.cards = reqCards;
            _save.Data.coins = Mathf.Max(_save.Data.coins, reqCoins + 100);
            bool canWhenReady = _save.CanUpgrade("road_uncle");
            int lvlBefore = progTest.level;
            bool didUpgrade = _save.TryUpgradeCard("road_uncle");
            bool upgradeOk = (!canBefore) && canWhenReady && didUpgrade && (progTest.level == lvlBefore + 1);
            _log.AppendLine($"CARD_UPGRADE_CHECK={(upgradeOk ? "PASS" : "FAIL")} (before={canBefore}, ready={canWhenReady}, upgraded={didUpgrade}, lvl {lvlBefore}->{progTest.level})");
            if (!upgradeOk) _errors.Add("Card upgrade rule verification failed!");

            _ui.QaOpenCards();
            yield return new WaitForSeconds(0.35f);
            yield return Capture("qa_12_cards.png");
            _ui.QaCloseModal();

            // 4. Ref 02: Fighter Selection Boxing Poster
            _ui.QaOpenSlot();
            yield return new WaitForSeconds(0.85f);
            yield return Capture("qa_02_selection.png");

            // 5. Ref 03: Match Start (RAUND 1 -> DÖVÜŞ! banner cleanly clear of faces!)
            _ui.QaStartBattle();
            yield return new WaitForSeconds(1.42f); // Right as "DÖVÜŞ!" ribbon appears!
            yield return Capture("qa_03_match_start.png");

            // 6. Ref 04: Live Fight HUD (Skill 1 ready + Skill 2 radial cooldown ring!)
            yield return new WaitForSeconds(0.75f);
            _log.AppendLine("LIVE_R1: " + _director.QaGetLiveSnapshot());
            yield return Capture("qa_04_live_fight.png");

            // 7. Ref 07: Primary Attack (El İtişi + radial cooldown ring!)
            bool s1 = _director.TriggerPlayerSkill(1);
            _log.AppendLine($"TriggerSkill1={s1}");
            yield return new WaitForSeconds(0.18f);
            yield return Capture("qa_07_el_itisi.png");

            // 8. Ref 09: Ulti Ready Glow ("ULTİ HAZIR")
            _director.QaFastForwardUltReady();
            yield return new WaitForSeconds(0.20f);
            yield return Capture("qa_09_ulti_ready.png");

            // 9. Ref 05 & 10: Hit The Road Ultimate Telegraph -> 3/4 White Pickup Truck Pass!
            bool s2 = _director.TriggerPlayerSkill(2);
            _log.AppendLine($"TriggerSkill2Ult={s2}");
            yield return new WaitForSeconds(0.55f); // Telegraph lane
            yield return Capture("qa_05_ulti_telegraph.png");
            yield return new WaitForSeconds(0.66f); // Right as 3/4 white pickup truck blasts across ring with tire skids!
            yield return Capture("qa_10_truck_pass.png");

            // 10. Ref 08: Real Round K.O. + 64-Piece Original Texture Shatter + Upper Broadcast Ribbon!
            yield return new WaitForSeconds(0.65f);
            _director.QaForceRoundKo(true);
            yield return new WaitForSeconds(0.42f); // Right as 64-piece shatter & RAUND 1 SENİN ribbon display together!
            yield return Capture("qa_08_round_ko.png");

            // 11. Ref 11: Real Victory & Defeat Post-Match Summaries!
            yield return new WaitForSeconds(3.95f); // Wait full Round 1 KO transition + Round 2 intro so controls unlock naturally
            _director.QaSimulateMatchPointFinishHim();
            yield return new WaitForSeconds(0.28f);
            yield return Capture("qa_10b_finish_him.png");
            bool fatFired = _director.TriggerPlayerSkill(2);
            _log.AppendLine($"FATALITY_TRIGGERED={fatFired}");
            yield return new WaitForSeconds(5.4f); // Wait full Triple-Truck Fatality + settle into real Victory Post-Match Modal!
            yield return Capture("qa_11_postmatch_win.png");

            // Also capture authentic Defeat state layout (Ref 11 remaining enemy HP bar + consolation gold + -10 trophies + wall slams!)
            _ui.QaShowPostMatchPreview(new MatchSummary
            {
                won = false,
                stageNumber = _save.Data.currentStage,
                isBossStage = false,
                trophyDelta = -10,
                coinsEarned = 62,
                enemyRemainingHpPct = 46,
                wallSlams = 5,
                winnerConfig = GameCatalog.GetFighter("gebes_kaplumbaga"),
                awardedCrate = null
            });
            yield return new WaitForSeconds(0.25f);
            yield return Capture("qa_11_postmatch_defeat.png");

            _log.AppendLine("=== QA SUMMARY ===");
            _log.AppendLine($"TOTAL_ERRORS={_errors.Count}");
            foreach (var e in _errors) _log.AppendLine("ERROR: " + e);

            File.WriteAllText(Path.Combine(_outDir, "qa_report.txt"), _log.ToString());
            yield return new WaitForSeconds(0.25f);
            Application.Quit();
        }
    }
}
