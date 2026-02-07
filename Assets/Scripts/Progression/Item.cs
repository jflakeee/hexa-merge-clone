using System;
using UnityEngine;

namespace HexaMerge.Progression
{
    /// <summary>
    /// 아이템 클래스
    /// 뱀서라이크 스타일 성장 아이템
    /// </summary>
    [Serializable]
    public class Item
    {
        #region 속성

        [Header("기본 정보")]
        [Tooltip("고유 식별자")]
        public string id;

        [Tooltip("표시 이름")]
        public string displayName;

        [Tooltip("설명 (포맷 문자열, {0}은 현재 효과 값)")]
        [TextArea]
        public string description;

        [Tooltip("아이콘")]
        public Sprite icon;

        [Tooltip("아이템 타입")]
        public ItemType itemType;

        [Tooltip("등급")]
        public ItemRarity rarity;

        [Header("레벨")]
        [Tooltip("현재 레벨")]
        public int level = 1;

        [Tooltip("최대 레벨")]
        public int maxLevel = 5;

        [Header("효과 값")]
        [Tooltip("기본 효과 값")]
        public float baseValue;

        [Tooltip("레벨당 효과 증가 값")]
        public float valuePerLevel;

        #endregion

        #region 계산된 속성

        /// <summary>현재 효과 값</summary>
        public float CurrentValue => baseValue + (level - 1) * valuePerLevel;

        /// <summary>다음 레벨 효과 값</summary>
        public float NextLevelValue => baseValue + level * valuePerLevel;

        /// <summary>최대 레벨 도달 여부</summary>
        public bool IsMaxLevel => level >= maxLevel;

        /// <summary>다음 레벨까지 효과 증가량</summary>
        public float ValueIncrease => valuePerLevel;

        #endregion

        #region 생성자

        public Item()
        {
            id = Guid.NewGuid().ToString();
            level = 1;
            maxLevel = 5;
        }

        public Item(string id, string name, ItemType type, ItemRarity rarity, float baseValue, float perLevel)
        {
            this.id = id;
            this.displayName = name;
            this.itemType = type;
            this.rarity = rarity;
            this.baseValue = baseValue;
            this.valuePerLevel = perLevel;
            this.level = 1;
            this.maxLevel = 5;
        }

        /// <summary>
        /// 아이템 복제
        /// </summary>
        public Item Clone()
        {
            return new Item
            {
                id = this.id,
                displayName = this.displayName,
                description = this.description,
                icon = this.icon,
                itemType = this.itemType,
                rarity = this.rarity,
                level = this.level,
                maxLevel = this.maxLevel,
                baseValue = this.baseValue,
                valuePerLevel = this.valuePerLevel
            };
        }

        #endregion

        #region 레벨업

        /// <summary>
        /// 아이템 레벨업
        /// </summary>
        /// <returns>성공 여부</returns>
        public bool LevelUp()
        {
            if (IsMaxLevel)
            {
                return false;
            }

            level++;
            return true;
        }

        /// <summary>
        /// 레벨 설정
        /// </summary>
        public void SetLevel(int newLevel)
        {
            level = Mathf.Clamp(newLevel, 1, maxLevel);
        }

        #endregion

        #region 설명 생성

        /// <summary>
        /// 현재 레벨 기준 설명 반환
        /// </summary>
        public string GetDescription()
        {
            if (string.IsNullOrEmpty(description))
            {
                return GetDefaultDescription();
            }

            try
            {
                return string.Format(description, GetFormattedValue());
            }
            catch
            {
                return description;
            }
        }

        /// <summary>
        /// 다음 레벨 설명 반환
        /// </summary>
        public string GetNextLevelDescription()
        {
            if (IsMaxLevel)
            {
                return "MAX LEVEL";
            }

            return $"{GetFormattedValue()} → {GetFormattedValue(NextLevelValue)}";
        }

        private string GetDefaultDescription()
        {
            switch (itemType)
            {
                case ItemType.ScoreBooster:
                    return $"획득 점수 +{GetFormattedValue()}";
                case ItemType.ExpBooster:
                    return $"획득 경험치 +{GetFormattedValue()}";
                case ItemType.ComboExtender:
                    return $"콤보 유지 시간 +{GetFormattedValue()}초";
                case ItemType.RandomBlockRemover:
                    return $"{GetFormattedValue()}회 드롭마다 랜덤 블록 제거";
                case ItemType.BlockConverter:
                    return $"{GetFormattedValue()}회 드롭마다 블록 변환";
                case ItemType.StartLevelUp:
                    return $"블록 시작 레벨 +{GetFormattedValue()}";
                case ItemType.MergeRangeUp:
                    return $"병합 범위 +{GetFormattedValue()}칸";
                case ItemType.Magnet:
                    return $"자석 효과 (강도: {GetFormattedValue()})";
                case ItemType.DoubleScore:
                    return $"더블 점수 확률 {GetFormattedValue()}";
                case ItemType.Bomb:
                    return $"폭탄 (범위: {GetFormattedValue()})";
                default:
                    return $"효과: {GetFormattedValue()}";
            }
        }

        private string GetFormattedValue()
        {
            return GetFormattedValue(CurrentValue);
        }

        private string GetFormattedValue(float value)
        {
            switch (itemType)
            {
                case ItemType.ScoreBooster:
                case ItemType.ExpBooster:
                case ItemType.DoubleScore:
                    return $"{value * 100:F0}%";
                case ItemType.ComboExtender:
                    return $"{value:F1}";
                case ItemType.RandomBlockRemover:
                case ItemType.BlockConverter:
                    return $"{value:F0}";
                default:
                    return value % 1 == 0 ? $"{value:F0}" : $"{value:F1}";
            }
        }

        #endregion

        #region 비교

        public override bool Equals(object obj)
        {
            if (obj is Item other)
            {
                return id == other.id;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return id?.GetHashCode() ?? 0;
        }

        public override string ToString()
        {
            return $"{displayName} (Lv.{level})";
        }

        #endregion
    }
}
