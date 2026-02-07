using System;
using UnityEngine;

namespace HexaMerge.Blocks
{
    /// <summary>
    /// 블록 비주얼 데이터 ScriptableObject
    /// 각 블록 타입의 스프라이트, 색상, 머티리얼 정의
    /// </summary>
    [CreateAssetMenu(fileName = "BlockVisualData", menuName = "HexaMerge/Block Visual Data")]
    public class BlockVisualData : ScriptableObject
    {
        [Header("블록 비주얼")]
        public BlockVisual[] blockVisuals;

        /// <summary>
        /// 블록 타입별 비주얼 가져오기
        /// </summary>
        public BlockVisual GetVisual(BlockType type)
        {
            if (blockVisuals == null) return null;

            foreach (var visual in blockVisuals)
            {
                if (visual.type == type)
                    return visual;
            }

            return null;
        }

        /// <summary>
        /// 블록 타입별 색상 가져오기
        /// </summary>
        public Color GetColor(BlockType type)
        {
            var visual = GetVisual(type);
            return visual?.baseColor ?? GetDefaultColor(type);
        }

        /// <summary>
        /// 블록 타입별 스프라이트 가져오기
        /// </summary>
        public Sprite GetSprite(BlockType type, int level = 1)
        {
            var visual = GetVisual(type);
            if (visual == null) return null;

            // 레벨별 스프라이트가 있으면 사용
            if (visual.levelSprites != null && level > 0 && level <= visual.levelSprites.Length)
            {
                return visual.levelSprites[level - 1];
            }

            return visual.baseSprite;
        }

        /// <summary>
        /// 블록 타입별 머티리얼 가져오기
        /// </summary>
        public Material GetMaterial(BlockType type)
        {
            var visual = GetVisual(type);
            return visual?.material;
        }

        /// <summary>
        /// 기본 색상 (비주얼 데이터 없을 때)
        /// </summary>
        public static Color GetDefaultColor(BlockType type)
        {
            switch (type)
            {
                case BlockType.Metal: return new Color(0.7f, 0.7f, 0.8f);
                case BlockType.Gem: return new Color(0.9f, 0.3f, 0.9f);
                case BlockType.Glass: return new Color(0.8f, 0.95f, 1f);
                case BlockType.Gravel: return new Color(0.5f, 0.5f, 0.5f);
                case BlockType.Wood: return new Color(0.6f, 0.4f, 0.2f);
                case BlockType.Earth: return new Color(0.4f, 0.3f, 0.2f);
                case BlockType.Water: return new Color(0.3f, 0.6f, 1f);
                case BlockType.Fire: return new Color(1f, 0.5f, 0.1f);
                default: return Color.white;
            }
        }

#if UNITY_EDITOR
        /// <summary>
        /// 기본 비주얼 데이터 생성 (에디터용)
        /// </summary>
        [ContextMenu("Generate Default Visuals")]
        public void GenerateDefaultVisuals()
        {
            blockVisuals = new BlockVisual[8];

            var types = (BlockType[])Enum.GetValues(typeof(BlockType));
            for (int i = 0; i < types.Length && i < 8; i++)
            {
                blockVisuals[i] = new BlockVisual
                {
                    type = types[i],
                    displayName = GetDisplayName(types[i]),
                    baseColor = GetDefaultColor(types[i]),
                    emissionColor = GetDefaultColor(types[i]) * 0.5f,
                    hasGlow = types[i] == BlockType.Gem || types[i] == BlockType.Fire,
                    hasReflection = types[i] == BlockType.Metal || types[i] == BlockType.Glass,
                    particleColor = GetDefaultColor(types[i])
                };
            }

            Debug.Log("[BlockVisualData] 기본 비주얼 데이터 생성 완료");
        }

        private string GetDisplayName(BlockType type)
        {
            switch (type)
            {
                case BlockType.Metal: return "금속";
                case BlockType.Gem: return "보석";
                case BlockType.Glass: return "유리";
                case BlockType.Gravel: return "자갈";
                case BlockType.Wood: return "나무";
                case BlockType.Earth: return "흙";
                case BlockType.Water: return "물";
                case BlockType.Fire: return "불";
                default: return type.ToString();
            }
        }
#endif
    }

    /// <summary>
    /// 개별 블록 비주얼 정보
    /// </summary>
    [Serializable]
    public class BlockVisual
    {
        [Header("기본 정보")]
        public BlockType type;
        public string displayName;

