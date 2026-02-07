namespace HexaMerge.Animation
{
    /// <summary>
    /// 효과 타입 열거형
    /// 8가지 시각 효과를 정의합니다.
    /// </summary>
    public enum EffectType
    {
        /// <summary>탄성 변형 (스쿼시 & 스트레치) - 기본/모든 블록</summary>
        Jelly,

        /// <summary>물결 파동 효과 - 물 블록</summary>
        Water,

        /// <summary>불꽃 파티클 - 불 블록</summary>
        Fire,

        /// <summary>금속 충돌 불꽃 - 금속 블록</summary>
        MetalSpark,

        /// <summary>전기 스파크 효과 - 특수</summary>
        ElectricSpark,

        /// <summary>얼음 파편 효과 - 유리 블록</summary>
        IceShatter,

        /// <summary>프리즘 빛 산란 - 유리 블록</summary>
        LightScatter,

        /// <summary>보석 난반사 반짝임 - 보석 블록</summary>
        GemSparkle
    }
}
