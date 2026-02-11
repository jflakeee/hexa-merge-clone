using System.Collections.Generic;
using UnityEngine;

namespace HexaMerge.Blocks
{
    /// <summary>
    /// 프로시저럴 블록 스프라이트 생성기
    /// 실제 아트 에셋이 없을 때 런타임에 블록 스프라이트를 생성
    /// </summary>
    public class ProceduralBlockSprites : MonoBehaviour
    {
        #region 싱글톤

        private static ProceduralBlockSprites _instance;
        public static ProceduralBlockSprites Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ProceduralBlockSprites>();
                    if (_instance == null)
                    {
                        var go = new GameObject("ProceduralBlockSprites");
                        _instance = go.AddComponent<ProceduralBlockSprites>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("스프라이트 설정")]
        [SerializeField] private int _textureSize = 128;
        [SerializeField] private int _hexagonRadius = 56;
        [SerializeField] private int _borderWidth = 4;

        [Header("비주얼 스타일")]
        [SerializeField] private float _glossIntensity = 0.3f;
        [SerializeField] private float _shadowIntensity = 0.2f;

        #endregion

        #region 캐시

        private Dictionary<BlockType, Sprite> _spriteCache = new Dictionary<BlockType, Sprite>();
        private Dictionary<(BlockType, int), Sprite> _levelSpriteCache = new Dictionary<(BlockType, int), Sprite>();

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

            // 모든 블록 타입의 스프라이트 미리 생성
            GenerateAllSprites();
        }

        #endregion

        #region 스프라이트 생성

        /// <summary>
        /// 모든 블록 타입의 스프라이트 생성
        /// </summary>
        public void GenerateAllSprites()
        {
            foreach (BlockType type in System.Enum.GetValues(typeof(BlockType)))
            {
                GetSprite(type);

                // 레벨별 스프라이트도 생성 (1-5 레벨)
                for (int level = 1; level <= 5; level++)
                {
                    GetSprite(type, level);
                }
            }

            Debug.Log($"[ProceduralBlockSprites] Generated {_spriteCache.Count} base sprites, {_levelSpriteCache.Count} level sprites");
        }

        /// <summary>
        /// 블록 타입에 해당하는 스프라이트 가져오기
        /// </summary>
        public Sprite GetSprite(BlockType type, int level = 1)
        {
            // 레벨별 캐시 확인
            if (level > 1)
            {
                var key = (type, level);
                if (_levelSpriteCache.TryGetValue(key, out var cachedLevelSprite))
                {
                    return cachedLevelSprite;
                }

                var levelSprite = CreateBlockSprite(type, level);
                _levelSpriteCache[key] = levelSprite;
                return levelSprite;
            }

            // 기본 캐시 확인
            if (_spriteCache.TryGetValue(type, out var cachedSprite))
            {
                return cachedSprite;
            }

            // 새로 생성
            var sprite = CreateBlockSprite(type, 1);
            _spriteCache[type] = sprite;
            return sprite;
        }

