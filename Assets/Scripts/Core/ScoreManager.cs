using UnityEngine;

namespace HexaMerge.Core
{
    /// <summary>
    /// 점수 관리자
    /// 점수 계산 및 배율 적용을 담당합니다.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        #region 싱글톤

        private static ScoreManager _instance;
        public static ScoreManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ScoreManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 배율

        private float _scoreMultiplier = 1f;

        /// <summary>
        /// 현재 점수 배율
        /// </summary>
        public float ScoreMultiplier => _scoreMultiplier;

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

        private void OnEnable()
        {
            GameEvents.OnGameRestarted += OnGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGameRestarted -= OnGameRestarted;
        }

        #endregion

        #region 점수 계산

        /// <summary>
        /// 병합 점수를 계산합니다.
        /// </summary>
        /// <param name="blockLevel">블록 레벨</param>
        /// <param name="mergeCount">병합된 블록 수</param>
        /// <returns>최종 점수</returns>
        public int CalculateMergeScore(int blockLevel, int mergeCount)
        {
            var settings = GameManager.Instance.Settings;
            int baseScore = settings.baseScore * blockLevel;
            int multiplier = settings.GetMergeMultiplier(mergeCount);
            int score = baseScore * multiplier;

            // 아이템 배율 적용
            score = Mathf.RoundToInt(score * _scoreMultiplier);

            return score;
        }

        /// <summary>
        /// 병합 후 점수를 추가합니다.
        /// </summary>
        /// <param name="blockLevel">블록 레벨</param>
        /// <param name="mergeCount">병합된 블록 수</param>
        public void AddMergeScore(int blockLevel, int mergeCount)
        {
            int score = CalculateMergeScore(blockLevel, mergeCount);
            GameManager.Instance.AddScore(score, 0); // 배율은 이미 적용됨
        }

        #endregion

        #region 배율 관리

        /// <summary>
        /// 점수 배율을 설정합니다.
        /// </summary>
        /// <param name="multiplier">배율</param>
        public void SetScoreMultiplier(float multiplier)
        {
            _scoreMultiplier = Mathf.Max(1f, multiplier);
        }

        /// <summary>
        /// 점수 배율에 추가합니다.
        /// </summary>
        /// <param name="bonus">추가 배율</param>
        public void AddScoreMultiplier(float bonus)
        {
            _scoreMultiplier += bonus;
        }

        /// <summary>
        /// 점수 배율을 초기화합니다.
        /// </summary>
        public void ResetScoreMultiplier()
        {
            _scoreMultiplier = 1f;
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameRestarted()
        {
            ResetScoreMultiplier();
        }

        #endregion
    }
}
