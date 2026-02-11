using System.Collections;
using UnityEngine;
using HexaMerge.Core;
using HexaMerge.Blocks;
using HexaMerge.Merge;
using HexaMerge.Animation;
using HexaMerge.Sound;
using HexaMerge.Progression;
using HexaMerge.SaveSystem;
using HexaMerge.Network;
using HexaMerge.UI;

/// <summary>
/// 게임 플레이 루프 컨트롤러
/// Assembly-CSharp에 배치하여 Core/Blocks/Merge/UI 양쪽 어셈블리를 참조합니다.
/// 블록 드롭, 병합 검사, 게임오버 판정 등 핵심 게임플레이 로직을 담당합니다.
/// </summary>
public class GameplayController : MonoBehaviour
{
    #region 상태

    private BlockType _nextBlockType;
    private bool _canDrop = true;
    private bool _isInitialized;
    private GridRenderer _gridRenderer;
    private MergeManager _mergeManager;
    private BlockFactory _blockFactory;
    private AnimationManager _animationManager;
    private EffectManager _effectManager;
    private SoundManager _soundManager;
    private ProgressionManager _progressionManager;
    private SaveManager _saveManager;
    private Camera _mainCamera;

    // 플레이 시간 추적
    private float _playStartTime;

    // 다음 블록 미리보기용
    private int _dropColumn = -1;

    #endregion

    #region 설정

    private int _gridWidth = 7;
    private int _gridHeight = 9;

    // 초기 블록 생성 행 수
    private const int INITIAL_BLOCK_ROWS = 2;

    // 드롭에 사용할 블록 타입 수 제한 (초반에는 적은 종류)
    private int _activeBlockTypeCount = 4;

    // 블록 타입 수 증가 점수 임계값
    private static readonly int[] TYPE_UNLOCK_THRESHOLDS = { 0, 100, 300, 600, 1000 };

    // 총 블록 드롭 카운트 (진행도 추적)
    private int _totalDropCount;

    // 통계 추적
    private int _maxCombo;
    private int _totalMerges;

    // 웨이브 스폰
    private int _totalMergesForWave;
    private const int WAVE_MERGE_THRESHOLD = 5;
    private bool _isSpawningWave;

    #endregion

    #region Unity 생명주기

    private void OnEnable()
    {
        GameEvents.OnGameStarted += OnGameStarted;
        GameEvents.OnGameRestarted += OnGameRestarted;
        GameEvents.OnGameOver += OnGameOver;
        GameEvents.OnScoreChanged += OnScoreChanged;
        GameEvents.OnComboChanged += OnComboChangedHandler;
        GameEvents.OnItemUsed += OnItemUsedHandler;
        GameEvents.OnBlockRemoved += OnBlockRemovedHandler;
    }

    private void OnDisable()
    {
        GameEvents.OnGameStarted -= OnGameStarted;
        GameEvents.OnGameRestarted -= OnGameRestarted;
        GameEvents.OnGameOver -= OnGameOver;
        GameEvents.OnScoreChanged -= OnScoreChanged;
        GameEvents.OnComboChanged -= OnComboChangedHandler;
        GameEvents.OnItemUsed -= OnItemUsedHandler;
        GameEvents.OnBlockRemoved -= OnBlockRemovedHandler;

        if (_mergeManager != null)
        {
            _mergeManager.OnMergeStarted -= OnMergeStartedHandler;
            _mergeManager.OnMergeComplete -= OnMergeCompleteHandler;
        }

        if (_progressionManager != null)
        {
            _progressionManager.OnItemAcquired -= OnItemEffectChanged;
            _progressionManager.OnItemUpgraded -= OnItemEffectChanged;
        }
    }

