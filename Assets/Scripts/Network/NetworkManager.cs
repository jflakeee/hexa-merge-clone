using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace HexaMerge.Network
{
    /// <summary>
    /// 네트워크 매니저
    /// 연결 상태 관리 및 네트워크 요청 처리
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        #region 싱글톤

        private static NetworkManager _instance;
        public static NetworkManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<NetworkManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("NetworkManager");
                        _instance = go.AddComponent<NetworkManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("서버 설정")]
        [SerializeField] private string _baseUrl = "https://api.example.com";
        [SerializeField] private float _requestTimeout = 30f;
        [SerializeField] private int _maxRetries = 3;
        [SerializeField] private float _retryDelay = 1f;

        [Header("연결 체크")]
        [SerializeField] private float _connectionCheckInterval = 30f;
        [SerializeField] private string _pingUrl = "https://www.google.com";

        #endregion

        #region 이벤트

        /// <summary>연결 상태 변경 이벤트</summary>
        public event Action<ConnectionState> OnConnectionStateChanged;

        /// <summary>네트워크 에러 이벤트</summary>
        public event Action<NetworkError, string> OnNetworkError;

        #endregion

        #region 속성

        /// <summary>현재 연결 상태</summary>
        public ConnectionState CurrentConnectionState { get; private set; } = ConnectionState.Disconnected;

        /// <summary>인터넷 연결 여부</summary>
        public bool IsConnected => CurrentConnectionState == ConnectionState.Connected;

        /// <summary>기본 URL</summary>
        public string BaseUrl => _baseUrl;

        /// <summary>인증 매니저</summary>
        public AuthManager Auth => AuthManager.Instance;

        /// <summary>랭킹 매니저</summary>
        public RankingManager Ranking => RankingManager.Instance;

        #endregion

        #region 내부 변수

        private Coroutine _connectionCheckCoroutine;
        private bool _isInitialized;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            if (_connectionCheckCoroutine != null)
            {
                StopCoroutine(_connectionCheckCoroutine);
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus && _isInitialized)
            {
                // 앱 복귀 시 연결 체크
                CheckConnection();
            }
        }

        #endregion

        #region 초기화

        /// <summary>
        /// 네트워크 시스템 초기화
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;

            // 하위 매니저들 초기화 확인
            var auth = AuthManager.Instance;
            var ranking = RankingManager.Instance;

            // 초기 연결 체크
            CheckConnection();

            // 주기적 연결 체크 시작
            _connectionCheckCoroutine = StartCoroutine(ConnectionCheckLoop());

            _isInitialized = true;
            Debug.Log("[NetworkManager] 초기화 완료");
        }

        #endregion

        #region 연결 관리

        /// <summary>
        /// 연결 상태 체크
        /// </summary>
        public void CheckConnection()
        {
            StartCoroutine(CheckConnectionCoroutine());
        }

        /// <summary>
        /// 연결 체크 코루틴
        /// </summary>
        private IEnumerator CheckConnectionCoroutine()
        {
            // 시스템 네트워크 상태 확인
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                SetConnectionState(ConnectionState.Disconnected);
                yield break;
            }

            // 연결 중 상태로 변경
            if (CurrentConnectionState == ConnectionState.Disconnected)
            {
                SetConnectionState(ConnectionState.Connecting);
            }
            else if (CurrentConnectionState == ConnectionState.Connected)
            {
                SetConnectionState(ConnectionState.Reconnecting);
            }

            // 실제 연결 테스트
            using (var request = UnityWebRequest.Head(_pingUrl))
            {
                request.timeout = 5;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    SetConnectionState(ConnectionState.Connected);
                }
                else
                {
                    SetConnectionState(ConnectionState.Disconnected);
                }
            }
        }

        /// <summary>
        /// 주기적 연결 체크 루프
        /// </summary>
        private IEnumerator ConnectionCheckLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(_connectionCheckInterval);
                yield return CheckConnectionCoroutine();
            }
        }

        /// <summary>
        /// 연결 상태 설정
        /// </summary>
        private void SetConnectionState(ConnectionState newState)
        {
            if (CurrentConnectionState == newState) return;

            ConnectionState oldState = CurrentConnectionState;
            CurrentConnectionState = newState;

            Debug.Log($"[NetworkManager] 연결 상태 변경: {oldState} -> {newState}");
            OnConnectionStateChanged?.Invoke(newState);
        }

        #endregion

        #region HTTP 요청

        /// <summary>
        /// GET 요청
        /// </summary>
        public void Get(string endpoint, Action<string> onSuccess, Action<NetworkError, string> onError)
        {
            StartCoroutine(RequestCoroutine("GET", endpoint, null, onSuccess, onError));
        }

        /// <summary>
        /// POST 요청
        /// </summary>
        public void Post(string endpoint, string jsonBody, Action<string> onSuccess, Action<NetworkError, string> onError)
        {
            StartCoroutine(RequestCoroutine("POST", endpoint, jsonBody, onSuccess, onError));
        }

        /// <summary>
        /// PUT 요청
        /// </summary>
        public void Put(string endpoint, string jsonBody, Action<string> onSuccess, Action<NetworkError, string> onError)
        {
            StartCoroutine(RequestCoroutine("PUT", endpoint, jsonBody, onSuccess, onError));
        }

        /// <summary>
        /// DELETE 요청
        /// </summary>
        public void Delete(string endpoint, Action<string> onSuccess, Action<NetworkError, string> onError)
        {
            StartCoroutine(RequestCoroutine("DELETE", endpoint, null, onSuccess, onError));
        }

        /// <summary>
        /// HTTP 요청 코루틴
        /// </summary>
        private IEnumerator RequestCoroutine(string method, string endpoint, string jsonBody,
            Action<string> onSuccess, Action<NetworkError, string> onError)
        {
            // 연결 확인
            if (!IsConnected)
            {
                onError?.Invoke(NetworkError.NoConnection, "인터넷 연결이 없습니다.");
                yield break;
            }

            string url = _baseUrl + endpoint;
            int retries = 0;

            while (retries <= _maxRetries)
            {
                using (var request = CreateRequest(method, url, jsonBody))
                {
                    request.timeout = (int)_requestTimeout;

                    // 인증 헤더 추가
                    AddAuthHeaders(request);

                    yield return request.SendWebRequest();

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        onSuccess?.Invoke(request.downloadHandler.text);
                        yield break;
                    }

                    // 에러 처리
                    NetworkError error = ParseError(request);

                    // 재시도 가능한 에러인 경우
                    if (CanRetry(error) && retries < _maxRetries)
                    {
                        retries++;
                        Debug.LogWarning($"[NetworkManager] 요청 재시도 ({retries}/{_maxRetries}): {url}");
                        yield return new WaitForSeconds(_retryDelay * retries);
                        continue;
                    }

                    // 최종 실패
                    string errorMessage = GetErrorMessage(request);
                    onError?.Invoke(error, errorMessage);
                    OnNetworkError?.Invoke(error, errorMessage);
                    yield break;
                }
            }
        }

        /// <summary>
        /// UnityWebRequest 생성
        /// </summary>
        private UnityWebRequest CreateRequest(string method, string url, string jsonBody)
        {
            UnityWebRequest request;

            switch (method.ToUpper())
            {
                case "GET":
                    request = UnityWebRequest.Get(url);
                    break;

                case "POST":
                    request = new UnityWebRequest(url, "POST");
                    if (!string.IsNullOrEmpty(jsonBody))
                    {
                        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);
                        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                    }
                    request.downloadHandler = new DownloadHandlerBuffer();
                    request.SetRequestHeader("Content-Type", "application/json");
                    break;

                case "PUT":
                    request = UnityWebRequest.Put(url, jsonBody ?? "");
                    request.SetRequestHeader("Content-Type", "application/json");
                    break;

                case "DELETE":
                    request = UnityWebRequest.Delete(url);
                    request.downloadHandler = new DownloadHandlerBuffer();
                    break;

                default:
                    request = UnityWebRequest.Get(url);
                    break;
            }

            return request;
        }

        /// <summary>
        /// 인증 헤더 추가
        /// </summary>
        private void AddAuthHeaders(UnityWebRequest request)
        {
            if (Auth != null && Auth.IsAuthenticated)
            {
                request.SetRequestHeader("X-App-Id", Auth.AppId);
                request.SetRequestHeader("X-User-Id", Auth.GetUserId());

                if (Auth.IsGoogleSignedIn && Auth.CurrentProfile != null)
                {
                    request.SetRequestHeader("X-Google-Id", Auth.CurrentProfile.googleId);
                }
            }
        }

        #endregion

        #region 에러 처리

        /// <summary>
        /// 에러 파싱
        /// </summary>
        private NetworkError ParseError(UnityWebRequest request)
        {
            if (request.result == UnityWebRequest.Result.ConnectionError)
            {
                return NetworkError.NoConnection;
            }

            if (request.result == UnityWebRequest.Result.DataProcessingError)
            {
                return NetworkError.InvalidData;
            }

            // HTTP 상태 코드 기반 에러
            switch (request.responseCode)
            {
                case 401:
                    return NetworkError.AuthenticationFailed;
                case 429:
                    return NetworkError.RateLimited;
                case 408:
                    return NetworkError.Timeout;
                case >= 500:
                    return NetworkError.ServerError;
                default:
                    return NetworkError.Unknown;
            }
        }

        /// <summary>
        /// 에러 메시지 추출
        /// </summary>
        private string GetErrorMessage(UnityWebRequest request)
        {
            if (!string.IsNullOrEmpty(request.downloadHandler?.text))
            {
                try
                {
                    // JSON 에러 응답 파싱 시도
                    var errorResponse = JsonUtility.FromJson<ErrorResponse>(request.downloadHandler.text);
                    if (!string.IsNullOrEmpty(errorResponse?.message))
                    {
                        return errorResponse.message;
                    }
                }
                catch { }
            }

            return request.error ?? "알 수 없는 에러가 발생했습니다.";
        }

        /// <summary>
        /// 재시도 가능 여부
        /// </summary>
        private bool CanRetry(NetworkError error)
        {
            return error == NetworkError.NoConnection ||
                   error == NetworkError.Timeout ||
                   error == NetworkError.ServerError;
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 연결 상태 문자열
        /// </summary>
        public string GetConnectionStateString()
        {
            switch (CurrentConnectionState)
            {
                case ConnectionState.Disconnected:
                    return "연결 끊김";
                case ConnectionState.Connecting:
                    return "연결 중...";
                case ConnectionState.Connected:
                    return "연결됨";
                case ConnectionState.Reconnecting:
                    return "재연결 중...";
                default:
                    return "알 수 없음";
            }
        }

        /// <summary>
        /// 에러 문자열
        /// </summary>
        public static string GetErrorString(NetworkError error)
        {
            switch (error)
            {
                case NetworkError.None:
                    return "";
                case NetworkError.NoConnection:
                    return "인터넷 연결을 확인해주세요.";
                case NetworkError.ServerError:
                    return "서버 오류가 발생했습니다. 잠시 후 다시 시도해주세요.";
                case NetworkError.AuthenticationFailed:
                    return "인증에 실패했습니다. 다시 로그인해주세요.";
                case NetworkError.RateLimited:
                    return "요청이 너무 많습니다. 잠시 후 다시 시도해주세요.";
                case NetworkError.InvalidData:
                    return "잘못된 데이터입니다.";
                case NetworkError.Timeout:
                    return "요청 시간이 초과되었습니다.";
                case NetworkError.Cancelled:
                    return "요청이 취소되었습니다.";
                default:
                    return "알 수 없는 오류가 발생했습니다.";
            }
        }

        #endregion

        #region 데이터 클래스

        [Serializable]
        private class ErrorResponse
        {
            public string message;
            public string code;
        }

        #endregion
    }
}
