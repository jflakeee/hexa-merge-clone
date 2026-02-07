using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HexaMerge.Core;
using HexaMerge.Blocks;

namespace HexaMerge.UI
{
    /// <summary>
    /// 게임 화면 UI
    /// 점수, 콤보, 아이템 버튼 등을 관리합니다.
    /// </summary>
    public class GameUI : BaseUI
    {
        #region 상단 바

        [Header("상단 바")]
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _rankingButton;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private Button _shopButton;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _levelText;

        #endregion

        #region 하단 바

        [Header("하단 바")]
        [SerializeField] private Image _nextBlockPreview;
        [SerializeField] private TextMeshProUGUI _comboText;
        [SerializeField] private GameObject _comboPanel;
        [SerializeField] private Slider _expBar;
        [SerializeField] private ItemButton[] _itemButtons;

        #endregion

        #region 콤보 표시

        [Header("콤보 설정")]
        [SerializeField] private float _comboDisplayDuration = 2f;
        [SerializeField] private Color _comboHighlightColor = Color.yellow;

        private int _displayedCombo;
        private float _comboTimer;

        #endregion

        #region 점수 애니메이션

        [Header("점수 애니메이션")]
        [SerializeField] private float _scoreAnimationSpeed = 5f;

        private int _displayedScore;
        private int _targetScore;

        #endregion

        #region 초기화

        protected override void Initialize()
        {
            base.Initialize();

            // 버튼 이벤트 연결
            if (_settingsButton != null)
                _settingsButton.onClick.AddListener(OnSettingsClicked);

            if (_rankingButton != null)
                _rankingButton.onClick.AddListener(OnRankingClicked);

            if (_pauseButton != null)
                _pauseButton.onClick.AddListener(OnPauseClicked);

            if (_shopButton != null)
                _shopButton.onClick.AddListener(OnShopClicked);

            // 아이템 버튼 초기화
            InitializeItemButtons();

            // 게임 이벤트 구독
            SubscribeToGameEvents();

            // 초기값 설정
            _displayedScore = 0;
            _targetScore = 0;
            _displayedCombo = 0;
        }

        private void SubscribeToGameEvents()
        {
            // 점수 변경 이벤트
            GameEvents.OnScoreChanged += OnScoreChangedHandler;

            // 콤보 변경 이벤트
            GameEvents.OnComboChanged += OnComboChangedHandler;

            // 레벨업 이벤트
            GameEvents.OnLevelUp += OnLevelUpHandler;

            // 경험치 변경 이벤트
            GameEvents.OnExpChanged += OnExpChangedHandler;
        }

        private void UnsubscribeFromGameEvents()
        {
            GameEvents.OnScoreChanged -= OnScoreChangedHandler;
            GameEvents.OnComboChanged -= OnComboChangedHandler;
            GameEvents.OnLevelUp -= OnLevelUpHandler;
            GameEvents.OnExpChanged -= OnExpChangedHandler;
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            if (_settingsButton != null)
                _settingsButton.onClick.RemoveListener(OnSettingsClicked);

            if (_rankingButton != null)
                _rankingButton.onClick.RemoveListener(OnRankingClicked);

            if (_pauseButton != null)
                _pauseButton.onClick.RemoveListener(OnPauseClicked);

            if (_shopButton != null)
                _shopButton.onClick.RemoveListener(OnShopClicked);

            // 게임 이벤트 구독 해제
            UnsubscribeFromGameEvents();
        }

        private void InitializeItemButtons()
        {
            if (_itemButtons == null || _itemButtons.Length == 0)
            {
                Debug.LogWarning("[GameUI] Item buttons not assigned");
                return;
            }

            for (int i = 0; i < _itemButtons.Length; i++)
            {
                if (_itemButtons[i] != null)
                {
                    int index = i;
                    _itemButtons[i].ItemIndex = index;
                    _itemButtons[i].OnClicked += () => OnItemButtonClicked(index);

                    // 초기 상태 설정 (수량 무시하고 활성화)
                    _itemButtons[i].SetInteractable(true, ignoreCount: true);
                }
                else
                {
                    Debug.LogWarning($"[GameUI] Item button at index {i} is null");
                }
            }

            Debug.Log($"[GameUI] Initialized {_itemButtons.Length} item buttons");
        }

