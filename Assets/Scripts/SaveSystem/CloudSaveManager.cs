using System;
using System.Collections;
using UnityEngine;

namespace HexaMerge.SaveSystem
{
    /// <summary>
    /// 클라우드 저장 관리자
    /// Google Play Games 클라우드 저장 연동
    /// </summary>
    public class CloudSaveManager : MonoBehaviour
    {
        #region 싱글톤

        private static CloudSaveManager _instance;
        public static CloudSaveManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<CloudSaveManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("CloudSaveManager");
                        _instance = go.AddComponent<CloudSaveManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        private const string CLOUD_SAVE_SLOT = "hexamerge_save";
        private const int MAX_CLOUD_SLOTS = 3;

        #endregion

        #region 이벤트

        /// <summary>클라우드 저장 완료 이벤트</summary>
        public event Action OnCloudSaveCompleted;

        /// <summary>클라우드 로드 완료 이벤트</summary>
        public event Action<SaveData> OnCloudLoadCompleted;

        /// <summary>클라우드 에러 이벤트</summary>
        public event Action<string> OnCloudError;

        /// <summary>동기화 충돌 이벤트</summary>
        public event Action<SaveData, SaveData> OnSyncConflict; // (local, cloud)

        /// <summary>동기화 완료 이벤트</summary>
        public event Action OnSyncCompleted;

        #endregion

        #region 속성

        /// <summary>클라우드 저장 가능 여부</summary>
        public bool IsCloudSaveAvailable { get; private set; }

        /// <summary>동기화 중 여부</summary>
        public bool IsSyncing { get; private set; }

        /// <summary>마지막 클라우드 저장 시간</summary>
        public DateTime LastCloudSaveTime { get; private set; }

        /// <summary>마지막 동기화 시간</summary>
        public DateTime LastSyncTime { get; private set; }

        #endregion

        #region 내부 변수

        private bool _isInitialized;
        private SaveData _pendingCloudData;
        private ConflictResolutionStrategy _conflictStrategy = ConflictResolutionStrategy.PreferNewer;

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

        #endregion

        #region 초기화

        /// <summary>
        /// 클라우드 저장 시스템 초기화
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;

            // TODO: Google Play Games 인증 확인
            // PlayGamesPlatform.Instance.Authenticate(OnAuthenticated);

#if UNITY_EDITOR
            // 에디터에서는 클라우드 저장 시뮬레이션
            IsCloudSaveAvailable = true;
            _isInitialized = true;
            Debug.Log("[CloudSaveManager] 초기화 완료 (시뮬레이션 모드)");
#else
            _isInitialized = true;
            Debug.Log("[CloudSaveManager] 초기화 완료");
#endif
        }

        /// <summary>
        /// 인증 완료 콜백
        /// </summary>
        private void OnAuthenticated(bool success)
        {
            IsCloudSaveAvailable = success;

            if (success)
            {
                Debug.Log("[CloudSaveManager] Google Play Games 인증 성공");
                // 자동 동기화
                SyncWithCloud();
            }
            else
            {
                Debug.LogWarning("[CloudSaveManager] Google Play Games 인증 실패");
            }
        }

        #endregion

        #region 클라우드 저장

        /// <summary>
        /// 클라우드에 저장
        /// </summary>
        public void SaveToCloud(SaveData data = null)
        {
            if (!IsCloudSaveAvailable)
            {
                Debug.LogWarning("[CloudSaveManager] 클라우드 저장 불가");
                OnCloudError?.Invoke("클라우드 저장을 사용할 수 없습니다.");
                return;
            }

            data = data ?? SaveManager.Instance?.CurrentData;
            if (data == null)
            {
                OnCloudError?.Invoke("저장할 데이터가 없습니다.");
                return;
            }

            StartCoroutine(SaveToCloudCoroutine(data));
        }

        /// <summary>
        /// 클라우드 저장 코루틴
        /// </summary>
        private IEnumerator SaveToCloudCoroutine(SaveData data)
        {
            Debug.Log("[CloudSaveManager] 클라우드 저장 시작");

            // TODO: 실제 Google Play Games 저장
            // var savedGame = PlayGamesPlatform.Instance.SavedGame;
            // savedGame.OpenWithAutomaticConflictResolution(...);

            yield return new WaitForSeconds(0.5f); // 네트워크 지연 시뮬레이션

#if UNITY_EDITOR
            // 에디터에서는 시뮬레이션
            SimulateCloudSave(data);
#endif

            LastCloudSaveTime = DateTime.Now;
            Debug.Log($"[CloudSaveManager] 클라우드 저장 완료 - {LastCloudSaveTime:HH:mm:ss}");
            OnCloudSaveCompleted?.Invoke();
        }

