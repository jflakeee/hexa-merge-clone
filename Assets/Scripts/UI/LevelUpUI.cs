using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using HexaMerge.Core;

namespace HexaMerge.UI
{
    /// <summary>
    /// 레벨업 선택 화면 UI
    /// 뱀서라이크 스타일 아이템 선택
    /// </summary>
    public class LevelUpUI : BaseUI
    {
        #region UI 참조

        [Header("헤더")]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _levelText;

        [Header("아이템 카드")]
        [SerializeField] private ItemCard[] _itemCards;
        [SerializeField] private int _maxCards = 3;

        [Header("버튼")]
        [SerializeField] private Button _skipButton;
        [SerializeField] private Button _rerollButton;
        [SerializeField] private TextMeshProUGUI _rerollCostText;

        [Header("애니메이션")]
        [SerializeField] private float _cardShowDelay = 0.1f;

        #endregion

        #region 이벤트

        /// <summary>아이템 선택 이벤트</summary>
        public event Action<int> OnItemSelected;

        /// <summary>건너뛰기 이벤트</summary>
        public event Action OnSkipped;

        /// <summary>리롤 이벤트</summary>
        public event Action OnRerolled;

        #endregion

        #region 상태

        private List<object> _currentItems;
        private int _rerollCost = 50;

        #endregion

        #region 초기화

        protected override void Initialize()
        {
            base.Initialize();

            // 버튼 이벤트 연결
            if (_skipButton != null)
                _skipButton.onClick.AddListener(OnSkipClicked);

            if (_rerollButton != null)
                _rerollButton.onClick.AddListener(OnRerollClicked);

            // 아이템 카드 이벤트 연결
            if (_itemCards != null)
            {
                for (int i = 0; i < _itemCards.Length; i++)
                {
                    int index = i;
                    if (_itemCards[i] != null)
                    {
                        _itemCards[i].OnSelected += () => OnCardSelected(index);
                    }
                }
            }
        }

        protected override void Cleanup()
        {
            base.Cleanup();

            if (_skipButton != null)
                _skipButton.onClick.RemoveListener(OnSkipClicked);

            if (_rerollButton != null)
                _rerollButton.onClick.RemoveListener(OnRerollClicked);
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 아이템 목록 표시
        /// </summary>
        /// <param name="items">선택 가능한 아이템 목록 (최대 3개)</param>
        public void ShowItems(List<object> items)
        {
            _currentItems = items ?? new List<object>();

            // 모든 카드 숨기기
            HideAllCards();

            // 아이템 카드 표시
            int cardCount = Mathf.Min(_currentItems.Count, _maxCards);

            for (int i = 0; i < cardCount; i++)
            {
                if (_itemCards != null && i < _itemCards.Length && _itemCards[i] != null)
                {
                    _itemCards[i].SetItem(_currentItems[i]);
                    _itemCards[i].gameObject.SetActive(true);
                }
            }

            // 리롤 비용 표시
            UpdateRerollCost();
        }

        /// <summary>
        /// 레벨 표시
        /// </summary>
        public void SetLevel(int level)
        {
            if (_levelText != null)
            {
                _levelText.text = $"Level {level}";
            }
        }

        /// <summary>
        /// 리롤 비용 설정
        /// </summary>
        public void SetRerollCost(int cost)
        {
            _rerollCost = cost;
            UpdateRerollCost();
        }

        #endregion

        #region 표시/숨김

        protected override void OnShow()
        {
            base.OnShow();

            // 타임스케일 0 (게임 일시정지)
            Time.timeScale = 0f;

            // 카드 순차 등장 애니메이션
            StartCoroutine(ShowCardsSequentially());
        }

        protected override void OnHide()
        {
            base.OnHide();

            // 타임스케일 복원
            Time.timeScale = 1f;
        }

        private System.Collections.IEnumerator ShowCardsSequentially()
        {
            if (_itemCards == null) yield break;

            for (int i = 0; i < _itemCards.Length; i++)
            {
                if (_itemCards[i] != null && _itemCards[i].gameObject.activeSelf)
                {
                    _itemCards[i].PlayShowAnimation();
                    yield return new WaitForSecondsRealtime(_cardShowDelay);
                }
            }
        }

        private void HideAllCards()
        {
            if (_itemCards == null) return;

            foreach (var card in _itemCards)
            {
                if (card != null)
                {
                    card.gameObject.SetActive(false);
                }
            }
        }

        #endregion

        #region 이벤트 핸들러

        private void OnCardSelected(int index)
        {
            PlayButtonSound();

            if (_currentItems != null && index >= 0 && index < _currentItems.Count)
            {
                OnItemSelected?.Invoke(index);
                Hide();
            }
        }

        private void OnSkipClicked()
        {
            PlayButtonSound();
            OnSkipped?.Invoke();
            Hide();
        }

        private void OnRerollClicked()
        {
            PlayButtonSound();

            // 비용 확인 (Progression 모듈과 연동)
            // 임시로 항상 허용
            OnRerolled?.Invoke();
        }

        private void PlayButtonSound()
        {
            var soundManager = FindObjectOfType<Sound.SoundManager>();
            if (soundManager != null)
            {
                soundManager.PlayButtonClick();
            }
        }

        #endregion

        #region 유틸리티

        private void UpdateRerollCost()
        {
            if (_rerollCostText != null)
            {
                _rerollCostText.text = $"Reroll ({_rerollCost})";
            }
        }

        #endregion
    }

