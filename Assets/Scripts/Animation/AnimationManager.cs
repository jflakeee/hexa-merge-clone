using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Core;
using HexaMerge.Blocks;

namespace HexaMerge.Animation
{
    /// <summary>
    /// 애니메이션 관리자
    /// 블록의 드롭, 병합 애니메이션을 관리합니다.
    /// </summary>
    public class AnimationManager : MonoBehaviour
    {
        #region 싱글톤

        private static AnimationManager _instance;
        public static AnimationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<AnimationManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>드롭 애니메이션 완료 이벤트</summary>
        public event Action<Block> OnDropComplete;

        /// <summary>병합 애니메이션 완료 이벤트</summary>
        public event Action<Block, Block> OnMergeAnimationComplete;

        /// <summary>아래쪽 병합 중간 시점 (50%) 이벤트</summary>
        public event Action<Block, Block> OnBottomMergeMidpoint;

        #endregion

        #region 설정

        [Header("드롭 애니메이션")]
        [SerializeField] private float _dropDuration = 0.2f;
        [SerializeField] private EasingType _dropEasing = EasingType.Gravity;

        [Header("병합 애니메이션")]
        [SerializeField] private float _mergeDuration = 0.15f;
        [SerializeField] private EasingType _mergeEasing = EasingType.Cotton;

        [Header("효과")]
        [SerializeField] private EasingType _jellyEasing = EasingType.Jelly;
        [SerializeField] private float _jellyScale = 1.2f;
        [SerializeField] private float _jellyDuration = 0.1f;

        // 속도 제한 (0ms ~ 1000ms, 20ms 단위)
        private const float MIN_DURATION = 0f;
        private const float MAX_DURATION = 1f;
        private const float DURATION_STEP = 0.02f; // 20ms

        #endregion

        #region 속성

        /// <summary>드롭 애니메이션 시간 (초)</summary>
        public float DropDuration
        {
            get => _dropDuration;
            set => _dropDuration = ClampDuration(value);
        }

        /// <summary>병합 애니메이션 시간 (초)</summary>
        public float MergeDuration
        {
            get => _mergeDuration;
            set => _mergeDuration = ClampDuration(value);
        }

        /// <summary>드롭 애니메이션 시간 (밀리초)</summary>
        public int DropDurationMs
        {
            get => Mathf.RoundToInt(_dropDuration * 1000f);
            set => _dropDuration = ClampDuration(value / 1000f);
        }

        /// <summary>병합 애니메이션 시간 (밀리초)</summary>
        public int MergeDurationMs
        {
            get => Mathf.RoundToInt(_mergeDuration * 1000f);
            set => _mergeDuration = ClampDuration(value / 1000f);
        }

        #endregion

        #region 상태

        private Dictionary<Block, Coroutine> _activeAnimations;
        private bool _allowDropDuringMerge = false;

        /// <summary>병합 중 드롭 허용 여부</summary>
        public bool AllowDropDuringMerge
        {
            get => _allowDropDuringMerge;
            set => _allowDropDuringMerge = value;
        }

        /// <summary>현재 애니메이션 중인 블록 수</summary>
        public int ActiveAnimationCount => _activeAnimations?.Count ?? 0;

        /// <summary>애니메이션 진행 중 여부</summary>
        public bool IsAnimating => ActiveAnimationCount > 0;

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

            _activeAnimations = new Dictionary<Block, Coroutine>();
        }

        private void OnEnable()
        {
            GameEvents.OnGameRestarted += OnGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGameRestarted -= OnGameRestarted;
        }

        private void Start()
        {
            // 설정에서 값 로드
            LoadSettings();
        }

        #endregion

        #region 설정 로드

        private void LoadSettings()
        {
            var settings = GameManager.Instance?.Settings;
            if (settings != null)
            {
                _dropDuration = settings.dropDurationMs / 1000f;
                _mergeDuration = settings.mergeDurationMs / 1000f;
            }
        }

        private float ClampDuration(float duration)
        {
            // 20ms 단위로 반올림
            float clamped = Mathf.Clamp(duration, MIN_DURATION, MAX_DURATION);
            return Mathf.Round(clamped / DURATION_STEP) * DURATION_STEP;
        }

        #endregion

        #region 드롭 애니메이션

