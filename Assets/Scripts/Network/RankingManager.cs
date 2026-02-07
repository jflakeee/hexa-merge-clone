using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace HexaMerge.Network
{
    /// <summary>
    /// 랭킹 관리자
    /// 랭킹 조회 및 점수 제출 처리
    /// </summary>
    public class RankingManager : MonoBehaviour
    {
        #region 싱글톤

        private static RankingManager _instance;
        public static RankingManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<RankingManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("RankingManager");
                        _instance = go.AddComponent<RankingManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        private const int DEFAULT_PAGE_SIZE = 20;
        private const float CACHE_DURATION = 60f; // 60초 캐시

        #endregion

        #region 이벤트

        /// <summary>랭킹 로드 완료 이벤트</summary>
        public event Action<RankingEntry[], bool> OnRankingsLoaded; // (rankings, isDaily)

        /// <summary>점수 제출 완료 이벤트</summary>
        public event Action<int, bool> OnScoreSubmitted; // (newRank, isNewHighScore)

        /// <summary>내 순위 업데이트 이벤트</summary>
        public event Action<int, bool> OnMyRankUpdated; // (rank, isDaily)

        /// <summary>에러 이벤트</summary>
        public event Action<NetworkError, string> OnRankingError;

        #endregion

        #region 캐시

        private class RankingCache
        {
            public RankingEntry[] rankings;
            public float timestamp;
            public int dailySeed;
        }

        private RankingCache _globalRankingCache;
        private RankingCache _dailyRankingCache;

        #endregion

        #region 속성

        /// <summary>전체 랭킹</summary>
        public RankingEntry[] GlobalRankings => _globalRankingCache?.rankings;

        /// <summary>일간 랭킹</summary>
        public RankingEntry[] DailyRankings => _dailyRankingCache?.rankings;

        /// <summary>내 전체 순위</summary>
        public int MyGlobalRank { get; private set; }

        /// <summary>내 일간 순위</summary>
        public int MyDailyRank { get; private set; }

        /// <summary>로딩 중 여부</summary>
        public bool IsLoading { get; private set; }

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

        #region 랭킹 조회

        /// <summary>
        /// 전체 랭킹 조회
        /// </summary>
        public void LoadGlobalRankings(int pageSize = DEFAULT_PAGE_SIZE, bool forceRefresh = false)
        {
            // 캐시 확인
            if (!forceRefresh && IsCacheValid(_globalRankingCache))
            {
                OnRankingsLoaded?.Invoke(_globalRankingCache.rankings, false);
                return;
            }

            StartCoroutine(LoadRankingsCoroutine(false, 0, pageSize));
        }

        /// <summary>
        /// 일간 랭킹 조회
        /// </summary>
        public void LoadDailyRankings(int dailySeed, int pageSize = DEFAULT_PAGE_SIZE, bool forceRefresh = false)
        {
            // 캐시 확인 (시드가 다르면 무효화)
            if (!forceRefresh && IsCacheValid(_dailyRankingCache) && _dailyRankingCache.dailySeed == dailySeed)
            {
                OnRankingsLoaded?.Invoke(_dailyRankingCache.rankings, true);
                return;
            }

            StartCoroutine(LoadRankingsCoroutine(true, dailySeed, pageSize));
        }

        /// <summary>
        /// 랭킹 로드 코루틴
        /// </summary>
        private IEnumerator LoadRankingsCoroutine(bool isDaily, int dailySeed, int pageSize)
        {
            if (IsLoading) yield break;
            IsLoading = true;

            // TODO: 실제 서버 API 호출
            // 현재는 로컬 테스트 데이터 생성

            yield return new WaitForSeconds(0.5f); // 네트워크 지연 시뮬레이션

            // 테스트 데이터 생성
            RankingEntry[] testRankings = GenerateTestRankings(pageSize, isDaily, dailySeed);

            if (isDaily)
            {
                _dailyRankingCache = new RankingCache
                {
                    rankings = testRankings,
                    timestamp = Time.time,
                    dailySeed = dailySeed
                };
            }
            else
            {
                _globalRankingCache = new RankingCache
                {
                    rankings = testRankings,
                    timestamp = Time.time,
                    dailySeed = 0
                };
            }

            // 내 순위 찾기
            FindMyRank(testRankings, isDaily);

            IsLoading = false;
            OnRankingsLoaded?.Invoke(testRankings, isDaily);

            Debug.Log($"[RankingManager] 랭킹 로드 완료 - {(isDaily ? "일간" : "전체")} {testRankings.Length}개");
        }

        /// <summary>
        /// 캐시 유효성 검사
        /// </summary>
        private bool IsCacheValid(RankingCache cache)
        {
            if (cache == null || cache.rankings == null)
                return false;

            return (Time.time - cache.timestamp) < CACHE_DURATION;
        }

        #endregion

        #region 점수 제출

        /// <summary>
        /// 점수 제출
        /// </summary>
        public void SubmitScore(int score, int dailySeed = 0)
        {
            StartCoroutine(SubmitScoreCoroutine(score, dailySeed));
        }

        /// <summary>
        /// 점수 제출 코루틴
        /// </summary>
        private IEnumerator SubmitScoreCoroutine(int score, int dailySeed)
        {
            if (IsLoading) yield break;
            IsLoading = true;

            // 인증 확인
            if (!AuthManager.Instance.IsAuthenticated)
            {
                OnRankingError?.Invoke(NetworkError.AuthenticationFailed, "인증되지 않은 사용자입니다.");
                IsLoading = false;
                yield break;
            }

            // TODO: 실제 서버 API 호출
            yield return new WaitForSeconds(0.3f); // 네트워크 지연 시뮬레이션

            // 로컬 점수 업데이트
            bool isNewHighScore = AuthManager.Instance.UpdateScore(score, dailySeed > 0 ? dailySeed : (int?)null);

            // 테스트용 순위 계산
            int newRank = CalculateTestRank(score, dailySeed > 0);

            // 캐시 무효화
            if (dailySeed > 0)
            {
                _dailyRankingCache = null;
                MyDailyRank = newRank;
                OnMyRankUpdated?.Invoke(newRank, true);
            }
            else
            {
                _globalRankingCache = null;
                MyGlobalRank = newRank;
                OnMyRankUpdated?.Invoke(newRank, false);
            }

            IsLoading = false;
            OnScoreSubmitted?.Invoke(newRank, isNewHighScore);

            Debug.Log($"[RankingManager] 점수 제출 완료 - Score: {score}, Rank: {newRank}, NewHighScore: {isNewHighScore}");
        }

        #endregion

        #region 내 순위 조회

        /// <summary>
        /// 내 순위 조회
        /// </summary>
        public void LoadMyRank(bool isDaily = false, int dailySeed = 0)
        {
            StartCoroutine(LoadMyRankCoroutine(isDaily, dailySeed));
        }

        /// <summary>
        /// 내 순위 조회 코루틴
        /// </summary>
        private IEnumerator LoadMyRankCoroutine(bool isDaily, int dailySeed)
        {
            yield return new WaitForSeconds(0.2f);

            // TODO: 실제 서버 API 호출
            int myScore = isDaily
                ? AuthManager.Instance.CurrentProfile?.dailyHighScore ?? 0
                : AuthManager.Instance.CurrentProfile?.highScore ?? 0;

            int rank = CalculateTestRank(myScore, isDaily);

            if (isDaily)
            {
                MyDailyRank = rank;
            }
            else
            {
                MyGlobalRank = rank;
            }

            OnMyRankUpdated?.Invoke(rank, isDaily);
        }

        /// <summary>
        /// 랭킹 목록에서 내 순위 찾기
        /// </summary>
        private void FindMyRank(RankingEntry[] rankings, bool isDaily)
        {
            string userId = AuthManager.Instance.GetUserId();

            foreach (var entry in rankings)
            {
                if (entry.userId == userId)
                {
                    if (isDaily)
                    {
                        MyDailyRank = entry.rank;
                    }
                    else
                    {
                        MyGlobalRank = entry.rank;
                    }
                    return;
                }
            }
        }

        #endregion

        #region 테스트 데이터

        /// <summary>
        /// 테스트 랭킹 데이터 생성
        /// </summary>
        private RankingEntry[] GenerateTestRankings(int count, bool isDaily, int dailySeed)
        {
            var rankings = new List<RankingEntry>();
            var random = isDaily ? new System.Random(dailySeed) : new System.Random();

            // 테스트 이름 목록
            string[] testNames = {
                "GameMaster", "BlockKing", "MergeQueen", "HexaLord", "PuzzlePro",
                "SpeedRunner", "ComboKing", "StarPlayer", "TopMerger", "Champion",
                "Beginner", "Novice", "Expert", "Legend", "Veteran",
                "Player123", "GamerX", "PuzzleFan", "BlockLover", "HexaFan"
            };

            int baseScore = isDaily ? 50000 : 100000;

            for (int i = 0; i < count; i++)
            {
                int rank = i + 1;
                int score = baseScore - (i * (baseScore / count)) + random.Next(-1000, 1000);
                score = Mathf.Max(100, score);

                var entry = new RankingEntry(
                    $"user_{random.Next(10000, 99999)}",
                    testNames[random.Next(testNames.Length)] + random.Next(10, 99),
                    score,
                    rank
                )
                {
                    dailySeed = isDaily ? dailySeed : 0,
                    level = random.Next(1, 50)
                };

                rankings.Add(entry);
            }

            // 현재 사용자 추가 (중간 순위에)
            if (AuthManager.Instance.CurrentProfile != null)
            {
                int myScore = isDaily
                    ? AuthManager.Instance.CurrentProfile.dailyHighScore
                    : AuthManager.Instance.CurrentProfile.highScore;

                if (myScore > 0)
                {
                    // 적절한 순위 위치 찾기
                    int myRank = 1;
                    for (int i = 0; i < rankings.Count; i++)
                    {
                        if (myScore >= rankings[i].score)
                        {
                            myRank = i + 1;
                            break;
                        }
                        myRank = i + 2;
                    }

                    var myEntry = AuthManager.Instance.GetCurrentUserRankingEntry(myScore, myRank, isDaily ? dailySeed : 0);
                    if (myEntry != null)
                    {
                        // 기존 순위 조정
                        for (int i = myRank - 1; i < rankings.Count; i++)
                        {
                            rankings[i].rank++;
                        }

                        rankings.Insert(myRank - 1, myEntry);

                        // 최대 개수 유지
                        if (rankings.Count > count)
                        {
                            rankings.RemoveAt(rankings.Count - 1);
                        }
                    }
                }
            }

            return rankings.ToArray();
        }

        /// <summary>
        /// 테스트용 순위 계산
        /// </summary>
        private int CalculateTestRank(int score, bool isDaily)
        {
            // 점수 기반 대략적인 순위 계산
            if (score <= 0) return 9999;
            if (score >= 100000) return 1;
            if (score >= 80000) return UnityEngine.Random.Range(2, 10);
            if (score >= 50000) return UnityEngine.Random.Range(10, 50);
            if (score >= 30000) return UnityEngine.Random.Range(50, 200);
            if (score >= 10000) return UnityEngine.Random.Range(200, 500);
            return UnityEngine.Random.Range(500, 2000);
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 캐시 삭제
        /// </summary>
        public void ClearCache()
        {
            _globalRankingCache = null;
            _dailyRankingCache = null;
            Debug.Log("[RankingManager] 캐시 삭제됨");
        }

        /// <summary>
        /// 특정 사용자 랭킹 조회
        /// </summary>
        public RankingEntry GetUserRanking(string userId, bool isDaily = false)
        {
            var rankings = isDaily ? DailyRankings : GlobalRankings;
            if (rankings == null) return null;

            foreach (var entry in rankings)
            {
                if (entry.userId == userId)
                    return entry;
            }

            return null;
        }

        /// <summary>
        /// 주변 순위 조회 (내 순위 기준 위아래)
        /// </summary>
        public RankingEntry[] GetNearbyRankings(int range = 5, bool isDaily = false)
        {
            var rankings = isDaily ? DailyRankings : GlobalRankings;
            if (rankings == null) return new RankingEntry[0];

            int myRank = isDaily ? MyDailyRank : MyGlobalRank;
            if (myRank <= 0) return new RankingEntry[0];

            var result = new List<RankingEntry>();
            int startRank = Mathf.Max(1, myRank - range);
            int endRank = myRank + range;

            foreach (var entry in rankings)
            {
                if (entry.rank >= startRank && entry.rank <= endRank)
                {
                    result.Add(entry);
                }
            }

            return result.ToArray();
        }

        #endregion
    }
}
