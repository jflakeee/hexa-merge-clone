using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HexaMerge.Core;

namespace HexaMerge.UI
{
    /// <summary>
    /// 일시정지 메뉴 UI
    /// </summary>
    public class PauseMenuUI : BaseUI
    {
        #region UI 참조

        [Header("버튼")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _restartButton;

        [Header("텍스트")]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _scoreText;

        [Header("배경")]
        [SerializeField] private Image _dimBackground;
        [SerializeField] private float _dimAlpha = 0.7f;

        #endregion

        #region 초기화

        protected override void Initialize()
        {
            base.Initialize();

            // 버튼 이벤트 연결
            if (_resumeButton != null)
                _resumeButton.onClick.AddListener(OnResumeClicked);

            if (_settingsButton != null)
                _settingsButton.onClick.AddListener(OnSettingsClicked);

            if (_mainMenuButton != null)
                _mainMenuButton.onClick.AddListener(OnMainMenuClicked);

            if (_restartButton != null)
                _restartButton.onClick.AddListener(OnRestartClicked);
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            if (_resumeButton != null)
                _resumeButton.onClick.RemoveListener(OnResumeClicked);

            if (_settingsButton != null)
                _settingsButton.onClick.RemoveListener(OnSettingsClicked);

            if (_mainMenuButton != null)
                _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);

            if (_restartButton != null)
                _restartButton.onClick.RemoveListener(OnRestartClicked);
        }

        #endregion

        #region 표시/숨김

        protected override void OnShow()
        {
            base.OnShow();

            // 현재 점수 표시
            if (_scoreText != null && GameManager.Instance != null)
            {
                _scoreText.text = $"Score: {GameManager.Instance.CurrentScore:N0}";
            }

            // 배경 딤 처리
            if (_dimBackground != null)
            {
                Color color = _dimBackground.color;
                color.a = _dimAlpha;
                _dimBackground.color = color;
            }

            // 타임스케일 0으로 설정 (게임 일시정지)
            Time.timeScale = 0f;
        }

        protected override void OnHide()
        {
            base.OnHide();

            // 타임스케일 복원
            Time.timeScale = 1f;
        }

        #endregion

        #region 버튼 이벤트

        private void OnResumeClicked()
        {
            PlayButtonSound();
            Hide();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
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

        private void OnMainMenuClicked()
        {
            PlayButtonSound();
            Hide();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GoToMainMenu();
            }
        }

        private void OnRestartClicked()
        {
            PlayButtonSound();
            Hide();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartGame();
            }
        }

        private void PlayButtonSound()
        {
            // 일시정지 중에도 사운드 재생을 위해 unscaledTime 사용
            var soundManager = FindObjectOfType<Sound.SoundManager>();
            if (soundManager != null)
            {
                soundManager.PlayButtonClick();
            }
        }

        #endregion

        #region 애니메이션 오버라이드

        protected override void PlayShowAnimation()
        {
            // Time.timeScale이 0이므로 unscaledDeltaTime 사용
            StartCoroutine(ScaleAnimationUnscaled(Vector3.zero, Vector3.one, _animationDuration));
        }

        protected override void PlayHideAnimation()
        {
            StartCoroutine(ScaleAnimationUnscaledThenHide(Vector3.one, Vector3.zero, _animationDuration));
        }

        private System.Collections.IEnumerator ScaleAnimationUnscaled(Vector3 from, Vector3 to, float duration)
        {
            RootPanel.transform.localScale = from;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                t = 1f - (1f - t) * (1f - t); // Ease out
                RootPanel.transform.localScale = Vector3.Lerp(from, to, t);
                yield return null;
            }

            RootPanel.transform.localScale = to;
        }

        private System.Collections.IEnumerator ScaleAnimationUnscaledThenHide(Vector3 from, Vector3 to, float duration)
        {
            yield return ScaleAnimationUnscaled(from, to, duration);
            RootPanel.SetActive(false);
            RootPanel.transform.localScale = Vector3.one;
        }

        #endregion
    }
}
