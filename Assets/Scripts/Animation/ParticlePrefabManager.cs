using System;
using System.Collections.Generic;
using UnityEngine;
using HexaMerge.Blocks;

namespace HexaMerge.Animation
{
    /// <summary>
    /// 파티클 프리팹 매니저
    /// 효과별 파티클 시스템 관리 및 생성
    /// </summary>
    public class ParticlePrefabManager : MonoBehaviour
    {
        #region 싱글톤

        private static ParticlePrefabManager _instance;
        public static ParticlePrefabManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ParticlePrefabManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("ParticlePrefabManager");
                        _instance = go.AddComponent<ParticlePrefabManager>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("파티클 프리팹")]
        [SerializeField] private ParticlePrefabData[] _particlePrefabs;

        [Header("기본 설정")]
        [SerializeField] private int _poolSizePerType = 5;

        #endregion

        #region 내부 변수

        private Dictionary<EffectType, Queue<ParticleSystem>> _particlePools;
        private Dictionary<EffectType, ParticlePrefabData> _prefabDataMap;
        private Transform _poolContainer;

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

        #endregion

        #region 초기화

        private void Initialize()
        {
            _particlePools = new Dictionary<EffectType, Queue<ParticleSystem>>();
            _prefabDataMap = new Dictionary<EffectType, ParticlePrefabData>();

            // 풀 컨테이너 생성
            var containerObj = new GameObject("ParticlePool");
            containerObj.transform.SetParent(transform);
            _poolContainer = containerObj.transform;

            // 프리팹 데이터 맵 구성
            if (_particlePrefabs != null)
            {
                foreach (var data in _particlePrefabs)
                {
                    _prefabDataMap[data.effectType] = data;
                }
            }

            // 기본 파티클 생성
            GenerateDefaultParticles();

            Debug.Log($"[ParticlePrefabManager] 초기화 완료 - {_particlePools.Count}개 효과 타입");
        }

        /// <summary>
        /// 기본 파티클 시스템 생성
        /// </summary>
        private void GenerateDefaultParticles()
        {
            foreach (EffectType effectType in Enum.GetValues(typeof(EffectType)))
            {
                if (!_particlePools.ContainsKey(effectType))
                {
                    _particlePools[effectType] = new Queue<ParticleSystem>();
                }

                // 풀에 미리 생성
                for (int i = 0; i < _poolSizePerType; i++)
                {
                    var ps = CreateParticleSystem(effectType);
                    if (ps != null)
                    {
                        ps.gameObject.SetActive(false);
                        _particlePools[effectType].Enqueue(ps);
                    }
                }
            }
        }

        #endregion

        #region 파티클 생성

        /// <summary>
        /// 효과 타입별 파티클 시스템 생성
        /// </summary>
        private ParticleSystem CreateParticleSystem(EffectType effectType)
        {
            // 프리팹이 있으면 사용
            if (_prefabDataMap.TryGetValue(effectType, out var data) && data.prefab != null)
            {
                var instance = Instantiate(data.prefab, _poolContainer);
                return instance.GetComponent<ParticleSystem>();
            }

            // 없으면 기본 파티클 생성
            return CreateDefaultParticle(effectType);
        }

        /// <summary>
        /// 기본 파티클 시스템 생성 (프리팹 없을 때)
        /// </summary>
        private ParticleSystem CreateDefaultParticle(EffectType effectType)
        {
            var go = new GameObject($"Particle_{effectType}");
            go.transform.SetParent(_poolContainer);

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            var emission = ps.emission;
            var shape = ps.shape;
            var colorOverLifetime = ps.colorOverLifetime;
            var sizeOverLifetime = ps.sizeOverLifetime;

            // 효과 타입별 설정
            switch (effectType)
            {
                case EffectType.Jelly:
                    ConfigureJellyParticle(ps);
                    break;

                case EffectType.Water:
                    ConfigureWaterParticle(ps);
                    break;

                case EffectType.Fire:
                    ConfigureFireParticle(ps);
                    break;

                case EffectType.MetalSpark:
                    ConfigureSparkParticle(ps);
                    break;

                case EffectType.ElectricSpark:
                    ConfigureElectricParticle(ps);
                    break;

                case EffectType.IceShatter:
                    ConfigureIceParticle(ps);
                    break;

                case EffectType.LightScatter:
                    ConfigureLightParticle(ps);
                    break;

                case EffectType.GemSparkle:
                    ConfigureGemParticle(ps);
                    break;

                default:
                    ConfigureDefaultParticle(ps);
                    break;
            }

            return ps;
        }

        #region 파티클 설정

