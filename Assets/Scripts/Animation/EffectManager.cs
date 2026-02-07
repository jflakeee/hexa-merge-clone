using System;
using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Core;
using HexaMerge.Blocks;

namespace HexaMerge.Animation
{
    /// <summary>
    /// 효과 관리자
    /// 블록 타입별 시각 효과를 관리합니다.
    /// </summary>
    public class EffectManager : MonoBehaviour
    {
        #region 싱글톤

        private static EffectManager _instance;
        public static EffectManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<EffectManager>();
                }
                return _instance;
            }
        }

        #endregion

        #region 이벤트

        /// <summary>효과 재생 완료 이벤트</summary>
        public event Action<EffectType, Vector3> OnEffectComplete;

        #endregion

        #region 설정

        [Header("효과 프리팹")]
        [SerializeField] private GameObject _jellyEffectPrefab;
        [SerializeField] private GameObject _waterEffectPrefab;
        [SerializeField] private GameObject _fireEffectPrefab;
        [SerializeField] private GameObject _metalSparkPrefab;
        [SerializeField] private GameObject _electricSparkPrefab;
        [SerializeField] private GameObject _iceShatterPrefab;
        [SerializeField] private GameObject _lightScatterPrefab;
        [SerializeField] private GameObject _gemSparklePrefab;

        [Header("효과 설정")]
        [SerializeField] private float _defaultEffectDuration = 1f;
        [SerializeField] private int _maxEffectsPerType = 5;

        #endregion

        #region 상태

        private Dictionary<EffectType, Queue<GameObject>> _effectPools;
        private Dictionary<EffectType, GameObject> _effectPrefabs;
        private Transform _effectContainer;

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

            Initialize();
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

        #region 초기화

        private void Initialize()
        {
            // 효과 컨테이너 생성
            _effectContainer = new GameObject("EffectContainer").transform;
            _effectContainer.SetParent(transform);

            // 프리팹 매핑
            _effectPrefabs = new Dictionary<EffectType, GameObject>
            {
                { EffectType.Jelly, _jellyEffectPrefab },
                { EffectType.Water, _waterEffectPrefab },
                { EffectType.Fire, _fireEffectPrefab },
                { EffectType.MetalSpark, _metalSparkPrefab },
                { EffectType.ElectricSpark, _electricSparkPrefab },
                { EffectType.IceShatter, _iceShatterPrefab },
                { EffectType.LightScatter, _lightScatterPrefab },
                { EffectType.GemSparkle, _gemSparklePrefab }
            };

            // 풀 초기화
            _effectPools = new Dictionary<EffectType, Queue<GameObject>>();
            foreach (EffectType type in Enum.GetValues(typeof(EffectType)))
            {
                _effectPools[type] = new Queue<GameObject>();
            }
        }

        #endregion

        #region 효과 재생

        /// <summary>
        /// 지정된 효과 타입 재생
        /// </summary>
        /// <param name="type">효과 타입</param>
        /// <param name="position">재생 위치</param>
        /// <param name="duration">지속 시간 (0이면 기본값 사용)</param>
        public void PlayEffect(EffectType type, Vector3 position, float duration = 0f)
        {
            GameObject effectObj = GetEffectFromPool(type);
            if (effectObj == null) return;

            effectObj.transform.position = position;
            effectObj.SetActive(true);

            float actualDuration = duration > 0 ? duration : _defaultEffectDuration;

            // 파티클 시스템이 있으면 재생
            var particleSystem = effectObj.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.Play();
                actualDuration = particleSystem.main.duration;
            }

            // 지정 시간 후 풀로 반환
            StartCoroutine(ReturnToPoolAfterDelay(effectObj, type, actualDuration));
        }

        /// <summary>
        /// 블록 타입에 맞는 효과 재생
        /// </summary>
        /// <param name="blockType">블록 타입</param>
        /// <param name="position">재생 위치</param>
        public void PlayBlockEffect(BlockType blockType, Vector3 position)
        {
            EffectType effectType = GetEffectForBlock(blockType);
            PlayEffect(effectType, position);
        }

        /// <summary>
        /// 병합 효과 재생 (블록 타입 기반)
        /// </summary>
        public void PlayMergeEffect(Block block)
        {
            if (block == null) return;
            PlayBlockEffect(block.Type, block.transform.position);
        }

        /// <summary>
        /// 드롭 완료 효과 재생
        /// </summary>
        public void PlayDropEffect(Block block)
        {
            if (block == null) return;

            // 드롭은 항상 젤리 효과
            PlayEffect(EffectType.Jelly, block.transform.position);
        }

        #endregion

        #region 블록-효과 매핑

        /// <summary>
        /// 블록 타입에 맞는 효과 타입 반환
        /// </summary>
        public EffectType GetEffectForBlock(BlockType blockType)
        {
            switch (blockType)
            {
                case BlockType.Metal:
                    return EffectType.MetalSpark;
                case BlockType.Gem:
                    return EffectType.GemSparkle;
                case BlockType.Glass:
                    // 유리는 두 가지 효과 중 랜덤 또는 기본값
                    return UnityEngine.Random.value > 0.5f ? EffectType.LightScatter : EffectType.IceShatter;
                case BlockType.Water:
                    return EffectType.Water;
                case BlockType.Fire:
                    return EffectType.Fire;
                case BlockType.Gravel:
                case BlockType.Wood:
                case BlockType.Earth:
                default:
                    return EffectType.Jelly;
            }
        }

        /// <summary>
        /// 블록 타입에 맞는 모든 효과 타입 반환 (복수 효과 지원)
        /// </summary>
        public List<EffectType> GetAllEffectsForBlock(BlockType blockType)
        {
            var effects = new List<EffectType>();

            switch (blockType)
            {
                case BlockType.Metal:
                    effects.Add(EffectType.MetalSpark);
                    break;
                case BlockType.Gem:
                    effects.Add(EffectType.GemSparkle);
                    break;
                case BlockType.Glass:
                    effects.Add(EffectType.LightScatter);
                    effects.Add(EffectType.IceShatter);
                    break;
                case BlockType.Water:
                    effects.Add(EffectType.Water);
                    break;
                case BlockType.Fire:
                    effects.Add(EffectType.Fire);
                    break;
                default:
                    effects.Add(EffectType.Jelly);
                    break;
            }

            return effects;
        }

        #endregion

        #region 오브젝트 풀링

        private GameObject GetEffectFromPool(EffectType type)
        {
            var pool = _effectPools[type];

            if (pool.Count > 0)
            {
                return pool.Dequeue();
            }

            // 풀에 없으면 새로 생성
            return CreateEffect(type);
        }

        private GameObject CreateEffect(EffectType type)
        {
            if (!_effectPrefabs.TryGetValue(type, out GameObject prefab) || prefab == null)
            {
                // 프리팹이 없으면 기본 효과 오브젝트 생성
                return CreateDefaultEffect(type);
            }

            var effectObj = Instantiate(prefab, _effectContainer);
            effectObj.name = $"Effect_{type}";
            effectObj.SetActive(false);
            return effectObj;
        }

        private GameObject CreateDefaultEffect(EffectType type)
        {
            // 프리팹이 없을 때 기본 파티클 시스템 생성
            var effectObj = new GameObject($"Effect_{type}_Default");
            effectObj.transform.SetParent(_effectContainer);

            var ps = effectObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = _defaultEffectDuration;
            main.startLifetime = 0.5f;
            main.startSpeed = 2f;
            main.startSize = 0.2f;
            main.maxParticles = 20;

            // 타입별 색상 설정
            main.startColor = GetColorForEffect(type);

            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 10) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;

            effectObj.SetActive(false);
            return effectObj;
        }

        private Color GetColorForEffect(EffectType type)
        {
            switch (type)
            {
                case EffectType.Jelly:
                    return new Color(1f, 0.8f, 0.9f); // 연분홍
                case EffectType.Water:
                    return new Color(0.3f, 0.6f, 1f); // 파랑
                case EffectType.Fire:
                    return new Color(1f, 0.5f, 0.1f); // 주황
                case EffectType.MetalSpark:
                    return new Color(1f, 0.9f, 0.4f); // 금색
                case EffectType.ElectricSpark:
                    return new Color(0.5f, 0.8f, 1f); // 하늘색
                case EffectType.IceShatter:
                    return new Color(0.8f, 0.95f, 1f); // 얼음색
                case EffectType.LightScatter:
                    return new Color(1f, 1f, 0.9f); // 밝은 노랑
                case EffectType.GemSparkle:
                    return new Color(0.9f, 0.3f, 0.9f); // 보라
                default:
                    return Color.white;
            }
        }

        private System.Collections.IEnumerator ReturnToPoolAfterDelay(GameObject effectObj, EffectType type, float delay)
        {
            yield return new WaitForSeconds(delay);

            if (effectObj != null)
            {
                effectObj.SetActive(false);

                var pool = _effectPools[type];
                if (pool.Count < _maxEffectsPerType)
                {
                    pool.Enqueue(effectObj);
                }
                else
                {
                    Destroy(effectObj);
                }

                OnEffectComplete?.Invoke(type, effectObj.transform.position);
            }
        }

        #endregion

        #region 풀 관리

        /// <summary>
        /// 특정 효과 타입 프리로드
        /// </summary>
        public void PreloadEffect(EffectType type, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var effectObj = CreateEffect(type);
                _effectPools[type].Enqueue(effectObj);
            }
        }

        /// <summary>
        /// 모든 효과 타입 프리로드
        /// </summary>
        public void PreloadAllEffects(int countPerType = 3)
        {
            foreach (EffectType type in Enum.GetValues(typeof(EffectType)))
            {
                PreloadEffect(type, countPerType);
            }
        }

        /// <summary>
        /// 모든 효과 정리
        /// </summary>
        public void ClearAllEffects()
        {
            foreach (var pool in _effectPools.Values)
            {
                while (pool.Count > 0)
                {
                    var obj = pool.Dequeue();
                    if (obj != null)
                    {
                        Destroy(obj);
                    }
                }
            }
        }

        #endregion

        #region 이벤트 핸들러

        private void OnGameRestarted()
        {
            StopAllCoroutines();
            ClearAllEffects();
        }

        #endregion
    }
}
