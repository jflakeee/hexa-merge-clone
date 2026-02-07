using System;
using UnityEngine;

namespace HexaMerge.Network
{
    /// <summary>
    /// 사용자 프로필
    /// </summary>
    [Serializable]
    public class UserProfile
    {
        #region 속성

        /// <summary>기기별 고유 ID</summary>
        public string appId;

        /// <summary>Google 로그인 ID (선택)</summary>
        public string googleId;

        /// <summary>표시 이름</summary>
        public string displayName;

        /// <summary>프로필 이미지 URL</summary>
        public string profileImageUrl;

        /// <summary>최고 점수</summary>
        public int highScore;

        /// <summary>일간 최고 점수</summary>
        public int dailyHighScore;

        /// <summary>일간 시드</summary>
        public int dailySeed;

        /// <summary>총 게임 횟수</summary>
        public int totalGames;

        /// <summary>생성 시간</summary>
        public long createdAt;

        /// <summary>마지막 플레이 시간</summary>
        public long lastPlayedAt;

        #endregion

        #region 계산된 속성

        /// <summary>Google 로그인 여부</summary>
        public bool IsGoogleSignedIn => !string.IsNullOrEmpty(googleId);

        /// <summary>유효한 프로필 여부</summary>
        public bool IsValid => !string.IsNullOrEmpty(appId);

        /// <summary>생성 날짜</summary>
        public DateTime CreatedDate => DateTimeOffset.FromUnixTimeMilliseconds(createdAt).DateTime;

        /// <summary>마지막 플레이 날짜</summary>
        public DateTime LastPlayedDate => DateTimeOffset.FromUnixTimeMilliseconds(lastPlayedAt).DateTime;

        #endregion

        #region 생성자

        public UserProfile()
        {
            createdAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            lastPlayedAt = createdAt;
        }

        public UserProfile(string appId) : this()
        {
            this.appId = appId;
            this.displayName = GenerateDefaultName(appId);
        }

        #endregion

        #region 메서드

        /// <summary>
        /// 마지막 플레이 시간 업데이트
        /// </summary>
        public void UpdateLastPlayed()
        {
            lastPlayedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        /// <summary>
        /// 최고 점수 업데이트
        /// </summary>
        /// <param name="score">점수</param>
        /// <param name="seed">일간 시드 (null이면 일반)</param>
        /// <returns>최고 점수 갱신 여부</returns>
        public bool UpdateHighScore(int score, int? seed = null)
        {
            bool updated = false;

            // 전체 최고 점수
            if (score > highScore)
            {
                highScore = score;
                updated = true;
            }

            // 일간 최고 점수
            if (seed.HasValue)
            {
                // 시드가 바뀌면 일간 점수 리셋
                if (seed.Value != dailySeed)
                {
                    dailySeed = seed.Value;
                    dailyHighScore = 0;
                }

                if (score > dailyHighScore)
                {
                    dailyHighScore = score;
                    updated = true;
                }
            }

            totalGames++;
            UpdateLastPlayed();

            return updated;
        }

        /// <summary>
        /// 표시 이름 설정
        /// </summary>
        public bool SetDisplayName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // 이름 유효성 검사
            name = name.Trim();
            if (name.Length < 2 || name.Length > 20)
                return false;

            displayName = name;
            return true;
        }

        /// <summary>
        /// Google 연결
        /// </summary>
        public void LinkGoogle(string googleId, string googleDisplayName, string imageUrl = null)
        {
            this.googleId = googleId;

            if (!string.IsNullOrEmpty(googleDisplayName))
            {
                this.displayName = googleDisplayName;
            }

            if (!string.IsNullOrEmpty(imageUrl))
            {
                this.profileImageUrl = imageUrl;
            }
        }

        /// <summary>
        /// Google 연결 해제
        /// </summary>
        public void UnlinkGoogle()
        {
            googleId = null;
            profileImageUrl = null;
            displayName = GenerateDefaultName(appId);
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 기본 이름 생성
        /// </summary>
        public static string GenerateDefaultName(string appId)
        {
            if (string.IsNullOrEmpty(appId) || appId.Length < 4)
            {
                return $"Player_{UnityEngine.Random.Range(1000, 9999)}";
            }

            return $"Player_{appId.Substring(0, 4).ToUpper()}";
        }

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
        public static UserProfile FromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                return JsonUtility.FromJson<UserProfile>(json);
            }
            catch
            {
                return null;
            }
        }

        #endregion
    }
}