        private void ConfigureDefaultParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.5f;
            main.startSpeed = 2f;
            main.startSize = 0.1f;
            main.maxParticles = 20;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });
            emission.rateOverTime = 0;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;
        }

        private void ConfigureJellyParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.3f;
            main.startSpeed = 1f;
            main.startSize = 0.15f;
            main.startColor = new Color(1f, 0.8f, 0.9f, 0.8f);
            main.maxParticles = 15;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 8) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.2f;

            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 1, 1, 0));
        }

        private void ConfigureWaterParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.6f;
            main.startSpeed = 3f;
            main.startSize = 0.08f;
            main.startColor = new Color(0.3f, 0.6f, 1f, 0.7f);
            main.gravityModifier = 1f;
            main.maxParticles = 30;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.15f;
        }

        private void ConfigureFireParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.4f;
            main.startSpeed = 2f;
            main.startSize = 0.12f;
            main.startColor = new Color(1f, 0.5f, 0.1f, 0.9f);
            main.gravityModifier = -0.5f;
            main.maxParticles = 25;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 30f;
            shape.radius = 0.1f;

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.yellow, 0), new GradientColorKey(Color.red, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }
            );
            colorOverLifetime.color = gradient;
        }

        private void ConfigureSparkParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.3f;
            main.startSpeed = 5f;
            main.startSize = 0.05f;
            main.startColor = new Color(1f, 0.9f, 0.3f, 1f);
            main.gravityModifier = 0.5f;
            main.maxParticles = 20;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.05f;

            var trails = ps.trails;
            trails.enabled = true;
            trails.lifetime = 0.1f;
            trails.widthOverTrail = 0.5f;
        }

        private void ConfigureElectricParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.2f;
            main.startSpeed = 8f;
            main.startSize = 0.03f;
            main.startColor = new Color(0.5f, 0.8f, 1f, 1f);
            main.maxParticles = 30;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;

            var trails = ps.trails;
            trails.enabled = true;
            trails.lifetime = 0.05f;
        }

        private void ConfigureIceParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.5f;
            main.startSpeed = 4f;
            main.startSize = 0.1f;
            main.startColor = new Color(0.8f, 0.95f, 1f, 0.9f);
            main.gravityModifier = 0.3f;
            main.maxParticles = 20;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;

            var rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = 180f;
        }

        private void ConfigureLightParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.4f;
            main.startSpeed = 3f;
            main.startSize = 0.08f;
            main.startColor = new Color(1f, 1f, 0.8f, 0.8f);
            main.maxParticles = 25;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;
        }

        private void ConfigureGemParticle(ParticleSystem ps)
        {
            var main = ps.main;
            main.startLifetime = 0.6f;
            main.startSpeed = 2f;
            main.startSize = 0.06f;
            main.startColor = new Color(0.9f, 0.3f, 0.9f, 0.9f);
            main.maxParticles = 20;

            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] {
                    new GradientColorKey(Color.magenta, 0),
                    new GradientColorKey(Color.cyan, 0.5f),
                    new GradientColorKey(Color.magenta, 1)
                },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }
            );
            colorOverLifetime.color = gradient;
        }

        #endregion

        #endregion

        #region 공개 메서드

        /// <summary>
        /// 파티클 가져오기
        /// </summary>
        public ParticleSystem GetParticle(EffectType effectType)
        {
            if (!_particlePools.ContainsKey(effectType))
            {
                _particlePools[effectType] = new Queue<ParticleSystem>();
            }

            var pool = _particlePools[effectType];

            if (pool.Count > 0)
            {
                return pool.Dequeue();
            }

            return CreateParticleSystem(effectType);
        }

        /// <summary>
        /// 파티클 반환
        /// </summary>
        public void ReturnParticle(ParticleSystem ps, EffectType effectType)
        {
            if (ps == null) return;

            ps.Stop();
            ps.Clear();
            ps.gameObject.SetActive(false);
            ps.transform.SetParent(_poolContainer);

            if (!_particlePools.ContainsKey(effectType))
            {
                _particlePools[effectType] = new Queue<ParticleSystem>();
            }

            _particlePools[effectType].Enqueue(ps);
        }

        /// <summary>
        /// 위치에서 파티클 재생
        /// </summary>
        public void PlayAt(EffectType effectType, Vector3 position, Color? color = null)
        {
            var ps = GetParticle(effectType);
            if (ps == null) return;

            ps.transform.position = position;
            ps.gameObject.SetActive(true);

            if (color.HasValue)
            {
                var main = ps.main;
                main.startColor = color.Value;
            }

            ps.Play();

            // 자동 반환
            StartCoroutine(ReturnAfterPlay(ps, effectType));
        }

        private System.Collections.IEnumerator ReturnAfterPlay(ParticleSystem ps, EffectType effectType)
        {
            yield return new WaitForSeconds(ps.main.startLifetime.constantMax + 0.1f);
            ReturnParticle(ps, effectType);
        }

        #endregion
    }

    /// <summary>
    /// 파티클 프리팹 데이터
    /// </summary>
    [Serializable]
    public class ParticlePrefabData
    {
        public EffectType effectType;
        public GameObject prefab;
        public Color defaultColor = Color.white;
    }
}