        #endregion

        #region Unity 업데이트

        private void Update()
        {
            if (!IsVisible) return;

            // 점수 애니메이션
            UpdateScoreAnimation();

            // 콤보 타이머
            UpdateComboDisplay();
        }

        private void UpdateScoreAnimation()
        {
            if (_displayedScore != _targetScore)
            {
                int diff = _targetScore - _displayedScore;
                int change = Mathf.Max(1, Mathf.Abs(Mathf.RoundToInt(diff * _scoreAnimationSpeed * Time.deltaTime)));

                if (diff > 0)
                {
                    _displayedScore = Mathf.Min(_displayedScore + change, _targetScore);
                }
                else
                {
                    _displayedScore = Mathf.Max(_displayedScore - change, _targetScore);
                }

                if (_scoreText != null)
                {
                    _scoreText.text = _displayedScore.ToString("N0");
                }
            }
        }

        private void UpdateComboDisplay()
        {
            if (_displayedCombo > 0 && _comboTimer > 0)
            {
                _comboTimer -= Time.deltaTime;

                if (_comboTimer <= 0)
                {
                    // 콤보 표시 숨기기
                    if (_comboPanel != null)
                    {
                        _comboPanel.SetActive(false);
                    }
                }
            }
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 점수 설정
        /// </summary>
        public void SetScore(int score)
        {
            _targetScore = score;
        }

        /// <summary>
        /// 점수 즉시 설정 (애니메이션 없이)
        /// </summary>
        public void SetScoreImmediate(int score)
        {
            _targetScore = score;
            _displayedScore = score;

            if (_scoreText != null)
            {
                _scoreText.text = score.ToString("N0");
            }
        }

        /// <summary>
        /// 콤보 설정
        /// </summary>
        public void SetCombo(int combo)
        {
            _displayedCombo = combo;

            if (_comboText != null)
            {
                _comboText.text = combo > 0 ? $"Combo x{combo}" : "";
            }

            if (_comboPanel != null)
            {
                _comboPanel.SetActive(combo > 0);
            }

            if (combo > 0)
            {
                _comboTimer = _comboDisplayDuration;

                // 하이라이트 효과
                if (_comboText != null)
                {
                    _comboText.color = combo >= 5 ? _comboHighlightColor : Color.white;
                }
            }
        }

        /// <summary>
        /// 레벨 설정
        /// </summary>
        public void SetLevel(int level)
        {
            if (_levelText != null)
            {
                _levelText.text = $"Lv.{level}";
            }
        }

        /// <summary>
        /// 경험치 바 설정
        /// </summary>
        public void SetExpProgress(float progress)
        {
            if (_expBar != null)
            {
                _expBar.value = Mathf.Clamp01(progress);
            }
        }

        /// <summary>
        /// 다음 블록 미리보기 설정
        /// </summary>
        public void SetNextBlock(BlockType type, Sprite sprite = null)
        {
            if (_nextBlockPreview != null)
            {
                if (sprite != null)
                {
                    _nextBlockPreview.sprite = sprite;
                    _nextBlockPreview.enabled = true;
                }
                else
                {
                    // 스프라이트가 없으면 색상으로 표시
                    _nextBlockPreview.color = GetBlockColor(type);
                }
            }
        }

        /// <summary>
        /// 아이템 버튼 활성화/비활성화
        /// </summary>
        public void SetItemButtonEnabled(int index, bool enabled)
        {
            if (_itemButtons != null && index >= 0 && index < _itemButtons.Length)
            {
                _itemButtons[index].SetInteractable(enabled);
            }
        }

        /// <summary>
        /// 아이템 버튼 아이콘 설정
        /// </summary>
        public void SetItemButtonIcon(int index, Sprite icon)
        {
            if (_itemButtons != null && index >= 0 && index < _itemButtons.Length)
            {
                _itemButtons[index].SetIcon(icon);
            }
        }

        /// <summary>
        /// 아이템 버튼 수량 설정
        /// </summary>
        public void SetItemButtonCount(int index, int count)
        {
            if (_itemButtons != null && index >= 0 && index < _itemButtons.Length)
            {
                _itemButtons[index].SetCount(count);
            }
        }

        #endregion

        #region 표시/숨김

        protected override void OnShow()
        {
            base.OnShow();

            // 초기값 설정
            _displayedScore = 0;
            _targetScore = 0;

            if (GameManager.Instance != null)
            {
                SetScoreImmediate(GameManager.Instance.CurrentScore);
            }

            SetCombo(0);
        }

        #endregion

        #region 버튼 이벤트

        private void OnSettingsClicked()
        {
            PlayButtonSound();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }
        }

