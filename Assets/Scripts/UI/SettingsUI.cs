using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HexaMerge.Core;
using HexaMerge.Animation;
using HexaMerge.Sound;

namespace HexaMerge.UI
{
    /// <summary>
    /// 설정 화면 UI
    /// </summary>
    public class SettingsUI : BaseUI
    {
        #region UI 참조

        [Header("사운드 설정")]
        [SerializeField] private Toggle _soundToggle;
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private Slider _masterVolumeSlider;
        [SerializeField] private Slider _sfxVolumeSlider;
        [SerializeField] private Slider _musicVolumeSlider;

        [Header("진동 설정")]
        [SerializeField] private Toggle _vibrationToggle;

        [Header("애니메이션 속도")]
        [SerializeField] private Slider _dropSpeedSlider;
        [SerializeField] private Slider _mergeSpeedSlider;
        [SerializeField] private TextMeshProUGUI _dropSpeedText;
        [SerializeField] private TextMeshProUGUI _mergeSpeedText;

        [Header("게임플레이 설정")]
        [SerializeField] private Toggle _dropDuringMergeToggle;

        [Header("버튼")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _resetButton;

        #endregion

        #region 상태

        private bool _isInitialized;

        #endregion

        #region 초기화

        protected override void Initialize()
        {
            base.Initialize();

            SetupSliders();
            SetupToggles();
            SetupButtons();

            _isInitialized = true;
        }

        private void SetupSliders()
        {
            // 볼륨 슬라이더 설정 (0~1)
            if (_masterVolumeSlider != null)
            {
                _masterVolumeSlider.minValue = 0f;
                _masterVolumeSlider.maxValue = 1f;
                _masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (_sfxVolumeSlider != null)
            {
                _sfxVolumeSlider.minValue = 0f;
                _sfxVolumeSlider.maxValue = 1f;
                _sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            if (_musicVolumeSlider != null)
            {
                _musicVolumeSlider.minValue = 0f;
                _musicVolumeSlider.maxValue = 1f;
                _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            // 애니메이션 속도 슬라이더 설정 (0~1000ms, 20ms 단위)
            if (_dropSpeedSlider != null)
            {
                _dropSpeedSlider.minValue = 0f;
                _dropSpeedSlider.maxValue = 1000f;
                _dropSpeedSlider.wholeNumbers = true;
                _dropSpeedSlider.onValueChanged.AddListener(OnDropSpeedChanged);
            }

            if (_mergeSpeedSlider != null)
            {
                _mergeSpeedSlider.minValue = 0f;
                _mergeSpeedSlider.maxValue = 1000f;
                _mergeSpeedSlider.wholeNumbers = true;
                _mergeSpeedSlider.onValueChanged.AddListener(OnMergeSpeedChanged);
            }
        }

        private void SetupToggles()
        {
            if (_soundToggle != null)
                _soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);

            if (_musicToggle != null)
                _musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);

            if (_vibrationToggle != null)
                _vibrationToggle.onValueChanged.AddListener(OnVibrationToggleChanged);

            if (_dropDuringMergeToggle != null)
                _dropDuringMergeToggle.onValueChanged.AddListener(OnDropDuringMergeChanged);
        }

        private void SetupButtons()
        {
            if (_closeButton != null)
                _closeButton.onClick.AddListener(OnCloseClicked);

            if (_resetButton != null)
                _resetButton.onClick.AddListener(OnResetClicked);
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            // 이벤트 해제
            if (_masterVolumeSlider != null)
                _masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);

            if (_sfxVolumeSlider != null)
                _sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);

            if (_musicVolumeSlider != null)
                _musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);

            if (_dropSpeedSlider != null)
                _dropSpeedSlider.onValueChanged.RemoveListener(OnDropSpeedChanged);

            if (_mergeSpeedSlider != null)
                _mergeSpeedSlider.onValueChanged.RemoveListener(OnMergeSpeedChanged);

            if (_soundToggle != null)
                _soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);

