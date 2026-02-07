using UnityEngine;

namespace HexaMerge.Blocks
{
    /// <summary>
    /// 블록 데이터 ScriptableObject
    /// 각 블록 타입별 비주얼 및 사운드 데이터
    /// </summary>
    [CreateAssetMenu(fileName = "BlockData", menuName = "HexaMerge/BlockData")]
    public class BlockData : ScriptableObject
    {
        [Header("기본 정보")]
        public BlockType blockType;
        public string displayName;

        [Header("비주얼")]
        public Sprite sprite;
        public Color primaryColor = Color.white;
        public Color secondaryColor = Color.gray;
        public Material material;

        [Header("레벨별 스프라이트 (선택)")]
        public Sprite[] levelSprites;

        [Header("사운드")]
        public AudioClip dropSound;
        public AudioClip mergeSound;

        [Header("이펙트")]
        public GameObject dropEffectPrefab;
        public GameObject mergeEffectPrefab;

        /// <summary>
        /// 레벨에 해당하는 스프라이트를 반환합니다.
        /// </summary>
        public Sprite GetSpriteForLevel(int level)
        {
            if (levelSprites != null && levelSprites.Length > 0)
            {
                int index = Mathf.Clamp(level - 1, 0, levelSprites.Length - 1);
                return levelSprites[index];
            }
            return sprite;
        }
    }
}