        /// <summary>
        /// 블록 스프라이트 생성
        /// </summary>
        private Sprite CreateBlockSprite(BlockType type, int level)
        {
            var texture = new Texture2D(_textureSize, _textureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            // 투명 배경으로 초기화
            var clearColors = new Color[_textureSize * _textureSize];
            for (int i = 0; i < clearColors.Length; i++)
            {
                clearColors[i] = Color.clear;
            }
            texture.SetPixels(clearColors);

            // 블록 색상 가져오기
            Color baseColor = GetBlockColor(type);
            Color borderColor = GetBorderColor(type);
            Color highlightColor = GetHighlightColor(type);

            // 레벨에 따른 색상 조정
            if (level > 1)
            {
                float levelBonus = (level - 1) * 0.1f;
                baseColor = Color.Lerp(baseColor, highlightColor, levelBonus);
            }

            // 헥사곤 그리기
            DrawHexagon(texture, baseColor, borderColor, highlightColor, type, level);

            texture.Apply();

            // 스프라이트 생성
            var sprite = Sprite.Create(
                texture,
                new Rect(0, 0, _textureSize, _textureSize),
                new Vector2(0.5f, 0.5f),
                100f
            );
            sprite.name = $"Block_{type}_Lv{level}";

            return sprite;
        }

        /// <summary>
        /// 헥사곤 그리기
        /// </summary>
        private void DrawHexagon(Texture2D texture, Color baseColor, Color borderColor,
            Color highlightColor, BlockType type, int level)
        {
            int centerX = _textureSize / 2;
            int centerY = _textureSize / 2;

            // 헥사곤 꼭짓점 계산 (평탄한 상단)
            Vector2[] vertices = new Vector2[6];
            for (int i = 0; i < 6; i++)
            {
                float angle = Mathf.PI / 6f + i * Mathf.PI / 3f;
                vertices[i] = new Vector2(
                    centerX + _hexagonRadius * Mathf.Cos(angle),
                    centerY + _hexagonRadius * Mathf.Sin(angle)
                );
            }

            // 픽셀별로 처리
            for (int y = 0; y < _textureSize; y++)
            {
                for (int x = 0; x < _textureSize; x++)
                {
                    Vector2 point = new Vector2(x, y);

                    // 헥사곤 내부인지 확인
                    if (IsPointInHexagon(point, vertices))
                    {
                        // 테두리 거리 계산
                        float distToBorder = GetDistanceToHexagonBorder(point, vertices);

                        Color pixelColor;

                        if (distToBorder < _borderWidth)
                        {
                            // 테두리
                            pixelColor = borderColor;
                        }
                        else
                        {
                            // 내부 - 효과 적용
                            pixelColor = ApplyBlockEffect(baseColor, highlightColor, point,
                                centerX, centerY, type, level);
                        }

                        texture.SetPixel(x, y, pixelColor);
                    }
                }
            }
        }

        /// <summary>
        /// 블록 타입별 효과 적용
        /// </summary>
        private Color ApplyBlockEffect(Color baseColor, Color highlightColor, Vector2 point,
            int centerX, int centerY, BlockType type, int level)
        {
            float dx = point.x - centerX;
            float dy = point.y - centerY;
            float dist = Mathf.Sqrt(dx * dx + dy * dy) / _hexagonRadius;

            Color result = baseColor;

            switch (type)
            {
                case BlockType.Metal:
                    // 금속 광택 효과
                    float metalGloss = Mathf.Max(0, 1f - dist) * _glossIntensity;
                    float metalStripe = Mathf.Abs(Mathf.Sin((point.x + point.y) * 0.1f)) * 0.1f;
                    result = Color.Lerp(baseColor, highlightColor, metalGloss + metalStripe);
                    break;

                case BlockType.Gem:
                    // 보석 굴절 효과
                    float gemFacet = Mathf.Abs(Mathf.Sin(point.x * 0.15f) * Mathf.Cos(point.y * 0.15f));
                    float gemGlow = (1f - dist) * 0.5f;
                    result = Color.Lerp(baseColor, highlightColor, gemFacet * 0.3f + gemGlow);
                    break;

                case BlockType.Glass:
                    // 유리 투명/반사 효과
                    float glassReflect = Mathf.Max(0, 0.8f - dist) * 0.4f;
                    result = Color.Lerp(baseColor, Color.white, glassReflect);
                    result.a = 0.9f;
                    break;

                case BlockType.Gravel:
                    // 자갈 거친 질감
                    float noise = Mathf.PerlinNoise(point.x * 0.1f, point.y * 0.1f);
                    result = Color.Lerp(baseColor, baseColor * 0.7f, noise * 0.4f);
                    break;

                case BlockType.Wood:
                    // 나무결 패턴
                    float woodGrain = Mathf.Sin(point.y * 0.2f + Mathf.Sin(point.x * 0.05f) * 3f) * 0.5f + 0.5f;
                    result = Color.Lerp(baseColor, baseColor * 0.75f, woodGrain * 0.3f);
                    break;

                case BlockType.Earth:
                    // 흙 질감
                    float earthNoise = Mathf.PerlinNoise(point.x * 0.08f, point.y * 0.08f);
                    float earthNoise2 = Mathf.PerlinNoise(point.x * 0.15f + 50, point.y * 0.15f + 50);
                    result = Color.Lerp(baseColor, baseColor * 0.6f, (earthNoise + earthNoise2) * 0.25f);
                    break;

                case BlockType.Water:
                    // 물 파동 효과
                    float wave = Mathf.Sin(dist * 8f - Time.time * 2f) * 0.5f + 0.5f;
                    float waterGlow = (1f - dist) * 0.3f;
                    result = Color.Lerp(baseColor, highlightColor, wave * 0.2f + waterGlow);
                    result.a = 0.85f;
                    break;

                case BlockType.Fire:
                    // 불꽃 효과
                    float flame = Mathf.PerlinNoise(point.x * 0.1f, point.y * 0.15f + Time.time);
                    float fireGlow = Mathf.Max(0, 1f - dist * 1.2f);
                    Color fireColor = Color.Lerp(Color.red, Color.yellow, flame);
                    result = Color.Lerp(baseColor, fireColor, flame * 0.4f + fireGlow * 0.3f);
                    break;

                case BlockType.Multiplier2x:
                case BlockType.Multiplier4x:
                case BlockType.Multiplier8x:
                    // 별 모양 패턴 + 반짝임
                    float starAngle = Mathf.Atan2(dy, dx);
                    float starDist = Mathf.Sqrt(dx * dx + dy * dy);
                    float starPattern = Mathf.Abs(Mathf.Sin(starAngle * 4f)) * 0.5f + 0.5f;
                    float starGlow = Mathf.Max(0, 1f - starDist / (_hexagonRadius * 0.8f));
                    float shimmer = Mathf.Sin(starAngle * 6f + starDist * 0.2f) * 0.3f + 0.7f;
                    result = Color.Lerp(baseColor, highlightColor, starPattern * 0.4f + starGlow * 0.5f);
                    result = Color.Lerp(result, Color.white, shimmer * starGlow * 0.3f);
                    break;
            }

            // 상단 하이라이트 (모든 블록 공통)
            float topHighlight = Mathf.Max(0, (point.y - centerY) / _hexagonRadius) * _glossIntensity;
            result = Color.Lerp(result, highlightColor, topHighlight * 0.3f);

            // 하단 그림자 (모든 블록 공통)
            float bottomShadow = Mathf.Max(0, (centerY - point.y) / _hexagonRadius) * _shadowIntensity;
            result = Color.Lerp(result, Color.black, bottomShadow * 0.2f);

            // 레벨 표시 (레벨 2 이상)
            if (level > 1)
            {
                // 중앙에 레벨 표시용 원
                float levelIndicatorDist = Vector2.Distance(point, new Vector2(centerX, centerY));
                if (levelIndicatorDist < 15 + level * 2)
                {
                    result = Color.Lerp(result, highlightColor, 0.5f);
                }
            }

            return result;
        }

        #endregion

        #region 헥사곤 유틸리티

        private bool IsPointInHexagon(Vector2 point, Vector2[] vertices)
        {
            // 레이캐스팅 알고리즘
            int j = vertices.Length - 1;
            bool inside = false;

            for (int i = 0; i < vertices.Length; i++)
            {
                if ((vertices[i].y < point.y && vertices[j].y >= point.y ||
                     vertices[j].y < point.y && vertices[i].y >= point.y) &&
                    (vertices[i].x + (point.y - vertices[i].y) / (vertices[j].y - vertices[i].y) *
                     (vertices[j].x - vertices[i].x) < point.x))
                {
                    inside = !inside;
                }
                j = i;
            }

            return inside;
        }

        private float GetDistanceToHexagonBorder(Vector2 point, Vector2[] vertices)
        {
            float minDist = float.MaxValue;

            for (int i = 0; i < vertices.Length; i++)
            {
                int j = (i + 1) % vertices.Length;
                float dist = DistancePointToLineSegment(point, vertices[i], vertices[j]);
                minDist = Mathf.Min(minDist, dist);
            }

            return minDist;
        }

        private float DistancePointToLineSegment(Vector2 point, Vector2 lineStart, Vector2 lineEnd)
        {
            Vector2 line = lineEnd - lineStart;
            float lineLength = line.magnitude;
            Vector2 lineDir = line / lineLength;

            Vector2 toPoint = point - lineStart;
            float projection = Vector2.Dot(toPoint, lineDir);
            projection = Mathf.Clamp(projection, 0, lineLength);

            Vector2 closestPoint = lineStart + lineDir * projection;
            return Vector2.Distance(point, closestPoint);
        }

        #endregion

        #region 색상 정의

        private Color GetBlockColor(BlockType type)
        {
            switch (type)
            {
                case BlockType.Metal: return new Color(0.65f, 0.68f, 0.75f);
                case BlockType.Gem: return new Color(0.85f, 0.25f, 0.85f);
                case BlockType.Glass: return new Color(0.75f, 0.92f, 0.98f);
                case BlockType.Gravel: return new Color(0.55f, 0.52f, 0.50f);
                case BlockType.Wood: return new Color(0.62f, 0.42f, 0.22f);
                case BlockType.Earth: return new Color(0.45f, 0.32f, 0.22f);
                case BlockType.Water: return new Color(0.25f, 0.55f, 0.95f);
                case BlockType.Fire: return new Color(0.95f, 0.45f, 0.15f);
                case BlockType.Multiplier2x: return new Color(0.2f, 0.85f, 0.4f);
                case BlockType.Multiplier4x: return new Color(0.85f, 0.65f, 0.1f);
                case BlockType.Multiplier8x: return new Color(0.95f, 0.2f, 0.3f);
                default: return Color.white;
            }
        }

        private Color GetBorderColor(BlockType type)
        {
            Color baseColor = GetBlockColor(type);
            return baseColor * 0.6f;
        }

        private Color GetHighlightColor(BlockType type)
        {
            switch (type)
            {
                case BlockType.Metal: return new Color(0.9f, 0.92f, 0.95f);
                case BlockType.Gem: return new Color(1f, 0.6f, 1f);
                case BlockType.Glass: return new Color(1f, 1f, 1f);
                case BlockType.Gravel: return new Color(0.7f, 0.68f, 0.65f);
                case BlockType.Wood: return new Color(0.8f, 0.6f, 0.4f);
                case BlockType.Earth: return new Color(0.6f, 0.45f, 0.35f);
                case BlockType.Water: return new Color(0.6f, 0.85f, 1f);
                case BlockType.Fire: return new Color(1f, 0.9f, 0.4f);
                case BlockType.Multiplier2x: return new Color(0.6f, 1f, 0.7f);
                case BlockType.Multiplier4x: return new Color(1f, 0.9f, 0.5f);
                case BlockType.Multiplier8x: return new Color(1f, 0.6f, 0.7f);
                default: return Color.white;
            }
        }

        #endregion

        #region 머티리얼 생성

        /// <summary>
        /// 블록 타입에 맞는 머티리얼 생성
        /// </summary>
        public Material GetMaterial(BlockType type)
        {
            var material = new Material(Shader.Find("Sprites/Default"));

            Color baseColor = GetBlockColor(type);
            material.color = baseColor;

            // 특수 효과 설정
            switch (type)
            {
                case BlockType.Glass:
                case BlockType.Water:
                    // 반투명 처리
                    material.SetFloat("_Mode", 3); // Transparent
                    material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    break;

                case BlockType.Gem:
                case BlockType.Fire:
                    // 발광 효과 (HDR 색상 사용 시)
                    material.EnableKeyword("_EMISSION");
                    break;
            }

            return material;
        }

        #endregion

        #region 디버그

        /// <summary>
        /// 모든 스프라이트를 Assets 폴더에 저장 (에디터 전용)
        /// </summary>
#if UNITY_EDITOR
        [ContextMenu("Save All Sprites to Assets")]
        public void SaveSpritesToAssets()
        {
            string path = "Assets/Resources/Blocks/Generated/";

            if (!System.IO.Directory.Exists(path))
            {
                System.IO.Directory.CreateDirectory(path);
            }

            foreach (var kvp in _spriteCache)
            {
                var sprite = kvp.Value;
                var texture = sprite.texture;

                byte[] pngData = texture.EncodeToPNG();
                string filePath = $"{path}{kvp.Key}.png";
                System.IO.File.WriteAllBytes(filePath, pngData);

                Debug.Log($"[ProceduralBlockSprites] Saved {filePath}");
            }

            UnityEditor.AssetDatabase.Refresh();
        }
#endif

        #endregion
    }
}