    private void Start()
    {
        _mainCamera = Camera.main;
        _gridRenderer = GridRenderer.Instance;
        _mergeManager = MergeManager.Instance;
        _blockFactory = BlockFactory.Instance;
        _animationManager = AnimationManager.Instance;
        _effectManager = EffectManager.Instance;
        _soundManager = SoundManager.Instance;
        _progressionManager = ProgressionManager.Instance;
        _saveManager = SaveManager.Instance;

        if (_gridRenderer != null)
        {
            _gridWidth = _gridRenderer.GridWidth;
            _gridHeight = _gridRenderer.GridHeight;
        }

        // 병합 이벤트 구독
        if (_mergeManager != null)
        {
            _mergeManager.OnMergeStarted += OnMergeStartedHandler;
            _mergeManager.OnMergeComplete += OnMergeCompleteHandler;
        }

        // 성장 시스템 아이템 효과 동기화
        if (_progressionManager != null)
        {
            _progressionManager.OnItemAcquired += OnItemEffectChanged;
            _progressionManager.OnItemUpgraded += OnItemEffectChanged;
        }

        _isInitialized = true;
        Debug.Log("[GameplayController] Initialized");
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;
        if (!_isInitialized) return;

        HandleInput();
    }

    #endregion

    #region 입력 처리

    private void HandleInput()
    {
        if (!_canDrop) return;
        if (_mergeManager != null && _mergeManager.IsProcessingChain) return;

        // 마우스 클릭 또는 터치
        bool inputDown = false;
        Vector3 inputPos = Vector3.zero;

        if (Input.GetMouseButtonDown(0))
        {
            inputDown = true;
            inputPos = Input.mousePosition;
        }
        else if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            inputDown = true;
            inputPos = Input.GetTouch(0).position;
        }

