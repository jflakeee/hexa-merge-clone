using UnityEngine;
using HexaMerge.Blocks;

namespace HexaMerge.Animation
{
    /// <summary>
    /// 드롭 위치 미리보기
    /// 블록이 드롭될 위치를 시각적으로 표시
    /// </summary>
    public class DropPreview : MonoBehaviour
    {
        #region 싱글톤

        private static DropPreview _instance;
        public static DropPreview Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<DropPreview>();
                    if (_instance == null)
                    {
                        var go = new GameObject("DropPreview");
                        _instance = go.AddComponent<DropPreview>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("미리보기 설정")]
        [SerializeField] private Color _previewColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color _validColor = new Color(0.3f, 1f, 0.3f, 0.5f);
        [SerializeField] private Color _invalidColor = new Color(1f, 0.3f, 0.3f, 0.5f);
        [SerializeField] private Color _mergeColor = new Color(1f, 1f, 0.3f, 0.6f);

        [Header("애니메이션")]
        [SerializeField] private float _pulseSpeed = 2f;
        [SerializeField] private float _pulseAmount = 0.1f;
        [SerializeField] private float _fadeSpeed = 5f;

        #endregion

        #region 컴포넌트

        private SpriteRenderer _previewRenderer;
        private SpriteRenderer _shadowRenderer;
        private LineRenderer _trajectoryLine;

        #endregion

        #region 상태

        private bool _isVisible;
        private Vector2Int _currentGridPosition;
        private BlockType? _currentBlockType;
        private bool _canMerge;
        private float _currentAlpha;
        private float _targetAlpha;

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

            InitializeComponents();
        }

        private void Update()
        {
            UpdatePulseAnimation();
            UpdateAlphaFade();
        }

        #endregion

        #region 초기화

        private void InitializeComponents()
        {
            // 미리보기 스프라이트
            var previewObj = new GameObject("PreviewSprite");
            previewObj.transform.SetParent(transform);
            previewObj.transform.localPosition = Vector3.zero;

            _previewRenderer = previewObj.AddComponent<SpriteRenderer>();
            _previewRenderer.sortingOrder = 100;
            _previewRenderer.color = _previewColor;

            // 그림자
            var shadowObj = new GameObject("Shadow");
            shadowObj.transform.SetParent(transform);
            shadowObj.transform.localPosition = new Vector3(0.05f, -0.05f, 0);

            _shadowRenderer = shadowObj.AddComponent<SpriteRenderer>();
            _shadowRenderer.sortingOrder = 99;
            _shadowRenderer.color = new Color(0, 0, 0, 0.2f);

            // 궤적 라인 (선택적)
            _trajectoryLine = gameObject.AddComponent<LineRenderer>();
            _trajectoryLine.positionCount = 2;
            _trajectoryLine.startWidth = 0.05f;
            _trajectoryLine.endWidth = 0.02f;
            _trajectoryLine.material = new Material(Shader.Find("Sprites/Default"));
            _trajectoryLine.startColor = new Color(1, 1, 1, 0.3f);
            _trajectoryLine.endColor = new Color(1, 1, 1, 0.1f);
            _trajectoryLine.enabled = false;

            // 초기 숨김
            Hide();
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 드롭 미리보기 표시
        /// </summary>
        /// <param name="worldPosition">월드 좌표</param>
        /// <param name="gridPosition">그리드 좌표</param>
        /// <param name="blockType">블록 타입</param>
        /// <param name="sprite">블록 스프라이트</param>
        /// <param name="canMerge">병합 가능 여부</param>
        public void Show(Vector3 worldPosition, Vector2Int gridPosition, BlockType blockType,
            Sprite sprite = null, bool canMerge = false)
        {
            _isVisible = true;
            _currentGridPosition = gridPosition;
            _currentBlockType = blockType;
            _canMerge = canMerge;
            _targetAlpha = 1f;

            // 위치 설정
            transform.position = worldPosition;

            // 스프라이트 설정
            if (sprite != null)
            {
                _previewRenderer.sprite = sprite;
                _shadowRenderer.sprite = sprite;
            }

            // 색상 설정
            UpdatePreviewColor();

            gameObject.SetActive(true);
        }

        /// <summary>
        /// 드롭 미리보기 숨김
        /// </summary>
        public void Hide()
        {
            _isVisible = false;
            _targetAlpha = 0f;
            _currentBlockType = null;
        }

        /// <summary>
        /// 위치 업데이트
        /// </summary>
        public void UpdatePosition(Vector3 worldPosition, bool canMerge = false)
        {
            if (!_isVisible) return;

            transform.position = worldPosition;
            _canMerge = canMerge;
            UpdatePreviewColor();
        }

        /// <summary>
        /// 궤적 표시
        /// </summary>
        public void ShowTrajectory(Vector3 startPosition, Vector3 endPosition)
        {
            if (_trajectoryLine == null) return;

            _trajectoryLine.enabled = true;
            _trajectoryLine.SetPosition(0, startPosition);
            _trajectoryLine.SetPosition(1, endPosition);
        }

        /// <summary>
        /// 궤적 숨김
        /// </summary>
        public void HideTrajectory()
        {
            if (_trajectoryLine != null)
            {
                _trajectoryLine.enabled = false;
            }
        }

        /// <summary>
        /// 유효성 상태 설정
        /// </summary>
        public void SetValid(bool valid)
        {
            Color targetColor = valid ? _validColor : _invalidColor;

            if (_canMerge)
            {
                targetColor = _mergeColor;
            }

            _previewRenderer.color = new Color(
                targetColor.r,
                targetColor.g,
                targetColor.b,
                _currentAlpha * targetColor.a
            );
        }

        #endregion

        #region 내부 메서드

        private void UpdatePreviewColor()
        {
            Color baseColor = _canMerge ? _mergeColor : _validColor;

            if (_currentBlockType.HasValue)
            {
                // 블록 타입에 따른 색상 혼합
                Color blockColor = BlockVisualData.GetDefaultColor(_currentBlockType.Value);
                baseColor = Color.Lerp(baseColor, blockColor, 0.3f);
            }

            _previewRenderer.color = new Color(
                baseColor.r,
                baseColor.g,
                baseColor.b,
                _currentAlpha * baseColor.a
            );
        }

        private void UpdatePulseAnimation()
        {
            if (!_isVisible) return;

            // 크기 펄스 애니메이션
            float pulse = 1f + Mathf.Sin(Time.time * _pulseSpeed) * _pulseAmount;
            _previewRenderer.transform.localScale = Vector3.one * pulse;
        }

        private void UpdateAlphaFade()
        {
            if (Mathf.Approximately(_currentAlpha, _targetAlpha)) return;

            _currentAlpha = Mathf.MoveTowards(_currentAlpha, _targetAlpha, _fadeSpeed * Time.deltaTime);

            UpdatePreviewColor();

            // 완전히 투명해지면 비활성화
            if (_currentAlpha <= 0.01f && _targetAlpha <= 0f)
            {
                gameObject.SetActive(false);
            }
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 현재 그리드 위치
        /// </summary>
        public Vector2Int CurrentGridPosition => _currentGridPosition;

        /// <summary>
        /// 표시 중 여부
        /// </summary>
        public bool IsVisible => _isVisible;

        #endregion
    }
}
