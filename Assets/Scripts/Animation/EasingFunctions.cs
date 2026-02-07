using UnityEngine;

namespace HexaMerge.Animation
{
    /// <summary>
    /// Easing 함수 모음
    /// 5가지 이징 함수를 제공합니다.
    /// </summary>
    public static class EasingFunctions
    {
        #region 핵심 Easing 함수

        /// <summary>
        /// 중력 easing - 점점 가속 (t^2)
        /// 블록 드롭에 사용
        /// </summary>
        /// <param name="t">진행률 (0~1)</param>
        /// <returns>이징된 값</returns>
        public static float Gravity(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t;
        }

        /// <summary>
        /// 자석 easing - 끌려오는 느낌 (1 - (1-t)^3)
        /// 아래쪽 병합 시 아래 블록의 상승에 사용
        /// </summary>
        /// <param name="t">진행률 (0~1)</param>
        /// <returns>이징된 값</returns>
        public static float Magnet(float t)
        {
            t = Mathf.Clamp01(t);
            float oneMinusT = 1f - t;
            return 1f - (oneMinusT * oneMinusT * oneMinusT);
        }

        /// <summary>
        /// 솜 easing - 부드러운 감속 (Smooth)
        /// 일반 이동에 사용
        /// </summary>
        /// <param name="t">진행률 (0~1)</param>
        /// <returns>이징된 값</returns>
        public static float Cotton(float t)
        {
            t = Mathf.Clamp01(t);
            // Smoothstep 기반
            return t * t * (3f - 2f * t);
        }

        /// <summary>
        /// 금속 easing - 빠르고 단단함 (Linear with slight acceleration)
        /// 금속 블록에 사용
        /// </summary>
        /// <param name="t">진행률 (0~1)</param>
        /// <returns>이징된 값</returns>
        public static float Metal(float t)
        {
            t = Mathf.Clamp01(t);
            // 빠른 시작, 단단한 끝
            return Mathf.Sqrt(t);
        }

        /// <summary>
        /// 젤리 easing - 탄성 바운스 (Overshoot)
        /// 병합 완료 시 사용
        /// </summary>
        /// <param name="t">진행률 (0~1)</param>
        /// <returns>이징된 값 (1을 초과했다 돌아옴)</returns>
        public static float Jelly(float t)
        {
            t = Mathf.Clamp01(t);
            // Back easing with overshoot
            const float overshoot = 1.70158f;
            float tMinus1 = t - 1f;
            return tMinus1 * tMinus1 * ((overshoot + 1f) * tMinus1 + overshoot) + 1f;
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// Easing 타입에 따른 값 계산
        /// </summary>
        /// <param name="type">Easing 타입</param>
        /// <param name="t">진행률 (0~1)</param>
        /// <returns>이징된 값</returns>
        public static float Evaluate(EasingType type, float t)
        {
            switch (type)
            {
                case EasingType.Gravity:
                    return Gravity(t);
                case EasingType.Magnet:
                    return Magnet(t);
                case EasingType.Cotton:
                    return Cotton(t);
                case EasingType.Metal:
                    return Metal(t);
                case EasingType.Jelly:
                    return Jelly(t);
                default:
                    return t; // Linear
            }
        }

        /// <summary>
        /// 두 값 사이를 Easing으로 보간
        /// </summary>
        public static float LerpWithEasing(float from, float to, float t, EasingType type)
        {
            float easedT = Evaluate(type, t);
            return Mathf.Lerp(from, to, easedT);
        }

        /// <summary>
        /// 두 벡터 사이를 Easing으로 보간
        /// </summary>
        public static Vector3 LerpWithEasing(Vector3 from, Vector3 to, float t, EasingType type)
        {
            float easedT = Evaluate(type, t);
            return Vector3.Lerp(from, to, easedT);
        }

        #endregion

        #region 추가 Easing (확장용)

        /// <summary>
        /// Ease In Quad
        /// </summary>
        public static float EaseInQuad(float t) => t * t;

        /// <summary>
        /// Ease Out Quad
        /// </summary>
        public static float EaseOutQuad(float t) => 1f - (1f - t) * (1f - t);

        /// <summary>
        /// Ease In Out Quad
        /// </summary>
        public static float EaseInOutQuad(float t)
        {
            return t < 0.5f
                ? 2f * t * t
                : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
        }

        /// <summary>
        /// Ease In Cubic
        /// </summary>
        public static float EaseInCubic(float t) => t * t * t;

        /// <summary>
        /// Ease Out Cubic
        /// </summary>
        public static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);

        /// <summary>
        /// Ease In Out Cubic
        /// </summary>
        public static float EaseInOutCubic(float t)
        {
            return t < 0.5f
                ? 4f * t * t * t
                : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
        }

        /// <summary>
        /// Bounce Out
        /// </summary>
        public static float BounceOut(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;

            if (t < 1f / d1)
            {
                return n1 * t * t;
            }
            else if (t < 2f / d1)
            {
                return n1 * (t -= 1.5f / d1) * t + 0.75f;
            }
            else if (t < 2.5f / d1)
            {
                return n1 * (t -= 2.25f / d1) * t + 0.9375f;
            }
            else
            {
                return n1 * (t -= 2.625f / d1) * t + 0.984375f;
            }
        }

        /// <summary>
        /// Elastic Out
        /// </summary>
        public static float ElasticOut(float t)
        {
            const float c4 = (2f * Mathf.PI) / 3f;

            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;

            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
        }

        #endregion
    }
}
