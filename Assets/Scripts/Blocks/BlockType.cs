namespace HexaMerge.Blocks
{
    /// <summary>
    /// 블록 종류 열거형 (8가지)
    /// </summary>
    public enum BlockType
    {
        /// <summary>금속 - 단단함, 금속 충돌 효과</summary>
        Metal = 0,

        /// <summary>보석 - 반짝임, 난반사 효과</summary>
        Gem = 1,

        /// <summary>유리 - 투명, 빛 산란 효과</summary>
        Glass = 2,

        /// <summary>자갈 - 거침, 돌 효과</summary>
        Gravel = 3,

        /// <summary>나무 - 따뜻함, 나무 소리</summary>
        Wood = 4,

        /// <summary>흙 - 부드러움, 뭉개지는 효과</summary>
        Earth = 5,

        /// <summary>물 - 흐름, 물결 효과</summary>
        Water = 6,

        /// <summary>불 - 타오름, 불꽃 효과</summary>
        Fire = 7
    }

    /// <summary>
    /// BlockType 확장 메서드
    /// </summary>
    public static class BlockTypeExtensions
    {
        /// <summary>
        /// 블록 타입의 한글 이름을 반환합니다.
        /// </summary>
        public static string GetKoreanName(this BlockType type)
        {
            return type switch
            {
                BlockType.Metal => "금속",
                BlockType.Gem => "보석",
                BlockType.Glass => "유리",
                BlockType.Gravel => "자갈",
                BlockType.Wood => "나무",
                BlockType.Earth => "흙",
                BlockType.Water => "물",
                BlockType.Fire => "불",
                _ => "알 수 없음"
            };
        }

        /// <summary>
        /// 블록 타입의 총 개수를 반환합니다.
        /// </summary>
        public static int GetBlockTypeCount()
        {
            return 8;
        }
    }
}
