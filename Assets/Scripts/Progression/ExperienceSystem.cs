using System;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Progression
{
    /// <summary>
    /// 경험치 시스템
    /// </summary>
    [Serializable]
    public class ExperienceSystem
    {
        #region 설정

        [Header("경험치 설정")]
        [SerializeField] private int _baseExpPerDrop = 10;
        [SerializeField] private int _baseExpPerMerge = 15;
        [SerializeField] private int _comboExpBonus = 5;

        [Header("레벨 설정")]
        [SerializeField] private int _baseExpForLevel = 100;
        [SerializeField] private float _expGrowthRate = 1.2f;
        [SerializeField] private int _maxLevel = 99;

        #endregion

        #region 상태

        private int _currentLevel = 1;
        private int _currentExp = 0;
        private int _totalExp = 0;
        private float _expMultiplier = 1f;

        #endregion

        #region 속성

        /// <summary>현재 레벨</summary>
        public int CurrentLevel => _currentLevel;

        /// <summary>현재 경험치</summary>
        public int CurrentExp => _currentExp;

        /// <summary>총 획득 경험치</summary>
        public int TotalExp => _totalExp;

        /// <summary>다음 레벨까지 필요한 경험치</summary>
        public int ExpToNextLevel => GetExpForLevel(_currentLevel);

        /// <summary>레벨업 진행률 (0~1)</summary>
        public float Progress => ExpToNextLevel > 0 ? (float)_currentExp / ExpToNextLevel : 0f;

        /// <summary>경험치 배율</summary>
        public float ExpMultiplier
        {
            get => _expMultiplier;
            set => _expMultiplier = Mathf.Max(0.1f, value);
        }

        /// <summary>최대 레벨 도달 여부</summary>
        public bool IsMaxLevel => _currentLevel >= _maxLevel;

        #endregion

        #region 이벤트

        /// <summary>경험치 획득 이벤트</summary>
        public event Action<int, int> OnExpGained; // gained, total

        /// <summary>레벨업 이벤트</summary>
        public event Action<int> OnLevelUp;

        #endregion

        #region 초기화

        public ExperienceSystem()
        {
            Reset();
        }

        /// <summary>
        /// 시스템 리셋
        /// </summary>
        public void Reset()
        {
            _currentLevel = 1;
            _currentExp = 0;
            _totalExp = 0;
            _expMultiplier = 1f;
        }

        #endregion

        #region 경험치 계산

        /// <summary>
        /// 레벨업에 필요한 경험치 계산
        /// </summary>
        public int GetExpForLevel(int level)
        {
            if (level <= 0) return _baseExpForLevel;
            return Mathf.RoundToInt(_baseExpForLevel * Mathf.Pow(_expGrowthRate, level - 1));
        }

        /// <summary>
        /// 드롭 경험치 계산
        /// </summary>
        public int CalculateDropExp()
        {
            return Mathf.RoundToInt(_baseExpPerDrop * _expMultiplier);
        }

        /// <summary>
        /// 병합 경험치 계산
        /// </summary>
        public int CalculateMergeExp(int mergedCount, int resultLevel)
        {
            int baseExp = _baseExpPerMerge * mergedCount;
            int levelBonus = resultLevel * 5;
            return Mathf.RoundToInt((baseExp + levelBonus) * _expMultiplier);
        }

        /// <summary>
        /// 콤보 보너스 경험치 계산
        /// </summary>
        public int CalculateComboExp(int comboCount)
        {
            if (comboCount <= 0) return 0;
            return Mathf.RoundToInt(_comboExpBonus * comboCount * _expMultiplier);
        }

        #endregion

        #region 경험치 획득

        /// <summary>
        /// 경험치 추가
        /// </summary>
        /// <param name="amount">획득량</param>
        /// <returns>레벨업 발생 여부</returns>
        public bool AddExperience(int amount)
        {
            if (IsMaxLevel) return false;
            if (amount <= 0) return false;

            _currentExp += amount;
            _totalExp += amount;

            OnExpGained?.Invoke(amount, _totalExp);
            GameEvents.TriggerExpChanged(_currentExp, ExpToNextLevel);

            // 레벨업 체크
            return CheckLevelUp();
        }

        /// <summary>
        /// 드롭으로 경험치 획득
        /// </summary>
        public bool AddDropExp()
        {
            return AddExperience(CalculateDropExp());
        }

        /// <summary>
        /// 병합으로 경험치 획득
        /// </summary>
        public bool AddMergeExp(int mergedCount, int resultLevel, int comboCount = 0)
        {
            int mergeExp = CalculateMergeExp(mergedCount, resultLevel);
            int comboExp = CalculateComboExp(comboCount);
            return AddExperience(mergeExp + comboExp);
        }

        #endregion

        #region 레벨업

        /// <summary>
        /// 레벨업 체크
        /// </summary>
        private bool CheckLevelUp()
        {
            if (IsMaxLevel) return false;

            int expNeeded = ExpToNextLevel;

            if (_currentExp >= expNeeded)
            {
                _currentExp -= expNeeded;
                _currentLevel++;

                OnLevelUp?.Invoke(_currentLevel);
                GameEvents.TriggerLevelUp(_currentLevel);

                Debug.Log($"[ExperienceSystem] Level Up! New Level: {_currentLevel}");

                // 연속 레벨업 체크 (남은 경험치로 추가 레벨업 가능)
                if (_currentExp >= ExpToNextLevel && !IsMaxLevel)
                {
                    CheckLevelUp();
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// 강제 레벨업
        /// </summary>
        public void ForceLevelUp()
        {
            if (IsMaxLevel) return;

            _currentLevel++;
            _currentExp = 0;

            OnLevelUp?.Invoke(_currentLevel);
            GameEvents.TriggerLevelUp(_currentLevel);
        }

        /// <summary>
        /// 레벨 설정
        /// </summary>
        public void SetLevel(int level)
        {
            _currentLevel = Mathf.Clamp(level, 1, _maxLevel);
            _currentExp = 0;
        }

        #endregion

        #region 저장/로드

        /// <summary>
        /// 상태 저장 데이터 반환
        /// </summary>
        public ExperienceSaveData GetSaveData()
        {
            return new ExperienceSaveData
            {
                level = _currentLevel,
                currentExp = _currentExp,
                totalExp = _totalExp
            };
        }

        /// <summary>
        /// 상태 로드
        /// </summary>
        public void LoadSaveData(ExperienceSaveData data)
        {
            if (data == null) return;

            _currentLevel = data.level;
            _currentExp = data.currentExp;
            _totalExp = data.totalExp;
        }

        #endregion
    }

    /// <summary>
    /// 경험치 저장 데이터
    /// </summary>
    [Serializable]
    public class ExperienceSaveData
    {
        public int level;
        public int currentExp;
        public int totalExp;
    }
}
