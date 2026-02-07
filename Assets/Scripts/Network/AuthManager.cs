using System;
using UnityEngine;

namespace HexaMerge.Network
{
    /// <summary>
    /// 인증 관리자
    /// 앱 ID 생성 및 Google Sign-In 처리
    /// </summary>
    public class AuthManager : MonoBehaviour
    {
        #region 싱글톤

        private static AuthManager _instance;
        public static AuthManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<AuthManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("AuthManager");
                        _instance = go.AddComponent<AuthManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        private const string APP_ID_KEY = "HexaMerge_AppId";
        private const string USER_PROFILE_KEY = "HexaMerge_UserProfile";

        #endregion

        #region 이벤트

        /// <summary>인증 상태 변경 이벤트</summary>
        public event Action<AuthState> OnAuthStateChanged;

        /// <summary>프로필 업데이트 이벤트</summary>
        public event Action<UserProfile> OnProfileUpdated;

        /// <summary>인증 에러 이벤트</summary>
        public event Action<NetworkError, string> OnAuthError;

        #endregion

        #region 속성

        /// <summary>현재 인증 상태</summary>
        public AuthState CurrentAuthState { get; private set; } = AuthState.NotAuthenticated;

        /// <summary>현재 사용자 프로필</summary>
        public UserProfile CurrentProfile { get; private set; }

        /// <summary>앱 ID</summary>
        public string AppId { get; private set; }

        /// <summary>인증 여부</summary>
        public bool IsAuthenticated => CurrentAuthState != AuthState.NotAuthenticated;

        /// <summary>Google 로그인 여부</summary>
        public bool IsGoogleSignedIn => CurrentAuthState == AuthState.GoogleSignedIn;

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
        /// 인증 시스템 초기화
        /// </summary>
        private void Initialize()
        {
            // 앱 ID 로드 또는 생성
            AppId = LoadOrCreateAppId();

            // 저장된 프로필 로드
            CurrentProfile = LoadProfile();

            if (CurrentProfile == null)
            {
                // 새 프로필 생성
                CurrentProfile = new UserProfile(AppId);
                SaveProfile();
            }

            // 인증 상태 설정
            if (CurrentProfile.IsGoogleSignedIn)
            {
                SetAuthState(AuthState.GoogleSignedIn);
            }
            else
            {
                SetAuthState(AuthState.Anonymous);
            }

            Debug.Log($"[AuthManager] 초기화 완료 - AppId: {AppId}, AuthState: {CurrentAuthState}");
        }

        #endregion

        #region 앱 ID 관리

        /// <summary>
        /// 앱 ID 로드 또는 생성
        /// </summary>
        private string LoadOrCreateAppId()
        {
            string appId = PlayerPrefs.GetString(APP_ID_KEY, null);

            if (string.IsNullOrEmpty(appId))
            {
                appId = GenerateAppId();
                PlayerPrefs.SetString(APP_ID_KEY, appId);
                PlayerPrefs.Save();
                Debug.Log($"[AuthManager] 새 앱 ID 생성: {appId}");
            }

            return appId;
        }

        /// <summary>
        /// 고유 앱 ID 생성
        /// </summary>
        private string GenerateAppId()
        {
            // 기기 고유 ID + 타임스탬프 조합
            string deviceId = SystemInfo.deviceUniqueIdentifier;
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            // 해시 생성
            string combined = $"{deviceId}_{timestamp}";
            int hash = combined.GetHashCode();

            // 16자리 ID 생성
            return $"HM{Math.Abs(hash):X8}{timestamp % 100000:D5}";
        }

        #endregion

        #region 프로필 관리

