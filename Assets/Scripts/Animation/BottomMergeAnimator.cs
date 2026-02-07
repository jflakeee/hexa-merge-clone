using System.Collections;
using UnityEngine;
using HexaMerge.Blocks;
using HexaMerge.Merge;

namespace HexaMerge.Animation
{
    /// <summary>
    /// 아래쪽 병합 특수 애니메이션
    /// 중력 + 자석 효과, 50% 지점 겹침 처리
    /// </summary>
    public class BottomMergeAnimator : MonoBehaviour
    {
        #region 싱글톤

        private static BottomMergeAnimator _instance;
        public static BottomMergeAnimator Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<BottomMergeAnimator>();
                    if (_instance == null)
                    {
                        var go = new GameObject("BottomMergeAnimator");
                        _instance = go.AddComponent<BottomMergeAnimator>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("애니메이션 설정")]
        [SerializeField] private float _baseDuration = 0.3f;
        [SerializeField] private float _meetingPointRatio = 0.5f; // 두 블록이 만나는 지점 (0~1)
        [SerializeField] private float _overlapDuration = 0.1f; // 겹침 후 마무리 시간

        [Header("이징")]
        [SerializeField] private EasingType _topBlockEasing = EasingType.Gravity;
        [SerializeField] private EasingType _bottomBlockEasing = EasingType.Magnet;

        [Header("효과")]
        [SerializeField] private bool _enableParticles = true;
        [SerializeField] private bool _enableScreenShake = false;
        [SerializeField] private float _shakeIntensity = 0.1f;

        #endregion

        #region 상태

        private bool _isAnimating;
        public bool IsAnimating => _isAnimating;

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
        }

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 아래쪽 병합 애니메이션 실행
        /// </summary>
        /// <param name="info">병합 정보</param>
        /// <param name="onMeetingPoint">50% 지점 도달 콜백</param>
        /// <param name="onComplete">완료 콜백</param>
        public void PlayBottomMergeAnimation(BottomMergeInfo info,
            System.Action onMeetingPoint = null,
            System.Action onComplete = null)
        {
            if (info == null || info.TopBlock == null || info.BottomBlock == null)
            {
                onComplete?.Invoke();
                return;
            }

            StartCoroutine(BottomMergeAnimationCoroutine(info, onMeetingPoint, onComplete));
        }

        /// <summary>
        /// 애니메이션 중단
        /// </summary>
        public void StopAnimation()
        {
            StopAllCoroutines();
            _isAnimating = false;
        }

        #endregion

        #region 애니메이션 코루틴

        private IEnumerator BottomMergeAnimationCoroutine(BottomMergeInfo info,
            System.Action onMeetingPoint,
            System.Action onComplete)
        {
            _isAnimating = true;

            Block topBlock = info.TopBlock;
            Block bottomBlock = info.BottomBlock;

            Vector3 topStart = info.TopStartPosition;
            Vector3 bottomStart = info.BottomStartPosition;
            Vector3 meetingPoint = info.MeetingPoint;
            Vector3 targetPosition = info.TargetPosition;

            // 블록 애니메이션 상태 설정
            topBlock.SetAnimating(true);
            bottomBlock.SetAnimating(true);

            float meetingDuration = _baseDuration * _meetingPointRatio;
            float elapsed = 0f;

            // 1단계: 두 블록이 중간 지점까지 이동
            while (elapsed < meetingDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / meetingDuration);

                // 위쪽 블록: 중력 이징으로 아래로 이동
                float topT = EasingFunctions.Evaluate(_topBlockEasing, t);
                Vector3 topCurrentTarget = Vector3.Lerp(topStart, meetingPoint, 1f);
                topBlock.transform.position = Vector3.Lerp(topStart, topCurrentTarget, topT);

                // 아래쪽 블록: 자석 이징으로 위로 이동
                float bottomT = EasingFunctions.Evaluate(_bottomBlockEasing, t);
                Vector3 bottomCurrentTarget = Vector3.Lerp(bottomStart, meetingPoint, 1f);
                bottomBlock.transform.position = Vector3.Lerp(bottomStart, bottomCurrentTarget, bottomT);

                yield return null;
            }

            // 50% 지점 도달 - 겹침 시작
            onMeetingPoint?.Invoke();

            // 아래쪽 블록 페이드 아웃 시작
            var bottomRenderer = bottomBlock.GetComponent<SpriteRenderer>();
            Color originalColor = bottomRenderer != null ? bottomRenderer.color : Color.white;

            // 2단계: 겹침 처리 - 아래쪽 블록 페이드 아웃, 위쪽 블록 계속 하강
            elapsed = 0f;
            while (elapsed < _overlapDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _overlapDuration);

                // 위쪽 블록 계속 하강
                float topT = EasingFunctions.Evaluate(_topBlockEasing, t);
                topBlock.transform.position = Vector3.Lerp(meetingPoint, targetPosition, topT);

                // 아래쪽 블록 페이드 아웃
                if (bottomRenderer != null)
                {
                    float alpha = Mathf.Lerp(1f, 0f, t);
                    bottomRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                }

                // 아래쪽 블록 약간 축소
                float scale = Mathf.Lerp(1f, 0.5f, t);
                bottomBlock.transform.localScale = Vector3.one * scale;

                yield return null;
            }

            // 최종 위치 설정
            topBlock.transform.position = targetPosition;

            // 아래쪽 블록 완전히 숨김
            if (bottomRenderer != null)
            {
                bottomRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
            }
            bottomBlock.transform.localScale = Vector3.zero;

            // 효과
            if (_enableParticles)
            {
                PlayMergeEffect(targetPosition, topBlock.Type);
            }

            if (_enableScreenShake)
            {
                // TODO: 카메라 쉐이크 구현
            }

            // 위쪽 블록 젤리 효과
            yield return StartCoroutine(PlayJellyEffect(topBlock));

            // 애니메이션 상태 해제
            topBlock.SetAnimating(false);

            _isAnimating = false;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 젤리 효과 애니메이션
        /// </summary>
        private IEnumerator PlayJellyEffect(Block block)
        {
            if (block == null) yield break;

            float duration = 0.2f;
            float elapsed = 0f;
            Vector3 originalScale = Vector3.one;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                // 스쿼시 앤 스트레치
                float squash = 1f + Mathf.Sin(t * Mathf.PI * 2f) * 0.2f * (1f - t);
                float stretch = 1f - Mathf.Sin(t * Mathf.PI * 2f) * 0.1f * (1f - t);

                block.transform.localScale = new Vector3(
                    originalScale.x * stretch,
                    originalScale.y * squash,
                    originalScale.z
                );

                yield return null;
            }

            block.transform.localScale = originalScale;
        }

        /// <summary>
        /// 병합 효과 재생
        /// </summary>
        private void PlayMergeEffect(Vector3 position, BlockType blockType)
        {
            var effectManager = EffectManager.Instance;
            if (effectManager != null)
            {
                effectManager.PlayMergeEffect(position, blockType);
            }
        }

        #endregion

        #region 설정 메서드

        /// <summary>
        /// 애니메이션 속도 설정
        /// </summary>
        public void SetDuration(float duration)
        {
            _baseDuration = Mathf.Max(0.1f, duration);
        }

        /// <summary>
        /// 만남 지점 비율 설정
        /// </summary>
        public void SetMeetingPointRatio(float ratio)
        {
            _meetingPointRatio = Mathf.Clamp01(ratio);
        }

        #endregion
    }
}
