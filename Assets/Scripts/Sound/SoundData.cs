using System;
using UnityEngine;
using HexaMerge.Blocks;

namespace HexaMerge.Sound
{
    /// <summary>
    /// 사운드 데이터 ScriptableObject
    /// 게임에서 사용하는 모든 사운드 클립을 관리합니다.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundData", menuName = "HexaMerge/SoundData")]
    public class SoundData : ScriptableObject
    {
        #region 블록 사운드

        [Header("블록 사운드")]
        [Tooltip("블록 타입별 사운드")]
        public BlockSoundEntry[] blockSounds;

        #endregion

        #region UI 사운드

        [Header("UI 사운드")]
        [Tooltip("UI 사운드")]
        public UISoundEntry[] uiSounds;

        #endregion

        #region 배경음악

        [Header("배경음악")]
        [Tooltip("메인 메뉴 배경음악")]
        public AudioClip mainMenuBGM;

        [Tooltip("게임 플레이 배경음악")]
        public AudioClip gamePlayBGM;

        [Tooltip("게임오버 배경음악")]
        public AudioClip gameOverBGM;

        #endregion

        #region 공용 사운드

        [Header("공용 사운드")]
        [Tooltip("콤보 사운드 (콤보 증가 시)")]
        public AudioClip comboSound;

        [Tooltip("콤보 종료 사운드")]
        public AudioClip comboBreakSound;

        [Tooltip("레벨업 사운드")]
        public AudioClip levelUpSound;

        [Tooltip("게임오버 사운드")]
        public AudioClip gameOverSound;

        #endregion

        #region 조회 메서드

        /// <summary>
        /// 블록 타입에 맞는 드롭 사운드 반환
        /// </summary>
        public AudioClip GetDropSound(BlockType type)
        {
            if (blockSounds == null) return null;

            foreach (var entry in blockSounds)
            {
                if (entry.blockType == type)
                {
                    return entry.dropSound;
                }
            }
            return null;
        }

        /// <summary>
        /// 블록 타입에 맞는 병합 사운드 반환
        /// </summary>
        public AudioClip GetMergeSound(BlockType type)
        {
            if (blockSounds == null) return null;

            foreach (var entry in blockSounds)
            {
                if (entry.blockType == type)
                {
                    return entry.mergeSound;
                }
            }
            return null;
        }

        /// <summary>
        /// UI 사운드 타입에 맞는 클립 반환
        /// </summary>
        public AudioClip GetUISound(UISoundType type)
        {
            if (uiSounds == null) return null;

            foreach (var entry in uiSounds)
            {
                if (entry.soundType == type)
                {
                    return entry.clip;
                }
            }
            return null;
        }

        /// <summary>
        /// 블록 타입에 맞는 전체 사운드 엔트리 반환
        /// </summary>
        public BlockSoundEntry GetBlockSoundEntry(BlockType type)
        {
            if (blockSounds == null) return null;

            foreach (var entry in blockSounds)
            {
                if (entry.blockType == type)
                {
                    return entry;
                }
            }
            return null;
        }

        #endregion

        #region 에디터 헬퍼

#if UNITY_EDITOR
        /// <summary>
        /// 에디터에서 기본 엔트리 생성
        /// </summary>
        [ContextMenu("Initialize Default Entries")]
        private void InitializeDefaultEntries()
        {
            // 블록 사운드 초기화
            blockSounds = new BlockSoundEntry[8];
            var blockTypes = (BlockType[])Enum.GetValues(typeof(BlockType));
            for (int i = 0; i < blockTypes.Length && i < 8; i++)
            {
                blockSounds[i] = new BlockSoundEntry
                {
                    blockType = blockTypes[i],
                    volume = 1f
                };
            }

            // UI 사운드 초기화
            var uiTypes = (UISoundType[])Enum.GetValues(typeof(UISoundType));
            uiSounds = new UISoundEntry[uiTypes.Length];
            for (int i = 0; i < uiTypes.Length; i++)
            {
                uiSounds[i] = new UISoundEntry
                {
                    soundType = uiTypes[i],
                    volume = 1f
                };
            }

            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif

        #endregion
    }

    /// <summary>
    /// 블록 사운드 엔트리
    /// </summary>
    [Serializable]
    public class BlockSoundEntry
    {
        [Tooltip("블록 타입")]
        public BlockType blockType;

        [Tooltip("드롭 사운드")]
        public AudioClip dropSound;

        [Tooltip("병합 사운드")]
        public AudioClip mergeSound;

        [Tooltip("볼륨 배율")]
        [Range(0f, 2f)]
        public float volume = 1f;

        [Tooltip("피치 오프셋")]
        [Range(-1f, 1f)]
        public float pitchOffset = 0f;
    }

    /// <summary>
    /// UI 사운드 엔트리
    /// </summary>
    [Serializable]
    public class UISoundEntry
    {
        [Tooltip("사운드 타입")]
        public UISoundType soundType;

        [Tooltip("사운드 클립")]
        public AudioClip clip;

        [Tooltip("볼륨 배율")]
        [Range(0f, 2f)]
        public float volume = 1f;
    }
}