        /// <summary>
        /// 프로필 저장
        /// </summary>
        public void SaveProfile()
        {
            if (CurrentProfile == null) return;

            string json = CurrentProfile.ToJson();
            PlayerPrefs.SetString(USER_PROFILE_KEY, json);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 프로필 로드
        /// </summary>
        private UserProfile LoadProfile()
        {
            string json = PlayerPrefs.GetString(USER_PROFILE_KEY, null);
            return UserProfile.FromJson(json);
        }

        /// <summary>
        /// 표시 이름 변경
        /// </summary>
        public bool SetDisplayName(string name)
        {
            if (CurrentProfile == null) return false;

            if (CurrentProfile.SetDisplayName(name))
            {
                SaveProfile();
                OnProfileUpdated?.Invoke(CurrentProfile);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 점수 업데이트
        /// </summary>
        public bool UpdateScore(int score, int? dailySeed = null)
        {
            if (CurrentProfile == null) return false;

            bool updated = CurrentProfile.UpdateHighScore(score, dailySeed);
            SaveProfile();
            OnProfileUpdated?.Invoke(CurrentProfile);

            return updated;
        }

        #endregion

        #region Google Sign-In

        /// <summary>
        /// Google 로그인 시작
        /// </summary>
        public void SignInWithGoogle()
        {
            // TODO: 실제 Google Sign-In SDK 연동
            // 현재는 플레이스홀더 구현

            Debug.Log("[AuthManager] Google Sign-In 시작");

#if UNITY_EDITOR
            // 에디터에서는 테스트용 로그인
            SimulateGoogleSignIn();
#else
            // 실제 빌드에서는 Google Sign-In SDK 호출
            // GoogleSignIn.DefaultInstance.SignIn().ContinueWith(OnGoogleAuthFinished);
            OnAuthError?.Invoke(NetworkError.Unknown, "Google Sign-In이 아직 구현되지 않았습니다.");
#endif
        }

        /// <summary>
        /// Google 로그아웃
        /// </summary>
        public void SignOutFromGoogle()
        {
            if (!IsGoogleSignedIn)
            {
                Debug.LogWarning("[AuthManager] Google 로그인 상태가 아닙니다.");
                return;
            }

            CurrentProfile.UnlinkGoogle();
            SaveProfile();
            SetAuthState(AuthState.Anonymous);

            Debug.Log("[AuthManager] Google 로그아웃 완료");
        }

        /// <summary>
        /// 테스트용 Google 로그인 시뮬레이션
        /// </summary>
        private void SimulateGoogleSignIn()
        {
            string testGoogleId = $"google_test_{UnityEngine.Random.Range(10000, 99999)}";
            string testName = $"TestUser_{UnityEngine.Random.Range(100, 999)}";
            string testImageUrl = null;

            OnGoogleSignInSuccess(testGoogleId, testName, testImageUrl);
        }

        /// <summary>
        /// Google 로그인 성공 처리
        /// </summary>
        private void OnGoogleSignInSuccess(string googleId, string displayName, string imageUrl)
        {
            if (CurrentProfile == null)
            {
                OnAuthError?.Invoke(NetworkError.InvalidData, "프로필이 초기화되지 않았습니다.");
                return;
            }

            CurrentProfile.LinkGoogle(googleId, displayName, imageUrl);
            SaveProfile();
            SetAuthState(AuthState.GoogleSignedIn);

            Debug.Log($"[AuthManager] Google 로그인 성공 - {displayName}");
        }

        /// <summary>
        /// Google 로그인 실패 처리
        /// </summary>
        private void OnGoogleSignInFailed(string errorMessage)
        {
            Debug.LogError($"[AuthManager] Google 로그인 실패 - {errorMessage}");
            OnAuthError?.Invoke(NetworkError.AuthenticationFailed, errorMessage);
        }

        #endregion

        #region 상태 관리

        /// <summary>
        /// 인증 상태 설정
        /// </summary>
        private void SetAuthState(AuthState newState)
        {
            if (CurrentAuthState == newState) return;

            AuthState oldState = CurrentAuthState;
            CurrentAuthState = newState;

            Debug.Log($"[AuthManager] 인증 상태 변경: {oldState} -> {newState}");
            OnAuthStateChanged?.Invoke(newState);
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 사용자 ID 가져오기 (Google ID 우선, 없으면 App ID)
        /// </summary>
        public string GetUserId()
        {
            if (IsGoogleSignedIn && CurrentProfile != null)
            {
                return CurrentProfile.googleId;
            }
            return AppId;
        }

        /// <summary>
        /// 랭킹용 사용자 정보 가져오기
        /// </summary>
        public RankingEntry GetCurrentUserRankingEntry(int score, int rank = 0, int dailySeed = 0)
        {
            if (CurrentProfile == null) return null;

            return new RankingEntry(GetUserId(), CurrentProfile.displayName, score, rank)
            {
                profileImageUrl = CurrentProfile.profileImageUrl,
                dailySeed = dailySeed
            };
        }

        /// <summary>
        /// 모든 로컬 데이터 삭제 (디버그용)
        /// </summary>
        public void ClearAllData()
        {
            PlayerPrefs.DeleteKey(APP_ID_KEY);
            PlayerPrefs.DeleteKey(USER_PROFILE_KEY);
            PlayerPrefs.Save();

            AppId = null;
            CurrentProfile = null;
            SetAuthState(AuthState.NotAuthenticated);

            Debug.Log("[AuthManager] 모든 로컬 데이터 삭제됨");

            // 재초기화
            Initialize();
        }

        #endregion
    }
}
