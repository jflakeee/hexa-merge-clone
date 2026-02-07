using System.Collections.Generic;
using UnityEngine;

namespace HexaMerge.Animation
{
    /// <summary>
    /// 파티클 시스템 풀
    /// 파티클 오브젝트의 생성/재사용을 관리합니다.
    /// </summary>
    public class ParticlePool : MonoBehaviour
    {
        #region 싱글톤

        private static ParticlePool _instance;
        public static ParticlePool Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ParticlePool>();
                    if (_instance == null)
                    {
                        var go = new GameObject("ParticlePool");
                        _instance = go.AddComponent<ParticlePool>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("풀 설정")]
        [SerializeField] private int _initialPoolSize = 10;
        [SerializeField] private int _maxPoolSize = 50;
        [SerializeField] private bool _autoExpand = true;

        #endregion

        #region 상태

        private Dictionary<GameObject, Queue<ParticleSystem>> _pools;
        private Dictionary<ParticleSystem, GameObject> _prefabLookup;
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
            _pools = new Dictionary<GameObject, Queue<ParticleSystem>>();
            _prefabLookup = new Dictionary<ParticleSystem, GameObject>();

            _poolContainer = new GameObject("ParticlePoolContainer").transform;
            _poolContainer.SetParent(transform);
        }

        #endregion

        #region 풀 관리

        /// <summary>
        /// 프리팹을 사용하여 풀 생성
        /// </summary>
        /// <param name="prefab">파티클 시스템 프리팹</param>
        /// <param name="initialSize">초기 풀 크기</param>
        public void CreatePool(GameObject prefab, int initialSize = -1)
        {
            if (prefab == null) return;
            if (_pools.ContainsKey(prefab)) return;

            int size = initialSize > 0 ? initialSize : _initialPoolSize;
            var queue = new Queue<ParticleSystem>();

            for (int i = 0; i < size; i++)
            {
                var ps = CreateParticleInstance(prefab);
                queue.Enqueue(ps);
            }

            _pools[prefab] = queue;
        }

        private ParticleSystem CreateParticleInstance(GameObject prefab)
        {
            var instance = Instantiate(prefab, _poolContainer);
            instance.SetActive(false);

            var ps = instance.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                _prefabLookup[ps] = prefab;
            }

            return ps;
        }

        #endregion

        #region 파티클 가져오기/반환

        /// <summary>
        /// 풀에서 파티클 시스템 가져오기
        /// </summary>
        /// <param name="prefab">파티클 프리팹</param>
        /// <returns>사용 가능한 파티클 시스템</returns>
        public ParticleSystem Get(GameObject prefab)
        {
            if (prefab == null) return null;

            if (!_pools.ContainsKey(prefab))
            {
                CreatePool(prefab);
            }

            var pool = _pools[prefab];

            if (pool.Count > 0)
            {
                var ps = pool.Dequeue();
                if (ps != null && ps.gameObject != null)
                {
                    ps.gameObject.SetActive(true);
                    return ps;
                }
            }

            // 풀이 비어있으면 새로 생성
            if (_autoExpand && GetTotalCount(prefab) < _maxPoolSize)
            {
                var newPs = CreateParticleInstance(prefab);
                newPs.gameObject.SetActive(true);
                return newPs;
            }

            return null;
        }

        /// <summary>
        /// 파티클 시스템을 풀로 반환
        /// </summary>
        /// <param name="ps">반환할 파티클 시스템</param>
        public void Return(ParticleSystem ps)
        {
            if (ps == null) return;

            if (!_prefabLookup.TryGetValue(ps, out GameObject prefab))
            {
                // 풀에서 관리되지 않는 파티클 시스템은 파괴
                Destroy(ps.gameObject);
                return;
            }

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.gameObject.SetActive(false);
            ps.transform.SetParent(_poolContainer);

            if (_pools.TryGetValue(prefab, out Queue<ParticleSystem> pool))
            {
                if (pool.Count < _maxPoolSize)
                {
                    pool.Enqueue(ps);
                }
                else
                {
                    _prefabLookup.Remove(ps);
                    Destroy(ps.gameObject);
                }
            }
        }

        /// <summary>
        /// 지정 시간 후 파티클 시스템을 풀로 반환
        /// </summary>
        public void ReturnDelayed(ParticleSystem ps, float delay)
        {
            if (ps == null) return;
            StartCoroutine(ReturnDelayedCoroutine(ps, delay));
        }

        private System.Collections.IEnumerator ReturnDelayedCoroutine(ParticleSystem ps, float delay)
        {
            yield return new WaitForSeconds(delay);
            Return(ps);
        }

        #endregion

        #region 편의 메서드

        /// <summary>
        /// 파티클을 가져와서 재생하고 자동 반환
        /// </summary>
        /// <param name="prefab">파티클 프리팹</param>
        /// <param name="position">재생 위치</param>
        /// <param name="rotation">회전</param>
        /// <returns>재생 중인 파티클 시스템</returns>
        public ParticleSystem PlayAndReturn(GameObject prefab, Vector3 position, Quaternion? rotation = null)
        {
            var ps = Get(prefab);
            if (ps == null) return null;

            ps.transform.position = position;
            ps.transform.rotation = rotation ?? Quaternion.identity;
            ps.Play();

            float duration = ps.main.duration + ps.main.startLifetime.constantMax;
            ReturnDelayed(ps, duration);

            return ps;
        }

        /// <summary>
        /// 특정 프리팹의 풀 크기 반환
        /// </summary>
        public int GetPoolCount(GameObject prefab)
        {
            if (prefab == null || !_pools.ContainsKey(prefab)) return 0;
            return _pools[prefab].Count;
        }

        /// <summary>
        /// 특정 프리팹의 총 인스턴스 수 반환 (활성+비활성)
        /// </summary>
        private int GetTotalCount(GameObject prefab)
        {
            int count = 0;
            foreach (var kvp in _prefabLookup)
            {
                if (kvp.Value == prefab) count++;
            }
            return count;
        }

        #endregion

        #region 정리

        /// <summary>
        /// 특정 프리팹의 풀 정리
        /// </summary>
        public void ClearPool(GameObject prefab)
        {
            if (prefab == null || !_pools.ContainsKey(prefab)) return;

            var pool = _pools[prefab];
            while (pool.Count > 0)
            {
                var ps = pool.Dequeue();
                if (ps != null)
                {
                    _prefabLookup.Remove(ps);
                    Destroy(ps.gameObject);
                }
            }
        }

        /// <summary>
        /// 모든 풀 정리
        /// </summary>
        public void ClearAllPools()
        {
            foreach (var prefab in new List<GameObject>(_pools.Keys))
            {
                ClearPool(prefab);
            }
            _pools.Clear();
            _prefabLookup.Clear();
        }

        private void OnDestroy()
        {
            ClearAllPools();
        }

        #endregion
    }

    /// <summary>
    /// 파티클 자동 반환 컴포넌트
    /// 파티클이 완료되면 자동으로 풀로 반환합니다.
    /// </summary>
    public class ParticleAutoReturn : MonoBehaviour
    {
        private ParticleSystem _particleSystem;
        private bool _isReturned;

        private void Awake()
        {
            _particleSystem = GetComponent<ParticleSystem>();
        }

        private void OnEnable()
        {
            _isReturned = false;
        }

        private void Update()
        {
            if (!_isReturned && _particleSystem != null && !_particleSystem.isPlaying)
            {
                _isReturned = true;
                ParticlePool.Instance.Return(_particleSystem);
            }
        }
    }
}
