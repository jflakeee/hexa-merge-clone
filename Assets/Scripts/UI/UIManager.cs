using System;
using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.UI
{
    /// <summary>
    /// UI 관리자
    /// 모든 UI 화면의 표시/숨김을 관리합니다.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        #region 싱글톤

        private static UIManager _instance;
        public static UIManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<UIManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region UI 참조

        [Header("UI 화면")]
        [SerializeField] private MainMenuUI _mainMenuUI;
        [SerializeField] private GameUI _gameUI;
        [SerializeField] private SettingsUI _settingsUI;
        [SerializeField] private PauseMenuUI _pauseMenuUI;
        [SerializeField] private GameOverUI _gameOverUI;
        [SerializeField] private LevelUpUI _levelUpUI;

        [Header("공용 UI")]
        [SerializeField] private GameObject _loadingScreen;
        [SerializeField] private Canvas _mainCanvas;

        #endregion

        #region 속성

        /// <summary>메인 메뉴 UI</summary>
        public MainMenuUI MainMenu => _mainMenuUI;

        /// <summary>게임 UI</summary>
        public GameUI Game => _gameUI;

        /// <summary>설정 UI</summary>
        public SettingsUI Settings => _settingsUI;

        /// <summary>일시정지 메뉴 UI</summary>
        public PauseMenuUI PauseMenu => _pauseMenuUI;

        /// <summary>게임오버 UI</summary>
        public GameOverUI GameOver => _gameOverUI;

        /// <summary>레벨업 UI</summary>
        public LevelUpUI LevelUp => _levelUpUI;

        /// <summary>현재 활성화된 화면</summary>
        public UIScreen CurrentScreen { get; private set; }

        private System.Action _rankingAction;
        private System.Action _watchAdAction;
        private System.Action _shopAction;
        private System.Action<string> _purchaseAction;

        #endregion

        #region 이벤트

        /// <summary>화면 전환 이벤트</summary>
        public event Action<UIScreen, UIScreen> OnScreenChanged;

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

            Initialize();
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += OnGameStateChanged;
            GameEvents.OnScoreChanged += OnScoreChanged;
            GameEvents.OnComboChanged += OnComboChanged;
            GameEvents.OnLevelUp += OnLevelUp;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= OnGameStateChanged;
            GameEvents.OnScoreChanged -= OnScoreChanged;
            GameEvents.OnComboChanged -= OnComboChanged;
            GameEvents.OnLevelUp -= OnLevelUp;
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            // 모든 화면 숨기기
            HideAllScreens();
            CurrentScreen = UIScreen.None;

            // 초기 상태에 맞는 UI 표시
            ShowMainMenu();
        }

        #endregion

        #region 화면 전환

        /// <summary>
        /// 메인 메뉴 표시
        /// </summary>
        public void ShowMainMenu()
        {
            SwitchScreen(UIScreen.MainMenu);
            if (_mainMenuUI != null) _mainMenuUI.Show();
        }

        /// <summary>
        /// 게임 UI 표시
        /// </summary>
        public void ShowGameUI()
        {
            SwitchScreen(UIScreen.Game);
            if (_gameUI != null) _gameUI.Show();
        }

        /// <summary>
        /// 설정 화면 표시
        /// </summary>
        public void ShowSettings()
        {
            // 설정은 오버레이로 표시
            if (_settingsUI != null) _settingsUI.Show();
        }

        /// <summary>
        /// 일시정지 메뉴 표시
        /// </summary>
        public void ShowPauseMenu()
        {
            if (_pauseMenuUI != null) _pauseMenuUI.Show();
        }

        /// <summary>
        /// 게임오버 화면 표시
        /// </summary>
        /// <param name="score">최종 점수</param>
        /// <param name="highScore">최고 점수</param>
        public void ShowGameOver(int score, int highScore)
        {
            SwitchScreen(UIScreen.GameOver);
            if (_gameOverUI != null)
            {
                _gameOverUI.SetScores(score, highScore);
                _gameOverUI.Show();
            }
        }

        /// <summary>
        /// 레벨업 선택 화면 표시
        /// </summary>
        /// <param name="items">선택 가능한 아이템 목록</param>
        public void ShowLevelUpSelection(List<object> items)
        {
            if (_levelUpUI != null)
            {
                _levelUpUI.ShowItems(items);
                _levelUpUI.Show();
            }
        }

        /// <summary>
        /// 랭킹 화면 표시 (외부에서 설정한 액션 호출)
        /// </summary>
        public void ShowRanking()
        {
            _rankingAction?.Invoke();
        }

        /// <summary>
        /// 랭킹 표시 액션 설정 (Assembly-CSharp에서 RankingUI 연결용)
        /// </summary>
        public void SetRankingAction(System.Action action)
        {
            _rankingAction = action;
        }

        /// <summary>
        /// 광고 시청 (외부에서 설정한 액션 호출)
        /// </summary>
        public void WatchAd()
        {
            _watchAdAction?.Invoke();
        }

        /// <summary>
        /// 광고 시청 액션 설정 (Assembly-CSharp에서 AdManager 연결용)
        /// </summary>
        public void SetWatchAdAction(System.Action action)
        {
            _watchAdAction = action;
        }

        /// <summary>
        /// 상점 화면 표시
        /// </summary>
        public void ShowShop()
        {
            _shopAction?.Invoke();
        }

        /// <summary>
        /// 상점 화면 숨기기
        /// </summary>
        public void HideShop()
        {
            // ShopUI가 직접 Hide() 호출
        }

        /// <summary>
        /// 상점 표시 액션 설정 (Assembly-CSharp에서 ShopUI 연결용)
        /// </summary>
        public void SetShopAction(System.Action action)
        {
            _shopAction = action;
        }

        /// <summary>
        /// 상품 구매 (외부에서 설정한 액션 호출)
        /// </summary>
        public void PurchaseProduct(string productId)
        {
            _purchaseAction?.Invoke(productId);
        }

        /// <summary>
        /// 구매 액션 설정 (Assembly-CSharp에서 IAPManager 연결용)
        /// </summary>
        public void SetPurchaseAction(System.Action<string> action)
        {
            _purchaseAction = action;
        }

        /// <summary>
        /// 로딩 화면 표시/숨김
        /// </summary>
        public void SetLoadingVisible(bool visible)
        {
            if (_loadingScreen != null)
            {
                _loadingScreen.SetActive(visible);
            }
        }

        /// <summary>
        /// 모든 화면 숨기기
        /// </summary>
        public void HideAllScreens()
        {
            if (_mainMenuUI != null) _mainMenuUI.Hide();
            if (_gameUI != null) _gameUI.Hide();
            if (_settingsUI != null) _settingsUI.Hide();
            if (_pauseMenuUI != null) _pauseMenuUI.Hide();
            if (_gameOverUI != null) _gameOverUI.Hide();
            if (_levelUpUI != null) _levelUpUI.Hide();
        }

        private void SwitchScreen(UIScreen newScreen)
        {
            UIScreen previousScreen = CurrentScreen;

            // 이전 화면 숨기기
            HideScreen(CurrentScreen);

            // 새 화면으로 전환
            CurrentScreen = newScreen;

            OnScreenChanged?.Invoke(previousScreen, newScreen);
        }

        private void HideScreen(UIScreen screen)
        {
            switch (screen)
            {
                case UIScreen.MainMenu:
                    if (_mainMenuUI != null) _mainMenuUI.Hide();
                    break;
                case UIScreen.Game:
                    if (_gameUI != null) _gameUI.Hide();
                    break;
                case UIScreen.GameOver:
                    if (_gameOverUI != null) _gameOverUI.Hide();
                    break;
            }
        }

        #endregion

        #region UI 업데이트

        /// <summary>
        /// 점수 업데이트
        /// </summary>
        public void UpdateScore(int score)
        {
            if (_gameUI != null)
            {
                _gameUI.SetScore(score);
            }
        }

        /// <summary>
        /// 콤보 업데이트
        /// </summary>
        public void UpdateCombo(int combo)
        {
            if (_gameUI != null)
            {
                _gameUI.SetCombo(combo);
            }
        }

        /// <summary>
        /// 레벨 업데이트
        /// </summary>
        public void UpdateLevel(int level)
        {
            if (_gameUI != null)
            {
                _gameUI.SetLevel(level);
            }
        }

        /// <summary>
        /// 경험치 바 업데이트
        /// </summary>
        public void UpdateExpBar(float progress)
        {
            if (_gameUI != null)
            {
                _gameUI.SetExpProgress(progress);
            }
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    ShowMainMenu();
                    break;
                case GameState.Playing:
                    ShowGameUI();
                    if (_pauseMenuUI != null) _pauseMenuUI.Hide();
                    break;
                case GameState.Paused:
                    ShowPauseMenu();
                    break;
                case GameState.GameOver:
                    int score = GameManager.Instance?.Score ?? 0;
                    int highScore = GameManager.Instance?.HighScore ?? 0;
                    ShowGameOver(score, highScore);
                    break;
                case GameState.LevelUp:
                    // LevelUp 이벤트에서 처리
                    break;
            }
        }

        private void OnScoreChanged(int score)
        {
            UpdateScore(score);
        }

        private void OnComboChanged(int combo)
        {
            UpdateCombo(combo);
        }

        private void OnLevelUp(int level)
        {
            UpdateLevel(level);
            // 레벨업 UI는 Progression 모듈에서 아이템 목록과 함께 호출
        }

        #endregion
    }

    /// <summary>
    /// UI 화면 열거형
    /// </summary>
    public enum UIScreen
    {
        None,
        MainMenu,
        Game,
        Settings,
        Pause,
        GameOver,
        LevelUp,
        Shop
    }
}
