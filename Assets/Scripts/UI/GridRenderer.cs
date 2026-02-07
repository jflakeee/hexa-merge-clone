using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Core;
using HexaMerge.Blocks;

namespace HexaMerge.UI
{
    /// <summary>
    /// 헥사곤 그리드 렌더러
    /// 그리드 표시 및 드롭 위치 미리보기를 담당합니다.
    /// </summary>
    public class GridRenderer : MonoBehaviour
    {
        #region 싱글톤

        private static GridRenderer _instance;
        public static GridRenderer Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GridRenderer>();
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("그리드 설정")]
        [SerializeField] private int _gridWidth = 7;
        [SerializeField] private int _gridHeight = 9;
        [SerializeField] private float _cellSize = 1f;
        [SerializeField] private float _hexOffset = 0.5f; // 헥사곤 오프셋

        [Header("드롭 미리보기")]
        [SerializeField] private GameObject _dropPreviewPrefab;
        [SerializeField] private Color _dropPreviewColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color _invalidDropColor = new Color(1f, 0f, 0f, 0.3f);

        [Header("그리드 비주얼")]
        [SerializeField] private GameObject _cellPrefab;
        [SerializeField] private Material _gridMaterial;
        [SerializeField] private Color _cellColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

        #endregion

        #region 속성

        /// <summary>그리드 너비</summary>
        public int GridWidth => _gridWidth;

        /// <summary>그리드 높이</summary>
        public int GridHeight => _gridHeight;

        /// <summary>셀 크기</summary>
        public float CellSize => _cellSize;

        /// <summary>그리드 원점</summary>
        public Vector3 GridOrigin { get; private set; }

        #endregion

        #region 상태

        private GameObject _dropPreview;
        private SpriteRenderer _dropPreviewRenderer;
        private Vector2Int _currentPreviewPosition;
        private bool _isPreviewVisible;
        private Dictionary<Vector2Int, GameObject> _cellObjects;
        private Camera _mainCamera;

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

