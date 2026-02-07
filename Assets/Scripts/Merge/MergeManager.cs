using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Core;
using HexaMerge.Blocks;

namespace HexaMerge.Merge
{
    /// <summary>
    /// 병합 관리자
    /// 블록 병합의 모든 로직을 관리합니다.
    /// </summary>
    public class MergeManager : MonoBehaviour
    {
        #region 싱글톤

        private static MergeManager _instance;
        public static MergeManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<MergeManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>병합 완료 이벤트</summary>
        public event Action<MergeResult> OnMergeComplete;

        /// <summary>체인 병합 완료 이벤트</summary>
        public event Action<int> OnChainComplete; // 총 병합 수

        /// <summary>병합 시작 이벤트</summary>
        public event Action<Block, Block> OnMergeStarted;

        #endregion

        #region 컴포넌트

        private MergeValidator _validator;
        private MergeChain _chain;
        private ComboManager _comboManager;

        #endregion

        #region 상태

        private Dictionary<Vector2Int, Block> _grid;
        private bool _isProcessingChain;
        private int _chainMergeCount;

        /// <summary>체인 처리 중 여부</summary>
        public bool IsProcessingChain => _isProcessingChain;

        /// <summary>현재 체인에서 병합된 수</summary>
        public int ChainMergeCount => _chainMergeCount;

        #endregion

        #region 설정

        [Header("설정")]
        [SerializeField] private float _mergeDelay = 0.1f;
        [SerializeField] private bool _autoValidateAfterMerge = true;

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

            Initialize();
        }

        private void OnEnable()
        {
            GameEvents.OnGameRestarted += OnGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGameRestarted -= OnGameRestarted;
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            _validator = new MergeValidator();
            _chain = new MergeChain();
            _grid = new Dictionary<Vector2Int, Block>();
            _isProcessingChain = false;
            _chainMergeCount = 0;

            // ComboManager 찾기
            _comboManager = ComboManager.Instance;
        }

        /// <summary>
        /// 그리드를 설정합니다.
        /// </summary>
        public void SetGrid(Dictionary<Vector2Int, Block> grid)
        {
            _grid = grid ?? new Dictionary<Vector2Int, Block>();
        }

        /// <summary>
        /// 그리드에 블록을 등록합니다.
        /// </summary>
        public void RegisterBlock(Block block, Vector2Int position)
        {
            if (block == null) return;
            _grid[position] = block;
        }

        /// <summary>
        /// 그리드에서 블록을 제거합니다.
        /// </summary>
        public void UnregisterBlock(Vector2Int position)
        {
            _grid.Remove(position);
        }

        #endregion

        #region 병합 검사

        /// <summary>
        /// 두 블록이 병합 가능한지 확인합니다.
        /// </summary>
        public bool CanMerge(Block source, Block target)
        {
            return _validator.CanMerge(source, target);
        }

        /// <summary>
        /// 두 위치가 인접한지 확인합니다.
        /// </summary>
        public bool IsAdjacent(Vector2Int a, Vector2Int b)
        {
            return _validator.IsAdjacent(a, b);
        }

        /// <summary>
        /// 블록에서 병합 가능한 인접 블록을 모두 찾습니다.
        /// </summary>
        public List<MergeTarget> FindMergeableBlocks(Block block)
        {
            if (block == null) return new List<MergeTarget>();
            return _chain.FindMergeableTargets(block, block.GridPosition, _grid);
        }

        /// <summary>
        /// 그리드 전체에서 병합 가능한 블록 쌍을 찾습니다.
        /// </summary>
        public List<MergePair> FindAllMergeablePairs()
        {
            return _chain.FindAllMergeablePairs(_grid);
        }

        /// <summary>
        /// 미병합 블록이 있는지 확인합니다.
        /// </summary>
        public bool HasUnmergedBlocks()
        {
            return _chain.HasUnmergedBlocks(_grid);
        }

        #endregion

        #region 병합 실행

