using UnityEngine;

namespace HexaMerge.Core
{
    /// <summary>
    /// 게임 설정 데이터
    /// </summary>
    [CreateAssetMenu(fileName = "GameSettings", menuName = "HexaMerge/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [Header("애니메이션 설정")]
        [Tooltip("드롭 애니메이션 시간 (밀리초)")]
        [Range(0, 1000)]
        public int dropDurationMs = 200;

        [Tooltip("병합 애니메이션 시간 (밀리초)")]
        [Range(0, 1000)]
        public int mergeDurationMs = 150;

        [Header("게임플레이 설정")]
        [Tooltip("병합 중 드롭 허용")]
        public bool allowDropDuringMerge = true;

        [Tooltip("콤보 유지 시간 (초)")]
        [Range(0.5f, 5f)]
        public float comboTimeWindow = 2f;

        [Header("점수 설정")]
        [Tooltip("블록 기본 점수")]
        public int baseScore = 10;

        [Tooltip("1개 병합 배수")]
        public int mergeMultiplier1 = 2;

        [Tooltip("2개 병합 배수")]
        public int mergeMultiplier2 = 4;

        [Tooltip("3개 병합 배수")]
        public int mergeMultiplier3 = 8;

        [Header("사운드 설정")]
        [Tooltip("사운드 활성화")]
        public bool soundEnabled = true;

        [Tooltip("진동 활성화")]
        public bool vibrationEnabled = true;

        [Tooltip("마스터 볼륨")]
        [Range(0f, 1f)]
        public float masterVolume = 1f;

        [Tooltip("효과음 볼륨")]
        [Range(0f, 1f)]
        public float sfxVolume = 1f;

        [Tooltip("배경음악 볼륨")]
        [Range(0f, 1f)]
        public float bgmVolume = 0.7f;

        [Header("콤보 피치 설정")]
        [Tooltip("기본 피치")]
        public float basePitch = 1.0f;

        [Tooltip("콤보당 피치 증가량")]
        public float pitchIncreasePerCombo = 0.1f;

        [Tooltip("최대 피치")]
        public float maxPitch = 2.0f;

        [Header("그리드 설정")]
        [Tooltip("그리드 가로 크기")]
        public int gridWidth = 5;

        [Tooltip("그리드 세로 크기")]
        public int gridHeight = 7;

        /// <summary>
        /// 드롭 애니메이션 시간 (초)
        /// </summary>
        public float DropDuration => dropDurationMs / 1000f;

        /// <summary>
        /// 병합 애니메이션 시간 (초)
        /// </summary>
        public float MergeDuration => mergeDurationMs / 1000f;

        /// <summary>
        /// 병합 개수에 따른 점수 배수를 반환합니다.
        /// </summary>
        public int GetMergeMultiplier(int mergeCount)
        {
            return mergeCount switch
            {
                1 => mergeMultiplier1,
                2 => mergeMultiplier2,
                >= 3 => mergeMultiplier3,
                _ => 1
            };
        }

        /// <summary>
        /// 콤보에 따른 피치를 반환합니다.
        /// </summary>
        public float GetPitch(int combo)
        {
            float pitch = basePitch + (combo * pitchIncreasePerCombo);
            return Mathf.Min(pitch, maxPitch);
        }

        /// <summary>
        /// 설정을 PlayerPrefs에서 로드합니다.
        /// </summary>
        public void LoadFromPlayerPrefs()
        {
            soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
            vibrationEnabled = PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;
            masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 0.7f);
            dropDurationMs = PlayerPrefs.GetInt("DropDurationMs", 200);
            mergeDurationMs = PlayerPrefs.GetInt("MergeDurationMs", 150);
            allowDropDuringMerge = PlayerPrefs.GetInt("AllowDropDuringMerge", 1) == 1;
        }

        /// <summary>
        /// 설정을 PlayerPrefs에 저장합니다.
        /// </summary>
        public void SaveToPlayerPrefs()
        {
            PlayerPrefs.SetInt("SoundEnabled", soundEnabled ? 1 : 0);
            PlayerPrefs.SetInt("VibrationEnabled", vibrationEnabled ? 1 : 0);
            PlayerPrefs.SetFloat("MasterVolume", masterVolume);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
            PlayerPrefs.SetFloat("BGMVolume", bgmVolume);
            PlayerPrefs.SetInt("DropDurationMs", dropDurationMs);
            PlayerPrefs.SetInt("MergeDurationMs", mergeDurationMs);
            PlayerPrefs.SetInt("AllowDropDuringMerge", allowDropDuringMerge ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
