using UnityEngine;

namespace HexaMerge.Blocks
{
    /// <summary>
    /// 블록 스프라이트 자동 적용 컴포넌트
    /// Block 컴포넌트에 프로시저럴 또는 에셋 스프라이트를 적용
    /// </summary>
    [RequireComponent(typeof(Block))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class BlockSpriteApplicator : MonoBehaviour
    {
        #region 컴포넌트 참조

        private Block _block;
        private SpriteRenderer _spriteRenderer;

        #endregion

        #region 설정

        [Header("스프라이트 소스")]
        [SerializeField] private SpriteSource _spriteSource = SpriteSource.Procedural;

        [Header("에셋 스프라이트 (수동 할당)")]
        [SerializeField] private BlockVisualData _visualData;

        [Header("비주얼 효과")]
        [SerializeField] private bool _enableGlow = true;
        [SerializeField] private float _glowIntensity = 0.5f;
        [SerializeField] private bool _enableLevelIndicator = true;

        #endregion

        #region 상태

        private int _currentLevel = 1;
        private BlockType _currentType;
        private GameObject _glowObject;
        private GameObject _levelIndicator;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            _block = GetComponent<Block>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            ApplySprite();
        }

        private void OnEnable()
        {
            if (_block != null)
            {
                _block.OnLevelChanged += OnBlockLevelChanged;
                _block.OnTypeChanged += OnBlockTypeChanged;
            }
        }

        private void OnDisable()
        {
            if (_block != null)
            {
                _block.OnLevelChanged -= OnBlockLevelChanged;
                _block.OnTypeChanged -= OnBlockTypeChanged;
            }
        }

        #endregion

        #region 스프라이트 적용

        /// <summary>
        /// 현재 블록 상태에 맞는 스프라이트 적용
        /// </summary>
        public void ApplySprite()
        {
            if (_block == null || _spriteRenderer == null) return;

            _currentType = _block.Type;
            _currentLevel = _block.Level;

            Sprite sprite = GetSpriteForBlock(_currentType, _currentLevel);

            if (sprite != null)
            {
                _spriteRenderer.sprite = sprite;
            }

            // 머티리얼 적용
            ApplyMaterial();

            // 글로우 효과 업데이트
            if (_enableGlow)
            {
                UpdateGlowEffect();
            }

            // 레벨 인디케이터 업데이트
            if (_enableLevelIndicator && _currentLevel > 1)
            {
                UpdateLevelIndicator();
            }
        }

        private Sprite GetSpriteForBlock(BlockType type, int level)
        {
            switch (_spriteSource)
            {
                case SpriteSource.Procedural:
                    return GetProceduralSprite(type, level);

                case SpriteSource.Asset:
                    return GetAssetSprite(type, level);

                case SpriteSource.Auto:
                default:
                    // 에셋이 있으면 에셋 사용, 없으면 프로시저럴
                    var assetSprite = GetAssetSprite(type, level);
                    return assetSprite != null ? assetSprite : GetProceduralSprite(type, level);
            }
        }

        private Sprite GetProceduralSprite(BlockType type, int level)
        {
            var generator = ProceduralBlockSprites.Instance;
            return generator != null ? generator.GetSprite(type, level) : null;
        }

        private Sprite GetAssetSprite(BlockType type, int level)
        {
            if (_visualData == null)
            {
                // BlockPrefabManager에서 가져오기 시도
                var prefabManager = BlockPrefabManager.Instance;
                if (prefabManager?.VisualData != null)
                {
                    return prefabManager.VisualData.GetSprite(type, level);
                }
                return null;
            }

            return _visualData.GetSprite(type, level);
        }

        private void ApplyMaterial()
        {
            if (_spriteSource == SpriteSource.Procedural)
            {
                var generator = ProceduralBlockSprites.Instance;
                if (generator != null)
                {
                    _spriteRenderer.material = generator.GetMaterial(_currentType);
                }
            }
            else if (_visualData != null)
            {
                var material = _visualData.GetMaterial(_currentType);
                if (material != null)
                {
                    _spriteRenderer.material = material;
                }
            }
        }

        #endregion

        #region 글로우 효과

        private void UpdateGlowEffect()
        {
            // 글로우가 필요한 블록 타입
            bool needsGlow = _currentType == BlockType.Gem ||
                             _currentType == BlockType.Fire ||
                             _currentLevel >= 3;

            if (needsGlow)
            {
                CreateOrUpdateGlow();
            }
            else
            {
                RemoveGlow();
            }
        }

        private void CreateOrUpdateGlow()
        {
            if (_glowObject == null)
            {
                _glowObject = new GameObject("Glow");
                _glowObject.transform.SetParent(transform);
                _glowObject.transform.localPosition = Vector3.zero;
                _glowObject.transform.localScale = Vector3.one * 1.3f;

                var glowRenderer = _glowObject.AddComponent<SpriteRenderer>();
                glowRenderer.sortingOrder = _spriteRenderer.sortingOrder - 1;
            }

            var renderer = _glowObject.GetComponent<SpriteRenderer>();
            renderer.sprite = _spriteRenderer.sprite;

            // 글로우 색상 설정
            Color glowColor = GetGlowColor(_currentType);
            glowColor.a = _glowIntensity;
            renderer.color = glowColor;
        }

        private void RemoveGlow()
        {
            if (_glowObject != null)
            {
                Destroy(_glowObject);
                _glowObject = null;
            }
        }

        private Color GetGlowColor(BlockType type)
        {
            switch (type)
            {
                case BlockType.Gem: return new Color(1f, 0.5f, 1f);
                case BlockType.Fire: return new Color(1f, 0.6f, 0.2f);
                case BlockType.Water: return new Color(0.4f, 0.7f, 1f);
                case BlockType.Metal: return new Color(0.8f, 0.85f, 0.9f);
                default: return Color.white;
            }
        }

        #endregion

        #region 레벨 인디케이터

        private void UpdateLevelIndicator()
        {
            if (_currentLevel <= 1)
            {
                RemoveLevelIndicator();
                return;
            }

            if (_levelIndicator == null)
            {
                _levelIndicator = new GameObject("LevelIndicator");
                _levelIndicator.transform.SetParent(transform);
                _levelIndicator.transform.localPosition = Vector3.zero;

                var renderer = _levelIndicator.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = _spriteRenderer.sortingOrder + 1;

                // 레벨 표시용 스프라이트 생성
                renderer.sprite = CreateLevelIndicatorSprite(_currentLevel);
            }
            else
            {
                var renderer = _levelIndicator.GetComponent<SpriteRenderer>();
                renderer.sprite = CreateLevelIndicatorSprite(_currentLevel);
            }
        }

        private void RemoveLevelIndicator()
        {
            if (_levelIndicator != null)
            {
                Destroy(_levelIndicator);
                _levelIndicator = null;
            }
        }

        private Sprite CreateLevelIndicatorSprite(int level)
        {
            int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);

            // 투명 배경
            var clearColors = new Color[size * size];
            for (int i = 0; i < clearColors.Length; i++)
            {
                clearColors[i] = Color.clear;
            }
            texture.SetPixels(clearColors);

            // 레벨에 따른 별 또는 원 그리기
            int centerX = size / 2;
            int centerY = size / 2;
            int radius = 10;

            Color indicatorColor = GetLevelIndicatorColor(level);

            // 원형 인디케이터
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centerX, centerY));
                    if (dist <= radius)
                    {
                        float alpha = 1f - (dist / radius) * 0.5f;
                        texture.SetPixel(x, y, new Color(indicatorColor.r, indicatorColor.g, indicatorColor.b, alpha));
                    }
                }
            }

            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private Color GetLevelIndicatorColor(int level)
        {
            switch (level)
            {
                case 2: return new Color(0.3f, 0.8f, 0.3f); // 녹색
                case 3: return new Color(0.3f, 0.5f, 1f);   // 파랑
                case 4: return new Color(0.8f, 0.3f, 0.8f); // 보라
                case 5: return new Color(1f, 0.8f, 0.2f);   // 금색
                default: return Color.white;
            }
        }

        #endregion

        #region 이벤트 핸들러

        private void OnBlockLevelChanged(int newLevel)
        {
            _currentLevel = newLevel;
            ApplySprite();
        }

        private void OnBlockTypeChanged(BlockType newType)
        {
            _currentType = newType;
            ApplySprite();
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 스프라이트 소스 변경
        /// </summary>
        public void SetSpriteSource(SpriteSource source)
        {
            _spriteSource = source;
            ApplySprite();
        }

        /// <summary>
        /// 비주얼 데이터 설정
        /// </summary>
        public void SetVisualData(BlockVisualData data)
        {
            _visualData = data;
            ApplySprite();
        }

        /// <summary>
        /// 강제 새로고침
        /// </summary>
        public void Refresh()
        {
            ApplySprite();
        }

        #endregion
    }

    /// <summary>
    /// 스프라이트 소스 타입
    /// </summary>
    public enum SpriteSource
    {
        /// <summary>에셋이 있으면 사용, 없으면 프로시저럴</summary>
        Auto,

        /// <summary>프로시저럴 스프라이트만 사용</summary>
        Procedural,

        /// <summary>에셋 스프라이트만 사용</summary>
        Asset
    }
}
