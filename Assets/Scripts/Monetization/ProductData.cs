using System;
using UnityEngine;

namespace HexaMerge.Monetization
{
    /// <summary>
    /// 상품 데이터
    /// </summary>
    [Serializable]
    public class ProductData
    {
        #region 속성

        /// <summary>상품 ID</summary>
        public string productId;

        /// <summary>표시 이름</summary>
        public string displayName;

        /// <summary>설명</summary>
        public string description;

        /// <summary>포맷된 가격</summary>
        public string formattedPrice;

        /// <summary>가격 (센트 단위)</summary>
        public int priceInCents;

        /// <summary>상품 타입</summary>
        public ProductType type;

        /// <summary>보상 타입 (해당하는 경우)</summary>
        public RewardType rewardType;

        /// <summary>보상 수량</summary>
        public int rewardAmount;

        /// <summary>아이콘 스프라이트 이름</summary>
        public string iconName;

        /// <summary>구매 가능 여부</summary>
        public bool isAvailable = true;

        #endregion

        #region 생성자

        public ProductData() { }

        public ProductData(string productId, string displayName, ProductType type)
        {
            this.productId = productId;
            this.displayName = displayName;
            this.type = type;
        }

        #endregion

        #region 메서드

        /// <summary>
        /// 가격 표시 문자열 가져오기
        /// </summary>
        public string GetPriceString()
        {
            if (!string.IsNullOrEmpty(formattedPrice))
                return formattedPrice;

            if (priceInCents > 0)
            {
                float price = priceInCents / 100f;
                return $"₩{price:N0}";
            }

            return "무료";
        }

        #endregion
    }

    /// <summary>
    /// 상품 카탈로그 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "ProductCatalog", menuName = "HexaMerge/Product Catalog")]
    public class ProductCatalog : ScriptableObject
    {
        [Header("상품 목록")]
        public ProductData[] products;

        /// <summary>
        /// 상품 ID로 상품 찾기
        /// </summary>
        public ProductData GetProduct(string productId)
        {
            if (products == null) return null;

            foreach (var product in products)
            {
                if (product.productId == productId)
                    return product;
            }

            return null;
        }

        /// <summary>
        /// 타입별 상품 목록
        /// </summary>
        public ProductData[] GetProductsByType(ProductType type)
        {
            if (products == null) return new ProductData[0];

            var result = new System.Collections.Generic.List<ProductData>();
            foreach (var product in products)
            {
                if (product.type == type)
                    result.Add(product);
            }

            return result.ToArray();
        }
    }

    /// <summary>
    /// 보상 데이터
    /// </summary>
    [Serializable]
    public class RewardData
    {
        /// <summary>보상 타입</summary>
        public RewardType type;

        /// <summary>수량</summary>
        public int amount;

        /// <summary>지속 시간 (초, 부스터인 경우)</summary>
        public float duration;

        /// <summary>설명</summary>
        public string description;

        public RewardData() { }

        public RewardData(RewardType type, int amount, float duration = 0f)
        {
            this.type = type;
            this.amount = amount;
            this.duration = duration;
        }

        /// <summary>
        /// 보상 설명 생성
        /// </summary>
        public string GetDescription()
        {
            if (!string.IsNullOrEmpty(description))
                return description;

            switch (type)
            {
                case RewardType.ExtraLife:
                    return "게임을 이어서 플레이합니다";
                case RewardType.RandomItem:
                    return $"랜덤 아이템 {amount}개 획득";
                case RewardType.ScoreBooster:
                    return $"{duration}초간 점수 2배";
                case RewardType.Coins:
                    return $"코인 {amount}개 획득";
                case RewardType.ExpBooster:
                    return $"{duration}초간 경험치 2배";
                case RewardType.RemoveBlocks:
                    return $"랜덤 블록 {amount}개 제거";
                default:
                    return "보상";
            }
        }
    }

    /// <summary>
    /// 구매 결과
    /// </summary>
    public class PurchaseResult
    {
        /// <summary>상품 ID</summary>
        public string productId;

        /// <summary>성공 여부</summary>
        public bool success;

        /// <summary>상태</summary>
        public PurchaseState state;

        /// <summary>에러 메시지</summary>
        public string errorMessage;

        /// <summary>영수증 (검증용)</summary>
        public string receipt;

        /// <summary>트랜잭션 ID</summary>
        public string transactionId;

        public PurchaseResult(string productId, bool success)
        {
            this.productId = productId;
            this.success = success;
            this.state = success ? PurchaseState.Success : PurchaseState.Failed;
        }
    }
}