        /// <summary>
        /// 클라우드 저장 시뮬레이션 (에디터용)
        /// </summary>
        private void SimulateCloudSave(SaveData data)
        {
            // PlayerPrefs에 클라우드 데이터 시뮬레이션 저장
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString($"CloudSave_{CLOUD_SAVE_SLOT}", json);
            PlayerPrefs.Save();
        }

        #endregion

        #region 클라우드 로드

        /// <summary>
        /// 클라우드에서 로드
        /// </summary>
        public void LoadFromCloud()
        {
            if (!IsCloudSaveAvailable)
            {
                Debug.LogWarning("[CloudSaveManager] 클라우드 로드 불가");
                OnCloudError?.Invoke("클라우드 저장을 사용할 수 없습니다.");
                return;
            }

            StartCoroutine(LoadFromCloudCoroutine());
        }

        /// <summary>
        /// 클라우드 로드 코루틴
        /// </summary>
        private IEnumerator LoadFromCloudCoroutine()
        {
            Debug.Log("[CloudSaveManager] 클라우드 로드 시작");

            yield return new WaitForSeconds(0.5f); // 네트워크 지연 시뮬레이션

            SaveData cloudData = null;

#if UNITY_EDITOR
            // 에디터에서는 시뮬레이션
            cloudData = SimulateCloudLoad();
#endif

            if (cloudData != null)
            {
                Debug.Log("[CloudSaveManager] 클라우드 로드 완료");
                _pendingCloudData = cloudData;
                OnCloudLoadCompleted?.Invoke(cloudData);
            }
            else
            {
                Debug.Log("[CloudSaveManager] 클라우드 데이터 없음");
                OnCloudError?.Invoke("클라우드에 저장된 데이터가 없습니다.");
            }
        }