            Initialize();
        }

        private void Start()
        {
            _mainCamera = Camera.main;
            CalculateGridOrigin();
            RenderGrid();
            CreateDropPreview();
        }

        private void Update()
        {
            if (GameManager.Instance?.CurrentState == GameState.Playing)
            {
                UpdateDropPreviewFromInput();
            }
            else
            {
                HideDropPreview();
            }
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            _cellObjects = new Dictionary<Vector2Int, GameObject>();
            _currentPreviewPosition = new Vector2Int(-1, -1);
            _isPreviewVisible = false;
        }

        private void CalculateGridOrigin()
        {
            // 그리드 중앙이 화면 중앙에 오도록 계산
            float totalWidth = _gridWidth * _cellSize;
            float totalHeight = _gridHeight * _cellSize;

            GridOrigin = new Vector3(
                -totalWidth / 2f + _cellSize / 2f,
                -totalHeight / 2f + _cellSize / 2f,
                0f
            );
        }

        #endregion

        #region 그리드 렌더링

        /// <summary>
        /// 그리드 렌더링
        /// </summary>
        public void RenderGrid()
        {
            ClearGrid();

            for (int y = 0; y < _gridHeight; y++)
            {
                for (int x = 0; x < _gridWidth; x++)
                {
                    // 헥사곤 패턴: 홀수 행은 x 오프셋
                    if (IsValidCell(x, y))
                    {
                        CreateCell(new Vector2Int(x, y));
                    }
                }
            }
        }

        private void CreateCell(Vector2Int gridPos)
        {
            GameObject cellObj;

            if (_cellPrefab != null)
            {
                cellObj = Instantiate(_cellPrefab, transform);
            }
            else
            {
                // 기본 셀 생성
                cellObj = CreateDefaultCell();
            }

            cellObj.name = $"Cell_{gridPos.x}_{gridPos.y}";
            cellObj.transform.position = GridToWorld(gridPos);
            cellObj.transform.localScale = Vector3.one * _cellSize * 0.9f;

            // 셀 색상 설정
            var renderer = cellObj.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.color = _cellColor;
                renderer.sortingOrder = -10;
            }

            _cellObjects[gridPos] = cellObj;
        }

        private GameObject CreateDefaultCell()
        {
            var cellObj = new GameObject("Cell");
            var renderer = cellObj.AddComponent<SpriteRenderer>();

            // 기본 헥사곤 또는 원형 스프라이트
            // 실제로는 헥사곤 스프라이트 필요
            renderer.sprite = CreateCircleSprite();
            renderer.color = _cellColor;

            return cellObj;
        }

        private Sprite CreateCircleSprite()
        {
            // 간단한 원형 텍스처 생성
            int size = 64;
            Texture2D texture = new Texture2D(size, size);
            float radius = size / 2f;
            Vector2 center = new Vector2(radius, radius);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist < radius - 1)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void ClearGrid()
        {
            foreach (var cell in _cellObjects.Values)
            {
                if (cell != null)
                {
                    Destroy(cell);
                }
            }
            _cellObjects.Clear();
        }

        #endregion

        #region 좌표 변환

        /// <summary>
        /// 월드 좌표를 그리드 좌표로 변환
        /// </summary>
        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            Vector3 localPos = worldPos - GridOrigin;

            int y = Mathf.RoundToInt(localPos.y / _cellSize);

            // 헥사곤 오프셋 적용
            float xOffset = (y % 2 == 1) ? _hexOffset * _cellSize : 0f;
            int x = Mathf.RoundToInt((localPos.x - xOffset) / _cellSize);

            return new Vector2Int(x, y);
        }

        /// <summary>
        /// 그리드 좌표를 월드 좌표로 변환
        /// </summary>
        public Vector3 GridToWorld(Vector2Int gridPos)
        {
            // 헥사곤 오프셋 적용
            float xOffset = (gridPos.y % 2 == 1) ? _hexOffset * _cellSize : 0f;

            return GridOrigin + new Vector3(
                gridPos.x * _cellSize + xOffset,
                gridPos.y * _cellSize,
                0f
            );
        }

        /// <summary>
        /// 스크린 좌표를 그리드 좌표로 변환
        /// </summary>
        public Vector2Int ScreenToGrid(Vector3 screenPos)
        {
            if (_mainCamera == null) _mainCamera = Camera.main;

            Vector3 worldPos = _mainCamera.ScreenToWorldPoint(screenPos);
            worldPos.z = 0f;

            return WorldToGrid(worldPos);
        }

        #endregion

        #region 드롭 미리보기

        private void CreateDropPreview()
        {
            if (_dropPreviewPrefab != null)
            {
                _dropPreview = Instantiate(_dropPreviewPrefab, transform);
            }
            else
            {
                _dropPreview = new GameObject("DropPreview");
                _dropPreview.transform.SetParent(transform);

                _dropPreviewRenderer = _dropPreview.AddComponent<SpriteRenderer>();
                _dropPreviewRenderer.sprite = CreateCircleSprite();
                _dropPreviewRenderer.sortingOrder = 10;
            }

            _dropPreviewRenderer = _dropPreview.GetComponent<SpriteRenderer>();
            if (_dropPreviewRenderer != null)
            {
                _dropPreviewRenderer.color = _dropPreviewColor;
            }

            _dropPreview.transform.localScale = Vector3.one * _cellSize * 0.95f;
            _dropPreview.SetActive(false);
        }

        /// <summary>
        /// 드롭 미리보기 표시
        /// </summary>
        public void ShowDropPreview(Vector2Int position)
        {
            if (_dropPreview == null) return;

            bool isValid = IsValidDropPosition(position);

            _dropPreview.transform.position = GridToWorld(position);
            _dropPreview.SetActive(true);

            if (_dropPreviewRenderer != null)
            {
                _dropPreviewRenderer.color = isValid ? _dropPreviewColor : _invalidDropColor;
            }

            _currentPreviewPosition = position;
            _isPreviewVisible = true;
        }

        /// <summary>
        /// 드롭 미리보기 숨김
        /// </summary>
        public void HideDropPreview()
        {
            if (_dropPreview != null)
            {
                _dropPreview.SetActive(false);
            }

            _isPreviewVisible = false;
            _currentPreviewPosition = new Vector2Int(-1, -1);
        }

        /// <summary>
        /// 마우스/터치 위치로 드롭 미리보기 업데이트
        /// </summary>
        public void UpdateDropPreview(Vector3 inputPosition)
        {
            Vector2Int gridPos = ScreenToGrid(inputPosition);

            if (IsValidCell(gridPos.x, gridPos.y))
            {
                ShowDropPreview(gridPos);
            }
            else
            {
                HideDropPreview();
            }
        }

        private void UpdateDropPreviewFromInput()
        {
            // 마우스 또는 터치 입력 처리
            Vector3 inputPos;

            if (Input.touchCount > 0)
            {
                inputPos = Input.GetTouch(0).position;
            }
            else
            {
                inputPos = Input.mousePosition;
            }

            UpdateDropPreview(inputPos);
        }

        #endregion

        #region 유효성 검사

        /// <summary>
        /// 셀이 유효한지 확인 (헥사곤 패턴)
        /// </summary>
        public bool IsValidCell(int x, int y)
        {
            // 기본 범위 검사
            if (x < 0 || x >= _gridWidth || y < 0 || y >= _gridHeight)
                return false;

            // 헥사곤 패턴에 따른 유효성 (필요시 추가 로직)
            return true;
        }

        /// <summary>
        /// 드롭 가능한 위치인지 확인
        /// </summary>
        public bool IsValidDropPosition(Vector2Int position)
        {
            if (!IsValidCell(position.x, position.y))
                return false;

            // 해당 위치에 이미 블록이 있는지 확인
            // MergeManager와 연동 필요
            var mergeManager = FindObjectOfType<Merge.MergeManager>();
            if (mergeManager != null)
            {
                return mergeManager.GetBlockAt(position) == null;
            }

            return true;
        }

        /// <summary>
        /// 현재 미리보기 위치 반환
        /// </summary>
        public Vector2Int GetCurrentPreviewPosition()
        {
            return _currentPreviewPosition;
        }

        /// <summary>
        /// 미리보기가 표시 중인지
        /// </summary>
        public bool IsPreviewVisible()
        {
            return _isPreviewVisible;
        }

        #endregion

        #region 셀 하이라이트

        /// <summary>
        /// 셀 하이라이트
        /// </summary>
        public void HighlightCell(Vector2Int position, Color color)
        {
            if (_cellObjects.TryGetValue(position, out GameObject cell))
            {
                var renderer = cell.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    renderer.color = color;
                }
            }
        }

        /// <summary>
        /// 셀 하이라이트 해제
        /// </summary>
        public void UnhighlightCell(Vector2Int position)
        {
            HighlightCell(position, _cellColor);
        }

        /// <summary>
        /// 모든 하이라이트 해제
        /// </summary>
        public void ClearAllHighlights()
        {
            foreach (var kvp in _cellObjects)
            {
                var renderer = kvp.Value.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    renderer.color = _cellColor;
                }
            }
        }

        #endregion
    }
}
