using System;

namespace HexaMerge.Core
{
    /// <summary>
    /// 시드 기반 난수 생성기
    /// 동일한 시드로 동일한 결과를 보장합니다.
    /// </summary>
    public class SeededRandom
    {
        private System.Random _random;
        private int _seed;

        /// <summary>
        /// 현재 시드 값
        /// </summary>
        public int Seed => _seed;

        /// <summary>
        /// 지정된 시드로 난수 생성기를 초기화합니다.
        /// </summary>
        /// <param name="seed">시드 값</param>
        public SeededRandom(int seed)
        {
            _seed = seed;
            _random = new System.Random(seed);
        }

        /// <summary>
        /// 시드를 재설정합니다.
        /// </summary>
        /// <param name="seed">새로운 시드 값</param>
        public void Reset(int seed)
        {
            _seed = seed;
            _random = new System.Random(seed);
        }

        /// <summary>
        /// 지정된 범위의 정수를 반환합니다.
        /// </summary>
        /// <param name="minInclusive">최소값 (포함)</param>
        /// <param name="maxExclusive">최대값 (미포함)</param>
        /// <returns>난수 정수</returns>
        public int Next(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }

        /// <summary>
        /// 0 이상 maxExclusive 미만의 정수를 반환합니다.
        /// </summary>
        /// <param name="maxExclusive">최대값 (미포함)</param>
        /// <returns>난수 정수</returns>
        public int Next(int maxExclusive)
        {
            return _random.Next(maxExclusive);
        }

        /// <summary>
        /// 0.0 이상 1.0 미만의 실수를 반환합니다.
        /// </summary>
        /// <returns>난수 실수</returns>
        public float NextFloat()
        {
            return (float)_random.NextDouble();
        }

        /// <summary>
        /// 지정된 범위의 실수를 반환합니다.
        /// </summary>
        /// <param name="min">최소값</param>
        /// <param name="max">최대값</param>
        /// <returns>난수 실수</returns>
        public float NextFloat(float min, float max)
        {
            return min + (max - min) * NextFloat();
        }

        /// <summary>
        /// 오늘 날짜 기반 일간 시드를 생성합니다.
        /// </summary>
        /// <returns>일간 시드 값</returns>
        public static int GetDailySeed()
        {
            DateTime today = DateTime.Today;
            return today.Year * 10000 + today.Month * 100 + today.Day;
        }

        /// <summary>
        /// 지정된 날짜 기반 시드를 생성합니다.
        /// </summary>
        /// <param name="date">날짜</param>
        /// <returns>시드 값</returns>
        public static int GetSeedFromDate(DateTime date)
        {
            return date.Year * 10000 + date.Month * 100 + date.Day;
        }
    }
}
