using System;
using System.Collections;
using UnityEngine;

namespace HexaMerge.Monetization
{
    /// <summary>
    /// 광고 관리자
    /// 보상형 광고 관리 (강제 광고 없음 정책)
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        #region 싱글톤

        private static AdManager _instance;
        public static AdManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<AdManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("AdManager");
                        _instance = go.AddComponent<AdManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        private const string AD_FREE_KEY = "HexaMerge_AdFree";
        private const string UNITY_ADS_GAME_ID_ANDROID = "YOUR_ANDROID_GAME_ID";
        private const string UNITY_ADS_GAME_ID_IOS = "YOUR_IOS_GAME_ID";
        private const string REWARDED_AD_UNIT_ID = "Rewarded_Android";
        private const float AD_LOAD_TIMEOUT = 30f;
        private const float AD_RETRY_DELAY = 5f;

        #endregion

        #region 설정

        [Header("테스트 설정")]
        [SerializeField] private bool _testMode = true;
        [SerializeField] private float _testAdDuration = 3f;

        [Header("보상 설정")]
        [SerializeField] private int _extraLifeRewardCoins = 0;
        [SerializeField] private int _coinsRewardAmount = 100;
        [SerializeField] private float _scoreBoosterDuration = 30f;
        [SerializeField] private float _expBoosterDuration = 30f;

        #endregion

        #region 이벤트

        /// <summary>보상 지급 이벤트</summary>
        public event Action<RewardType, RewardData> OnRewardGranted;

        /// <summary>광고 로드 완료 이벤트</summary>
        public event Action OnAdLoaded;

        /// <summary>광고 로드 실패 이벤트</summary>
        public event Action<string> OnAdLoadFailed;

        /// <summary>광고 표시 시작 이벤트</summary>
        public event Action OnAdStarted;

        /// <summary>광고 표시 완료 이벤트</summary>
        public event Action<bool> OnAdCompleted; // true = 보상 획득

        /// <summary>광고 제거 구매 이벤트</summary>
        public event Action OnAdFreeActivated;

        #endregion

        #region 속성

        /// <summary>광고 제거 구매 여부</summary>
        public bool IsAdFree { get; private set; }

        /// <summary>보상형 광고 준비 상태</summary>
        public bool IsRewardedAdReady => _adState == AdState.Ready;

        /// <summary>현재 광고 상태</summary>
        public AdState CurrentAdState => _adState;

        /// <summary>광고 표시 중 여부</summary>
        public bool IsShowingAd => _adState == AdState.Showing;

        #endregion

        #region 내부 변수

        private AdState _adState = AdState.NotLoaded;
        private RewardType _pendingRewardType;
        private Action<bool> _pendingCallback;
        private Coroutine _loadCoroutine;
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

        #endregion

        #region 초기화

        /// <summary>
        /// 광고 시스템 초기화
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;

            // 광고 제거 상태 로드
            IsAdFree = PlayerPrefs.GetInt(AD_FREE_KEY, 0) == 1;

            if (IsAdFree)
            {
                Debug.Log("[AdManager] 광고 제거 활성화됨 - 광고 로드 스킵");
                _isInitialized = true;
                return;
            }

            // TODO: Unity Ads 또는 AdMob SDK 초기화
            // Advertisement.Initialize(GetGameId(), _testMode, this);

            Debug.Log($"[AdManager] 초기화 완료 (테스트 모드: {_testMode})");
            _isInitialized = true;

