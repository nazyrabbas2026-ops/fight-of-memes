using System.Collections.Generic;
using UnityEngine;

namespace MemeClash.Core
{
    /// <summary>
    /// Balanced 4-Channel Mortal Kombat × Viral Meme Audio Mixer:
    /// 1. _announcer (Highest priority — MK Round 1/2/Final, Finish Him!, Fatality!, Toasty!; never stacks!)
    /// 2. _voice     (Single-slot priority character voices — stops old voice or defers during announcer so voices NEVER clash!)
    /// 3. _sfx       (Rate-limited combat impacts & UI SFX so multi-hit barrages never clip or distort!)
    /// 4. _bgm       (4 distinct rotating Mortal Kombat-style 90s arcade synth fight loops with smooth auto-ducking!)
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _sfx;
        private AudioSource _stinger;
        private AudioSource _voice;
        private AudioSource _announcer;
        private AudioSource _bgm;

        private bool _sfxOn = true;
        private bool _musicOn = true;
        private int _currentVoicePriority;
        private float _lastLowVoiceTime = -10f;
        private int _lastTrackIdx = -1;
        private float _bgmTargetVol = 0.24f;
        private readonly Dictionary<string, float> _sfxCooldowns = new Dictionary<string, float>();

        // Real Viral Meme WAV Clips (Resources/Audio/)
        private AudioClip _voiceHitTheRoad;
        private AudioClip _voicePrivateProperty;
        private AudioClip _voiceBonk;
        private AudioClip _voiceDogeUlt;
        private AudioClip _voiceDogeOra;
        private AudioClip _sfxVineBoom;
        private AudioClip _voiceCaylarUlt;
        private AudioClip _voiceCaylarShort;
        private AudioClip _sfxRespawnBell;
        private AudioClip _voiceGebesBana;
        private AudioClip _voiceGebesUlt;
        private AudioClip _voiceOglumShort;
        private AudioClip _voiceOglumUlt;
        private AudioClip _sfxBroomBonk;
        private AudioClip _voiceArifElements;
        private AudioClip _voiceArifUfo;
        private AudioClip _voiceKo;

        // Real Mortal Kombat Announcer WAV Clips (Resources/Audio/)
        private AudioClip _mkRound1;
        private AudioClip _mkRound2;
        private AudioClip _mkFinalRound;
        private AudioClip _mkFinishHim;
        private AudioClip _mkFatality;
        private AudioClip _mkToasty;

        // Deep-Bass Cinematic Fatality Edition Ultimate Voices & Mastered Arcade Combat/Victory SFX
        private AudioClip _fatalityUltRoadUncle;
        private AudioClip _fatalityUltSwoleDoge;
        private AudioClip _fatalityUltCayciReis;
        private AudioClip _fatalityUltGebes;
        private AudioClip _fatalityUltOglum;
        private AudioClip _fatalityUltArif;
        private AudioClip _sfxVictoryFanfare;
        private AudioClip _sfxDefeatSting;
        private AudioClip _sfxSwingMelee;
        private AudioClip _sfxSwingThrow;
        private AudioClip _sfxWhiffMiss;
        private AudioClip _sfxBloodHit;
        private AudioClip _sfxFatalityDark;
        private AudioClip _sfxLevelUp;

        // Procedural PCM Arcade SFX & 4 Rotating MK-Style Fight Tracks
        private AudioClip _uiClick;
        private AudioClip _hitLight;
        private AudioClip _hitHeavy;
        private AudioClip _crit;
        private AudioClip _bonkWood;
        private AudioClip _ricochet;
        private AudioClip _wallSlam;
        private AudioClip _truckHorn;
        private AudioClip _skillCast;
        private AudioClip _ultimate;
        private AudioClip _koGong;
        private AudioClip _slotTick;
        private AudioClip _countBeep;
        private AudioClip _crateWin;
        private AudioClip _victory;
        private AudioClip _defeat;
        private AudioClip[] _fightTracks;

        private const int SampleRate = 44100;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.playOnAwake = false;

            _stinger = gameObject.AddComponent<AudioSource>();
            _stinger.playOnAwake = false;

            _voice = gameObject.AddComponent<AudioSource>();
            _voice.playOnAwake = false;

            _announcer = gameObject.AddComponent<AudioSource>();
            _announcer.playOnAwake = false;

