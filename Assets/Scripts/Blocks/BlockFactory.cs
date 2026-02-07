using UnityEngine;
using HexaMerge.Core;

namespace HexaMerge.Blocks
{
    /// <summary>
    /// 블록 생성 팩토리
    /// 블록 생성과 오브젝트 풀링을 담당합니다.
    /// </summary>
    public class BlockFactory : MonoBehaviour
    {
        #region 싱글톤

        private static BlockFactory _instance;
        public static BlockFactory Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<BlockFactory>();
                }
                return _instance;
            }
        }

        #endregion

        #region 설정

        [Header("프리팹")]
        [SerializeField] private GameObject _blockPrefab;

        [Header("블록 데이터")]
        [SerializeField] private BlockData[] _blockDataArray;

        [Header("오브젝트 풀")]
        [SerializeField] private int _poolSizePerType = 20;
        [SerializeField] private Transform _poolParent;

        #endregion

        #region 풀

        private BlockPool _pool;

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

            InitializePool();
        }

        #endregion

        #region 초기화

        private void InitializePool()
        {
            if (_poolParent == null)
            {
                GameObject poolObj = new GameObject("BlockPool");
                poolObj.transform.SetParent(transform);
                _poolParent = poolObj.transform;
            }

            _pool = new BlockPool(_blockPrefab, _poolParent, _poolSizePerType * BlockTypeExtensions.GetBlockTypeCount());
        }

        #endregion

        #region 블록 데이터

        /// <summary>
        /// 블록 타입에 해당하는 데이터를 반환합니다.
        /// </summary>
        public BlockData GetBlockData(BlockType type)
        {
            if (_blockDataArray == null || _blockDataArray.Length == 0)
            {
                return null;
            }

            foreach (var data in _blockDataArray)
            {
                if (data != null && data.blockType == type)
                {
                    return data;
                }
            }

            return null;
        }

        #endregion

        #region 블록 생성

        /// <summary>
        /// 지정된 타입의 블록을 생성합니다.
        /// </summary>
        public Block CreateBlock(BlockType type, Vector2Int gridPosition, Vector3 worldPosition, int level = 1)
        {
            Block block = _pool.Get();
            if (block == null)
            {
                Debug.LogError("Failed to create block from pool");
                return null;
            }

            BlockData data = GetBlockData(type);
            block.Initialize(type, level, data);
            block.SetPosition(gridPosition, worldPosition);
            block.gameObject.SetActive(true);

            return block;
        }

        /// <summary>
        /// 랜덤 블록을 생성합니다.
        /// </summary>
        public Block CreateRandomBlock(Vector2Int gridPosition, Vector3 worldPosition, int level = 1)
        {
            int typeCount = BlockTypeExtensions.GetBlockTypeCount();
            int randomIndex = Random.Range(0, typeCount);
            BlockType type = (BlockType)randomIndex;

            return CreateBlock(type, gridPosition, worldPosition, level);
        }

        /// <summary>
        /// 시드 기반 랜덤 블록을 생성합니다.
        /// </summary>
        public Block CreateBlockWithSeed(Vector2Int gridPosition, Vector3 worldPosition, SeededRandom random, int level = 1)
        {
            int typeCount = BlockTypeExtensions.GetBlockTypeCount();
            int randomIndex = random.Next(typeCount);
            BlockType type = (BlockType)randomIndex;

            return CreateBlock(type, gridPosition, worldPosition, level);
        }

        #endregion

        #region 블록 반환

        /// <summary>
        /// 블록을 풀에 반환합니다.
        /// </summary>
        public void ReturnBlock(Block block)
        {
            if (block == null) return;

            block.DestroyBlock();
            _pool.Return(block);
        }

        #endregion

        #region 풀 관리

        /// <summary>
        /// 풀을 미리 워밍업합니다.
        /// </summary>
        public void PrewarmPool(int countPerType)
        {
            _pool.Prewarm(countPerType * BlockTypeExtensions.GetBlockTypeCount());
        }

        /// <summary>
        /// 현재 풀 크기를 반환합니다.
        /// </summary>
        public int GetPoolSize()
        {
            return _pool?.GetAvailableCount() ?? 0;
        }

        #endregion
    }

    /// <summary>
    /// 블록 오브젝트 풀
    /// </summary>
    public class BlockPool
    {
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly System.Collections.Generic.Queue<Block> _available;
        private readonly System.Collections.Generic.List<Block> _all;

        public BlockPool(GameObject prefab, Transform parent, int initialSize)
        {
            _prefab = prefab;
            _parent = parent;
            _available = new System.Collections.Generic.Queue<Block>();
            _all = new System.Collections.Generic.List<Block>();

            Prewarm(initialSize);
        }

        /// <summary>
        /// 풀을 미리 채웁니다.
        /// </summary>
        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Block block = CreateNewBlock();
                block.gameObject.SetActive(false);
                _available.Enqueue(block);
            }
        }

        /// <summary>
        /// 풀에서 블록을 가져옵니다.
        /// </summary>
        public Block Get()
        {
            Block block;

            if (_available.Count > 0)
            {
                block = _available.Dequeue();
                block.Reset();
            }
            else
            {
                block = CreateNewBlock();
            }

            return block;
        }

        /// <summary>
        /// 블록을 풀에 반환합니다.
        /// </summary>
        public void Return(Block block)
        {
            if (block == null) return;

            block.gameObject.SetActive(false);
            _available.Enqueue(block);
        }

        /// <summary>
        /// 사용 가능한 블록 수를 반환합니다.
        /// </summary>
        public int GetAvailableCount()
        {
            return _available.Count;
        }

        private Block CreateNewBlock()
        {
            GameObject obj = Object.Instantiate(_prefab, _parent);
            Block block = obj.GetComponent<Block>();

            if (block == null)
            {
                block = obj.AddComponent<Block>();
            }

            _all.Add(block);
            return block;
        }
    }
}
