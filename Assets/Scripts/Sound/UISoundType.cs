namespace HexaMerge.Sound
{
    /// <summary>
    /// UI 사운드 타입 열거형
    /// UI 인터랙션에 사용되는 사운드를 정의합니다.
    /// </summary>
    public enum UISoundType
    {
        /// <summary>버튼 클릭</summary>
        ButtonClick,

        /// <summary>메뉴 열기</summary>
        MenuOpen,

        /// <summary>메뉴 닫기</summary>
        MenuClose,

        /// <summary>레벨업</summary>
        LevelUp,

        /// <summary>게임오버</summary>
        GameOver,

        /// <summary>콤보 종료</summary>
        ComboBreak,

        /// <summary>아이템 선택</summary>
        ItemSelect,

        /// <summary>점수 획득</summary>
        ScoreUp,

        /// <summary>카운트다운</summary>
        Countdown,

        /// <summary>게임 시작</summary>
        GameStart,

        /// <summary>일시정지</summary>
        Pause,

        /// <summary>재개</summary>
        Resume,

        /// <summary>성공</summary>
        Success,

        /// <summary>실패</summary>
        Fail,

        /// <summary>알림</summary>
        Notification
    }
}