        /// <summary>
        /// 블록 드롭 애니메이션 재생
        /// </summary>
        /// <param name="block">대상 블록</param>
        /// <param name="targetPosition">목표 위치</param>
        /// <param name="easing">Easing 타입 (기본: Gravity)</param>
        /// <param name="onComplete">완료 콜백</param>
        /// <returns>코루틴</returns>
        public Coroutine PlayDropAnimation(Block block, Vector3 targetPosition, EasingType? easing = null, Action onComplete = null)
        {
            if (block == null) return null;

            // 이미 애니메이션 중인 경우 취소
            StopAnimation(block);

            var coroutine = StartCoroutine(DropAnimationCoroutine(
                block,
                targetPosition,
                easing ?? _dropEasing,
                onComplete
            ));

            _activeAnimations[block] = coroutine;
            return coroutine;
        }

        private IEnumerator DropAnimationCoroutine(Block block, Vector3 targetPosition, EasingType easing, Action onComplete)
        {
            if (block == null) yield break;

            Vector3 startPosition = block.transform.position;
            float elapsed = 0f;

            block.SetAnimating(true);

            while (elapsed < _dropDuration)
            {
                if (block == null) yield break;

                float t = elapsed / _dropDuration;
                float easedT = EasingFunctions.Evaluate(easing, t);

                block.transform.position = Vector3.Lerp(startPosition, targetPosition, easedT);

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (block != null)
            {
                block.transform.position = targetPosition;
                block.SetAnimating(false);

                _activeAnimations.Remove(block);

                OnDropComplete?.Invoke(block);
                onComplete?.Invoke();
            }
        }

        #endregion

        #region 병합 애니메이션

        /// <summary>
        /// 일반 병합 애니메이션 재생
        /// </summary>
        /// <param name="source">소스 블록 (남는 블록)</param>
        /// <param name="target">대상 블록 (사라지는 블록)</param>
        /// <param name="onComplete">완료 콜백</param>
        /// <returns>코루틴</returns>
        public Coroutine PlayMergeAnimation(Block source, Block target, Action onComplete = null)
        {
            if (source == null || target == null) return null;

            StopAnimation(source);
            StopAnimation(target);

            var coroutine = StartCoroutine(MergeAnimationCoroutine(source, target, onComplete));
            _activeAnimations[source] = coroutine;
            _activeAnimations[target] = coroutine;

            return coroutine;
        }

        private IEnumerator MergeAnimationCoroutine(Block source, Block target, Action onComplete)
        {
            if (source == null || target == null) yield break;

            Vector3 sourceStart = source.transform.position;
            Vector3 targetPos = target.transform.position;
            float elapsed = 0f;

            source.SetAnimating(true);
            target.SetAnimating(true);

            // 대상 블록으로 소스 블록이 이동
            while (elapsed < _mergeDuration)
            {
                if (source == null) yield break;

                float t = elapsed / _mergeDuration;
                float easedT = EasingFunctions.Evaluate(_mergeEasing, t);

                source.transform.position = Vector3.Lerp(sourceStart, targetPos, easedT);

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (source != null)
            {
                source.transform.position = targetPos;
                source.SetAnimating(false);
                _activeAnimations.Remove(source);
            }

            if (target != null)
            {
                target.SetAnimating(false);
                _activeAnimations.Remove(target);
            }

            // 젤리 효과 재생
            if (source != null)
            {
                yield return StartCoroutine(PlayJellyEffect(source));
            }

            OnMergeAnimationComplete?.Invoke(source, target);
            onComplete?.Invoke();
        }

        #endregion

        #region 아래쪽 병합 애니메이션

        /// <summary>
        /// 아래쪽 병합 애니메이션 재생
        /// 위쪽 블록: 중력으로 하강
        /// 아래쪽 블록: 자석으로 상승 (50%까지)
        /// </summary>
        /// <param name="topBlock">위쪽 블록 (남는 블록)</param>
        /// <param name="bottomBlock">아래쪽 블록 (사라지는 블록)</param>
        /// <param name="onComplete">완료 콜백</param>
        /// <returns>코루틴</returns>
        public Coroutine PlayBottomMergeAnimation(Block topBlock, Block bottomBlock, Action onComplete = null)
        {
            if (topBlock == null || bottomBlock == null) return null;

            StopAnimation(topBlock);
            StopAnimation(bottomBlock);

            var coroutine = StartCoroutine(BottomMergeAnimationCoroutine(topBlock, bottomBlock, onComplete));
            _activeAnimations[topBlock] = coroutine;
            _activeAnimations[bottomBlock] = coroutine;

            return coroutine;
        }

        private IEnumerator BottomMergeAnimationCoroutine(Block topBlock, Block bottomBlock, Action onComplete)
        {
            if (topBlock == null || bottomBlock == null) yield break;

            Vector3 topStart = topBlock.transform.position;
            Vector3 bottomStart = bottomBlock.transform.position;
            Vector3 targetPos = bottomStart; // 최종 목표는 아래쪽 블록 위치
            Vector3 meetingPoint = Vector3.Lerp(topStart, bottomStart, 0.5f);

            float elapsed = 0f;
            bool midpointReached = false;

            topBlock.SetAnimating(true);
            bottomBlock.SetAnimating(true);

            while (elapsed < _mergeDuration)
            {
                if (topBlock == null) yield break;

                float t = elapsed / _mergeDuration;

                // 위쪽 블록: 중력 easing으로 하강
                float topT = EasingFunctions.Gravity(t);
                topBlock.transform.position = Vector3.Lerp(topStart, targetPos, topT);

                // 아래쪽 블록: 자석 easing으로 상승 (50%까지만)
                if (bottomBlock != null && bottomBlock.gameObject.activeSelf)
                {
                    if (t < 0.5f)
                    {
                        float bottomT = EasingFunctions.Magnet(t * 2f); // 0~1로 정규화
                        bottomBlock.transform.position = Vector3.Lerp(bottomStart, meetingPoint, bottomT);
                    }
                    else if (!midpointReached)
                    {
                        // 50% 시점 도달 - 이벤트 발생 및 아래쪽 블록 제거
                        midpointReached = true;
                        OnBottomMergeMidpoint?.Invoke(topBlock, bottomBlock);

                        // 아래쪽 블록 제거
                        bottomBlock.SetAnimating(false);
                        _activeAnimations.Remove(bottomBlock);
                        // 실제 제거는 MergeManager에서 처리
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (topBlock != null)
            {
                topBlock.transform.position = targetPos;
                topBlock.SetAnimating(false);
                _activeAnimations.Remove(topBlock);

                // 젤리 효과 재생
                yield return StartCoroutine(PlayJellyEffect(topBlock));
            }

            OnMergeAnimationComplete?.Invoke(topBlock, bottomBlock);
            onComplete?.Invoke();
        }

        #endregion

        #region 젤리 효과

        /// <summary>
        /// 젤리 효과 재생 (스쿼시 & 스트레치)
        /// </summary>
        private IEnumerator PlayJellyEffect(Block block)
        {
            if (block == null) yield break;

            Vector3 originalScale = block.transform.localScale;
            float elapsed = 0f;

            // 스쿼시 (압축)
            while (elapsed < _jellyDuration * 0.5f)
            {
                if (block == null) yield break;

                float t = elapsed / (_jellyDuration * 0.5f);
                float scale = Mathf.Lerp(1f, 1f / _jellyScale, t);
                block.transform.localScale = new Vector3(
                    originalScale.x * _jellyScale,
                    originalScale.y * scale,
                    originalScale.z
                );

                elapsed += Time.deltaTime;
                yield return null;
            }

            elapsed = 0f;

            // 스트레치 (복원 with overshoot)
            while (elapsed < _jellyDuration * 0.5f)
            {
                if (block == null) yield break;

                float t = elapsed / (_jellyDuration * 0.5f);
                float easedT = EasingFunctions.Jelly(t);
                block.transform.localScale = Vector3.Lerp(
                    new Vector3(originalScale.x * _jellyScale, originalScale.y / _jellyScale, originalScale.z),
                    originalScale,
                    easedT
                );

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (block != null)
            {
                block.transform.localScale = originalScale;
            }
        }

        /// <summary>
        /// 블록에 젤리 효과 적용 (외부 호출용)
        /// </summary>
        public Coroutine ApplyJellyEffect(Block block)
        {
            if (block == null) return null;
            return StartCoroutine(PlayJellyEffect(block));
        }

        #endregion

        #region 애니메이션 제어

        /// <summary>
        /// 블록의 현재 애니메이션 중지
        /// </summary>
        public void StopAnimation(Block block)
        {
            if (block == null) return;

            if (_activeAnimations.TryGetValue(block, out Coroutine coroutine))
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                _activeAnimations.Remove(block);
                block.SetAnimating(false);
            }
        }

        /// <summary>
        /// 모든 애니메이션 중지
        /// </summary>
        public void StopAllAnimations()
        {
            foreach (var kvp in _activeAnimations)
            {
                if (kvp.Value != null)
                {
                    StopCoroutine(kvp.Value);
                }
                if (kvp.Key != null)
                {
                    kvp.Key.SetAnimating(false);
                }
            }
            _activeAnimations.Clear();
        }

        /// <summary>
        /// 블록이 현재 애니메이션 중인지 확인
        /// </summary>
        public bool IsBlockAnimating(Block block)
        {
            if (block == null) return false;
            return _activeAnimations.ContainsKey(block);
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameRestarted()
        {
            StopAllAnimations();
            LoadSettings();
        }

        #endregion
    }
}