            _bgm = gameObject.AddComponent<AudioSource>();
            _bgm.playOnAwake = false;
            _bgm.loop = true;
            _bgm.volume = _bgmTargetVol;

            LoadVoiceClips();
            BuildAllClips();
        }

        private void Update()
        {
            // Smooth dynamic auto-ducking: BGM drops gently under Announcer, Character Voices & Stingers!
            if (_bgm != null && _bgm.isPlaying)
            {
                bool speaking = (_announcer != null && _announcer.isPlaying)
                    || (_voice != null && _voice.isPlaying)
                    || (_stinger != null && _stinger.isPlaying);
                float desired = speaking ? 0.08f : _bgmTargetVol;
                _bgm.volume = Mathf.Lerp(_bgm.volume, desired, Mathf.Clamp01(Time.unscaledDeltaTime * 11f));
            }
            if (_voice != null && !_voice.isPlaying)
                _currentVoicePriority = 0;
        }

        private void LoadVoiceClips()
        {
            _voiceHitTheRoad = Resources.Load<AudioClip>("Audio/hit_the_road_dude");
            _voicePrivateProperty = Resources.Load<AudioClip>("Audio/private_property");
            _voiceBonk = Resources.Load<AudioClip>("Audio/bonk_voice");
            _voiceDogeUlt = Resources.Load<AudioClip>("Audio/doge_ult_voice");
            _voiceDogeOra = Resources.Load<AudioClip>("Audio/doge_ora");
            _sfxVineBoom = Resources.Load<AudioClip>("Audio/vine_boom");
            _voiceCaylarUlt = Resources.Load<AudioClip>("Audio/cayci_caylar_ult");
            _voiceCaylarShort = Resources.Load<AudioClip>("Audio/cayci_caylar_short");
            _sfxRespawnBell = Resources.Load<AudioClip>("Audio/cayci_respawn_bell");
            _voiceGebesBana = Resources.Load<AudioClip>("Audio/gebes_bana_anlat");
            _voiceGebesUlt = Resources.Load<AudioClip>("Audio/gebes_ult");
            _voiceOglumShort = Resources.Load<AudioClip>("Audio/oglum_bak_git_short");
            _voiceOglumUlt = Resources.Load<AudioClip>("Audio/oglum_bak_git_ult");
            _sfxBroomBonk = Resources.Load<AudioClip>("Audio/sfx_broom_bonk");
            _voiceArifElements = Resources.Load<AudioClip>("Audio/arif_4_element");
            _voiceArifUfo = Resources.Load<AudioClip>("Audio/arif_bir_cisim");
            _voiceKo = Resources.Load<AudioClip>("Audio/ko_announcer");

            _mkRound1 = Resources.Load<AudioClip>("Audio/mk_round1");
            _mkRound2 = Resources.Load<AudioClip>("Audio/mk_round2");
            _mkFinalRound = Resources.Load<AudioClip>("Audio/mk_final_round");
            _mkFinishHim = Resources.Load<AudioClip>("Audio/mk_finish_him");
            _mkFatality = Resources.Load<AudioClip>("Audio/mk_fatality");
            _mkToasty = Resources.Load<AudioClip>("Audio/mk_toasty");

            _fatalityUltRoadUncle = Resources.Load<AudioClip>("Audio/fatality_ult_road_uncle");
            _fatalityUltSwoleDoge = Resources.Load<AudioClip>("Audio/fatality_ult_swole_doge");
            _fatalityUltCayciReis = Resources.Load<AudioClip>("Audio/fatality_ult_cayci_reis");
            _fatalityUltGebes = Resources.Load<AudioClip>("Audio/fatality_ult_gebes_kaplumbaga");
            _fatalityUltOglum = Resources.Load<AudioClip>("Audio/fatality_ult_oglum_bak_git");
            _fatalityUltArif = Resources.Load<AudioClip>("Audio/fatality_ult_arif_isik");
            _sfxVictoryFanfare = Resources.Load<AudioClip>("Audio/sfx_victory_fanfare");
            _sfxDefeatSting = Resources.Load<AudioClip>("Audio/sfx_defeat_sting");
            _sfxSwingMelee = Resources.Load<AudioClip>("Audio/sfx_swing_melee");
            _sfxSwingThrow = Resources.Load<AudioClip>("Audio/sfx_swing_throw");
            _sfxWhiffMiss = Resources.Load<AudioClip>("Audio/sfx_whiff_miss");
            _sfxBloodHit = Resources.Load<AudioClip>("Audio/sfx_blood_hit");
            _sfxFatalityDark = Resources.Load<AudioClip>("Audio/sfx_fatality_dark");
            _sfxLevelUp = Resources.Load<AudioClip>("Audio/sfx_level_up");

            // Load our 4 Studio-Mastered 90s Techno Syndrome-Inspired MK Fight Tracks!
            var loadedTracks = new List<AudioClip>();
            for (int i = 1; i <= 4; i++)
            {
                var tr = Resources.Load<AudioClip>($"Audio/bgm_mk_{i}");
                if (tr != null) loadedTracks.Add(tr);
            }
            if (loadedTracks.Count > 0) _fightTracks = loadedTracks.ToArray();
        }

        public void SetSettings(bool sfx, bool music)
        {
            _sfxOn = sfx;
            _musicOn = music;
            if (!_musicOn && _bgm != null && _bgm.isPlaying) _bgm.Stop();
        }

        /// <summary>Picks a DIFFERENT Mortal Kombat-inspired arcade synth fight track for every single match!</summary>
        public void StartArenaMusic()
        {
            if (!_musicOn || _bgm == null || _fightTracks == null || _fightTracks.Length == 0) return;
            int idx = Random.Range(0, _fightTracks.Length);
            if (_fightTracks.Length > 1 && idx == _lastTrackIdx)
                idx = (idx + 1) % _fightTracks.Length;
            _lastTrackIdx = idx;

            _bgm.Stop();
            _bgm.clip = _fightTracks[idx];
            _bgm.volume = _bgmTargetVol;
            _bgm.Play();
        }

        public void StopMusic()
        {
            if (_bgm != null && _bgm.isPlaying) _bgm.Stop();
        }

        private void Play(AudioClip clip, float vol = 0.65f, float pitchJitter = 0.05f, string rateKey = null, float minGap = 0.075f)
        {
            if (!_sfxOn || clip == null || _sfx == null) return;
            if (!string.IsNullOrEmpty(rateKey))
            {
                float now = Time.unscaledTime;
                if (_sfxCooldowns.TryGetValue(rateKey, out float last) && (now - last) < minGap)
                    return;
                _sfxCooldowns[rateKey] = now;
            }
            // Gently lower SFX while Announcer or Character Voice speaks so voices NEVER get muddied!
            float mult = (_announcer != null && _announcer.isPlaying) ? 0.45f
                : ((_voice != null && _voice.isPlaying) ? 0.68f : 1.0f);
            _sfx.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            _sfx.PlayOneShot(clip, vol * mult);
        }

        /// <summary>Dedicated single-slot Stinger bus (Vine Boom, Toasty, Undertaker Bell) — NEVER stacks on itself!</summary>
        private void PlayStinger(AudioClip clip, float vol = 0.88f, bool stopVoice = false)
        {
            if (!_sfxOn || clip == null || _stinger == null) return;
            if (!stopVoice && _announcer != null && _announcer.isPlaying) return;
            if (stopVoice && _voice != null && _voice.isPlaying)
            {
                _voice.Stop();
                _currentVoicePriority = 0;
            }
            _stinger.Stop();
            _stinger.pitch = 1f;
            _stinger.volume = vol;
            _stinger.clip = clip;
            _stinger.Play();
        }

        /// <summary>Strict single-channel priority character voice playback — ZERO overlapping voices!</summary>
        private void PlayVoice(AudioClip clip, float vol = 0.92f, int priority = 1)
        {
            if (!_sfxOn || clip == null || _voice == null) return;
            if (_announcer != null && _announcer.isPlaying) return;
            if (priority <= 1)
            {
                // Keep at least 0.95s quiet gap between casual Skill 1 callouts!
                if (_voice.isPlaying || (Time.unscaledTime - _lastLowVoiceTime) < 0.95f) return;
                _lastLowVoiceTime = Time.unscaledTime;
            }
            else if (_voice.isPlaying && priority < _currentVoicePriority)
            {
                return;
            }

            _voice.Stop();
            _voice.pitch = 1f;
            _voice.volume = vol;
            _voice.clip = clip;
            _voice.Play();
            _currentVoicePriority = priority;
        }

        /// <summary>Highest-priority Mortal Kombat Announcer channel — clears overlapping voices & stingers cleanly!</summary>
        private void PlayAnnouncer(AudioClip clip, float vol = 0.96f, bool stopVoice = true)
        {
            if (!_sfxOn || clip == null || _announcer == null) return;
            if (stopVoice)
            {
                if (_voice != null && _voice.isPlaying) { _voice.Stop(); _currentVoicePriority = 0; }
                if (_stinger != null && _stinger.isPlaying) _stinger.Stop();
            }
            _announcer.Stop();
            _announcer.pitch = 1f;
            _announcer.volume = vol;
            _announcer.clip = clip;
            _announcer.Play();
        }

        // --- MORTAL KOMBAT ANNOUNCER TRIGGERS (ZERO SIMULTANEOUS OVERLAPPING GONG!) ---
        public void PlayMkRound(int roundNum)
        {
            if (roundNum <= 1) PlayAnnouncer(_mkRound1 ?? _countBeep, 0.94f, true);
            else if (roundNum == 2) PlayAnnouncer(_mkRound2 ?? _mkRound1, 0.94f, true);
            else PlayAnnouncer(_mkFinalRound ?? _mkRound2, 0.96f, true);
        }
        public void PlayMkFinishHim() => PlayAnnouncer(_mkFinishHim, 1.0f, true);
        public void PlayMkFatality() => PlayAnnouncer(_mkFatality ?? _voiceKo, 1.0f, true);
        public void PlayMkToasty() => PlayStinger(_mkToasty, 0.94f, false);

        // --- COMBAT & UI SFX ---
        public void PlayUiClick() => Play(_uiClick, 0.45f, 0.04f, "ui", 0.05f);
        public void PlayHit(bool heavy) => Play(heavy ? _hitHeavy : _hitLight, heavy ? 0.65f : 0.48f, 0.08f, "hit", 0.085f);
        public void PlayCrit() => Play(_crit, 0.72f, 0.05f, "crit", 0.10f);
        public void PlayBonk() => Play(_voiceBonk ?? _bonkWood, 0.76f, 0.05f, "bonk", 0.12f);
        public void PlayBroomBonk() => Play(_sfxBroomBonk ?? _voiceBonk ?? _bonkWood, 0.80f, 0.06f, "broom", 0.09f);
        public void PlayRicochet() => Play(_ricochet, 0.44f, 0.09f, "ric", 0.09f);
        public void PlayWallSlam() => Play(_wallSlam, 0.76f, 0.04f, "slam", 0.16f);
        public void PlayTruckHorn() => Play(_truckHorn, 0.42f, 0.02f, "horn", 0.45f);
        public void PlaySkillCast() => Play(_skillCast, 0.50f, 0.05f, "cast", 0.09f);
        public void PlaySwingMelee() => Play(_sfxSwingMelee ?? _skillCast, 0.62f, 0.08f, "swing_m", 0.08f);
        public void PlaySwingThrow() => Play(_sfxSwingThrow ?? _skillCast, 0.62f, 0.08f, "swing_t", 0.08f);
        public void PlayWhiff() => Play(_sfxWhiffMiss ?? _uiClick, 0.58f, 0.07f, "whiff", 0.11f);
        public void PlayBloodHit() => Play(_sfxBloodHit ?? _hitHeavy, 0.62f, 0.07f, "blood", 0.085f);
        public void PlayLevelUp() => PlayStinger(_sfxLevelUp ?? _crateWin, 0.86f, false);
        public void PlayFatalityDarkness()
        {
            if (_bgm != null && _bgm.isPlaying) _bgm.volume = 0.04f;
            PlayStinger(_sfxFatalityDark ?? _koGong, 0.94f, true);
        }
        public void PlayDeepFatalityUltVoice(string killerId)
        {
            AudioClip clip;
            switch (killerId)
            {
                case "road_uncle": clip = _fatalityUltRoadUncle ?? _voiceHitTheRoad; break;
                case "swole_doge": clip = _fatalityUltSwoleDoge ?? _voiceDogeOra; break;
                case "cayci_reis": clip = _fatalityUltCayciReis ?? _voiceCaylarUlt; break;
                case "oglum_bak_git": clip = _fatalityUltOglum ?? _voiceOglumUlt ?? _voiceOglumShort; break;
                case "arif_isik": clip = _fatalityUltArif ?? _voiceArifUfo ?? _voiceArifElements; break;
                default: clip = _fatalityUltGebes ?? _voiceGebesUlt; break;
            }
            if (!_sfxOn || clip == null || _voice == null) return;
            _voice.Stop();
            _voice.pitch = 1.0f;
            _voice.volume = 1.0f;
            _voice.clip = clip;
            _voice.Play();
            _currentVoicePriority = 4;
        }
        public void PlayLobbyFighterQuote(string fighterId)
        {
            switch (fighterId)
            {
                case "road_uncle": PlayVoice(_voiceHitTheRoad, 0.92f, 3); break;
                case "swole_doge": PlayVoice(_voiceDogeUlt, 0.92f, 3); break;
                case "cayci_reis": PlayVoice(_voiceCaylarUlt, 0.92f, 3); break;
                case "oglum_bak_git": PlayVoice(_voiceOglumShort ?? _voiceOglumUlt, 0.96f, 3); break;
                case "arif_isik": PlayVoice(_voiceArifElements ?? _voiceArifUfo, 0.98f, 3); break;
                default: PlayVoice(_voiceGebesBana, 0.96f, 3); break;
            }
        }
        public void PlayTelegraphLock() => Play(_countBeep, 0.44f, 0.04f, "tele", 0.24f);
        public void PlayUltimate() => Play(_ultimate, 0.60f, 0.02f, "ult", 0.30f);
        public void PlaySlotTick() => Play(_slotTick, 0.45f, 0.08f, "slot", 0.04f);
        public void PlayCountdown(bool go) => Play(go ? _crit : _countBeep, go ? 0.64f : 0.48f, 0f);
        public void PlayCrateWin() => PlayStinger(_sfxLevelUp ?? _crateWin, 0.84f, false);
        public void PlayVictory() => PlayStinger(_sfxVictoryFanfare ?? _victory, 0.94f, false);
        public void PlayDefeat() => PlayStinger(_sfxDefeatSting ?? _defeat, 0.90f, false);

        // --- CHARACTER MEME VOICES (CLEAN SINGLE-CLIP TRIGGERS, ZERO OVERLAP!) ---
        public void PlayHitTheRoadUltimate() => PlayVoice(_voiceHitTheRoad, 0.96f, 3);
        public void PlayShoveBlast() => Play(_hitHeavy, 0.64f, 0.06f, "shove", 0.10f);
        public void PlayPrivatePropertyShout() => PlayVoice(_voicePrivateProperty, 0.84f, 1);
        public void PlayWhatTheDogDoin() => PlayVoice(_voiceDogeUlt, 0.96f, 3);
        public void PlayDogeOraBarrage() => PlayVoice(_voiceDogeOra, 0.92f, 3);
        public void PlayVineBoom() => PlayStinger(_sfxVineBoom ?? _hitHeavy, 0.82f, false);
        public void PlayCaylarUltimate() => PlayVoice(_voiceCaylarUlt, 0.96f, 3);
        public void PlayCaylarShort() => PlayVoice(_voiceCaylarShort, 0.84f, 1);
        public void PlayTeaSplash() => Play(_ricochet, 0.46f, 0.14f, "tea", 0.10f);
        public void PlayCayciRespawn() => PlayStinger(_sfxRespawnBell ?? _koGong, 0.94f, true);
        public void PlayGebesBanaAnlat() => PlayVoice(_voiceGebesBana, 1.0f, 2);
        public void PlayGebesUlt() => PlayVoice(_voiceGebesUlt, 1.0f, 3);
        public void PlayOglumBakGitShort() => PlayVoice(_voiceOglumShort, 0.96f, 2);
        public void PlayOglumBakGitUlt() => PlayVoice(_voiceOglumUlt ?? _voiceOglumShort, 1.0f, 3);
        public void PlayArifElements() => PlayVoice(_voiceArifElements, 0.96f, 2);
        public void PlayArifUfoUlt() => PlayVoice(_voiceArifUfo ?? _voiceArifElements, 1.0f, 3);
        public void PlayTurtleSmash() => PlayStinger(_sfxVineBoom ?? _wallSlam, 0.84f, false);
        public void PlayKoBlast() => PlayAnnouncer(_voiceKo ?? _koGong, 0.92f, true);

        private void BuildAllClips()
        {
            _uiClick = CreateSweep("ui_click", 0.055f, 560f, 820f, 0.35f, false);
            _hitLight = CreateImpact("hit_light", 0.09f, 220f, 65f, 0.25f);
            _hitHeavy = CreateImpact("hit_heavy", 0.16f, 165f, 42f, 0.45f);
            _crit = CreateCrit("crit", 0.22f);
            _bonkWood = CreateBonkWood("bonk_wood", 0.24f);
            _ricochet = CreateSweep("ricochet", 0.11f, 720f, 1480f, 0.42f, false);
            _wallSlam = CreateWallSlam("wall_slam", 0.32f);
            _truckHorn = CreateTruckHorn("truck_horn", 0.44f);
            _skillCast = CreateSweep("skill_cast", 0.14f, 380f, 760f, 0.40f, false);
            _ultimate = CreateSweep("ultimate", 0.30f, 190f, 1140f, 0.46f, true);
            _koGong = CreateKoGong("ko_gong", 0.65f);
            _slotTick = CreateSweep("slot_tick", 0.04f, 660f, 920f, 0.30f, false);
            _countBeep = CreateSweep("count_beep", 0.10f, 520f, 520f, 0.38f, false);
            _crateWin = CreateArpeggio("crate_win", new[] { 523f, 659f, 784f, 1046f, 1318f }, 0.085f);
            _victory = CreateArpeggio("victory", new[] { 523f, 659f, 784f, 1046f }, 0.11f);
            _defeat = CreateArpeggio("defeat", new[] { 392f, 349f, 311f, 247f }, 0.14f);

            // Fallback procedural tracks ONLY if Resources/Audio/bgm_mk_1..4 weren't loaded
            if (_fightTracks == null || _fightTracks.Length == 0)
            _fightTracks = new[]
            {
                // Track 0: Techno Kombat Anthem (A-minor 140 BPM driving 90s rave synth!)
                CreateMkFightTrack("mk_bgm_techno", 140f,
                    new[] { 110f, 110f, 130.8f, 110f, 146.8f, 110f, 164.8f, 146.8f, 130.8f, 130.8f, 164.8f, 130.8f, 98f, 98f, 130.8f, 123.5f },
                    new[] { 440f, 0f, 523.3f, 440f, 587.3f, 0f, 659.3f, 587.3f, 523.3f, 0f, 659.3f, 523.3f, 392f, 493.9f, 440f, 0f }),
                // Track 1: Outworld Pit Rush (E-Phrygian 134 BPM dark aggressive riff!)
                CreateMkFightTrack("mk_bgm_outworld", 134f,
                    new[] { 82.4f, 82.4f, 87.3f, 82.4f, 110f, 82.4f, 98f, 87.3f, 82.4f, 82.4f, 123.5f, 110f, 98f, 87.3f, 82.4f, 73.4f },
                    new[] { 329.6f, 349.2f, 0f, 329.6f, 440f, 0f, 392f, 349.2f, 329.6f, 0f, 493.9f, 440f, 392f, 349.2f, 329.6f, 0f }),
                // Track 2: Cyber Lin Kuei Temple (D-minor 146 BPM fast acid arpeggio!)
                CreateMkFightTrack("mk_bgm_temple", 146f,
                    new[] { 73.4f, 146.8f, 73.4f, 146.8f, 87.3f, 174.6f, 98f, 196f, 73.4f, 146.8f, 110f, 146.8f, 130.8f, 110f, 98f, 87.3f },
                    new[] { 293.7f, 349.2f, 440f, 587.3f, 523.3f, 440f, 349.2f, 0f, 293.7f, 392f, 440f, 523.3f, 587.3f, 523.3f, 440f, 349.2f }),
                // Track 3: Shao Kahn Boss Coliseum (C-minor 130 BPM heavy war drums + power synth!)
                CreateMkFightTrack("mk_bgm_boss", 130f,
                    new[] { 65.4f, 65.4f, 77.8f, 65.4f, 98f, 92.5f, 77.8f, 65.4f, 65.4f, 65.4f, 116.5f, 98f, 87.3f, 77.8f, 73.4f, 65.4f },
                    new[] { 261.6f, 0f, 311.1f, 0f, 392f, 370f, 311.1f, 261.6f, 523.3f, 0f, 466.2f, 392f, 349.2f, 311.1f, 293.7f, 0f })
            };
        }

        /// <summary>Synthesizes a punchy, loopable 90s Mortal Kombat-inspired arcade techno-industrial fight track!</summary>
        private AudioClip CreateMkFightTrack(string name, float bpm, float[] bass16, float[] lead16)
        {
            float stepDur = 60f / bpm * 0.5f; // 8th-note driving pulse!
            int steps = bass16.Length;
            int stepSamples = Mathf.RoundToInt(SampleRate * stepDur);
            int total = stepSamples * steps;
            float[] data = new float[total];
            var rng = new System.Random(name.GetHashCode());

            float bassPhase = 0f, leadPhase = 0f, kickPhase = 0f;
            for (int st = 0; st < steps; st++)
            {
                float bFreq = bass16[st];
                float lFreq = lead16[st];
                bool hasKick = (st % 2 == 0);
                bool hasSnare = (st % 4 == 2);
                bool hasHat = (st % 2 == 1);
                kickPhase = 0f;

                for (int i = 0; i < stepSamples; i++)
                {
                    float t = (float)i / stepSamples;
                    // Driving saw-square synth bassline
                    bassPhase += (2f * Mathf.PI * bFreq) / SampleRate;
                    float bSaw = 2f * (bassPhase / (2f * Mathf.PI) - Mathf.Floor(0.5f + bassPhase / (2f * Mathf.PI)));
                    float bass = (Mathf.Sin(bassPhase) * 0.65f + bSaw * 0.35f) * Mathf.Clamp01(t * 24f) * (1f - t * 0.55f) * 0.32f;

                    // Crisp 90s arcade lead stab
                    float lead = 0f;
                    if (lFreq > 10f)
                    {
                        leadPhase += (2f * Mathf.PI * lFreq) / SampleRate;
                        float lEnv = Mathf.Clamp01(t * 32f) * Mathf.Pow(1f - t, 1.4f);
                        lead = (Mathf.Sign(Mathf.Sin(leadPhase)) * 0.45f + Mathf.Sin(leadPhase * 2f) * 0.25f) * lEnv * 0.16f;
                    }

                    // Punchy four-on-the-floor kick
                    float kick = 0f;
                    if (hasKick && t < 0.45f)
                    {
                        float kt = t / 0.45f;
                        kickPhase += (2f * Mathf.PI * Mathf.Lerp(135f, 42f, kt)) / SampleRate;
                        kick = Mathf.Sin(kickPhase) * Mathf.Pow(1f - kt, 2.2f) * 0.36f;
                    }

                    // Gated industrial snare / crisp offbeat hi-hat
                    float perc = 0f;
                    float n = (float)rng.NextDouble() * 2f - 1f;
                    if (hasSnare && t < 0.42f)
                        perc += n * Mathf.Pow(1f - t / 0.42f, 2.4f) * 0.20f;
                    if (hasHat && t < 0.22f)
                        perc += n * Mathf.Pow(1f - t / 0.22f, 3.0f) * 0.08f;

                    data[st * stepSamples + i] = Mathf.Clamp(bass + lead + kick + perc, -0.92f, 0.92f);
                }
            }
            var clip = AudioClip.Create(name, total, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateBonkWood(string name, float dur)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float p1 = 0f, p2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                float f1 = t < 0.18f ? Mathf.Lerp(260f, 440f, t / 0.18f) : Mathf.Lerp(440f, 290f, (t - 0.18f) / 0.82f);
                p1 += (2f * Mathf.PI * f1) / SampleRate;
                p2 += (2f * Mathf.PI * f1 * 2.45f) / SampleRate;
                float env = Mathf.Clamp01(t * 90f) * Mathf.Pow(1f - t, 2.2f);
                data[i] = (Mathf.Sin(p1) * 0.72f + Mathf.Sin(p2) * 0.28f) * env * 0.85f;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateKoGong(string name, float dur)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float pSub = 0f, pBell1 = 0f, pBell2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                pSub += (2f * Mathf.PI * Mathf.Lerp(115f, 36f, t)) / SampleRate;
                pBell1 += (2f * Mathf.PI * 528f) / SampleRate;
                pBell2 += (2f * Mathf.PI * 792f) / SampleRate;
                float subEnv = Mathf.Pow(1f - t, 1.5f);
                float bellEnv = Mathf.Pow(1f - t, 1.1f);
                float s = Mathf.Sin(pSub) * subEnv * 0.65f + (Mathf.Sin(pBell1) * 0.30f + Mathf.Sin(pBell2) * 0.18f) * bellEnv;
                data[i] = Mathf.Clamp(s, -1f, 1f) * 0.80f;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateSweep(string name, float dur, float f0, float f1, float amp, bool saw)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                float freq = Mathf.Lerp(f0, f1, t);
                phase += (2f * Mathf.PI * freq) / SampleRate;
                float wave = saw ? (2f * (phase / (2f * Mathf.PI) - Mathf.Floor(0.5f + phase / (2f * Mathf.PI)))) : Mathf.Sin(phase);
                float env = Mathf.Sin(Mathf.Min(1f, t * 12f) * Mathf.PI * 0.5f) * (1f - t);
                data[i] = wave * env * amp;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateImpact(string name, float dur, float f0, float f1, float noiseMix)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float phase = 0f;
            var rng = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                float freq = Mathf.Lerp(f0, f1, t * t);
                phase += (2f * Mathf.PI * freq) / SampleRate;
                float env = Mathf.Pow(1f - t, 1.8f);
                float tone = Mathf.Sin(phase) * (1f - noiseMix);
                float noise = ((float)rng.NextDouble() * 2f - 1f) * noiseMix;
                data[i] = (tone + noise) * env * 0.65f;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateCrit(string name, float dur)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float p1 = 0f, p2 = 0f;
            var rng = new System.Random(42);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                p1 += (2f * Mathf.PI * Mathf.Lerp(320f, 960f, t)) / SampleRate;
                p2 += (2f * Mathf.PI * 1320f) / SampleRate;
                float env = Mathf.Pow(1f - t, 1.5f);
                float sample = Mathf.Sign(Mathf.Sin(p1)) * 0.35f + Mathf.Sin(p2) * 0.30f + ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
                data[i] = sample * env * 0.55f;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateWallSlam(string name, float dur)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float pBass = 0f, pMetal1 = 0f, pMetal2 = 0f;
            var rng = new System.Random(77);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                pBass += (2f * Mathf.PI * Mathf.Lerp(120f, 38f, t)) / SampleRate;
                pMetal1 += (2f * Mathf.PI * 640f) / SampleRate;
                pMetal2 += (2f * Mathf.PI * 985f) / SampleRate;
                float bassEnv = Mathf.Pow(1f - t, 2.0f);
                float rattleEnv = Mathf.Pow(1f - t, 1.2f) * (0.6f + 0.4f * Mathf.Sin(t * 90f));
                float s = Mathf.Sin(pBass) * bassEnv * 0.65f
                        + (Mathf.Sin(pMetal1) + Mathf.Sin(pMetal2)) * 0.18f * rattleEnv
                        + ((float)rng.NextDouble() * 2f - 1f) * 0.22f * rattleEnv;
                data[i] = Mathf.Clamp(s, -1f, 1f) * 0.72f;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateTruckHorn(string name, float dur)
        {
            int n = Mathf.RoundToInt(SampleRate * dur);
            float[] data = new float[n];
            float p1 = 0f, p2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                p1 += (2f * Mathf.PI * 370f) / SampleRate;
                p2 += (2f * Mathf.PI * 466f) / SampleRate;
                float env = (t < 0.36f || t > 0.46f) ? 1f : 0.1f;
                env *= Mathf.Clamp01(t * 24f) * Mathf.Clamp01((1f - t) * 14f);
                float s1 = Mathf.Sin(p1) + 0.35f * Mathf.Sin(p1 * 2f) + 0.2f * Mathf.Sin(p1 * 3f);
                float s2 = Mathf.Sin(p2) + 0.35f * Mathf.Sin(p2 * 2f) + 0.2f * Mathf.Sin(p2 * 3f);
                data[i] = (s1 + s2) * 0.20f * env;
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateArpeggio(string name, float[] notes, float noteDur)
        {
            int perNote = Mathf.RoundToInt(SampleRate * noteDur);
            int total = perNote * notes.Length;
            float[] data = new float[total];
            for (int k = 0; k < notes.Length; k++)
            {
                float phase = 0f;
                for (int i = 0; i < perNote; i++)
                {
                    float t = (float)i / perNote;
                    phase += (2f * Mathf.PI * notes[k]) / SampleRate;
                    float env = Mathf.Clamp01(t * 20f) * Mathf.Pow(1f - t, 0.8f);
                    data[k * perNote + i] = (Mathf.Sin(phase) * 0.7f + Mathf.Sign(Mathf.Sin(phase)) * 0.18f) * env * 0.42f;
                }
            }
            var clip = AudioClip.Create(name, total, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
