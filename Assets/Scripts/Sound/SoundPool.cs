using System.Collections.Generic;
using UnityEngine;

namespace HexaMerge.Sound
{
    /// <summary>
    /// AudioSource 풀링 시스템
    /// AudioSource 재사용을 통해 메모리와 성능을 최적화합니다.
    /// </summary>
    public class SoundPool : MonoBehaviour
    {
        #region 싱글톤

        private static SoundPool _instance;
        public static SoundPool Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SoundPool>();
                    if (_instance == null)
                    {
                        var go = new GameObject("SoundPool");
                        _instance = go.AddComponent<SoundPool>();
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("풀 설정")]
        [SerializeField] private int _initialPoolSize = 10;
        [SerializeField] private int _maxPoolSize = 30;
        [SerializeField] private bool _autoExpand = true;

        #endregion

        #region 상태

        private Queue<AudioSource> _availableSources;
        private List<AudioSource> _activeSources;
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
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        private void Update()
        {
            // 재생이 완료된 AudioSource 회수
            ReturnCompletedSources();
        }

        #endregion

        #region 초기화

        private void Initialize()
        {
            _availableSources = new Queue<AudioSource>();
            _activeSources = new List<AudioSource>();

            _poolContainer = new GameObject("AudioSourcePool").transform;
            _poolContainer.SetParent(transform);

            // 초기 풀 생성
            for (int i = 0; i < _initialPoolSize; i++)
            {
                CreateAudioSource();
            }
        }

        private AudioSource CreateAudioSource()
        {
            var go = new GameObject("PooledAudioSource");
            go.transform.SetParent(_poolContainer);

            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // 2D 사운드

            go.SetActive(false);
            _availableSources.Enqueue(source);

            return source;
        }

        #endregion

        #region 풀 관리

        /// <summary>
        /// 풀에서 AudioSource 가져오기
        /// </summary>
        public AudioSource GetAudioSource()
        {
            AudioSource source = null;

            if (_availableSources.Count > 0)
            {
                source = _availableSources.Dequeue();
            }
            else if (_autoExpand && (_activeSources.Count + _availableSources.Count) < _maxPoolSize)
            {
                source = CreateAudioSource();
                _availableSources.Dequeue(); // 방금 생성한 것 꺼내기
            }

            if (source != null)
            {
                source.gameObject.SetActive(true);
                _activeSources.Add(source);
            }

            return source;
        }

        /// <summary>
        /// AudioSource를 풀로 반환
        /// </summary>
        public void ReturnAudioSource(AudioSource source)
        {
            if (source == null) return;

            source.Stop();
            source.clip = null;
            source.pitch = 1f;
            source.volume = 1f;
            source.gameObject.SetActive(false);

            _activeSources.Remove(source);

            if (_availableSources.Count < _maxPoolSize)
            {
                _availableSources.Enqueue(source);
            }
            else
            {
                Destroy(source.gameObject);
            }
        }

        /// <summary>
        /// 재생 완료된 AudioSource 자동 회수
        /// </summary>
        private void ReturnCompletedSources()
        {
            for (int i = _activeSources.Count - 1; i >= 0; i--)
            {
                var source = _activeSources[i];
                if (source != null && !source.isPlaying)
                {
                    ReturnAudioSource(source);
                }
            }
        }

        #endregion

        #region 재생 편의 메서드

        /// <summary>
        /// 사운드를 한 번 재생 (자동 반환)
        /// </summary>
        /// <param name="clip">재생할 클립</param>
        /// <param name="volume">볼륨</param>
        /// <param name="pitch">피치</param>
        /// <returns>재생 중인 AudioSource (null 가능)</returns>
        public AudioSource PlayOneShot(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null) return null;

            var source = GetAudioSource();
            if (source == null) return null;

            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();

            return source;
        }

        /// <summary>
        /// 지연 후 사운드 재생
        /// </summary>
        public AudioSource PlayDelayed(AudioClip clip, float delay, float volume = 1f, float pitch = 1f)
        {
            if (clip == null) return null;

            var source = GetAudioSource();
            if (source == null) return null;

            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.PlayDelayed(delay);

            return source;
        }

        /// <summary>
        /// 특정 위치에서 3D 사운드 재생
        /// </summary>
        public AudioSource PlayAtPosition(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f)
        {
            if (clip == null) return null;

            var source = GetAudioSource();
            if (source == null) return null;

            source.transform.position = position;
            source.spatialBlend = 1f; // 3D
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();

            return source;
        }

        /// <summary>
        /// 랜덤 피치로 사운드 재생
        /// </summary>
        public AudioSource PlayWithRandomPitch(AudioClip clip, float volume = 1f, float minPitch = 0.9f, float maxPitch = 1.1f)
        {
            float randomPitch = Random.Range(minPitch, maxPitch);
            return PlayOneShot(clip, volume, randomPitch);
        }

        #endregion

        #region 상태 조회

        /// <summary>
        /// 사용 가능한 AudioSource 수
        /// </summary>
        public int AvailableCount => _availableSources?.Count ?? 0;

        /// <summary>
        /// 현재 활성 AudioSource 수
        /// </summary>
        public int ActiveCount => _activeSources?.Count ?? 0;

        /// <summary>
        /// 총 AudioSource 수
        /// </summary>
        public int TotalCount => AvailableCount + ActiveCount;

        #endregion

        #region 정리

        /// <summary>
        /// 모든 사운드 중지
        /// </summary>
        public void StopAll()
        {
            foreach (var source in _activeSources.ToArray())
            {
                ReturnAudioSource(source);
            }
        }

        /// <summary>
        /// 풀 정리
        /// </summary>
        public void ClearPool()
        {
            StopAll();

            while (_availableSources.Count > 0)
            {
                var source = _availableSources.Dequeue();
                if (source != null)
                {
                    Destroy(source.gameObject);
                }
            }
        }

        private void OnDestroy()
        {
            ClearPool();
        }

        #endregion
    }
}