        [Header("스프라이트")]
        public Sprite baseSprite;
        public Sprite[] levelSprites;

        [Header("색상")]
        public Color baseColor = Color.white;
        public Color highlightColor = Color.yellow;
        public Color emissionColor = Color.black;

        [Header("머티리얼")]
        public Material material;

        [Header("효과")]
        public bool hasGlow;
        public bool hasReflection;
        public bool hasParticles;
        public Color particleColor = Color.white;

        [Header("애니메이션")]
        public float bounceScale = 1.1f;
        public float bounceDuration = 0.2f;
    }

    /// <summary>
    /// 블록 프리팹 매니저
    /// 블록 프리팹 생성 및 관리
    /// </summary>
    public class BlockPrefabManager : MonoBehaviour
    {
        #region 싱글톤

        private static BlockPrefabManager _instance;
        public static BlockPrefabManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<BlockPrefabManager>();
                }
                return _instance;
            }
        }

        #endregion

        [Header("비주얼 데이터")]
        [SerializeField] private BlockVisualData _visualData;

        [Header("기본 프리팹")]
        [SerializeField] private GameObject _blockPrefab;

        [Header("풀 설정")]
        [SerializeField] private int _initialPoolSize = 50;
        [SerializeField] private int _maxPoolSize = 200;

        public BlockVisualData VisualData => _visualData;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        /// <summary>
        /// 블록에 비주얼 적용
        /// </summary>
        public void ApplyVisual(Block block)
        {
            if (block == null || _visualData == null) return;

            var visual = _visualData.GetVisual(block.Type);
            if (visual == null) return;

            // 스프라이트 렌더러 적용
            var spriteRenderer = block.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = _visualData.GetSprite(block.Type, block.Level);
                spriteRenderer.color = visual.baseColor;

                if (visual.material != null)
                {
                    spriteRenderer.material = visual.material;
                }
            }

            // 글로우 효과
            if (visual.hasGlow)
            {
                ApplyGlowEffect(block, visual);
            }

            Debug.Log($"[BlockPrefabManager] Applied visual to {block.Type} block");
        }

        /// <summary>
        /// 글로우 효과 적용
        /// </summary>
        private void ApplyGlowEffect(Block block, BlockVisual visual)
        {
            // 자식 오브젝트에서 Glow 찾기 또는 생성
            var glowTransform = block.transform.Find("Glow");
            if (glowTransform == null)
            {
                var glowObj = new GameObject("Glow");
                glowObj.transform.SetParent(block.transform);
                glowObj.transform.localPosition = Vector3.zero;
                glowObj.transform.localScale = Vector3.one * 1.2f;

                var glowRenderer = glowObj.AddComponent<SpriteRenderer>();
                glowRenderer.sortingOrder = -1;
                glowRenderer.color = visual.emissionColor;
                glowRenderer.color = new Color(
                    visual.emissionColor.r,
                    visual.emissionColor.g,
                    visual.emissionColor.b,
                    0.3f
                );
            }
        }

        /// <summary>
        /// 레벨업 시 비주얼 업데이트
        /// </summary>
        public void UpdateVisualForLevel(Block block)
        {
            if (block == null || _visualData == null) return;

            var sprite = _visualData.GetSprite(block.Type, block.Level);
            var spriteRenderer = block.GetComponent<SpriteRenderer>();

            if (spriteRenderer != null && sprite != null)
            {
                spriteRenderer.sprite = sprite;
            }

            // 레벨에 따른 크기 조정
            float scale = 1f + (block.Level - 1) * 0.05f;
            scale = Mathf.Min(scale, 1.25f);
            block.transform.localScale = Vector3.one * scale;
        }

        /// <summary>
        /// 풀 크기 최적화
        /// </summary>
        public void OptimizePoolSize()
        {
            var factory = BlockFactory.Instance;
            if (factory == null) return;

            // 현재 활성 블록 수 기반으로 풀 크기 조정
            int activeBlocks = factory.ActiveBlockCount;
            int targetSize = Mathf.Clamp(activeBlocks * 2, _initialPoolSize, _maxPoolSize);

            factory.SetPoolSize(targetSize);
            Debug.Log($"[BlockPrefabManager] Pool size optimized to {targetSize}");
        }
    }
}
