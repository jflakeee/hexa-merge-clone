using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace HexaMerge.SaveSystem
{
    /// <summary>
    /// 저장 관리자
    /// 로컬 저장/로드 처리
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        #region 싱글톤

        private static SaveManager _instance;
        public static SaveManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SaveManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("SaveManager");
                        _instance = go.AddComponent<SaveManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        private const string SAVE_FILE_NAME = "hexa_merge_save.dat";
        private const string BACKUP_FILE_NAME = "hexa_merge_save.bak";
        private const string PREFS_KEY = "HexaMerge_SaveData";
        private const string ENCRYPTION_KEY = "HexaMerge2026!@#"; // 16 bytes

        #endregion

        #region 설정

        [Header("저장 설정")]
        [SerializeField] private bool _useEncryption = true;
        [SerializeField] private bool _useFileStorage = true; // false면 PlayerPrefs 사용
        [SerializeField] private float _autoSaveInterval = 60f;
        [SerializeField] private bool _autoSaveEnabled = true;

        #endregion

        #region 이벤트

        /// <summary>저장 완료 이벤트</summary>
        public event Action OnSaveCompleted;

        /// <summary>로드 완료 이벤트</summary>
        public event Action<SaveData> OnLoadCompleted;

        /// <summary>저장/로드 에러 이벤트</summary>
        public event Action<string> OnError;

        /// <summary>자동 저장 이벤트</summary>
        public event Action OnAutoSave;

        #endregion

        #region 속성

        /// <summary>현재 저장 데이터</summary>
        public SaveData CurrentData { get; private set; }

        /// <summary>저장 파일 경로</summary>
        public string SaveFilePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);

        /// <summary>백업 파일 경로</summary>
        public string BackupFilePath => Path.Combine(Application.persistentDataPath, BACKUP_FILE_NAME);

        /// <summary>마지막 저장 시간</summary>
        public DateTime LastSaveTime { get; private set; }

        /// <summary>저장 필요 여부</summary>
        public bool IsDirty { get; private set; }

        #endregion

        #region 내부 변수

        private float _autoSaveTimer;
        private bool _isInitialized;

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

        private void Start()
        {
            Initialize();
        }

        private void Update()
        {
            if (_autoSaveEnabled && IsDirty)
            {
                _autoSaveTimer += Time.deltaTime;
                if (_autoSaveTimer >= _autoSaveInterval)
                {
                    AutoSave();
                    _autoSaveTimer = 0f;
                }
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && IsDirty)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            if (IsDirty)
            {
                Save();
            }
        }

        #endregion

        #region 초기화

        /// <summary>
        /// 저장 시스템 초기화
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;

            // 저장 데이터 로드
            Load();

            _isInitialized = true;
            Debug.Log($"[SaveManager] 초기화 완료 (경로: {SaveFilePath})");
        }

        #endregion

        #region 저장

        /// <summary>
        /// 저장
        /// </summary>
        public bool Save()
        {
            if (CurrentData == null)
            {
                CurrentData = new SaveData();
            }

            CurrentData.UpdateTimestamp();

            try
            {
                // 기존 파일 백업
                BackupSaveFile();

                // 저장
                string json = JsonUtility.ToJson(CurrentData, true);

                if (_useFileStorage)
                {
                    SaveToFile(json);
                }
                else
                {
                    SaveToPrefs(json);
                }

                IsDirty = false;
                LastSaveTime = DateTime.Now;

                Debug.Log($"[SaveManager] 저장 완료 - {LastSaveTime:HH:mm:ss}");
                OnSaveCompleted?.Invoke();

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] 저장 실패: {e.Message}");
                OnError?.Invoke($"저장 실패: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 파일로 저장
        /// </summary>
        private void SaveToFile(string json)
        {
            string data = _useEncryption ? Encrypt(json) : json;
            File.WriteAllText(SaveFilePath, data, Encoding.UTF8);
        }

        /// <summary>
        /// PlayerPrefs로 저장
        /// </summary>
        private void SaveToPrefs(string json)
        {
            string data = _useEncryption ? Encrypt(json) : json;
            PlayerPrefs.SetString(PREFS_KEY, data);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 자동 저장
        /// </summary>
        private void AutoSave()
        {
            Debug.Log("[SaveManager] 자동 저장 시작");
            if (Save())
            {
                OnAutoSave?.Invoke();
            }
        }

        /// <summary>
        /// 백업 파일 생성
        /// </summary>
        private void BackupSaveFile()
        {
            if (_useFileStorage && File.Exists(SaveFilePath))
            {
                try
                {
                    File.Copy(SaveFilePath, BackupFilePath, true);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SaveManager] 백업 실패: {e.Message}");
                }
            }
        }

        #endregion

        #region 로드

        /// <summary>
        /// 로드
        /// </summary>
        public SaveData Load()
        {
            try
            {
                string json = null;

                if (_useFileStorage)
                {
                    json = LoadFromFile();
                }
                else
                {
                    json = LoadFromPrefs();
                }

                if (!string.IsNullOrEmpty(json))
                {
                    CurrentData = JsonUtility.FromJson<SaveData>(json);

                    if (CurrentData != null && CurrentData.IsValid())
                    {
                        Debug.Log($"[SaveManager] 로드 완료 - 버전: {CurrentData.version}");
                        OnLoadCompleted?.Invoke(CurrentData);
                        return CurrentData;
                    }
                }

                // 저장 데이터 없거나 유효하지 않으면 새로 생성
                Debug.Log("[SaveManager] 새 저장 데이터 생성");
                CurrentData = new SaveData();
                return CurrentData;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] 로드 실패: {e.Message}");

                // 백업에서 복원 시도
                if (TryRestoreFromBackup())
                {
                    return CurrentData;
                }

                OnError?.Invoke($"로드 실패: {e.Message}");
                CurrentData = new SaveData();
                return CurrentData;
            }
        }

        /// <summary>
        /// 파일에서 로드
        /// </summary>
        private string LoadFromFile()
        {
            if (!File.Exists(SaveFilePath))
                return null;

            string data = File.ReadAllText(SaveFilePath, Encoding.UTF8);
            return _useEncryption ? Decrypt(data) : data;
        }

        /// <summary>
        /// PlayerPrefs에서 로드
        /// </summary>
        private string LoadFromPrefs()
        {
            string data = PlayerPrefs.GetString(PREFS_KEY, null);
            if (string.IsNullOrEmpty(data))
                return null;

            return _useEncryption ? Decrypt(data) : data;
        }

        /// <summary>
        /// 백업에서 복원
        /// </summary>
        private bool TryRestoreFromBackup()
        {
            if (!_useFileStorage || !File.Exists(BackupFilePath))
                return false;

            try
            {
                Debug.Log("[SaveManager] 백업에서 복원 시도");

                string data = File.ReadAllText(BackupFilePath, Encoding.UTF8);
                string json = _useEncryption ? Decrypt(data) : data;

                CurrentData = JsonUtility.FromJson<SaveData>(json);

                if (CurrentData != null && CurrentData.IsValid())
                {
                    Debug.Log("[SaveManager] 백업 복원 성공");
                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] 백업 복원 실패: {e.Message}");
            }

            return false;
        }

        #endregion

        #region 암호화

        /// <summary>
        /// 암호화
        /// </summary>
        private string Encrypt(string plainText)
        {
            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(ENCRYPTION_KEY);
                    aes.IV = new byte[16]; // 0으로 초기화

                    ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter sw = new StreamWriter(cs))
                            {
                                sw.Write(plainText);
                            }
                        }

                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] 암호화 실패: {e.Message}");
                return plainText; // 암호화 실패 시 원본 반환
            }
        }

        /// <summary>
        /// 복호화
        /// </summary>
        private string Decrypt(string cipherText)
        {
            try
            {
                byte[] buffer = Convert.FromBase64String(cipherText);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(ENCRYPTION_KEY);
                    aes.IV = new byte[16];

                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                    using (MemoryStream ms = new MemoryStream(buffer))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] 복호화 실패 (암호화되지 않은 데이터?): {e.Message}");
                return cipherText; // 복호화 실패 시 원본 반환 (암호화되지 않은 데이터일 수 있음)
            }
        }

        #endregion

        #region 데이터 접근

        /// <summary>
        /// 변경 표시 (저장 필요)
        /// </summary>
        public void MarkDirty()
        {
            IsDirty = true;
        }

        /// <summary>
        /// 설정 업데이트
        /// </summary>
        public void UpdateSettings(float masterVolume, float sfxVolume, float musicVolume,
            bool vibration, int dropSpeed, int mergeSpeed, bool allowDropDuringMerge)
        {
            if (CurrentData == null) return;

            CurrentData.masterVolume = masterVolume;
            CurrentData.sfxVolume = sfxVolume;
            CurrentData.musicVolume = musicVolume;
            CurrentData.vibrationEnabled = vibration;
            CurrentData.dropSpeed = dropSpeed;
            CurrentData.mergeSpeed = mergeSpeed;
            CurrentData.allowDropDuringMerge = allowDropDuringMerge;

            MarkDirty();
        }

        /// <summary>
        /// 점수 업데이트
        /// </summary>
        public void UpdateScore(int highScore, int dailyHighScore, int dailySeed)
        {
            if (CurrentData == null) return;

            if (highScore > CurrentData.highScore)
            {
                CurrentData.highScore = highScore;
            }

            if (dailySeed != CurrentData.dailySeed)
            {
                CurrentData.dailySeed = dailySeed;
                CurrentData.dailyHighScore = 0;
            }

            if (dailyHighScore > CurrentData.dailyHighScore)
            {
                CurrentData.dailyHighScore = dailyHighScore;
            }

            MarkDirty();
        }

        /// <summary>
        /// 진행 상황 업데이트
        /// </summary>
        public void UpdateProgress(int level, int experience, int coins)
        {
            if (CurrentData == null) return;

            CurrentData.level = level;
            CurrentData.experience = experience;
            CurrentData.coins = coins;

            if (level > CurrentData.maxLevelReached)
            {
                CurrentData.maxLevelReached = level;
            }

            MarkDirty();
        }

        /// <summary>
        /// 통계 업데이트
        /// </summary>
        public void UpdateStats(int merges, int combo, int blockType = -1)
        {
            if (CurrentData == null) return;

            CurrentData.totalMerges += merges;

            if (combo > CurrentData.maxCombo)
            {
                CurrentData.maxCombo = combo;
            }

            if (blockType >= 0 && blockType < CurrentData.blockMergeCounts.Length)
            {
                CurrentData.blockMergeCounts[blockType] += merges;
            }

            MarkDirty();
        }

        /// <summary>
        /// 게임 종료 기록
        /// </summary>
        public void RecordGameEnd(float playTime)
        {
            if (CurrentData == null) return;

            CurrentData.totalGames++;
            CurrentData.totalPlayTime += playTime;
            CurrentData.hasActiveGame = false;

            MarkDirty();
            Save(); // 게임 종료 시 즉시 저장
        }

        /// <summary>
        /// 진행 중인 게임 저장
        /// </summary>
        public void SaveActiveGame(int score, int combo, SavedGridState gridState, int seed, int seedIndex)
        {
            if (CurrentData == null) return;

            CurrentData.hasActiveGame = true;
            CurrentData.currentScore = score;
            CurrentData.currentCombo = combo;
            CurrentData.gridState = gridState?.ToJson();
            CurrentData.currentSeed = seed;
            CurrentData.currentSeedIndex = seedIndex;

            MarkDirty();
        }

        /// <summary>
        /// 진행 중인 게임 데이터 가져오기
        /// </summary>
        public (int score, int combo, SavedGridState gridState, int seed, int seedIndex)? GetActiveGame()
        {
            if (CurrentData == null || !CurrentData.hasActiveGame)
                return null;

            var gridState = SavedGridState.FromJson(CurrentData.gridState);

            return (
                CurrentData.currentScore,
                CurrentData.currentCombo,
                gridState,
                CurrentData.currentSeed,
                CurrentData.currentSeedIndex
            );
        }

        /// <summary>
        /// 진행 중인 게임 삭제
        /// </summary>
        public void ClearActiveGame()
        {
            if (CurrentData == null) return;

            CurrentData.hasActiveGame = false;
            CurrentData.currentScore = 0;
            CurrentData.currentCombo = 0;
            CurrentData.gridState = null;
            CurrentData.currentSeed = 0;
            CurrentData.currentSeedIndex = 0;

            MarkDirty();
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 모든 데이터 삭제
        /// </summary>
        public void DeleteAllData()
        {
            // 파일 삭제
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }

            if (File.Exists(BackupFilePath))
            {
                File.Delete(BackupFilePath);
            }

            // PlayerPrefs 삭제
            PlayerPrefs.DeleteKey(PREFS_KEY);
            PlayerPrefs.Save();

            // 새 데이터 생성
            CurrentData = new SaveData();
            IsDirty = false;

            Debug.Log("[SaveManager] 모든 데이터 삭제됨");
        }

        /// <summary>
        /// 저장 파일 존재 여부
        /// </summary>
        public bool HasSaveFile()
        {
            if (_useFileStorage)
            {
                return File.Exists(SaveFilePath);
            }
            else
            {
                return PlayerPrefs.HasKey(PREFS_KEY);
            }
        }

        /// <summary>
        /// 저장 데이터 내보내기 (JSON)
        /// </summary>
        public string ExportData()
        {
            if (CurrentData == null)
                return null;

            return JsonUtility.ToJson(CurrentData, true);
        }

        /// <summary>
        /// 저장 데이터 가져오기 (JSON)
        /// </summary>
        public bool ImportData(string json)
        {
            try
            {
                var data = JsonUtility.FromJson<SaveData>(json);
                if (data != null && data.IsValid())
                {
                    CurrentData = data;
                    Save();
                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] 데이터 가져오기 실패: {e.Message}");
            }

            return false;
        }

        #endregion
    }
}
