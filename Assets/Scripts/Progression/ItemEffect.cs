using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Progression
{
    /// <summary>
    /// 아이템 효과 적용 시스템
    /// </summary>
    public static class ItemEffectSystem
    {
        #region 효과 적용

        /// <summary>
        /// 아이템 효과 적용
        /// </summary>
        public static void ApplyEffect(Item item)
        {
            if (item == null) return;

            switch (item.itemType)
            {
                case ItemType.ScoreBooster:
                    ApplyScoreBooster(item);
                    break;
                case ItemType.ExpBooster:
                    ApplyExpBooster(item);
                    break;
                case ItemType.ComboExtender:
                    ApplyComboExtender(item);
                    break;
                case ItemType.RandomBlockRemover:
                    ApplyRandomBlockRemover(item);
                    break;
                case ItemType.BlockConverter:
                    ApplyBlockConverter(item);
                    break;
                case ItemType.StartLevelUp:
                    ApplyStartLevelUp(item);
                    break;
                case ItemType.MergeRangeUp:
                    ApplyMergeRangeUp(item);
                    break;
                case ItemType.Magnet:
                    ApplyMagnet(item);
                    break;
                case ItemType.DoubleScore:
                    ApplyDoubleScore(item);
                    break;
                case ItemType.Bomb:
                    ApplyBomb(item);
                    break;
            }

            Debug.Log($"[ItemEffect] Applied: {item.displayName} Lv.{item.level} (Value: {item.CurrentValue})");
        }

        /// <summary>
        /// 모든 아이템 효과 재적용
        /// </summary>
        public static void ReapplyAllEffects()
        {
            var manager = ProgressionManager.Instance;
            if (manager == null) return;

            // 효과 초기화
            ResetAllEffects();

            // 보유 아이템 효과 재적용
            foreach (var item in manager.OwnedItems)
            {
                ApplyEffect(item);
            }
        }

        /// <summary>
        /// 모든 효과 초기화
        /// </summary>
        public static void ResetAllEffects()
        {
            var manager = ProgressionManager.Instance;
            if (manager == null) return;

            manager.ScoreMultiplier = 1f;
            manager.ExpMultiplier = 1f;
            manager.ComboTimeBonus = 0f;
            manager.BlockRemoveFrequency = 0;
            manager.BlockConvertFrequency = 0;
            manager.StartBlockLevel = 1;
            manager.MergeRangeBonus = 0;
            manager.MagnetStrength = 0f;
            manager.DoubleScoreChance = 0f;
            manager.BombRange = 0;
        }

        #endregion

        #region 개별 효과

        private static void ApplyScoreBooster(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.ScoreMultiplier += item.CurrentValue;
            }
        }

        private static void ApplyExpBooster(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.ExpMultiplier += item.CurrentValue;
            }
        }

        private static void ApplyComboExtender(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.ComboTimeBonus += item.CurrentValue;
            }

            // ComboManager에도 적용
            var comboManager = Merge.ComboManager.Instance;
            if (comboManager != null)
            {
                float baseTime = comboManager.GetComboTimeWindow();
                comboManager.SetComboTimeWindow(baseTime + item.CurrentValue);
            }
        }

        private static void ApplyRandomBlockRemover(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                // 빈도가 낮을수록 자주 발동 (값이 드롭 횟수)
                manager.BlockRemoveFrequency = Mathf.Max(1, Mathf.RoundToInt(item.CurrentValue));
            }
        }

        private static void ApplyBlockConverter(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.BlockConvertFrequency = Mathf.Max(1, Mathf.RoundToInt(item.CurrentValue));
            }
        }

        private static void ApplyStartLevelUp(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.StartBlockLevel += Mathf.RoundToInt(item.CurrentValue);
            }
        }

        private static void ApplyMergeRangeUp(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.MergeRangeBonus += Mathf.RoundToInt(item.CurrentValue);
            }
        }

        private static void ApplyMagnet(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.MagnetStrength += item.CurrentValue;
            }
        }

        private static void ApplyDoubleScore(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.DoubleScoreChance += item.CurrentValue;
            }
        }

        private static void ApplyBomb(Item item)
        {
            var manager = ProgressionManager.Instance;
            if (manager != null)
            {
                manager.BombRange = Mathf.Max(manager.BombRange, Mathf.RoundToInt(item.CurrentValue));
            }
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 더블 점수 발동 여부 체크
        /// </summary>
        public static bool RollDoubleScore()
        {
            var manager = ProgressionManager.Instance;
            if (manager == null || manager.DoubleScoreChance <= 0)
                return false;

            return Random.value < manager.DoubleScoreChance;
        }

        /// <summary>
        /// 랜덤 블록 제거 발동 여부 체크
        /// </summary>
        public static bool ShouldRemoveRandomBlock(int dropCount)
        {
            var manager = ProgressionManager.Instance;
            if (manager == null || manager.BlockRemoveFrequency <= 0)
                return false;

            return dropCount % manager.BlockRemoveFrequency == 0;
        }

        /// <summary>
        /// 블록 변환 발동 여부 체크
        /// </summary>
        public static bool ShouldConvertBlock(int dropCount)
        {
            var manager = ProgressionManager.Instance;
            if (manager == null || manager.BlockConvertFrequency <= 0)
                return false;

            return dropCount % manager.BlockConvertFrequency == 0;
        }

        #endregion
    }
}