        private void OnRankingClicked()
        {
            PlayButtonSound();
            Debug.Log("[GameUI] Ranking button clicked");
            // TODO: 랭킹 UI 표시
            UIManager.Instance?.ShowUI("RankingUI");
        }

        private void OnPauseClicked()
        {
            PlayButtonSound();
            Debug.Log("[GameUI] Pause button clicked");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }
        }

        private void OnShopClicked()
        {
            PlayButtonSound();
            Debug.Log("[GameUI] Shop button clicked");
            // TODO: 상점 UI 표시
            UIManager.Instance?.ShowUI("ShopUI");
        }

        private void OnItemButtonClicked(int index)
        {
            PlayButtonSound();
            Debug.Log($"[GameUI] Item button {index} clicked");

            // Progression 모듈과 연동하여 아이템 사용
            GameEvents.TriggerItemUsed(index);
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

        #region 유틸리티

        private Color GetBlockColor(BlockType type)
        {
            switch (type)
            {
                case BlockType.Metal: return new Color(0.7f, 0.7f, 0.8f);
                case BlockType.Gem: return new Color(0.9f, 0.3f, 0.9f);
                case BlockType.Glass: return new Color(0.8f, 0.95f, 1f);
                case BlockType.Gravel: return new Color(0.5f, 0.5f, 0.5f);
                case BlockType.Wood: return new Color(0.6f, 0.4f, 0.2f);
                case BlockType.Earth: return new Color(0.4f, 0.3f, 0.2f);
                case BlockType.Water: return new Color(0.3f, 0.6f, 1f);
                case BlockType.Fire: return new Color(1f, 0.5f, 0.1f);
                default: return Color.white;
            }
        }

        #endregion

        #region 게임 이벤트 핸들러

        private void OnScoreChangedHandler(int score)
        {
            SetScore(score);
        }

        private void OnComboChangedHandler(int combo)
        {
            SetCombo(combo);

            // 콤보 효과 애니메이션 (5 이상일 때 특별 효과)
            if (combo >= 5 && _comboText != null)
            {
                StartCoroutine(PlayComboHighlightAnimation());
            }
        }

        private void OnLevelUpHandler(int level)
        {
            SetLevel(level);
        }

        private void OnExpChangedHandler(int current, int required)
        {
            float progress = required > 0 ? (float)current / required : 0f;
            SetExpProgress(progress);
        }

        private System.Collections.IEnumerator PlayComboHighlightAnimation()
        {
            if (_comboText == null) yield break;

            // 스케일 펀치 효과
            var originalScale = _comboText.transform.localScale;
            var targetScale = originalScale * 1.3f;

            float duration = 0.15f;
            float elapsed = 0f;

            // 확대
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                _comboText.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
                yield return null;
            }

            elapsed = 0f;

            // 축소
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                _comboText.transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
                yield return null;
            }

            _comboText.transform.localScale = originalScale;
        }

        #endregion
    }
}
