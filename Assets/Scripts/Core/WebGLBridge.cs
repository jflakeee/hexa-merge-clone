using UnityEngine;
using System.Runtime.InteropServices;

namespace HexaMerge.Core
{
    /// <summary>
    /// WebGL JavaScript 인터페이스
    /// Playwright 테스트를 위한 JavaScript 연동 기능
    /// </summary>
    public class WebGLBridge : MonoBehaviour
    {
        #region 싱글톤

        private static WebGLBridge _instance;
        public static WebGLBridge Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<WebGLBridge>();
                }
                return _instance;
            }
        }

        #endregion

        #region JavaScript 함수 선언

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void UpdateGameState(string state);

        [DllImport("__Internal")]
        private static extern void UpdateScore(int score);

        [DllImport("__Internal")]
        private static extern void UpdateCombo(int combo);

        [DllImport("__Internal")]
        private static extern void OnBlockDropped(int blockType, int x, int y);

        [DllImport("__Internal")]
        private static extern void OnBlocksMerged(int count, int level);
#endif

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

            InitializeJavaScriptInterface();
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnScoreChanged += HandleScoreChanged;
            GameEvents.OnComboChanged += HandleComboChanged;
            GameEvents.OnBlockDropped += HandleBlockDropped;
            GameEvents.OnBlocksMerged += HandleBlocksMerged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnScoreChanged -= HandleScoreChanged;
            GameEvents.OnComboChanged -= HandleComboChanged;
            GameEvents.OnBlockDropped -= HandleBlockDropped;
            GameEvents.OnBlocksMerged -= HandleBlocksMerged;
        }

        #endregion

        #region JavaScript 초기화

        private void InitializeJavaScriptInterface()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // JavaScript 인터페이스 초기화
            Application.ExternalEval(@"
                window.gameState = 'MainMenu';
                window.currentScore = 0;
                window.currentCombo = 0;
                window.highScore = 0;

                // 게임 제어 함수
                window.startGame = function(seed) {
                    SendMessage('WebGLBridge', 'JS_StartGame', seed || '');
                };

                window.pauseGame = function() {
                    SendMessage('WebGLBridge', 'JS_PauseGame', '');
                };

                window.resumeGame = function() {
                    SendMessage('WebGLBridge', 'JS_ResumeGame', '');
                };

                window.triggerGameOver = function() {
                    SendMessage('WebGLBridge', 'JS_TriggerGameOver', '');
                };

                window.restartGame = function() {
                    SendMessage('WebGLBridge', 'JS_RestartGame', '');
                };

                // 테스트용 함수
                window.setScore = function(score) {
                    SendMessage('WebGLBridge', 'JS_SetScore', score.toString());
                };

                window.resetScore = function() {
                    SendMessage('WebGLBridge', 'JS_ResetScore', '');
                };

                window.triggerMerge = function(count) {
                    SendMessage('WebGLBridge', 'JS_TriggerMerge', count.toString());
                };

                window.triggerLevelUp = function() {
                    SendMessage('WebGLBridge', 'JS_TriggerLevelUp', '');
                };

                window.getCurrentCombo = function() {
                    return window.currentCombo;
                };

                window.resetCombo = function() {
                    SendMessage('WebGLBridge', 'JS_ResetCombo', '');
                };

                window.setCombo = function(combo) {
                    SendMessage('WebGLBridge', 'JS_SetCombo', combo.toString());
                };

                // 설정 함수
                window.setDropDuration = function(ms) {
                    SendMessage('WebGLBridge', 'JS_SetDropDuration', ms.toString());
                };

                window.setMergeDuration = function(ms) {
                    SendMessage('WebGLBridge', 'JS_SetMergeDuration', ms.toString());
                };

                window.getDropDuration = function() {
                    return window._dropDuration || 200;
                };

                window.getMergeDuration = function() {
                    return window._mergeDuration || 150;
                };

                window.setSoundEnabled = function(enabled) {
                    SendMessage('WebGLBridge', 'JS_SetSoundEnabled', enabled ? '1' : '0');
                };

                window.isSoundEnabled = function() {
                    return window._soundEnabled !== false;
                };

                console.log('HexaMerge WebGL Bridge initialized');
            ");
#endif
        }

        #endregion

        #region 이벤트 핸들러

        private void HandleGameStateChanged(GameState state)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalEval($"window.gameState = '{state}';");
            UpdateGameState(state.ToString());