        /// <summary>
        /// 클라우드 로드 시뮬레이션 (에디터용)
        /// </summary>
        private SaveData SimulateCloudLoad()
        {
            string json = PlayerPrefs.GetString($"CloudSave_{CLOUD_SAVE_SLOT}", null);
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region 동기화

        /// <summary>
        /// 로컬과 클라우드 동기화
        /// </summary>
        public void SyncWithCloud()
        {
            if (!IsCloudSaveAvailable)
            {
                Debug.LogWarning("[CloudSaveManager] 동기화 불가");
                return;
            }

            if (IsSyncing)
            {
                Debug.LogWarning("[CloudSaveManager] 이미 동기화 중");
                return;
            }

            StartCoroutine(SyncCoroutine());
        }

        /// <summary>
        /// 동기화 코루틴
        /// </summary>
        private IEnumerator SyncCoroutine()
        {
            IsSyncing = true;
            Debug.Log("[CloudSaveManager] 동기화 시작");

            // 클라우드 데이터 로드
            yield return LoadFromCloudCoroutine();

            SaveData localData = SaveManager.Instance?.CurrentData;
            SaveData cloudData = _pendingCloudData;

            if (localData == null && cloudData == null)
            {
                Debug.Log("[CloudSaveManager] 동기화할 데이터 없음");
                IsSyncing = false;
                OnSyncCompleted?.Invoke();
                yield break;
            }

            // 충돌 해결
            if (localData != null && cloudData != null)
            {
                if (HasConflict(localData, cloudData))
                {
                    ResolveConflict(localData, cloudData);
                }
                else
                {
                    // 충돌 없음 - 최신 데이터 사용
                    if (cloudData.savedAt > localData.savedAt)
                    {
                        ApplyCloudData(cloudData);
                    }
                    else if (localData.savedAt > cloudData.savedAt)
                    {
                        SaveToCloud(localData);
                    }
                }
            }
            else if (cloudData != null)
            {
                // 로컬 데이터 없음 - 클라우드에서 복원
                ApplyCloudData(cloudData);
            }
            else if (localData != null)
            {
                // 클라우드 데이터 없음 - 로컬 업로드
                SaveToCloud(localData);
            }

            LastSyncTime = DateTime.Now;
            IsSyncing = false;
            Debug.Log($"[CloudSaveManager] 동기화 완료 - {LastSyncTime:HH:mm:ss}");
            OnSyncCompleted?.Invoke();
        }

        /// <summary>
        /// 충돌 여부 확인
        /// </summary>
        private bool HasConflict(SaveData local, SaveData cloud)
        {
            // 점수가 다르면 충돌
            if (local.highScore != cloud.highScore)
                return true;

            // 레벨이 다르면 충돌
            if (local.level != cloud.level)
                return true;

            // 아이템 개수가 다르면 충돌
            if (local.items.Count != cloud.items.Count)
                return true;

            return false;
        }

        /// <summary>
        /// 충돌 해결
        /// </summary>
        private void ResolveConflict(SaveData local, SaveData cloud)
        {
            Debug.Log("[CloudSaveManager] 충돌 감지 - 해결 시작");

            switch (_conflictStrategy)
            {
                case ConflictResolutionStrategy.PreferLocal:
                    SaveToCloud(local);
                    break;

                case ConflictResolutionStrategy.PreferCloud:
                    ApplyCloudData(cloud);
                    break;

                case ConflictResolutionStrategy.PreferNewer:
                    if (cloud.savedAt > local.savedAt)
                    {
                        ApplyCloudData(cloud);
                    }
                    else
                    {
                        SaveToCloud(local);
                    }
                    break;

                case ConflictResolutionStrategy.PreferHigherProgress:
                    if (cloud.highScore > local.highScore || cloud.level > local.level)
                    {
                        ApplyCloudData(cloud);
                    }
                    else
                    {
                        SaveToCloud(local);
                    }
                    break;

                case ConflictResolutionStrategy.Merge:
                    MergeData(local, cloud);
                    break;

                case ConflictResolutionStrategy.AskUser:
                    OnSyncConflict?.Invoke(local, cloud);
                    break;
            }
        }

        /// <summary>
        /// 클라우드 데이터 적용
        /// </summary>
        private void ApplyCloudData(SaveData cloudData)
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.ImportData(JsonUtility.ToJson(cloudData));
            }
            Debug.Log("[CloudSaveManager] 클라우드 데이터 적용 완료");
        }

        /// <summary>
        /// 데이터 병합
        /// </summary>
        private void MergeData(SaveData local, SaveData cloud)
        {
            // 높은 값 사용
            local.highScore = Mathf.Max(local.highScore, cloud.highScore);
            local.level = Mathf.Max(local.level, cloud.level);
            local.maxCombo = Mathf.Max(local.maxCombo, cloud.maxCombo);
            local.maxLevelReached = Mathf.Max(local.maxLevelReached, cloud.maxLevelReached);
            local.totalGames = Mathf.Max(local.totalGames, cloud.totalGames);
            local.totalMerges = Mathf.Max(local.totalMerges, cloud.totalMerges);
            local.totalPlayTime = Mathf.Max(local.totalPlayTime, cloud.totalPlayTime);

            // 코인은 최대값
            local.coins = Mathf.Max(local.coins, cloud.coins);

            // 구매 내역 합침
            foreach (var productId in cloud.purchasedProducts)
            {
                if (!local.purchasedProducts.Contains(productId))
                {
                    local.purchasedProducts.Add(productId);
                }
            }

            // 광고 제거는 하나라도 있으면 적용
            local.adFree = local.adFree || cloud.adFree;

            SaveManager.Instance?.Save();
            SaveToCloud(local);

            Debug.Log("[CloudSaveManager] 데이터 병합 완료");
        }

        #endregion

        #region 설정

        /// <summary>
        /// 충돌 해결 전략 설정
        /// </summary>
        public void SetConflictResolutionStrategy(ConflictResolutionStrategy strategy)
        {
            _conflictStrategy = strategy;
            Debug.Log($"[CloudSaveManager] 충돌 해결 전략: {strategy}");
        }

        /// <summary>
        /// 수동 충돌 해결 (사용자 선택)
        /// </summary>
        public void ResolveConflictManually(bool useCloud)
        {
            if (_pendingCloudData == null)
            {
                Debug.LogWarning("[CloudSaveManager] 대기 중인 클라우드 데이터 없음");
                return;
            }

            if (useCloud)
            {
                ApplyCloudData(_pendingCloudData);
            }
            else
            {
                SaveToCloud(SaveManager.Instance?.CurrentData);
            }

            _pendingCloudData = null;
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 클라우드 데이터 삭제
        /// </summary>
        public void DeleteCloudData()
        {
            if (!IsCloudSaveAvailable)
            {
                Debug.LogWarning("[CloudSaveManager] 클라우드 삭제 불가");
                return;
            }

#if UNITY_EDITOR
            PlayerPrefs.DeleteKey($"CloudSave_{CLOUD_SAVE_SLOT}");
            PlayerPrefs.Save();
#endif

            Debug.Log("[CloudSaveManager] 클라우드 데이터 삭제됨");
        }

        /// <summary>
        /// 클라우드 저장 존재 여부
        /// </summary>
        public bool HasCloudSave()
        {
#if UNITY_EDITOR
            return PlayerPrefs.HasKey($"CloudSave_{CLOUD_SAVE_SLOT}");
#else
            // TODO: 실제 클라우드 확인
            return false;
#endif
        }

        #endregion
    }

    /// <summary>
    /// 충돌 해결 전략
    /// </summary>
    public enum ConflictResolutionStrategy
    {
        /// <summary>로컬 데이터 우선</summary>
        PreferLocal,

        /// <summary>클라우드 데이터 우선</summary>
        PreferCloud,

        /// <summary>최신 데이터 우선</summary>
        PreferNewer,

        /// <summary>진행도 높은 데이터 우선</summary>
        PreferHigherProgress,

        /// <summary>데이터 병합</summary>
        Merge,

        /// <summary>사용자에게 질문</summary>
        AskUser
    }
}
