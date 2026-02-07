using UnityEngine;

namespace HexaMerge.Core
{
    /// <summary>
    /// 게임 중앙 관리자 (싱글톤)
    /// 게임 상태, 점수, 난수 생성 등을 관리합니다.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region 싱글톤

        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GameManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("GameManager");
                        _instance = go.AddComponent<GameManager>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("설정")]
        [SerializeField] private GameSettings _settings;
        public GameSettings Settings => _settings;

        #endregion

        #region 게임 상태

        private GameState _currentState = GameState.MainMenu;
        public GameState CurrentState
        {
            get => _currentState;
            private set
            {
                if (_currentState != value)
                {
                    _currentState = value;
                    GameEvents.TriggerGameStateChanged(value);
                }
            }
        }

        #endregion

        #region 점수

        private int _score;
        public int Score
        {
            get => _score;
            private set
            {
                if (_score != value)
                {
                    _score = value;
                    GameEvents.TriggerScoreChanged(value);
                    CheckHighScore();
                }
            }
        }

        private int _highScore;
        public int HighScore
        {
            get => _highScore;
            private set
            {
                if (_highScore != value)
                {
                    _highScore = value;
                    PlayerPrefs.SetInt("HighScore", value);
                    PlayerPrefs.Save();
                    GameEvents.TriggerHighScoreUpdated(value);
                }
            }
        }

        #endregion

        #region 콤보

        private int _combo;
        public int Combo
        {
            get => _combo;
            private set
            {
                if (_combo != value)
                {
                    _combo = value;
                    GameEvents.TriggerComboChanged(value);
                }
            }
        }

        private float _comboTimer;

        #endregion

        #region 난수

        private SeededRandom _random;
        public SeededRandom Random => _random;

        private int? _currentSeed;
        public int? CurrentSeed => _currentSeed;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            // 싱글톤 설정
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // 초기화
            Initialize();
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                UpdateComboTimer();
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            // 설정 로드
            if (_settings == null)
            {
                _settings = ScriptableObject.CreateInstance<GameSettings>();
            }
            _settings.LoadFromPlayerPrefs();

            // 최고 점수 로드
            _highScore = PlayerPrefs.GetInt("HighScore", 0);

            // 기본 난수 생성기
            _random = new SeededRandom(UnityEngine.Random.Range(0, int.MaxValue));
        }

        #endregion

        #region 게임 상태 제어

        /// <summary>
        /// 게임을 시작합니다.
        /// </summary>
        /// <param name="seed">시드 값 (null이면 랜덤)</param>
        public void StartGame(int? seed = null)
        {
            // 시드 설정
            _currentSeed = seed;
            if (seed.HasValue)
            {
                _random = new SeededRandom(seed.Value);
            }
            else
            {
                _random = new SeededRandom(UnityEngine.Random.Range(0, int.MaxValue));
            }

            // 상태 초기화
            ResetGameState();

            // 상태 변경
            CurrentState = GameState.Playing;
            GameEvents.TriggerGameStarted();
        }

        /// <summary>
        /// 일간 도전 모드로 게임을 시작합니다.
        /// </summary>
        public void StartDailyChallenge()
        {
            StartGame(SeededRandom.GetDailySeed());
        }

        /// <summary>
        /// 게임을 일시정지합니다.
        /// </summary>
        public void PauseGame()
        {
            if (CurrentState == GameState.Playing)
            {
                CurrentState = GameState.Paused;
                Time.timeScale = 0f;
                GameEvents.TriggerGamePaused();
            }
        }

        /// <summary>
        /// 게임을 재개합니다.
        /// </summary>
        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                CurrentState = GameState.Playing;
                Time.timeScale = 1f;
                GameEvents.TriggerGameResumed();
            }
        }

        /// <summary>
        /// 레벨업 화면을 표시합니다.
        /// </summary>
        public void ShowLevelUp()
        {
            if (CurrentState == GameState.Playing)
            {
                CurrentState = GameState.LevelUp;
                Time.timeScale = 0f;
            }
        }

        /// <summary>
        /// 레벨업 선택 후 게임을 계속합니다.
        /// </summary>
        public void ContinueAfterLevelUp()
        {
            if (CurrentState == GameState.LevelUp)
            {
                CurrentState = GameState.Playing;
                Time.timeScale = 1f;
            }
        }

        /// <summary>
        /// 게임 오버 처리를 합니다.
        /// </summary>
        public void GameOver()
        {
            if (CurrentState == GameState.Playing || CurrentState == GameState.LevelUp)
            {
                CurrentState = GameState.GameOver;
                Time.timeScale = 1f;
                GameEvents.TriggerGameOver(_score);
            }
        }

        /// <summary>
        /// 게임을 재시작합니다.
        /// </summary>
        public void RestartGame()
        {
            StartGame(_currentSeed);
            GameEvents.TriggerGameRestarted();
        }

        /// <summary>
        /// 메인 메뉴로 돌아갑니다.
        /// </summary>
        public void ReturnToMainMenu()
        {
            // 먼저 Time.timeScale 복원 (일시정지/레벨업 상태에서 호출될 수 있음)
            Time.timeScale = 1f;

            // 게임 상태 초기화
            ResetGameState();

            // 현재 시드 초기화
            _currentSeed = null;

            // 상태 변경 (이벤트 트리거)
            CurrentState = GameState.MainMenu;

            // 게임 재시작 이벤트 발생 (각 매니저에서 상태 초기화)
            GameEvents.TriggerGameRestarted();

            Debug.Log("[GameManager] Returned to main menu");
        }

        private void ResetGameState()
        {
            Score = 0;
            Combo = 0;
            _comboTimer = 0f;
        }

        #endregion

        #region 점수 관리

        /// <summary>
        /// 점수를 추가합니다.
        /// </summary>
        /// <param name="baseScore">기본 점수</param>
        /// <param name="mergeCount">병합된 블록 수</param>
        public void AddScore(int baseScore, int mergeCount = 0)
        {
            int multiplier = _settings.GetMergeMultiplier(mergeCount);
            int scoreToAdd = baseScore * multiplier;
            Score += scoreToAdd;
        }

        /// <summary>
        /// 점수를 직접 설정합니다. (테스트용)
        /// </summary>
        public void SetScore(int score)
        {
            Score = score;
        }

        private void CheckHighScore()
        {
            if (_score > _highScore)
            {
                HighScore = _score;
            }
        }

        #endregion

        #region 콤보 관리

        /// <summary>
        /// 콤보를 증가시킵니다.
        /// </summary>
        public void AddCombo()
        {
            Combo++;
            _comboTimer = _settings.comboTimeWindow;
        }

        /// <summary>
        /// 콤보를 리셋합니다.
        /// </summary>
        public void ResetCombo()
        {
            Combo = 0;
            _comboTimer = 0f;
        }

        private void UpdateComboTimer()
        {
            if (_combo > 0 && _comboTimer > 0)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0)
                {
                    ResetCombo();
                }
            }
        }

        #endregion

        #region WebGL 인터페이스 (Playwright 테스트용)

#if UNITY_WEBGL
        /// <summary>
        /// JavaScript에서 호출 가능한 게임 상태 반환
        /// </summary>
        public string GetGameStateString()
        {
            return CurrentState.ToString();
        }
#endif

        #endregion
    }
}
