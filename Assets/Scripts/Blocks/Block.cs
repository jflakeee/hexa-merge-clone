using System;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Blocks
{
    /// <summary>
    /// 블록 컴포넌트
    /// 개별 블록의 상태와 동작을 관리합니다.
    /// </summary>
    public class Block : MonoBehaviour
    {
        #region 이벤트

        /// <summary>레벨 변경 이벤트</summary>
        public event Action<int> OnLevelChanged;

        /// <summary>타입 변경 이벤트</summary>
        public event Action<BlockType> OnTypeChanged;

        #endregion

        #region 속성

        [SerializeField] private BlockData _data;

        private BlockType _type;
        private int _level = 1;
        private Vector2Int _gridPosition;
        private bool _isAnimating;
        private bool _isMarkedForDestroy;

        /// <summary>블록 타입</summary>
        public BlockType Type => _type;

        /// <summary>블록 레벨</summary>
        public int Level => _level;

        /// <summary>그리드 위치</summary>
        public Vector2Int GridPosition
        {
            get => _gridPosition;
            set => _gridPosition = value;
        }

        /// <summary>애니메이션 진행 중 여부</summary>
        public bool IsAnimating
        {
            get => _isAnimating;
            set => _isAnimating = value;
        }

        /// <summary>제거 예정 여부</summary>
        public bool IsMarkedForDestroy => _isMarkedForDestroy;

        /// <summary>블록 데이터</summary>
        public BlockData Data => _data;

        #endregion

        #region 컴포넌트 참조

        private SpriteRenderer _spriteRenderer;
        private Collider2D _collider;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();
        }

        #endregion

        #region 초기화

        /// <summary>
        /// 블록을 초기화합니다.
        /// </summary>
        /// <param name="type">블록 타입</param>
        /// <param name="level">블록 레벨</param>
        /// <param name="data">블록 데이터</param>
        public void Initialize(BlockType type, int level = 1, BlockData data = null)
        {
            bool typeChanged = _type != type;
            bool levelChanged = _level != level;

            _type = type;
            _level = Mathf.Max(1, level);
            _data = data;
            _isAnimating = false;
            _isMarkedForDestroy = false;

            UpdateVisual();

            // 이벤트 발생
            if (typeChanged)
            {
                OnTypeChanged?.Invoke(_type);
            }
            if (levelChanged)
            {
                OnLevelChanged?.Invoke(_level);
            }
        }

        /// <summary>
        /// 블록을 지정된 위치에 배치합니다.
        /// </summary>
        /// <param name="gridPos">그리드 위치</param>
        /// <param name="worldPos">월드 위치</param>
        public void SetPosition(Vector2Int gridPos, Vector3 worldPos)
        {
            _gridPosition = gridPos;
            transform.position = worldPos;
        }

        /// <summary>
        /// 블록을 리셋합니다. (오브젝트 풀 재사용용)
        /// </summary>
        public void Reset()
        {
            _level = 1;
            _gridPosition = Vector2Int.zero;
            _isAnimating = false;
            _isMarkedForDestroy = false;
            gameObject.SetActive(true);

            if (_collider != null)
            {
                _collider.enabled = true;
            }
        }

        #endregion

        #region 비주얼

        /// <summary>
        /// 블록 비주얼을 업데이트합니다.
        /// </summary>
        public void UpdateVisual()
        {
            if (_spriteRenderer == null) return;

            if (_data != null)
            {
                _spriteRenderer.sprite = _data.GetSpriteForLevel(_level);
                _spriteRenderer.color = _data.primaryColor;

                if (_data.material != null)
                {
                    _spriteRenderer.material = _data.material;
                }
            }

            // 레벨에 따른 스케일 조정 (선택적)
            float scale = 1f + (_level - 1) * 0.05f;
            transform.localScale = Vector3.one * scale;
        }

        /// <summary>
        /// 블록 색상을 설정합니다.
        /// </summary>
        public void SetColor(Color color)
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = color;
            }
        }

        /// <summary>
        /// 블록 투명도를 설정합니다.
        /// </summary>
        public void SetAlpha(float alpha)
        {
            if (_spriteRenderer != null)
            {
                Color color = _spriteRenderer.color;
                color.a = alpha;
                _spriteRenderer.color = color;
            }
        }

        #endregion

        #region 병합

        /// <summary>
        /// 다른 블록과 병합 가능 여부를 확인합니다.
        /// </summary>
        public bool CanMergeWith(Block other)
        {
            if (other == null) return false;
            if (other == this) return false;
            if (_isMarkedForDestroy || other._isMarkedForDestroy) return false;

            return _type == other._type && _level == other._level;
        }

        /// <summary>
        /// 블록 레벨을 올립니다.
        /// </summary>
        public void LevelUp()
        {
            _level++;
            UpdateVisual();

            // 이벤트 발생
            OnLevelChanged?.Invoke(_level);
        }

        /// <summary>
        /// 블록 타입을 변경합니다.
        /// </summary>
        public void SetType(BlockType type)
        {
            if (_type != type)
            {
                _type = type;
                UpdateVisual();
                OnTypeChanged?.Invoke(_type);
            }
        }

        /// <summary>
        /// 블록 레벨을 설정합니다.
        /// </summary>
        public void SetLevel(int level)
        {
            level = Mathf.Max(1, level);
            if (_level != level)
            {
                _level = level;
                UpdateVisual();
                OnLevelChanged?.Invoke(_level);
            }
        }

        /// <summary>
        /// 블록을 제거 예정으로 표시합니다.
        /// </summary>
        public void MarkForDestroy()
        {
            _isMarkedForDestroy = true;

            if (_collider != null)
            {
                _collider.enabled = false;
            }
        }

        /// <summary>
        /// 블록을 제거합니다.
        /// </summary>
        public void DestroyBlock()
        {
            _isMarkedForDestroy = true;
            gameObject.SetActive(false);

            // 이벤트 발생
            GameEvents.TriggerBlockRemoved(_gridPosition);
        }

        #endregion

        #region 애니메이션

        /// <summary>
        /// 애니메이션 상태를 설정합니다.
        /// </summary>
        /// <param name="animating">애니메이션 진행 여부</param>
        public void SetAnimating(bool animating)
        {
            _isAnimating = animating;
        }

        #endregion

        #region 충돌 (선택적)

        private void OnMouseDown()
        {
            // 클릭 처리 (필요 시 구현)
        }

        #endregion
    }
}