        if (inputDown)
        {
            // UI 위의 클릭은 무시 (EventSystem 확인)
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            HandleClick(inputPos);
        }
    }

    private void HandleClick(Vector3 screenPos)
    {
        if (_gridRenderer == null || _mainCamera == null) return;

        // 스크린 좌표 → 그리드 좌표 변환
        Vector2Int gridPos = _gridRenderer.ScreenToGrid(screenPos);

        // 유효한 셀인지 확인
        if (!_gridRenderer.IsValidCell(gridPos.x, gridPos.y))
        {
            return;
        }

        // 클릭한 위치에 블록이 없으면 해당 열에 드롭
        if (_mergeManager != null && _mergeManager.GetBlockAt(gridPos) == null)
        {
            DropBlock(gridPos);
        }
        else
        {
            // 이미 블록이 있는 경우: 해당 열의 최상단 빈 위치에 드롭
            int column = gridPos.x;
            Vector2Int dropPos = FindDropPosition(column);
            if (dropPos.x >= 0)
            {
                DropBlock(dropPos);
            }
        }
    }

    #endregion

    #region 블록 드롭

    /// <summary>
    /// 해당 위치에 블록을 드롭합니다.
    /// </summary>
    private void DropBlock(Vector2Int gridPos)
    {
        if (_blockFactory == null || _mergeManager == null || _gridRenderer == null) return;

        // 해당 위치가 비어있는지 다시 확인
        if (_mergeManager.GetBlockAt(gridPos) != null) return;

        // 월드 좌표 변환
        Vector3 worldPos = _gridRenderer.GridToWorld(gridPos);

        // 블록 생성
        Block block = _blockFactory.CreateBlock(_nextBlockType, gridPos, worldPos);
        if (block == null)
        {
            Debug.LogError("[GameplayController] Failed to create block");
            return;
        }

        // 스프라이트 적용 (프로시저럴)
        ApplyBlockSprite(block);

        // MergeManager에 등록
        _mergeManager.RegisterBlock(block, gridPos);

        // 드롭 사운드 재생
        if (_soundManager != null)
        {
            _soundManager.PlayDropSound(_nextBlockType);
        }

        // 이벤트 발생
        GameEvents.TriggerBlockDropped((int)_nextBlockType, gridPos);
        _totalDropCount++;

        Debug.Log($"[GameplayController] Dropped {_nextBlockType} at ({gridPos.x}, {gridPos.y})");

        // 병합 검사
        _mergeManager.ProcessMergeChain(block);

        // 다음 블록 준비
        SpawnNextBlock();

        // 게임 오버 체크
        CheckGameOver();
    }

    /// <summary>
    /// 열에서 드롭 가능한 가장 낮은 위치를 찾습니다.
    /// </summary>
    private Vector2Int FindDropPosition(int column)
    {
        if (_mergeManager == null) return new Vector2Int(-1, -1);

        // 아래에서 위로 탐색하여 빈 위치 찾기
        for (int y = 0; y < _gridHeight; y++)
        {
            Vector2Int pos = new Vector2Int(column, y);
            if (_gridRenderer.IsValidCell(column, y) && _mergeManager.GetBlockAt(pos) == null)
            {
                return pos;
            }
        }

        return new Vector2Int(-1, -1); // 빈 위치 없음
    }

    #endregion

    #region 블록 생성

    /// <summary>
    /// 다음 블록 타입을 결정합니다.
    /// </summary>
    private void SpawnNextBlock()
    {
        // 멀티플라이어 블록 확률 체크
        var multiplierType = TryGetMultiplierType();
        if (multiplierType.HasValue)
        {
            _nextBlockType = multiplierType.Value;
            return;
        }

        if (GameManager.Instance?.Random != null)
        {
            int typeIndex = GameManager.Instance.Random.Next(_activeBlockTypeCount);
            _nextBlockType = (BlockType)typeIndex;
        }
        else
        {
            _nextBlockType = (BlockType)Random.Range(0, _activeBlockTypeCount);
        }
    }

    /// <summary>
    /// 블록에 프로시저럴 스프라이트를 적용합니다.
    /// </summary>
    private void ApplyBlockSprite(Block block)
    {
        if (block == null) return;

        var spriteRenderer = block.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) return;

        var proceduralSprites = ProceduralBlockSprites.Instance;
        if (proceduralSprites != null)
        {
            spriteRenderer.sprite = proceduralSprites.GetSprite(block.Type, block.Level);
            spriteRenderer.sortingOrder = 1; // 그리드 셀 위에 표시
        }
    }

    #endregion

    #region 초기 블록 배치

    /// <summary>
    /// 게임 시작 시 초기 블록을 배치합니다.
    /// </summary>
    private void SpawnInitialBlocks()
    {
        if (_blockFactory == null || _mergeManager == null || _gridRenderer == null)
        {
            Debug.LogWarning("[GameplayController] Managers not ready for SpawnInitialBlocks");
            return;
        }

        Debug.Log("[GameplayController] Spawning initial blocks...");

        // 하단 INITIAL_BLOCK_ROWS 행에 블록 배치 (일부 셀은 비움)
        for (int y = 0; y < INITIAL_BLOCK_ROWS; y++)
        {
            for (int x = 0; x < _gridWidth; x++)
            {
                if (!_gridRenderer.IsValidCell(x, y)) continue;

                // 60% 확률로 블록 배치 (너무 가득 차지 않게)
                bool shouldPlace;
                if (GameManager.Instance?.Random != null)
                {
                    shouldPlace = GameManager.Instance.Random.Next(100) < 60;
                }
                else
                {
                    shouldPlace = Random.value < 0.6f;
                }

                if (!shouldPlace) continue;

                Vector2Int gridPos = new Vector2Int(x, y);
                Vector3 worldPos = _gridRenderer.GridToWorld(gridPos);

                // 랜덤 타입 (초반에는 적은 종류)
                BlockType type;
                if (GameManager.Instance?.Random != null)
                {
                    type = (BlockType)GameManager.Instance.Random.Next(_activeBlockTypeCount);
                }
                else
                {
                    type = (BlockType)Random.Range(0, _activeBlockTypeCount);
                }

                Block block = _blockFactory.CreateBlock(type, gridPos, worldPos);
                if (block != null)
                {
                    ApplyBlockSprite(block);
                    _mergeManager.RegisterBlock(block, gridPos);
                }
            }
        }

        // 첫 번째 다음 블록 결정
        SpawnNextBlock();

        Debug.Log("[GameplayController] Initial blocks spawned");
    }

    #endregion

    #region 게임 오버 체크

    /// <summary>
    /// 최상단 행이 가득 찼는지 확인합니다.
    /// </summary>
    private void CheckGameOver()
    {
        if (_mergeManager == null) return;

        // 최상단 행 (gridHeight - 1) 확인
        int topRow = _gridHeight - 1;
        int filledCount = 0;

        for (int x = 0; x < _gridWidth; x++)
        {
            if (!_gridRenderer.IsValidCell(x, topRow)) continue;

            Vector2Int pos = new Vector2Int(x, topRow);
            if (_mergeManager.GetBlockAt(pos) != null)
            {
                filledCount++;
            }
        }

        // 최상단 행의 유효 셀이 모두 차면 게임 오버
        int validCells = 0;
        for (int x = 0; x < _gridWidth; x++)
        {
            if (_gridRenderer.IsValidCell(x, topRow)) validCells++;
        }

        if (validCells > 0 && filledCount >= validCells)
        {
            Debug.Log("[GameplayController] Game Over - top row full!");
            GameManager.Instance?.GameOver();
        }
    }

    #endregion

    #region 블록 제거

    /// <summary>
    /// 모든 블록을 제거합니다.
    /// </summary>
    private void ClearAllBlocks()
    {
        if (_mergeManager == null || _blockFactory == null) return;

        foreach (var block in _mergeManager.GetAllBlocks())
        {
            if (block != null)
            {
                _blockFactory.ReturnBlock(block);
            }
        }

        // MergeManager의 OnGameRestarted가 _grid.Clear()를 호출함
        Debug.Log("[GameplayController] All blocks cleared");
    }

    #endregion

    #region 이벤트 핸들러

    private void OnGameStarted()
    {
        Debug.Log("[GameplayController] Game started!");
        _canDrop = true;
        _playStartTime = Time.realtimeSinceStartup;
        _totalMergesForWave = 0;

        // MergeRange/Magnet 효과 동기화
        SyncMergeEffects();

        // 약간의 지연 후 초기 블록 배치 (다른 매니저 초기화 대기)
        Invoke(nameof(SpawnInitialBlocks), 0.1f);
    }

    private void OnGameRestarted()
    {
        Debug.Log("[GameplayController] Game restarted");
        ClearAllBlocks();
        _canDrop = true;
        _activeBlockTypeCount = 4;
        _totalDropCount = 0;
        _maxCombo = 0;
        _totalMerges = 0;
        _totalMergesForWave = 0;
        _isSpawningWave = false;
    }

    private void OnGameOver(int finalScore)
    {
        Debug.Log($"[GameplayController] Game Over! Score: {finalScore}");
        _canDrop = false;

        // 플레이 시간 계산
        float playTime = Time.realtimeSinceStartup - _playStartTime;

        // SaveManager에 점수/통계 저장
        if (_saveManager != null)
        {
            int dailySeed = GameManager.Instance?.CurrentSeed ?? 0;
            _saveManager.UpdateScore(finalScore, finalScore, dailySeed);

            // 진행 상황 저장 (레벨/경험치)
            if (_progressionManager != null)
            {
                _saveManager.UpdateProgress(
                    _progressionManager.CurrentLevel,
                    _progressionManager.CurrentExp,
                    0 // coins (아직 미구현)
                );
            }

            _saveManager.RecordGameEnd(playTime);
        }

        // RankingManager에 점수 제출
        var rm = RankingManager.Instance;
        if (rm != null)
        {
            int dailySeed2 = GameManager.Instance?.CurrentSeed ?? 0;
            rm.SubmitScore(finalScore, dailySeed2);
        }

        // GameOverUI에 통계 전달
        var uiManager = UIManager.Instance;
        if (uiManager != null && uiManager.GameOver != null)
        {
            uiManager.GameOver.SetStatistics(_maxCombo, _totalMerges, playTime);
        }
    }

    private void OnComboChangedHandler(int combo)
    {
        if (combo > _maxCombo)
            _maxCombo = combo;
    }

    private void OnScoreChanged(int newScore)
    {
        // 점수 임계값에 따라 블록 타입 수 증가 (4 → 5 → 6 → 7 → 8)
        int newTypeCount = 4; // 기본값
        for (int i = TYPE_UNLOCK_THRESHOLDS.Length - 1; i >= 0; i--)
        {
            if (newScore >= TYPE_UNLOCK_THRESHOLDS[i])
            {
                newTypeCount = 4 + i;
                break;
            }
        }

        int maxTypes = BlockTypeExtensions.GetBlockTypeCount();
        newTypeCount = Mathf.Min(newTypeCount, maxTypes);

        if (newTypeCount > _activeBlockTypeCount)
        {
            _activeBlockTypeCount = newTypeCount;
            Debug.Log($"[GameplayController] Block types unlocked: {_activeBlockTypeCount}");
        }
    }

    private void OnBlockRemovedHandler(Vector2Int position)
    {
        // 블록 제거 시 이펙트 재생
        if (_effectManager != null && _gridRenderer != null)
        {
            Vector3 worldPos = _gridRenderer.GridToWorld(position);
            _effectManager.PlayEffect(EffectType.Jelly, worldPos, 0.3f);
        }
    }

    private void OnItemUsedHandler(int itemIndex)
    {
        if (_progressionManager == null) return;

        var ownedItems = _progressionManager.OwnedItems;
        if (itemIndex < 0 || itemIndex >= ownedItems.Count) return;

        var item = ownedItems[itemIndex];
        ItemEffectSystem.ApplyEffect(item);
        Debug.Log($"[GameplayController] Item used: {item.displayName} (index {itemIndex})");
    }

    /// <summary>
    /// 아이템 효과 변경 시 ScoreManager 배율 + MergeRange/Magnet 동기화
    /// </summary>
    private void OnItemEffectChanged(Item item)
    {
        if (_progressionManager != null)
        {
            var sm = ScoreManager.Instance;
            if (sm != null)
            {
                sm.SetScoreMultiplier(_progressionManager.ScoreMultiplier);
            }
        }

        SyncMergeEffects();
    }

    #endregion

    #region 병합 이벤트 핸들러

    private void OnMergeStartedHandler(Block source, Block target)
    {
        if (_animationManager == null) return;

        bool isBottomMerge = target.GridPosition.y < source.GridPosition.y;
        if (isBottomMerge)
            _animationManager.PlayBottomMergeAnimation(source, target);
        else
            _animationManager.PlayMergeAnimation(source, target);
    }

    private void OnMergeCompleteHandler(MergeResult result)
    {
        if (result == null || !result.Success) return;

        _totalMerges++;
        _totalMergesForWave++;

        // 병합 이펙트
        if (_effectManager != null && result.ResultBlock != null)
        {
            _effectManager.PlayMergeEffect(result.ResultBlock);
        }

        // 병합 사운드 재생
        if (_soundManager != null && result.ResultBlock != null)
        {
            _soundManager.PlayMergeSound(result.ResultBlock);
        }

        // 스프라이트 업데이트 (레벨업 반영)
        ApplyBlockSprite(result.ResultBlock);

        // 웨이브 스폰 체크
        if (_totalMergesForWave >= WAVE_MERGE_THRESHOLD && !_isSpawningWave)
        {
            _totalMergesForWave = 0;
            int waveCount = GetWaveBlockCount();
            StartCoroutine(SpawnWave(waveCount));
        }

        // MergeRange/Magnet 효과 동기화
        SyncMergeEffects();
    }

    #endregion

    #region 웨이브 스폰

    /// <summary>
    /// 레벨에 따른 웨이브 블록 수 결정
    /// </summary>
    private int GetWaveBlockCount()
    {
        int level = _progressionManager != null ? _progressionManager.CurrentLevel : 1;
        if (level >= 7) return 4;
        if (level >= 4) return 3;
        return 2;
    }

    /// <summary>
    /// 여러 블록을 순차적으로 드롭하는 웨이브 스폰
    /// </summary>
    private IEnumerator SpawnWave(int count)
    {
        _isSpawningWave = true;
        _canDrop = false;

        Debug.Log($"[GameplayController] Wave spawn: {count} blocks");

        for (int i = 0; i < count; i++)
        {
            // 빈 열 찾기
            int column = FindRandomEmptyColumn();
            if (column < 0) break;

            Vector2Int dropPos = FindDropPosition(column);
            if (dropPos.x < 0) break;

            // 웨이브 블록 타입 결정 (멀티플라이어 제외, 일반 블록만)
            BlockType waveType;
            if (GameManager.Instance?.Random != null)
            {
                waveType = (BlockType)GameManager.Instance.Random.Next(_activeBlockTypeCount);
            }
            else
            {
                waveType = (BlockType)Random.Range(0, _activeBlockTypeCount);
            }

            Vector3 worldPos = _gridRenderer.GridToWorld(dropPos);
            Block block = _blockFactory.CreateBlock(waveType, dropPos, worldPos);
            if (block != null)
            {
                ApplyBlockSprite(block);
                _mergeManager.RegisterBlock(block, dropPos);
                GameEvents.TriggerBlockDropped((int)waveType, dropPos);
            }

            yield return new WaitForSeconds(0.2f);
        }

        _isSpawningWave = false;
        _canDrop = true;

        // 게임 오버 체크
        CheckGameOver();
    }

    /// <summary>
    /// 빈 공간이 있는 랜덤 열 찾기
    /// </summary>
    private int FindRandomEmptyColumn()
    {
        var emptyCols = new System.Collections.Generic.List<int>();

        for (int x = 0; x < _gridWidth; x++)
        {
            Vector2Int pos = FindDropPosition(x);
            if (pos.x >= 0)
            {
                emptyCols.Add(x);
            }
        }

        if (emptyCols.Count == 0) return -1;

        if (GameManager.Instance?.Random != null)
        {
            return emptyCols[GameManager.Instance.Random.Next(emptyCols.Count)];
        }
        return emptyCols[Random.Range(0, emptyCols.Count)];
    }

    #endregion

    #region 멀티플라이어 블록 스폰

    /// <summary>
    /// 멀티플라이어 블록을 스폰할지 결정하고 타입을 반환합니다.
    /// 스폰하지 않을 경우 null 반환.
    /// </summary>
    private BlockType? TryGetMultiplierType()
    {
        int currentScore = GameManager.Instance?.Score ?? 0;

        // 점수 300 미만이면 멀티플라이어 없음
        if (currentScore < 300) return null;

        // 확률 결정
        float chance = currentScore >= 1000 ? 0.10f : 0.05f;

        float roll;
        if (GameManager.Instance?.Random != null)
        {
            roll = GameManager.Instance.Random.Next(1000) / 1000f;
        }
        else
        {
            roll = Random.value;
        }

        if (roll >= chance) return null;

        // 멀티플라이어 타입 결정 (x2: 60%, x4: 30%, x8: 10%)
        float typeRoll;
        if (GameManager.Instance?.Random != null)
        {
            typeRoll = GameManager.Instance.Random.Next(100) / 100f;
        }
        else
        {
            typeRoll = Random.value;
        }

        if (typeRoll < 0.60f) return BlockType.Multiplier2x;
        if (typeRoll < 0.90f) return BlockType.Multiplier4x;
        return BlockType.Multiplier8x;
    }

    #endregion

    #region MergeRange/Magnet 효과 동기화

    /// <summary>
    /// ProgressionManager의 아이템 효과를 MergeManager에 동기화
    /// </summary>
    private void SyncMergeEffects()
    {
        if (_mergeManager == null || _progressionManager == null) return;

        _mergeManager.MergeRange = 1 + _progressionManager.MergeRangeBonus;
        _mergeManager.MagnetStrength = _progressionManager.MagnetStrength;
    }

    #endregion
}
