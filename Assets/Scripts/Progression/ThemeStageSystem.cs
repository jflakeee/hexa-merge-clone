using System;
using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Progression
{
    /// <summary>
    /// 테마 단계 시스템
    /// 17단계 비주얼 테마 및 특수 효과 관리
    /// </summary>
    public class ThemeStageSystem : MonoBehaviour
    {
        #region 싱글톤

        private static ThemeStageSystem _instance;
        public static ThemeStageSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ThemeStageSystem>();
                    if (_instance == null)
                    {
                        var go = new GameObject("ThemeStageSystem");
                        _instance = go.AddComponent<ThemeStageSystem>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        public const int MAX_STAGES = 17;

        #endregion

        #region 설정

        [Header("테마 데이터")]
        [SerializeField] private ThemeStageData _stageData;

        [Header("전환 설정")]
        [SerializeField] private float _transitionDuration = 1f;
        [SerializeField] private bool _smoothTransition = true;

        #endregion

        #region 이벤트

        /// <summary>단계 변경 이벤트</summary>
        public event Action<int, ThemeStage> OnStageChanged;

        /// <summary>전환 시작 이벤트</summary>
        public event Action<int, int> OnTransitionStarted; // (from, to)

        /// <summary>전환 완료 이벤트</summary>
        public event Action<int> OnTransitionCompleted;

        #endregion

        #region 속성

        /// <summary>현재 단계</summary>
        public int CurrentStageIndex { get; private set; } = 0;

        /// <summary>현재 테마</summary>
        public ThemeStage CurrentStage => GetStage(CurrentStageIndex);

        /// <summary>전환 중 여부</summary>
        public bool IsTransitioning { get; private set; }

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

            InitializeDefaultStages();
        }

        private void OnEnable()
        {
            GameEvents.OnLevelUp += OnLevelUp;
            GameEvents.OnGameRestarted += OnGameRestarted;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelUp -= OnLevelUp;
            GameEvents.OnGameRestarted -= OnGameRestarted;
        }

        #endregion

        #region 초기화

        private void InitializeDefaultStages()
        {
            if (_stageData != null && _stageData.stages != null && _stageData.stages.Length > 0)
            {
                return;
            }

            // 기본 테마 단계 생성
            _stageData = ScriptableObject.CreateInstance<ThemeStageData>();
            _stageData.stages = CreateDefaultStages();

            Debug.Log($"[ThemeStageSystem] 기본 {MAX_STAGES}단계 테마 초기화 완료");
        }

        private ThemeStage[] CreateDefaultStages()
        {
            var stages = new ThemeStage[MAX_STAGES];

            // 각 단계별 테마 정의
            stages[0] = new ThemeStage
            {
                stageIndex = 0,
                stageName = "시작",
                requiredLevel = 1,
                backgroundColor = new Color(0.1f, 0.1f, 0.18f),
                gridColor = new Color(0.2f, 0.2f, 0.3f),
                accentColor = new Color(0.4f, 0.4f, 0.6f),
                particleIntensity = 1f,
                screenEffectIntensity = 0f
            };

            stages[1] = new ThemeStage
            {
                stageIndex = 1,
                stageName = "새벽",
                requiredLevel = 5,
                backgroundColor = new Color(0.15f, 0.1f, 0.2f),
                gridColor = new Color(0.25f, 0.2f, 0.35f),
                accentColor = new Color(0.5f, 0.3f, 0.6f),
                particleIntensity = 1.2f,
                screenEffectIntensity = 0.1f
            };

            stages[2] = new ThemeStage
            {
                stageIndex = 2,
                stageName = "아침",
                requiredLevel = 10,
                backgroundColor = new Color(0.2f, 0.15f, 0.1f),
                gridColor = new Color(0.3f, 0.25f, 0.2f),
                accentColor = new Color(1f, 0.7f, 0.3f),
                particleIntensity = 1.3f,
                screenEffectIntensity = 0.15f
            };

            stages[3] = new ThemeStage
            {
                stageIndex = 3,
                stageName = "정오",
                requiredLevel = 15,
                backgroundColor = new Color(0.15f, 0.2f, 0.25f),
                gridColor = new Color(0.25f, 0.35f, 0.4f),
                accentColor = new Color(0.3f, 0.8f, 1f),
                particleIntensity = 1.4f,
                screenEffectIntensity = 0.2f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Shimmer
            };

            stages[4] = new ThemeStage
            {
                stageIndex = 4,
                stageName = "오후",
                requiredLevel = 20,
                backgroundColor = new Color(0.25f, 0.15f, 0.1f),
                gridColor = new Color(0.4f, 0.25f, 0.15f),
                accentColor = new Color(1f, 0.5f, 0.2f),
                particleIntensity = 1.5f,
                screenEffectIntensity = 0.25f
            };

            stages[5] = new ThemeStage
            {
                stageIndex = 5,
                stageName = "석양",
                requiredLevel = 25,
                backgroundColor = new Color(0.3f, 0.1f, 0.15f),
                gridColor = new Color(0.45f, 0.2f, 0.25f),
                accentColor = new Color(1f, 0.3f, 0.4f),
                particleIntensity = 1.6f,
                screenEffectIntensity = 0.3f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Glow
            };

            stages[6] = new ThemeStage
            {
                stageIndex = 6,
                stageName = "황혼",
                requiredLevel = 30,
                backgroundColor = new Color(0.15f, 0.1f, 0.2f),
                gridColor = new Color(0.25f, 0.15f, 0.35f),
                accentColor = new Color(0.6f, 0.3f, 0.8f),
                particleIntensity = 1.7f,
                screenEffectIntensity = 0.35f
            };

            stages[7] = new ThemeStage
            {
                stageIndex = 7,
                stageName = "밤",
                requiredLevel = 35,
                backgroundColor = new Color(0.05f, 0.05f, 0.15f),
                gridColor = new Color(0.1f, 0.1f, 0.25f),
                accentColor = new Color(0.3f, 0.3f, 0.8f),
                particleIntensity = 1.8f,
                screenEffectIntensity = 0.4f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Stars
            };

            stages[8] = new ThemeStage
            {
                stageIndex = 8,
                stageName = "심야",
                requiredLevel = 40,
                backgroundColor = new Color(0.02f, 0.02f, 0.08f),
                gridColor = new Color(0.05f, 0.05f, 0.15f),
                accentColor = new Color(0.2f, 0.2f, 0.6f),
                particleIntensity = 2f,
                screenEffectIntensity = 0.45f
            };

            stages[9] = new ThemeStage
            {
                stageIndex = 9,
                stageName = "우주",
                requiredLevel = 45,
                backgroundColor = new Color(0.01f, 0.01f, 0.03f),
                gridColor = new Color(0.05f, 0.02f, 0.1f),
                accentColor = new Color(0.5f, 0.2f, 1f),
                particleIntensity = 2.2f,
                screenEffectIntensity = 0.5f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Nebula
            };

            stages[10] = new ThemeStage
            {
                stageIndex = 10,
                stageName = "성운",
                requiredLevel = 50,
                backgroundColor = new Color(0.1f, 0.02f, 0.15f),
                gridColor = new Color(0.2f, 0.05f, 0.25f),
                accentColor = new Color(1f, 0.3f, 0.8f),
                particleIntensity = 2.4f,
                screenEffectIntensity = 0.55f
            };

            stages[11] = new ThemeStage
            {
                stageIndex = 11,
                stageName = "블랙홀",
                requiredLevel = 55,
                backgroundColor = Color.black,
                gridColor = new Color(0.1f, 0.05f, 0.15f),
                accentColor = new Color(0.8f, 0.2f, 1f),
                particleIntensity = 2.6f,
                screenEffectIntensity = 0.6f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Vortex
            };

            stages[12] = new ThemeStage
            {
                stageIndex = 12,
                stageName = "초신성",
                requiredLevel = 60,
                backgroundColor = new Color(0.05f, 0.02f, 0.02f),
                gridColor = new Color(0.15f, 0.05f, 0.05f),
                accentColor = new Color(1f, 0.8f, 0.2f),
                particleIntensity = 2.8f,
                screenEffectIntensity = 0.65f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Explosion
            };

            stages[13] = new ThemeStage
            {
                stageIndex = 13,
                stageName = "백색왜성",
                requiredLevel = 65,
                backgroundColor = new Color(0.1f, 0.1f, 0.12f),
                gridColor = new Color(0.2f, 0.2f, 0.25f),
                accentColor = Color.white,
                particleIntensity = 3f,
                screenEffectIntensity = 0.7f
            };

            stages[14] = new ThemeStage
            {
                stageIndex = 14,
                stageName = "퀘이사",
                requiredLevel = 70,
                backgroundColor = new Color(0.02f, 0.05f, 0.1f),
                gridColor = new Color(0.05f, 0.1f, 0.2f),
                accentColor = new Color(0.3f, 0.8f, 1f),
                particleIntensity = 3.2f,
                screenEffectIntensity = 0.75f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Beam
            };

            stages[15] = new ThemeStage
            {
                stageIndex = 15,
                stageName = "다중우주",
                requiredLevel = 80,
                backgroundColor = new Color(0.05f, 0.02f, 0.08f),
                gridColor = new Color(0.1f, 0.05f, 0.15f),
                accentColor = new Color(0.8f, 0.5f, 1f),
                particleIntensity = 3.5f,
                screenEffectIntensity = 0.8f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Portal
            };

            stages[16] = new ThemeStage
            {
                stageIndex = 16,
                stageName = "무한",
                requiredLevel = 100,
                backgroundColor = Color.black,
                gridColor = new Color(0.1f, 0.1f, 0.1f),
                accentColor = new Color(1f, 0.9f, 0.5f),
                particleIntensity = 4f,
                screenEffectIntensity = 1f,
                hasSpecialEffect = true,
                specialEffectType = SpecialEffectType.Transcendence
            };

            return stages;
        }

        #endregion

        #region 단계 관리

        /// <summary>
        /// 단계 가져오기
        /// </summary>
        public ThemeStage GetStage(int index)
        {
            if (_stageData == null || _stageData.stages == null)
                return null;

            index = Mathf.Clamp(index, 0, _stageData.stages.Length - 1);
            return _stageData.stages[index];
        }

        /// <summary>
        /// 레벨에 해당하는 단계 인덱스 가져오기
        /// </summary>
        public int GetStageIndexForLevel(int level)
        {
            if (_stageData == null || _stageData.stages == null)
                return 0;

            int stageIndex = 0;
            for (int i = 0; i < _stageData.stages.Length; i++)
            {
                if (level >= _stageData.stages[i].requiredLevel)
                {
                    stageIndex = i;
                }
            }

            return stageIndex;
        }

        /// <summary>
        /// 단계 변경
        /// </summary>
        public void SetStage(int stageIndex)
        {
            stageIndex = Mathf.Clamp(stageIndex, 0, MAX_STAGES - 1);

            if (stageIndex == CurrentStageIndex) return;

            int previousStage = CurrentStageIndex;
            CurrentStageIndex = stageIndex;

            var stage = GetStage(stageIndex);
            OnStageChanged?.Invoke(stageIndex, stage);

            if (_smoothTransition)
            {
                StartCoroutine(TransitionToStage(previousStage, stageIndex));
            }
            else
            {
                ApplyStageImmediate(stage);
            }

            Debug.Log($"[ThemeStageSystem] 단계 변경: {previousStage} -> {stageIndex} ({stage?.stageName})");
        }

        /// <summary>
        /// 다음 단계로 진행
        /// </summary>
        public void AdvanceToNextStage()
        {
            if (CurrentStageIndex < MAX_STAGES - 1)
            {
                SetStage(CurrentStageIndex + 1);
            }
        }

        #endregion

        #region 전환

        private System.Collections.IEnumerator TransitionToStage(int from, int to)
        {
            IsTransitioning = true;
            OnTransitionStarted?.Invoke(from, to);

            var fromStage = GetStage(from);
            var toStage = GetStage(to);

            float elapsed = 0f;

            while (elapsed < _transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _transitionDuration;
                t = Mathf.SmoothStep(0f, 1f, t);

                ApplyStageLerp(fromStage, toStage, t);

                yield return null;
            }

            ApplyStageImmediate(toStage);

            IsTransitioning = false;
            OnTransitionCompleted?.Invoke(to);
        }

        private void ApplyStageLerp(ThemeStage from, ThemeStage to, float t)
        {
            if (from == null || to == null) return;

            // 배경색 보간
            Color bgColor = Color.Lerp(from.backgroundColor, to.backgroundColor, t);
            Camera.main.backgroundColor = bgColor;

            // TODO: 그리드 색상, 파티클 강도 등 적용
        }

        private void ApplyStageImmediate(ThemeStage stage)
        {
            if (stage == null) return;

            // 배경색 적용
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = stage.backgroundColor;
            }

            // 특수 효과 적용
            if (stage.hasSpecialEffect)
            {
                ApplySpecialEffect(stage.specialEffectType);
            }
        }

        private void ApplySpecialEffect(SpecialEffectType effectType)
        {
            Debug.Log($"[ThemeStageSystem] 특수 효과 적용: {effectType}");
            // TODO: 각 효과 타입별 구현
        }

        #endregion

        #region 이벤트 핸들러

        private void OnLevelUp(int newLevel)
        {
            int targetStage = GetStageIndexForLevel(newLevel);
            if (targetStage != CurrentStageIndex)
            {
                SetStage(targetStage);
            }
        }

        private void OnGameRestarted()
        {
            SetStage(0);
        }

        #endregion
    }

    /// <summary>
    /// 테마 단계 데이터 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "ThemeStageData", menuName = "HexaMerge/Theme Stage Data")]
    public class ThemeStageData : ScriptableObject
    {
        public ThemeStage[] stages;
    }

    /// <summary>
    /// 개별 테마 단계 정보
    /// </summary>
    [Serializable]
    public class ThemeStage
    {
        [Header("기본 정보")]
        public int stageIndex;
        public string stageName;
        public int requiredLevel;

        [Header("색상")]
        public Color backgroundColor;
        public Color gridColor;
        public Color accentColor;

        [Header("효과 강도")]
        [Range(0f, 5f)]
        public float particleIntensity = 1f;
        [Range(0f, 1f)]
        public float screenEffectIntensity = 0f;

        [Header("특수 효과")]
        public bool hasSpecialEffect;
        public SpecialEffectType specialEffectType;

        [Header("사운드")]
        public AudioClip ambientSound;
        public float ambientVolume = 0.5f;
    }

    /// <summary>
    /// 특수 효과 타입
    /// </summary>
    public enum SpecialEffectType
    {
        None,
        Shimmer,      // 반짝임
        Glow,         // 글로우
        Stars,        // 별
        Nebula,       // 성운
        Vortex,       // 소용돌이
        Explosion,    // 폭발
        Beam,         // 빔
        Portal,       // 포탈
        Transcendence // 초월
    }
}