#endif
        }

        private void HandleScoreChanged(int score)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalEval($"window.currentScore = {score};");
            UpdateScore(score);
#endif
        }

        private void HandleComboChanged(int combo)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalEval($"window.currentCombo = {combo};");
            UpdateCombo(combo);
#endif
        }

        private void HandleBlockDropped(int blockType, Vector2Int position)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            OnBlockDropped(blockType, position.x, position.y);
#endif
        }

        private void HandleBlocksMerged(int count, int level)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            OnBlocksMerged(count, level);
#endif
        }

        #endregion

        #region JavaScript에서 호출되는 메서드

        public void JS_StartGame(string seedStr)
        {
            int? seed = null;
            if (!string.IsNullOrEmpty(seedStr) && int.TryParse(seedStr, out int parsedSeed))
            {
                seed = parsedSeed;
            }
            GameManager.Instance.StartGame(seed);
        }

        public void JS_PauseGame(string _)
        {
            GameManager.Instance.PauseGame();
        }

        public void JS_ResumeGame(string _)
        {
            GameManager.Instance.ResumeGame();
        }

        public void JS_TriggerGameOver(string _)
        {
            GameManager.Instance.GameOver();
        }

        public void JS_RestartGame(string _)
        {
            GameManager.Instance.RestartGame();
        }

        public void JS_SetScore(string scoreStr)
        {
            if (int.TryParse(scoreStr, out int score))
            {
                GameManager.Instance.SetScore(score);
            }
        }

        public void JS_ResetScore(string _)
        {
            GameManager.Instance.SetScore(0);
        }

        public void JS_TriggerMerge(string countStr)
        {
            if (int.TryParse(countStr, out int count))
            {
                // 테스트용 병합 트리거
                GameManager.Instance.AddScore(GameManager.Instance.Settings.baseScore, count);
                GameManager.Instance.AddCombo();
            }
        }

        public void JS_TriggerLevelUp(string _)
        {
            GameManager.Instance.ShowLevelUp();
        }

        public void JS_ResetCombo(string _)
        {
            GameManager.Instance.ResetCombo();
        }

        public void JS_SetCombo(string comboStr)
        {
            // 직접 콤보 설정은 테스트용으로만 사용
            if (int.TryParse(comboStr, out int combo))
            {
                for (int i = 0; i < combo; i++)
                {
                    GameManager.Instance.AddCombo();
                }
            }
        }

        public void JS_SetDropDuration(string msStr)
        {
            if (int.TryParse(msStr, out int ms))
            {
                GameManager.Instance.Settings.dropDurationMs = ms;
#if UNITY_WEBGL && !UNITY_EDITOR
                Application.ExternalEval($"window._dropDuration = {ms};");
#endif
            }
        }

        public void JS_SetMergeDuration(string msStr)
        {
            if (int.TryParse(msStr, out int ms))
            {
                GameManager.Instance.Settings.mergeDurationMs = ms;
#if UNITY_WEBGL && !UNITY_EDITOR
                Application.ExternalEval($"window._mergeDuration = {ms};");
#endif
            }
        }

        public void JS_SetSoundEnabled(string enabledStr)
        {
            bool enabled = enabledStr == "1";
            GameManager.Instance.Settings.soundEnabled = enabled;
#if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalEval($"window._soundEnabled = {(enabled ? "true" : "false")};");
#endif
        }

        #endregion
    }
}
