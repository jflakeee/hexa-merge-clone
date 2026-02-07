using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HexaMerge.Progression
{
    /// <summary>
    /// 아이템 데이터베이스 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "HexaMerge/ItemDatabase")]
    public class ItemDatabase : ScriptableObject
    {
        #region 데이터

        [Header("아이템 목록")]
        [SerializeField] private List<Item> _allItems = new List<Item>();

        [Header("등급별 출현 확률")]
        [SerializeField] private float _commonChance = 0.60f;
        [SerializeField] private float _rareChance = 0.30f;
        [SerializeField] private float _epicChance = 0.08f;
        [SerializeField] private float _legendaryChance = 0.02f;

        #endregion

        #region 속성

        /// <summary>모든 아이템</summary>
        public IReadOnlyList<Item> AllItems => _allItems;

        /// <summary>아이템 개수</summary>
        public int Count => _allItems.Count;

        #endregion

        #region 조회

        /// <summary>
        /// ID로 아이템 조회
        /// </summary>
        public Item GetItem(string id)
        {
            return _allItems.FirstOrDefault(item => item.id == id);
        }

        /// <summary>
        /// 타입으로 아이템 조회
        /// </summary>
        public Item GetItemByType(ItemType type)
        {
            return _allItems.FirstOrDefault(item => item.itemType == type);
        }

        /// <summary>
        /// 등급별 아이템 조회
        /// </summary>
        public List<Item> GetItemsByRarity(ItemRarity rarity)
        {
            return _allItems.Where(item => item.rarity == rarity).ToList();
        }

        /// <summary>
        /// 랜덤 아이템 선택 (등급 확률 적용)
        /// </summary>
        public Item GetRandomItem()
        {
            ItemRarity rarity = RollRarity();
            var candidates = GetItemsByRarity(rarity);

            if (candidates.Count == 0)
            {
                // 해당 등급에 아이템이 없으면 전체에서 선택
                candidates = _allItems;
            }

            if (candidates.Count == 0)
            {
                return null;
            }

            return candidates[Random.Range(0, candidates.Count)].Clone();
        }

        /// <summary>
        /// 랜덤 아이템 여러 개 선택 (중복 제외)
        /// </summary>
        public List<Item> GetRandomItems(int count, List<string> excludeIds = null)
        {
            var result = new List<Item>();
            var available = _allItems.ToList();

            // 제외할 아이템 필터링
            if (excludeIds != null && excludeIds.Count > 0)
            {
                available = available.Where(item => !excludeIds.Contains(item.id)).ToList();
            }

            // 요청 수만큼 선택
            for (int i = 0; i < count && available.Count > 0; i++)
            {
                // 등급 확률 적용
                ItemRarity rarity = RollRarity();
                var candidates = available.Where(item => item.rarity == rarity).ToList();

                if (candidates.Count == 0)
                {
                    candidates = available;
                }

                if (candidates.Count > 0)
                {
                    int index = Random.Range(0, candidates.Count);
                    var selected = candidates[index].Clone();
                    result.Add(selected);
                    available.Remove(candidates[index]);
                }
            }

            return result;
        }

        /// <summary>
        /// 레벨업 선택지 생성 (보유 아이템 우선)
        /// </summary>
        public List<Item> GetLevelUpChoices(int count, List<Item> ownedItems)
        {
            var result = new List<Item>();
            var usedIds = new HashSet<string>();

            // 1. 보유 중이고 최대 레벨이 아닌 아이템 중 일부 포함
            var upgradeable = ownedItems
                .Where(item => !item.IsMaxLevel)
                .OrderBy(_ => Random.value)
                .Take(count / 2)
                .ToList();

            foreach (var item in upgradeable)
            {
                result.Add(item.Clone());
                usedIds.Add(item.id);
            }

            // 2. 나머지는 새 아이템으로 채우기
            int remaining = count - result.Count;
            var newItems = GetRandomItems(remaining, usedIds.ToList());

            foreach (var item in newItems)
            {
                if (!usedIds.Contains(item.id))
                {
                    result.Add(item);
                    usedIds.Add(item.id);
                }
            }

            // 셔플
            return result.OrderBy(_ => Random.value).ToList();
        }

        #endregion

        #region 등급 확률

        /// <summary>
        /// 등급 확률 롤
        /// </summary>
        private ItemRarity RollRarity()
        {
            float roll = Random.value;

            if (roll < _legendaryChance)
                return ItemRarity.Legendary;

            if (roll < _legendaryChance + _epicChance)
                return ItemRarity.Epic;

            if (roll < _legendaryChance + _epicChance + _rareChance)
                return ItemRarity.Rare;

            return ItemRarity.Common;
        }

        /// <summary>
        /// 등급 출현 확률 설정
        /// </summary>
        public void SetRarityChances(float common, float rare, float epic, float legendary)
        {
            float total = common + rare + epic + legendary;
            _commonChance = common / total;
            _rareChance = rare / total;
            _epicChance = epic / total;
            _legendaryChance = legendary / total;
        }

        #endregion

        #region 에디터 헬퍼

#if UNITY_EDITOR
        /// <summary>
        /// 기본 아이템 생성
        /// </summary>
        [ContextMenu("Initialize Default Items")]
        private void InitializeDefaultItems()
        {
            _allItems.Clear();

            // 점수 부스터
            _allItems.Add(new Item
            {
                id = "score_booster",
                displayName = "점수 부스터",
                description = "획득 점수 +{0}",
                itemType = ItemType.ScoreBooster,
                rarity = ItemRarity.Common,
                baseValue = 0.1f,
                valuePerLevel = 0.1f,
                maxLevel = 5
            });

            // 경험치 부스터
            _allItems.Add(new Item
            {
                id = "exp_booster",
                displayName = "경험치 부스터",
                description = "획득 경험치 +{0}",
                itemType = ItemType.ExpBooster,
                rarity = ItemRarity.Common,
                baseValue = 0.1f,
                valuePerLevel = 0.1f,
                maxLevel = 5
            });

            // 콤보 연장
            _allItems.Add(new Item
            {
                id = "combo_extender",
                displayName = "콤보 연장",
                description = "콤보 유지 시간 +{0}초",
                itemType = ItemType.ComboExtender,
                rarity = ItemRarity.Rare,
                baseValue = 0.5f,
                valuePerLevel = 0.5f,
                maxLevel = 5
            });

            // 랜덤 블록 제거
            _allItems.Add(new Item
            {
                id = "random_remover",
                displayName = "랜덤 제거",
                description = "{0}회 드롭마다 랜덤 블록 제거",
                itemType = ItemType.RandomBlockRemover,
                rarity = ItemRarity.Rare,
                baseValue = 10f,
                valuePerLevel = -1f, // 레벨업하면 빈도 증가 (횟수 감소)
                maxLevel = 5
            });

            // 블록 변환
            _allItems.Add(new Item
            {
                id = "block_converter",
                displayName = "블록 변환",
                description = "{0}회 드롭마다 블록 변환",
                itemType = ItemType.BlockConverter,
                rarity = ItemRarity.Rare,
                baseValue = 15f,
                valuePerLevel = -2f,
                maxLevel = 5
            });

            // 시작 레벨 증가
            _allItems.Add(new Item
            {
                id = "start_level",
                displayName = "고급 블록",
                description = "블록 시작 레벨 +{0}",
                itemType = ItemType.StartLevelUp,
                rarity = ItemRarity.Epic,
                baseValue = 1f,
                valuePerLevel = 1f,
                maxLevel = 3
            });

            // 병합 범위 확대
            _allItems.Add(new Item
            {
                id = "merge_range",
                displayName = "확장 병합",
                description = "병합 범위 +{0}칸",
                itemType = ItemType.MergeRangeUp,
                rarity = ItemRarity.Epic,
                baseValue = 1f,
                valuePerLevel = 1f,
                maxLevel = 3
            });

            // 자석
            _allItems.Add(new Item
            {
                id = "magnet",
                displayName = "자석",
                description = "같은 블록 끌어당김 (강도: {0})",
                itemType = ItemType.Magnet,
                rarity = ItemRarity.Legendary,
                baseValue = 1f,
                valuePerLevel = 0.5f,
                maxLevel = 5
            });

            // 더블 점수
            _allItems.Add(new Item
            {
                id = "double_score",
                displayName = "더블 점수",
                description = "점수 2배 확률 {0}",
                itemType = ItemType.DoubleScore,
                rarity = ItemRarity.Legendary,
                baseValue = 0.05f,
                valuePerLevel = 0.05f,
                maxLevel = 5
            });

            // 폭탄
            _allItems.Add(new Item
            {
                id = "bomb",
                displayName = "폭탄",
                description = "주변 블록 제거 (범위: {0})",
                itemType = ItemType.Bomb,
                rarity = ItemRarity.Legendary,
                baseValue = 1f,
                valuePerLevel = 1f,
                maxLevel = 3
            });

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"[ItemDatabase] Initialized {_allItems.Count} default items");
        }
#endif

        #endregion
    }
}