        /// <summary>
        /// 두 블록을 병합합니다.
        /// </summary>
        /// <param name="source">소스 블록 (남는 블록)</param>
        /// <param name="target">대상 블록 (사라지는 블록)</param>
        /// <returns>병합 결과</returns>
        public MergeResult TryMerge(Block source, Block target)
        {
            if (!CanMerge(source, target))
            {
                return MergeResult.CreateFailure();
            }

            if (!IsAdjacent(source.GridPosition, target.GridPosition))
            {
                return MergeResult.CreateFailure();
            }

            return ExecuteMerge(source, target);
        }

        /// <summary>
        /// 위치 기반으로 병합을 시도합니다.
        /// </summary>
        public MergeResult TryMergeAt(Vector2Int sourcePos, Vector2Int targetPos)
        {
            if (!_grid.TryGetValue(sourcePos, out Block source))
            {
                return MergeResult.CreateFailure();
            }

            if (!_grid.TryGetValue(targetPos, out Block target))
            {
                return MergeResult.CreateFailure();
            }

            return TryMerge(source, target);
        }

        private MergeResult ExecuteMerge(Block source, Block target)
        {
            // 병합 시작 이벤트
            OnMergeStarted?.Invoke(source, target);

            // 아래쪽 병합인지 확인
            bool isBottomMerge = target.GridPosition.y < source.GridPosition.y;

            // 대상 블록 제거 표시
            target.MarkForDestroy();
            UnregisterBlock(target.GridPosition);

            // 소스 블록 레벨업
            source.LevelUp();

            // 콤보 증가
            _comboManager?.AddCombo();
            int currentCombo = _comboManager?.CurrentCombo ?? 0;

            // 결과 생성
            var result = MergeResult.CreateSuccess(
                source,
                1, // 병합된 블록 수
                source.GridPosition,
                currentCombo,
                isBottomMerge
            );

            // 점수 계산
            var settings = GameManager.Instance?.Settings;
            if (settings != null)
            {
                result.ScoreMultiplier = settings.GetMergeMultiplier(1);
                result.Score = settings.baseScore * source.Level * result.ScoreMultiplier;
            }

            // 이벤트 발생
            GameEvents.TriggerBlocksMerged(1, source.Level);
            OnMergeComplete?.Invoke(result);

            // 점수 추가
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(result.Score, 0);
            }

            Debug.Log($"[MergeManager] Merged blocks at {source.GridPosition}, new level: {source.Level}, combo: {currentCombo}");

