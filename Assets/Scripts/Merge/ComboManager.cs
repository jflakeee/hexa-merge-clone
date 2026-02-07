using System;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Merge
{
    /// <summary>
    /// 콤보 관리자
    /// 연속 병합 콤보를 추적하고 관리합니다.
    /// </summary>
    public class ComboManager : MonoBehaviour
    {
        #region 싱글톤

        private static ComboManager _instance;
        public static ComboManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ComboManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>콤보 변경 이벤트</summary>
        public event Action<int> OnComboChanged;

        /// <summary>콤보 리셋 이벤트</summary>
        public event Action OnComboReset;

        #endregion

        #region 속성

        private int _currentCombo;
        private float _comboTimer;
        private float _comboTimeWindow;
        private bool _isComboActive;

        /// <summary>현재 콤보 수</summary>
        public int CurrentCombo => _currentCombo;

        /// <summary>콤보 타이머 (남은 시간)</summary>
        public float ComboTimer => _comboTimer;

        /// <summary>콤보 활성화 여부</summary>
        public bool IsComboActive => _isComboActive && _currentCombo > 0;

        /// <summary>콤보 진행률 (0~1)</summary>
        public float ComboProgress => _comboTimeWindow > 0 ? _comboTimer / _comboTimeWindow : 0f;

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

        private void Update()
        {
            if (GameManager.Instance.CurrentState == GameState.Playing)
            {
                UpdateComboTimer();
            }
        }

        private void OnEnable()
        {
            GameEvents.OnGameRestarted += OnGameRestarted;
            GameEvents.OnGameOver += OnGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameRestarted -= OnGameRestarted;
            GameEvents.OnGameOver -= OnGameOver;
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            _currentCombo = 0;
            _comboTimer = 0f;
            _isComboActive = false;

            // 설정에서 콤보 윈도우 시간 가져오기
            if (GameManager.Instance?.Settings != null)
            {
                _comboTimeWindow = GameManager.Instance.Settings.comboTimeWindow;
            }
            else
            {
                _comboTimeWindow = 2f; // 기본값 2초
            }
        }

        #endregion

        #region 콤보 관리

        /// <summary>
        /// 콤보를 증가시킵니다.
        /// </summary>
        public void AddCombo()
        {
            _currentCombo++;
            _comboTimer = _comboTimeWindow;
            _isComboActive = true;

            // 이벤트 발생
            OnComboChanged?.Invoke(_currentCombo);
            GameEvents.TriggerComboChanged(_currentCombo);

            // GameManager에도 동기화
            if (GameManager.Instance != null)
            {
                // GameManager의 콤보는 ComboManager에서 관리하므로 직접 동기화하지 않음
            }

            Debug.Log($"[ComboManager] Combo increased to {_currentCombo}");
        }

        /// <summary>
        /// 콤보를 리셋합니다.
        /// </summary>
        public void ResetCombo()
        {
            if (_currentCombo > 0)
            {
                Debug.Log($"[ComboManager] Combo reset from {_currentCombo}");
            }

            _currentCombo = 0;
            _comboTimer = 0f;
            _isComboActive = false;

            OnComboReset?.Invoke();
            OnComboChanged?.Invoke(0);
            GameEvents.TriggerComboChanged(0);
        }

        /// <summary>
        /// 콤보 타이머를 연장합니다. (아이템 효과용)
        /// </summary>
        /// <param name="additionalTime">추가 시간 (초)</param>
        public void ExtendComboTime(float additionalTime)
        {
            if (_isComboActive)
            {
                _comboTimer += additionalTime;
            }
        }

        /// <summary>
        /// 콤보 윈도우 시간을 설정합니다.
        /// </summary>
        /// <param name="timeWindow">콤보 유지 시간 (초)</param>
        public void SetComboTimeWindow(float timeWindow)
        {
            _comboTimeWindow = Mathf.Max(0.5f, timeWindow);
        }

        /// <summary>
        /// 콤보 윈도우 시간을 반환합니다.
        /// </summary>
        public float GetComboTimeWindow()
        {
            return _comboTimeWindow;
        }

        #endregion

        #region 타이머 업데이트

        private void UpdateComboTimer()
        {
            if (!_isComboActive || _currentCombo <= 0) return;

            _comboTimer -= Time.deltaTime;

            if (_comboTimer <= 0f)
            {
                ResetCombo();
            }
        }

        #endregion

        #region 점수/피치 계산

        /// <summary>
        /// 현재 콤보에 따른 사운드 피치를 반환합니다.
        /// </summary>
        public float GetCurrentPitch()
        {
            if (GameManager.Instance?.Settings != null)
            {
                return GameManager.Instance.Settings.GetPitch(_currentCombo);
            }

            // 기본 계산: 1.0 + (콤보 * 0.1), 최대 2.0
            float pitch = 1.0f + (_currentCombo * 0.1f);
            return Mathf.Min(pitch, 2.0f);
        }

        /// <summary>
        /// 현재 콤보에 따른 점수 보너스 배율을 반환합니다.
        /// </summary>
        public float GetScoreBonus()
        {
            // 콤보당 5% 보너스, 최대 50%
            float bonus = 1f + (_currentCombo * 0.05f);
            return Mathf.Min(bonus, 1.5f);
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameRestarted()
        {
            ResetCombo();
            Initialize();
        }

        private void OnGameOver(int finalScore)
        {
            // 게임 오버 시 콤보 정지 (리셋하지 않고 상태만 정지)
            _isComboActive = false;
        }

        #endregion
    }
}
