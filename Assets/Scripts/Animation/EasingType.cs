namespace HexaMerge.Animation
{
    /// <summary>
    /// Easing 타입 열거형
    /// 5가지 애니메이션 이징 함수를 정의합니다.
    /// </summary>
    public enum EasingType
    {
        /// <summary>중력 - 점점 가속, 블록 드롭에 사용</summary>
        Gravity,

        /// <summary>자석 - 끌려오는 느낌, 아래쪽 병합에 사용</summary>
        Magnet,

        /// <summary>솜 - 부드러운 감속, 일반 이동에 사용</summary>
        Cotton,

        /// <summary>금속 - 빠르고 단단함, 금속 블록에 사용</summary>
        Metal,

        /// <summary>젤리 - 탄성 바운스, 병합 완료에 사용</summary>
        Jelly
    }
}
