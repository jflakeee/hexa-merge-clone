using System;
using System.Collections.Generic;
using UnityEngine;

namespace HexaMerge.SaveSystem
{
    /// <summary>
    /// 게임 저장 데이터
    /// </summary>
    [Serializable]
    public class SaveData
    {
        #region 버전

        /// <summary>저장 데이터 버전</summary>
        public int version = 1;

        /// <summary>저장 시간 (Unix milliseconds)</summary>
        public long savedAt;

        #endregion

        #region 사용자 정보

        /// <summary>앱 ID</summary>
        public string appId;

        /// <summary>표시 이름</summary>
        public string displayName;

        /// <summary>Google ID (선택)</summary>
        public string googleId;

        #endregion

        #region 점수

        /// <summary>최고 점수</summary>
        public int highScore;

        /// <summary>일간 최고 점수</summary>
        public int dailyHighScore;

        /// <summary>일간 시드</summary>
        public int dailySeed;

        /// <summary>총 게임 횟수</summary>
        public int totalGames;

        /// <summary>총 플레이 시간 (초)</summary>
        public float totalPlayTime;

        #endregion

        #region 진행 상황

        /// <summary>현재 레벨</summary>
        public int level = 1;

        /// <summary>현재 경험치</summary>
        public int experience;

        /// <summary>보유 코인</summary>
        public int coins;

        /// <summary>보유 아이템 목록</summary>
        public List<SavedItem> items = new List<SavedItem>();

        #endregion

        #region 설정

        /// <summary>마스터 볼륨</summary>
        public float masterVolume = 1f;

        /// <summary>효과음 볼륨</summary>
        public float sfxVolume = 1f;

        /// <summary>음악 볼륨</summary>
        public float musicVolume = 1f;

        /// <summary>진동 활성화</summary>
        public bool vibrationEnabled = true;

        /// <summary>드롭 속도 (ms)</summary>
        public int dropSpeed = 200;

        /// <summary>병합 속도 (ms)</summary>
        public int mergeSpeed = 100;

        /// <summary>병합 중 드롭 허용</summary>
        public bool allowDropDuringMerge = true;

        #endregion

        #region 구매

        /// <summary>광고 제거 여부</summary>
        public bool adFree;

        /// <summary>구매한 상품 ID 목록</summary>
        public List<string> purchasedProducts = new List<string>();

        #endregion

        #region 통계

        /// <summary>총 병합 횟수</summary>
        public int totalMerges;

        /// <summary>최대 콤보</summary>
        public int maxCombo;

        /// <summary>최고 레벨 도달</summary>
        public int maxLevelReached = 1;

        /// <summary>블록 타입별 병합 횟수</summary>
        public int[] blockMergeCounts = new int[8];

        #endregion

        #region 게임 진행 중 데이터 (선택적 저장)

        /// <summary>게임 진행 중 여부</summary>
        public bool hasActiveGame;

        /// <summary>진행 중인 게임 점수</summary>
        public int currentScore;

        /// <summary>진행 중인 게임 콤보</summary>
        public int currentCombo;

        /// <summary>진행 중인 게임 그리드 상태</summary>
        public string gridState;

        /// <summary>진행 중인 게임 시드</summary>
        public int currentSeed;

        /// <summary>진행 중인 게임 시드 인덱스</summary>
        public int currentSeedIndex;

        #endregion

        #region 생성자

        public SaveData()
        {
            savedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        #endregion

        #region 메서드

        /// <summary>
        /// 저장 시간 업데이트
        /// </summary>
        public void UpdateTimestamp()
        {
            savedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        /// <summary>
        /// 저장 날짜 가져오기
        /// </summary>
        public DateTime GetSaveDate()
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(savedAt).LocalDateTime;
        }

        /// <summary>
        /// 데이터 유효성 검사
        /// </summary>
        public bool IsValid()
        {
            return version > 0 && savedAt > 0;
        }

        /// <summary>
        /// 기본값으로 초기화
        /// </summary>
        public void Reset()
        {
            version = 1;
            savedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            highScore = 0;
            dailyHighScore = 0;
            dailySeed = 0;
            totalGames = 0;
            totalPlayTime = 0f;

            level = 1;
            experience = 0;
            coins = 0;
            items.Clear();

            masterVolume = 1f;
            sfxVolume = 1f;
            musicVolume = 1f;
            vibrationEnabled = true;
            dropSpeed = 200;
            mergeSpeed = 100;
            allowDropDuringMerge = true;

            adFree = false;
            purchasedProducts.Clear();

            totalMerges = 0;
            maxCombo = 0;
            maxLevelReached = 1;
            blockMergeCounts = new int[8];

            hasActiveGame = false;
            currentScore = 0;
            currentCombo = 0;
            gridState = null;
            currentSeed = 0;
            currentSeedIndex = 0;
        }

        #endregion
    }

    /// <summary>
    /// 저장된 아이템 데이터
    /// </summary>
    [Serializable]
    public class SavedItem
    {
        /// <summary>아이템 ID</summary>
        public string itemId;

        /// <summary>아이템 레벨</summary>
        public int level = 1;

        /// <summary>수량 (소비 아이템인 경우)</summary>
        public int count = 1;

        public SavedItem() { }

        public SavedItem(string itemId, int level = 1, int count = 1)
        {
            this.itemId = itemId;
            this.level = level;
            this.count = count;
        }
    }

    /// <summary>
    /// 저장된 그리드 셀 데이터
    /// </summary>
    [Serializable]
    public class SavedGridCell
    {
        /// <summary>셀 X 좌표</summary>
        public int x;

        /// <summary>셀 Y 좌표</summary>
        public int y;

        /// <summary>블록 타입 (없으면 -1)</summary>
        public int blockType = -1;

        /// <summary>블록 레벨</summary>
        public int blockLevel = 1;

        public SavedGridCell() { }

        public SavedGridCell(int x, int y, int blockType = -1, int blockLevel = 1)
        {
            this.x = x;
            this.y = y;
            this.blockType = blockType;
            this.blockLevel = blockLevel;
        }

        public bool HasBlock => blockType >= 0;
    }

    /// <summary>
    /// 저장된 그리드 상태
    /// </summary>
    [Serializable]
    public class SavedGridState
    {
        /// <summary>그리드 셀 목록</summary>
        public List<SavedGridCell> cells = new List<SavedGridCell>();

        /// <summary>다음 블록 타입</summary>
        public int nextBlockType = -1;

        /// <summary>다음 블록 레벨</summary>
        public int nextBlockLevel = 1;

        /// <summary>
        /// JSON 문자열로 변환
        /// </summary>
        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }

        /// <summary>
        /// JSON 문자열에서 복원
        /// </summary>
        public static SavedGridState FromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                return JsonUtility.FromJson<SavedGridState>(json);
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// 클라우드 저장 메타데이터
    /// </summary>
    [Serializable]
    public class CloudSaveMetadata
    {
        /// <summary>저장 슬롯 ID</summary>
        public string slotId;

        /// <summary>저장 시간</summary>
        public long savedAt;

        /// <summary>기기 이름</summary>
        public string deviceName;

        /// <summary>게임 버전</summary>
        public string gameVersion;

        /// <summary>데이터 크기 (바이트)</summary>
        public int dataSize;

        /// <summary>체크섬</summary>
        public string checksum;
    }
}