            // 광고 미리 로드
            LoadRewardedAd();
        }

        /// <summary>
        /// 플랫폼별 게임 ID 가져오기
        /// </summary>
        private string GetGameId()
        {
#if UNITY_ANDROID
            return UNITY_ADS_GAME_ID_ANDROID;
#elif UNITY_IOS
            return UNITY_ADS_GAME_ID_IOS;
#else
            return UNITY_ADS_GAME_ID_ANDROID;
#endif
        }

        #endregion

        #region 광고 로드

        /// <summary>
        /// 보상형 광고 로드
        /// </summary>
        public void LoadRewardedAd()
        {
            if (IsAdFree)
            {
                Debug.Log("[AdManager] 광고 제거됨 - 로드 스킵");
                return;
            }

            if (_adState == AdState.Loading || _adState == AdState.Ready)
            {
                Debug.Log($"[AdManager] 이미 로드 중이거나 준비됨 (상태: {_adState})");
                return;
            }

            _adState = AdState.Loading;
            Debug.Log("[AdManager] 보상형 광고 로드 시작");

            // TODO: 실제 SDK 호출
            // Advertisement.Load(REWARDED_AD_UNIT_ID, this);

#if UNITY_EDITOR
            // 에디터에서는 즉시 로드 완료 시뮬레이션
            StartCoroutine(SimulateAdLoad());
#endif
        }

        /// <summary>
        /// 광고 로드 시뮬레이션 (에디터용)
        /// </summary>
        private IEnumerator SimulateAdLoad()
        {
            yield return new WaitForSeconds(0.5f);
            OnRewardedAdLoaded();
        }

        /// <summary>
        /// 광고 로드 완료 콜백
        /// </summary>
        private void OnRewardedAdLoaded()
        {
            _adState = AdState.Ready;
            Debug.Log("[AdManager] 보상형 광고 로드 완료");
            OnAdLoaded?.Invoke();
        }

        /// <summary>
        /// 광고 로드 실패 콜백
        /// </summary>
        private void OnRewardedAdLoadFailed(string error)
        {
            _adState = AdState.Failed;
            Debug.LogWarning($"[AdManager] 보상형 광고 로드 실패: {error}");
            OnAdLoadFailed?.Invoke(error);

            // 재시도
            StartCoroutine(RetryLoadAd());
        }

        /// <summary>
        /// 광고 로드 재시도
        /// </summary>
        private IEnumerator RetryLoadAd()
        {
            yield return new WaitForSeconds(AD_RETRY_DELAY);
            LoadRewardedAd();
        }

        #endregion

        #region 광고 표시

        /// <summary>
        /// 보상형 광고 표시
        /// </summary>
        /// <param name="rewardType">보상 타입</param>
        /// <param name="onComplete">완료 콜백 (true = 보상 획득)</param>
        public void ShowRewardedAd(RewardType rewardType, Action<bool> onComplete = null)
        {
            if (IsAdFree)
            {
                Debug.Log("[AdManager] 광고 제거됨 - 즉시 보상 지급");
                GrantReward(rewardType);
                onComplete?.Invoke(true);
                return;
            }

            if (!IsRewardedAdReady)
            {
                Debug.LogWarning("[AdManager] 광고가 준비되지 않았습니다");
                onComplete?.Invoke(false);
                return;
            }

            _pendingRewardType = rewardType;
            _pendingCallback = onComplete;
            _adState = AdState.Showing;

            Debug.Log($"[AdManager] 보상형 광고 표시 (보상: {rewardType})");
            OnAdStarted?.Invoke();

            // TODO: 실제 SDK 호출
            // Advertisement.Show(REWARDED_AD_UNIT_ID, this);

#if UNITY_EDITOR
            // 에디터에서는 광고 시청 시뮬레이션
            StartCoroutine(SimulateAdWatch());
#endif
        }

        /// <summary>
        /// 광고 시청 시뮬레이션 (에디터용)
        /// </summary>
        private IEnumerator SimulateAdWatch()
        {
            Debug.Log($"[AdManager] 광고 시청 시뮬레이션 ({_testAdDuration}초)");

            // 게임 일시정지
            float originalTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            yield return new WaitForSecondsRealtime(_testAdDuration);

            // 게임 재개
            Time.timeScale = originalTimeScale;

            // 완료 처리 (80% 확률로 성공 시뮬레이션)
            bool success = UnityEngine.Random.value < 0.8f || _testMode;
            OnRewardedAdCompleted(success);
        }

        /// <summary>
        /// 광고 시청 완료 콜백
        /// </summary>
        private void OnRewardedAdCompleted(bool rewarded)
        {
            _adState = AdState.NotLoaded;

            if (rewarded)
            {
                Debug.Log($"[AdManager] 광고 시청 완료 - 보상 지급: {_pendingRewardType}");
                GrantReward(_pendingRewardType);
            }
            else
            {
                Debug.Log("[AdManager] 광고 시청 미완료 - 보상 없음");
            }

            OnAdCompleted?.Invoke(rewarded);
            _pendingCallback?.Invoke(rewarded);
            _pendingCallback = null;

            // 다음 광고 미리 로드
            LoadRewardedAd();
        }

        #endregion

        #region 보상 지급

        /// <summary>
        /// 보상 지급
        /// </summary>
        private void GrantReward(RewardType rewardType)
        {
            RewardData reward = CreateRewardData(rewardType);

            Debug.Log($"[AdManager] 보상 지급: {rewardType} - {reward.GetDescription()}");
            OnRewardGranted?.Invoke(rewardType, reward);

            // TODO: 실제 보상 적용
            // 이 부분은 게임 시스템과 연동 필요
            switch (rewardType)
            {
                case RewardType.ExtraLife:
                    // GameManager.Instance.ContinueGame();
                    break;

                case RewardType.RandomItem:
                    // ProgressionManager.Instance.AddRandomItem();
                    break;

                case RewardType.ScoreBooster:
                    // ScoreManager.Instance.ActivateBooster(reward.duration);
                    break;

                case RewardType.Coins:
                    // CurrencyManager.Instance.AddCoins(reward.amount);
                    break;

                case RewardType.ExpBooster:
                    // ProgressionManager.Instance.ActivateExpBooster(reward.duration);
                    break;

                case RewardType.RemoveBlocks:
                    // MergeManager.Instance.RemoveRandomBlocks(reward.amount);
                    break;
            }
        }

        /// <summary>
        /// 보상 데이터 생성
        /// </summary>
        private RewardData CreateRewardData(RewardType rewardType)
        {
            switch (rewardType)
            {
                case RewardType.ExtraLife:
                    return new RewardData(rewardType, 1);

                case RewardType.RandomItem:
                    return new RewardData(rewardType, 1);

                case RewardType.ScoreBooster:
                    return new RewardData(rewardType, 2, _scoreBoosterDuration);

                case RewardType.Coins:
                    return new RewardData(rewardType, _coinsRewardAmount);

                case RewardType.ExpBooster:
                    return new RewardData(rewardType, 2, _expBoosterDuration);

                case RewardType.RemoveBlocks:
                    return new RewardData(rewardType, 3);

                default:
                    return new RewardData(rewardType, 1);
            }
        }

        #endregion

        #region 광고 제거

        /// <summary>
        /// 광고 제거 활성화 (인앱 구매 후 호출)
        /// </summary>
        public void ActivateAdFree()
        {
            if (IsAdFree)
            {
                Debug.Log("[AdManager] 이미 광고 제거됨");
                return;
            }

            IsAdFree = true;
            PlayerPrefs.SetInt(AD_FREE_KEY, 1);
            PlayerPrefs.Save();

            // 진행 중인 광고 로드 취소
            if (_loadCoroutine != null)
            {
                StopCoroutine(_loadCoroutine);
                _loadCoroutine = null;
            }

            _adState = AdState.NotLoaded;

            Debug.Log("[AdManager] 광고 제거 활성화됨");
            OnAdFreeActivated?.Invoke();
        }

        /// <summary>
        /// 광고 제거 상태 복원 (구매 복원 후 호출)
        /// </summary>
        public void RestoreAdFree()
        {
            ActivateAdFree();
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 광고 표시 가능 여부 (광고 제거 시 항상 true)
        /// </summary>
        public bool CanShowRewardedAd()
        {
            return IsAdFree || IsRewardedAdReady;
        }

        /// <summary>
        /// 광고 버튼 텍스트 가져오기
        /// </summary>
        public string GetAdButtonText(RewardType rewardType)
        {
            if (IsAdFree)
            {
                return "무료";
            }

            RewardData reward = CreateRewardData(rewardType);
            return $"광고 보기\n{reward.GetDescription()}";
        }

        /// <summary>
        /// 모든 데이터 초기화 (디버그용)
        /// </summary>
        public void ResetAllData()
        {
            PlayerPrefs.DeleteKey(AD_FREE_KEY);
            PlayerPrefs.Save();
            IsAdFree = false;
            _adState = AdState.NotLoaded;
            Debug.Log("[AdManager] 모든 데이터 초기화됨");
        }

        #endregion
    }
}
