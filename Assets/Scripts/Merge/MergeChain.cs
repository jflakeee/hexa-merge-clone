using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Blocks;

namespace HexaMerge.Merge
{
    /// <summary>
    /// 연쇄 병합 처리기
    /// 병합 체인을 감지하고 처리합니다.
    /// </summary>
    public class MergeChain
    {
        private readonly MergeValidator _validator;
        private readonly Queue<MergePendingItem> _pendingMerges;
        private readonly HashSet<Vector2Int> _processedPositions;

        /// <summary>처리 대기 중인 병합 수</summary>
        public int PendingCount => _pendingMerges.Count;

        /// <summary>체인 진행 중 여부</summary>
        public bool IsProcessing => _pendingMerges.Count > 0;

        public MergeChain()
        {
            _validator = new MergeValidator();
            _pendingMerges = new Queue<MergePendingItem>();
            _processedPositions = new HashSet<Vector2Int>();
        }

        /// <summary>
        /// 체인을 초기화합니다.
        /// </summary>
        public void Clear()
        {
            _pendingMerges.Clear();
            _processedPositions.Clear();
        }

        /// <summary>
        /// 병합 대기열에 추가합니다.
        /// </summary>
        public void Enqueue(Block block, Vector2Int position)
        {
            if (block == null) return;
            if (_processedPositions.Contains(position)) return;

            _pendingMerges.Enqueue(new MergePendingItem(block, position));
        }

        /// <summary>
        /// 다음 대기 중인 병합을 가져옵니다.
        /// </summary>
        public MergePendingItem Dequeue()
        {
            if (_pendingMerges.Count == 0) return null;

            var item = _pendingMerges.Dequeue();
            _processedPositions.Add(item.Position);
            return item;
        }

        /// <summary>
        /// 위치가 이미 처리되었는지 확인합니다.
        /// </summary>
        public bool IsProcessed(Vector2Int position)
        {
            return _processedPositions.Contains(position);
        }

        /// <summary>
        /// 블록에서 병합 가능한 인접 블록을 모두 찾습니다.
        /// </summary>
        /// <param name="sourceBlock">소스 블록</param>
        /// <param name="sourcePos">소스 위치</param>
        /// <param name="grid">그리드 (위치 → 블록 매핑)</param>
        /// <returns>병합 가능한 대상 목록</returns>
        public List<MergeTarget> FindMergeableTargets(Block sourceBlock, Vector2Int sourcePos, Dictionary<Vector2Int, Block> grid, int mergeRange = 1)
        {
            var targets = new List<MergeTarget>();

            if (sourceBlock == null) return targets;

            // 범위 내 방향 검사
            foreach (var offset in MergeValidator.GetOffsetsInRange(mergeRange))
            {
                Vector2Int targetPos = sourcePos + offset;

                if (grid.TryGetValue(targetPos, out Block targetBlock))
                {
                    if (_validator.CanMerge(sourceBlock, targetBlock))
                    {
                        var direction = _validator.GetMergeDirection(sourcePos, targetPos);
                        bool isBelowSource = _validator.IsBelowSource(sourcePos, targetPos);

                        targets.Add(new MergeTarget(targetBlock, targetPos, direction, isBelowSource));
                    }
                }
            }

            return targets;
        }

        /// <summary>
        /// 그리드 전체에서 병합 가능한 블록 쌍을 모두 찾습니다.
        /// </summary>
        public List<MergePair> FindAllMergeablePairs(Dictionary<Vector2Int, Block> grid, int mergeRange = 1)
        {
            var pairs = new List<MergePair>();
            var checkedPairs = new HashSet<string>();

            foreach (var kvp in grid)
            {
                Vector2Int pos = kvp.Key;
                Block block = kvp.Value;

                if (block == null || block.IsMarkedForDestroy) continue;

                var targets = FindMergeableTargets(block, pos, grid, mergeRange);

                foreach (var target in targets)
                {
                    // 중복 쌍 방지 (A-B와 B-A는 같은 쌍)
                    string pairKey = GetPairKey(pos, target.Position);
                    if (checkedPairs.Contains(pairKey)) continue;

                    checkedPairs.Add(pairKey);
                    pairs.Add(new MergePair(block, target.Block, pos, target.Position, target.Direction));
                }
            }

            return pairs;
        }

        /// <summary>
        /// 그리드에 미병합 블록이 있는지 확인합니다.
        /// </summary>
        public bool HasUnmergedBlocks(Dictionary<Vector2Int, Block> grid)
        {
            return FindAllMergeablePairs(grid).Count > 0;
        }

        /// <summary>
        /// 연쇄 병합을 시뮬레이션하여 총 병합 수를 계산합니다.
        /// </summary>
        public int SimulateChainLength(Block startBlock, Vector2Int startPos, Dictionary<Vector2Int, Block> grid)
        {
            // 간단한 시뮬레이션 - 실제로는 더 복잡한 로직 필요
            var targets = FindMergeableTargets(startBlock, startPos, grid);
            return targets.Count;
        }

        private string GetPairKey(Vector2Int a, Vector2Int b)
        {
            // 정렬하여 일관된 키 생성
            if (a.x < b.x || (a.x == b.x && a.y < b.y))
            {
                return $"{a.x},{a.y}-{b.x},{b.y}";
            }
            return $"{b.x},{b.y}-{a.x},{a.y}";
        }
    }

    /// <summary>
    /// 병합 대기 항목
    /// </summary>
    public class MergePendingItem
    {
        public Block Block { get; }
        public Vector2Int Position { get; }

        public MergePendingItem(Block block, Vector2Int position)
        {
            Block = block;
            Position = position;
        }
    }

    /// <summary>
    /// 병합 가능한 블록 쌍
    /// </summary>
    public class MergePair
    {
        public Block BlockA { get; }
        public Block BlockB { get; }
        public Vector2Int PositionA { get; }
        public Vector2Int PositionB { get; }
        public MergeDirection Direction { get; }

        public MergePair(Block a, Block b, Vector2Int posA, Vector2Int posB, MergeDirection direction)
        {
            BlockA = a;
            BlockB = b;
            PositionA = posA;
            PositionB = posB;
            Direction = direction;
        }

        /// <summary>
        /// B가 A보다 아래에 있는지 확인
        /// </summary>
        public bool IsBBelow => PositionB.y < PositionA.y;
    }
}
