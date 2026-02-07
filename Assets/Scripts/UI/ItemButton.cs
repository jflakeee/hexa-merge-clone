using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace HexaMerge.UI
{
    /// <summary>
    /// 아이템 버튼 컴포넌트
    /// </summary>
    public class ItemButton : MonoBehaviour
    {
        #region UI 참조

        [Header("UI 요소")]
        [SerializeField] private Button _button;
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField] private GameObject _countBadge;
        [SerializeField] private Image _cooldownOverlay;
        [SerializeField] private GameObject _lockedOverlay;

        [Header("상태 색상")]
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        [SerializeField] private Color _highlightColor = Color.yellow;

        #endregion

        #region 이벤트

        /// <summary>버튼 클릭 이벤트</summary>
        public event Action OnClicked;

        #endregion

        #region 속성

        /// <summary>아이템 인덱스</summary>
        public int ItemIndex { get; set; }

        /// <summary>아이템 수량</summary>
        public int Count { get; private set; }

        /// <summary>활성화 여부</summary>
        public bool IsInteractable => _button != null && _button.interactable;

        #endregion

        #region 상태

        private bool _isOnCooldown;
        private float _cooldownRemaining;
        private float _cooldownDuration;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }

            if (_button != null)
            {
                _button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(HandleClick);
            }
        }

        private void Update()
        {
            if (_isOnCooldown)
            {
                UpdateCooldown();
            }
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 아이콘 설정
        /// </summary>
        public void SetIcon(Sprite icon)
        {
            if (_iconImage != null)
            {
                _iconImage.sprite = icon;
                _iconImage.enabled = icon != null;
            }
        }

        /// <summary>
        /// 수량 설정
        /// </summary>
        public void SetCount(int count)
        {
            Count = count;

            if (_countText != null)
            {
                _countText.text = count > 0 ? count.ToString() : "";
            }

            if (_countBadge != null)
            {
                _countBadge.SetActive(count > 0);
            }

            // 수량이 0이면 비활성화
            UpdateInteractable();
        }

        /// <summary>
        /// 상호작용 가능 여부 설정
        /// </summary>
        /// <param name="interactable">활성화 여부</param>
        /// <param name="ignoreCount">수량 무시 여부 (기본: false)</param>
        public void SetInteractable(bool interactable, bool ignoreCount = false)
        {
            if (_button != null)
            {
                bool canInteract = interactable && !_isOnCooldown;
                if (!ignoreCount)
                {
                    canInteract = canInteract && Count > 0;
                }
                _button.interactable = canInteract;
            }

            UpdateVisualState();
        }

        /// <summary>
        /// 잠금 상태 설정
        /// </summary>
        public void SetLocked(bool locked)
        {
            if (_lockedOverlay != null)
            {
                _lockedOverlay.SetActive(locked);
            }

            if (locked)
            {
                SetInteractable(false);
            }
        }

        /// <summary>
        /// 쿨다운 시작
        /// </summary>
        public void StartCooldown(float duration)
        {
            _isOnCooldown = true;
            _cooldownDuration = duration;
            _cooldownRemaining = duration;

            UpdateInteractable();
            UpdateCooldownVisual();
        }

        /// <summary>
        /// 쿨다운 취소
        /// </summary>
        public void CancelCooldown()
        {
            _isOnCooldown = false;
            _cooldownRemaining = 0f;

            if (_cooldownOverlay != null)
            {
                _cooldownOverlay.fillAmount = 0f;
            }

            UpdateInteractable();
        }

        /// <summary>
        /// 하이라이트 설정
        /// </summary>
        public void SetHighlight(bool highlight)
        {
            if (_iconImage != null)
            {
                _iconImage.color = highlight ? _highlightColor : _normalColor;
            }
        }

        /// <summary>
        /// 리셋
        /// </summary>
        public void Reset()
        {
            Count = 0;
            _isOnCooldown = false;
            _cooldownRemaining = 0f;

            SetCount(0);
            CancelCooldown();
            SetLocked(false);
            SetHighlight(false);
        }

        #endregion

        #region 내부 메서드

        private void HandleClick()
        {
            if (!_isOnCooldown && Count > 0)
            {
                OnClicked?.Invoke();
            }
        }

        private void UpdateCooldown()
        {
            _cooldownRemaining -= Time.deltaTime;

            if (_cooldownRemaining <= 0f)
            {
                CancelCooldown();
            }
            else
            {
                UpdateCooldownVisual();
            }
        }

        private void UpdateCooldownVisual()
        {
            if (_cooldownOverlay != null && _cooldownDuration > 0f)
            {
                _cooldownOverlay.fillAmount = _cooldownRemaining / _cooldownDuration;
            }
        }

        private void UpdateInteractable()
        {
            if (_button != null)
            {
                _button.interactable = !_isOnCooldown && Count > 0;
            }

            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            if (_iconImage != null)
            {
                _iconImage.color = IsInteractable ? _normalColor : _disabledColor;
            }
        }

        #endregion
    }
}
