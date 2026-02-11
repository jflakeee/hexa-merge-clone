using UnityEngine;
using UnityEngine.UI;

using HexaMerge.Core;

namespace HexaMerge.UI
{
    /// <summary>
    /// 메인 메뉴 UI
    /// </summary>
    public class MainMenuUI : BaseUI
    {
        #region UI 참조

        [Header("버튼")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _dailyChallengeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _rankingButton;
        [SerializeField] private Button _shopButton;

        [Header("텍스트")]
        [SerializeField] private Text _titleText;
        [SerializeField] private Text _highScoreText;
        [SerializeField] private Text _dailySeedText;

        [Header("추가 요소")]
        [SerializeField] private GameObject _dailyChallengePanel;

        #endregion

        #region 초기화

        protected override void Initialize()
        {
            base.Initialize();

            // 버튼 이벤트 연결
            if (_playButton != null)
                _playButton.onClick.AddListener(OnPlayClicked);

            if (_dailyChallengeButton != null)
                _dailyChallengeButton.onClick.AddListener(OnDailyChallengeClicked);

            if (_settingsButton != null)
                _settingsButton.onClick.AddListener(OnSettingsClicked);

            if (_rankingButton != null)
                _rankingButton.onClick.AddListener(OnRankingClicked);

            if (_shopButton != null)
                _shopButton.onClick.AddListener(OnShopClicked);
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            // 버튼 이벤트 해제
            if (_playButton != null)
                _playButton.onClick.RemoveListener(OnPlayClicked);

            if (_dailyChallengeButton != null)
                _dailyChallengeButton.onClick.RemoveListener(OnDailyChallengeClicked);

            if (_settingsButton != null)
                _settingsButton.onClick.RemoveListener(OnSettingsClicked);

            if (_rankingButton != null)
                _rankingButton.onClick.RemoveListener(OnRankingClicked);

            if (_shopButton != null)
                _shopButton.onClick.RemoveListener(OnShopClicked);
        }

        #endregion

        #region 표시

        protected override void OnShow()
        {
            base.OnShow();

            // 최고 점수 표시
            UpdateHighScore();

            // 일간 시드 표시
            UpdateDailySeed();
        }

        private void UpdateHighScore()
        {
            if (_highScoreText != null && GameManager.Instance != null)
            {
                int highScore = GameManager.Instance.HighScore;
                _highScoreText.text = $"Best: {highScore:N0}";
            }
        }

        private void UpdateDailySeed()
        {
            if (_dailySeedText != null)
            {
                int seed = SeededRandom.GetDailySeed();
                _dailySeedText.text = $"Daily #{seed % 10000:D4}";
            }
        }

        #endregion

        #region 버튼 이벤트

        private void OnPlayClicked()
        {
            PlayButtonSound();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartGame();
            }
        }

        private void OnDailyChallengeClicked()
        {
            PlayButtonSound();

            if (GameManager.Instance != null)
            {
                // 일간 시드로 게임 시작
                GameManager.Instance.StartGame(SeededRandom.GetDailySeed());
            }
        }

        private void OnSettingsClicked()
        {
            PlayButtonSound();

            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowSettings();
            }
        }

        private void OnRankingClicked()
        {
            PlayButtonSound();

            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowRanking();
            }
        }

        private void OnShopClicked()
        {
            PlayButtonSound();

            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowShop();
            }
        }

        private void PlayButtonSound()
        {
            // Sound 모듈 연동
            var soundManager = FindObjectOfType<Sound.SoundManager>();
            if (soundManager != null)
            {
                soundManager.PlayButtonClick();
            }
        }

        #endregion
    }
}
