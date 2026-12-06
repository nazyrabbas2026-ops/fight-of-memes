using System.Collections;
using System.Collections.Generic;
using MemeClash.Core;
using MemeClash.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MemeClash.UI
{
    /// <summary>
    /// Championship Boxing Broadcast 9:16 Portrait uGUI for Meme Clash Online!
    /// Unified design language across all 13 reference screens:
    /// - Deep Navy (#0A1426 / #101E38), Burnished Copper trim (#C87634), Warm Off-White text (#F8F2E4)
    /// - Semantic signals: Turquoise = Player / Skill [1] / In-Range, Coral = Rival / Out-of-Range / Risk, Amber = Ulti [2] / Primary CTA
    /// - Cut-corner chamfered panels, pointed hexagonal broadcast ribbons, circular portrait frames,
    ///   radial 360-degree cooldown rings, non-color icon/text state labels, and notch-safe responsive layout.
    /// - Preserves 100% of untouched original Fighter PNG sprites (preserveAspect = true, never stretched!).
    /// </summary>
    public class GameUIManager : MonoBehaviour
    {
        private SaveManager _save;
        private CombatDirector _director;

        private Canvas _canvas;
        private RectTransform _canvasRt;
        private RectTransform _root;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;

        private GameObject _lobbyLayer;
        private GameObject _battleLayer;
        private RectTransform _floatingLayer;
        private GameObject _modalBackdrop;
        private RectTransform _modalFrame;
        private RectTransform _modalCard;
        private VerticalLayoutGroup _modalLayout;

        // Lobby Dynamic Refs (Ref 01)
        private Text _coinsTxt;
        private Text _gemsTxt;
        private Text _trophiesTxt;
        private Text _arenaPillTitle;
        private Image _arenaTrophyFill;
        private Text _arenaTrophyProgTxt;
        private Text _heroRarityTxt;
        private Image _heroRarityBg;
        private Text _heroRoleTxt;
        private Image _heroRoleBg;
        private Text _heroNameTxt;
        private Text _heroLevelTxt;
        private Button _playBtn;
        private Image _playBtnBg;
        private Image _playBtnIcon;
        private Text _playBtnKicker;
        private Text _playBtnTxt;
        private Text _cardsBadgeTxt;
        private GameObject _cardsBadgeObj;
        private readonly Button[] _crateSlotBtns = new Button[4];
        private readonly Image[] _crateSlotIcons = new Image[4];
        private readonly Text[] _crateSlotSubLabels = new Text[4];
        private readonly Image[] _crateSlotPillBgs = new Image[4];
        private readonly Text[] _crateSlotLabels = new Text[4];
        private readonly Image[] _crateSlotBgs = new Image[4];
        private readonly bool[] _crateSlotReady = new bool[4];

        // Battle Top HUD Refs (Refs 03..10)
        private GameObject _battleTopHudObj;
        private Text _battleStageTitle;
        private Image _battleStageBorder;
        private Image _battleStageFill;
        private Text _wallSlamTxt;
        private Image _pPortrait;
        private Image _ePortrait;
        private Text _pHudNameTxt;
        private Text _eHudNameTxt;
        private Image _pHpFill;
        private Image _pHpTrail;
        private Text _pHpTxt;
        private Image _eHpFill;
        private Image _eHpTrail;
        private Text _eHpTxt;
        private Text _pStatusTxt;
        private Text _eStatusTxt;

        private Text _pWorldHpTxt;
        private Text _eWorldHpTxt;
        private Coroutine _slotSpinCoroutine;

        // Compact Boss Crown Ribbon (Boss Stages 5, 10, 15...)
        private GameObject _bossBarObj;
        private Image _bossHpFill;
        private Text _bossHpTxt;

        // Broadcast Center Banner Ribbon (DÖVÜŞ! / RAUND 1 / RAUND 1 RAKİBİN — never blocks faces or shatter!)
        private Text _countdownTxt;
        private RectTransform _centerBannerRt;
        private Image _centerBannerBorder;
        private Image _centerBannerFill;
        private Text _centerBannerTxt;
        private Coroutine _centerBannerCoroutine;

        // Bottom 2 Manual Tap Skill Buttons (Refs 04..10)
        private GameObject _bottomSkillDockObj;
        private Image _tapHintBorder;
        private Image _tapHintIcon;
        private Text _tapHintTxt;

        private Button _s1Btn;
        private Image _s1Frame;
        private Image _s1Icon;
        private Text _s1NameTxt;
        private GameObject _s1CdGroup;
        private Image _s1CdRing;
        private Text _s1CdTxt;
        private GameObject _s1StatePillObj;
        private Image _s1StatePillBg;
        private Text _s1StatePillTxt;

        private Button _s2Btn;
        private Image _s2Frame;
        private Image _s2Icon;
        private Text _s2NameTxt;
        private GameObject _s2CdGroup;
        private Image _s2CdRing;
        private Text _s2CdTxt;
        private GameObject _s2ReadyPillObj;
        private Image _s2ReadyPillBg;
        private Text _s2ReadyPillTxt;
        private RectTransform _s2SunburstRt;
        private Image _s2SunburstImg;

        // Cinematic Ultimate Cut-In & Fatality Cinema
        private GameObject _cutInBanner;
        private Image _cutInPortrait;
        private Text _cutInKicker;
        private Text _cutInTitle;

        private GameObject _emoteTray;
        private readonly Image[] _pRoundOrbs = new Image[2];
        private readonly Image[] _eRoundOrbs = new Image[2];
        private RectTransform _toastyPopup;
        private Image _toastyImg;
        private Coroutine _toastyCoroutine;
        private GameObject _fatalityCinemaObj;
        private Text _fatalityTitleTxt;
        private Image _fatalityTopGlow;
        private Image _fatalityBotGlow;

        private RectTransform _activeModalSunburst;
        private readonly List<Coroutine> _modalFxCoroutines = new List<Coroutine>();

        private string _inspectedFighterId = "road_uncle";
        private float _pTrailVal = 1f;
        private float _eTrailVal = 1f;
        private float _pTargetHp = 1f;
        private float _eTargetHp = 1f;
        private bool _s1ReadyPulse;
        private bool _s2ReadyPulse;
        private bool _s2FinishHimPulse;
        private bool _lastUpgradeFlash;

        public void Initialize(SaveManager save, CombatDirector director)
        {
            _save = save;
            _director = director;
            _inspectedFighterId = _save.Data.selectedFighterId;

            BuildCanvas();
            BuildLobbyLayer();
            BuildBattleLayer();
            BuildFloatingAndModalLayers();

            _director.OnHudUpdated += HandleHudUpdate;
            _director.OnFloatingText += SpawnFloatingText;
            _director.OnCutIn += ShowCutInSplash;
            _director.OnCenterBanner += ShowCenterBanner;
            _director.OnFatalityCinema += ShowFatalityCinema;
            _director.OnToasty += ShowToastyPopup;
            _director.OnMatchFinished += ShowPostMatchModal;

            ShowLobby();
        }

        // QA Inspection Helpers (does not alter normal gameplay flow!)
        public void QaSelectFighter(string fighterId)
        {
            _save.Data.selectedFighterId = fighterId;
            _inspectedFighterId = fighterId;
            _director.EnterLobbyShowcase();
            ShowLobby();
        }
        public void QaOpenCards() => OpenCardsModal();
        public void QaOpenSlot() => OpenPreBattleSlotMachine();
        public void QaOpenSettings() => OpenSettingsModal();
        public void QaCloseModal() => CloseModal();
        public void QaStartBattle() => StartBattle();
        public void QaShowPostMatchPreview(MatchSummary summary) => ShowPostMatchModal(summary);

        private void Update()
        {
            SyncSafeArea();
            float t = Time.unscaledTime;

            if (_lobbyLayer != null && _lobbyLayer.activeSelf && !_modalBackdrop.activeSelf)
            {
                if (_playBtn != null)
                {
                    float ps = 1f + Mathf.Sin(t * 3.2f) * 0.014f;
                    _playBtn.transform.localScale = new Vector3(ps, ps, 1f);
                }
                for (int i = 0; i < 4; i++)
                {
                    if (_crateSlotIcons[i] != null)
                    {
                        if (_crateSlotReady[i])
                        {
                            float bounce = 1f + Mathf.Sin(t * 4.8f + i) * 0.045f;
                            float rot = Mathf.Sin(t * 3.6f + i) * 3.8f;
                            _crateSlotIcons[i].rectTransform.localScale = new Vector3(bounce, bounce, 1f);
                            _crateSlotIcons[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);
                        }
                        else
                        {
                            _crateSlotIcons[i].rectTransform.localScale = Vector3.one;
                            _crateSlotIcons[i].rectTransform.localRotation = Quaternion.identity;
                        }
                    }
                }
            }

            if (_battleLayer != null && _battleLayer.activeSelf)
            {
                _pTrailVal = Mathf.MoveTowards(_pTrailVal, _pTargetHp, Time.deltaTime * 0.45f);
                _eTrailVal = Mathf.MoveTowards(_eTrailVal, _eTargetHp, Time.deltaTime * 0.45f);
                if (_pHpTrail != null) _pHpTrail.fillAmount = Mathf.Max(_pTargetHp, _pTrailVal);
                if (_eHpTrail != null) _eHpTrail.fillAmount = Mathf.Max(_eTargetHp, _eTrailVal);

                if (_s1Btn != null)
                {
                    float p1 = _s1ReadyPulse ? 1f + Mathf.Sin(t * 6.5f) * 0.020f : 1f;
                    _s1Btn.transform.localScale = new Vector3(p1, p1, 1f);
                }
                if (_s2Btn != null)
                {
                    float p2 = _s2ReadyPulse ? 1f + Mathf.Sin(t * (_s2FinishHimPulse ? 13f : 8.5f)) * (_s2FinishHimPulse ? 0.055f : 0.038f) : 1f;
                    _s2Btn.transform.localScale = new Vector3(p2, p2, 1f);
                }
                if (_s2SunburstRt != null && _s2SunburstRt.gameObject.activeSelf)
                {
                    _s2SunburstRt.Rotate(0f, 0f, -44f * Time.unscaledDeltaTime);
                }
            }

            if (_activeModalSunburst != null && _modalBackdrop != null && _modalBackdrop.activeSelf)
            {
                _activeModalSunburst.Rotate(0f, 0f, -20f * Time.unscaledDeltaTime);
            }
        }

        private void BuildCanvas()
        {
            var cGo = new GameObject("GameCanvas");
            _canvas = cGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;

            var scaler = cGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            cGo.AddComponent<GraphicRaycaster>();
            _canvasRt = cGo.GetComponent<RectTransform>();

            var safeGo = new GameObject("SafeFrame");
            _root = safeGo.AddComponent<RectTransform>();
            _root.SetParent(_canvasRt, false);
            _root.anchorMin = new Vector2(0.5f, 0.5f);
            _root.anchorMax = new Vector2(0.5f, 0.5f);
            _root.pivot = new Vector2(0.5f, 0.5f);
            _root.sizeDelta = new Vector2(1080f, 1920f);
            _root.anchoredPosition = Vector2.zero;
            SyncSafeArea(true);
        }

        /// <summary>
        /// Respects Screen.safeArea for notched tall portrait devices while keeping a clean 9:16 1080x1920
        /// broadcast column centered inside wide Windows desktop windows!
        /// </summary>
        private void SyncSafeArea(bool force = false)
        {
            if (_root == null || _canvasRt == null) return;
            Rect sa = Screen.safeArea;
            Vector2Int sz = new Vector2Int(Screen.width, Screen.height);
            if (!force && sa == _lastSafeArea && sz == _lastScreenSize) return;
            _lastSafeArea = sa;
            _lastScreenSize = sz;

            float cw = Mathf.Max(1080f, _canvasRt.rect.width);
            float ch = Mathf.Max(1920f, _canvasRt.rect.height);
            float scaleX = sz.x > 0 ? cw / sz.x : 1f;
            float scaleY = sz.y > 0 ? ch / sz.y : 1f;

            float topInset = Mathf.Max(0f, (sz.y - (sa.y + sa.height)) * scaleY);
            float botInset = Mathf.Max(0f, sa.y * scaleY);
            float availH = Mathf.Max(1600f, ch - topInset - botInset);
            float targetH = Mathf.Min(1920f, availH);
            float targetW = Mathf.Min(1080f, cw);

            _root.sizeDelta = new Vector2(targetW, targetH);
            _root.anchoredPosition = new Vector2(0f, (botInset - topInset) * 0.5f);
        }

        // =====================================================================
        // 1. LIVE BATTLE HUD (Refs 03, 04, 05, 06, 07, 08, 09, 10)
        // =====================================================================
        private void BuildBattleLayer()
        {
            _battleLayer = new GameObject("BattleLayer");
            var rt = _battleLayer.AddComponent<RectTransform>();
            rt.SetParent(_root, false);
            StretchFull(rt);

            // --- TOP BALANCED BROADCAST SCOREBOARD ---
            var topWrap = new GameObject("BattleTopHud");
            var topPanel = topWrap.AddComponent<RectTransform>();
            topPanel.SetParent(rt, false);
            topPanel.anchorMin = new Vector2(0f, 1f);
            topPanel.anchorMax = new Vector2(1f, 1f);
            topPanel.pivot = new Vector2(0.5f, 1f);
            topPanel.anchoredPosition = new Vector2(0f, -8f);
            topPanel.sizeDelta = new Vector2(-18f, 238f);
            _battleTopHudObj = topWrap;

            var topBg = topWrap.AddComponent<Image>();
            topBg.sprite = VisualFactory.ChamferPanelSprite;
            topBg.type = Image.Type.Sliced;
            topBg.color = new Color(0.035f, 0.068f, 0.135f, 0.90f);

            var vLayout = topWrap.AddComponent<VerticalLayoutGroup>();
            vLayout.padding = new RectOffset(12, 12, 10, 10);
            vLayout.spacing = 10;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;

            // Row 1: Outer Circular Original Portraits + Inner Team HP Wings + Compact Copper VS Shield!
            var vsRow = CreateRow(topPanel, 142f, 8f);
            _pPortrait = CreateCircularPortrait(vsRow, VisualFactory.Turquoise, 126f);

            var pHpCol = CreateColumn(vsRow, 4f);
            AddFlexibleWidth(pHpCol.gameObject);
            _pHudNameTxt = CreateText(pHpCol, "HIT THE ROAD AMCA", 22, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            _pHudNameTxt.resizeTextForBestFit = true;
            _pHudNameTxt.resizeTextMinSize = 15;
            _pHudNameTxt.resizeTextMaxSize = 22;
            AddLayoutHeight(_pHudNameTxt.gameObject, 28f);

            CreateBroadcastHpBar(pHpCol, 56f, VisualFactory.Turquoise, VisualFactory.PlayerHpGreen, out _pHpFill, out _pHpTrail, out _pHpTxt);

            var pSubRow = CreateRow(pHpCol, 34f, 10f);
            var pSubHl = pSubRow.GetComponent<HorizontalLayoutGroup>();
            pSubHl.childAlignment = TextAnchor.MiddleLeft;
            pSubHl.childForceExpandHeight = false;
            for (int r = 0; r < 2; r++) _pRoundOrbs[r] = CreateRecessedRoundOrb(pSubRow);
            _pStatusTxt = CreateText(pSubRow, "", 19, VisualFactory.Coral, true, true, TextAnchor.MiddleLeft);
            AddFlexibleWidth(_pStatusTxt.gameObject);
            AddLayoutHeight(_pStatusTxt.gameObject, 30f);

            // Compact Burnished Copper VS Shield Medallion
            var vsGo = new GameObject("CopperVsShield");
            var vsRt = vsGo.AddComponent<RectTransform>();
            vsRt.SetParent(vsRow, false);
            AddLayoutWidth(vsGo, 106f);
            AddLayoutHeight(vsGo, 106f);
            var vsImg = vsGo.AddComponent<Image>();
            vsImg.sprite = VisualFactory.LoadUiSprite("icon_vs_copper") ?? VisualFactory.LoadUiSprite("icon_vs") ?? VisualFactory.CircleSprite;
            vsImg.preserveAspect = true;
            var vsTxt = CreateText(vsRt, "VS", 36, VisualFactory.WarmWhite, true, true);
            StretchFull(vsTxt.rectTransform, 4f);

            var eHpCol = CreateColumn(vsRow, 4f);
            AddFlexibleWidth(eHpCol.gameObject);
            _eHudNameTxt = CreateText(eHpCol, "GEBEŞ KAPLUMBAĞA", 22, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleRight);
            _eHudNameTxt.resizeTextForBestFit = true;
            _eHudNameTxt.resizeTextMinSize = 15;
            _eHudNameTxt.resizeTextMaxSize = 22;
            AddLayoutHeight(_eHudNameTxt.gameObject, 28f);

            CreateBroadcastHpBar(eHpCol, 56f, VisualFactory.Coral, VisualFactory.Coral, out _eHpFill, out _eHpTrail, out _eHpTxt);

            var eSubRow = CreateRow(eHpCol, 34f, 10f);
            var eSubHl = eSubRow.GetComponent<HorizontalLayoutGroup>();
            eSubHl.childAlignment = TextAnchor.MiddleRight;
            eSubHl.childForceExpandHeight = false;
            _eStatusTxt = CreateText(eSubRow, "", 19, VisualFactory.AmberBright, true, true, TextAnchor.MiddleRight);
            AddFlexibleWidth(_eStatusTxt.gameObject);
            AddLayoutHeight(_eStatusTxt.gameObject, 30f);
            for (int r = 0; r < 2; r++) _eRoundOrbs[r] = CreateRecessedRoundOrb(eSubRow);

            _ePortrait = CreateCircularPortrait(vsRow, VisualFactory.Coral, 126f);

            // Row 2: Separate Utility Row — ÇIK | RAUND X • SEVİYE Y | DUVAR N | EMOTE
            var metaRow = CreateRow(topPanel, 60f, 10f);
            var exitBtn = CreateChamferButton(metaRow, "ÇIK", VisualFactory.Coral, VisualFactory.WarmWhite, 22, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                _director.QuitToLobby();
                ShowLobby();
            });
            AddLayoutWidth(exitBtn.gameObject, 118f);

            var stageHex = CreateHexBanner(metaRow, "StageBanner", "RAUND 1 • SEVİYE 16", VisualFactory.Copper, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 23, 60f, out _battleStageBorder, out _battleStageFill, out _battleStageTitle);
            AddFlexibleWidth(stageHex.gameObject);

            var slamTag = CreateBorderedChamferPanel(metaRow, "SlamCounter", VisualFactory.Copper, VisualFactory.CopperDark, 4f);
            AddLayoutWidth(slamTag.gameObject, 170f);
            _wallSlamTxt = CreateText(slamTag, "DUVAR 0", 21, VisualFactory.WarmWhite, true, true);
            StretchFull(_wallSlamTxt.rectTransform, 6f);

            var emoteBtn = CreateChamferButton(metaRow, "EMOTE", VisualFactory.TurquoiseDeep, VisualFactory.WarmWhite, 21, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                _emoteTray.SetActive(!_emoteTray.activeSelf);
            });
            AddLayoutWidth(emoteBtn.gameObject, 146f);

            // Compact Boss Crown Ribbon (only on Boss Stages 5, 10, 15...)
            var bossPanel = CreateBorderedChamferPanel(rt, "BossCrownBanner", VisualFactory.CopperBright, new Color(0.28f, 0.05f, 0.09f, 0.96f), 4f);
            bossPanel.anchorMin = new Vector2(0.11f, 1f);
            bossPanel.anchorMax = new Vector2(0.89f, 1f);
            bossPanel.pivot = new Vector2(0.5f, 1f);
            bossPanel.anchoredPosition = new Vector2(0f, -256f);
            bossPanel.sizeDelta = new Vector2(0f, 48f);
            var bhl = bossPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            bhl.padding = new RectOffset(14, 14, 5, 5);
            bhl.spacing = 10;
            bhl.childAlignment = TextAnchor.MiddleCenter;
            bhl.childForceExpandWidth = false;
            bhl.childForceExpandHeight = true;

            var crownGo = new GameObject("BossCrownIcon");
            crownGo.AddComponent<RectTransform>().SetParent(bossPanel, false);
            AddLayoutWidth(crownGo, 36f);
            AddLayoutHeight(crownGo, 36f);
            var crownImg = crownGo.AddComponent<Image>();
            crownImg.sprite = VisualFactory.LoadUiSprite("icon_crown") ?? VisualFactory.CircleSprite;
            crownImg.preserveAspect = true;

            var bossBarWrap = CreateColumn(bossPanel, 0f);
            AddFlexibleWidth(bossBarWrap.gameObject);
            CreateSimpleBar(bossBarWrap, 34f, VisualFactory.Coral, out _bossHpFill, out _bossHpTxt, 20);
            _bossBarObj = bossPanel.gameObject;
            _bossBarObj.SetActive(false);

            // Emote Tray
            var emotePanel = CreateBorderedChamferPanel(rt, "EmoteTray", VisualFactory.Turquoise, VisualFactory.NavyDeep, 4f);
            emotePanel.anchorMin = new Vector2(0.04f, 1f);
            emotePanel.anchorMax = new Vector2(0.96f, 1f);
            emotePanel.pivot = new Vector2(0.5f, 1f);
            emotePanel.anchoredPosition = new Vector2(0f, -312f);
            emotePanel.sizeDelta = new Vector2(0f, 76f);
            var emLayout = emotePanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            emLayout.padding = new RectOffset(10, 10, 10, 10);
            emLayout.spacing = 10;
            emLayout.childForceExpandWidth = true;
            emLayout.childForceExpandHeight = true;
            foreach (string em in new[] { "TAHTA!!", "OĞLUM BAK GİT!", "HIT THE ROAD!", "ÇAYLARRR!!" })
            {
                string copy = em;
                CreateChamferButton(emotePanel, copy, VisualFactory.NavyElevated, VisualFactory.WarmWhite, 18, null, () =>
                {
                    _director.TriggerPlayerEmote(copy);
                    _emoteTray.SetActive(false);
                });
            }
            _emoteTray = emotePanel.gameObject;
            _emoteTray.SetActive(false);

            // Pre-Battle Countdown Number
            _countdownTxt = CreateText(rt, "", 156, VisualFactory.WarmWhite, true, true);
            var cdRt = _countdownTxt.rectTransform;
            cdRt.anchorMin = new Vector2(0.2f, 0.44f);
            cdRt.anchorMax = new Vector2(0.8f, 0.62f);
            cdRt.offsetMin = Vector2.zero;
            cdRt.offsetMax = Vector2.zero;
            _countdownTxt.gameObject.SetActive(false);

            // Pointed Hexagonal Broadcast Banner Ribbon (DÖVÜŞ! / RAUND 1 SENİN / RAUND 1 RAKİBİN — Refs 03 & 08!)
            _centerBannerRt = CreateHexBanner(rt, "BroadcastCenterBanner", "DÖVÜŞ!", VisualFactory.CopperBright, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 54, 112f, out _centerBannerBorder, out _centerBannerFill, out _centerBannerTxt);
            _centerBannerRt.anchorMin = new Vector2(0.5f, 0.50f);
            _centerBannerRt.anchorMax = new Vector2(0.5f, 0.50f);
            _centerBannerRt.pivot = new Vector2(0.5f, 0.5f);
            _centerBannerRt.anchoredPosition = Vector2.zero;
            _centerBannerRt.sizeDelta = new Vector2(460f, 108f);
            _centerBannerRt.gameObject.SetActive(false);

            // Cinematic Ultimate Cut-In Banner
            var cutPanel = CreateBorderedChamferPanel(rt, "CutInBanner", VisualFactory.AmberPrimary, VisualFactory.NavyDeep, 6f);
            cutPanel.anchorMin = new Vector2(0f, 0.50f);
            cutPanel.anchorMax = new Vector2(1f, 0.50f);
            cutPanel.pivot = new Vector2(0.5f, 0.5f);
            cutPanel.anchoredPosition = Vector2.zero;
            cutPanel.sizeDelta = new Vector2(20f, 194f);
            cutPanel.localRotation = Quaternion.Euler(0f, 0f, -2.5f);
            var cutLayout = cutPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            cutLayout.padding = new RectOffset(48, 48, 16, 16);
            cutLayout.spacing = 22;
            cutLayout.childAlignment = TextAnchor.MiddleCenter;
            _cutInPortrait = CreateCircularPortrait(cutPanel, VisualFactory.AmberBright, 148f);
            var cutTxtCol = CreateColumn(cutPanel, 6f);
            AddFlexibleWidth(cutTxtCol.gameObject);
            _cutInKicker = CreateText(cutTxtCol, "HIT THE ROAD AMCA ULTİ!", 24, VisualFactory.WarmMuted, true, true, TextAnchor.MiddleLeft);
            AddLayoutHeight(_cutInKicker.gameObject, 34f);
            _cutInTitle = CreateText(cutTxtCol, "HIT THE ROAD, DUDE!", 44, VisualFactory.AmberBright, true, true, TextAnchor.MiddleLeft);
            AddLayoutHeight(_cutInTitle.gameObject, 68f);
            _cutInBanner = cutPanel.gameObject;
            _cutInBanner.SetActive(false);

            // Classic Mortal Kombat TOASTY!! Corner Slide-In
            var toastPanel = CreateBorderedChamferPanel(rt, "ToastyPopup", VisualFactory.CopperBright, VisualFactory.NavyDeep, 5f);
            toastPanel.anchorMin = new Vector2(1f, 0f);
            toastPanel.anchorMax = new Vector2(1f, 0f);
            toastPanel.pivot = new Vector2(1f, 0f);
            toastPanel.anchoredPosition = new Vector2(320f, 430f);
            toastPanel.sizeDelta = new Vector2(264f, 220f);
            toastPanel.localRotation = Quaternion.Euler(0f, 0f, 10f);
            var tvl = toastPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            tvl.padding = new RectOffset(14, 14, 10, 10);
            tvl.spacing = 4;
            tvl.childAlignment = TextAnchor.MiddleCenter;
            var tImgGo = new GameObject("ToastyArt");
            tImgGo.AddComponent<RectTransform>().SetParent(toastPanel, false);
            AddLayoutHeight(tImgGo, 138f);
            _toastyImg = tImgGo.AddComponent<Image>();
            _toastyImg.preserveAspect = true;
            var tLbl = CreateText(toastPanel, "TOASTY!!", 30, VisualFactory.AmberBright, true, true);
            AddLayoutHeight(tLbl.gameObject, 40f);
            _toastyPopup = toastPanel;
            _toastyPopup.gameObject.SetActive(false);

            // Mortal Kombat Fullscreen Fatality Blackout Cinema Letterbox Overlay
            var cinGo = new GameObject("FatalityCinemaBars");
            var cinRt = cinGo.AddComponent<RectTransform>();
            cinRt.SetParent(rt, false);
            StretchFull(cinRt);

            var darkVigGo = new GameObject("FatalityBlackoutTint");
            var darkVigRt = darkVigGo.AddComponent<RectTransform>();
            darkVigRt.SetParent(cinRt, false);
            StretchFull(darkVigRt);
            var darkVigImg = darkVigGo.AddComponent<Image>();
            darkVigImg.color = new Color(0.03f, 0.00f, 0.02f, 0.34f);
            darkVigImg.raycastTarget = false;

            var topBar = CreateSolidPanel(cinRt, "TopLetterbox", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 174f), new Color(0.02f, 0.01f, 0.03f, 0.98f));
            var topLine = CreateSolidPanel(topBar, "GlowTop", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 6f), VisualFactory.Coral);
            _fatalityTopGlow = topLine.GetComponent<Image>();
            var topSub = CreateText(topBar, "★  MORTAL MEME FATALITY  ★", 32, VisualFactory.AmberBright, true, true);
            StretchFull(topSub.rectTransform, 12f);

            var botBar = CreateSolidPanel(cinRt, "BotLetterbox", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 174f), new Color(0.02f, 0.01f, 0.03f, 0.98f));
            var botLine = CreateSolidPanel(botBar, "GlowBot", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 6f), VisualFactory.Coral);
            _fatalityBotGlow = botLine.GetComponent<Image>();
            _fatalityTitleTxt = CreateText(botBar, "FATALITY!", 48, VisualFactory.Coral, true, true);
            StretchFull(_fatalityTitleTxt.rectTransform, 12f);
            _fatalityCinemaObj = cinGo;
            _fatalityCinemaObj.SetActive(false);

            // --- BOTTOM BROADCAST 2-BUTTON ACTION DOCK (Refs 04..10) ---
            var dockWrap = CreateBorderedChamferPanel(rt, "TwoSkillDock", new Color(0.24f, 0.38f, 0.58f, 0.92f), VisualFactory.NavyDeep, 4f);
            dockWrap.anchorMin = new Vector2(0f, 0f);
            dockWrap.anchorMax = new Vector2(1f, 0f);
            dockWrap.pivot = new Vector2(0.5f, 0f);
            dockWrap.anchoredPosition = new Vector2(0f, 14f);
            dockWrap.sizeDelta = new Vector2(-22f, 388f);
            _bottomSkillDockObj = dockWrap.gameObject;

            var dockV = dockWrap.gameObject.AddComponent<VerticalLayoutGroup>();
            dockV.padding = new RectOffset(22, 22, 14, 18);
            dockV.spacing = 12;
            dockV.childAlignment = TextAnchor.MiddleCenter;
            dockV.childForceExpandWidth = true;
            dockV.childForceExpandHeight = false;

            // Top Centered Status Tab with BOTH Icon + Short Text (✓ MENZİLDE / ✕ MENZİL DIŞI / UZAKÇI NİŞAN)
            var statusRow = CreateRow(dockWrap, 52f, 0f);
            var statusPill = CreateBorderedChamferPanel(statusRow, "RangeStatusTab", VisualFactory.Turquoise, VisualFactory.NavyRecessed, 4f);
            _tapHintBorder = statusPill.GetComponent<Image>();
            AddLayoutWidth(statusPill.gameObject, 470f);
            var shl = statusPill.gameObject.AddComponent<HorizontalLayoutGroup>();
            shl.padding = new RectOffset(20, 20, 6, 6);
            shl.spacing = 12;
            shl.childAlignment = TextAnchor.MiddleCenter;
            shl.childForceExpandWidth = false;
            shl.childForceExpandHeight = false;

            var stIcGo = new GameObject("StatusIcon");
            stIcGo.AddComponent<RectTransform>().SetParent(statusPill, false);
            AddLayoutWidth(stIcGo, 34f);
            AddLayoutHeight(stIcGo, 34f);
            _tapHintIcon = stIcGo.AddComponent<Image>();
            _tapHintIcon.sprite = VisualFactory.LoadUiSprite("icon_check_cyan") ?? VisualFactory.CircleSprite;
            _tapHintIcon.preserveAspect = true;

            _tapHintTxt = CreateText(statusPill, "MENZİLDE", 25, VisualFactory.Turquoise, true, true);
            _tapHintTxt.resizeTextForBestFit = true;
            _tapHintTxt.resizeTextMinSize = 18;
            _tapHintTxt.resizeTextMaxSize = 25;
            AddLayoutHeight(_tapHintTxt.gameObject, 38f);

            // Two Large Tactile Skill Cards with Radial 360° Cooldown Rings!
            var iconRow = CreateRow(dockWrap, 294f, 64f);
            iconRow.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;

            _s1Btn = BuildBroadcastSkillButton(iconRow, "1", "EL İTİŞİ", false,
                out _s1Frame, out _s1Icon, out _s1NameTxt, out _s1CdGroup, out _s1CdRing, out _s1CdTxt,
                out _s1StatePillObj, out _s1StatePillBg, out _s1StatePillTxt, out _, out _,
                () => _director.TriggerPlayerSkill(1));

            _s2Btn = BuildBroadcastSkillButton(iconRow, "2", "HIT THE ROAD!", true,
                out _s2Frame, out _s2Icon, out _s2NameTxt, out _s2CdGroup, out _s2CdRing, out _s2CdTxt,
                out _s2ReadyPillObj, out _s2ReadyPillBg, out _s2ReadyPillTxt, out _s2SunburstRt, out _s2SunburstImg,
                () => _director.TriggerPlayerSkill(2));
        }

        private Button BuildBroadcastSkillButton(
            RectTransform parent,
            string keyNum,
            string fallbackLabel,
            bool isUltimate,
            out Image frameImg,
            out Image iconImg,
            out Text nameTxt,
            out GameObject cdGroupObj,
            out Image cdRingImg,
            out Text cdTxt,
            out GameObject pillObj,
            out Image pillBg,
            out Text pillTxt,
            out RectTransform sunburstRt,
            out Image sunburstImg,
            UnityEngine.Events.UnityAction onClick)
        {
            sunburstRt = null;
            sunburstImg = null;
            Color accent = isUltimate ? VisualFactory.AmberPrimary : VisualFactory.Turquoise;

            var col = CreateColumn(parent, 8f);
            col.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            AddLayoutWidth(col.gameObject, 370f);

            var tileWrap = new GameObject("SkillTileWrap");
            var wrapRt = tileWrap.AddComponent<RectTransform>();
            wrapRt.SetParent(col, false);
            AddLayoutWidth(tileWrap, 256f);
            AddLayoutHeight(tileWrap, 228f);

            // Glowing Amber Outer Aura behind [2] when ULTİ HAZIR (Ref 09)!
            if (isUltimate)
            {
                var sbGo = new GameObject("UltReadyHalo");
                sunburstRt = sbGo.AddComponent<RectTransform>();
                sunburstRt.SetParent(wrapRt, false);
                sunburstRt.anchorMin = new Vector2(0.5f, 0.5f);
                sunburstRt.anchorMax = new Vector2(0.5f, 0.5f);
                sunburstRt.sizeDelta = new Vector2(328f, 310f);
                sunburstImg = sbGo.AddComponent<Image>();
                sunburstImg.sprite = VisualFactory.LoadUiSprite("ui_sunburst") ?? VisualFactory.CircleSprite;
                sunburstImg.color = new Color(1f, 0.76f, 0.14f, 0.78f);
                sunburstImg.raycastTarget = false;
                sbGo.SetActive(false);
            }

            var tileGo = new GameObject("SkillTile");
            var tileRt = tileGo.AddComponent<RectTransform>();
            tileRt.SetParent(wrapRt, false);
            StretchFull(tileRt, 4f);

            frameImg = tileGo.AddComponent<Image>();
            frameImg.sprite = VisualFactory.HeroCardFrameSprite;
            frameImg.type = Image.Type.Sliced;
            frameImg.color = accent;

            var btn = tileGo.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            var btnCols = btn.colors;
            btnCols.disabledColor = Color.white; // We darken the icon cleanly ourselves for exact Broadcast legibility!
            btn.colors = btnCols;

            // Dark inner backing + crisp full skill icon
            var innerBg = CreateSolidPanel(tileRt, "IconBack", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, VisualFactory.NavyRecessed);
            StretchFull(innerBg, 10f);

            var iconGo = new GameObject("SkillIcon");
            var iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.SetParent(innerBg, false);
            StretchFull(iconRt, 2f);
            iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            // Radial 360° Cooldown Progress Ring + Live Remaining Seconds Badge (Refs 04..10!)
            cdGroupObj = new GameObject("RadialCooldownBadge");
            var cdRt = cdGroupObj.AddComponent<RectTransform>();
            cdRt.SetParent(tileRt, false);
            cdRt.anchorMin = new Vector2(0.5f, 0.5f);
            cdRt.anchorMax = new Vector2(0.5f, 0.5f);
            cdRt.pivot = new Vector2(0.5f, 0.5f);
            cdRt.anchoredPosition = new Vector2(24f, -24f);
            cdRt.sizeDelta = new Vector2(130f, 130f);

            var cdDisc = cdGroupObj.AddComponent<Image>();
            cdDisc.sprite = VisualFactory.CircleSprite;
            cdDisc.color = new Color(0.03f, 0.06f, 0.12f, 0.90f);
            cdDisc.raycastTarget = false;

            var cdTrackGo = new GameObject("RingTrack");
            var cdTrackRt = cdTrackGo.AddComponent<RectTransform>();
            cdTrackRt.SetParent(cdRt, false);
            StretchFull(cdTrackRt, 4f);
            var cdTrackImg = cdTrackGo.AddComponent<Image>();
            cdTrackImg.sprite = VisualFactory.LoadUiSprite("icon_ring_progress") ?? VisualFactory.CircleSprite;
            cdTrackImg.color = new Color(0.24f, 0.30f, 0.42f, 0.55f);
            cdTrackImg.raycastTarget = false;

            var cdRingGo = new GameObject("RingFill");
            var cdRingRt = cdRingGo.AddComponent<RectTransform>();
            cdRingRt.SetParent(cdRt, false);
            StretchFull(cdRingRt, 4f);
            cdRingImg = cdRingGo.AddComponent<Image>();
            cdRingImg.sprite = VisualFactory.LoadUiSprite("icon_ring_progress") ?? VisualFactory.CircleSprite;
            cdRingImg.type = Image.Type.Filled;
            cdRingImg.fillMethod = Image.FillMethod.Radial360;
            cdRingImg.fillOrigin = (int)Image.Origin360.Top;
            cdRingImg.fillClockwise = true;
            cdRingImg.color = isUltimate ? VisualFactory.AmberBright : VisualFactory.Turquoise;
            cdRingImg.raycastTarget = false;

            cdTxt = CreateText(cdRt, "1,9 sn", 28, VisualFactory.WarmWhite, true, true);
            cdTxt.resizeTextForBestFit = true;
            cdTxt.resizeTextMinSize = 18;
            cdTxt.resizeTextMaxSize = 28;
            StretchFull(cdTxt.rectTransform, 14f);
            cdGroupObj.SetActive(false);

            // Circular Keycap Badge ("1" Turquoise / "2" Amber) overlapping top-left corner (Refs 04..10!)
            var keyGo = new GameObject("CircularKeycap");
            var keyRt = keyGo.AddComponent<RectTransform>();
            keyRt.SetParent(tileRt, false);
            keyRt.anchorMin = new Vector2(0f, 1f);
            keyRt.anchorMax = new Vector2(0f, 1f);
            keyRt.pivot = new Vector2(0.5f, 0.5f);
            keyRt.anchoredPosition = new Vector2(18f, -18f);
            keyRt.sizeDelta = new Vector2(64f, 64f);
            var keyDisc = keyGo.AddComponent<Image>();
            keyDisc.sprite = VisualFactory.CircleSprite;
            keyDisc.color = accent;
            keyDisc.raycastTarget = false;
            var keyRingGo = new GameObject("KeyRing");
            var keyRingRt = keyRingGo.AddComponent<RectTransform>();
            keyRingRt.SetParent(keyRt, false);
            StretchFull(keyRingRt, -2f);
            var keyRing = keyRingGo.AddComponent<Image>();
            keyRing.sprite = VisualFactory.CircleRingSprite;
            keyRing.color = VisualFactory.WarmWhite;
            keyRing.raycastTarget = false;
            var keyTxt = CreateText(keyRt, keyNum, 30, VisualFactory.WarmWhite, true, true);
            StretchFull(keyTxt.rectTransform);

            // Bottom State Ribbon Pill ("ULTİ HAZIR" centered at bottom on [2], "MENZİL DIŞI"/"KİLİTLİ" on [1])
            var pillRt = CreateHexBanner(tileRt, "TileStatePill", isUltimate ? "ULTİ HAZIR" : "HAZIR",
                isUltimate ? VisualFactory.AmberBright : VisualFactory.Turquoise,
                isUltimate ? VisualFactory.CopperDark : VisualFactory.NavyDeep,
                VisualFactory.WarmWhite, 20, 44f, out pillBg, out _, out pillTxt);
            pillRt.anchorMin = new Vector2(0.5f, 0f);
            pillRt.anchorMax = new Vector2(0.5f, 0f);
            pillRt.pivot = new Vector2(0.5f, 0f);
            pillRt.anchoredPosition = new Vector2(0f, -6f);
            pillRt.sizeDelta = new Vector2(196f, 44f);
            pillObj = pillRt.gameObject;
            pillObj.SetActive(false);

            // Pointed Chamfered Bottom Skill Nameplate Ribbon (EL İTİŞİ / HIT THE ROAD!)
            var nmRt = CreateHexBanner(col, "SkillNameRibbon", fallbackLabel,
                new Color(0.28f, 0.44f, 0.66f, 0.96f), VisualFactory.NavyRecessed, VisualFactory.WarmWhite, 23, 52f, out _, out _, out nameTxt);
            AddLayoutWidth(nmRt.gameObject, 344f);
            return btn;
        }

        // =====================================================================
        // 2. CHAMPIONSHIP BROADCAST LOBBY UI (Ref 01)
        // =====================================================================
        private void BuildLobbyLayer()
        {
            _lobbyLayer = new GameObject("LobbyLayer");
            var rt = _lobbyLayer.AddComponent<RectTransform>();
            rt.SetParent(_root, false);
            StretchFull(rt);

            // Top Resource Strip: Gold + Gem + Trophy Equal Chamfered Pills + Separate Settings Gear!
            var topRow = new GameObject("TopCurrencyRow");
            var topRt = topRow.AddComponent<RectTransform>();
            topRt.SetParent(rt, false);
            topRt.anchorMin = new Vector2(0f, 1f);
            topRt.anchorMax = new Vector2(1f, 1f);
            topRt.pivot = new Vector2(0.5f, 1f);
            topRt.anchoredPosition = new Vector2(0f, -14f);
            topRt.sizeDelta = new Vector2(-24f, 94f);

            var topLayout = topRow.AddComponent<HorizontalLayoutGroup>();
            topLayout.spacing = 12;
            topLayout.childAlignment = TextAnchor.MiddleCenter;
            topLayout.childForceExpandWidth = true;
            topLayout.childForceExpandHeight = true;

            _coinsTxt = CreateBroadcastResourcePill(topRt, "icon_coin", "8.640", VisualFactory.Copper, new Color(0.24f, 0.16f, 0.04f, 0.96f));
            _gemsTxt = CreateBroadcastResourcePill(topRt, "icon_gem", "210", VisualFactory.Violet, new Color(0.20f, 0.08f, 0.28f, 0.96f));
            _trophiesTxt = CreateBroadcastResourcePill(topRt, "icon_trophy", "510", VisualFactory.CopperBright, new Color(0.22f, 0.14f, 0.05f, 0.96f));

            var gearBtn = CreateChamferIconButton(topRt, "icon_gear", VisualFactory.BorderCool, VisualFactory.NavyElevated, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenSettingsModal();
            });
            AddLayoutWidth(gearBtn.gameObject, 102f);

            // Arena Trophy Progress Card (Arena Title + Turquoise Progress Bar + Next Milestone)
            var arenaCard = CreateBorderedChamferPanel(rt, "ArenaProgressCard", new Color(0.28f, 0.44f, 0.66f, 0.95f), VisualFactory.NavyDeep, 4f);
            arenaCard.anchorMin = new Vector2(0f, 1f);
            arenaCard.anchorMax = new Vector2(1f, 1f);
            arenaCard.pivot = new Vector2(0.5f, 1f);
            arenaCard.anchoredPosition = new Vector2(0f, -120f);
            arenaCard.sizeDelta = new Vector2(-24f, 114f);
            var arenaClick = arenaCard.gameObject.AddComponent<Button>();
            arenaClick.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenArenaModal();
            });

            var ahl = arenaCard.gameObject.AddComponent<HorizontalLayoutGroup>();
            ahl.padding = new RectOffset(16, 18, 12, 12);
            ahl.spacing = 16;
            ahl.childAlignment = TextAnchor.MiddleCenter;
            ahl.childForceExpandWidth = false;
            ahl.childForceExpandHeight = true;

            var trophyCrest = CreateBorderedChamferPanel(arenaCard, "ArenaTrophyBadge", VisualFactory.Copper, VisualFactory.NavyElevated, 3f);
            AddLayoutWidth(trophyCrest.gameObject, 86f);
            var tIcGo = new GameObject("CrestIcon");
            var tIcRt = tIcGo.AddComponent<RectTransform>();
            tIcRt.SetParent(trophyCrest, false);
            StretchFull(tIcRt, 12f);
            var tIcImg = tIcGo.AddComponent<Image>();
            tIcImg.sprite = VisualFactory.LoadUiSprite("icon_trophy") ?? VisualFactory.CircleSprite;
            tIcImg.preserveAspect = true;
            tIcImg.raycastTarget = false;

            var aCol = CreateColumn(arenaCard, 8f);
            AddFlexibleWidth(aCol.gameObject);
            _arenaPillTitle = CreateText(aCol, "ARENA 2 • BOKS VE GÜREŞ RİNGİ", 28, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            _arenaPillTitle.resizeTextForBestFit = true;
            _arenaPillTitle.resizeTextMinSize = 20;
            _arenaPillTitle.resizeTextMaxSize = 28;
            AddLayoutHeight(_arenaPillTitle.gameObject, 38f);

            CreateSimpleBar(aCol, 38f, VisualFactory.Turquoise, out _arenaTrophyFill, out _arenaTrophyProgTxt, 21);

            // Interactive Click-To-Talk Hero Hitbox over Live Ring Character
            var heroTapGo = new GameObject("HeroTapHitbox");
            var heroTapRt = heroTapGo.AddComponent<RectTransform>();
            heroTapRt.SetParent(rt, false);
            heroTapRt.anchorMin = new Vector2(0.24f, 0.42f);
            heroTapRt.anchorMax = new Vector2(0.76f, 0.72f);
            heroTapRt.offsetMin = Vector2.zero;
            heroTapRt.offsetMax = Vector2.zero;
            var heroTapImg = heroTapGo.AddComponent<Image>();
            heroTapImg.color = new Color(1f, 1f, 1f, 0f);
            heroTapGo.AddComponent<Button>().onClick.AddListener(() => _director.TriggerLobbyHeroTap());

            // Hero Selector Bar (< | Rarity + Class | Name | Copper SV. X | >)
            var heroBar = new GameObject("HeroSelectorBar");
            var heroBarRt = heroBar.AddComponent<RectTransform>();
            heroBarRt.SetParent(rt, false);
            heroBarRt.anchorMin = new Vector2(0f, 0f);
            heroBarRt.anchorMax = new Vector2(1f, 0f);
            heroBarRt.pivot = new Vector2(0.5f, 0f);
            heroBarRt.anchoredPosition = new Vector2(0f, 650f);
            heroBarRt.sizeDelta = new Vector2(-24f, 112f);

            var hbLayout = heroBar.AddComponent<HorizontalLayoutGroup>();
            hbLayout.spacing = 12;
            hbLayout.childAlignment = TextAnchor.MiddleCenter;
            hbLayout.childForceExpandWidth = false;
            hbLayout.childForceExpandHeight = true;

            var leftBtn = CreateChamferIconButton(heroBarRt, "icon_arrow_l", VisualFactory.BorderCool, VisualFactory.NavyElevated, () => SwitchActiveFighter(-1));
            AddLayoutWidth(leftBtn.gameObject, 84f);

            var plate = CreateBorderedChamferPanel(heroBarRt, "HeroPlate", new Color(0.28f, 0.44f, 0.66f, 0.95f), VisualFactory.NavyDeep, 4f);
            AddFlexibleWidth(plate.gameObject);
            var plLayout = plate.gameObject.AddComponent<HorizontalLayoutGroup>();
            plLayout.padding = new RectOffset(14, 14, 10, 10);
            plLayout.spacing = 12;
            plLayout.childAlignment = TextAnchor.MiddleCenter;

            var badgeStack = CreateColumn(plate, 6f);
            AddLayoutWidth(badgeStack.gameObject, 178f);
            var rarPill = CreateChamferPill(badgeStack, "RarityPill", VisualFactory.Violet, out _heroRarityBg, out _heroRarityTxt, "DESTANSI", 18, 40f);
            var rolePill = CreateChamferPill(badgeStack, "RolePill", VisualFactory.Turquoise, out _heroRoleBg, out _heroRoleTxt, "UZAKÇI", 18, 38f);

            _heroNameTxt = CreateText(plate, "GEBEŞ KAPLUMBAĞA", 30, VisualFactory.WarmWhite, true, true);
            _heroNameTxt.resizeTextForBestFit = true;
            _heroNameTxt.resizeTextMinSize = 20;
            _heroNameTxt.resizeTextMaxSize = 30;
            AddFlexibleWidth(_heroNameTxt.gameObject);

            var lvlBox = CreateBorderedChamferPanel(plate, "HeroLevelBox", VisualFactory.CopperBright, VisualFactory.NavyRecessed, 4f);
            AddLayoutWidth(lvlBox.gameObject, 124f);
            AddLayoutHeight(lvlBox.gameObject, 78f);
            _heroLevelTxt = CreateText(lvlBox, "SV. 2", 28, VisualFactory.WarmWhite, true, true);
            StretchFull(_heroLevelTxt.rectTransform);

            var rightBtn = CreateChamferIconButton(heroBarRt, "icon_arrow_r", VisualFactory.BorderCool, VisualFactory.NavyElevated, () => SwitchActiveFighter(1));
            AddLayoutWidth(rightBtn.gameObject, 84f);

            // Bottom Dock Container (Chest Slots + Single Amber SAVAŞA GİR! + Unified 4-Tab Nav)
            var bottomFrame = CreateBorderedChamferPanel(rt, "LobbyBottomDock", new Color(0.22f, 0.34f, 0.54f, 0.94f), VisualFactory.NavyDeep, 4f);
            bottomFrame.anchorMin = new Vector2(0f, 0f);
            bottomFrame.anchorMax = new Vector2(1f, 0f);
            bottomFrame.pivot = new Vector2(0.5f, 0f);
            bottomFrame.anchoredPosition = new Vector2(0f, 10f);
            bottomFrame.sizeDelta = new Vector2(-20f, 628f);

            var bLayout = bottomFrame.gameObject.AddComponent<VerticalLayoutGroup>();
            bLayout.padding = new RectOffset(18, 18, 16, 14);
            bLayout.spacing = 14;
            bLayout.childForceExpandWidth = true;
            bLayout.childForceExpandHeight = false;

            // Row 1: 4 Chest Slots (Glowing Amber Ready Slot vs Clean Dashed Empty Slots)
            var chestRow = CreateRow(bottomFrame, 224f, 12f);
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var slotGo = new GameObject($"ChestSlot_{i}");
                var slotRt = slotGo.AddComponent<RectTransform>();
                slotRt.SetParent(chestRow, false);
                AddFlexibleWidth(slotGo);

                var slotBg = slotGo.AddComponent<Image>();
                slotBg.sprite = VisualFactory.LoadUiSprite("icon_dashed_slot") ?? VisualFactory.RecessedSlotSprite;
                slotBg.type = Image.Type.Simple;
                slotBg.color = Color.white;

                var btn = slotGo.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    if (!_save.Data.crateSlots[idx].hasCrate) return;
                    AudioManager.Instance?.PlayUiClick();
                    OpenCrateModal(_save.Data.crateSlots[idx].crateType, idx);
                });

                var vl = slotGo.AddComponent<VerticalLayoutGroup>();
                vl.padding = new RectOffset(10, 10, 10, 10);
                vl.spacing = 4;
                vl.childAlignment = TextAnchor.MiddleCenter;
                vl.childForceExpandWidth = true;
                vl.childForceExpandHeight = false;

                var subLbl = CreateText(slotRt, "TAHTA", 18, VisualFactory.WarmMuted, true, true);
                AddLayoutHeight(subLbl.gameObject, 24f);

                var iconGo = new GameObject("ChestIcon");
                iconGo.AddComponent<RectTransform>().SetParent(slotRt, false);
                AddLayoutHeight(iconGo, 114f);
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;

                var pillRt = CreateChamferPanelDirect(slotRt, "ActionPill", VisualFactory.PlayerHpGreen);
                AddLayoutHeight(pillRt.gameObject, 46f);
                var pillBg = pillRt.GetComponent<Image>();
                var lbl = CreateText(pillRt, "AÇ", 23, VisualFactory.WarmWhite, true, true);
                StretchFull(lbl.rectTransform);

                _crateSlotBtns[i] = btn;
                _crateSlotBgs[i] = slotBg;
                _crateSlotSubLabels[i] = subLbl;
                _crateSlotIcons[i] = iconImg;
                _crateSlotPillBgs[i] = pillBg;
                _crateSlotLabels[i] = lbl;
            }

            // Row 2: SINGLE POWERFUL AMBER PRIMARY CTA ("SEVİYE X — SAVAŞA GİR!")
            var playWrap = CreateRow(bottomFrame, 154f, 0f);
            var playGo = new GameObject("AmberPrimaryBattleCTA");
            var playRt = playGo.AddComponent<RectTransform>();
            playRt.SetParent(playWrap, false);
            AddFlexibleWidth(playGo);
            _playBtnBg = playGo.AddComponent<Image>();
            _playBtnBg.sprite = VisualFactory.ChamferButtonSprite;
            _playBtnBg.type = Image.Type.Sliced;
            _playBtnBg.color = VisualFactory.AmberPrimary;

            _playBtn = playGo.AddComponent<Button>();
            _playBtn.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenPreBattleSlotMachine();
            });
            var phl = playGo.AddComponent<HorizontalLayoutGroup>();
            phl.padding = new RectOffset(28, 28, 10, 16);
            phl.spacing = 20;
            phl.childAlignment = TextAnchor.MiddleCenter;
            phl.childForceExpandWidth = false;
            phl.childForceExpandHeight = false;

            var pIcGo = new GameObject("PlayIcon");
            pIcGo.AddComponent<RectTransform>().SetParent(playRt, false);
            AddLayoutWidth(pIcGo, 88f);
            AddLayoutHeight(pIcGo, 88f);
            _playBtnIcon = pIcGo.AddComponent<Image>();
            _playBtnIcon.sprite = VisualFactory.LoadUiSprite("icon_fists") ?? VisualFactory.CircleSprite;
            _playBtnIcon.preserveAspect = true;
            _playBtnIcon.raycastTarget = false;

            var pTxtCol = CreateColumn(playRt, 4f);
            AddFlexibleWidth(pTxtCol.gameObject);
            _playBtnKicker = CreateText(pTxtCol, "ARENA 2 • KUPA & SANDIK KAZAN", 21, new Color(1f, 0.96f, 0.78f), true, true, TextAnchor.MiddleLeft);
            AddLayoutHeight(_playBtnKicker.gameObject, 28f);
            _playBtnTxt = CreateText(pTxtCol, "SEVİYE 16 — SAVAŞA GİR!", 42, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            _playBtnTxt.resizeTextForBestFit = true;
            _playBtnTxt.resizeTextMinSize = 28;
            _playBtnTxt.resizeTextMaxSize = 42;
            AddLayoutHeight(_playBtnTxt.gameObject, 62f);

            // Row 3: Unified 4-Tab Championship Nav Bar (KARTLAR • MAĞAZA • ARENALAR • AYARLAR)
            var navRow = CreateRow(bottomFrame, 158f, 12f);
            var cardsTab = CreateBroadcastNavTab(navRow, "KARTLAR", "icon_cards", VisualFactory.Turquoise, VisualFactory.NavyElevated, true, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                _inspectedFighterId = _save.Data.selectedFighterId;
                OpenCardsModal();
            }, out _cardsBadgeObj, out _cardsBadgeTxt);
            AddFlexibleWidth(cardsTab.gameObject);

            var shopTab = CreateBroadcastNavTab(navRow, "MAĞAZA", "chest_epic", VisualFactory.Violet, new Color(0.16f, 0.11f, 0.30f, 0.98f), false, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenCrateModal(null, -1);
            }, out _, out _);
            AddFlexibleWidth(shopTab.gameObject);

            var arenaTab = CreateBroadcastNavTab(navRow, "ARENALAR", "icon_trophy", VisualFactory.CopperBright, new Color(0.22f, 0.16f, 0.08f, 0.98f), false, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenArenaModal();
            }, out _, out _);
            AddFlexibleWidth(arenaTab.gameObject);

            var settingsTab = CreateBroadcastNavTab(navRow, "AYARLAR", "icon_gear", VisualFactory.BorderCool, VisualFactory.NavyPanel, false, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenSettingsModal();
            }, out _, out _);
            AddFlexibleWidth(settingsTab.gameObject);
        }

        private void SwitchActiveFighter(int delta)
        {
            AudioManager.Instance?.PlayUiClick();
            int len = GameCatalog.Fighters.Length;
            int idx = 0;
            for (int i = 0; i < len; i++)
                if (GameCatalog.Fighters[i].id == _save.Data.selectedFighterId) { idx = i; break; }
            int next = (idx + delta + len) % len;
            _save.Data.selectedFighterId = GameCatalog.Fighters[next].id;
            _save.Save();
            _director.EnterLobbyShowcase();
            RefreshLobbyUi();
        }

        // =====================================================================
        // 3. BOXING POSTER FIGHTER SELECTION (Ref 02 — NO HP bar / NO match timer!)
        // =====================================================================
        private void OpenPreBattleSlotMachine()
        {
            ClearModal(false);

            // Top Pointed Copper Hexagonal Banner: SAVAŞÇI SEÇİMİ
            CreateHexBanner(_modalCard, "SelectHeader", "SAVAŞÇI SEÇİMİ", VisualFactory.CopperBright, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 40, 102f, out _, out _, out _);

            // Boxing Fight Poster Hero Stage (Adjacent Dimmed Side Cards + Glowing Amber Center Original Portrait!)
            var posterRow = CreateRow(_modalCard, 444f, 16f);

            var leftPreview = CreateBorderedChamferPanel(posterRow, "LeftPreview", new Color(0.26f, 0.36f, 0.52f, 0.70f), VisualFactory.NavyRecessed, 4f);
            AddLayoutWidth(leftPreview.gameObject, 152f);
            var lpImg = CreateAspectImage(leftPreview, "LeftArt", 12f);
            lpImg.color = new Color(0.55f, 0.62f, 0.74f, 0.52f);

            var centerFrame = CreateBorderedChamferPanel(posterRow, "SelectedHeroPoster", VisualFactory.AmberBright, new Color(0.06f, 0.14f, 0.30f, 1f), 7f);
            AddFlexibleWidth(centerFrame.gameObject);
            var spotBg = CreateAspectImage(centerFrame, "PosterGlow", -12f);
            spotBg.sprite = VisualFactory.LoadUiSprite("icon_card_glow") ?? VisualFactory.CircleSprite;
            spotBg.color = new Color(0.18f, 0.52f, 0.88f, 0.42f);
            var artImg = CreateAspectImage(centerFrame, "SlotHeroArt", 16f);

            var rightPreview = CreateBorderedChamferPanel(posterRow, "RightPreview", new Color(0.26f, 0.36f, 0.52f, 0.70f), VisualFactory.NavyRecessed, 4f);
            AddLayoutWidth(rightPreview.gameObject, 152f);
            var rpImg = CreateAspectImage(rightPreview, "RightArt", 12f);
            rpImg.color = new Color(0.55f, 0.62f, 0.74f, 0.52f);

            // Bold Fighter Name + Class Pill
            var heroNameTxt = CreateText(_modalCard, "HIT THE ROAD AMCA", 46, VisualFactory.WarmWhite, true, true);
            heroNameTxt.resizeTextForBestFit = true;
            heroNameTxt.resizeTextMinSize = 30;
            heroNameTxt.resizeTextMaxSize = 46;
            AddLayoutHeight(heroNameTxt.gameObject, 64f);

            var classRow = CreateRow(_modalCard, 56f, 0f);
            var classPill = CreateBorderedChamferPanel(classRow, "ClassPill", VisualFactory.BorderCool, VisualFactory.NavyRecessed, 3f);
            AddLayoutWidth(classPill.gameObject, 320f);
            var chl = classPill.gameObject.AddComponent<HorizontalLayoutGroup>();
            chl.padding = new RectOffset(18, 18, 6, 6);
            chl.spacing = 12;
            chl.childAlignment = TextAnchor.MiddleCenter;
            chl.childForceExpandWidth = false;
            var classIcGo = new GameObject("ClassIcon");
            classIcGo.AddComponent<RectTransform>().SetParent(classPill, false);
            AddLayoutWidth(classIcGo, 34f);
            AddLayoutHeight(classIcGo, 34f);
            var classIc = classIcGo.AddComponent<Image>();
            classIc.preserveAspect = true;
            var classTxt = CreateText(classPill, "|  YAKINCI", 24, VisualFactory.WarmWhite, true, true);
            AddLayoutHeight(classTxt.gameObject, 36f);

            // Live 2-Skill Preview Panel ([1] Turquoise + [2] Amber)
            var skillPanel = CreateBorderedChamferPanel(_modalCard, "PosterSkillsPanel", new Color(0.26f, 0.42f, 0.62f, 0.94f), VisualFactory.NavyPanel, 4f);
            AddLayoutHeight(skillPanel.gameObject, 316f);
            var shl = skillPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            shl.padding = new RectOffset(20, 20, 16, 16);
            shl.spacing = 24;
            shl.childAlignment = TextAnchor.MiddleCenter;
            shl.childForceExpandWidth = true;
            shl.childForceExpandHeight = true;

            CreatePosterSkillPreview(skillPanel, "1", VisualFactory.Turquoise, out Image sk1Img, out Text sk1Txt);
            CreatePosterSkillPreview(skillPanel, "2", VisualFactory.AmberPrimary, out Image sk2Img, out Text sk2Txt);

            // Priority CTA Stack: 1. AMBER SAVAŞA BAŞLA -> 2. TURQUOISE ÜCRETSİZ DEĞİŞTİR -> 3. NAVY GERİ DÖN
            int st = _save.Data.currentStage;
            bool isBoss = (st % 5 == 0);
            var goBtn = CreateDualLinePrimaryButton(_modalCard, "SAVAŞA BAŞLA", isBoss ? $"SEVİYE {st} • BOSS SAVAŞI!" : $"SEVİYE {st}",
                VisualFactory.AmberPrimary, isBoss ? "icon_crown" : "icon_fists", () =>
                {
                    AudioManager.Instance?.PlayUiClick();
                    if (_slotSpinCoroutine != null) { StopCoroutine(_slotSpinCoroutine); _slotSpinCoroutine = null; }
                    StartBattle();
                });
            AddLayoutHeight(goBtn.gameObject, 146f);

            var rerollWrap = CreateBorderedChamferPanel(_modalCard, "RerollWrap", VisualFactory.Turquoise, VisualFactory.NavyPanel, 4f);
            AddLayoutHeight(rerollWrap.gameObject, 98f);
            var rerollBtn = rerollWrap.gameObject.AddComponent<Button>();
            rerollBtn.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayUiClick();
                int len = GameCatalog.Fighters.Length;
                int idx = 0;
                for (int i = 0; i < len; i++)
                    if (GameCatalog.Fighters[i].id == _save.Data.selectedFighterId) { idx = i; break; }
                _save.Data.selectedFighterId = GameCatalog.Fighters[(idx + 1) % len].id;
                _save.Save();
                if (_slotSpinCoroutine != null) StopCoroutine(_slotSpinCoroutine);
                _slotSpinCoroutine = StartCoroutine(SlotSpinRoutine(artImg, lpImg, rpImg, heroNameTxt, classIc, classTxt, sk1Img, sk1Txt, sk2Img, sk2Txt, _save.Data.selectedFighterId));
            });
            var rhl = rerollWrap.gameObject.AddComponent<HorizontalLayoutGroup>();
            rhl.padding = new RectOffset(24, 24, 10, 10);
            rhl.spacing = 16;
            rhl.childAlignment = TextAnchor.MiddleCenter;
            rhl.childForceExpandWidth = false;
            var rIc = new GameObject("RerollIc");
            rIc.AddComponent<RectTransform>().SetParent(rerollWrap, false);
            AddLayoutWidth(rIc, 52f);
            AddLayoutHeight(rIc, 52f);
            var rIcImg = rIc.AddComponent<Image>();
            rIcImg.sprite = VisualFactory.LoadUiSprite("icon_reroll") ?? VisualFactory.LoadUiSprite("icon_cards");
            rIcImg.preserveAspect = true;
            var rTxt = CreateText(rerollWrap, "ÜCRETSİZ DEĞİŞTİR", 30, VisualFactory.WarmWhite, true, true);
            AddLayoutHeight(rTxt.gameObject, 44f);

            var backBtn = CreateChamferButton(_modalCard, "GERİ DÖN", VisualFactory.NavyElevated, VisualFactory.WarmWhite, 28, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                if (_slotSpinCoroutine != null) { StopCoroutine(_slotSpinCoroutine); _slotSpinCoroutine = null; }
                CloseModal();
            });
            AddLayoutHeight(backBtn.gameObject, 86f);

            if (_slotSpinCoroutine != null) StopCoroutine(_slotSpinCoroutine);
            _slotSpinCoroutine = StartCoroutine(SlotSpinRoutine(artImg, lpImg, rpImg, heroNameTxt, classIc, classTxt, sk1Img, sk1Txt, sk2Img, sk2Txt, _save.Data.selectedFighterId));
        }

        private void CreatePosterSkillPreview(RectTransform parent, string num, Color accent, out Image iconImg, out Text nameTxt)
        {
            var col = CreateColumn(parent, 8f);
            var box = CreateBorderedChamferPanel(col, $"PosterSkill_{num}", accent, VisualFactory.NavyRecessed, 5f);
            AddLayoutHeight(box.gameObject, 206f);
            iconImg = CreateAspectImage(box, "SkArt", 10f);

            // Top-left circular key badge
            var kGo = new GameObject("NumBadge");
            var kRt = kGo.AddComponent<RectTransform>();
            kRt.SetParent(box, false);
            kRt.anchorMin = new Vector2(0f, 1f);
            kRt.anchorMax = new Vector2(0f, 1f);
            kRt.pivot = new Vector2(0.5f, 0.5f);
            kRt.anchoredPosition = new Vector2(20f, -20f);
            kRt.sizeDelta = new Vector2(56f, 56f);
            var kd = kGo.AddComponent<Image>();
            kd.sprite = VisualFactory.CircleSprite;
            kd.color = accent;
            var kt = CreateText(kRt, num, 28, VisualFactory.WarmWhite, true, true);
            StretchFull(kt.rectTransform);

            CreateHexBanner(col, "SkLabel", "YETENEK", new Color(0.28f, 0.44f, 0.66f), VisualFactory.NavyDeep, VisualFactory.WarmWhite, 23, 54f, out _, out _, out nameTxt);
        }

        private IEnumerator SlotSpinRoutine(Image artImg, Image leftImg, Image rightImg, Text nameTxt, Image classIc, Text classTxt, Image s1Img, Text s1Txt, Image s2Img, Text s2Txt, string finalFighterId)
        {
            int len = GameCatalog.Fighters.Length;
            for (int i = 0; i < 6; i++)
            {
                var f = GameCatalog.Fighters[i % len];
                ApplySelectionPosterFighter(f, artImg, leftImg, rightImg, nameTxt, classIc, classTxt, s1Img, s1Txt, s2Img, s2Txt);
                AudioManager.Instance?.PlaySlotTick();
                yield return new WaitForSeconds(0.055f + i * 0.012f);
            }
            var chosen = GameCatalog.GetFighter(finalFighterId);
            ApplySelectionPosterFighter(chosen, artImg, leftImg, rightImg, nameTxt, classIc, classTxt, s1Img, s1Txt, s2Img, s2Txt);
            AudioManager.Instance?.PlayCrateWin();
        }

        private void ApplySelectionPosterFighter(FighterConfig f, Image artImg, Image leftImg, Image rightImg, Text nameTxt, Image classIc, Text classTxt, Image s1Img, Text s1Txt, Image s2Img, Text s2Txt)
        {
            if (f == null) return;
            int idx = 0, len = GameCatalog.Fighters.Length;
            for (int i = 0; i < len; i++) if (GameCatalog.Fighters[i].id == f.id) { idx = i; break; }
            var prevF = GameCatalog.Fighters[(idx - 1 + len) % len];
            var nextF = GameCatalog.Fighters[(idx + 1) % len];

            if (artImg != null) artImg.sprite = VisualFactory.LoadFighterSprite(f.resourcePath);
            if (leftImg != null) leftImg.sprite = VisualFactory.LoadFighterSprite(prevF.resourcePath);
            if (rightImg != null) rightImg.sprite = VisualFactory.LoadFighterSprite(nextF.resourcePath);
            if (nameTxt != null) nameTxt.text = f.displayName.ToUpper();
            bool melee = f.rangeClass == CombatRangeClass.Melee;
            if (classIc != null) classIc.sprite = VisualFactory.LoadUiSprite(melee ? "icon_fists" : "icon_range_pin") ?? VisualFactory.CircleSprite;
            if (classTxt != null) classTxt.text = melee ? "|  YAKINCI" : "|  UZAKÇI";
            if (s1Img != null) s1Img.sprite = SpriteArt2D.GetSkillIcon(f.skill1.id);
            if (s1Txt != null) s1Txt.text = f.skill1.shortName;
            if (s2Img != null) s2Img.sprite = SpriteArt2D.GetSkillIcon(f.skill2.id);
            if (s2Txt != null) s2Txt.text = f.skill2.shortName;
        }

        // =====================================================================
        // 4. SCREEN TRANSITIONS & LIVE HUD UPDATES
        // =====================================================================
        private void BuildFloatingAndModalLayers()
        {
            var flGo = new GameObject("FloatingTextLayer");
            _floatingLayer = flGo.AddComponent<RectTransform>();
            _floatingLayer.SetParent(_root, false);
            StretchFull(_floatingLayer);

            _pWorldHpTxt = CreateText(_floatingLayer, "", 28, VisualFactory.WarmWhite, true, true);
            _pWorldHpTxt.rectTransform.sizeDelta = new Vector2(180f, 44f);
            _pWorldHpTxt.gameObject.SetActive(false);

            _eWorldHpTxt = CreateText(_floatingLayer, "", 28, VisualFactory.WarmWhite, true, true);
            _eWorldHpTxt.rectTransform.sizeDelta = new Vector2(180f, 44f);
            _eWorldHpTxt.gameObject.SetActive(false);

            var mbGo = new GameObject("ModalBackdrop");
            var mbRt = mbGo.AddComponent<RectTransform>();
            mbRt.SetParent(_root, false);
            StretchFull(mbRt);
            var mbImg = mbGo.AddComponent<Image>();
            mbImg.color = new Color(0.02f, 0.04f, 0.09f, 0.88f);
            _modalBackdrop = mbGo;

            _modalFrame = CreateBorderedChamferPanel(mbRt, "ModalFrame", VisualFactory.Copper, VisualFactory.NavyDeep, 6f);
            _modalFrame.anchorMin = new Vector2(0.022f, 0.028f);
            _modalFrame.anchorMax = new Vector2(0.978f, 0.972f);
            _modalFrame.pivot = new Vector2(0.5f, 0.5f);
            _modalFrame.offsetMin = Vector2.zero;
            _modalFrame.offsetMax = Vector2.zero;

            // Dedicated child content container so ClearModal() NEVER deletes ModalFrame's NavyDeep InnerFill!
            var contentGo = new GameObject("ModalContent");
            _modalCard = contentGo.AddComponent<RectTransform>();
            _modalCard.SetParent(_modalFrame, false);
            StretchFull(_modalCard, 6f);

            _modalLayout = contentGo.AddComponent<VerticalLayoutGroup>();
            _modalLayout.padding = new RectOffset(20, 20, 18, 18);
            _modalLayout.spacing = 14;
            _modalLayout.childAlignment = TextAnchor.MiddleCenter;
            _modalLayout.childForceExpandWidth = true;
            _modalLayout.childForceExpandHeight = false;

            _modalBackdrop.SetActive(false);
        }

        private void ShowLobby()
        {
            CloseModal();
            _battleLayer.SetActive(false);
            if (_fatalityCinemaObj != null) _fatalityCinemaObj.SetActive(false);
            if (_centerBannerRt != null) _centerBannerRt.gameObject.SetActive(false);
            if (_pWorldHpTxt != null) _pWorldHpTxt.gameObject.SetActive(false);
            if (_eWorldHpTxt != null) _eWorldHpTxt.gameObject.SetActive(false);
            _lobbyLayer.SetActive(true);
            RefreshLobbyUi();
        }

        private void StartBattle()
        {
            CloseModal();
            _lobbyLayer.SetActive(false);
            _battleLayer.SetActive(true);
            if (_battleTopHudObj != null) _battleTopHudObj.SetActive(true);
            _emoteTray.SetActive(false);
            if (_fatalityCinemaObj != null) _fatalityCinemaObj.SetActive(false);
            _pTrailVal = 1f;
            _eTrailVal = 1f;
            _pTargetHp = 1f;
            _eTargetHp = 1f;
            _director.StartOctagonBattle();
        }

        private void RefreshLobbyUi()
        {
            var d = _save.Data;
            _coinsTxt.text = VisualFactory.FormatNumber(d.coins);
            _gemsTxt.text = VisualFactory.FormatNumber(d.gems);
            _trophiesTxt.text = VisualFactory.FormatNumber(d.trophies);

            var arena = GameCatalog.GetArena(d.selectedArenaId);
            _arenaPillTitle.text = $"ARENA {arena.index} • {arena.displayName.ToUpper()}";

            OctagonArenaConfig nextArena = null;
            foreach (var a in GameCatalog.Arenas)
                if (a.minTrophies > d.trophies) { nextArena = a; break; }

            if (nextArena != null)
            {
                int prevMin = 0;
                foreach (var a in GameCatalog.Arenas)
                    if (a.minTrophies < nextArena.minTrophies) prevMin = a.minTrophies;
                float pct = Mathf.Clamp01((float)(d.trophies - prevMin) / Mathf.Max(1, nextArena.minTrophies - prevMin));
                _arenaTrophyFill.fillAmount = Mathf.Max(0.06f, pct);
                _arenaTrophyFill.color = VisualFactory.Turquoise;
                _arenaTrophyProgTxt.text = $"{d.trophies} / {nextArena.minTrophies}  •  SONRAKİ: {nextArena.displayName.ToUpper()}";
            }
            else
            {
                _arenaTrophyFill.fillAmount = 1f;
                _arenaTrophyFill.color = VisualFactory.AmberBright;
                _arenaTrophyProgTxt.text = $"{d.trophies} KUPA  •  TÜM ARENALAR AÇIK!";
            }

            bool bossNext = (d.currentStage % 5 == 0);
            if (_playBtnTxt != null)
                _playBtnTxt.text = bossNext ? $"SEVİYE {d.currentStage} — BOSS SAVAŞI!" : $"SEVİYE {d.currentStage} — SAVAŞA GİR!";
            if (_playBtnKicker != null)
                _playBtnKicker.text = bossNext ? "DEV ÖDÜLLÜ BOSS AŞAMASI" : $"ARENA {arena.index} • KUPA & SANDIK KAZAN";
            if (_playBtnBg != null)
                _playBtnBg.color = VisualFactory.AmberPrimary;
            if (_playBtnIcon != null)
                _playBtnIcon.sprite = VisualFactory.LoadUiSprite(bossNext ? "icon_crown" : "icon_fists") ?? VisualFactory.CircleSprite;

            var hero = GameCatalog.GetFighter(d.selectedFighterId);
            var prog = _save.GetProgress(hero.id);
            int lvl = prog?.level ?? 1;

            _heroRarityBg.color = GameCatalog.GetRarityColor(hero.rarity);
            _heroRarityTxt.text = GameCatalog.GetRarityLabel(hero.rarity);
            bool isMelee = hero.rangeClass == CombatRangeClass.Melee;
            _heroRoleBg.color = isMelee ? VisualFactory.Copper : VisualFactory.Turquoise;
            _heroRoleTxt.text = isMelee ? "YAKINCI" : "UZAKÇI";
            _heroNameTxt.text = hero.displayName.ToUpper();
            _heroLevelTxt.text = $"SV. {lvl}";

            int upgCount = 0;
            foreach (var f in GameCatalog.Fighters)
                if (_save.CanUpgrade(f.id)) upgCount++;
            if (_cardsBadgeObj != null) _cardsBadgeObj.SetActive(upgCount > 0);
            if (_cardsBadgeTxt != null) _cardsBadgeTxt.text = $"+{upgCount}";

            Sprite lockSp = VisualFactory.LoadUiSprite("icon_lock");
            Sprite dashedSp = VisualFactory.LoadUiSprite("icon_dashed_slot") ?? VisualFactory.RecessedSlotSprite;
            for (int i = 0; i < 4; i++)
            {
                var slot = d.crateSlots[i];
                _crateSlotReady[i] = slot.hasCrate;
                if (slot.hasCrate)
                {
                    var c = GameCatalog.GetCrate(slot.crateType);
                    _crateSlotBtns[i].interactable = true;
                    _crateSlotBgs[i].sprite = VisualFactory.HeroCardFrameSprite;
                    _crateSlotBgs[i].type = Image.Type.Sliced;
                    _crateSlotBgs[i].color = Color.Lerp(VisualFactory.CopperDark, VisualFactory.AmberPrimary, 0.58f);
                    _crateSlotSubLabels[i].text = c.shortTag;
                    _crateSlotSubLabels[i].color = VisualFactory.WarmWhite;
                    _crateSlotIcons[i].sprite = SpriteArt2D.GetChestIcon(slot.crateType);
                    _crateSlotIcons[i].color = Color.white;
                    _crateSlotPillBgs[i].color = VisualFactory.PlayerHpGreen;
                    _crateSlotLabels[i].text = "AÇ";
                    _crateSlotLabels[i].color = VisualFactory.WarmWhite;
                }
                else
                {
                    _crateSlotBtns[i].interactable = false;
                    _crateSlotBgs[i].sprite = dashedSp;
                    _crateSlotBgs[i].type = Image.Type.Simple;
                    _crateSlotBgs[i].color = new Color(0.84f, 0.90f, 1f, 0.80f);
                    _crateSlotSubLabels[i].text = $"SLOT {i + 1}";
                    _crateSlotSubLabels[i].color = new Color(0.56f, 0.68f, 0.84f, 0.68f);
                    _crateSlotIcons[i].sprite = lockSp;
                    _crateSlotIcons[i].color = new Color(0.52f, 0.66f, 0.84f, 0.42f);
                    _crateSlotPillBgs[i].color = VisualFactory.NavyPanel;
                    _crateSlotLabels[i].text = "BOŞ";
                    _crateSlotLabels[i].color = new Color(0.62f, 0.72f, 0.86f, 0.72f);
                }
            }
        }

        private void HandleHudUpdate(BattleHudState s)
        {
            string rTag = s.roundNumber >= 3 ? "FİNAL RAUND" : $"RAUND {s.roundNumber}";
            _battleStageTitle.text = s.isBossStage
                ? $"{rTag} • SEVİYE {s.stageNumber} BOSS!"
                : $"{rTag} • SEVİYE {s.stageNumber}";
            if (_battleStageBorder != null)
                _battleStageBorder.color = s.isBossStage ? VisualFactory.Coral : VisualFactory.Copper;
            if (_battleStageFill != null)
                _battleStageFill.color = s.isBossStage ? new Color(0.32f, 0.07f, 0.10f, 0.98f) : VisualFactory.NavyDeep;
            _wallSlamTxt.text = $"DUVAR {s.wallSlams}";

            // Round Win Orbs (Turquoise/Amber for Player, Coral for Enemy!)
            for (int r = 0; r < 2; r++)
            {
                if (_pRoundOrbs[r] != null)
                    _pRoundOrbs[r].color = r < s.playerRoundsWon ? VisualFactory.Turquoise : new Color(0.18f, 0.25f, 0.36f, 0.92f);
                if (_eRoundOrbs[r] != null)
                    _eRoundOrbs[r].color = r < s.enemyRoundsWon ? VisualFactory.Coral : new Color(0.18f, 0.25f, 0.36f, 0.92f);
            }

            // ORIGINAL untouched Fighter PNG portraits!
            _pPortrait.sprite = VisualFactory.LoadFighterSprite(s.playerConfig.resourcePath);
            _ePortrait.sprite = VisualFactory.LoadFighterSprite(s.enemyConfig.resourcePath);
            if (_pHudNameTxt != null) _pHudNameTxt.text = s.playerConfig.displayName.ToUpper();
            if (_eHudNameTxt != null) _eHudNameTxt.text = s.isBossStage ? $"BOSS {s.enemyConfig.displayName.ToUpper()}" : s.enemyConfig.displayName.ToUpper();

            _pTargetHp = s.playerMaxHp > 0 ? (float)s.playerHp / s.playerMaxHp : 0f;
            _eTargetHp = s.enemyMaxHp > 0 ? (float)s.enemyHp / s.enemyMaxHp : 0f;
            _pHpFill.fillAmount = _pTargetHp;
            _eHpFill.fillAmount = _eTargetHp;
            _pHpTxt.text = $"{s.playerHp} / {s.playerMaxHp}";
            _eHpTxt.text = $"{s.enemyHp} / {s.enemyMaxHp}";

            bool inCinema = _fatalityCinemaObj != null && _fatalityCinemaObj.activeSelf;

            _bossBarObj.SetActive(!inCinema && s.isBossStage && s.enemyHp > 0);
            if (s.isBossStage)
            {
                _bossHpFill.fillAmount = _eTargetHp;
                _bossHpTxt.text = $"{s.bossTitle}  •  %{Mathf.RoundToInt(_eTargetHp * 100f)}";
            }

            bool counting = !string.IsNullOrEmpty(s.countdownLabel);
            _countdownTxt.gameObject.SetActive(counting);
            if (counting) _countdownTxt.text = s.countdownLabel;

            _pStatusTxt.text = s.playerStunned ? "SERSEMLEDİ!" : "";
            _eStatusTxt.text = s.enemyStunned ? "SERSEMLEDİ!" : "";

            UpdateWorldHpLabel(_pWorldHpTxt, !inCinema && s.inBattle && s.playerHp > 0, s.playerHp, s.playerHpBarWorldPos, s.playerTilt);
            UpdateWorldHpLabel(_eWorldHpTxt, !inCinema && s.inBattle && s.enemyHp > 0, s.enemyHp, s.enemyHpBarWorldPos, s.enemyTilt);

            _bottomSkillDockObj.SetActive(s.buttonsVisible);

            var s1 = s.playerConfig.skill1;
            var s2 = s.playerConfig.skill2;
            bool isMelee = s.playerConfig.rangeClass == CombatRangeClass.Melee;
            bool locked = s.playerStunned || counting;

            // --- SKILL 1 (Turquoise Primary) ---
            bool s1Ready = s.skill1Cd <= 0f && !locked;
            _s1Icon.sprite = SpriteArt2D.GetSkillIcon(s1.id);
            _s1Icon.color = s.skill1Cd > 0f || s.playerStunned ? new Color(0.42f, 0.46f, 0.56f, 1f) : Color.white;
            _s1Frame.color = s1Ready ? (isMelee && !s.playerInRange ? new Color(0.42f, 0.58f, 0.72f) : VisualFactory.Turquoise) : new Color(0.24f, 0.30f, 0.42f, 1f);
            _s1NameTxt.text = s1.shortName;
            _s1NameTxt.color = s1Ready ? VisualFactory.WarmWhite : VisualFactory.WarmMuted;
            _s1Btn.interactable = s1Ready;

            bool s1OnCd = s.skill1Cd > 0f;
            _s1CdGroup.SetActive(s1OnCd);
            if (s1OnCd)
            {
                float ratio = Mathf.Clamp01(s.skill1Cd / Mathf.Max(0.1f, s.skill1MaxCd));
                _s1CdRing.fillAmount = 1f - ratio; // Progressing ring!
                _s1CdTxt.text = VisualFactory.FormatSeconds(s.skill1Cd);
            }
            // Non-color secondary badge for Locked / Out-of-Range
            if (_s1StatePillObj != null)
            {
                bool showLocked = !s1OnCd && s.playerStunned;
                bool showOut = !s1OnCd && !s.playerStunned && isMelee && !s.playerInRange;
                _s1StatePillObj.SetActive(showLocked || showOut);
                if (showLocked) { _s1StatePillTxt.text = "KİLİTLİ"; _s1StatePillBg.color = VisualFactory.Coral; }
                else if (showOut) { _s1StatePillTxt.text = "MENZİL DIŞI"; _s1StatePillBg.color = VisualFactory.Coral; }
            }
            _s1ReadyPulse = s1Ready && (!isMelee || s.playerInRange);

            // --- SKILL 2 (Amber Ultimate) ---
            bool s2Ready = s.skill2Cd <= 0f && !locked;
            _s2Icon.sprite = SpriteArt2D.GetSkillIcon(s2.id);
            _s2Icon.color = s.skill2Cd > 0f || s.playerStunned ? new Color(0.42f, 0.46f, 0.56f, 1f) : Color.white;
            _s2Frame.color = s.inFinishHim ? VisualFactory.Coral : (s2Ready ? VisualFactory.AmberBright : new Color(0.32f, 0.28f, 0.24f, 1f));
            _s2NameTxt.text = s.inFinishHim ? "FATALITY!" : s2.shortName;
            _s2NameTxt.color = s.inFinishHim ? VisualFactory.Coral : (s2Ready ? VisualFactory.AmberBright : VisualFactory.WarmMuted);
            _s2Btn.interactable = s2Ready;

            bool s2OnCd = s.skill2Cd > 0f;
            _s2CdGroup.SetActive(s2OnCd);
            if (s2OnCd)
            {
                float ratio = Mathf.Clamp01(s.skill2Cd / Mathf.Max(0.1f, s.skill2MaxCd));
                _s2CdRing.fillAmount = 1f - ratio;
                _s2CdTxt.text = VisualFactory.FormatSeconds(s.skill2Cd);
            }
            if (_s2ReadyPillObj != null)
            {
                bool showPill = s2Ready || (!s2OnCd && s.playerStunned);
                _s2ReadyPillObj.SetActive(showPill);
                if (s.playerStunned) { _s2ReadyPillTxt.text = "KİLİTLİ"; _s2ReadyPillBg.color = VisualFactory.Coral; }
                else if (s.inFinishHim) { _s2ReadyPillTxt.text = "FATALITY!"; _s2ReadyPillBg.color = VisualFactory.Coral; }
                else { _s2ReadyPillTxt.text = "ULTİ HAZIR"; _s2ReadyPillBg.color = VisualFactory.AmberBright; }
            }
            if (_s2SunburstRt != null)
            {
                _s2SunburstRt.gameObject.SetActive(s2Ready);
                if (_s2SunburstImg != null)
                    _s2SunburstImg.color = s.inFinishHim ? new Color(0.95f, 0.24f, 0.24f, 0.82f) : new Color(1f, 0.76f, 0.14f, 0.76f);
            }
            _s2ReadyPulse = s2Ready;
            _s2FinishHimPulse = s.inFinishHim;

            // --- TOP DOCK STATUS TAB (Icon + Concise Text — Color NEVER sole signal!) ---
            if (s.inFinishHim)
            {
                SetDockStatus("icon_star_spark", "FINISH HIM! — FATALITY!", VisualFactory.Coral, VisualFactory.AmberBright);
            }
            else if (s.playerStunned)
            {
                SetDockStatus("icon_cross_red", "SERSEMLEDİ — KİLİTLİ", VisualFactory.Coral, VisualFactory.Coral);
            }
            else if (s.ultTelegraphActive)
            {
                SetDockStatus("icon_star_spark", "ULTİ HEDEF ALANI KİLİTLİ", VisualFactory.AmberBright, VisualFactory.AmberBright);
            }
            else if (s2Ready)
            {
                SetDockStatus("icon_star_spark", "ULTİ HAZIR!", VisualFactory.AmberBright, VisualFactory.AmberBright);
            }
            else if (isMelee)
            {
                if (s.playerInRange)
                    SetDockStatus("icon_check_cyan", "MENZİLDE", VisualFactory.Turquoise, VisualFactory.Turquoise);
                else
                    SetDockStatus("icon_cross_red", "MENZİL DIŞI", VisualFactory.Coral, VisualFactory.Coral);
            }
            else
            {
                SetDockStatus("icon_range_pin", "UZAKÇI NİŞAN", VisualFactory.Turquoise, VisualFactory.Turquoise);
            }
        }

        private void SetDockStatus(string iconName, string label, Color borderCol, Color textCol)
        {
            if (_tapHintIcon != null) _tapHintIcon.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
            if (_tapHintTxt != null) { _tapHintTxt.text = label; _tapHintTxt.color = textCol; }
            if (_tapHintBorder != null) _tapHintBorder.color = borderCol;
        }

        private void UpdateWorldHpLabel(Text label, bool active, int hp, Vector3 worldPos, float tiltDeg)
        {
            if (label == null) return;
            if (!active || Camera.main == null || _floatingLayer == null)
            {
                label.gameObject.SetActive(false);
                return;
            }
            Vector3 sp = Camera.main.WorldToScreenPoint(worldPos);
            if (sp.z < 0f) { label.gameObject.SetActive(false); return; }
            label.gameObject.SetActive(true);
            label.text = hp.ToString();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_floatingLayer, sp, null, out Vector2 localPt);
            label.rectTransform.anchoredPosition = localPt;
            label.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tiltDeg * 0.75f);
        }

        // =====================================================================
        // 5. FLOATING TEXT, NON-OBSTRUCTING BROADCAST BANNERS & FATALITY CINEMA
        // =====================================================================
        private void SpawnFloatingText(Vector3 worldPos, string text, Color color, float scale)
        {
            if (Camera.main == null || _floatingLayer == null) return;
            Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
            if (screenPos.z < 0f) return;

            var txt = CreateText(_floatingLayer, text, Mathf.RoundToInt(42 * scale), color, true, true);
            var rt = txt.rectTransform;
            rt.sizeDelta = new Vector2(540f, 78f);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(_floatingLayer, screenPos, null, out Vector2 localPt);
            rt.anchoredPosition = localPt;
            StartCoroutine(FloatTextRoutine(txt, localPt));
        }

        private IEnumerator FloatTextRoutine(Text txt, Vector2 startPos)
        {
            float dur = 0.85f, t = 0f;
            Color c = txt.color;
            while (t < dur && txt != null)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / dur);
                txt.rectTransform.anchoredPosition = startPos + new Vector2(0f, p * 118f);
                float pop = p < 0.18f ? Mathf.Lerp(0.6f, 1.24f, p / 0.18f) : Mathf.Lerp(1.24f, 0.96f, (p - 0.18f) / 0.82f);
                txt.rectTransform.localScale = Vector3.one * pop;
                txt.color = new Color(c.r, c.g, c.b, Mathf.Clamp01((1f - p) * 1.85f));
                yield return null;
            }
            if (txt != null) Destroy(txt.gameObject);
        }

        private void ShowCenterBanner(string msg, Color color)
        {
            if (_centerBannerCoroutine != null) StopCoroutine(_centerBannerCoroutine);
            _centerBannerCoroutine = StartCoroutine(CenterBannerRoutine(msg, color));
        }

        private IEnumerator CenterBannerRoutine(string msg, Color col)
        {
            if (_centerBannerRt == null) yield break;

            bool isRoundEnd = msg.Contains("SENİN") || msg.Contains("RAKİBİN");
            bool isStartFight = msg.Contains("DÖVÜŞ") || msg.Contains("RAUND 1") || msg.Contains("RAUND 2") || msg.Contains("FİNAL");

            // Position cleanly so fighter faces & 64-piece shatter center are NEVER covered (Refs 03 & 08)!
            float anchorY = isRoundEnd ? 0.76f : (isStartFight ? 0.50f : 0.64f);
            float width = isRoundEnd ? 700f : (msg.Length <= 8 ? 380f : 580f);
            float height = isRoundEnd ? 104f : 96f;

            _centerBannerRt.anchorMin = new Vector2(0.5f, anchorY);
            _centerBannerRt.anchorMax = new Vector2(0.5f, anchorY);
            _centerBannerRt.sizeDelta = new Vector2(width, height);
            _centerBannerTxt.text = msg;
            _centerBannerTxt.color = VisualFactory.WarmWhite;
            _centerBannerTxt.fontSize = isRoundEnd ? 46 : 52;
            _centerBannerBorder.color = isRoundEnd ? VisualFactory.CopperBright : col;
            _centerBannerFill.color = isRoundEnd
                ? (msg.Contains("RAKİBİN") ? VisualFactory.CoralDeep : VisualFactory.TurquoiseDeep)
                : VisualFactory.NavyDeep;

            _centerBannerRt.gameObject.SetActive(true);
            float dur = isRoundEnd ? 1.25f : 0.84f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / dur);
                float s = p < 0.20f ? Mathf.Lerp(0.55f, 1.08f, p / 0.20f) : Mathf.Lerp(1.08f, 1.0f, (p - 0.20f) / 0.80f);
                _centerBannerRt.localScale = Vector3.one * s;
                yield return null;
            }
            _centerBannerRt.gameObject.SetActive(false);
        }

        private void ShowCutInSplash(FighterConfig fighter, string callout, Color color, bool isPlayer)
            => StartCoroutine(CutInRoutine(fighter, callout, color));

        private IEnumerator CutInRoutine(FighterConfig fighter, string callout, Color color)
        {
            _cutInPortrait.sprite = VisualFactory.LoadFighterSprite(fighter.resourcePath);
            _cutInKicker.text = $"{fighter.displayName.ToUpper()} ULTİ!";
            _cutInTitle.text = callout;
            _cutInTitle.color = color;
            _cutInBanner.SetActive(true);
            yield return new WaitForSeconds(0.36f);
            _cutInBanner.SetActive(false);
        }

        private Image CreateRecessedRoundOrb(RectTransform parent)
        {
            var sock = new GameObject("OrbSocket");
            var srt = sock.AddComponent<RectTransform>();
            srt.SetParent(parent, false);
            AddLayoutWidth(sock, 32f);
            AddLayoutHeight(sock, 32f);
            var sImg = sock.AddComponent<Image>();
            sImg.sprite = VisualFactory.CircleSprite;
            sImg.color = new Color(0.03f, 0.05f, 0.10f, 0.96f);

            var g = new GameObject("RoundOrb");
            var rt = g.AddComponent<RectTransform>();
            rt.SetParent(srt, false);
            StretchFull(rt, 4f);
            var img = g.AddComponent<Image>();
            img.sprite = VisualFactory.CircleSprite;
            img.preserveAspect = true;
            img.color = new Color(0.18f, 0.25f, 0.36f, 0.92f);
            return img;
        }

        private void ShowToastyPopup(FighterConfig hero)
        {
            if (_toastyPopup == null) return;
            if (_toastyCoroutine != null) StopCoroutine(_toastyCoroutine);
            _toastyCoroutine = StartCoroutine(ToastyPopupRoutine(hero));
        }

        private IEnumerator ToastyPopupRoutine(FighterConfig hero)
        {
            if (_toastyImg != null && hero != null)
                _toastyImg.sprite = VisualFactory.LoadFighterSprite(hero.resourcePath);
            _toastyPopup.gameObject.SetActive(true);
            float t = 0f;
            while (t < 0.18f)
            {
                t += Time.unscaledDeltaTime;
                _toastyPopup.anchoredPosition = new Vector2(Mathf.Lerp(320f, -18f, t / 0.18f), 430f);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.76f);
            t = 0f;
            while (t < 0.22f)
            {
                t += Time.unscaledDeltaTime;
                _toastyPopup.anchoredPosition = new Vector2(Mathf.Lerp(-18f, 340f, t / 0.22f), 430f);
                yield return null;
            }
            _toastyPopup.gameObject.SetActive(false);
        }

        private void ShowFatalityCinema(string title, Color col)
        {
            if (_fatalityCinemaObj == null) return;
            if (_battleTopHudObj != null) _battleTopHudObj.SetActive(false);
            if (_bossBarObj != null) _bossBarObj.SetActive(false);
            if (_emoteTray != null) _emoteTray.SetActive(false);
            if (_pWorldHpTxt != null) _pWorldHpTxt.gameObject.SetActive(false);
            if (_eWorldHpTxt != null) _eWorldHpTxt.gameObject.SetActive(false);
            if (_centerBannerRt != null) _centerBannerRt.gameObject.SetActive(false);

            if (_fatalityTitleTxt != null) { _fatalityTitleTxt.text = title; _fatalityTitleTxt.color = col; }
            if (_fatalityTopGlow != null) _fatalityTopGlow.color = col;
            if (_fatalityBotGlow != null) _fatalityBotGlow.color = col;
            _fatalityCinemaObj.SetActive(true);
        }

        // =====================================================================
        // 6. MODALS — CARDS (Ref 12), SETTINGS (Ref 13), POST-MATCH (Ref 11), CRATES & ARENAS
        // =====================================================================
        private void ClearModal(bool compactCentered = false)
        {
            foreach (var co in _modalFxCoroutines)
                if (co != null) StopCoroutine(co);
            _modalFxCoroutines.Clear();
            _activeModalSunburst = null;

            for (int i = _modalCard.childCount - 1; i >= 0; i--)
                Destroy(_modalCard.GetChild(i).gameObject);

            if (compactCentered)
            {
                _modalFrame.anchorMin = new Vector2(0.055f, 0.24f);
                _modalFrame.anchorMax = new Vector2(0.945f, 0.76f);
                _modalLayout.padding = new RectOffset(26, 26, 22, 22);
                _modalLayout.spacing = 16;
                _modalLayout.childAlignment = TextAnchor.MiddleCenter;
            }
            else
            {
                _modalFrame.anchorMin = new Vector2(0.022f, 0.026f);
                _modalFrame.anchorMax = new Vector2(0.978f, 0.974f);
                _modalLayout.padding = new RectOffset(18, 18, 16, 16);
                _modalLayout.spacing = 12;
                _modalLayout.childAlignment = TextAnchor.MiddleCenter;
            }
            _modalFrame.offsetMin = Vector2.zero;
            _modalFrame.offsetMax = Vector2.zero;
            _modalBackdrop.SetActive(true);
        }

        private void CloseModal()
        {
            foreach (var co in _modalFxCoroutines)
                if (co != null) StopCoroutine(co);
            _modalFxCoroutines.Clear();
            _activeModalSunburst = null;
            _modalBackdrop.SetActive(false);
            RefreshLobbyUi();
        }

        private void BuildModalHeader(string title)
        {
            var row = CreateRow(_modalCard, 80f, 10f);
            var hBanner = CreateHexBanner(row, "ModalTitleBanner", title, VisualFactory.CopperBright, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 28, 80f, out _, out _, out _);
            AddFlexibleWidth(hBanner.gameObject);

            var cPill = CreateBroadcastResourcePill(row, "icon_coin", VisualFactory.FormatNumber(_save.Data.coins), VisualFactory.Copper, VisualFactory.NavyRecessed);
            AddLayoutWidth(cPill.transform.parent.gameObject, 190f);
            var gPill = CreateBroadcastResourcePill(row, "icon_gem", VisualFactory.FormatNumber(_save.Data.gems), VisualFactory.Violet, VisualFactory.NavyRecessed);
            AddLayoutWidth(gPill.transform.parent.gameObject, 152f);

            var close = CreateChamferButton(row, "X", VisualFactory.Coral, VisualFactory.WarmWhite, 34, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                CloseModal();
            });
            AddLayoutWidth(close.gameObject, 84f);
        }

        // --- REF 13: CLEAN CHAMPIONSHIP SETTINGS MODAL (Real Existing Settings ONLY!) ---
        private void OpenSettingsModal()
        {
            ClearModal(true);

            // Top Row: Pointed Copper AYARLAR Header + Coral X Close
            var hdrRow = CreateRow(_modalCard, 90f, 12f);
            var titleHex = CreateHexBanner(hdrRow, "SettingsHeader", "AYARLAR", VisualFactory.CopperBright, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 38, 86f, out _, out _, out _);
            AddFlexibleWidth(titleHex.gameObject);

            var closeBtn = CreateChamferButton(hdrRow, "X", VisualFactory.Coral, VisualFactory.WarmWhite, 34, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                CloseModal();
            });
            AddLayoutWidth(closeBtn.gameObject, 88f);

            // Real Existing Setting 1: MÜZİK (_save.Data.musicEnabled)
            CreateSettingsToggleRow(_modalCard, "icon_music_note", "MÜZİK", _save.Data.musicEnabled, "AÇIK", "KAPALI", () =>
            {
                _save.Data.musicEnabled = !_save.Data.musicEnabled;
                _save.Save();
                AudioManager.Instance?.SetSettings(_save.Data.soundEnabled, _save.Data.musicEnabled);
                AudioManager.Instance?.PlayUiClick();
                OpenSettingsModal();
            });

            // Real Existing Setting 2: SES EFEKTLERİ & REPLİKLER (_save.Data.soundEnabled)
            CreateSettingsToggleRow(_modalCard, "icon_speaker_sfx", "SES EFEKTLERİ", _save.Data.soundEnabled, "AÇIK", "KAPALI", () =>
            {
                _save.Data.soundEnabled = !_save.Data.soundEnabled;
                _save.Save();
                AudioManager.Instance?.SetSettings(_save.Data.soundEnabled, _save.Data.musicEnabled);
                AudioManager.Instance?.PlayUiClick();
                OpenSettingsModal();
            });

            // Real Existing Setting 3: WINDOWS EKRAN MODU (Screen.fullScreen)
            CreateSettingsToggleRow(_modalCard, "icon_monitor", "EKRAN MODU", Screen.fullScreen, "TAM EKRAN", "PENCERE", () =>
            {
                Screen.fullScreen = !Screen.fullScreen;
                AudioManager.Instance?.PlayUiClick();
                OpenSettingsModal();
            });

            // Compact Match Statistics Row (existing SaveData stats!)
            var statsRow = CreateRow(_modalCard, 118f, 12f);
            CreateCompactMiniStatBox(statsRow, "TOPLAM MAÇ", _save.Data.totalMatches.ToString(), VisualFactory.WarmWhite);
            CreateCompactMiniStatBox(statsRow, "GALİBİYET", _save.Data.totalWins.ToString(), VisualFactory.Turquoise);
            CreateCompactMiniStatBox(statsRow, "EN İYİ KUPA", _save.Data.bestTrophies.ToString(), VisualFactory.AmberBright);

            // Primary Amber CTA: OYUNA DÖN
            var backBtn = CreateChamferButton(_modalCard, "OYUNA DÖN", VisualFactory.AmberPrimary, VisualFactory.WarmWhite, 38, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                CloseModal();
            });
            AddLayoutHeight(backBtn.gameObject, 124f);
        }

        private void CreateSettingsToggleRow(RectTransform parent, string iconName, string label, bool isOn, string onLabel, string offLabel, UnityEngine.Events.UnityAction onToggle)
        {
            var row = CreateBorderedChamferPanel(parent, $"SetRow_{label}", VisualFactory.Copper, VisualFactory.NavyPanel, 3f);
            AddLayoutHeight(row.gameObject, 124f);
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(18, 18, 14, 14);
            hl.spacing = 18;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childForceExpandWidth = false;

            var icBox = CreateBorderedChamferPanel(row, "IconFrame", VisualFactory.BorderCool, VisualFactory.NavyElevated, 3f);
            AddLayoutWidth(icBox.gameObject, 84f);
            AddLayoutHeight(icBox.gameObject, 84f);
            var icImg = CreateAspectImage(icBox, "Icon", 14f);
            icImg.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;

            var lbl = CreateText(row, label, 28, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            lbl.resizeTextForBestFit = true;
            lbl.resizeTextMinSize = 20;
            lbl.resizeTextMaxSize = 28;
            AddFlexibleWidth(lbl.gameObject);

            // Authentic Broadcast Toggle Switch Pill (AÇIK green-turquoise with right knob / KAPALI slate with left knob)
            var pill = CreateBorderedChamferPanel(row, "TogglePill", isOn ? VisualFactory.Turquoise : VisualFactory.BorderCool, isOn ? VisualFactory.PlayerHpGreen : VisualFactory.NavyRecessed, 4f);
            AddLayoutWidth(pill.gameObject, 250f);
            AddLayoutHeight(pill.gameObject, 78f);
            pill.gameObject.AddComponent<Button>().onClick.AddListener(onToggle);

            var phl = pill.gameObject.AddComponent<HorizontalLayoutGroup>();
            phl.padding = new RectOffset(12, 12, 8, 8);
            phl.spacing = 10;
            phl.childAlignment = TextAnchor.MiddleCenter;
            phl.childForceExpandWidth = false;
            phl.childForceExpandHeight = false;

            if (!isOn) CreateToggleKnob(pill);
            var stTxt = CreateText(pill, isOn ? onLabel : offLabel, 24, isOn ? VisualFactory.WarmWhite : VisualFactory.WarmMuted, true, true);
            stTxt.resizeTextForBestFit = true;
            stTxt.resizeTextMinSize = 17;
            stTxt.resizeTextMaxSize = 24;
            AddFlexibleWidth(stTxt.gameObject);
            AddLayoutHeight(stTxt.gameObject, 44f);
            if (isOn) CreateToggleKnob(pill);
        }

        private void CreateToggleKnob(RectTransform parent)
        {
            var kGo = new GameObject("Knob");
            kGo.AddComponent<RectTransform>().SetParent(parent, false);
            AddLayoutWidth(kGo, 50f);
            AddLayoutHeight(kGo, 50f);
            var kImg = kGo.AddComponent<Image>();
            kImg.sprite = VisualFactory.CircleSprite;
            kImg.preserveAspect = true;
            kImg.color = VisualFactory.WarmWhite;
        }

        private void CreateCompactMiniStatBox(RectTransform parent, string caption, string val, Color valCol)
        {
            var box = CreateBorderedChamferPanel(parent, $"Stat_{caption}", new Color(0.24f, 0.36f, 0.56f, 0.85f), VisualFactory.NavyRecessed, 3f);
            AddFlexibleWidth(box.gameObject);
            var vl = box.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(8, 8, 12, 10);
            vl.spacing = 4;
            vl.childAlignment = TextAnchor.MiddleCenter;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            var c = CreateText(box, caption, 17, VisualFactory.WarmMuted, true, false);
            AddLayoutHeight(c.gameObject, 26f);
            var v = CreateText(box, val, 36, valCol, true, true);
            AddLayoutHeight(v.gameObject, 48f);
        }

        // --- REF 12: FIGHTER CARDS MODAL (Exact Concept 12 Hierarchy + Real Upgrade Rules!) ---
        private void OpenCardsModal()
        {
            ClearModal(false);
            BuildModalHeader("SAVAŞÇI KARTLARI");

            var f = GameCatalog.GetFighter(_inspectedFighterId);
            var prog = _save.GetProgress(f.id);
            int lvl = prog?.level ?? 1;
            int cards = prog?.cards ?? 0;
            int req = GameCatalog.GetCardsForNextLevel(lvl);
            int cost = GameCatalog.GetCoinsForNextLevel(lvl);
            bool canUpg = _save.CanUpgrade(f.id);
            bool isSel = _save.Data.selectedFighterId == f.id;

            f.GetLeveledStats(lvl, 99, out int hp, out int atk, out int def, out float crit, out _, out _);
            int dHp = 0, dAtk = 0, dDef = 0;
            if (req > 0)
            {
                f.GetLeveledStats(lvl + 1, 99, out int nHp, out int nAtk, out int nDef, out _, out _, out _);
                dHp = Mathf.Max(1, nHp - hp);
                dAtk = Mathf.Max(1, nAtk - atk);
                dDef = Mathf.Max(0, nDef - def);
            }

            Color rarCol = GameCatalog.GetRarityColor(f.rarity);
            bool isMelee = f.rangeClass == CombatRangeClass.Melee;

            // Main Inspector Stage
            var stage = CreateBorderedChamferPanel(_modalCard, "CardInspectorPanel", new Color(0.26f, 0.42f, 0.64f, 0.94f), VisualFactory.NavyPanel, 4f);
            AddLayoutHeight(stage.gameObject, 1050f);
            var svl = stage.gameObject.AddComponent<VerticalLayoutGroup>();
            svl.padding = new RectOffset(18, 18, 16, 16);
            svl.spacing = 12;
            svl.childForceExpandWidth = true;
            svl.childForceExpandHeight = false;

            // Row 1: Left Original Portrait Showcase + Right Identity & 2x2 Stat Grid
            var topSplit = CreateRow(stage, 396f, 18f);

            var portraitCard = CreateBorderedChamferPanel(topSplit, "HeroPortraitCard", rarCol, Color.Lerp(VisualFactory.NavyRecessed, rarCol, 0.22f), 6f);
            AddLayoutWidth(portraitCard.gameObject, 386f);
            var cardGlow = CreateAspectImage(portraitCard, "CardSpotlight", -10f);
            cardGlow.sprite = VisualFactory.LoadUiSprite("icon_card_glow") ?? VisualFactory.CircleSprite;
            cardGlow.color = new Color(rarCol.r, rarCol.g, rarCol.b, 0.48f);

            var heroArt = CreateAspectImage(portraitCard, "OriginalFighterArt", 16f);
            heroArt.sprite = VisualFactory.LoadFighterSprite(f.resourcePath);

            // Top-Left Class Pill (YAKINCI / UZAKÇI)
            var roleTag = CreateChamferPanelDirect(portraitCard, "ClassTag", isMelee ? VisualFactory.Copper : VisualFactory.Turquoise);
            roleTag.anchorMin = new Vector2(0f, 1f);
            roleTag.anchorMax = new Vector2(0f, 1f);
            roleTag.pivot = new Vector2(0f, 1f);
            roleTag.anchoredPosition = new Vector2(10f, -10f);
            roleTag.sizeDelta = new Vector2(138f, 40f);
            var rtt = CreateText(roleTag, isMelee ? "YAKINCI" : "UZAKÇI", 19, VisualFactory.WarmWhite, true, true);
            StretchFull(rtt.rectTransform);

            // Top-Right Level Badge (SV. X)
            var lvTag = CreateChamferPanelDirect(portraitCard, "LvlTag", VisualFactory.AmberPrimary);
            lvTag.anchorMin = new Vector2(1f, 1f);
            lvTag.anchorMax = new Vector2(1f, 1f);
            lvTag.pivot = new Vector2(1f, 1f);
            lvTag.anchoredPosition = new Vector2(-10f, -10f);
            lvTag.sizeDelta = new Vector2(114f, 44f);
            var ltt = CreateText(lvTag, $"SV. {lvl}", 22, VisualFactory.WarmWhite, true, true);
            StretchFull(ltt.rectTransform);

            // Bottom Active/Equip Badge directly on Card (✓ AKTİF or SEÇ!)
            var eqBtn = CreateChamferButton(portraitCard, isSel ? "AKTİF" : "SEÇ", isSel ? VisualFactory.PlayerHpGreen : VisualFactory.Turquoise, VisualFactory.WarmWhite, 24, isSel ? "icon_check" : null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                _save.Data.selectedFighterId = f.id;
                _save.Save();
                _director.EnterLobbyShowcase();
                OpenCardsModal();
            }, 34f);
            eqBtn.interactable = !isSel;
            var eqRt = eqBtn.GetComponent<RectTransform>();
            eqRt.anchorMin = new Vector2(0.14f, 0f);
            eqRt.anchorMax = new Vector2(0.86f, 0f);
            eqRt.pivot = new Vector2(0.5f, 0f);
            eqRt.anchoredPosition = new Vector2(0f, 10f);
            eqRt.sizeDelta = new Vector2(0f, 56f);

            // Right Column: Name + Hex Rarity Ribbon + 2x2 Crisp Stat Tiles!
            var rightCol = CreateColumn(topSplit, 12f);
            AddFlexibleWidth(rightCol.gameObject);

            var nmTxt = CreateText(rightCol, f.displayName.ToUpper(), 38, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            nmTxt.resizeTextForBestFit = true;
            nmTxt.resizeTextMinSize = 24;
            nmTxt.resizeTextMaxSize = 38;
            AddLayoutHeight(nmTxt.gameObject, 48f);

            CreateHexBanner(rightCol, "RarityBanner", GameCatalog.GetRarityLabel(f.rarity), rarCol, Color.Lerp(VisualFactory.NavyDeep, rarCol, 0.45f), VisualFactory.WarmWhite, 24, 54f, out _, out _, out _);

            var gridRow1 = CreateRow(rightCol, 126f, 12f);
            CreateCardStatTile(gridRow1, "icon_heart", "CAN", hp.ToString(), req > 0 ? $"+{dHp}" : "", VisualFactory.Coral, canUpg || _lastUpgradeFlash);
            CreateCardStatTile(gridRow1, "icon_sword", "SALDIRI", $"{atk}", req > 0 ? $"+{dAtk}  •  %{Mathf.RoundToInt(crit * 100)}Kr" : $"%{Mathf.RoundToInt(crit * 100)} Kr", VisualFactory.AmberBright, canUpg || _lastUpgradeFlash);

            var gridRow2 = CreateRow(rightCol, 126f, 12f);
            CreateCardStatTile(gridRow2, "icon_range_pin", "MENZİL", $"{f.attackRange:0.0} m".Replace('.', ','), isMelee ? "YAKIN" : "UZAK", VisualFactory.Turquoise, false);
            CreateCardStatTile(gridRow2, "icon_shield", "SAVUNMA", def.ToString(), req > 0 && dDef > 0 ? $"+{dDef}" : "", VisualFactory.Sky, canUpg || _lastUpgradeFlash);

            // Row 2: Two Large Skill Preview Cards with Fixed Static Cooldowns (NO match timer!)
            var skRow = CreateRow(stage, 326f, 20f);
            CreateCardSkillShowcase(skRow, "1", f.skill1.id, f.skill1.shortName, VisualFactory.FormatSeconds(f.skill1.cooldown), VisualFactory.Turquoise);
            CreateCardSkillShowcase(skRow, "2", f.skill2.id, f.skill2.shortName, VisualFactory.FormatSeconds(f.skill2.cooldown), VisualFactory.AmberPrimary);

            // Row 3: Concise Copper-Bordered Passive Strip
            var pasBox = CreateBorderedChamferPanel(stage, "PassiveStrip", VisualFactory.Copper, VisualFactory.NavyDeep, 4f);
            AddLayoutHeight(pasBox.gameObject, 114f);
            var phl = pasBox.gameObject.AddComponent<HorizontalLayoutGroup>();
            phl.padding = new RectOffset(16, 16, 10, 10);
            phl.spacing = 14;
            phl.childAlignment = TextAnchor.MiddleCenter;
            phl.childForceExpandWidth = false;

            var stGo = new GameObject("PassiveStar");
            stGo.AddComponent<RectTransform>().SetParent(pasBox, false);
            AddLayoutWidth(stGo, 46f);
            AddLayoutHeight(stGo, 46f);
            var stImg = stGo.AddComponent<Image>();
            stImg.sprite = VisualFactory.LoadUiSprite("icon_star_spark") ?? VisualFactory.CircleSprite;
            stImg.preserveAspect = true;

            var pCol = CreateColumn(pasBox, 2f);
            AddFlexibleWidth(pCol.gameObject);
            var pTitle = CreateText(pCol, $"PASİF: {f.passiveName.ToUpper()}", 22, VisualFactory.AmberBright, true, true, TextAnchor.MiddleLeft);
            AddLayoutHeight(pTitle.gameObject, 32f);
            var pDesc = CreateText(pCol, f.passiveDesc, 19, VisualFactory.WarmWhite, false, false, TextAnchor.MiddleLeft);
            pDesc.resizeTextForBestFit = true;
            pDesc.resizeTextMinSize = 15;
            pDesc.resizeTextMaxSize = 19;
            AddLayoutHeight(pDesc.gameObject, 52f);

            // Row 4: Unified Upgrade Block (Card Progress + Clear Lock Reason + Gold Cost + YÜKSELT Button!)
            var upgBlock = CreateBorderedChamferPanel(stage, "UnifiedUpgradeBlock", canUpg ? VisualFactory.PlayerHpGreen : VisualFactory.BorderCool, VisualFactory.NavyRecessed, 4f);
            AddLayoutHeight(upgBlock.gameObject, 136f);
            var uhl = upgBlock.gameObject.AddComponent<HorizontalLayoutGroup>();
            uhl.padding = new RectOffset(16, 16, 12, 12);
            uhl.spacing = 14;
            uhl.childAlignment = TextAnchor.MiddleCenter;
            uhl.childForceExpandWidth = false;

            var progCol = CreateColumn(upgBlock, 6f);
            AddFlexibleWidth(progCol.gameObject);
            string reason;
            Color reasonCol;
            if (req <= 0) { reason = "MAKSİMUM SEVİYE"; reasonCol = VisualFactory.AmberBright; }
            else if (canUpg) { reason = $"HAZIR! (+{dHp} CAN, +{dAtk} SALDIRI)"; reasonCol = VisualFactory.PlayerHpGreen; }
            else if (cards < req) { reason = $"KART EKSİK ({req - cards} KART GEREKLİ)"; reasonCol = VisualFactory.Coral; }
            else { reason = $"ALTIN EKSİK ({cost - _save.Data.coins} ALTIN)"; reasonCol = VisualFactory.Coral; }

            var pLbl = CreateText(progCol, req > 0 ? $"{cards} / {req} KART  •  {reason}" : reason, 20, reasonCol, true, true, TextAnchor.MiddleLeft);
            pLbl.resizeTextForBestFit = true;
            pLbl.resizeTextMinSize = 14;
            pLbl.resizeTextMaxSize = 20;
            AddLayoutHeight(pLbl.gameObject, 32f);
            CreateSimpleBar(progCol, 34f, canUpg ? VisualFactory.PlayerHpGreen : VisualFactory.Turquoise, out Image cardProgFill, out Text cardProgTxt, 18);
            cardProgFill.fillAmount = req > 0 ? Mathf.Clamp01((float)cards / req) : 1f;
            cardProgTxt.text = req > 0 ? $"{cards} / {req}" : "MAX";

            // Gold Cost Column
            if (req > 0)
            {
                var costRow = CreateRow(upgBlock, 64f, 8f);
                AddLayoutWidth(costRow.gameObject, 198f);
                var cIc = new GameObject("CostCoin");
                cIc.AddComponent<RectTransform>().SetParent(costRow, false);
                AddLayoutWidth(cIc, 44f);
                AddLayoutHeight(cIc, 44f);
                var cImg = cIc.AddComponent<Image>();
                cImg.sprite = VisualFactory.LoadUiSprite("icon_coin") ?? VisualFactory.CircleSprite;
                cImg.preserveAspect = true;
                var cTxt = CreateText(costRow, $"{VisualFactory.FormatNumber(cost)} ALTIN", 23, _save.Data.coins >= cost ? VisualFactory.WarmWhite : VisualFactory.Coral, true, true, TextAnchor.MiddleLeft);
                cTxt.resizeTextForBestFit = true;
                cTxt.resizeTextMinSize = 16;
                cTxt.resizeTextMaxSize = 23;
                AddFlexibleWidth(cTxt.gameObject);
            }

            // Upgrade Button
            var upgBtn = CreateChamferButton(upgBlock, req > 0 ? "YÜKSELT" : "MAKS", canUpg ? VisualFactory.PlayerHpGreen : new Color(0.28f, 0.32f, 0.40f, 1f), VisualFactory.WarmWhite, 28, canUpg ? "icon_up_arrow" : null, () =>
            {
                if (_save.TryUpgradeCard(f.id))
                {
                    _lastUpgradeFlash = true;
                    AudioManager.Instance?.PlayLevelUp();
                    OpenCardsModal();
                    _lastUpgradeFlash = false;
                }
            }, 34f);
            upgBtn.interactable = canUpg;
            AddLayoutWidth(upgBtn.gameObject, 240f);
            AddLayoutHeight(upgBtn.gameObject, 92f);

            // Bottom Divider Banner: SAVAŞÇI KOLEKSİYONU
            var divRow = CreateRow(_modalCard, 66f, 0f);
            var divHex = CreateHexBanner(divRow, "CollectionHeader", "SAVAŞÇI KOLEKSİYONU", VisualFactory.CopperBright, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 26, 62f, out _, out _, out _);
            AddLayoutWidth(divHex.gameObject, 560f);

            // Bottom Collectible Cards Strip (supports 6 Fighters cleanly with Rarity Borders + Original Portraits!)
            var shelfRow = CreateRow(_modalCard, 358f, 8f);
            foreach (var rf in GameCatalog.Fighters)
            {
                FighterConfig localF = rf;
                var rp = _save.GetProgress(rf.id);
                bool activeInsp = rf.id == _inspectedFighterId;
                bool equipped = rf.id == _save.Data.selectedFighterId;
                bool upgReady = _save.CanUpgrade(rf.id);
                var cardBtn = CreateCollectionCardTile(shelfRow, rf, rp?.level ?? 1, rp?.cards ?? 0, activeInsp, equipped, upgReady, () =>
                {
                    AudioManager.Instance?.PlayUiClick();
                    _inspectedFighterId = localF.id;
                    OpenCardsModal();
                });
                AddFlexibleWidth(cardBtn.gameObject);
            }
        }

        private void CreateCardStatTile(RectTransform parent, string iconName, string caption, string val, string subOrGain, Color accent, bool isGreenGain)
        {
            var box = CreateBorderedChamferPanel(parent, $"StatTile_{caption}", new Color(0.26f, 0.40f, 0.60f, 0.90f), VisualFactory.NavyDeep, 3f);
            AddFlexibleWidth(box.gameObject);
            var hl = box.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(12, 12, 10, 10);
            hl.spacing = 10;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childForceExpandWidth = false;

            var icGo = new GameObject("Ic");
            icGo.AddComponent<RectTransform>().SetParent(box, false);
            AddLayoutWidth(icGo, 54f);
            AddLayoutHeight(icGo, 54f);
            var icImg = icGo.AddComponent<Image>();
            icImg.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
            icImg.preserveAspect = true;

            var col = CreateColumn(box, 2f);
            AddFlexibleWidth(col.gameObject);

            var vRow = CreateRow(col, 42f, 6f);
            var vt = CreateText(vRow, val, 32, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            vt.resizeTextForBestFit = true;
            vt.resizeTextMinSize = 20;
            vt.resizeTextMaxSize = 32;
            AddFlexibleWidth(vt.gameObject);

            if (!string.IsNullOrEmpty(subOrGain) && subOrGain.StartsWith("+"))
            {
                var upGo = new GameObject("Up");
                upGo.AddComponent<RectTransform>().SetParent(vRow, false);
                AddLayoutWidth(upGo, 22f);
                AddLayoutHeight(upGo, 22f);
                var upImg = upGo.AddComponent<Image>();
                upImg.sprite = VisualFactory.LoadUiSprite("icon_up_arrow") ?? VisualFactory.CircleSprite;
                upImg.preserveAspect = true;
            }

            var cap = CreateText(col, !string.IsNullOrEmpty(subOrGain) ? $"{caption}  ({subOrGain})" : caption, 16,
                subOrGain.StartsWith("+") ? (isGreenGain ? VisualFactory.PlayerHpGreen : new Color(0.42f, 0.94f, 0.56f)) : VisualFactory.WarmMuted,
                true, false, TextAnchor.MiddleLeft);
            cap.resizeTextForBestFit = true;
            cap.resizeTextMinSize = 12;
            cap.resizeTextMaxSize = 16;
            AddLayoutHeight(cap.gameObject, 28f);
        }

        private void CreateCardSkillShowcase(RectTransform parent, string num, SkillId id, string skillName, string staticCd, Color accent)
        {
            var col = CreateColumn(parent, 8f);
            AddFlexibleWidth(col.gameObject);

            var tile = CreateBorderedChamferPanel(col, $"CardSk_{num}", accent, VisualFactory.NavyRecessed, 5f);
            AddLayoutHeight(tile.gameObject, 250f);

            var ic = CreateAspectImage(tile, "SkIcon", 12f);
            ic.sprite = SpriteArt2D.GetSkillIcon(id);

            // Top-Left Circular Key Badge
            var kGo = new GameObject("KeyBadge");
            var kRt = kGo.AddComponent<RectTransform>();
            kRt.SetParent(tile, false);
            kRt.anchorMin = new Vector2(0f, 1f);
            kRt.anchorMax = new Vector2(0f, 1f);
            kRt.pivot = new Vector2(0.5f, 0.5f);
            kRt.anchoredPosition = new Vector2(24f, -24f);
            kRt.sizeDelta = new Vector2(58f, 58f);
            var kd = kGo.AddComponent<Image>();
            kd.sprite = VisualFactory.CircleSprite;
            kd.color = accent;
            var kt = CreateText(kRt, num, 28, VisualFactory.WarmWhite, true, true);
            StretchFull(kt.rectTransform);

            // Top-Right Static Cooldown Info Pill (NO live combat countdown here!)
            var cdPill = CreateBorderedChamferPanel(tile, "StaticCd", accent, VisualFactory.NavyDeep, 3f);
            cdPill.anchorMin = new Vector2(1f, 1f);
            cdPill.anchorMax = new Vector2(1f, 1f);
            cdPill.pivot = new Vector2(1f, 1f);
            cdPill.anchoredPosition = new Vector2(-10f, -10f);
            cdPill.sizeDelta = new Vector2(106f, 38f);
            var cdT = CreateText(cdPill, staticCd, 18, VisualFactory.WarmWhite, true, true);
            StretchFull(cdT.rectTransform);

            CreateHexBanner(col, "CardSkName", skillName, new Color(0.28f, 0.44f, 0.66f), VisualFactory.NavyDeep, VisualFactory.WarmWhite, 23, 54f, out _, out _, out _);
        }

        private Button CreateCollectionCardTile(RectTransform parent, FighterConfig f, int lvl, int cards, bool inspected, bool equipped, bool canUpg, UnityEngine.Events.UnityAction onClick)
        {
            Color rarCol = GameCatalog.GetRarityColor(f.rarity);
            var frame = CreateBorderedChamferPanel(parent, $"Roster_{f.id}", inspected ? VisualFactory.WarmWhite : rarCol, Color.Lerp(VisualFactory.NavyDeep, rarCol, 0.16f), inspected ? 7f : 5f);
            var btn = frame.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            var vl = frame.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(8, 8, 8, 8);
            vl.spacing = 6;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            var artBay = CreateBorderedChamferPanel(frame, "ArtBay", Color.Lerp(VisualFactory.NavyElevated, rarCol, 0.35f), VisualFactory.NavyRecessed, 2f);
            AddLayoutHeight(artBay.gameObject, 224f);
            var pi = CreateAspectImage(artBay, "OrigPortrait", 6f);
            pi.sprite = VisualFactory.LoadFighterSprite(f.resourcePath);

            // Top-Right SV. X Badge
            var lvPill = CreateChamferPanelDirect(artBay, "LvlMini", rarCol);
            lvPill.anchorMin = new Vector2(1f, 1f);
            lvPill.anchorMax = new Vector2(1f, 1f);
            lvPill.pivot = new Vector2(1f, 1f);
            lvPill.anchoredPosition = new Vector2(-4f, -4f);
            lvPill.sizeDelta = new Vector2(66f, 32f);
            var lvt = CreateText(lvPill, $"SV. {lvl}", 15, VisualFactory.WarmWhite, true, true);
            StretchFull(lvt.rectTransform);

            // Top-Left Active Check or Upgrade Arrow
            if (equipped || canUpg)
            {
                var pip = CreateChamferPanelDirect(artBay, "Pip", equipped ? VisualFactory.PlayerHpGreen : VisualFactory.AmberPrimary);
                pip.anchorMin = new Vector2(0f, 1f);
                pip.anchorMax = new Vector2(0f, 1f);
                pip.pivot = new Vector2(0f, 1f);
                pip.anchoredPosition = new Vector2(4f, -4f);
                pip.sizeDelta = new Vector2(36f, 34f);
                var pIc = CreateAspectImage(pip, "PipIc", 6f);
                pIc.sprite = VisualFactory.LoadUiSprite(equipped ? "icon_check" : "icon_up_arrow") ?? VisualFactory.CircleSprite;
            }

            var nmBar = CreateBorderedChamferPanel(frame, "NameStrip", new Color(0.24f, 0.36f, 0.56f, 0.88f), VisualFactory.NavyDeep, 2f);
            AddLayoutHeight(nmBar.gameObject, 64f);
            var nm = CreateText(nmBar, f.displayName.ToUpper(), 19, inspected ? VisualFactory.AmberBright : VisualFactory.WarmWhite, true, true);
            nm.resizeTextForBestFit = true;
            nm.resizeTextMinSize = 13;
            nm.resizeTextMaxSize = 19;
            StretchFull(nm.rectTransform, 6f);

            int req = GameCatalog.GetCardsForNextLevel(lvl);
            var mTrack = CreateSolidPanel(frame, "MiniProg", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, VisualFactory.DarkInk);
            AddLayoutHeight(mTrack.gameObject, 16f);
            var mfGo = new GameObject("Fill");
            var mfRt = mfGo.AddComponent<RectTransform>();
            mfRt.SetParent(mTrack, false);
            StretchFull(mfRt, 3f);
            var mf = mfGo.AddComponent<Image>();
            mf.sprite = VisualFactory.GlossyBarSprite;
            mf.type = Image.Type.Filled;
            mf.fillMethod = Image.FillMethod.Horizontal;
            mf.fillAmount = req > 0 ? Mathf.Clamp01((float)cards / req) : 1f;
            mf.color = canUpg ? VisualFactory.PlayerHpGreen : rarCol;

            return btn;
        }

        // --- REF 11: POST-MATCH SUMMARY MODAL (Unified Broadcast Style for Defeat, Victory & Boss!) ---
        private void ShowPostMatchModal(MatchSummary s)
        {
            if (_fatalityCinemaObj != null) _fatalityCinemaObj.SetActive(false);
            if (_centerBannerRt != null) _centerBannerRt.gameObject.SetActive(false);
            ClearModal(false);

            // 1. Top Hexagonal Broadcast Header Banner
            string headerText = s.won ? (s.isBossStage ? "BOSS ZAFERİ!" : "ZAFER!") : "MAÇ SONU";
            Color headerBorder = s.won ? VisualFactory.AmberBright : VisualFactory.Coral;
            Color headerFill = s.won ? VisualFactory.CopperDark : VisualFactory.CoralDeep;
            CreateHexBanner(_modalCard, "MatchResultBanner", headerText, headerBorder, headerFill, VisualFactory.WarmWhite, 52, 118f, out _, out _, out _);

            // 2. Large Winner Original Portrait Showcase + Copper Nameplate Banner
            if (s.winnerConfig != null)
            {
                var winFrame = CreateBorderedChamferPanel(_modalCard, "WinnerStage", s.won ? VisualFactory.CopperBright : VisualFactory.Coral, s.won ? new Color(0.08f, 0.14f, 0.28f, 1f) : new Color(0.14f, 0.06f, 0.10f, 1f), 5f);
                AddLayoutHeight(winFrame.gameObject, s.won ? 484f : 500f);
                winFrame.gameObject.AddComponent<RectMask2D>();

                // Warm Spotlight Rays behind ORIGINAL winner sprite
                var sbGo = new GameObject("WinnerSunburst");
                var sbRt = sbGo.AddComponent<RectTransform>();
                sbRt.SetParent(winFrame, false);
                sbRt.anchorMin = new Vector2(0.5f, 0.5f);
                sbRt.anchorMax = new Vector2(0.5f, 0.5f);
                sbRt.sizeDelta = new Vector2(680f, 680f);
                var sbImg = sbGo.AddComponent<Image>();
                sbImg.sprite = VisualFactory.LoadUiSprite("ui_sunburst") ?? VisualFactory.CircleSprite;
                sbImg.color = s.won ? new Color(1.0f, 0.78f, 0.22f, 0.58f) : new Color(0.95f, 0.42f, 0.18f, 0.38f);
                sbImg.raycastTarget = false;
                _activeModalSunburst = sbRt;

                var wArt = CreateAspectImage(winFrame, "WinnerOrigArt", 22f);
                wArt.sprite = VisualFactory.LoadFighterSprite(s.winnerConfig.resourcePath);

                if (s.won)
                    _modalFxCoroutines.Add(StartCoroutine(SpawnVictoryConfettiRoutine(winFrame)));

                var winRibbon = CreateHexBanner(winFrame, "WinnerNameRibbon",
                    s.won ? $"{s.winnerConfig.displayName.ToUpper()} KAZANDI!" : s.winnerConfig.displayName.ToUpper(),
                    VisualFactory.CopperBright, VisualFactory.NavyDeep, VisualFactory.WarmWhite, 34, 78f, out _, out _, out _);
                winRibbon.anchorMin = new Vector2(0.08f, 0f);
                winRibbon.anchorMax = new Vector2(0.92f, 0f);
                winRibbon.pivot = new Vector2(0.5f, 0f);
                winRibbon.anchoredPosition = new Vector2(0f, 10f);
                winRibbon.sizeDelta = new Vector2(0f, 76f);
            }

            // 3. Defeat Remaining Enemy HP Row (Exact Concept 11: KALAN RAKİP CANI: [Coral Bar] %46)
            if (!s.won)
            {
                var remBox = CreateBorderedChamferPanel(_modalCard, "RemainingHpStrip", VisualFactory.Coral, VisualFactory.NavyPanel, 4f);
                AddLayoutHeight(remBox.gameObject, 84f);
                var rhl = remBox.gameObject.AddComponent<HorizontalLayoutGroup>();
                rhl.padding = new RectOffset(20, 20, 12, 12);
                rhl.spacing = 14;
                rhl.childAlignment = TextAnchor.MiddleCenter;
                rhl.childForceExpandWidth = false;

                var rLbl = CreateText(remBox, "KALAN RAKİP CANI:", 24, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
                AddLayoutWidth(rLbl.gameObject, 280f);

                var barCol = CreateColumn(remBox, 0f);
                AddFlexibleWidth(barCol.gameObject);
                CreateSimpleBar(barCol, 42f, VisualFactory.Coral, out Image remFill, out Text remInner, 20);
                remFill.fillAmount = Mathf.Clamp01(s.enemyRemainingHpPct / 100f);
                remInner.text = "";

                var pctTxt = CreateText(remBox, $"%{s.enemyRemainingHpPct}", 34, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleRight);
                AddLayoutWidth(pctTxt.gameObject, 108f);
            }

            // 4. 3 Equal Chamfered Stat Cards (ALTIN | KUPA | DUVAR ÇARPMASI with Cracked Wall Icon!)
            var rewardRow = CreateRow(_modalCard, 232f, 14f);
            string deltaStr = s.trophyDelta >= 0 ? $"+{s.trophyDelta}" : s.trophyDelta.ToString();
            CreatePostMatchStatCard(rewardRow, s.won ? "ÖDÜL ALTIN" : "TESELLİ ALTINI", "icon_coin", $"+{s.coinsEarned}", VisualFactory.AmberBright);
            CreatePostMatchStatCard(rewardRow, "KUPA", "icon_trophy", deltaStr, s.trophyDelta >= 0 ? VisualFactory.PlayerHpGreen : VisualFactory.Coral);
            CreatePostMatchStatCard(rewardRow, "DUVAR ÇARPMASI", "icon_wall_crack", $"{s.wallSlams}×", VisualFactory.Turquoise);

            // 5. Victory Chest Award Banner + X2 Bonus Button (if won!)
            if (s.awardedCrate.HasValue)
            {
                var c = GameCatalog.GetCrate(s.awardedCrate.Value);
                var crateBanner = CreateBorderedChamferPanel(_modalCard, "VictoryChestBanner", VisualFactory.CopperBright, VisualFactory.NavyPanel, 4f);
                AddLayoutHeight(crateBanner.gameObject, 118f);
                var chl = crateBanner.gameObject.AddComponent<HorizontalLayoutGroup>();
                chl.padding = new RectOffset(20, 20, 10, 10);
                chl.spacing = 16;
                chl.childAlignment = TextAnchor.MiddleCenter;

                var chGo = new GameObject("WonChestIcon");
                chGo.AddComponent<RectTransform>().SetParent(crateBanner, false);
                AddLayoutWidth(chGo, 92f);
                AddLayoutHeight(chGo, 92f);
                var chImg = chGo.AddComponent<Image>();
                chImg.sprite = SpriteArt2D.GetChestIcon(s.awardedCrate.Value);
                chImg.preserveAspect = true;

                var cCol = CreateColumn(crateBanner, 2f);
                AddFlexibleWidth(cCol.gameObject);
                var ck = CreateText(cCol, "ZAFER SANDIĞI KAZANDIN!", 21, VisualFactory.AmberBright, true, true, TextAnchor.MiddleLeft);
                AddLayoutHeight(ck.gameObject, 30f);
                var cn = CreateText(cCol, $"{c.displayName.ToUpper()} — LOBİDEN AÇ!", 24, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
                cn.resizeTextForBestFit = true;
                cn.resizeTextMinSize = 18;
                cn.resizeTextMaxSize = 24;
                AddLayoutHeight(cn.gameObject, 38f);
            }

            if (s.won)
            {
                bool claimedX2 = false;
                Button x2Btn = null;
                x2Btn = CreateChamferButton(_modalCard, $"X2 ÖDÜL AL (+{s.coinsEarned} ALTIN)", VisualFactory.PlayerHpGreen, VisualFactory.WarmWhite, 30, "icon_coin", () =>
                {
                    if (claimedX2) return;
                    claimedX2 = true;
                    _save.Data.coins += s.coinsEarned;
                    _save.Save();
                    AudioManager.Instance?.PlayLevelUp();
                    if (x2Btn != null)
                    {
                        x2Btn.interactable = false;
                        var t = x2Btn.GetComponentInChildren<Text>();
                        if (t != null) t.text = $"X2 ÖDÜL ALINDI (+{s.coinsEarned * 2} ALTIN)";
                    }
                }, 46f);
                AddLayoutHeight(x2Btn.gameObject, 108f);
            }

            // 6. Primary Amber CTA (SONRAKİ SEVİYE / TEKRAR DENE) + Secondary Navy-Steel (ANA MENÜ)
            string nextLbl = s.won ? $"SONRAKİ SEVİYE ({_save.Data.currentStage})" : "TEKRAR DENE";
            var againBtn = CreateChamferButton(_modalCard, nextLbl, VisualFactory.AmberPrimary, VisualFactory.WarmWhite, 40, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                OpenPreBattleSlotMachine();
            });
            AddLayoutHeight(againBtn.gameObject, 134f);

            var lobbyBtn = CreateChamferButton(_modalCard, "ANA MENÜ", VisualFactory.NavyElevated, VisualFactory.WarmWhite, 32, null, () =>
            {
                AudioManager.Instance?.PlayUiClick();
                _director.EnterLobbyShowcase();
                ShowLobby();
            });
            AddLayoutHeight(lobbyBtn.gameObject, 102f);
        }

        private void CreatePostMatchStatCard(RectTransform parent, string caption, string iconName, string val, Color valCol)
        {
            var box = CreateBorderedChamferPanel(parent, $"PMStat_{caption}", new Color(0.24f, 0.38f, 0.58f, 0.92f), VisualFactory.NavyPanel, 4f);
            AddFlexibleWidth(box.gameObject);
            var vl = box.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(10, 10, 14, 14);
            vl.spacing = 10;
            vl.childAlignment = TextAnchor.MiddleCenter;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            var lbl = CreateText(box, caption, 20, VisualFactory.WarmWhite, true, true);
            lbl.resizeTextForBestFit = true;
            lbl.resizeTextMinSize = 14;
            lbl.resizeTextMaxSize = 20;
            AddLayoutHeight(lbl.gameObject, 32f);

            var icGo = new GameObject("Ic");
            icGo.AddComponent<RectTransform>().SetParent(box, false);
            AddLayoutHeight(icGo, 88f);
            var icImg = icGo.AddComponent<Image>();
            icImg.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
            icImg.preserveAspect = true;

            var vt = CreateText(box, val, 46, valCol, true, true);
            vt.resizeTextForBestFit = true;
            vt.resizeTextMinSize = 28;
            vt.resizeTextMaxSize = 46;
            AddLayoutHeight(vt.gameObject, 58f);
        }

        // --- SHOP, CRATE REWARDS & ARENAS (Unified Broadcast Style — Zero Economy/Rule Changes!) ---
        private void OpenCrateModal(CrateType? directOpen, int slotIdx)
        {
            ClearModal(false);
            if (directOpen.HasValue)
            {
                var bundle = _save.OpenCrate(directOpen.Value, false, false, slotIdx);
                AudioManager.Instance?.PlayCrateWin();
                ShowCrateRewardBody(bundle);
                return;
            }

            BuildModalHeader("SANDIK MAĞAZASI");

            var pity = CreateBorderedChamferPanel(_modalCard, "Pity", VisualFactory.Copper, VisualFactory.NavyPanel, 3f);
            AddLayoutHeight(pity.gameObject, 58f);
            int eLeft = Mathf.Max(1, SaveManager.EpicPityLimit - _save.Data.pityEpic);
            int lLeft = Mathf.Max(1, SaveManager.LegendaryPityLimit - _save.Data.pityLegendary);
            var pt = CreateText(pity, $"Destansı+ Garanti: {eLeft} kart   •   Efsanevi+ Garanti: {lLeft} kart", 22, VisualFactory.AmberBright, true, true);
            StretchFull(pt.rectTransform);

            foreach (var c in GameCatalog.Crates)
            {
                CrateConfig localC = c;
                var box = CreateBorderedChamferPanel(_modalCard, $"Crate_{c.type}", Color.Lerp(VisualFactory.Copper, c.themeColor, 0.55f), VisualFactory.NavyPanel, 4f);
                AddLayoutHeight(box.gameObject, 224f);
                var hl = box.gameObject.AddComponent<HorizontalLayoutGroup>();
                hl.padding = new RectOffset(18, 18, 14, 14);
                hl.spacing = 18;
                hl.childAlignment = TextAnchor.MiddleCenter;

                var chGo = new GameObject("ChestArt");
                chGo.AddComponent<RectTransform>().SetParent(box, false);
                AddLayoutWidth(chGo, 156f);
                AddLayoutHeight(chGo, 156f);
                var chImg = chGo.AddComponent<Image>();
                chImg.sprite = SpriteArt2D.GetChestIcon(c.type);
                chImg.preserveAspect = true;

                var infoCol = CreateColumn(box, 8f);
                AddFlexibleWidth(infoCol.gameObject);
                var title = CreateText(infoCol, c.displayName.ToUpper(), 26, c.themeColor, true, true, TextAnchor.MiddleLeft);
                AddLayoutHeight(title.gameObject, 38f);
                var desc = CreateText(infoCol, $"{c.description}\nOran: S%{c.rarityWeights[0]:0} N%{c.rarityWeights[1]:0} D%{c.rarityWeights[2]:0} E%{c.rarityWeights[3]:0} M%{c.rarityWeights[4]:0}", 20, VisualFactory.WarmMuted, false, false, TextAnchor.MiddleLeft);
                AddLayoutHeight(desc.gameObject, 56f);

                var btnRow = CreateRow(infoCol, 76f, 12f);
                if (c.coinCost > 0)
                {
                    var b = CreateChamferButton(btnRow, $"AÇ ({c.coinCost})", VisualFactory.AmberPrimary, VisualFactory.WarmWhite, 26, "icon_coin", () =>
                    {
                        var res = _save.OpenCrate(localC.type, true, false);
                        AudioManager.Instance?.PlayCrateWin();
                        ClearModal(false);
                        ShowCrateRewardBody(res);
                    }, 38f);
                    b.interactable = _save.Data.coins >= c.coinCost;
                    AddFlexibleWidth(b.gameObject);
                }
                if (c.gemCost > 0)
                {
                    var b = CreateChamferButton(btnRow, $"AÇ ({c.gemCost})", VisualFactory.Violet, VisualFactory.WarmWhite, 26, "icon_gem", () =>
                    {
                        var res = _save.OpenCrate(localC.type, false, true);
                        AudioManager.Instance?.PlayCrateWin();
                        ClearModal(false);
                        ShowCrateRewardBody(res);
                    }, 38f);
                    b.interactable = _save.Data.gems >= c.gemCost;
                    AddFlexibleWidth(b.gameObject);
                }
            }
        }

        private void ShowCrateRewardBody(CrateRewardBundle bundle)
        {
            CreateHexBanner(_modalCard, "CrateBanner", $"{bundle.crate.displayName.ToUpper()} AÇILDI!", VisualFactory.AmberBright, VisualFactory.Violet, VisualFactory.WarmWhite, 34, 108f, out _, out _, out _);

            var chestRow = CreateRow(_modalCard, 286f, 16f);
            var openGo = new GameObject("OpenChestArt");
            openGo.AddComponent<RectTransform>().SetParent(chestRow, false);
            AddLayoutWidth(openGo, 276f);
            AddLayoutHeight(openGo, 276f);
            var openImg = openGo.AddComponent<Image>();
            openImg.sprite = VisualFactory.LoadUiSprite("chest_open") ?? SpriteArt2D.GetChestIcon(bundle.crate.type);
            openImg.preserveAspect = true;

            var curRow = CreateRow(_modalCard, 86f, 18f);
            var cBadge = CreateBroadcastResourcePill(curRow, "icon_coin", $"+{bundle.coins} ALTIN", VisualFactory.Copper, VisualFactory.NavyPanel);
            AddFlexibleWidth(cBadge.transform.parent.gameObject);
            if (bundle.gems > 0)
            {
                var gBadge = CreateBroadcastResourcePill(curRow, "icon_gem", $"+{bundle.gems} ELMAS", VisualFactory.Violet, VisualFactory.NavyPanel);
                AddFlexibleWidth(gBadge.transform.parent.gameObject);
            }

            var cardsRow = CreateRow(_modalCard, 356f, 16f);
            int maxShow = Mathf.Min(3, bundle.drops.Count);
            for (int i = 0; i < maxShow; i++)
            {
                var d = bundle.drops[i];
                Color rc = GameCatalog.GetRarityColor(d.fighter.rarity);
                var card = CreateBorderedChamferPanel(cardsRow, $"DropCard_{i}", rc, Color.Lerp(VisualFactory.NavyDeep, rc, 0.18f), 5f);
                AddFlexibleWidth(card.gameObject);
                var vl = card.gameObject.AddComponent<VerticalLayoutGroup>();
                vl.padding = new RectOffset(12, 12, 14, 14);
                vl.spacing = 8;
                vl.childForceExpandWidth = true;
                vl.childForceExpandHeight = false;

                var pGo = new GameObject("DropImg");
                pGo.AddComponent<RectTransform>().SetParent(card, false);
                AddLayoutHeight(pGo, 194f);
                var pi = pGo.AddComponent<Image>();
                pi.sprite = VisualFactory.LoadFighterSprite(d.fighter.resourcePath);
                pi.preserveAspect = true;

                var nm = CreateText(card, d.fighter.displayName.ToUpper(), 21, VisualFactory.WarmWhite, true, true);
                nm.resizeTextForBestFit = true;
                nm.resizeTextMinSize = 15;
                nm.resizeTextMaxSize = 21;
                AddLayoutHeight(nm.gameObject, 38f);

                var ribbon = CreateChamferPanelDirect(card, "AmtRibbon", VisualFactory.PlayerHpGreen);
                AddLayoutHeight(ribbon.gameObject, 50f);
                var amt = CreateText(ribbon, $"+{d.amount} KART", 26, VisualFactory.WarmWhite, true, true);
                StretchFull(amt.rectTransform);
            }

            CreateSimpleBar(_modalCard, 48f, VisualFactory.AmberPrimary, out Image pityFill, out Text pityTxt);
            pityFill.fillAmount = Mathf.Clamp01((float)_save.Data.pityLegendary / SaveManager.LegendaryPityLimit);
            pityTxt.text = $"Efsanevi Garanti Sayacı: {_save.Data.pityLegendary} / {SaveManager.LegendaryPityLimit}";

            var okBtn = CreateChamferButton(_modalCard, "TOPLA VE DEVAM ET!", VisualFactory.AmberPrimary, VisualFactory.WarmWhite, 36, "icon_check", () =>
            {
                AudioManager.Instance?.PlayUiClick();
                CloseModal();
            }, 46f);
            AddLayoutHeight(okBtn.gameObject, 122f);
        }

        private void OpenArenaModal()
        {
            ClearModal(false);
            BuildModalHeader("4 KAPALI ARENA");

            foreach (var a in GameCatalog.Arenas)
            {
                OctagonArenaConfig arena = a;
                bool selected = _save.Data.selectedArenaId == a.id;
                bool unlocked = _save.Data.trophies >= a.minTrophies;
                bool claimed = _save.Data.claimedArenas.Contains(a.id);

                var row = CreateBorderedChamferPanel(_modalCard, $"Arena_{a.id}", selected ? VisualFactory.Turquoise : VisualFactory.Copper, VisualFactory.NavyPanel, 4f);
                AddLayoutHeight(row.gameObject, 240f);
                var vl = row.gameObject.AddComponent<VerticalLayoutGroup>();
                vl.padding = new RectOffset(20, 20, 14, 14);
                vl.spacing = 10;
                vl.childForceExpandWidth = true;
                vl.childForceExpandHeight = false;

                var title = CreateText(row, $"ARENA {a.index}: {a.displayName.ToUpper()}  (Limit: SV.{a.levelCap})", 26, a.accentColor, true, true, TextAnchor.MiddleLeft);
                AddLayoutHeight(title.gameObject, 42f);
                var sub = CreateText(row, $"{a.subtitle}  •  Kupa: {a.minTrophies}  •  Ödül: +{a.rewardCoins} Altın, +{a.rewardGems} Elmas", 21, VisualFactory.WarmMuted, false, false, TextAnchor.MiddleLeft);
                AddLayoutHeight(sub.gameObject, 36f);

                var bRow = CreateRow(row, 88f, 14f);
                var pickBtn = CreateChamferButton(bRow, selected ? "AKTİF ARENA" : "BU ARENAYI SEÇ", selected ? VisualFactory.PlayerHpGreen : VisualFactory.TurquoiseDeep, VisualFactory.WarmWhite, 26, selected ? "icon_check" : "icon_trophy", () =>
                {
                    AudioManager.Instance?.PlayUiClick();
                    _save.Data.selectedArenaId = arena.id;
                    _save.Save();
                    _director.ApplySelectedArena();
                    OpenArenaModal();
                }, 40f);
                AddFlexibleWidth(pickBtn.gameObject);

                if (unlocked && !claimed)
                {
                    var claimBtn = CreateChamferButton(bRow, "ÖDÜLÜ AL!", VisualFactory.AmberPrimary, VisualFactory.WarmWhite, 26, null, () =>
                    {
                        _save.Data.coins += arena.rewardCoins;
                        _save.Data.gems += arena.rewardGems;
                        _save.Data.claimedArenas.Add(arena.id);
                        _save.Save();
                        OpenCrateModal(arena.rewardCrate, -1);
                    });
                    AddLayoutWidth(claimBtn.gameObject, 240f);
                }
            }
        }

        private IEnumerator SpawnVictoryConfettiRoutine(RectTransform container)
        {
            Color[] colors = { VisualFactory.AmberBright, VisualFactory.Turquoise, VisualFactory.PlayerHpGreen, VisualFactory.Coral, VisualFactory.WarmWhite };
            var pieces = new List<(RectTransform rt, Vector2 vel, float rotSpd)>();
            for (int i = 0; i < 22; i++)
            {
                var g = new GameObject($"Confetti_{i}");
                var rt = g.AddComponent<RectTransform>();
                rt.SetParent(container, false);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(Random.Range(12f, 20f), Random.Range(8f, 14f));
                rt.anchoredPosition = new Vector2(Random.Range(-420f, 420f), Random.Range(-180f, 240f));
                var img = g.AddComponent<Image>();
                img.color = colors[i % colors.Length];
                img.raycastTarget = false;
                pieces.Add((rt, new Vector2(Random.Range(-40f, 40f), Random.Range(-130f, -60f)), Random.Range(-210f, 210f)));
            }
            while (container != null && container.gameObject.activeInHierarchy)
            {
                float dt = Time.unscaledDeltaTime;
                for (int i = 0; i < pieces.Count; i++)
                {
                    var p = pieces[i];
                    if (p.rt == null) continue;
                    Vector2 pos = p.rt.anchoredPosition + p.vel * dt;
                    if (pos.y < -250f) { pos.y = 250f; pos.x = Random.Range(-430f, 430f); }
                    p.rt.anchoredPosition = pos;
                    p.rt.Rotate(0f, 0f, p.rotSpd * dt);
                }
                yield return null;
            }
        }

        // =====================================================================
        // 7. SHARED CHAMPIONSHIP BOXING BROADCAST UI COMPONENT FACTORY
        // =====================================================================
        private RectTransform CreateBorderedChamferPanel(RectTransform parent, string name, Color borderColor, Color innerColor, float borderPx = 4f)
        {
            var outer = new GameObject(name);
            var rt = outer.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            var oImg = outer.AddComponent<Image>();
            oImg.sprite = VisualFactory.ChamferPanelSprite;
            oImg.type = Image.Type.Sliced;
            oImg.color = borderColor;

            var inner = new GameObject("InnerFill");
            var irt = inner.AddComponent<RectTransform>();
            irt.SetParent(rt, false);
            StretchFull(irt, borderPx);
            var iLe = inner.AddComponent<LayoutElement>();
            iLe.ignoreLayout = true;
            var iImg = inner.AddComponent<Image>();
            iImg.sprite = VisualFactory.ChamferPanelSprite;
            iImg.type = Image.Type.Sliced;
            iImg.color = innerColor;
            iImg.raycastTarget = false;

            return rt;
        }

        private RectTransform CreateHexBanner(RectTransform parent, string name, string text, Color borderCol, Color fillCol, Color textCol, int fontSize, float height, out Image borderImg, out Image fillImg, out Text labelTxt)
        {
            var outer = new GameObject(name);
            var rt = outer.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            AddLayoutHeight(outer, height);
            borderImg = outer.AddComponent<Image>();
            borderImg.sprite = VisualFactory.ChamferBannerSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = borderCol;

            var inner = new GameObject("HexFill");
            var irt = inner.AddComponent<RectTransform>();
            irt.SetParent(rt, false);
            StretchFull(irt, 5f);
            fillImg = inner.AddComponent<Image>();
            fillImg.sprite = VisualFactory.ChamferBannerSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = fillCol;
            fillImg.raycastTarget = false;

            labelTxt = CreateText(irt, text, fontSize, textCol, true, true);
            labelTxt.resizeTextForBestFit = true;
            labelTxt.resizeTextMinSize = Mathf.Max(14, fontSize - 10);
            labelTxt.resizeTextMaxSize = fontSize;
            StretchFull(labelTxt.rectTransform, 14f);
            return rt;
        }

        private RectTransform CreateChamferPanelDirect(RectTransform parent, string name, Color color)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = VisualFactory.ChamferButtonSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            return rt;
        }

        private RectTransform CreateChamferPill(RectTransform parent, string name, Color bgCol, out Image bgImg, out Text txt, string label, int fontSize, float height)
        {
            var rt = CreateChamferPanelDirect(parent, name, bgCol);
            AddLayoutHeight(rt.gameObject, height);
            bgImg = rt.GetComponent<Image>();
            txt = CreateText(rt, label, fontSize, VisualFactory.WarmWhite, true, true);
            StretchFull(txt.rectTransform, 4f);
            return rt;
        }

        private RectTransform CreateSolidPanel(RectTransform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        private Image CreateAspectImage(RectTransform parent, string name, float pad)
        {
            var go = new GameObject(name);
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            StretchFull(rt, pad);
            var img = go.AddComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private Image CreateCircularPortrait(RectTransform parent, Color ringColor, float size)
        {
            var rootGo = new GameObject("CircularPortrait");
            var rootRt = rootGo.AddComponent<RectTransform>();
            rootRt.SetParent(parent, false);
            AddLayoutWidth(rootGo, size);
            AddLayoutHeight(rootGo, size);

            // Dark circle backdrop + Mask so original PNG fits cleanly inside circular ring without stretching!
            var maskGo = new GameObject("CircleMask");
            var maskRt = maskGo.AddComponent<RectTransform>();
            maskRt.SetParent(rootRt, false);
            StretchFull(maskRt, 6f);
            var maskImg = maskGo.AddComponent<Image>();
            maskImg.sprite = VisualFactory.LoadUiSprite("icon_portrait_mask") ?? VisualFactory.CircleSprite;
            maskImg.color = VisualFactory.NavyDeep;
            var mask = maskGo.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            var artGo = new GameObject("PortraitImg");
            var artRt = artGo.AddComponent<RectTransform>();
            artRt.SetParent(maskRt, false);
            StretchFull(artRt, 2f);
            var img = artGo.AddComponent<Image>();
            img.preserveAspect = true;
            img.color = Color.white;
            img.raycastTarget = false;

            // Crisp Glowing Turquoise / Coral Broadcast Ring Rim
            var ringGo = new GameObject("PortraitRing");
            var ringRt = ringGo.AddComponent<RectTransform>();
            ringRt.SetParent(rootRt, false);
            StretchFull(ringRt, 0f);
            var ringImg = ringGo.AddComponent<Image>();
            ringImg.sprite = VisualFactory.CircleRingSprite;
            ringImg.color = ringColor;
            ringImg.raycastTarget = false;

            return img;
        }

        private void CreateBroadcastHpBar(RectTransform parent, float height, Color borderCol, Color fillCol, out Image fill, out Image trail, out Text label)
        {
            var track = CreateBorderedChamferPanel(parent, "BroadcastHpTrack", borderCol, VisualFactory.DarkInk, 4f);
            AddLayoutHeight(track.gameObject, height);

            var trGo = new GameObject("HpTrail");
            var trRt = trGo.AddComponent<RectTransform>();
            trRt.SetParent(track, false);
            StretchFull(trRt, 6f);
            trail = trGo.AddComponent<Image>();
            trail.sprite = VisualFactory.GlossyBarSprite;
            trail.type = Image.Type.Filled;
            trail.fillMethod = Image.FillMethod.Horizontal;
            trail.color = new Color(1f, 0.90f, 0.48f, 0.94f);

            var fGo = new GameObject("HpFill");
            var fRt = fGo.AddComponent<RectTransform>();
            fRt.SetParent(track, false);
            StretchFull(fRt, 6f);
            fill = fGo.AddComponent<Image>();
            fill.sprite = VisualFactory.GlossyBarSprite;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.color = fillCol;

            label = CreateText(track, "415 / 415", 28, VisualFactory.WarmWhite, true, true);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 18;
            label.resizeTextMaxSize = 28;
            StretchFull(label.rectTransform, 8f);
        }

        private Text CreateBroadcastResourcePill(RectTransform parent, string iconName, string initial, Color borderCol, Color innerCol)
        {
            var pill = CreateBorderedChamferPanel(parent, $"ResPill_{iconName}", borderCol, innerCol, 3f);
            var hl = pill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(14, 14, 8, 8);
            hl.spacing = 10;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = true;

            var icGo = new GameObject("Icon");
            icGo.AddComponent<RectTransform>().SetParent(pill, false);
            AddLayoutWidth(icGo, 50f);
            var icImg = icGo.AddComponent<Image>();
            icImg.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
            icImg.preserveAspect = true;

            var val = CreateText(pill, initial, 32, VisualFactory.WarmWhite, true, true, TextAnchor.MiddleLeft);
            val.resizeTextForBestFit = true;
            val.resizeTextMinSize = 20;
            val.resizeTextMaxSize = 32;
            AddFlexibleWidth(val.gameObject);
            return val;
        }

        private Button CreateChamferButton(RectTransform parent, string label, Color bgColor, Color textColor, int fontSize, string iconName, UnityEngine.Events.UnityAction onClick, float iconSize = 44f)
        {
            var go = new GameObject($"Btn_{label}");
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = VisualFactory.ChamferButtonSprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;

            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.07f, 1.07f, 1.07f, 1f);
            colors.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            colors.disabledColor = new Color(0.68f, 0.70f, 0.74f, 0.88f);
            btn.colors = colors;

            var hl = go.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(16, 16, 8, 12);
            hl.spacing = 12;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;

            if (!string.IsNullOrEmpty(iconName))
            {
                Sprite sp = VisualFactory.LoadUiSprite(iconName);
                if (sp != null)
                {
                    var icGo = new GameObject("BtnIcon");
                    icGo.AddComponent<RectTransform>().SetParent(rt, false);
                    AddLayoutWidth(icGo, iconSize);
                    AddLayoutHeight(icGo, iconSize);
                    var icImg = icGo.AddComponent<Image>();
                    icImg.sprite = sp;
                    icImg.preserveAspect = true;
                    icImg.raycastTarget = false;
                }
            }

            var txt = CreateText(rt, label, fontSize, textColor, true, true);
            txt.resizeTextForBestFit = true;
            txt.resizeTextMinSize = Mathf.Max(15, fontSize - 10);
            txt.resizeTextMaxSize = fontSize;
            AddLayoutHeight(txt.gameObject, fontSize + 20f);
            return btn;
        }

        private Button CreateDualLinePrimaryButton(RectTransform parent, string title, string subtitle, Color bgColor, string iconName, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject($"DualBtn_{title}");
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = VisualFactory.ChamferButtonSprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;

            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            var hl = go.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(28, 28, 10, 16);
            hl.spacing = 18;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childForceExpandWidth = false;

            if (!string.IsNullOrEmpty(iconName))
            {
                var icGo = new GameObject("Icon");
                icGo.AddComponent<RectTransform>().SetParent(rt, false);
                AddLayoutWidth(icGo, 74f);
                AddLayoutHeight(icGo, 74f);
                var icImg = icGo.AddComponent<Image>();
                icImg.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;
            }

            var col = CreateColumn(rt, 2f);
            var t1 = CreateText(col, title, 40, VisualFactory.WarmWhite, true, true);
            AddLayoutHeight(t1.gameObject, 52f);
            var t2 = CreateText(col, subtitle, 24, new Color(1f, 0.95f, 0.78f), true, true);
            AddLayoutHeight(t2.gameObject, 34f);
            return btn;
        }

        private Button CreateChamferIconButton(RectTransform parent, string iconName, Color borderCol, Color innerCol, UnityEngine.Events.UnityAction onClick)
        {
            var rt = CreateBorderedChamferPanel(parent, $"IconBtn_{iconName}", borderCol, innerCol, 4f);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            var ic = CreateAspectImage(rt, "Icon", 16f);
            ic.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
            return btn;
        }

        private Button CreateBroadcastNavTab(RectTransform parent, string label, string iconName, Color borderCol, Color innerCol, bool activeHighlight, UnityEngine.Events.UnityAction onClick, out GameObject badgeObj, out Text badgeTxt)
        {
            var rt = CreateBorderedChamferPanel(parent, $"Nav_{label}", borderCol, innerCol, activeHighlight ? 5f : 3f);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            var vl = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(8, 8, 14, 14);
            vl.spacing = 6;
            vl.childAlignment = TextAnchor.MiddleCenter;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            var icGo = new GameObject("NavIcon");
            icGo.AddComponent<RectTransform>().SetParent(rt, false);
            AddLayoutHeight(icGo, 80f);
            var icImg = icGo.AddComponent<Image>();
            icImg.sprite = VisualFactory.LoadUiSprite(iconName) ?? VisualFactory.CircleSprite;
            icImg.preserveAspect = true;
            icImg.raycastTarget = false;

            var lbl = CreateText(rt, label, 22, activeHighlight ? VisualFactory.WarmWhite : new Color(0.86f, 0.90f, 0.96f), true, true);
            AddLayoutHeight(lbl.gameObject, 32f);

            var bGo = new GameObject("Badge");
            var bRt = bGo.AddComponent<RectTransform>();
            bRt.SetParent(rt, false);
            bRt.anchorMin = new Vector2(1f, 1f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.pivot = new Vector2(1f, 1f);
            bRt.anchoredPosition = new Vector2(-6f, -6f);
            bRt.sizeDelta = new Vector2(58f, 42f);
            var bLe = bGo.AddComponent<LayoutElement>();
            bLe.ignoreLayout = true;
            var bImg = bGo.AddComponent<Image>();
            bImg.sprite = VisualFactory.ChamferButtonSprite;
            bImg.type = Image.Type.Sliced;
            bImg.color = VisualFactory.PlayerHpGreen;
            badgeTxt = CreateText(bRt, "+1", 21, VisualFactory.WarmWhite, true, true);
            StretchFull(badgeTxt.rectTransform);
            badgeObj = bGo;
            badgeObj.SetActive(false);

            return btn;
        }

        private RectTransform CreateRow(RectTransform parent, float height, float spacing)
        {
            var go = new GameObject("Row");
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            AddLayoutHeight(go, height);
            var hl = go.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = true;
            return rt;
        }

        private RectTransform CreateColumn(RectTransform parent, float spacing)
        {
            var go = new GameObject("Col");
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            var vl = go.AddComponent<VerticalLayoutGroup>();
            vl.spacing = spacing;
            vl.childAlignment = TextAnchor.MiddleCenter;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;
            return rt;
        }

        private void CreateSimpleBar(RectTransform parent, float height, Color fillColor, out Image fill, out Text label, int fontSize = 23)
        {
            var bg = CreateBorderedChamferPanel(parent, "BarTrack", new Color(0.22f, 0.34f, 0.52f, 0.90f), VisualFactory.DarkInk, 3f);
            AddLayoutHeight(bg.gameObject, height);

            var fGo = new GameObject("BarFill");
            var fRt = fGo.AddComponent<RectTransform>();
            fRt.SetParent(bg, false);
            StretchFull(fRt, 5f);
            fill = fGo.AddComponent<Image>();
            fill.sprite = VisualFactory.GlossyBarSprite;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.color = fillColor;

            label = CreateText(bg, "", fontSize, VisualFactory.WarmWhite, true, true);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 14;
            label.resizeTextMaxSize = fontSize;
            StretchFull(label.rectTransform, 8f);
        }

        private Text CreateText(RectTransform parent, string content, int size, Color color, bool bold, bool outline, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Text");
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.text = content;
            return VisualFactory.StyleText(txt, size, color, bold, outline, align);
        }

        private void StretchFull(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        private void AddLayoutWidth(GameObject go, float width)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.minWidth = width;
        }

        private void AddLayoutHeight(GameObject go, float height)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;
        }

        private void AddFlexibleWidth(GameObject go)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.flexibleWidth = 1f;
        }
    }
}
