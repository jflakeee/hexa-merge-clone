namespace HexaMerge.Network
{
    /// <summary>
    /// 네트워크 에러 열거형
    /// </summary>
    public enum NetworkError
    {
        /// <summary>에러 없음</summary>
        None = 0,

        /// <summary>연결 없음</summary>
        NoConnection,

        /// <summary>서버 에러</summary>
        ServerError,

        /// <summary>인증 실패</summary>
        AuthenticationFailed,

        /// <summary>요청 제한 초과</summary>
        RateLimited,

        /// <summary>잘못된 데이터</summary>
        InvalidData,

        /// <summary>타임아웃</summary>
        Timeout,

        /// <summary>취소됨</summary>
        Cancelled,

        /// <summary>알 수 없는 에러</summary>
        Unknown
    }

    /// <summary>
    /// 네트워크 연결 상태
    /// </summary>
    public enum ConnectionState
    {
        /// <summary>연결 끊김</summary>
        Disconnected,

        /// <summary>연결 중</summary>
        Connecting,

        /// <summary>연결됨</summary>
        Connected,

        /// <summary>재연결 중</summary>
        Reconnecting
    }

    /// <summary>
    /// 인증 상태
    /// </summary>
    public enum AuthState
    {
        /// <summary>인증 안됨</summary>
        NotAuthenticated,

        /// <summary>앱 ID로 인증됨 (비로그인)</summary>
        Anonymous,

        /// <summary>Google 로그인됨</summary>
        GoogleSignedIn
    }
}
