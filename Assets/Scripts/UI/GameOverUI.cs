using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HexaMerge.Core;

namespace HexaMerge.UI
{
    /// <summary>
    /// 게임오버 화면 UI
    /// </summary>
    public class GameOverUI : BaseUI
    {
        #region UI 참조

        [Header("점수 표시")]
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _highScoreText;
        [SerializeField] private TextMeshProUGUI _newHighScoreText;
        [SerializeField] private GameObject _newHighScoreBadge;

        [Header("통계")]
        [SerializeField] private TextMeshProUGUI _maxComboText;
        [SerializeField] private TextMeshProUGUI _totalMergesText;
        [SerializeField] private TextMeshProUGUI _playTimeText;

        [Header("버튼")]
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _shareButton;
        [SerializeField] private Button _rankingButton;
        [SerializeField] private Button _watchAdButton;

        [Header("광고 보상")]
        [SerializeField] private GameObject _adRewardPanel;
        [SerializeField] private TextMeshProUGUI _adRewardText;

        [Header("애니메이션")]
        [SerializeField] private float _scoreCountDuration = 1f;

        #endregion

        #region 상태

        private int _finalScore;
        private int _highScore;
        private bool _isNewHighScore;

        #endregion

        #region 초기화

        protected override void Initialize()
        {
            base.Initialize();

            // 버튼 이벤트 연결
            if (_restartButton != null)
                _restartButton.onClick.AddListener(OnRestartClicked);

            if (_mainMenuButton != null)
                _mainMenuButton.onClick.AddListener(OnMainMenuClicked);

            if (_shareButton != null)
                _shareButton.onClick.AddListener(OnShareClicked);

            if (_rankingButton != null)
                _rankingButton.onClick.AddListener(OnRankingClicked);

            if (_watchAdButton != null)
                _watchAdButton.onClick.AddListener(OnWatchAdClicked);
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            if (_restartButton != null)
                _restartButton.onClick.RemoveListener(OnRestartClicked);

            if (_mainMenuButton != null)
                _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);

            if (_shareButton != null)
                _shareButton.onClick.RemoveListener(OnShareClicked);

            if (_rankingButton != null)
                _rankingButton.onClick.RemoveListener(OnRankingClicked);

            if (_watchAdButton != null)
                _watchAdButton.onClick.RemoveListener(OnWatchAdClicked);
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 점수 설정
        /// </summary>
        public void SetScores(int score, int highScore)
        {
            _finalScore = score;
            _highScore = highScore;
            _isNewHighScore = score > highScore;

            // 새 최고점수면 최고점수 업데이트
            if (_isNewHighScore)
            {
                _highScore = score;
            }
        }

        /// <summary>
        /// 통계 설정
        /// </summary>
        public void SetStatistics(int maxCombo, int totalMerges, float playTime)
        {
            if (_maxComboText != null)
                _maxComboText.text = $"Max Combo: {maxCombo}";

            if (_totalMergesText != null)
                _totalMergesText.text = $"Merges: {totalMerges}";

            if (_playTimeText != null)
            {
                int minutes = Mathf.FloorToInt(playTime / 60f);
                int seconds = Mathf.FloorToInt(playTime % 60f);
                _playTimeText.text = $"Time: {minutes:D2}:{seconds:D2}";
            }
        }

        #endregion

        #region 표시/숨김

        protected override void OnShow()
        {
            base.OnShow();

            // 새 최고점수 배지
            if (_newHighScoreBadge != null)
                _newHighScoreBadge.SetActive(_isNewHighScore);

            // 점수 카운트 애니메이션
            StartCoroutine(ScoreCountAnimation());

            // 광고 보상 패널 (Monetization 모듈 연동)
            if (_adRewardPanel != null)
            {
                // 광고 시청 가능 여부 확인
                _adRewardPanel.SetActive(true);
            }
        }

        private System.Collections.IEnumerator ScoreCountAnimation()
        {
            float elapsed = 0f;
            int displayedScore = 0;

            while (elapsed < _scoreCountDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _scoreCountDuration;
                t = t * t * (3f - 2f * t); // Smoothstep

                displayedScore = Mathf.RoundToInt(Mathf.Lerp(0, _finalScore, t));

                if (_scoreText != null)
                    _scoreText.text = displayedScore.ToString("N0");

                yield return null;
            }

            // 최종 점수 표시
            if (_scoreText != null)
                _scoreText.text = _finalScore.ToString("N0");

            if (_highScoreText != null)
                _highScoreText.text = $"Best: {_highScore:N0}";

            // 새 최고점수 효과
            if (_isNewHighScore && _newHighScoreText != null)
            {
                _newHighScoreText.text = "NEW HIGH SCORE!";
                StartCoroutine(NewHighScoreAnimation());
            }
        }

        private System.Collections.IEnumerator NewHighScoreAnimation()
        {
            if (_newHighScoreText == null) yield break;

            // 깜빡임 효과
            for (int i = 0; i < 3; i++)
            {
                _newHighScoreText.color = Color.yellow;
                yield return new WaitForSeconds(0.2f);
                _newHighScoreText.color = Color.white;
                yield return new WaitForSeconds(0.2f);
            }

            _newHighScoreText.color = Color.yellow;
        }

        #endregion

        #region 버튼 이벤트

        private void OnRestartClicked()
        {
            PlayButtonSound();
            Hide();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartGame();
            }
        }

        private void OnMainMenuClicked()
        {
            PlayButtonSound();
            Hide();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GoToMainMenu();
            }
        }

        private void OnShareClicked()
        {
            PlayButtonSound();

            // 공유 기능 구현 (플랫폼별)
            string shareText = $"I scored {_finalScore:N0} points in Hexa Merge! Can you beat me?";
            Debug.Log($"[GameOverUI] Share: {shareText}");

#if UNITY_ANDROID && !UNITY_EDITOR
            // Android 공유 인텐트
            using (AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent"))
            using (AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent"))
            {
                intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
                intentObject.Call<AndroidJavaObject>("setType", "text/plain");
                intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), shareText);

                using (AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    currentActivity.Call("startActivity", intentObject);
                }
            }
#endif
        }

        private void OnRankingClicked()
        {
            PlayButtonSound();

            // Network 모듈과 연동하여 랭킹 제출
            Debug.Log("[GameOverUI] Submit ranking - Network module required");

            // 랭킹 화면 표시
        }

        private void OnWatchAdClicked()
        {
            PlayButtonSound();

            // Monetization 모듈과 연동하여 광고 시청
            Debug.Log("[GameOverUI] Watch ad for reward - Monetization module required");

            // 광고 시청 후 보상 지급 (추가 생명, 점수 배수 등)
        }

        private void PlayButtonSound()
        {
            var soundManager = FindObjectOfType<Sound.SoundManager>();
            if (soundManager != null)
            {
                soundManager.PlayButtonClick();
            }
        }

        #endregion
    }
}