            if (_musicToggle != null)
                _musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);

            if (_vibrationToggle != null)
                _vibrationToggle.onValueChanged.RemoveListener(OnVibrationToggleChanged);

            if (_dropDuringMergeToggle != null)
                _dropDuringMergeToggle.onValueChanged.RemoveListener(OnDropDuringMergeChanged);

            if (_closeButton != null)
                _closeButton.onClick.RemoveListener(OnCloseClicked);

            if (_resetButton != null)
                _resetButton.onClick.RemoveListener(OnResetClicked);
        }

        #endregion

        #region 표시/숨김

        protected override void OnShow()
        {
            base.OnShow();
            LoadSettings();
        }

        #endregion

        #region 설정 로드/저장

        /// <summary>
        /// 설정 로드
        /// </summary>
        public void LoadSettings()
        {
            if (!_isInitialized) return;

            // 사운드 설정
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                if (_soundToggle != null)
                    _soundToggle.isOn = soundManager.SoundEnabled;

                if (_musicToggle != null)
                    _musicToggle.isOn = soundManager.MusicEnabled;

                if (_masterVolumeSlider != null)
                    _masterVolumeSlider.value = soundManager.MasterVolume;

                if (_sfxVolumeSlider != null)
                    _sfxVolumeSlider.value = soundManager.SFXVolume;

                if (_musicVolumeSlider != null)
                    _musicVolumeSlider.value = soundManager.MusicVolume;
            }

            // 애니메이션 설정
            var animManager = AnimationManager.Instance;
            if (animManager != null)
            {
                if (_dropSpeedSlider != null)
                {
                    _dropSpeedSlider.value = animManager.DropDurationMs;
                    UpdateDropSpeedText(animManager.DropDurationMs);
                }

                if (_mergeSpeedSlider != null)
                {
                    _mergeSpeedSlider.value = animManager.MergeDurationMs;
                    UpdateMergeSpeedText(animManager.MergeDurationMs);
                }

                if (_dropDuringMergeToggle != null)
                    _dropDuringMergeToggle.isOn = animManager.AllowDropDuringMerge;
            }

            // 진동 설정
            if (_vibrationToggle != null)
            {
                _vibrationToggle.isOn = PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;
            }
        }

        /// <summary>
        /// 설정 저장
        /// </summary>
        public void SaveSettings()
        {
            PlayerPrefs.Save();
        }

        #endregion

        #region 이벤트 핸들러

        private void OnSoundToggleChanged(bool value)
        {
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                soundManager.SoundEnabled = value;
            }
        }

        private void OnMusicToggleChanged(bool value)
        {
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                soundManager.MusicEnabled = value;
            }
        }

        private void OnMasterVolumeChanged(float value)
        {
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                soundManager.MasterVolume = value;
            }
        }

        private void OnSFXVolumeChanged(float value)
        {
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                soundManager.SFXVolume = value;
            }
        }

        private void OnMusicVolumeChanged(float value)
        {
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                soundManager.MusicVolume = value;
            }
        }

        private void OnVibrationToggleChanged(bool value)
        {
            PlayerPrefs.SetInt("VibrationEnabled", value ? 1 : 0);
        }

        private void OnDropSpeedChanged(float value)
        {
            // 20ms 단위로 반올림
            int roundedValue = Mathf.RoundToInt(value / 20f) * 20;

            var animManager = AnimationManager.Instance;
            if (animManager != null)
            {
                animManager.DropDurationMs = roundedValue;
            }

            UpdateDropSpeedText(roundedValue);
        }

        private void OnMergeSpeedChanged(float value)
        {
            // 20ms 단위로 반올림
            int roundedValue = Mathf.RoundToInt(value / 20f) * 20;

            var animManager = AnimationManager.Instance;
            if (animManager != null)
            {
                animManager.MergeDurationMs = roundedValue;
            }

            UpdateMergeSpeedText(roundedValue);
        }

        private void OnDropDuringMergeChanged(bool value)
        {
            var animManager = AnimationManager.Instance;
            if (animManager != null)
            {
                animManager.AllowDropDuringMerge = value;
            }
        }

        private void OnCloseClicked()
        {
            PlayButtonSound();
            SaveSettings();
            Hide();

            // 게임 중이면 재개
            if (GameManager.Instance?.CurrentState == GameState.Paused)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        private void OnResetClicked()
        {
            PlayButtonSound();
            ResetToDefaults();
        }

        #endregion

        #region 유틸리티

        private void UpdateDropSpeedText(int ms)
        {
            if (_dropSpeedText != null)
            {
                _dropSpeedText.text = $"{ms}ms";
            }
        }

        private void UpdateMergeSpeedText(int ms)
        {
            if (_mergeSpeedText != null)
            {
                _mergeSpeedText.text = $"{ms}ms";
            }
        }

        private void ResetToDefaults()
        {
            // 기본값 설정
            if (_soundToggle != null) _soundToggle.isOn = true;
            if (_musicToggle != null) _musicToggle.isOn = true;
            if (_masterVolumeSlider != null) _masterVolumeSlider.value = 1f;
            if (_sfxVolumeSlider != null) _sfxVolumeSlider.value = 1f;
            if (_musicVolumeSlider != null) _musicVolumeSlider.value = 0.7f;
            if (_vibrationToggle != null) _vibrationToggle.isOn = true;
            if (_dropSpeedSlider != null) _dropSpeedSlider.value = 200f;
            if (_mergeSpeedSlider != null) _mergeSpeedSlider.value = 150f;
            if (_dropDuringMergeToggle != null) _dropDuringMergeToggle.isOn = false;
        }

        private void PlayButtonSound()
        {
            var soundManager = SoundManager.Instance;
            if (soundManager != null)
            {
                soundManager.PlayButtonClick();
            }
        }

        #endregion
    }
}
