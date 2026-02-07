using System;
using UnityEngine;

namespace HexaMerge.Network
{
    /// <summary>
    /// Firebase 설정 ScriptableObject
    /// 실제 Firebase 프로젝트 연동 시 사용
    /// </summary>
    [CreateAssetMenu(fileName = "FirebaseConfig", menuName = "HexaMerge/Firebase Config")]
    public class FirebaseConfig : ScriptableObject
    {
        [Header("Firebase 프로젝트 설정")]
        [Tooltip("Firebase 콘솔에서 확인")]
        public string projectId = "hexa-merge-game";

        [Tooltip("Firebase 콘솔에서 확인")]
        public string apiKey = "";

        [Tooltip("Firebase 콘솔에서 확인")]
        public string databaseUrl = "https://hexa-merge-game.firebaseio.com";

        [Header("인증 설정")]
        public bool enableGoogleSignIn = true;
        public bool enableAnonymousAuth = true;
        public string googleWebClientId = "";

        [Header("Realtime Database 경로")]
        public string rankingPath = "rankings";
        public string usersPath = "users";
        public string dailyRankingPath = "daily_rankings";

        [Header("Cloud Functions")]
        public string functionsRegion = "asia-northeast3";
        public string submitScoreFunction = "submitScore";
        public string getRankingFunction = "getRanking";

        [Header("개발/테스트 설정")]
        public bool useEmulator = false;
        public string emulatorHost = "localhost";
        public int authEmulatorPort = 9099;
        public int databaseEmulatorPort = 9000;
        public int functionsEmulatorPort = 5001;

        /// <summary>
        /// 설정 유효성 검사
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(projectId) &&
                   !string.IsNullOrEmpty(databaseUrl);
        }

        /// <summary>
        /// 데이터베이스 URL 가져오기 (에뮬레이터 고려)
        /// </summary>
        public string GetDatabaseUrl()
        {
            if (useEmulator)
            {
                return $"http://{emulatorHost}:{databaseEmulatorPort}";
            }
            return databaseUrl;
        }

        /// <summary>
        /// Functions URL 가져오기
        /// </summary>
        public string GetFunctionsUrl(string functionName)
        {
            if (useEmulator)
            {
                return $"http://{emulatorHost}:{functionsEmulatorPort}/{projectId}/{functionsRegion}/{functionName}";
            }
            return $"https://{functionsRegion}-{projectId}.cloudfunctions.net/{functionName}";
        }
    }

    /// <summary>
    /// Firebase 초기화 및 관리
    /// </summary>
    public class FirebaseManager : MonoBehaviour
    {
        #region 싱글톤

        private static FirebaseManager _instance;
        public static FirebaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<FirebaseManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("FirebaseManager");
                        _instance = go.AddComponent<FirebaseManager>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>Firebase 초기화 완료 이벤트</summary>
        public event Action<bool> OnInitialized;

        /// <summary>인증 상태 변경 이벤트</summary>
        public event Action<FirebaseAuthState> OnAuthStateChanged;

        #endregion

        #region 설정

        [Header("Firebase 설정")]
        [SerializeField] private FirebaseConfig _config;

        #endregion

        #region 상태

        private bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;

        private FirebaseAuthState _authState = FirebaseAuthState.Unknown;
        public FirebaseAuthState AuthState => _authState;

        private string _currentUserId;
        public string CurrentUserId => _currentUserId;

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

            Initialize();
        }

        #endregion

        #region 초기화

        /// <summary>
        /// Firebase 초기화
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;

            Debug.Log("[FirebaseManager] Initializing Firebase...");

#if UNITY_EDITOR
            // 에디터에서는 시뮬레이션 모드
            SimulateInitialization();
#else
            // 실제 Firebase 초기화
            // TODO: Firebase SDK 연동 시 아래 코드 활성화
            // Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
            //     var dependencyStatus = task.Result;
            //     if (dependencyStatus == Firebase.DependencyStatus.Available) {
            //         InitializeFirebaseComponents();
            //     } else {
            //         Debug.LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
            //         OnInitialized?.Invoke(false);
            //     }
            // });
            SimulateInitialization();
