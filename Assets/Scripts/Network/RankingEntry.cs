using System;
using UnityEngine;

namespace HexaMerge.Network
{
    /// <summary>
    /// 랭킹 엔트리
    /// </summary>
    [Serializable]
    public class RankingEntry
    {
        #region 속성

        /// <summary>사용자 ID (앱 ID 또는 Google ID)</summary>
        public string userId;

        /// <summary>표시 이름</summary>
        public string displayName;

        /// <summary>점수</summary>
        public int score;

        /// <summary>순위</summary>
        public int rank;

        /// <summary>기록 시간 (Unix milliseconds)</summary>
        public long timestamp;

        /// <summary>일간 시드 (null이면 전체 랭킹)</summary>
        public int dailySeed;

        /// <summary>프로필 이미지 URL</summary>
        public string profileImageUrl;

        /// <summary>레벨</summary>
        public int level;

        #endregion

        #region 계산된 속성

        /// <summary>일간 랭킹 여부</summary>
        public bool IsDailyRanking => dailySeed > 0;

        /// <summary>기록 날짜</summary>
        public DateTime RecordDate => DateTimeOffset.FromUnixTimeMilliseconds(timestamp).LocalDateTime;

        /// <summary>기록 시간 문자열 (상대 시간)</summary>
        public string TimeAgo
        {
            get
            {
                var diff = DateTime.Now - RecordDate;

                if (diff.TotalMinutes < 1)
                    return "방금 전";
                if (diff.TotalMinutes < 60)
                    return $"{(int)diff.TotalMinutes}분 전";
                if (diff.TotalHours < 24)
                    return $"{(int)diff.TotalHours}시간 전";
                if (diff.TotalDays < 7)
                    return $"{(int)diff.TotalDays}일 전";
                if (diff.TotalDays < 30)
                    return $"{(int)(diff.TotalDays / 7)}주 전";

                return RecordDate.ToString("yyyy-MM-dd");
            }
        }

        #endregion

        #region 생성자

        public RankingEntry()
        {
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public RankingEntry(string userId, string displayName, int score, int rank = 0)
            : this()
        {
            this.userId = userId;
            this.displayName = displayName;
            this.score = score;
            this.rank = rank;
        }

        #endregion

        #region 메서드

        /// <summary>
        /// 순위 텍스트 (1st, 2nd, 3rd...)
        /// </summary>
        public string GetRankText()
        {
            if (rank <= 0) return "-";

            switch (rank)
            {
                case 1: return "1st";
                case 2: return "2nd";
                case 3: return "3rd";
                default: return $"{rank}th";
            }
        }

        /// <summary>
        /// 순위 색상
        /// </summary>
        public Color GetRankColor()
        {
            switch (rank)
            {
                case 1: return new Color(1f, 0.84f, 0f);     // Gold
                case 2: return new Color(0.75f, 0.75f, 0.75f); // Silver
                case 3: return new Color(0.8f, 0.5f, 0.2f);   // Bronze
                default: return Color.white;
            }
        }

        /// <summary>
        /// 점수 포맷팅
        /// </summary>
        public string GetFormattedScore()
        {
            return score.ToString("N0");
        }

        #endregion

        #region 직렬화

        /// <summary>
        /// JSON 직렬화
        /// </summary>
        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }

        /// <summary>
        /// JSON 역직렬화
        /// </summary>
        public static RankingEntry FromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                return JsonUtility.FromJson<RankingEntry>(json);
            }
            catch
            {
                return null;
            }
        }

        #endregion
    }

    /// <summary>
    /// 랭킹 응답 데이터
    /// </summary>
    [Serializable]
    public class RankingResponse
    {
        public RankingEntry[] rankings;
        public int totalCount;
        public int myRank;
        public string nextPageToken;

        public static RankingResponse FromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                return JsonUtility.FromJson<RankingResponse>(json);
            }
            catch
            {
                return null;
            }
        }
    }
}
