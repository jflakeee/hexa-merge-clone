using System;
using System.Collections;
using UnityEngine;
using HexaMerge.Core;
using HexaMerge.Blocks;

namespace HexaMerge.Sound
{
    /// <summary>
    /// 사운드 관리자
    /// 게임의 모든 사운드 재생을 관리합니다.
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        #region 싱글톤

        private static SoundManager _instance;
        public static SoundManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SoundManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>사운드 설정 변경 이벤트</summary>
        public event Action<bool> OnSoundEnabledChanged;

        /// <summary>볼륨 변경 이벤트</summary>
        public event Action<float> OnVolumeChanged;

        #endregion

        #region 설정

        [Header("사운드 데이터")]
        [SerializeField] private SoundData _soundData;

        [Header("볼륨 설정")]
        [SerializeField] [Range(0f, 1f)] private float _masterVolume = 1f;
        [SerializeField] [Range(0f, 1f)] private float _sfxVolume = 1f;
        [SerializeField] [Range(0f, 1f)] private float _musicVolume = 0.7f;

        [Header("피치 설정")]
        [SerializeField] private float _basePitch = 1f;
        [SerializeField] private float _pitchIncrement = 0.1f;
        [SerializeField] private float _maxPitch = 2f;

        [Header("상태")]
        [SerializeField] private bool _soundEnabled = true;
        [SerializeField] private bool _musicEnabled = true;

        #endregion

        #region 속성

        /// <summary>사운드 활성화 여부</summary>
        public bool SoundEnabled
        {
            get => _soundEnabled;
            set
            {
                _soundEnabled = value;
                OnSoundEnabledChanged?.Invoke(value);
                SaveSettings();
            }
        }

        /// <summary>음악 활성화 여부</summary>
        public bool MusicEnabled
        {
            get => _musicEnabled;
            set
            {
                _musicEnabled = value;
                if (_bgmSource != null)
                {
                    _bgmSource.mute = !value;
                }
                SaveSettings();
            }
        }

        /// <summary>마스터 볼륨</summary>
        public float MasterVolume
        {
            get => _masterVolume;
            set
            {
                _masterVolume = Mathf.Clamp01(value);
                UpdateBGMVolume();
                OnVolumeChanged?.Invoke(_masterVolume);
                SaveSettings();
            }
        }

        /// <summary>효과음 볼륨</summary>
        public float SFXVolume
        {
            get => _sfxVolume;
            set
            {
                _sfxVolume = Mathf.Clamp01(value);
                SaveSettings();
            }
        }

        /// <summary>음악 볼륨</summary>
        public float MusicVolume
        {
            get => _musicVolume;
            set
            {
                _musicVolume = Mathf.Clamp01(value);
                UpdateBGMVolume();
                SaveSettings();
            }
        }

        /// <summary>사운드 데이터</summary>
        public SoundData Data => _soundData;

        #endregion

        #region 컴포넌트

        private SoundPool _soundPool;
        private AudioSource _bgmSource;
        private int _currentCombo;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void Start()
        {
            LoadSettings();
            PreloadSounds();
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            // SoundPool 참조
            _soundPool = SoundPool.Instance;

            // BGM용 AudioSource 생성
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.spatialBlend = 0f;

            _currentCombo = 0;
        }

        private void SubscribeEvents()
        {
            GameEvents.OnComboChanged += OnComboChanged;
            GameEvents.OnGameRestarted += OnGameRestarted;
            GameEvents.OnGameOver += OnGameOver;
            GameEvents.OnGameStateChanged += OnGameStateChanged;
        }

        private void UnsubscribeEvents()
        {
            GameEvents.OnComboChanged -= OnComboChanged;
            GameEvents.OnGameRestarted -= OnGameRestarted;
            GameEvents.OnGameOver -= OnGameOver;
            GameEvents.OnGameStateChanged -= OnGameStateChanged;
        }

        #endregion

        #region 블록 사운드

        /// <summary>
        /// 블록 드롭 사운드 재생
        /// </summary>
        /// <param name="type">블록 타입</param>
        public void PlayDropSound(BlockType type)
        {
            if (!_soundEnabled || _soundData == null) return;

            var entry = _soundData.GetBlockSoundEntry(type);
            if (entry == null || entry.dropSound == null) return;

            float volume = GetEffectiveVolume(entry.volume);
            float pitch = _basePitch + entry.pitchOffset;

            _soundPool.PlayOneShot(entry.dropSound, volume, pitch);
        }

        /// <summary>
        /// 블록 병합 사운드 재생
        /// </summary>
        /// <param name="type">블록 타입</param>
        /// <param name="combo">현재 콤보 수 (피치에 영향)</param>
        public void PlayMergeSound(BlockType type, int combo = -1)
        {
            if (!_soundEnabled || _soundData == null) return;

            var entry = _soundData.GetBlockSoundEntry(type);
            if (entry == null || entry.mergeSound == null) return;

            // 콤보가 지정되지 않으면 현재 콤보 사용
            if (combo < 0) combo = _currentCombo;

            float volume = GetEffectiveVolume(entry.volume);
            float pitch = GetComboPitch(combo) + entry.pitchOffset;

            _soundPool.PlayOneShot(entry.mergeSound, volume, pitch);
        }