#endif
        }

        private void SimulateInitialization()
        {
            _isInitialized = true;
            _authState = FirebaseAuthState.NotAuthenticated;

            Debug.Log("[FirebaseManager] Firebase initialized (simulation mode)");
            OnInitialized?.Invoke(true);

            // 저장된 익명 사용자 복원
            RestoreAnonymousUser();
        }

        private void RestoreAnonymousUser()
        {
            string savedUserId = PlayerPrefs.GetString("firebase_user_id", "");
            if (!string.IsNullOrEmpty(savedUserId))
            {
                _currentUserId = savedUserId;
                _authState = FirebaseAuthState.Anonymous;
                OnAuthStateChanged?.Invoke(_authState);
            }
        }

        #endregion

        #region 인증

        /// <summary>
        /// 익명 로그인
        /// </summary>
        public void SignInAnonymously(Action<bool, string> callback)
        {
            if (!_isInitialized)
            {
                callback?.Invoke(false, "Firebase not initialized");
                return;
            }

            Debug.Log("[FirebaseManager] Signing in anonymously...");

#if UNITY_EDITOR
            // 에디터 시뮬레이션
            _currentUserId = GenerateUserId();
            _authState = FirebaseAuthState.Anonymous;
            PlayerPrefs.SetString("firebase_user_id", _currentUserId);
            PlayerPrefs.Save();

            OnAuthStateChanged?.Invoke(_authState);
            callback?.Invoke(true, _currentUserId);
#else
            // TODO: 실제 Firebase 익명 인증
            // Firebase.Auth.FirebaseAuth.DefaultInstance.SignInAnonymouslyAsync().ContinueWith(task => {
            //     if (task.IsCanceled || task.IsFaulted) {
            //         callback?.Invoke(false, task.Exception?.Message);
            //         return;
            //     }
            //     var user = task.Result.User;
            //     _currentUserId = user.UserId;
            //     _authState = FirebaseAuthState.Anonymous;
            //     OnAuthStateChanged?.Invoke(_authState);
            //     callback?.Invoke(true, _currentUserId);
            // });
            _currentUserId = GenerateUserId();
            _authState = FirebaseAuthState.Anonymous;
            PlayerPrefs.SetString("firebase_user_id", _currentUserId);
            OnAuthStateChanged?.Invoke(_authState);
            callback?.Invoke(true, _currentUserId);
#endif
        }

        /// <summary>
        /// Google 로그인
        /// </summary>
        public void SignInWithGoogle(Action<bool, string> callback)
        {
            if (!_isInitialized)
            {
                callback?.Invoke(false, "Firebase not initialized");
                return;
            }

            Debug.Log("[FirebaseManager] Signing in with Google...");

#if UNITY_EDITOR
            // 에디터 시뮬레이션
            _currentUserId = "google_" + GenerateUserId();
            _authState = FirebaseAuthState.Google;
            OnAuthStateChanged?.Invoke(_authState);
            callback?.Invoke(true, _currentUserId);
#else
            // TODO: 실제 Google Sign-In + Firebase 연동
            // 1. Google Sign-In으로 ID 토큰 획득
            // 2. Firebase Auth에 credential 전달
            callback?.Invoke(false, "Google Sign-In not implemented");
#endif
        }

        /// <summary>
        /// 로그아웃
        /// </summary>
        public void SignOut()
        {
            Debug.Log("[FirebaseManager] Signing out...");

            _currentUserId = null;
            _authState = FirebaseAuthState.NotAuthenticated;

            PlayerPrefs.DeleteKey("firebase_user_id");
            PlayerPrefs.Save();

            OnAuthStateChanged?.Invoke(_authState);
        }

        private string GenerateUserId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 16);
        }

        #endregion

        #region 데이터베이스

        /// <summary>
        /// 데이터 쓰기
        /// </summary>
        public void WriteData(string path, object data, Action<bool> callback)
        {
            if (!_isInitialized)
            {
                callback?.Invoke(false);
                return;
            }

            string json = JsonUtility.ToJson(data);
            Debug.Log($"[FirebaseManager] Writing to {path}: {json}");

#if UNITY_EDITOR
            // 에디터 시뮬레이션 - PlayerPrefs에 저장
            PlayerPrefs.SetString($"firebase_{path}", json);
            PlayerPrefs.Save();
            callback?.Invoke(true);
#else
            // TODO: 실제 Firebase Realtime Database 쓰기
            callback?.Invoke(true);
#endif
        }

        /// <summary>
        /// 데이터 읽기
        /// </summary>
        public void ReadData<T>(string path, Action<T, string> callback) where T : class
        {
            if (!_isInitialized)
            {
                callback?.Invoke(null, "Firebase not initialized");
                return;
            }

            Debug.Log($"[FirebaseManager] Reading from {path}");

#if UNITY_EDITOR
            // 에디터 시뮬레이션
            string json = PlayerPrefs.GetString($"firebase_{path}", "");
            if (string.IsNullOrEmpty(json))
            {
                callback?.Invoke(null, null);
            }
            else
            {
                try
                {
                    T data = JsonUtility.FromJson<T>(json);
                    callback?.Invoke(data, null);
                }
                catch (Exception e)
                {
                    callback?.Invoke(null, e.Message);
                }
            }
#else
            // TODO: 실제 Firebase Realtime Database 읽기
            callback?.Invoke(null, "Not implemented");
#endif
        }

        #endregion

        #region Cloud Functions

        /// <summary>
        /// Cloud Function 호출
        /// </summary>
        public void CallFunction(string functionName, object data, Action<string, string> callback)
        {
            if (!_isInitialized)
            {
                callback?.Invoke(null, "Firebase not initialized");
                return;
            }

            string url = _config != null ?
                _config.GetFunctionsUrl(functionName) :
                $"https://us-central1-hexa-merge-game.cloudfunctions.net/{functionName}";

            Debug.Log($"[FirebaseManager] Calling function: {url}");

            // NetworkManager를 통해 HTTP 요청
            StartCoroutine(NetworkManager.Instance.PostRequest(
                url,
                JsonUtility.ToJson(data),
                (response, error) => callback?.Invoke(response, error)
            ));
        }

        #endregion
    }

    /// <summary>
    /// Firebase 인증 상태
    /// </summary>
    public enum FirebaseAuthState
    {
        Unknown,
        NotAuthenticated,
        Anonymous,
        Google,
        Email
    }
}
