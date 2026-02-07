using UnityEngine;

namespace HexaMerge.UI
{
    /// <summary>
    /// UI 기본 클래스
    /// 모든 UI 컴포넌트의 공통 기능을 제공합니다.
    /// </summary>
    public abstract class BaseUI : MonoBehaviour
    {
        #region 설정

        [Header("기본 설정")]
        [SerializeField] protected GameObject _rootPanel;
        [SerializeField] protected bool _useAnimation = true;
        [SerializeField] protected float _animationDuration = 0.2f;

        #endregion

        #region 상태

        /// <summary>UI가 현재 표시되어 있는지</summary>
        public bool IsVisible { get; protected set; }

        /// <summary>루트 패널</summary>
        protected GameObject RootPanel => _rootPanel != null ? _rootPanel : gameObject;

        #endregion

        #region Unity 생명주기

        protected virtual void Awake()
        {
            if (_rootPanel == null)
            {
                _rootPanel = gameObject;
            }
        }

        protected virtual void Start()
        {
            Initialize();
        }

        protected virtual void OnDestroy()
        {
            Cleanup();
        }

        #endregion

        #region 초기화

        /// <summary>
        /// UI 초기화 (Override 가능)
        /// </summary>
        protected virtual void Initialize()
        {
        }

        /// <summary>
        /// UI 정리 (Override 가능)
        /// </summary>
        protected virtual void Cleanup()
        {
        }

        #endregion

        #region 표시/숨김

        /// <summary>
        /// UI 표시
        /// </summary>
        public virtual void Show()
        {
            IsVisible = true;
            RootPanel.SetActive(true);

            if (_useAnimation)
            {
                PlayShowAnimation();
            }

            OnShow();
        }

        /// <summary>
        /// UI 숨김
        /// </summary>
        public virtual void Hide()
        {
            IsVisible = false;

            if (_useAnimation)
            {
                PlayHideAnimation();
            }
            else
            {
                RootPanel.SetActive(false);
            }

            OnHide();
        }

        /// <summary>
        /// UI 토글
        /// </summary>
        public virtual void Toggle()
        {
            if (IsVisible)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        /// <summary>
        /// 표시 시 호출 (Override 가능)
        /// </summary>
        protected virtual void OnShow()
        {
        }

        /// <summary>
        /// 숨김 시 호출 (Override 가능)
        /// </summary>
        protected virtual void OnHide()
        {
        }

        #endregion

        #region 애니메이션

        /// <summary>
        /// 표시 애니메이션 재생
        /// </summary>
        protected virtual void PlayShowAnimation()
        {
            // 기본: 스케일 애니메이션
            StartCoroutine(ScaleAnimation(Vector3.zero, Vector3.one, _animationDuration));
        }

        /// <summary>
        /// 숨김 애니메이션 재생
        /// </summary>
        protected virtual void PlayHideAnimation()
        {
            // 기본: 스케일 애니메이션 후 비활성화
            StartCoroutine(ScaleAnimationThenHide(Vector3.one, Vector3.zero, _animationDuration));
        }

        private System.Collections.IEnumerator ScaleAnimation(Vector3 from, Vector3 to, float duration)
        {
            RootPanel.transform.localScale = from;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                // Ease out
                t = 1f - (1f - t) * (1f - t);
                RootPanel.transform.localScale = Vector3.Lerp(from, to, t);
                yield return null;
            }

            RootPanel.transform.localScale = to;
        }

        private System.Collections.IEnumerator ScaleAnimationThenHide(Vector3 from, Vector3 to, float duration)
        {
            yield return ScaleAnimation(from, to, duration);
            RootPanel.SetActive(false);
            RootPanel.transform.localScale = Vector3.one; // 리셋
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// CanvasGroup 알파 설정
        /// </summary>
        protected void SetCanvasGroupAlpha(CanvasGroup canvasGroup, float alpha)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
                canvasGroup.interactable = alpha > 0.5f;
                canvasGroup.blocksRaycasts = alpha > 0.5f;
            }
        }

        #endregion
    }
}