        /// <summary>
        /// 블록 드롭 사운드 재생 (Block 객체 사용)
        /// </summary>
        public void PlayDropSound(Block block)
        {
            if (block == null) return;
            PlayDropSound(block.Type);
        }

        /// <summary>
        /// 블록 병합 사운드 재생 (Block 객체 사용)
        /// </summary>
        public void PlayMergeSound(Block block, int combo = -1)
        {
            if (block == null) return;
            PlayMergeSound(block.Type, combo);
        }

        #endregion

        #region UI 사운드

        /// <summary>
        /// UI 사운드 재생
        /// </summary>
        /// <param name="type">UI 사운드 타입</param>
        public void PlayUISound(UISoundType type)
        {
            if (!_soundEnabled || _soundData == null) return;

            var clip = _soundData.GetUISound(type);
            if (clip == null)
            {
                // 기본 사운드 폴백
                clip = GetFallbackUISound(type);
            }

            if (clip == null) return;

            float volume = GetEffectiveVolume(1f);
            _soundPool.PlayOneShot(clip, volume);
        }

        /// <summary>
        /// 버튼 클릭 사운드 재생 (편의 메서드)
        /// </summary>
        public void PlayButtonClick()
        {
            PlayUISound(UISoundType.ButtonClick);
        }

        private AudioClip GetFallbackUISound(UISoundType type)
        {
            if (_soundData == null) return null;

            switch (type)
            {
                case UISoundType.LevelUp:
                    return _soundData.levelUpSound;
                case UISoundType.GameOver:
                    return _soundData.gameOverSound;
                case UISoundType.ComboBreak:
                    return _soundData.comboBreakSound;
                default:
                    return null;
            }
        }

        #endregion

        #region 콤보 사운드

        /// <summary>
        /// 콤보 사운드 재생
        /// </summary>
        public void PlayComboSound(int combo)
        {
            if (!_soundEnabled || _soundData == null) return;
            if (_soundData.comboSound == null) return;

            float volume = GetEffectiveVolume(1f);
            float pitch = GetComboPitch(combo);

            _soundPool.PlayOneShot(_soundData.comboSound, volume, pitch);
        }

        /// <summary>
        /// 콤보 종료 사운드 재생
        /// </summary>
        public void PlayComboBreakSound()
        {
            if (!_soundEnabled || _soundData == null) return;
            if (_soundData.comboBreakSound == null) return;

            float volume = GetEffectiveVolume(0.8f);
            _soundPool.PlayOneShot(_soundData.comboBreakSound, volume);
        }

        #endregion

        #region 배경음악

        /// <summary>
        /// 메인 메뉴 BGM 재생
        /// </summary>
        public void PlayMainMenuBGM()
        {
            if (_soundData == null || _soundData.mainMenuBGM == null) return;
            PlayBGM(_soundData.mainMenuBGM);
        }

        /// <summary>
        /// 게임 플레이 BGM 재생
        /// </summary>
        public void PlayGameBGM()
        {
            if (_soundData == null || _soundData.gamePlayBGM == null) return;
            PlayBGM(_soundData.gamePlayBGM);
        }

        /// <summary>
        /// 게임오버 BGM 재생
        /// </summary>
        public void PlayGameOverBGM()
        {
            if (_soundData == null || _soundData.gameOverBGM == null) return;
            PlayBGM(_soundData.gameOverBGM);
        }

        /// <summary>
        /// BGM 재생
        /// </summary>
        public void PlayBGM(AudioClip clip)
        {
            if (_bgmSource == null || clip == null) return;

            // 이미 같은 BGM이 재생 중이면 무시
            if (_bgmSource.clip == clip && _bgmSource.isPlaying) return;

            _bgmSource.clip = clip;
            _bgmSource.mute = !_musicEnabled;
            UpdateBGMVolume();
            _bgmSource.Play();
        }

        /// <summary>
        /// BGM 중지
        /// </summary>
        public void StopBGM()
        {
            if (_bgmSource != null)
            {
                _bgmSource.Stop();
            }
        }

        /// <summary>
        /// BGM 일시정지
        /// </summary>
        public void PauseBGM()
        {
            if (_bgmSource != null)
            {
                _bgmSource.Pause();
            }
        }

        /// <summary>
        /// BGM 재개
        /// </summary>
        public void ResumeBGM()
        {
            if (_bgmSource != null)
            {
                _bgmSource.UnPause();
            }
        }

        /// <summary>
        /// BGM 페이드 아웃
        /// </summary>
        public void FadeBGM(float targetVolume, float duration)
        {
            StartCoroutine(FadeBGMCoroutine(targetVolume, duration));
        }

        private IEnumerator FadeBGMCoroutine(float targetVolume, float duration)
        {
            if (_bgmSource == null) yield break;

            float startVolume = _bgmSource.volume;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                _bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
                yield return null;
            }

