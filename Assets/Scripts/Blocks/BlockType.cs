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
        Fire = 7,

        /// <summary>x2 멀티플라이어 - 병합 시 점수 2배</summary>
        Multiplier2x = 8,

        /// <summary>x4 멀티플라이어 - 병합 시 점수 4배</summary>
        Multiplier4x = 9,

        /// <summary>x8 멀티플라이어 - 병합 시 점수 8배</summary>
        Multiplier8x = 10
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
                BlockType.Multiplier2x => "x2",
                BlockType.Multiplier4x => "x4",
                BlockType.Multiplier8x => "x8",
                _ => "알 수 없음"
            };
        }

        /// <summary>
        /// 일반 블록 타입의 총 개수를 반환합니다. (멀티플라이어 제외)
        /// </summary>
        public static int GetBlockTypeCount()
        {
            return 8;
        }

        /// <summary>
        /// 멀티플라이어 블록인지 확인합니다.
        /// </summary>
        public static bool IsMultiplier(this BlockType type)
        {
            return type == BlockType.Multiplier2x ||
                   type == BlockType.Multiplier4x ||
                   type == BlockType.Multiplier8x;
        }

        /// <summary>
        /// 멀티플라이어 배수 값을 반환합니다. 일반 블록은 1.
        /// </summary>
        public static int GetMultiplierValue(this BlockType type)
        {
            switch (type)
            {
                case BlockType.Multiplier2x: return 2;
                case BlockType.Multiplier4x: return 4;
                case BlockType.Multiplier8x: return 8;
                default: return 1;
            }
        }
    }
}