    /// <summary>
    /// 아이템 카드 컴포넌트
    /// </summary>
    [Serializable]
    public class ItemCard : MonoBehaviour
    {
        [Header("UI 요소")]
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Button _selectButton;
        [SerializeField] private Image _rarityBorder;

        [Header("희귀도 색상")]
        [SerializeField] private Color _commonColor = Color.gray;
        [SerializeField] private Color _rareColor = Color.blue;
        [SerializeField] private Color _epicColor = new Color(0.5f, 0f, 0.5f);
        [SerializeField] private Color _legendaryColor = new Color(1f, 0.8f, 0f);

        /// <summary>선택 이벤트</summary>
        public event Action OnSelected;

        private object _item;

        private void Awake()
        {
            if (_selectButton != null)
            {
                _selectButton.onClick.AddListener(() => OnSelected?.Invoke());
            }
        }

        private void OnDestroy()
        {
            if (_selectButton != null)
            {
                _selectButton.onClick.RemoveAllListeners();
            }
        }

        /// <summary>
        /// 아이템 설정
        /// </summary>
        public void SetItem(object item)
        {
            _item = item;

            // 아이템 정보 표시 (Progression 모듈의 Item 클래스와 연동)
            // 임시로 기본값 표시
            if (_nameText != null)
                _nameText.text = item?.ToString() ?? "Unknown Item";

            if (_descriptionText != null)
                _descriptionText.text = "Item description goes here.";

            if (_levelText != null)
                _levelText.text = "Lv.1";

            // 희귀도에 따른 테두리 색상
            SetRarity(0); // 기본: Common
        }

        /// <summary>
        /// 희귀도 설정
        /// </summary>
        /// <param name="rarity">0: Common, 1: Rare, 2: Epic, 3: Legendary</param>
        public void SetRarity(int rarity)
        {
            if (_rarityBorder == null) return;

            switch (rarity)
            {
                case 0:
                    _rarityBorder.color = _commonColor;
                    break;
                case 1:
                    _rarityBorder.color = _rareColor;
                    break;
                case 2:
                    _rarityBorder.color = _epicColor;
                    break;
                case 3:
                    _rarityBorder.color = _legendaryColor;
                    break;
            }
        }

        /// <summary>
        /// 등장 애니메이션 재생
        /// </summary>
        public void PlayShowAnimation()
        {
            StartCoroutine(ShowAnimation());
        }

        private System.Collections.IEnumerator ShowAnimation()
        {
            transform.localScale = Vector3.zero;

            float elapsed = 0f;
            float duration = 0.2f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                // Elastic ease out
                t = Mathf.Sin(-13f * (t + 1f) * Mathf.PI / 2f) * Mathf.Pow(2f, -10f * t) + 1f;
                transform.localScale = Vector3.one * t;
                yield return null;
            }

            transform.localScale = Vector3.one;
        }
    }
}
