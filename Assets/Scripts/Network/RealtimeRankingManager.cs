using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Network
{
    /// <summary>
    /// 실시간 랭킹 업데이트 매니저
    /// WebSocket을 통한 실시간 랭킹 동기화
    /// </summary>
    public class RealtimeRankingManager : MonoBehaviour
    {
        #region 싱글톤

        private static RealtimeRankingManager _instance;
        public static RealtimeRankingManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<RealtimeRankingManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("RealtimeRankingManager");
                        _instance = go.AddComponent<RealtimeRankingManager>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>실시간 랭킹 업데이트 이벤트</summary>
        public event Action<List<RankingEntry>> OnRankingUpdated;

        /// <summary>내 순위 변경 이벤트</summary>
        public event Action<int, int> OnMyRankChanged; // oldRank, newRank

        /// <summary>연결 상태 변경 이벤트</summary>
        public event Action<RealtimeConnectionState> OnConnectionStateChanged;

        #endregion

        #region 설정

        [Header("WebSocket 설정")]
        [SerializeField] private string _wsEndpoint = "wss://api.hexamerge.com/realtime";
        [SerializeField] private float _reconnectDelay = 5f;
        [SerializeField] private int _maxReconnectAttempts = 5;
        [SerializeField] private float _heartbeatInterval = 30f;

        [Header("폴링 폴백")]
        [SerializeField] private bool _usePollingFallback = true;
        [SerializeField] private float _pollingInterval = 10f;

        #endregion

        #region 상태

        private RealtimeConnectionState _connectionState = RealtimeConnectionState.Disconnected;
        public RealtimeConnectionState ConnectionState => _connectionState;

        private List<RankingEntry> _currentRanking = new List<RankingEntry>();
        public IReadOnlyList<RankingEntry> CurrentRanking => _currentRanking;

        private int _myCurrentRank = -1;
        public int MyCurrentRank => _myCurrentRank;

        private int _reconnectAttempts = 0;
        private Coroutine _heartbeatCoroutine;
        private Coroutine _pollingCoroutine;
        private bool _isSubscribed = false;

        // WebSocket 시뮬레이션 (실제 구현 시 WebSocket 라이브러리 사용)
        private bool _simulatedConnection = false;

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

        private void OnEnable()
        {
            GameEvents.OnGameStarted += OnGameStarted;
            GameEvents.OnGameOver += OnGameOver;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStarted -= OnGameStarted;
            GameEvents.OnGameOver -= OnGameOver;
        }

        private void OnDestroy()
        {
            Disconnect();
        }

        #endregion

        #region 연결 관리

        /// <summary>
        /// 실시간 랭킹 서버에 연결
        /// </summary>
        public void Connect()
        {
            if (_connectionState == RealtimeConnectionState.Connected ||
                _connectionState == RealtimeConnectionState.Connecting)
            {
                return;
            }

            StartCoroutine(ConnectCoroutine());
        }

        /// <summary>
        /// 서버 연결 해제
        /// </summary>
        public void Disconnect()
        {
            StopAllCoroutines();

            _simulatedConnection = false;
            _isSubscribed = false;
            _reconnectAttempts = 0;

            SetConnectionState(RealtimeConnectionState.Disconnected);
            Debug.Log("[RealtimeRanking] Disconnected");
        }

        private IEnumerator ConnectCoroutine()
        {
            SetConnectionState(RealtimeConnectionState.Connecting);
            Debug.Log($"[RealtimeRanking] Connecting to {_wsEndpoint}...");

            // 네트워크 연결 확인
            if (!NetworkManager.Instance.IsConnected)
            {
                Debug.LogWarning("[RealtimeRanking] No network connection");
                HandleConnectionFailed();
                yield break;
            }

            // WebSocket 연결 시뮬레이션 (실제 구현 시 WebSocket 라이브러리 사용)
            yield return new WaitForSeconds(0.5f);

#if UNITY_EDITOR
            // 에디터에서는 항상 성공으로 시뮬레이션
            _simulatedConnection = true;
#else
            // 실제 환경에서는 WebSocket 연결 시도
            // TODO: 실제 WebSocket 연결 구현
            _simulatedConnection = true;
#endif

            if (_simulatedConnection)
            {
                _reconnectAttempts = 0;
                SetConnectionState(RealtimeConnectionState.Connected);
                Debug.Log("[RealtimeRanking] Connected successfully");

                // 하트비트 시작
                _heartbeatCoroutine = StartCoroutine(HeartbeatCoroutine());

                // 초기 랭킹 로드
                yield return StartCoroutine(LoadInitialRanking());
            }
            else
            {
                HandleConnectionFailed();
            }
        }

        private void HandleConnectionFailed()
        {
            _reconnectAttempts++;

            if (_reconnectAttempts < _maxReconnectAttempts)
            {
                SetConnectionState(RealtimeConnectionState.Reconnecting);
                Debug.Log($"[RealtimeRanking] Reconnecting... attempt {_reconnectAttempts}/{_maxReconnectAttempts}");
                StartCoroutine(ReconnectCoroutine());
            }
            else
            {
                SetConnectionState(RealtimeConnectionState.Failed);
                Debug.LogWarning("[RealtimeRanking] Max reconnect attempts reached");

                // 폴링 폴백 활성화
                if (_usePollingFallback)
                {
                    StartPollingFallback();
                }
            }
        }

        private IEnumerator ReconnectCoroutine()
        {
            yield return new WaitForSeconds(_reconnectDelay);
            StartCoroutine(ConnectCoroutine());
        }

        private IEnumerator HeartbeatCoroutine()
        {
            while (_connectionState == RealtimeConnectionState.Connected)
            {
                yield return new WaitForSeconds(_heartbeatInterval);

                // 하트비트 전송 시뮬레이션
                if (_simulatedConnection)
                {
                    Debug.Log("[RealtimeRanking] Heartbeat sent");
                }
                else
                {
                    // 연결 끊김 감지
                    HandleConnectionFailed();
                    yield break;
                }
            }
        }

        #endregion

        #region 랭킹 구독

        /// <summary>
        /// 특정 랭킹 타입 구독
        /// </summary>
        public void Subscribe(RankingType rankingType, string seed = null)
        {
            if (_connectionState != RealtimeConnectionState.Connected)
            {
                Debug.LogWarning("[RealtimeRanking] Not connected, cannot subscribe");
                return;
            }

            _isSubscribed = true;

            // 구독 메시지 전송 시뮬레이션
            var subscribeMessage = new SubscribeMessage
            {
                type = "subscribe",
                rankingType = rankingType.ToString(),
                seed = seed
            };

            Debug.Log($"[RealtimeRanking] Subscribed to {rankingType} ranking");

            // 시뮬레이션된 랭킹 업데이트 시작
            StartCoroutine(SimulateRankingUpdates());
        }

        /// <summary>
        /// 구독 해제
        /// </summary>
        public void Unsubscribe()
        {
            _isSubscribed = false;
            Debug.Log("[RealtimeRanking] Unsubscribed from ranking updates");
        }

        #endregion

        #region 랭킹 데이터

        private IEnumerator LoadInitialRanking()
        {
            Debug.Log("[RealtimeRanking] Loading initial ranking...");

            // RankingManager에서 초기 랭킹 가져오기
            var rankingManager = RankingManager.Instance;
            if (rankingManager != null)
            {
                rankingManager.GetGlobalRanking(100, (entries, error) =>
                {
                    if (error == null && entries != null)
                    {
                        UpdateRanking(entries);
                    }
                });
            }

            yield return null;
        }

        private void UpdateRanking(List<RankingEntry> entries)
        {
            int oldRank = _myCurrentRank;

            _currentRanking = entries ?? new List<RankingEntry>();

            // 내 순위 찾기
            var authManager = AuthManager.Instance;
            if (authManager != null)
            {
                string myId = authManager.CurrentProfile?.userId;
                for (int i = 0; i < _currentRanking.Count; i++)
                {
                    if (_currentRanking[i].userId == myId)
                    {
                        _myCurrentRank = i + 1;
                        break;
                    }
                }
            }

            // 이벤트 발생
            OnRankingUpdated?.Invoke(_currentRanking);

            if (oldRank != _myCurrentRank && oldRank > 0)
            {
                OnMyRankChanged?.Invoke(oldRank, _myCurrentRank);
                Debug.Log($"[RealtimeRanking] My rank changed: {oldRank} -> {_myCurrentRank}");
            }
        }

        /// <summary>
        /// 점수 제출 (실시간 업데이트)
        /// </summary>
        public void SubmitScore(int score)
        {
            if (_connectionState != RealtimeConnectionState.Connected)
            {
                // 연결되지 않은 경우 RankingManager를 통해 제출
                RankingManager.Instance?.SubmitScore(score, null);
                return;
            }

            // 실시간 점수 제출 메시지
            var scoreMessage = new ScoreSubmitMessage
            {
                type = "score",
                score = score,
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };

            Debug.Log($"[RealtimeRanking] Score submitted: {score}");

            // 시뮬레이션: 즉시 랭킹에 반영
            SimulateScoreUpdate(score);
        }

        private void SimulateScoreUpdate(int score)
        {
            var authManager = AuthManager.Instance;
            if (authManager == null) return;

            var profile = authManager.CurrentProfile;
            if (profile == null) return;

            // 새 엔트리 생성 또는 업데이트
            var existingIndex = _currentRanking.FindIndex(e => e.userId == profile.userId);

            var newEntry = new RankingEntry
            {
                userId = profile.userId,
                displayName = profile.displayName,
                score = score,
                rank = 0,
                timestamp = DateTime.UtcNow.ToString("o")
            };

            if (existingIndex >= 0)
            {
                if (score > _currentRanking[existingIndex].score)
                {
                    _currentRanking[existingIndex] = newEntry;
                }
            }
            else
            {
                _currentRanking.Add(newEntry);
            }

            // 점수순 정렬
            _currentRanking.Sort((a, b) => b.score.CompareTo(a.score));

            // 순위 재계산
            for (int i = 0; i < _currentRanking.Count; i++)
            {
                _currentRanking[i].rank = i + 1;
            }

            UpdateRanking(_currentRanking);
        }

        #endregion

        #region 폴링 폴백

        private void StartPollingFallback()
        {
            if (_pollingCoroutine != null)
            {
                StopCoroutine(_pollingCoroutine);
            }

            _pollingCoroutine = StartCoroutine(PollingCoroutine());
            Debug.Log("[RealtimeRanking] Started polling fallback");
        }

        private IEnumerator PollingCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_pollingInterval);

                if (!_isSubscribed) continue;

                // 랭킹 갱신
                var rankingManager = RankingManager.Instance;
                if (rankingManager != null)
                {
                    rankingManager.GetGlobalRanking(100, (entries, error) =>
                    {
                        if (error == null && entries != null)
                        {
                            UpdateRanking(entries);
                        }
                    });
                }
            }
        }

        #endregion

        #region 시뮬레이션

        private IEnumerator SimulateRankingUpdates()
        {
            while (_isSubscribed && _connectionState == RealtimeConnectionState.Connected)
            {
                yield return new WaitForSeconds(UnityEngine.Random.Range(5f, 15f));

                if (!_isSubscribed) yield break;

                // 다른 플레이어의 점수 업데이트 시뮬레이션
                SimulateOtherPlayerScore();
            }
        }

        private void SimulateOtherPlayerScore()
        {
            if (_currentRanking.Count == 0) return;

            // 랜덤 플레이어 점수 변경
            int randomIndex = UnityEngine.Random.Range(0, Mathf.Min(_currentRanking.Count, 20));
            var entry = _currentRanking[randomIndex];

            // 점수 약간 증가
            int scoreIncrease = UnityEngine.Random.Range(10, 100);
            entry.score += scoreIncrease;

            _currentRanking[randomIndex] = entry;

            // 재정렬 및 업데이트
            _currentRanking.Sort((a, b) => b.score.CompareTo(a.score));
            for (int i = 0; i < _currentRanking.Count; i++)
            {
                _currentRanking[i].rank = i + 1;
            }

            OnRankingUpdated?.Invoke(_currentRanking);
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameStarted()
        {
            // 게임 시작 시 실시간 연결
            Connect();
        }

        private void OnGameOver(int finalScore)
        {
            // 게임 오버 시 점수 제출
            SubmitScore(finalScore);
        }

        #endregion

        #region 유틸리티

        private void SetConnectionState(RealtimeConnectionState state)
        {
            if (_connectionState != state)
            {
                _connectionState = state;
                OnConnectionStateChanged?.Invoke(state);
            }
        }

        #endregion
    }

    #region 열거형

    /// <summary>
    /// 실시간 연결 상태
    /// </summary>
    public enum RealtimeConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Reconnecting,
        Failed
    }

    #endregion

    #region 메시지 클래스

    [Serializable]
    public class SubscribeMessage
    {
        public string type;
        public string rankingType;
        public string seed;
    }

    [Serializable]
    public class ScoreSubmitMessage
    {
        public string type;
        public int score;
        public long timestamp;
    }

    [Serializable]
    public class RankingUpdateMessage
    {
        public string type;
        public List<RankingEntry> entries;
    }

    #endregion
}