            return result;
        }

        #endregion

        #region 체인 병합

        /// <summary>
        /// 블록에서 시작하여 연쇄 병합을 처리합니다.
        /// </summary>
        public void ProcessMergeChain(Block startBlock)
        {
            if (startBlock == null) return;
            if (_isProcessingChain) return;

            StartCoroutine(ProcessMergeChainCoroutine(startBlock));
        }

        private IEnumerator ProcessMergeChainCoroutine(Block startBlock)
        {
            _isProcessingChain = true;
            _chainMergeCount = 0;
            _chain.Clear();

            // 시작 블록 추가
            _chain.Enqueue(startBlock, startBlock.GridPosition);

            while (_chain.PendingCount > 0)
            {
                var item = _chain.Dequeue();
                if (item == null || item.Block == null || item.Block.IsMarkedForDestroy)
                {
                    continue;
                }

                // 현재 블록에서 병합 가능한 대상 찾기
                var targets = _chain.FindMergeableTargets(item.Block, item.Position, _grid);

                foreach (var target in targets)
                {
                    if (target.Block.IsMarkedForDestroy) continue;

                    // 병합 실행
                    var result = ExecuteMerge(item.Block, target.Block);

                    if (result.Success)
                    {
                        _chainMergeCount++;

                        // 병합 후 딜레이 (애니메이션 시간)
                        yield return new WaitForSeconds(_mergeDelay);

                        // 결과 블록을 다시 체인에 추가 (더 많은 병합 가능성 확인)
                        _chain.Enqueue(result.ResultBlock, result.Position);
                    }
                }
            }

            // 자동 검증 (미병합 블록 확인)
            if (_autoValidateAfterMerge)
            {
                yield return StartCoroutine(ValidateAndMergeRemainingCoroutine());
            }

            _isProcessingChain = false;

            // 체인 완료 이벤트
            OnChainComplete?.Invoke(_chainMergeCount);

            Debug.Log($"[MergeManager] Chain complete, total merges: {_chainMergeCount}");
        }

        #endregion

        #region 검증 및 재병합

        /// <summary>
        /// 병합 완료 후 미병합 블록을 검증하고 재병합합니다.
        /// </summary>
        public void ValidateAndMergeRemaining()
        {
            StartCoroutine(ValidateAndMergeRemainingCoroutine());
        }

        private IEnumerator ValidateAndMergeRemainingCoroutine()
        {
            int iterations = 0;
            int maxIterations = 100; // 무한 루프 방지

            // 처리된 위치 초기화 (새로운 검증 시작)
            _chain.Clear();

            while (iterations < maxIterations)
            {
                iterations++;

                // 유효하지 않은 블록 정리
                CleanupInvalidBlocks();

                var pairs = FindAllMergeablePairs();
                if (pairs.Count == 0) break;

                // 유효한 쌍 찾기
                MergePair validPair = null;
                foreach (var pair in pairs)
                {
                    if (pair.BlockA != null && pair.BlockB != null &&
                        !pair.BlockA.IsMarkedForDestroy && !pair.BlockB.IsMarkedForDestroy)
                    {
                        validPair = pair;
                        break;
                    }
                }

                if (validPair == null) break;

                // 병합 실행
                var result = ExecuteMerge(validPair.BlockA, validPair.BlockB);

                if (result.Success)
                {
                    _chainMergeCount++;
                    yield return new WaitForSeconds(_mergeDelay);
                }
                else
                {
                    // 병합 실패 시 해당 쌍 건너뛰고 계속 시도
                    continue;
                }
            }

            if (iterations >= maxIterations)
            {
                Debug.LogWarning("[MergeManager] Max iterations reached in ValidateAndMergeRemaining");
            }
        }

        /// <summary>
        /// 유효하지 않은 블록 정리
        /// </summary>
        private void CleanupInvalidBlocks()
        {
            var invalidPositions = new List<Vector2Int>();

            foreach (var kvp in _grid)
            {
                if (kvp.Value == null || kvp.Value.IsMarkedForDestroy)
                {
                    invalidPositions.Add(kvp.Key);
                }
            }

            foreach (var pos in invalidPositions)
            {
                _grid.Remove(pos);
            }
        }

        #endregion

        #region 아래쪽 병합 특수 처리

        /// <summary>
        /// 아래쪽 병합 애니메이션 정보를 반환합니다.
        /// </summary>
        public BottomMergeInfo GetBottomMergeInfo(Block topBlock, Block bottomBlock)
        {
            return new BottomMergeInfo
            {
                TopBlock = topBlock,
                BottomBlock = bottomBlock,
                TopStartPosition = topBlock.transform.position,
                BottomStartPosition = bottomBlock.transform.position,
                TargetPosition = bottomBlock.transform.position,
                MeetingPoint = Vector3.Lerp(topBlock.transform.position, bottomBlock.transform.position, 0.5f)
            };
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameRestarted()
        {
            _grid.Clear();
            _chain.Clear();
            _isProcessingChain = false;
            _chainMergeCount = 0;
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 특정 위치의 블록을 반환합니다.
        /// </summary>
        public Block GetBlockAt(Vector2Int position)
        {
            _grid.TryGetValue(position, out Block block);
            return block;
        }

        /// <summary>
        /// 그리드의 모든 블록을 반환합니다.
        /// </summary>
        public IEnumerable<Block> GetAllBlocks()
        {
            return _grid.Values;
        }

        /// <summary>
        /// 현재 그리드 크기를 반환합니다.
        /// </summary>
        public int GetBlockCount()
        {
            return _grid.Count;
        }

        #endregion
    }

    /// <summary>
    /// 아래쪽 병합 애니메이션 정보
    /// </summary>
    public class BottomMergeInfo
    {
        public Block TopBlock { get; set; }
        public Block BottomBlock { get; set; }
        public Vector3 TopStartPosition { get; set; }
        public Vector3 BottomStartPosition { get; set; }
        public Vector3 TargetPosition { get; set; }
        public Vector3 MeetingPoint { get; set; }
    }
}