            _bgmSource.volume = targetVolume;

            if (targetVolume <= 0f)
            {
                StopBGM();
            }
        }

        private void UpdateBGMVolume()
        {
            if (_bgmSource != null)
            {
                _bgmSource.volume = _masterVolume * _musicVolume;
            }
        }

        #endregion

        #region 피치 계산

        /// <summary>
        /// 콤보에 따른 피치 계산
        /// </summary>
        /// <param name="combo">콤보 수</param>
        /// <returns>피치 값</returns>
        public float GetComboPitch(int combo)
        {
            float pitch = _basePitch + (combo * _pitchIncrement);
            return Mathf.Min(pitch, _maxPitch);
        }

        /// <summary>
        /// 콤보 설정
        /// </summary>
        public void SetCombo(int combo)
        {
            _currentCombo = combo;
        }

        #endregion

        #region 볼륨 계산

        /// <summary>
        /// 최종 볼륨 계산
        /// </summary>
        private float GetEffectiveVolume(float baseVolume)
        {
            return baseVolume * _masterVolume * _sfxVolume;
        }

        #endregion

        #region 사운드 프리로드

        /// <summary>
        /// 모든 사운드 프리로드
        /// </summary>
        public void PreloadSounds()
        {
            if (_soundData == null) return;

            // 블록 사운드 프리로드
            if (_soundData.blockSounds != null)
            {
                foreach (var entry in _soundData.blockSounds)
                {
                    PreloadClip(entry.dropSound);
                    PreloadClip(entry.mergeSound);
                }
            }

            // UI 사운드 프리로드
            if (_soundData.uiSounds != null)
            {
                foreach (var entry in _soundData.uiSounds)
                {
                    PreloadClip(entry.clip);
                }
            }

            // 공용 사운드 프리로드
            PreloadClip(_soundData.comboSound);
            PreloadClip(_soundData.comboBreakSound);
            PreloadClip(_soundData.levelUpSound);
            PreloadClip(_soundData.gameOverSound);

            Debug.Log("[SoundManager] Sounds preloaded");
        }

        private void PreloadClip(AudioClip clip)
        {
            if (clip != null && clip.loadState != AudioDataLoadState.Loaded)
            {
                clip.LoadAudioData();
            }
        }

        #endregion

        #region 설정 저장/로드

        private const string PREF_SOUND_ENABLED = "SoundEnabled";
        private const string PREF_MUSIC_ENABLED = "MusicEnabled";
        private const string PREF_MASTER_VOLUME = "MasterVolume";
        private const string PREF_SFX_VOLUME = "SFXVolume";
        private const string PREF_MUSIC_VOLUME = "MusicVolume";

        private void SaveSettings()
        {
            PlayerPrefs.SetInt(PREF_SOUND_ENABLED, _soundEnabled ? 1 : 0);
            PlayerPrefs.SetInt(PREF_MUSIC_ENABLED, _musicEnabled ? 1 : 0);
            PlayerPrefs.SetFloat(PREF_MASTER_VOLUME, _masterVolume);
            PlayerPrefs.SetFloat(PREF_SFX_VOLUME, _sfxVolume);
            PlayerPrefs.SetFloat(PREF_MUSIC_VOLUME, _musicVolume);
            PlayerPrefs.Save();
        }

        private void LoadSettings()
        {
            _soundEnabled = PlayerPrefs.GetInt(PREF_SOUND_ENABLED, 1) == 1;
            _musicEnabled = PlayerPrefs.GetInt(PREF_MUSIC_ENABLED, 1) == 1;
            _masterVolume = PlayerPrefs.GetFloat(PREF_MASTER_VOLUME, 1f);
            _sfxVolume = PlayerPrefs.GetFloat(PREF_SFX_VOLUME, 1f);
            _musicVolume = PlayerPrefs.GetFloat(PREF_MUSIC_VOLUME, 0.7f);

            UpdateBGMVolume();
        }

        #endregion

        #region 이벤트 핸들러

        private void OnComboChanged(int combo)
        {
            int previousCombo = _currentCombo;
            _currentCombo = combo;

            // 콤보 종료 시
            if (combo == 0 && previousCombo > 0)
            {
                PlayComboBreakSound();
            }
        }

        private void OnGameRestarted()
        {
            _currentCombo = 0;
            _soundPool?.StopAll();
        }

        private void OnGameOver(int score)
        {
            PlayUISound(UISoundType.GameOver);
        }

        private void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    PlayMainMenuBGM();
                    break;
                case GameState.Playing:
                    PlayGameBGM();
                    break;
                case GameState.Paused:
                    PauseBGM();
                    break;
                case GameState.GameOver:
                    PlayGameOverBGM();
                    break;
            }
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 모든 사운드 중지
        /// </summary>
        public void StopAllSounds()
        {
            _soundPool?.StopAll();
            StopBGM();
        }

        /// <summary>
        /// 모든 효과음 중지 (BGM 제외)
        /// </summary>
        public void StopAllSFX()
        {
            _soundPool?.StopAll();
        }

        #endregion
    }
}
