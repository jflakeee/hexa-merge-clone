using UnityEngine;
using HexaMerge.Blocks;

namespace HexaMerge.Merge
{
    /// <summary>
    /// 병합 유효성 검사기
    /// 병합 가능 여부를 판정합니다.
    /// </summary>
    public class MergeValidator
    {
        /// <summary>
        /// 두 블록이 병합 가능한지 확인합니다.
        /// </summary>
        /// <param name="a">첫 번째 블록</param>
        /// <param name="b">두 번째 블록</param>
        /// <returns>병합 가능 여부</returns>
        public bool CanMerge(Block a, Block b)
        {
            if (a == null || b == null) return false;
            if (a == b) return false;
            if (a.IsMarkedForDestroy || b.IsMarkedForDestroy) return false;
            if (a.IsAnimating || b.IsAnimating) return false;

            // 동일 타입, 동일 레벨만 병합 가능
            return IsSameType(a, b) && IsSameLevel(a, b);
        }

        /// <summary>
        /// 두 블록이 같은 타입인지 확인합니다.
        /// </summary>
        public bool IsSameType(Block a, Block b)
        {
            if (a == null || b == null) return false;
            return a.Type == b.Type;
        }

        /// <summary>
        /// 두 블록이 같은 레벨인지 확인합니다.
        /// </summary>
        public bool IsSameLevel(Block a, Block b)
        {
            if (a == null || b == null) return false;
            return a.Level == b.Level;
        }

        /// <summary>
        /// 두 위치가 인접한지 확인합니다. (대각선 제외)
        /// </summary>
        /// <param name="a">첫 번째 위치</param>
        /// <param name="b">두 번째 위치</param>
        /// <returns>인접 여부</returns>
        public bool IsAdjacent(Vector2Int a, Vector2Int b)
        {
            int dx = Mathf.Abs(a.x - b.x);
            int dy = Mathf.Abs(a.y - b.y);

            // 좌우 인접 (dx=1, dy=0) 또는 상하 인접 (dx=0, dy=1)
            // 대각선 (dx=1, dy=1)은 제외
            return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
        }

        /// <summary>
        /// 병합 방향을 반환합니다.
        /// </summary>
        /// <param name="from">시작 위치</param>
        /// <param name="to">대상 위치</param>
        /// <returns>병합 방향</returns>
        public MergeDirection GetMergeDirection(Vector2Int from, Vector2Int to)
        {
            int dx = to.x - from.x;
            int dy = to.y - from.y;

            if (dx == -1 && dy == 0) return MergeDirection.Left;
            if (dx == 1 && dy == 0) return MergeDirection.Right;
            if (dx == 0 && dy == 1) return MergeDirection.Up;
            if (dx == 0 && dy == -1) return MergeDirection.Down;

            return MergeDirection.None;
        }

        /// <summary>
        /// 대상이 소스보다 아래에 있는지 확인합니다.
        /// </summary>
        public bool IsBelowSource(Vector2Int source, Vector2Int target)
        {
            return target.y < source.y;
        }

        /// <summary>
        /// 두 블록과 위치가 병합 가능한지 전체 검사합니다.
        /// </summary>
        public bool CanMergeAt(Block source, Block target, Vector2Int sourcePos, Vector2Int targetPos)
        {
            if (!CanMerge(source, target)) return false;
            if (!IsAdjacent(sourcePos, targetPos)) return false;
            return true;
        }

        /// <summary>
        /// 인접 방향 오프셋을 반환합니다.
        /// </summary>
        public static Vector2Int[] GetAdjacentOffsets()
        {
            return new Vector2Int[]
            {
                new Vector2Int(-1, 0),  // 왼쪽
                new Vector2Int(1, 0),   // 오른쪽
                new Vector2Int(0, 1),   // 위
                new Vector2Int(0, -1)   // 아래
            };
        }

        /// <summary>
        /// 특정 방향의 오프셋을 반환합니다.
        /// </summary>
        public static Vector2Int GetDirectionOffset(MergeDirection direction)
        {
            return direction switch
            {
                MergeDirection.Left => new Vector2Int(-1, 0),
                MergeDirection.Right => new Vector2Int(1, 0),
                MergeDirection.Up => new Vector2Int(0, 1),
                MergeDirection.Down => new Vector2Int(0, -1),
                _ => Vector2Int.zero
            };
        }
    }
}
