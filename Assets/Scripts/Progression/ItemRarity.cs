namespace HexaMerge.Progression
{
    /// <summary>
    /// 아이템 등급 열거형
    /// </summary>
    public enum ItemRarity
    {
        /// <summary>일반 (흰색) - 60% 확률</summary>
        Common = 0,

        /// <summary>희귀 (파란색) - 30% 확률</summary>
        Rare = 1,

        /// <summary>에픽 (보라색) - 8% 확률</summary>
        Epic = 2,

        /// <summary>전설 (금색) - 2% 확률</summary>
        Legendary = 3
    }

    /// <summary>
    /// 아이템 타입 열거형
    /// </summary>
    public enum ItemType
    {
        /// <summary>점수 부스터</summary>
        ScoreBooster,

        /// <summary>경험치 부스터</summary>
        ExpBooster,

        /// <summary>콤보 연장</summary>
        ComboExtender,

        /// <summary>랜덤 블록 제거</summary>
        RandomBlockRemover,

        /// <summary>블록 변환</summary>
        BlockConverter,

        /// <summary>시작 레벨 증가</summary>
        StartLevelUp,

        /// <summary>병합 범위 확대</summary>
        MergeRangeUp,

        /// <summary>자석 효과</summary>
        Magnet,

        /// <summary>더블 점수</summary>
        DoubleScore,

        /// <summary>폭탄</summary>
        Bomb
    }
}
