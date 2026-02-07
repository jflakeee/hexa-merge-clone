namespace HexaMerge.Monetization
{
    /// <summary>
    /// 광고 보상 타입
    /// </summary>
    public enum RewardType
    {
        /// <summary>추가 생명 (게임오버 시 이어하기)</summary>
        ExtraLife,

        /// <summary>랜덤 아이템 1개</summary>
        RandomItem,

        /// <summary>점수 부스터 (30초간 점수 2배)</summary>
        ScoreBooster,

        /// <summary>코인</summary>
        Coins,

        /// <summary>경험치 부스터</summary>
        ExpBooster,

        /// <summary>블록 제거</summary>
        RemoveBlocks
    }

    /// <summary>
    /// 상품 타입
    /// </summary>
    public enum ProductType
    {
        /// <summary>소비성 (코인, 아이템 등)</summary>
        Consumable,

        /// <summary>비소비성 (광고 제거 등)</summary>
        NonConsumable,

        /// <summary>구독</summary>
        Subscription
    }

    /// <summary>
    /// 광고 상태
    /// </summary>
    public enum AdState
    {
        /// <summary>로드되지 않음</summary>
        NotLoaded,

        /// <summary>로딩 중</summary>
        Loading,

        /// <summary>준비됨</summary>
        Ready,

        /// <summary>표시 중</summary>
        Showing,

        /// <summary>실패</summary>
        Failed
    }

    /// <summary>
    /// 구매 상태
    /// </summary>
    public enum PurchaseState
    {
        /// <summary>대기 중</summary>
        Idle,

        /// <summary>구매 중</summary>
        Purchasing,

        /// <summary>성공</summary>
        Success,

        /// <summary>실패</summary>
        Failed,

        /// <summary>취소됨</summary>
        Cancelled,

        /// <summary>보류 중</summary>
        Pending
    }
}
