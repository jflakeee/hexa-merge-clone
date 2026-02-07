using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Progression
{
    /// <summary>
    /// 성장 관리자
    /// 뱀서라이크 스타일의 경험치/레벨업/아이템 시스템을 관리합니다.
    /// </summary>
    public class ProgressionManager : MonoBehaviour
    {
        #region 싱글톤

        private static ProgressionManager _instance;
        public static ProgressionManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ProgressionManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>레벨업 이벤트</summary>
        public event Action<int> OnLevelUp;

        /// <summary>아이템 획득 이벤트</summary>
        public event Action<Item> OnItemAcquired;

        /// <summary>아이템 레벨업 이벤트</summary>
        public event Action<Item> OnItemUpgraded;

        /// <summary>레벨업 선택 시작 이벤트</summary>
        public event Action<List<Item>> OnLevelUpSelectionStart;

        /// <summary>레벨업 선택 완료 이벤트</summary>
        public event Action<Item> OnLevelUpSelectionComplete;

        #endregion

        #region 설정

        [Header("데이터")]
        [SerializeField] private ItemDatabase _itemDatabase;

        [Header("레벨업 설정")]
        [SerializeField] private int _choiceCount = 3;
        [SerializeField] private bool _pauseOnLevelUp = true;

        #endregion

        #region 컴포넌트

        [SerializeField]
        private ExperienceSystem _expSystem = new ExperienceSystem();

        #endregion

        #region 상태

        private List<Item> _ownedItems = new List<Item>();
        private List<Item> _currentChoices = new List<Item>();
        private bool _isSelectingItem;
        private int _dropCount;

        #endregion

        #region 아이템 효과 속성

        /// <summary>점수 배율 (기본 1.0)</summary>
        public float ScoreMultiplier { get; set; } = 1f;

        /// <summary>경험치 배율 (기본 1.0)</summary>
        public float ExpMultiplier
        {
            get => _expSystem.ExpMultiplier;
            set => _expSystem.ExpMultiplier = value;
        }

        /// <summary>콤보 시간 보너스 (초)</summary>
        public float ComboTimeBonus { get; set; } = 0f;

        /// <summary>블록 제거 빈도 (0이면 비활성)</summary>
        public int BlockRemoveFrequency { get; set; } = 0;

        /// <summary>블록 변환 빈도 (0이면 비활성)</summary>
        public int BlockConvertFrequency { get; set; } = 0;

        /// <summary>블록 시작 레벨</summary>
        public int StartBlockLevel { get; set; } = 1;

        /// <summary>병합 범위 보너스</summary>
        public int MergeRangeBonus { get; set; } = 0;

        /// <summary>자석 강도</summary>
        public float MagnetStrength { get; set; } = 0f;

        /// <summary>더블 점수 확률</summary>
        public float DoubleScoreChance { get; set; } = 0f;

        /// <summary>폭탄 범위</summary>
        public int BombRange { get; set; } = 0;

        #endregion

        #region 속성

        /// <summary>현재 레벨</summary>
        public int CurrentLevel => _expSystem.CurrentLevel;

        /// <summary>현재 경험치</summary>
        public int CurrentExp => _expSystem.CurrentExp;

        /// <summary>다음 레벨까지 필요 경험치</summary>
        public int ExpToNextLevel => _expSystem.ExpToNextLevel;

        /// <summary>경험치 진행률</summary>
        public float ExpProgress => _expSystem.Progress;

        /// <summary>보유 아이템 목록</summary>
        public IReadOnlyList<Item> OwnedItems => _ownedItems;

        /// <summary>아이템 선택 중 여부</summary>
        public bool IsSelectingItem => _isSelectingItem;

        /// <summary>아이템 데이터베이스</summary>
        public ItemDatabase ItemDatabase => _itemDatabase;

        /// <summary>드롭 카운트</summary>
        public int DropCount => _dropCount;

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
            SubscribeEvents();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            _ownedItems = new List<Item>();
            _currentChoices = new List<Item>();
            _isSelectingItem = false;
            _dropCount = 0;

            // 경험치 시스템 이벤트 연결
            _expSystem.OnLevelUp += HandleLevelUp;

            // 효과 초기화
            ItemEffectSystem.ResetAllEffects();
        }

        private void SubscribeEvents()
        {
            GameEvents.OnGameRestarted += OnGameRestarted;
            GameEvents.OnBlockDropped += OnBlockDropped;
            GameEvents.OnBlocksMerged += OnBlocksMerged;
        }

        private void UnsubscribeEvents()
        {
            GameEvents.OnGameRestarted -= OnGameRestarted;
            GameEvents.OnBlockDropped -= OnBlockDropped;
            GameEvents.OnBlocksMerged -= OnBlocksMerged;
        }

        #endregion

        #region 경험치

        /// <summary>
        /// 경험치 추가
        /// </summary>
        public void AddExperience(int amount)
        {
            _expSystem.AddExperience(amount);
        }

        /// <summary>
        /// 경험치 진행률 반환
        /// </summary>
        public float GetExpProgress()
        {
            return _expSystem.Progress;
        }

        #endregion

        #region 레벨업

        private void HandleLevelUp(int newLevel)
        {
            OnLevelUp?.Invoke(newLevel);

            if (_pauseOnLevelUp)
            {
                StartLevelUpSelection();
            }
        }

        /// <summary>
        /// 레벨업 선택 시작
        /// </summary>
        public void StartLevelUpSelection()
        {
            if (_isSelectingItem) return;

            _isSelectingItem = true;

            // 게임 상태 변경
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.LevelUp);
            }

            // 선택지 생성
            _currentChoices = GetLevelUpChoices(_choiceCount);

            OnLevelUpSelectionStart?.Invoke(_currentChoices);

            // UI 표시
            var uiManager = FindObjectOfType<UI.UIManager>();
            if (uiManager != null)
            {
                uiManager.ShowLevelUpSelection(_currentChoices.Cast<object>().ToList());
            }

            Debug.Log($"[ProgressionManager] Level up! Choices: {string.Join(", ", _currentChoices.Select(i => i.displayName))}");
        }

        /// <summary>
        /// 레벨업 선택지 생성
        /// </summary>
        public List<Item> GetLevelUpChoices(int count)
        {
            if (_itemDatabase == null)
            {
                Debug.LogWarning("[ProgressionManager] ItemDatabase not assigned!");
                return new List<Item>();
            }

            return _itemDatabase.GetLevelUpChoices(count, _ownedItems);
        }

        /// <summary>
        /// 아이템 선택
        /// </summary>
        public void SelectItem(int index)
        {
            if (!_isSelectingItem) return;
            if (index < 0 || index >= _currentChoices.Count) return;

            Item selected = _currentChoices[index];
            SelectItem(selected);
        }

        /// <summary>
        /// 아이템 선택
        /// </summary>
        public void SelectItem(Item item)
        {
            if (!_isSelectingItem) return;
            if (item == null) return;

            // 이미 보유 중인지 확인
            var existing = _ownedItems.FirstOrDefault(i => i.id == item.id);

            if (existing != null)
            {
                // 레벨업
                if (existing.LevelUp())
                {
                    OnItemUpgraded?.Invoke(existing);
                    Debug.Log($"[ProgressionManager] Item upgraded: {existing.displayName} -> Lv.{existing.level}");
                }
            }
            else
            {
                // 새 아이템 추가
                var newItem = item.Clone();
                newItem.SetLevel(1);
                _ownedItems.Add(newItem);
                OnItemAcquired?.Invoke(newItem);
                Debug.Log($"[ProgressionManager] New item acquired: {newItem.displayName}");
            }

            // 효과 재적용
            ItemEffectSystem.ReapplyAllEffects();

            // 선택 완료
            CompleteLevelUpSelection(item);
        }

        /// <summary>
        /// 레벨업 선택 건너뛰기
        /// </summary>
        public void SkipLevelUpSelection()
        {
            if (!_isSelectingItem) return;

            CompleteLevelUpSelection(null);
        }

        /// <summary>
        /// 선택지 리롤
        /// </summary>
        public void RerollChoices()
        {
            if (!_isSelectingItem) return;

            // 리롤 비용 차감 (코인 시스템 연동 필요)

            _currentChoices = GetLevelUpChoices(_choiceCount);
            OnLevelUpSelectionStart?.Invoke(_currentChoices);

            // UI 업데이트
            var uiManager = FindObjectOfType<UI.UIManager>();
            if (uiManager != null && uiManager.LevelUp != null)
            {
                uiManager.LevelUp.ShowItems(_currentChoices.Cast<object>().ToList());
            }
        }

        private void CompleteLevelUpSelection(Item selected)
        {
            _isSelectingItem = false;
            _currentChoices.Clear();

            OnLevelUpSelectionComplete?.Invoke(selected);

            // 게임 재개
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        #endregion

        #region 아이템 관리

        /// <summary>
        /// 아이템 보유 여부 확인
        /// </summary>
        public bool HasItem(string itemId)
        {
            return _ownedItems.Any(i => i.id == itemId);
        }

        /// <summary>
        /// 아이템 타입 보유 여부 확인
        /// </summary>
        public bool HasItemType(ItemType type)
        {
            return _ownedItems.Any(i => i.itemType == type);
        }

        /// <summary>
        /// 보유 아이템 조회
        /// </summary>
        public Item GetOwnedItem(string itemId)
        {
            return _ownedItems.FirstOrDefault(i => i.id == itemId);
        }

        /// <summary>
        /// 아이템 타입으로 보유 아이템 조회
        /// </summary>
        public Item GetOwnedItemByType(ItemType type)
        {
            return _ownedItems.FirstOrDefault(i => i.itemType == type);
        }

        /// <summary>
        /// 모든 아이템 제거
        /// </summary>
        public void ClearAllItems()
        {
            _ownedItems.Clear();
            ItemEffectSystem.ResetAllEffects();
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameRestarted()
        {
            _expSystem.Reset();
            _ownedItems.Clear();
            _currentChoices.Clear();
            _isSelectingItem = false;
            _dropCount = 0;

            ItemEffectSystem.ResetAllEffects();

            Debug.Log("[ProgressionManager] Reset for new game");
        }

        private void OnBlockDropped(int blockType, Vector2Int position)
        {
            _dropCount++;

            // 드롭 경험치
            _expSystem.AddDropExp();

            // 아이템 효과 체크
            if (ItemEffectSystem.ShouldRemoveRandomBlock(_dropCount))
            {
                // 랜덤 블록 제거 (MergeManager와 연동 필요)
                Debug.Log("[ProgressionManager] Random block remove triggered");
            }

            if (ItemEffectSystem.ShouldConvertBlock(_dropCount))
            {
                // 블록 변환 (MergeManager와 연동 필요)
                Debug.Log("[ProgressionManager] Block convert triggered");
            }
        }

        private void OnBlocksMerged(int count, int resultLevel)
        {
            // 콤보 가져오기
            int combo = 0;
            var comboManager = Merge.ComboManager.Instance;
            if (comboManager != null)
            {
                combo = comboManager.CurrentCombo;
            }

            // 병합 경험치
            _expSystem.AddMergeExp(count, resultLevel, combo);
        }

        #endregion

        #region 점수 계산 헬퍼

        /// <summary>
        /// 최종 점수 계산 (배율 적용)
        /// </summary>
        public int CalculateFinalScore(int baseScore)
        {
            float multiplier = ScoreMultiplier;

            // 더블 점수 체크
            if (ItemEffectSystem.RollDoubleScore())
            {
                multiplier *= 2f;
                Debug.Log("[ProgressionManager] Double score activated!");
            }

            return Mathf.RoundToInt(baseScore * multiplier);
        }

        #endregion

        #region 저장/로드

        /// <summary>
        /// 진행 상태 저장
        /// </summary>
        public ProgressionSaveData GetSaveData()
        {
            return new ProgressionSaveData
            {
                expData = _expSystem.GetSaveData(),
                ownedItems = _ownedItems.Select(i => new ItemSaveData
                {
                    id = i.id,
                    level = i.level
                }).ToList(),
                dropCount = _dropCount
            };
        }

        /// <summary>
        /// 진행 상태 로드
        /// </summary>
        public void LoadSaveData(ProgressionSaveData data)
        {
            if (data == null) return;

            _expSystem.LoadSaveData(data.expData);
            _dropCount = data.dropCount;

            // 아이템 복원
            _ownedItems.Clear();
            if (_itemDatabase != null && data.ownedItems != null)
            {
                foreach (var itemData in data.ownedItems)
                {
                    var item = _itemDatabase.GetItem(itemData.id);
                    if (item != null)
                    {
                        var clone = item.Clone();
                        clone.SetLevel(itemData.level);
                        _ownedItems.Add(clone);
                    }
                }
            }

            // 효과 재적용
            ItemEffectSystem.ReapplyAllEffects();
        }

        #endregion
    }

    #region 저장 데이터

    /// <summary>
    /// 진행 저장 데이터
    /// </summary>
    [Serializable]
    public class ProgressionSaveData
    {
        public ExperienceSaveData expData;
        public List<ItemSaveData> ownedItems;
        public int dropCount;
    }

    /// <summary>
    /// 아이템 저장 데이터
    /// </summary>
    [Serializable]
    public class ItemSaveData
    {
        public string id;
        public int level;
    }

    #endregion
}
