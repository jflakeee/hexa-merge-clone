using UnityEngine;
using HexaMerge.Blocks;

namespace HexaMerge.Merge
{
    /// <summary>
    /// 병합 결과 데이터
    /// </summary>
    public class MergeResult
    {
        /// <summary>병합 후 결과 블록</summary>
        public Block ResultBlock { get; set; }

        /// <summary>병합된 블록 수</summary>
        public int MergedCount { get; set; }

        /// <summary>점수 배수</summary>
        public int ScoreMultiplier { get; set; }

        /// <summary>현재 콤보 수</summary>
        public int ComboCount { get; set; }

        /// <summary>최종 위치</summary>
        public Vector2Int Position { get; set; }

        /// <summary>결과 블록 레벨</summary>
        public int ResultLevel { get; set; }

        /// <summary>병합 성공 여부</summary>
        public bool Success { get; set; }

        /// <summary>획득 점수</summary>
        public int Score { get; set; }

        /// <summary>병합 방향 (아래쪽 병합인지 여부)</summary>
        public bool IsBottomMerge { get; set; }

        /// <summary>
        /// 기본 생성자
        /// </summary>
        public MergeResult()
        {
            Success = false;
            MergedCount = 0;
            ScoreMultiplier = 1;
            ComboCount = 0;
            ResultLevel = 1;
            Score = 0;
            IsBottomMerge = false;
        }

        /// <summary>
        /// 성공적인 병합 결과 생성
        /// </summary>
        public static MergeResult CreateSuccess(Block resultBlock, int mergedCount, Vector2Int position, int comboCount, bool isBottomMerge = false)
        {
            return new MergeResult
            {
                Success = true,
                ResultBlock = resultBlock,
                MergedCount = mergedCount,
                Position = position,
                ComboCount = comboCount,
                ResultLevel = resultBlock?.Level ?? 1,
                IsBottomMerge = isBottomMerge
            };
        }

        /// <summary>
        /// 실패한 병합 결과 생성
        /// </summary>
        public static MergeResult CreateFailure()
        {
            return new MergeResult { Success = false };
        }
    }

    /// <summary>
    /// 병합 대상 정보
    /// </summary>
    public class MergeTarget
    {
        /// <summary>대상 블록</summary>
        public Block Block { get; set; }

        /// <summary>그리드 위치</summary>
        public Vector2Int Position { get; set; }

        /// <summary>병합 방향</summary>
        public MergeDirection Direction { get; set; }

        /// <summary>소스 블록보다 아래에 있는지 여부</summary>
        public bool IsBelowSource { get; set; }

        public MergeTarget(Block block, Vector2Int position, MergeDirection direction, bool isBelowSource = false)
        {
            Block = block;
            Position = position;
            Direction = direction;
            IsBelowSource = isBelowSource;
        }
    }

    /// <summary>
    /// 병합 방향
    /// </summary>
    public enum MergeDirection
    {
        None = 0,
        Left = 1,
        Right = 2,
        Up = 3,
        Down = 4
    }
}
