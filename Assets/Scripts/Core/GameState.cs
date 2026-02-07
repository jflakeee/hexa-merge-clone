namespace HexaMerge.Core
{
    /// <summary>
    /// 게임 상태 열거형
    /// </summary>
    public enum GameState
    {
        /// <summary>메인 메뉴 화면</summary>
        MainMenu,

        /// <summary>게임 플레이 중</summary>
        Playing,

        /// <summary>일시 정지</summary>
        Paused,

        /// <summary>게임 오버</summary>
        GameOver,

        /// <summary>레벨업 선택 화면 (뱀서라이크)</summary>
        LevelUp,

        /// <summary>로딩 중</summary>
        Loading
    }
}
