using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using HexaMerge.Core;
using HexaMerge.Blocks;
using HexaMerge.Merge;
using HexaMerge.Animation;
using HexaMerge.Sound;
using HexaMerge.Progression;
using HexaMerge.SaveSystem;
using HexaMerge.Network;
using HexaMerge.UI;
using HexaMerge.Monetization;

/// <summary>
/// 런타임 부트스트랩: 씬에 누락된 컴포넌트/UI를 프로그래매틱하게 생성합니다.
/// MainScene의 GameManager 오브젝트에 부착합니다.
/// Assembly-CSharp에 배치하여 Core/UI 양쪽 어셈블리를 참조할 수 있습니다.
/// </summary>
public class RuntimeBootstrap : MonoBehaviour
{
    private Font _defaultFont;

    private void Awake()
    {
        Debug.Log("[RuntimeBootstrap] Initializing...");

        // 폰트 로드 (Resources 폴더에서 먼저, 실패 시 내장 폰트)
        _defaultFont = Resources.Load<Font>("Fonts/Arial");
        if (_defaultFont == null)
        {
            _defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        if (_defaultFont == null)
        {
            _defaultFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }
        Debug.Log($"[RuntimeBootstrap] Font loaded: {(_defaultFont != null ? _defaultFont.name : "NULL")}");

        // 카메라 설정 (그리드가 보이도록 orthographic)
        SetupCamera();

        // GameManager 확인 및 추가
        EnsureGameManager();

        // 게임 매니저들 생성
        SetupGameManagers();

        // Canvas 설정
        var canvas = SetupCanvas();

        // EventSystem 확인
        EnsureEventSystem();

        // UI 생성
        SetupUI(canvas);

        // GameplayController 생성
        SetupGameplayController();

        Debug.Log("[RuntimeBootstrap] Initialization complete.");
    }

    private void SetupCamera()
    {
        var cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 6f; // 7x9 그리드가 보이도록
            cam.transform.position = new Vector3(0, 0.5f, -10f); // 약간 위로 (UI 공간 확보)
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.15f); // 어두운 배경
            cam.clearFlags = CameraClearFlags.SolidColor;
            Debug.Log("[RuntimeBootstrap] Camera configured (orthographic, size=6)");
        }
        else
        {
            Debug.LogWarning("[RuntimeBootstrap] Main camera not found!");
        }
    }

    private void EnsureGameManager()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("[RuntimeBootstrap] GameManager not found, creating...");
        }
        else
        {
            Debug.Log("[RuntimeBootstrap] GameManager OK");
        }
    }

    private void SetupGameManagers()
    {
        // 1. ProceduralBlockSprites 생성 (스프라이트 캐시 미리 생성)
        if (FindObjectOfType<ProceduralBlockSprites>() == null)
        {
            var go = new GameObject("ProceduralBlockSprites");
            go.AddComponent<ProceduralBlockSprites>(); // Awake()에서 GenerateAllSprites() 호출
            Debug.Log("[RuntimeBootstrap] ProceduralBlockSprites created");
        }

        // 2. 블록 프리팹 생성 (BlockFactory가 풀링에 사용)
        var blockPrefab = CreateBlockPrefab();

        // 3. BlockData 배열 생성
        var blockDataArray = CreateBlockDataArray();

        // 4. BlockFactory 생성
        if (FindObjectOfType<BlockFactory>() == null)
        {
            var go = new GameObject("BlockFactory");
            var factory = go.AddComponent<BlockFactory>();
            // Awake()가 이미 실행됨 → 리플렉션으로 필드 설정 후 다시 초기화
            SetPrivateField(factory, "_blockPrefab", blockPrefab);
            SetPrivateField(factory, "_blockDataArray", blockDataArray);
            // 풀 재초기화
            ReInitializeBlockFactory(factory, blockPrefab, blockDataArray);
            Debug.Log("[RuntimeBootstrap] BlockFactory created");
        }

        // 5. ComboManager 생성 (MergeManager보다 먼저 생성 - MergeManager.Initialize()에서 ComboManager.Instance 사용)
        if (FindObjectOfType<ComboManager>() == null)
        {
            var go = new GameObject("ComboManager");
            go.AddComponent<ComboManager>();
            Debug.Log("[RuntimeBootstrap] ComboManager created");
        }

        // 6. MergeManager 생성
        if (FindObjectOfType<MergeManager>() == null)
        {
            var go = new GameObject("MergeManager");
            go.AddComponent<MergeManager>();
            Debug.Log("[RuntimeBootstrap] MergeManager created");
        }

        // 7. GridRenderer 생성
        if (FindObjectOfType<GridRenderer>() == null)
        {
            var go = new GameObject("GridRenderer");
            go.AddComponent<GridRenderer>(); // Start()에서 그리드 렌더링
            Debug.Log("[RuntimeBootstrap] GridRenderer created");
        }

        // 8. AnimationManager 생성
        if (FindObjectOfType<AnimationManager>() == null)
        {
            var go = new GameObject("AnimationManager");
            go.AddComponent<AnimationManager>();
            Debug.Log("[RuntimeBootstrap] AnimationManager created");
        }

        // 9. EffectManager 생성
        if (FindObjectOfType<EffectManager>() == null)
        {
            var go = new GameObject("EffectManager");
            go.AddComponent<EffectManager>();
            Debug.Log("[RuntimeBootstrap] EffectManager created");
        }

        // 10. SoundManager 생성 (프로시저럴 오디오)
        SetupSoundSystem();

        // 11. ProgressionManager + ItemDatabase 생성
        SetupProgressionSystem();

        // 12. SaveManager 생성
        SetupSaveSystem();

        // 13. Network 시스템 (AuthManager, RankingManager) 생성
        SetupNetworkSystem();

        // 14. Monetization 시스템 (AdManager, IAPManager) 생성
        SetupMonetizationSystem();

        // 15. ThemeStageSystem 생성
        if (FindObjectOfType<ThemeStageSystem>() == null)
        {
            var themeGo = new GameObject("ThemeStageSystem");
            themeGo.AddComponent<ThemeStageSystem>();
            Debug.Log("[RuntimeBootstrap] ThemeStageSystem created");
        }

        // 16. WebGLBridge 생성 (JS↔Unity 통신)
        if (FindObjectOfType<WebGLBridge>() == null)
        {
            var bridgeGo = new GameObject("WebGLBridge");
            bridgeGo.AddComponent<WebGLBridge>();
            Debug.Log("[RuntimeBootstrap] WebGLBridge created");
        }
    }

    private GameObject CreateBlockPrefab()
    {
        var prefab = new GameObject("BlockPrefab");
        prefab.SetActive(false); // 풀의 템플릿으로만 사용

        var sr = prefab.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 1;

        prefab.AddComponent<BoxCollider2D>();

        // Block 컴포넌트는 BlockPool.CreateNewBlock()에서 자동 추가됨
        // DontDestroyOnLoad로 보호 (풀 template)
        DontDestroyOnLoad(prefab);

        Debug.Log("[RuntimeBootstrap] Block prefab created");
        return prefab;
    }

    private BlockData[] CreateBlockDataArray()
    {
        var proceduralSprites = ProceduralBlockSprites.Instance;
        // 일반 8종 + 멀티플라이어 3종 = 11개
        var allTypes = (BlockType[])System.Enum.GetValues(typeof(BlockType));
        var dataArray = new BlockData[allTypes.Length];

        for (int i = 0; i < allTypes.Length; i++)
        {
            var type = allTypes[i];
            var data = ScriptableObject.CreateInstance<BlockData>();
            data.blockType = type;
            data.displayName = type.GetKoreanName();

            // 프로시저럴 스프라이트 설정
            if (proceduralSprites != null)
            {
                data.sprite = proceduralSprites.GetSprite(type, 1);

                // 레벨별 스프라이트
                data.levelSprites = new Sprite[5];
                for (int lv = 0; lv < 5; lv++)
                {
                    data.levelSprites[lv] = proceduralSprites.GetSprite(type, lv + 1);
                }
            }

            // 색상 설정
            data.primaryColor = GetBlockPrimaryColor(type);

            dataArray[i] = data;
        }

        Debug.Log($"[RuntimeBootstrap] Created {allTypes.Length} BlockData entries");
        return dataArray;
    }

    private Color GetBlockPrimaryColor(BlockType type)
    {
        switch (type)
        {
            case BlockType.Metal: return new Color(0.65f, 0.68f, 0.75f);
            case BlockType.Gem: return new Color(0.85f, 0.25f, 0.85f);
            case BlockType.Glass: return new Color(0.75f, 0.92f, 0.98f);
            case BlockType.Gravel: return new Color(0.55f, 0.52f, 0.50f);
            case BlockType.Wood: return new Color(0.62f, 0.42f, 0.22f);
            case BlockType.Earth: return new Color(0.45f, 0.32f, 0.22f);
            case BlockType.Water: return new Color(0.25f, 0.55f, 0.95f);
            case BlockType.Fire: return new Color(0.95f, 0.45f, 0.15f);
            case BlockType.Multiplier2x: return new Color(0.2f, 0.85f, 0.4f);
            case BlockType.Multiplier4x: return new Color(0.85f, 0.65f, 0.1f);
            case BlockType.Multiplier8x: return new Color(0.95f, 0.2f, 0.3f);
            default: return Color.white;
        }
    }

    private void ReInitializeBlockFactory(BlockFactory factory, GameObject blockPrefab, BlockData[] blockDataArray)
    {
        // BlockFactory.Awake()에서 InitializePool()이 이미 호출되었지만
        // 그 시점에는 _blockPrefab이 null이어서 풀이 제대로 안 만들어짐
        // 리플렉션으로 필드 재설정 후 풀 재생성
        SetPrivateField(factory, "_blockPrefab", blockPrefab);
        SetPrivateField(factory, "_blockDataArray", blockDataArray);

        // _poolParent 재생성
        var poolParentObj = new GameObject("BlockPool");
        poolParentObj.transform.SetParent(factory.transform);
        var poolParent = poolParentObj.transform;
        SetPrivateField(factory, "_poolParent", poolParent);

        // BlockPool 재생성
        int poolSize = 20 * BlockTypeExtensions.GetBlockTypeCount();
        var pool = new BlockPool(blockPrefab, poolParent, poolSize);
        SetPrivateField(factory, "_pool", pool);
    }

    private void SetupGameplayController()
    {
        if (FindObjectOfType<GameplayController>() == null)
        {
            var go = new GameObject("GameplayController");
            go.AddComponent<GameplayController>();
            Debug.Log("[RuntimeBootstrap] GameplayController created");
        }
    }

    private Canvas SetupCanvas()
    {
        // 기존 Canvas 찾기
        var canvasObj = FindObjectOfType<Canvas>();
        if (canvasObj != null)
        {
            var go = canvasObj.gameObject;

            // CanvasScaler 추가
            if (go.GetComponent<CanvasScaler>() == null)
            {
                var scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080, 1920);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;
            }

            // GraphicRaycaster 추가
            if (go.GetComponent<GraphicRaycaster>() == null)
            {
                go.AddComponent<GraphicRaycaster>();
            }

            Debug.Log("[RuntimeBootstrap] Canvas configured");
            return canvasObj;
        }
        else
        {
            Debug.LogError("[RuntimeBootstrap] No Canvas found in scene!");
            return null;
        }
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
            Debug.Log("[RuntimeBootstrap] EventSystem created");
        }
        else
        {
            // StandaloneInputModule 확인
            var es = FindObjectOfType<EventSystem>();
            if (es.GetComponent<StandaloneInputModule>() == null)
            {
                es.gameObject.AddComponent<StandaloneInputModule>();
            }
        }
    }

    private void SetupUI(Canvas canvas)
    {
        if (canvas == null) return;

        var canvasTransform = canvas.transform;

        // UIManager 확인/추가
        var uiManager = FindObjectOfType<UIManager>();
        if (uiManager == null)
        {
            uiManager = canvas.gameObject.AddComponent<UIManager>();
            Debug.Log("[RuntimeBootstrap] UIManager added to Canvas");
        }

        // MainMenuUI 생성
        var mainMenuUI = FindObjectOfType<MainMenuUI>();
        if (mainMenuUI == null)
        {
            mainMenuUI = CreateMainMenuUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] MainMenuUI created");
        }

        // GameUI 생성
        var gameUI = FindObjectOfType<GameUI>();
        if (gameUI == null)
        {
            gameUI = CreateGameUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] GameUI created");
        }

        // GameOverUI 생성
        var gameOverUI = FindObjectOfType<GameOverUI>();
        if (gameOverUI == null)
        {
            gameOverUI = CreateGameOverUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] GameOverUI created");
        }

        // PauseMenuUI 생성
        var pauseMenuUI = FindObjectOfType<PauseMenuUI>();
        if (pauseMenuUI == null)
        {
            pauseMenuUI = CreatePauseMenuUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] PauseMenuUI created");
        }

        // SettingsUI 생성
        var settingsUI = FindObjectOfType<SettingsUI>();
        if (settingsUI == null)
        {
            settingsUI = CreateSettingsUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] SettingsUI created");
        }

        // LevelUpUI 생성
        var levelUpUI = FindObjectOfType<LevelUpUI>();
        if (levelUpUI == null)
        {
            levelUpUI = CreateLevelUpUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] LevelUpUI created");
        }

        // UIManager에 참조 설정 (리플렉션 사용 - SerializeField)
        SetPrivateField(uiManager, "_mainMenuUI", mainMenuUI);
        SetPrivateField(uiManager, "_gameUI", gameUI);
        SetPrivateField(uiManager, "_gameOverUI", gameOverUI);
        SetPrivateField(uiManager, "_pauseMenuUI", pauseMenuUI);
        SetPrivateField(uiManager, "_settingsUI", settingsUI);
        SetPrivateField(uiManager, "_levelUpUI", levelUpUI);
        SetPrivateField(uiManager, "_mainCanvas", canvas);

        // UIManager.Awake()는 AddComponent 시점에 이미 실행됨
        // 그때는 참조가 null이어서 ShowMainMenu()가 무효화됨
        // 참조 설정 후 다시 메인 메뉴 표시
        uiManager.HideAllScreens();
        uiManager.ShowMainMenu();

        // 캔버스 강제 업데이트 (텍스트 렌더링 보장)
        Canvas.ForceUpdateCanvases();

        // LevelUpUI 이벤트 → ProgressionManager 연결
        WireLevelUpEvents(levelUpUI);

        // RankingUI 생성
        var rankingUI = FindObjectOfType<RankingUI>();
        if (rankingUI == null)
        {
            rankingUI = CreateRankingUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] RankingUI created");
        }

        // ShopUI 생성
        var shopUI = FindObjectOfType<ShopUI>();
        if (shopUI == null)
        {
            shopUI = CreateShopUI(canvasTransform);
            Debug.Log("[RuntimeBootstrap] ShopUI created");
        }

        // UIManager에 상점 액션 연결
        uiManager.SetShopAction(() =>
        {
            uiManager.HideAllScreens();
            if (shopUI != null) shopUI.Show();
        });

        // UIManager에 구매 액션 연결
        uiManager.SetPurchaseAction((productId) =>
        {
            var iap = IAPManager.Instance;
            if (iap != null) iap.Purchase(productId);
        });

        // UIManager에 랭킹 액션 연결
        uiManager.SetRankingAction(() =>
        {
            if (rankingUI != null) rankingUI.Show();
        });

        // SettingsUI 변경 시 SaveManager 저장 연결
        WireSaveEvents(settingsUI);

        // GameOverUI 광고 버튼 → AdManager 연결
        WireAdEvents(uiManager, gameOverUI);

        Debug.Log("[RuntimeBootstrap] UI references set and MainMenu shown");
    }

    #region UI 생성 메서드

    private MainMenuUI CreateMainMenuUI(Transform parent)
    {
        // 루트 패널
        var panel = CreatePanel(parent, "MainMenuPanel", new Color(0.1f, 0.1f, 0.18f, 1f));
        var mainMenu = panel.AddComponent<MainMenuUI>();

        // 타이틀
        var title = CreateText(panel.transform, "TitleText", "Hexa Merge", 60,
            new Vector2(0, 200), new Vector2(600, 100));
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;

        // 최고 점수
        var highScore = CreateText(panel.transform, "HighScoreText", "Best: 0", 28,
            new Vector2(0, 100), new Vector2(400, 50));
        highScore.alignment = TextAnchor.MiddleCenter;
        highScore.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(mainMenu, "_highScoreText", highScore);

        // 플레이 버튼
        var playBtn = CreateButton(panel.transform, "PlayButton", "PLAY",
            new Vector2(0, -20), new Vector2(280, 70),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 28);
        SetPrivateField(mainMenu, "_playButton", playBtn);

        // 일간 도전 버튼
        var dailyBtn = CreateButton(panel.transform, "DailyChallengeButton", "DAILY",
            new Vector2(0, -110), new Vector2(280, 60),
            new Color(0.55f, 0.36f, 0.96f), Color.white, 24);
        SetPrivateField(mainMenu, "_dailyChallengeButton", dailyBtn);

        // 일간 시드 텍스트
        var dailySeed = CreateText(panel.transform, "DailySeedText", "", 18,
            new Vector2(0, -160), new Vector2(300, 30));
        dailySeed.alignment = TextAnchor.MiddleCenter;
        dailySeed.color = new Color(0.6f, 0.6f, 0.7f);
        SetPrivateField(mainMenu, "_dailySeedText", dailySeed);

        // 설정 버튼 (좌하단)
        var settingsBtn = CreateButton(panel.transform, "SettingsButton", "Settings",
            new Vector2(-120, -280), new Vector2(140, 50),
            new Color(0.3f, 0.3f, 0.4f), Color.white, 20);
        SetPrivateField(mainMenu, "_settingsButton", settingsBtn);

        // 랭킹 버튼 (우하단)
        var rankingBtn = CreateButton(panel.transform, "RankingButton", "Ranking",
            new Vector2(120, -280), new Vector2(140, 50),
            new Color(0.3f, 0.3f, 0.4f), Color.white, 20);
        SetPrivateField(mainMenu, "_rankingButton", rankingBtn);

        // 상점 버튼 (하단 중앙)
        var shopBtn = CreateButton(panel.transform, "ShopButton", "Shop",
            new Vector2(0, -350), new Vector2(200, 50),
            new Color(0.6f, 0.45f, 0.15f), Color.white, 22);
        SetPrivateField(mainMenu, "_shopButton", shopBtn);

        // 루트패널 참조
        SetPrivateField(mainMenu, "_rootPanel", panel);
        SetPrivateField(mainMenu, "_useAnimation", false);

        return mainMenu;
    }

    private GameUI CreateGameUI(Transform parent)
    {
        var panel = CreatePanel(parent, "GameUIPanel", new Color(0, 0, 0, 0));
        var gameUI = panel.AddComponent<GameUI>();

        // 점수 텍스트 (상단 중앙)
        var scoreText = CreateText(panel.transform, "ScoreText", "0", 48,
            new Vector2(0, -60), new Vector2(400, 70));
        scoreText.alignment = TextAnchor.MiddleCenter;
        scoreText.color = Color.white;
        SetPrivateField(gameUI, "_scoreText", scoreText);

        // 레벨 텍스트 (상단 좌측)
        var levelText = CreateText(panel.transform, "LevelText", "Lv.1", 24,
            new Vector2(-400, -30), new Vector2(150, 40));
        levelText.alignment = TextAnchor.MiddleLeft;
        levelText.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(gameUI, "_levelText", levelText);

        // 콤보 패널 + 텍스트
        var comboPanelGo = new GameObject("ComboPanel", typeof(RectTransform));
        comboPanelGo.transform.SetParent(panel.transform, false);
        var comboPanelRt = comboPanelGo.GetComponent<RectTransform>();
        comboPanelRt.anchorMin = new Vector2(0.5f, 0.5f);
        comboPanelRt.anchorMax = new Vector2(0.5f, 0.5f);
        comboPanelRt.anchoredPosition = new Vector2(0, 120);
        comboPanelRt.sizeDelta = new Vector2(300, 50);
        comboPanelGo.SetActive(false);
        SetPrivateField(gameUI, "_comboPanel", comboPanelGo);

        var comboText = CreateText(comboPanelGo.transform, "ComboText", "", 32,
            Vector2.zero, new Vector2(300, 50));
        comboText.alignment = TextAnchor.MiddleCenter;
        comboText.color = Color.yellow;
        SetPrivateField(gameUI, "_comboText", comboText);

        // EXP 바 (레벨 텍스트 아래)
        var expBar = CreateSlider(panel.transform, "ExpBar",
            new Vector2(-300, -55), 0f, 1f, 0f);
        var expBarRt = expBar.GetComponent<RectTransform>();
        expBarRt.sizeDelta = new Vector2(200, 12);
        // Fill 색상을 녹색으로
        var expFill = expBar.fillRect?.GetComponent<Image>();
        if (expFill != null) expFill.color = new Color(0.3f, 0.8f, 0.3f);
        expBar.interactable = false; // 사용자 조작 불가
        SetPrivateField(gameUI, "_expBar", expBar);

        // 다음 블록 미리보기 (상단 좌측 레벨 옆)
        var nextBlockGo = new GameObject("NextBlockPreview", typeof(RectTransform));
        nextBlockGo.transform.SetParent(panel.transform, false);
        var nextBlockRt = nextBlockGo.GetComponent<RectTransform>();
        nextBlockRt.anchorMin = new Vector2(0.5f, 0.5f);
        nextBlockRt.anchorMax = new Vector2(0.5f, 0.5f);
        nextBlockRt.anchoredPosition = new Vector2(-460, -55);
        nextBlockRt.sizeDelta = new Vector2(40, 40);
        var nextBlockImg = nextBlockGo.AddComponent<Image>();
        nextBlockImg.color = new Color(1f, 1f, 1f, 0.5f);
        SetPrivateField(gameUI, "_nextBlockPreview", nextBlockImg);

        // 설정 버튼 (상단 우측 일시정지 옆)
        var settingsBtn = CreateButton(panel.transform, "SettingsButton", "S",
            new Vector2(390, -30), new Vector2(50, 50),
            new Color(0.3f, 0.3f, 0.4f, 0.7f), Color.white, 22);
        SetPrivateField(gameUI, "_settingsButton", settingsBtn);

        // 일시정지 버튼 (상단 우측)
        var pauseBtn = CreateButton(panel.transform, "PauseButton", "||",
            new Vector2(460, -30), new Vector2(60, 60),
            new Color(0.3f, 0.3f, 0.4f, 0.7f), Color.white, 28);
        SetPrivateField(gameUI, "_pauseButton", pauseBtn);

        // 아이템 버튼 3개 (하단)
        var itemButtons = new ItemButton[3];
        for (int i = 0; i < 3; i++)
        {
            var itemGo = new GameObject($"ItemButton_{i}", typeof(RectTransform));
            itemGo.transform.SetParent(panel.transform, false);
            var itemRt = itemGo.GetComponent<RectTransform>();
            itemRt.anchorMin = new Vector2(0.5f, 0.5f);
            itemRt.anchorMax = new Vector2(0.5f, 0.5f);
            itemRt.anchoredPosition = new Vector2(-60 + i * 60, 200);
            itemRt.sizeDelta = new Vector2(50, 50);

            var itemImg = itemGo.AddComponent<Image>();
            itemImg.color = new Color(0.3f, 0.3f, 0.4f, 0.6f);

            var itemBtn = itemGo.AddComponent<Button>();
            itemBtn.targetGraphic = itemImg;

            var itemButton = itemGo.AddComponent<ItemButton>();
            SetPrivateField(itemButton, "_button", itemBtn);
            SetPrivateField(itemButton, "_iconImage", itemImg);

            itemButtons[i] = itemButton;
        }
        SetPrivateField(gameUI, "_itemButtons", itemButtons);

        SetPrivateField(gameUI, "_rootPanel", panel);
        SetPrivateField(gameUI, "_useAnimation", false);

        panel.SetActive(false);
        return gameUI;
    }

    private GameOverUI CreateGameOverUI(Transform parent)
    {
        var panel = CreatePanel(parent, "GameOverPanel", new Color(0, 0, 0, 0.85f));
        var gameOverUI = panel.AddComponent<GameOverUI>();

        // 게임오버 텍스트
        CreateText(panel.transform, "GameOverTitle", "Game Over", 52,
            new Vector2(0, 250), new Vector2(500, 80)).color = Color.white;

        // 새 최고점수 배지
        var badgeGo = new GameObject("NewHighScoreBadge", typeof(RectTransform));
        badgeGo.transform.SetParent(panel.transform, false);
        var badgeRt = badgeGo.GetComponent<RectTransform>();
        badgeRt.anchorMin = new Vector2(0.5f, 0.5f);
        badgeRt.anchorMax = new Vector2(0.5f, 0.5f);
        badgeRt.anchoredPosition = new Vector2(0, 190);
        badgeRt.sizeDelta = new Vector2(300, 40);
        badgeGo.SetActive(false);
        SetPrivateField(gameOverUI, "_newHighScoreBadge", badgeGo);

        var newHighText = CreateText(badgeGo.transform, "NewHighScoreText", "NEW HIGH SCORE!", 24,
            Vector2.zero, new Vector2(300, 40));
        newHighText.alignment = TextAnchor.MiddleCenter;
        newHighText.color = Color.yellow;
        SetPrivateField(gameOverUI, "_newHighScoreText", newHighText);

        // 점수 텍스트
        var scoreText = CreateText(panel.transform, "FinalScoreText", "Score: 0", 36,
            new Vector2(0, 130), new Vector2(400, 50));
        scoreText.alignment = TextAnchor.MiddleCenter;
        scoreText.color = Color.white;
        SetPrivateField(gameOverUI, "_scoreText", scoreText);

        // 최고 점수 텍스트
        var highText = CreateText(panel.transform, "HighScoreText", "Best: 0", 28,
            new Vector2(0, 80), new Vector2(400, 40));
        highText.alignment = TextAnchor.MiddleCenter;
        highText.color = new Color(1f, 0.85f, 0.3f);
        SetPrivateField(gameOverUI, "_highScoreText", highText);

        // 통계 텍스트
        var maxComboText = CreateText(panel.transform, "MaxComboText", "Max Combo: 0", 20,
            new Vector2(-120, 30), new Vector2(220, 30));
        maxComboText.alignment = TextAnchor.MiddleLeft;
        maxComboText.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(gameOverUI, "_maxComboText", maxComboText);

        var totalMergesText = CreateText(panel.transform, "TotalMergesText", "Merges: 0", 20,
            new Vector2(120, 30), new Vector2(220, 30));
        totalMergesText.alignment = TextAnchor.MiddleRight;
        totalMergesText.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(gameOverUI, "_totalMergesText", totalMergesText);

        var playTimeText = CreateText(panel.transform, "PlayTimeText", "Time: 00:00", 20,
            new Vector2(0, 0), new Vector2(220, 30));
        playTimeText.alignment = TextAnchor.MiddleCenter;
        playTimeText.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(gameOverUI, "_playTimeText", playTimeText);

        // 재시작 버튼
        var restartBtn = CreateButton(panel.transform, "RestartButton", "Restart",
            new Vector2(0, -50), new Vector2(250, 65),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 26);
        SetPrivateField(gameOverUI, "_restartButton", restartBtn);

        // 광고 보상 패널
        var adPanelGo = new GameObject("AdRewardPanel", typeof(RectTransform));
        adPanelGo.transform.SetParent(panel.transform, false);
        var adPanelRt = adPanelGo.GetComponent<RectTransform>();
        adPanelRt.anchorMin = new Vector2(0.5f, 0.5f);
        adPanelRt.anchorMax = new Vector2(0.5f, 0.5f);
        adPanelRt.anchoredPosition = new Vector2(0, -125);
        adPanelRt.sizeDelta = new Vector2(280, 70);
        SetPrivateField(gameOverUI, "_adRewardPanel", adPanelGo);

        var adRewardText = CreateText(adPanelGo.transform, "AdRewardText", "Watch ad for extra life!", 16,
            new Vector2(0, 18), new Vector2(260, 25));
        adRewardText.alignment = TextAnchor.MiddleCenter;
        adRewardText.color = new Color(0.7f, 1f, 0.7f);
        SetPrivateField(gameOverUI, "_adRewardText", adRewardText);

        // 광고 시청 버튼
        var watchAdBtn = CreateButton(adPanelGo.transform, "WatchAdButton", "Watch Ad (Extra Life)",
            new Vector2(0, -14), new Vector2(250, 40),
            new Color(0.2f, 0.6f, 0.3f), Color.white, 18);
        SetPrivateField(gameOverUI, "_watchAdButton", watchAdBtn);

        // 공유 버튼
        var shareBtn = CreateButton(panel.transform, "ShareButton", "Share",
            new Vector2(-80, -195), new Vector2(120, 45),
            new Color(0.2f, 0.5f, 0.7f), Color.white, 18);
        SetPrivateField(gameOverUI, "_shareButton", shareBtn);

        // 랭킹 버튼
        var rankingBtn = CreateButton(panel.transform, "RankingButton", "Rank",
            new Vector2(0, -195), new Vector2(120, 45),
            new Color(0.6f, 0.5f, 0.2f), Color.white, 18);
        SetPrivateField(gameOverUI, "_rankingButton", rankingBtn);

        // 메인메뉴 버튼
        var menuBtn = CreateButton(panel.transform, "MainMenuButton", "Menu",
            new Vector2(80, -195), new Vector2(120, 45),
            new Color(0.3f, 0.3f, 0.4f), Color.white, 18);
        SetPrivateField(gameOverUI, "_mainMenuButton", menuBtn);

        SetPrivateField(gameOverUI, "_rootPanel", panel);
        SetPrivateField(gameOverUI, "_useAnimation", false);

        panel.SetActive(false);
        return gameOverUI;
    }

    private PauseMenuUI CreatePauseMenuUI(Transform parent)
    {
        var panel = CreatePanel(parent, "PauseMenuPanel", new Color(0, 0, 0, 0.8f));
        var pauseUI = panel.AddComponent<PauseMenuUI>();

        // 딤 배경
        var dimBgGo = new GameObject("DimBackground", typeof(RectTransform));
        dimBgGo.transform.SetParent(panel.transform, false);
        var dimBgRt = dimBgGo.GetComponent<RectTransform>();
        dimBgRt.anchorMin = Vector2.zero;
        dimBgRt.anchorMax = Vector2.one;
        dimBgRt.sizeDelta = Vector2.zero;
        var dimBgImg = dimBgGo.AddComponent<Image>();
        dimBgImg.color = new Color(0, 0, 0, 0.7f);
        dimBgImg.raycastTarget = true;
        SetPrivateField(pauseUI, "_dimBackground", dimBgImg);

        // 타이틀
        var titleText = CreateText(panel.transform, "PauseTitle", "Paused", 42,
            new Vector2(0, 150), new Vector2(400, 60));
        titleText.color = Color.white;
        SetPrivateField(pauseUI, "_titleText", titleText);

        // 현재 점수 표시
        var scoreText = CreateText(panel.transform, "PauseScoreText", "Score: 0", 28,
            new Vector2(0, 80), new Vector2(300, 40));
        scoreText.alignment = TextAnchor.MiddleCenter;
        scoreText.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(pauseUI, "_scoreText", scoreText);

        // 재개 버튼
        var resumeBtn = CreateButton(panel.transform, "ResumeButton", "Resume",
            new Vector2(0, 10), new Vector2(250, 65),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 26);
        SetPrivateField(pauseUI, "_resumeButton", resumeBtn);

        // 재시작 버튼
        var restartBtn = CreateButton(panel.transform, "RestartButton", "Restart",
            new Vector2(0, -65), new Vector2(250, 55),
            new Color(0.6f, 0.3f, 0.3f), Color.white, 22);
        SetPrivateField(pauseUI, "_restartButton", restartBtn);

        // 설정 버튼
        var settingsBtn = CreateButton(panel.transform, "SettingsButton", "Settings",
            new Vector2(0, -130), new Vector2(250, 55),
            new Color(0.35f, 0.35f, 0.45f), Color.white, 22);
        SetPrivateField(pauseUI, "_settingsButton", settingsBtn);

        // 메인메뉴 버튼
        var menuBtn = CreateButton(panel.transform, "MainMenuButton", "Menu",
            new Vector2(0, -195), new Vector2(250, 55),
            new Color(0.3f, 0.3f, 0.4f), Color.white, 22);
        SetPrivateField(pauseUI, "_mainMenuButton", menuBtn);

        SetPrivateField(pauseUI, "_rootPanel", panel);
        SetPrivateField(pauseUI, "_useAnimation", false);

        panel.SetActive(false);
        return pauseUI;
    }

    private SettingsUI CreateSettingsUI(Transform parent)
    {
        var panel = CreatePanel(parent, "SettingsPanel", new Color(0, 0, 0, 0.92f));
        var settingsUI = panel.AddComponent<SettingsUI>();

        // 타이틀
        CreateText(panel.transform, "SettingsTitle", "Settings", 42,
            new Vector2(0, 300), new Vector2(400, 60)).color = Color.white;

        // 사운드 토글
        var soundToggle = CreateToggle(panel.transform, "SoundToggle", "Sound",
            new Vector2(0, 220), true);
        SetPrivateField(settingsUI, "_soundToggle", soundToggle);

        // 음악 토글
        var musicToggle = CreateToggle(panel.transform, "MusicToggle", "Music",
            new Vector2(0, 170), true);
        SetPrivateField(settingsUI, "_musicToggle", musicToggle);

        // 마스터 볼륨 슬라이더
        var masterVolSlider = CreateSlider(panel.transform, "MasterVolume",
            new Vector2(0, 120), 0f, 1f, 1f);
        SetPrivateField(settingsUI, "_masterVolumeSlider", masterVolSlider);
        var masterVolLabel = CreateText(panel.transform, "MasterVolLabel", "Volume", 20,
            new Vector2(-170, 120), new Vector2(120, 30));
        masterVolLabel.alignment = TextAnchor.MiddleRight;
        masterVolLabel.color = Color.white;

        // SFX 볼륨 슬라이더
        var sfxVolSlider = CreateSlider(panel.transform, "SFXVolume",
            new Vector2(0, 75), 0f, 1f, 1f);
        SetPrivateField(settingsUI, "_sfxVolumeSlider", sfxVolSlider);
        var sfxVolLabel = CreateText(panel.transform, "SFXVolLabel", "SFX", 20,
            new Vector2(-170, 75), new Vector2(120, 30));
        sfxVolLabel.alignment = TextAnchor.MiddleRight;
        sfxVolLabel.color = Color.white;

        // 음악 볼륨 슬라이더
        var musicVolSlider = CreateSlider(panel.transform, "MusicVolume",
            new Vector2(0, 30), 0f, 1f, 0.7f);
        SetPrivateField(settingsUI, "_musicVolumeSlider", musicVolSlider);
        var musicVolLabel = CreateText(panel.transform, "MusicVolLabel", "Music", 20,
            new Vector2(-170, 30), new Vector2(120, 30));
        musicVolLabel.alignment = TextAnchor.MiddleRight;
        musicVolLabel.color = Color.white;

        // 드롭 속도 슬라이더
        var dropSpeedSlider = CreateSlider(panel.transform, "DropSpeed",
            new Vector2(0, -20), 0f, 1000f, 200f, true);
        SetPrivateField(settingsUI, "_dropSpeedSlider", dropSpeedSlider);
        var dropSpeedLabel = CreateText(panel.transform, "DropSpeedLabel", "Drop", 20,
            new Vector2(-170, -20), new Vector2(120, 30));
        dropSpeedLabel.alignment = TextAnchor.MiddleRight;
        dropSpeedLabel.color = Color.white;
        var dropSpeedText = CreateText(panel.transform, "DropSpeedText", "200ms", 18,
            new Vector2(200, -20), new Vector2(80, 30));
        dropSpeedText.alignment = TextAnchor.MiddleLeft;
        dropSpeedText.color = new Color(0.7f, 0.7f, 0.7f);
        SetPrivateField(settingsUI, "_dropSpeedText", dropSpeedText);

        // 병합 속도 슬라이더
        var mergeSpeedSlider = CreateSlider(panel.transform, "MergeSpeed",
            new Vector2(0, -70), 0f, 1000f, 150f, true);
        SetPrivateField(settingsUI, "_mergeSpeedSlider", mergeSpeedSlider);
        var mergeSpeedLabel = CreateText(panel.transform, "MergeSpeedLabel", "Merge", 20,
            new Vector2(-170, -70), new Vector2(120, 30));
        mergeSpeedLabel.alignment = TextAnchor.MiddleRight;
        mergeSpeedLabel.color = Color.white;
        var mergeSpeedText = CreateText(panel.transform, "MergeSpeedText", "150ms", 18,
            new Vector2(200, -70), new Vector2(80, 30));
        mergeSpeedText.alignment = TextAnchor.MiddleLeft;
        mergeSpeedText.color = new Color(0.7f, 0.7f, 0.7f);
        SetPrivateField(settingsUI, "_mergeSpeedText", mergeSpeedText);

        // 진동 토글
        var vibrationToggle = CreateToggle(panel.transform, "VibrationToggle", "Vibration",
            new Vector2(0, -120), true);
        SetPrivateField(settingsUI, "_vibrationToggle", vibrationToggle);

        // 병합 중 드롭 허용 토글
        var dropDuringMergeToggle = CreateToggle(panel.transform, "DropDuringMergeToggle", "Drop in Merge",
            new Vector2(0, -170), false);
        SetPrivateField(settingsUI, "_dropDuringMergeToggle", dropDuringMergeToggle);

        // 닫기 버튼
        var closeBtn = CreateButton(panel.transform, "CloseButton", "Close",
            new Vector2(0, -240), new Vector2(200, 55),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 24);
        SetPrivateField(settingsUI, "_closeButton", closeBtn);

        // 초기화 버튼
        var resetBtn = CreateButton(panel.transform, "ResetButton", "Reset",
            new Vector2(0, -310), new Vector2(200, 45),
            new Color(0.5f, 0.3f, 0.3f), Color.white, 20);
        SetPrivateField(settingsUI, "_resetButton", resetBtn);

        SetPrivateField(settingsUI, "_rootPanel", panel);
        SetPrivateField(settingsUI, "_useAnimation", false);

        panel.SetActive(false);
        return settingsUI;
    }

    private LevelUpUI CreateLevelUpUI(Transform parent)
    {
        var panel = CreatePanel(parent, "LevelUpPanel", new Color(0, 0, 0, 0.92f));
        var levelUpUI = panel.AddComponent<LevelUpUI>();

        // 타이틀
        var titleText = CreateText(panel.transform, "LevelUpTitle", "Level Up!", 48,
            new Vector2(0, 350), new Vector2(400, 70));
        titleText.color = new Color(1f, 0.9f, 0.3f);
        SetPrivateField(levelUpUI, "_titleText", titleText);

        // 레벨 텍스트
        var levelText = CreateText(panel.transform, "LevelText", "Level 1", 28,
            new Vector2(0, 290), new Vector2(300, 40));
        levelText.alignment = TextAnchor.MiddleCenter;
        levelText.color = new Color(0.8f, 0.8f, 0.8f);
        SetPrivateField(levelUpUI, "_levelText", levelText);

        // 아이템 카드 3개
        var cards = new ItemCard[3];
        float cardStartY = 140f;
        float cardSpacing = 170f;

        for (int i = 0; i < 3; i++)
        {
            cards[i] = CreateItemCard(panel.transform, $"ItemCard_{i}",
                new Vector2(0, cardStartY - i * cardSpacing));
        }
        SetPrivateField(levelUpUI, "_itemCards", cards);

        // 스킵 버튼
        var skipBtn = CreateButton(panel.transform, "SkipButton", "Skip",
            new Vector2(-110, -400), new Vector2(180, 50),
            new Color(0.4f, 0.4f, 0.5f), Color.white, 22);
        SetPrivateField(levelUpUI, "_skipButton", skipBtn);

        // 리롤 버튼
        var rerollBtn = CreateButton(panel.transform, "RerollButton", "Reroll (50)",
            new Vector2(110, -400), new Vector2(180, 50),
            new Color(0.5f, 0.4f, 0.2f), Color.white, 20);
        SetPrivateField(levelUpUI, "_rerollButton", rerollBtn);

        // 리롤 비용 텍스트
        var rerollCostText = CreateText(panel.transform, "RerollCostText", "Reroll (50)", 16,
            new Vector2(110, -430), new Vector2(180, 25));
        rerollCostText.alignment = TextAnchor.MiddleCenter;
        rerollCostText.color = new Color(0.7f, 0.7f, 0.7f);
        SetPrivateField(levelUpUI, "_rerollCostText", rerollCostText);

        SetPrivateField(levelUpUI, "_rootPanel", panel);
        SetPrivateField(levelUpUI, "_useAnimation", false);

        panel.SetActive(false);
        return levelUpUI;
    }

    private ItemCard CreateItemCard(Transform parent, string name, Vector2 position)
    {
        // 카드 컨테이너
        var cardGo = new GameObject(name, typeof(RectTransform));
        cardGo.transform.SetParent(parent, false);
        var cardRt = cardGo.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.anchoredPosition = position;
        cardRt.sizeDelta = new Vector2(500, 140);

        // 카드 배경 (= rarityBorder)
        var borderImg = cardGo.AddComponent<Image>();
        borderImg.color = Color.gray;

        // 내부 배경
        var innerBg = new GameObject("InnerBg", typeof(RectTransform));
        innerBg.transform.SetParent(cardGo.transform, false);
        var innerRt = innerBg.GetComponent<RectTransform>();
        innerRt.anchorMin = Vector2.zero;
        innerRt.anchorMax = Vector2.one;
        innerRt.sizeDelta = new Vector2(-6, -6);
        innerRt.anchoredPosition = Vector2.zero;
        var innerImg = innerBg.AddComponent<Image>();
        innerImg.color = new Color(0.15f, 0.15f, 0.25f);

        // 아이콘 (좌측)
        var iconGo = new GameObject("Icon", typeof(RectTransform));
        iconGo.transform.SetParent(cardGo.transform, false);
        var iconRt = iconGo.GetComponent<RectTransform>();
        iconRt.anchorMin = new Vector2(0, 0.5f);
        iconRt.anchorMax = new Vector2(0, 0.5f);
        iconRt.anchoredPosition = new Vector2(50, 0);
        iconRt.sizeDelta = new Vector2(60, 60);
        var iconImg = iconGo.AddComponent<Image>();
        iconImg.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);

        // 이름 텍스트
        var nameText = CreateText(cardGo.transform, "NameText", "Item", 22,
            new Vector2(0, 20), new Vector2(280, 30));
        nameText.alignment = TextAnchor.MiddleLeft;
        nameText.color = Color.white;
        var nameRt = nameText.GetComponent<RectTransform>();
        nameRt.anchorMin = new Vector2(0, 0.5f);
        nameRt.anchorMax = new Vector2(0, 0.5f);
        nameRt.anchoredPosition = new Vector2(230, 20);

        // 설명 텍스트
        var descText = CreateText(cardGo.transform, "DescText", "Description", 16,
            new Vector2(0, -15), new Vector2(280, 25));
        descText.alignment = TextAnchor.MiddleLeft;
        descText.color = new Color(0.7f, 0.7f, 0.7f);
        var descRt = descText.GetComponent<RectTransform>();
        descRt.anchorMin = new Vector2(0, 0.5f);
        descRt.anchorMax = new Vector2(0, 0.5f);
        descRt.anchoredPosition = new Vector2(230, -15);

        // 레벨 텍스트 (우측)
        var lvText = CreateText(cardGo.transform, "LevelText", "Lv.1", 20,
            new Vector2(0, 0), new Vector2(60, 30));
        lvText.alignment = TextAnchor.MiddleRight;
        lvText.color = new Color(0.9f, 0.85f, 0.3f);
        var lvRt = lvText.GetComponent<RectTransform>();
        lvRt.anchorMin = new Vector2(1, 0.5f);
        lvRt.anchorMax = new Vector2(1, 0.5f);
        lvRt.anchoredPosition = new Vector2(-30, 0);

        // 선택 버튼 (전체 카드 영역)
        var selectBtn = cardGo.AddComponent<Button>();
        selectBtn.targetGraphic = borderImg;

        // ItemCard 컴포넌트 (Awake 즉시 실행 → _selectButton은 null)
        var card = cardGo.AddComponent<ItemCard>();
        SetPrivateField(card, "_iconImage", iconImg);
        SetPrivateField(card, "_nameText", nameText);
        SetPrivateField(card, "_descriptionText", descText);
        SetPrivateField(card, "_levelText", lvText);
        SetPrivateField(card, "_selectButton", selectBtn);
        SetPrivateField(card, "_rarityBorder", borderImg);

        // ItemCard.Awake()가 _selectButton=null로 실행되어 리스너가 안 걸림
        // 수동으로 버튼 → OnSelected 이벤트 연결
        selectBtn.onClick.AddListener(() =>
        {
            var evtField = typeof(ItemCard).GetField("OnSelected",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (evtField != null)
            {
                var handler = evtField.GetValue(card) as System.Action;
                handler?.Invoke();
            }
        });

        cardGo.SetActive(false);
        return card;
    }

    #endregion

    #region UI 헬퍼

    private GameObject CreatePanel(Transform parent, string name, Color bgColor)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;

        if (bgColor.a > 0)
        {
            var img = go.AddComponent<Image>();
            img.color = bgColor;
        }

        return go;
    }

    private Text CreateText(Transform parent, string name, string text,
        int fontSize, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        var tmp = go.AddComponent<Text>();
        tmp.font = _defaultFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAnchor.MiddleCenter;
        tmp.horizontalOverflow = HorizontalWrapMode.Overflow;
        tmp.verticalOverflow = VerticalWrapMode.Overflow;

        return tmp;
    }

    private Button CreateButton(Transform parent, string name, string label,
        Vector2 position, Vector2 size, Color bgColor, Color textColor, int fontSize)
    {
        // 버튼 배경 (Image + Button)
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        // 버튼 텍스트를 부모 패널의 자식으로 생성 (같은 위치에 오버레이)
        // CreateText는 이미 작동하므로 동일한 방식 사용
        var overlayText = CreateText(parent, name + "Label", label, fontSize, position, size);
        overlayText.alignment = TextAnchor.MiddleCenter;
        overlayText.color = textColor;
        overlayText.raycastTarget = false; // 클릭이 버튼으로 전달되도록

        return btn;
    }

    private Toggle CreateToggle(Transform parent, string name, string label,
        Vector2 position, bool defaultValue)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(300, 40);

        // 배경 (체크박스 영역)
        var bgGo = new GameObject("Background", typeof(RectTransform));
        bgGo.transform.SetParent(go.transform, false);
        var bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(1, 0.5f);
        bgRt.anchorMax = new Vector2(1, 0.5f);
        bgRt.anchoredPosition = new Vector2(-20, 0);
        bgRt.sizeDelta = new Vector2(36, 36);
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.25f, 0.35f);

        // 체크마크
        var checkGo = new GameObject("Checkmark", typeof(RectTransform));
        checkGo.transform.SetParent(bgGo.transform, false);
        var checkRt = checkGo.GetComponent<RectTransform>();
        checkRt.anchorMin = Vector2.zero;
        checkRt.anchorMax = Vector2.one;
        checkRt.sizeDelta = new Vector2(-8, -8);
        checkRt.anchoredPosition = Vector2.zero;
        var checkImg = checkGo.AddComponent<Image>();
        checkImg.color = new Color(0.4f, 0.8f, 0.4f);

        // Toggle 컴포넌트
        var toggle = go.AddComponent<Toggle>();
        toggle.targetGraphic = bgImg;
        toggle.graphic = checkImg;
        toggle.isOn = defaultValue;

        // 라벨
        var labelText = CreateText(go.transform, name + "Label", label, 22,
            new Vector2(-50, 0), new Vector2(200, 30));
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.color = Color.white;
        var labelRt = labelText.GetComponent<RectTransform>();
        labelRt.anchorMin = new Vector2(0, 0.5f);
        labelRt.anchorMax = new Vector2(0, 0.5f);
        labelRt.anchoredPosition = new Vector2(100, 0);

        return toggle;
    }

    private Slider CreateSlider(Transform parent, string name,
        Vector2 position, float min, float max, float defaultValue, bool wholeNumbers = false)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(260, 30);

        // 배경 트랙
        var bgGo = new GameObject("Background", typeof(RectTransform));
        bgGo.transform.SetParent(go.transform, false);
        var bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.sizeDelta = Vector2.zero;
        bgRt.anchoredPosition = Vector2.zero;
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.25f, 0.35f);

        // Fill 영역
        var fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
        fillAreaGo.transform.SetParent(go.transform, false);
        var fillAreaRt = fillAreaGo.GetComponent<RectTransform>();
        fillAreaRt.anchorMin = new Vector2(0, 0.25f);
        fillAreaRt.anchorMax = new Vector2(1, 0.75f);
        fillAreaRt.sizeDelta = new Vector2(-20, 0);
        fillAreaRt.anchoredPosition = Vector2.zero;

        var fillGo = new GameObject("Fill", typeof(RectTransform));
        fillGo.transform.SetParent(fillAreaGo.transform, false);
        var fillRt = fillGo.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = new Vector2(0, 1);
        fillRt.sizeDelta = Vector2.zero;
        fillRt.anchoredPosition = Vector2.zero;
        var fillImg = fillGo.AddComponent<Image>();
        fillImg.color = new Color(0.39f, 0.4f, 0.95f);

        // Handle 영역
        var handleAreaGo = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleAreaGo.transform.SetParent(go.transform, false);
        var handleAreaRt = handleAreaGo.GetComponent<RectTransform>();
        handleAreaRt.anchorMin = new Vector2(0, 0);
        handleAreaRt.anchorMax = new Vector2(1, 1);
        handleAreaRt.sizeDelta = new Vector2(-20, 0);
        handleAreaRt.anchoredPosition = Vector2.zero;

        var handleGo = new GameObject("Handle", typeof(RectTransform));
        handleGo.transform.SetParent(handleAreaGo.transform, false);
        var handleRt = handleGo.GetComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(24, 0);
        handleRt.anchoredPosition = Vector2.zero;
        var handleImg = handleGo.AddComponent<Image>();
        handleImg.color = Color.white;

        // Slider 컴포넌트
        var slider = go.AddComponent<Slider>();
        slider.targetGraphic = handleImg;
        slider.fillRect = fillRt;
        slider.handleRect = handleRt;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = defaultValue;
        slider.wholeNumbers = wholeNumbers;

        return slider;
    }

    private void WireLevelUpEvents(LevelUpUI levelUpUI)
    {
        if (levelUpUI == null) return;

        levelUpUI.OnItemSelected += (index) =>
        {
            var pm = ProgressionManager.Instance;
            if (pm != null) pm.SelectItem(index);
        };

        levelUpUI.OnSkipped += () =>
        {
            var pm = ProgressionManager.Instance;
            if (pm != null) pm.SkipLevelUpSelection();
        };

        levelUpUI.OnRerolled += () =>
        {
            var pm = ProgressionManager.Instance;
            if (pm != null) pm.RerollChoices();
        };
    }

    private void WireSaveEvents(SettingsUI settingsUI)
    {
        if (settingsUI == null) return;

        // SettingsUI의 OnSettingsChanged 이벤트 구독
        // SettingsUI.OnClose 시 SaveManager에 설정 저장
        // SettingsUI에는 직접 이벤트가 없으므로 _closeButton에 추가 리스너 등록
        var closeBtn = GetPrivateField<Button>(settingsUI, "_closeButton");
        if (closeBtn != null)
        {
            closeBtn.onClick.AddListener(() =>
            {
                var sm = SaveManager.Instance;
                if (sm != null && sm.CurrentData != null)
                {
                    // 현재 설정값 읽기
                    var soundToggle = GetPrivateField<UnityEngine.UI.Toggle>(settingsUI, "_soundToggle");
                    var masterVolSlider = GetPrivateField<Slider>(settingsUI, "_masterVolumeSlider");
                    var mergeSpeedSlider = GetPrivateField<Slider>(settingsUI, "_mergeSpeedSlider");
                    var vibrationToggle = GetPrivateField<UnityEngine.UI.Toggle>(settingsUI, "_vibrationToggle");

                    float masterVol = masterVolSlider != null ? masterVolSlider.value : 1f;
                    int mergeSpeed = mergeSpeedSlider != null ? (int)mergeSpeedSlider.value : 150;
                    bool vibration = vibrationToggle != null ? vibrationToggle.isOn : true;

                    sm.UpdateSettings(masterVol, 1f, 1f, vibration, 0, mergeSpeed, false);
                    Debug.Log("[RuntimeBootstrap] Settings saved to SaveManager");
                }
            });
        }
    }

    private void WireAdEvents(UIManager uiManager, GameOverUI gameOverUI)
    {
        if (uiManager == null) return;

        // UIManager.WatchAd → AdManager.ShowRewardedAd(ExtraLife)
        uiManager.SetWatchAdAction(() =>
        {
            var adManager = AdManager.Instance;
            if (adManager != null)
            {
                adManager.ShowRewardedAd(RewardType.ExtraLife, (rewarded) =>
                {
                    if (rewarded)
                    {
                        Debug.Log("[RuntimeBootstrap] Ad reward granted - restarting game");
                        // 게임 재시작으로 이어하기 구현
                        if (gameOverUI != null) gameOverUI.Hide();
                        GameManager.Instance?.RestartGame();
                    }
                });
            }
            else
            {
                Debug.LogWarning("[RuntimeBootstrap] AdManager not available");
            }
        });

        // AdManager 보상 이벤트 구독
        var am = AdManager.Instance;
        if (am == null)
        {
            // Start()에서 초기화되므로 Awake 시점에는 Instance가 이미 있음
            am = FindObjectOfType<AdManager>();
        }
        if (am != null)
        {
            am.OnAdCompleted += (rewarded) =>
            {
                // 광고 완료 시 GameOverUI 광고 패널 숨기기
                if (rewarded && gameOverUI != null)
                {
                    var adPanel = GetPrivateField<GameObject>(gameOverUI, "_adRewardPanel");
                    if (adPanel != null) adPanel.SetActive(false);
                }
            };
        }
    }

    private T GetPrivateField<T>(object target, string fieldName) where T : class
    {
        var field = target.GetType().GetField(fieldName,
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            return field.GetValue(target) as T;
        }
        // 부모 클래스에서도 찾기
        var baseField = target.GetType().BaseType?.GetField(fieldName,
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);
        return baseField?.GetValue(target) as T;
    }

    private ShopUI CreateShopUI(Transform parent)
    {
        var panel = CreatePanel(parent, "ShopPanel", new Color(0, 0, 0, 0.95f));
        var shopUI = panel.AddComponent<ShopUI>();

        // 타이틀
        CreateText(panel.transform, "ShopTitle", "Shop", 42,
            new Vector2(0, 380), new Vector2(400, 60)).color = new Color(1f, 0.85f, 0.3f);

        // 상품 카드 5개
        int maxProducts = 5;
        var nameTexts = new UnityEngine.UI.Text[maxProducts];
        var priceTexts = new UnityEngine.UI.Text[maxProducts];
        var descTexts = new UnityEngine.UI.Text[maxProducts];
        var purchaseButtons = new Button[maxProducts];

        float startY = 280f;
        float rowHeight = 110f;

        for (int i = 0; i < maxProducts; i++)
        {
            float y = startY - i * rowHeight;

            // 행 배경
            var rowBg = new GameObject($"ProductRow_{i}", typeof(RectTransform));
            rowBg.transform.SetParent(panel.transform, false);
            var rowRt = rowBg.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0.5f, 0.5f);
            rowRt.anchorMax = new Vector2(0.5f, 0.5f);
            rowRt.anchoredPosition = new Vector2(0, y);
            rowRt.sizeDelta = new Vector2(500, 90);
            var rowImg = rowBg.AddComponent<Image>();
            rowImg.color = new Color(0.15f, 0.15f, 0.25f, 0.8f);
            rowImg.raycastTarget = false;

            // 상품 이름
            nameTexts[i] = CreateText(panel.transform, $"ProductName_{i}", "", 22,
                new Vector2(-80, y + 18), new Vector2(280, 30));
            nameTexts[i].alignment = TextAnchor.MiddleLeft;
            nameTexts[i].color = Color.white;

            // 상품 설명
            descTexts[i] = CreateText(panel.transform, $"ProductDesc_{i}", "", 16,
                new Vector2(-80, y - 10), new Vector2(280, 25));
            descTexts[i].alignment = TextAnchor.MiddleLeft;
            descTexts[i].color = new Color(0.7f, 0.7f, 0.7f);

            // 가격 텍스트
            priceTexts[i] = CreateText(panel.transform, $"ProductPrice_{i}", "", 20,
                new Vector2(160, y + 18), new Vector2(120, 30));
            priceTexts[i].alignment = TextAnchor.MiddleRight;
            priceTexts[i].color = new Color(1f, 0.9f, 0.3f);

            // 구매 버튼
            purchaseButtons[i] = CreateButton(panel.transform, $"BuyButton_{i}", "Buy",
                new Vector2(170, y - 12), new Vector2(100, 35),
                new Color(0.2f, 0.6f, 0.3f), Color.white, 18);

            // 클릭 이벤트 연결
            int idx = i;
            purchaseButtons[i].onClick.AddListener(() => shopUI.OnPurchaseClicked(idx));
        }

        SetPrivateField(shopUI, "_productNameTexts", nameTexts);
        SetPrivateField(shopUI, "_productPriceTexts", priceTexts);
        SetPrivateField(shopUI, "_productDescTexts", descTexts);
        SetPrivateField(shopUI, "_purchaseButtons", purchaseButtons);

        // 상태 텍스트
        var statusText = CreateText(panel.transform, "StatusText", "", 18,
            new Vector2(0, -300), new Vector2(400, 30));
        statusText.alignment = TextAnchor.MiddleCenter;
        statusText.color = new Color(0.7f, 1f, 0.7f);
        SetPrivateField(shopUI, "_statusText", statusText);

        // 닫기 버튼
        var closeBtn = CreateButton(panel.transform, "CloseButton", "Close",
            new Vector2(0, -370), new Vector2(200, 55),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 24);
        SetPrivateField(shopUI, "_closeButton", closeBtn);

        SetPrivateField(shopUI, "_rootPanel", panel);
        SetPrivateField(shopUI, "_useAnimation", false);

        panel.SetActive(false);
        return shopUI;
    }

    private RankingUI CreateRankingUI(Transform parent)
    {
        var panel = CreatePanel(parent, "RankingPanel", new Color(0, 0, 0, 0.95f));
        var rankingUI = panel.AddComponent<RankingUI>();

        // 타이틀
        CreateText(panel.transform, "RankingTitle", "Ranking", 42,
            new Vector2(0, 380), new Vector2(400, 60)).color = Color.white;

        // 탭 버튼
        var globalTabBtn = CreateButton(panel.transform, "GlobalTabButton", "Global",
            new Vector2(-80, 310), new Vector2(140, 45),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 20);
        SetPrivateField(rankingUI, "_globalTabButton", globalTabBtn);

        var dailyTabBtn = CreateButton(panel.transform, "DailyTabButton", "Daily",
            new Vector2(80, 310), new Vector2(140, 45),
            new Color(0.3f, 0.3f, 0.4f), Color.white, 20);
        SetPrivateField(rankingUI, "_dailyTabButton", dailyTabBtn);

        // 로딩 텍스트
        var loadingText = CreateText(panel.transform, "LoadingText", "Loading...", 24,
            new Vector2(0, 0), new Vector2(300, 40));
        loadingText.alignment = TextAnchor.MiddleCenter;
        loadingText.color = new Color(0.7f, 0.7f, 0.7f);
        SetPrivateField(rankingUI, "_loadingText", loadingText);

        // 랭킹 엔트리 (10행)
        int entryCount = 10;
        var rankTexts = new UnityEngine.UI.Text[entryCount];
        var nameTexts = new UnityEngine.UI.Text[entryCount];
        var scoreTexts = new UnityEngine.UI.Text[entryCount];

        float startY = 260f;
        float rowHeight = 48f;

        for (int i = 0; i < entryCount; i++)
        {
            float y = startY - i * rowHeight;

            // 순위
            rankTexts[i] = CreateText(panel.transform, $"Rank_{i}", "", 20,
                new Vector2(-200, y), new Vector2(70, 35));
            rankTexts[i].alignment = TextAnchor.MiddleRight;
            rankTexts[i].color = Color.white;

            // 이름
            nameTexts[i] = CreateText(panel.transform, $"Name_{i}", "", 20,
                new Vector2(-30, y), new Vector2(240, 35));
            nameTexts[i].alignment = TextAnchor.MiddleLeft;
            nameTexts[i].color = Color.white;

            // 점수
            scoreTexts[i] = CreateText(panel.transform, $"Score_{i}", "", 20,
                new Vector2(190, y), new Vector2(150, 35));
            scoreTexts[i].alignment = TextAnchor.MiddleRight;
            scoreTexts[i].color = Color.white;

            // 구분선 (짝수 행 배경)
            if (i % 2 == 0)
            {
                var rowBg = new GameObject($"RowBg_{i}", typeof(RectTransform));
                rowBg.transform.SetParent(panel.transform, false);
                var rowRt = rowBg.GetComponent<RectTransform>();
                rowRt.anchorMin = new Vector2(0.5f, 0.5f);
                rowRt.anchorMax = new Vector2(0.5f, 0.5f);
                rowRt.anchoredPosition = new Vector2(0, y);
                rowRt.sizeDelta = new Vector2(500, rowHeight);
                var rowImg = rowBg.AddComponent<Image>();
                rowImg.color = new Color(1f, 1f, 1f, 0.03f);
                rowImg.raycastTarget = false;
                // 배경을 텍스트 뒤로 이동
                rowBg.transform.SetAsFirstSibling();
            }
        }

        SetPrivateField(rankingUI, "_rankTexts", rankTexts);
        SetPrivateField(rankingUI, "_nameTexts", nameTexts);
        SetPrivateField(rankingUI, "_scoreTexts", scoreTexts);

        // 내 순위 텍스트 (하단)
        var myRankText = CreateText(panel.transform, "MyRankText", "", 22,
            new Vector2(0, -280), new Vector2(500, 40));
        myRankText.alignment = TextAnchor.MiddleCenter;
        myRankText.color = new Color(0.39f, 0.4f, 0.95f);
        SetPrivateField(rankingUI, "_myRankText", myRankText);

        // 닫기 버튼
        var closeBtn = CreateButton(panel.transform, "CloseButton", "Close",
            new Vector2(0, -360), new Vector2(200, 55),
            new Color(0.39f, 0.4f, 0.95f), Color.white, 24);
        SetPrivateField(rankingUI, "_closeButton", closeBtn);

        SetPrivateField(rankingUI, "_rootPanel", panel);

        panel.SetActive(false);
        return rankingUI;
    }

    #endregion

    #region 성장 시스템

    private void SetupProgressionSystem()
    {
        if (FindObjectOfType<ProgressionManager>() != null) return;

        // ItemDatabase 동적 생성 (10개 기본 아이템)
        var itemDatabase = CreateItemDatabase();

        // ProgressionManager 생성
        var go = new GameObject("ProgressionManager");
        var pm = go.AddComponent<ProgressionManager>();
        // Awake()에서 Initialize() 실행됨 (이 시점에 _itemDatabase=null이지만 문제없음)
        SetPrivateField(pm, "_itemDatabase", itemDatabase);

        Debug.Log("[RuntimeBootstrap] ProgressionManager created with ItemDatabase");
    }

    private ItemDatabase CreateItemDatabase()
    {
        var db = ScriptableObject.CreateInstance<ItemDatabase>();

        var items = new System.Collections.Generic.List<Item>
        {
            new Item
            {
                id = "score_booster", displayName = "점수 부스터",
                description = "획득 점수 +{0}",
                itemType = ItemType.ScoreBooster, rarity = ItemRarity.Common,
                baseValue = 0.1f, valuePerLevel = 0.1f, maxLevel = 5
            },
            new Item
            {
                id = "exp_booster", displayName = "경험치 부스터",
                description = "획득 경험치 +{0}",
                itemType = ItemType.ExpBooster, rarity = ItemRarity.Common,
                baseValue = 0.1f, valuePerLevel = 0.1f, maxLevel = 5
            },
            new Item
            {
                id = "combo_extender", displayName = "콤보 연장",
                description = "콤보 유지 시간 +{0}초",
                itemType = ItemType.ComboExtender, rarity = ItemRarity.Rare,
                baseValue = 0.5f, valuePerLevel = 0.5f, maxLevel = 5
            },
            new Item
            {
                id = "random_remover", displayName = "랜덤 제거",
                description = "{0}회 드롭마다 랜덤 블록 제거",
                itemType = ItemType.RandomBlockRemover, rarity = ItemRarity.Rare,
                baseValue = 10f, valuePerLevel = -1f, maxLevel = 5
            },
            new Item
            {
                id = "block_converter", displayName = "블록 변환",
                description = "{0}회 드롭마다 블록 변환",
                itemType = ItemType.BlockConverter, rarity = ItemRarity.Rare,
                baseValue = 15f, valuePerLevel = -2f, maxLevel = 5
            },
            new Item
            {
                id = "start_level", displayName = "고급 블록",
                description = "블록 시작 레벨 +{0}",
                itemType = ItemType.StartLevelUp, rarity = ItemRarity.Epic,
                baseValue = 1f, valuePerLevel = 1f, maxLevel = 3
            },
            new Item
            {
                id = "merge_range", displayName = "확장 병합",
                description = "병합 범위 +{0}칸",
                itemType = ItemType.MergeRangeUp, rarity = ItemRarity.Epic,
                baseValue = 1f, valuePerLevel = 1f, maxLevel = 3
            },
            new Item
            {
                id = "magnet", displayName = "자석",
                description = "같은 블록 끌어당김 (강도: {0})",
                itemType = ItemType.Magnet, rarity = ItemRarity.Legendary,
                baseValue = 1f, valuePerLevel = 0.5f, maxLevel = 5
            },
            new Item
            {
                id = "double_score", displayName = "더블 점수",
                description = "점수 2배 확률 {0}",
                itemType = ItemType.DoubleScore, rarity = ItemRarity.Legendary,
                baseValue = 0.05f, valuePerLevel = 0.05f, maxLevel = 5
            },
            new Item
            {
                id = "bomb", displayName = "폭탄",
                description = "주변 블록 제거 (범위: {0})",
                itemType = ItemType.Bomb, rarity = ItemRarity.Legendary,
                baseValue = 1f, valuePerLevel = 1f, maxLevel = 3
            }
        };

        SetPrivateField(db, "_allItems", items);
        Debug.Log($"[RuntimeBootstrap] ItemDatabase created with {items.Count} items");
        return db;
    }

    #endregion

    #region 저장 시스템

    private void SetupSaveSystem()
    {
        if (FindObjectOfType<SaveManager>() != null) return;

        var go = new GameObject("SaveManager");
        var saveManager = go.AddComponent<SaveManager>(); // Awake()에서 DontDestroyOnLoad + 싱글톤 설정
        // Start()에서 Initialize() → Load() 호출됨

#if UNITY_WEBGL && !UNITY_EDITOR
        // WebGL은 파일시스템 접근 제한 → PlayerPrefs 사용
        SetPrivateField(saveManager, "_useFileStorage", false);
#endif

        Debug.Log("[RuntimeBootstrap] SaveManager created");
    }

    #endregion

    #region 네트워크 시스템

    private void SetupNetworkSystem()
    {
        // AuthManager 생성 (RankingManager보다 먼저 - RankingManager가 AuthManager 참조)
        if (FindObjectOfType<AuthManager>() == null)
        {
            var authGo = new GameObject("AuthManager");
            authGo.AddComponent<AuthManager>(); // Awake()에서 Initialize() → AppId 생성 + 프로필 로드
            Debug.Log("[RuntimeBootstrap] AuthManager created");
        }

        // RankingManager 생성
        if (FindObjectOfType<RankingManager>() == null)
        {
            var rankingGo = new GameObject("RankingManager");
            rankingGo.AddComponent<RankingManager>(); // Awake()에서 싱글톤 + DontDestroyOnLoad
            Debug.Log("[RuntimeBootstrap] RankingManager created");
        }
    }

    #endregion

    #region 수익화 시스템

    private void SetupMonetizationSystem()
    {
        // AdManager 생성
        if (FindObjectOfType<AdManager>() == null)
        {
            var adGo = new GameObject("AdManager");
            adGo.AddComponent<AdManager>(); // Awake()에서 DontDestroyOnLoad + 싱글톤, Start()에서 Initialize()
            Debug.Log("[RuntimeBootstrap] AdManager created");
        }

        // IAPManager 생성
        if (FindObjectOfType<IAPManager>() == null)
        {
            var iapGo = new GameObject("IAPManager");
            iapGo.AddComponent<IAPManager>(); // Awake()에서 DontDestroyOnLoad + 싱글톤, Start()에서 Initialize()
            Debug.Log("[RuntimeBootstrap] IAPManager created");
        }
    }

    #endregion

    #region 사운드 시스템

    private void SetupSoundSystem()
    {
        if (FindObjectOfType<SoundManager>() != null) return;

        // SoundPool은 SoundManager.Initialize()에서 SoundPool.Instance로 자동 생성됨

        // SoundData 생성 (프로시저럴 AudioClip 포함)
        var soundData = ScriptableObject.CreateInstance<SoundData>();
        PopulateSoundData(soundData);

        // SoundManager 생성
        var go = new GameObject("SoundManager");
        var soundManager = go.AddComponent<SoundManager>();
        // Awake()에서 DontDestroyOnLoad + Initialize() 실행됨
        // _soundData 설정
        SetPrivateField(soundManager, "_soundData", soundData);

        Debug.Log("[RuntimeBootstrap] SoundManager created with procedural audio");
    }

    private void PopulateSoundData(SoundData soundData)
    {
        int sampleRate = 44100;

        // 블록별 사운드 생성
        int typeCount = BlockTypeExtensions.GetBlockTypeCount();
        soundData.blockSounds = new BlockSoundEntry[typeCount];

        for (int i = 0; i < typeCount; i++)
        {
            var type = (BlockType)i;
            soundData.blockSounds[i] = new BlockSoundEntry
            {
                blockType = type,
                dropSound = GenerateDropSound(type, sampleRate),
                mergeSound = GenerateMergeSound(type, sampleRate),
                volume = 1f,
                pitchOffset = 0f
            };
        }

        // UI 사운드
        soundData.uiSounds = new UISoundEntry[]
        {
            new UISoundEntry { soundType = UISoundType.ButtonClick, clip = GenerateClickSound(sampleRate), volume = 0.7f },
            new UISoundEntry { soundType = UISoundType.GameOver, clip = GenerateGameOverSound(sampleRate), volume = 1f },
            new UISoundEntry { soundType = UISoundType.LevelUp, clip = GenerateLevelUpSound(sampleRate), volume = 1f },
            new UISoundEntry { soundType = UISoundType.GameStart, clip = GenerateClickSound(sampleRate), volume = 0.8f },
        };

        // 공용 사운드
        soundData.comboSound = GenerateComboSound(sampleRate);
        soundData.comboBreakSound = GenerateComboBreakSound(sampleRate);
        soundData.levelUpSound = GenerateLevelUpSound(sampleRate);
        soundData.gameOverSound = GenerateGameOverSound(sampleRate);

        // BGM은 null (프로시저럴 BGM은 부자연스러우므로 생략)
    }

    private AudioClip GenerateDropSound(BlockType type, int sampleRate)
    {
        float duration = 0.12f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        // 블록 타입별 주파수 설정
        float freq;
        switch (type)
        {
            case BlockType.Metal:  freq = 1200f; break;
            case BlockType.Gem:    freq = 1600f; break;
            case BlockType.Glass:  freq = 2000f; break;
            case BlockType.Gravel: freq = 300f;  break;
            case BlockType.Wood:   freq = 500f;  break;
            case BlockType.Earth:  freq = 200f;  break;
            case BlockType.Water:  freq = 800f;  break;
            case BlockType.Fire:   freq = 600f;  break;
            default:               freq = 440f;  break;
        }

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration); // 선형 감쇠
            envelope = envelope * envelope; // 지수 감쇠

            if (type == BlockType.Gravel || type == BlockType.Earth)
            {
                // 노이즈 기반
                data[i] = (Random.value * 2f - 1f) * envelope * 0.4f;
            }
            else if (type == BlockType.Water)
            {
                // 주파수 스윕 (물방울)
                float sweepFreq = freq * (1f + t * 3f);
                data[i] = Mathf.Sin(2f * Mathf.PI * sweepFreq * t) * envelope * 0.35f;
            }
            else
            {
                // 사인파 + 약간의 하모닉
                data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.6f +
                           Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.2f) * envelope * 0.35f;
            }
        }

        var clip = AudioClip.Create($"Drop_{type}", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateMergeSound(BlockType type, int sampleRate)
    {
        float duration = 0.25f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        float baseFreq;
        switch (type)
        {
            case BlockType.Metal:  baseFreq = 800f;  break;
            case BlockType.Gem:    baseFreq = 1200f; break;
            case BlockType.Glass:  baseFreq = 1500f; break;
            case BlockType.Gravel: baseFreq = 250f;  break;
            case BlockType.Wood:   baseFreq = 400f;  break;
            case BlockType.Earth:  baseFreq = 180f;  break;
            case BlockType.Water:  baseFreq = 600f;  break;
            case BlockType.Fire:   baseFreq = 500f;  break;
            default:               baseFreq = 440f;  break;
        }

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            envelope = envelope * envelope;

            // 상승 주파수 (병합 느낌)
            float freq = baseFreq * (1f + t * 2f);
            data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.5f +
                       Mathf.Sin(2f * Mathf.PI * freq * 1.5f * t) * 0.25f) * envelope * 0.4f;
        }

        var clip = AudioClip.Create($"Merge_{type}", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateClickSound(int sampleRate)
    {
        float duration = 0.06f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            data[i] = Mathf.Sin(2f * Mathf.PI * 1000f * t) * envelope * envelope * 0.3f;
        }

        var clip = AudioClip.Create("UIClick", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateComboSound(int sampleRate)
    {
        float duration = 0.2f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            // 상승 아르페지오
            float freq = 600f + t * 2000f;
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.35f;
        }

        var clip = AudioClip.Create("Combo", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateComboBreakSound(int sampleRate)
    {
        float duration = 0.3f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            // 하강 톤
            float freq = 500f - t * 300f;
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * envelope * 0.3f;
        }

        var clip = AudioClip.Create("ComboBreak", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateLevelUpSound(int sampleRate)
    {
        float duration = 0.4f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = (t < 0.05f) ? (t / 0.05f) : (1f - ((t - 0.05f) / (duration - 0.05f)));
            // 3음 아르페지오: C5 → E5 → G5
            float freq;
            if (t < 0.13f) freq = 523f;      // C5
            else if (t < 0.26f) freq = 659f;  // E5
            else freq = 784f;                  // G5
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.4f;
        }

        var clip = AudioClip.Create("LevelUp", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip GenerateGameOverSound(int sampleRate)
    {
        float duration = 0.5f;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            // 하강 톤 (슬픈 느낌)
            float freq = 400f - t * 200f;
            data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.4f +
                       Mathf.Sin(2f * Mathf.PI * freq * 0.5f * t) * 0.2f) * envelope * 0.4f;
        }

        var clip = AudioClip.Create("GameOver", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName,
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(target, value);
        }
        else
        {
            // 부모 클래스에서 찾기
            var baseField = target.GetType().BaseType?.GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            if (baseField != null)
            {
                baseField.SetValue(target, value);
            }
            else
            {
                Debug.LogWarning($"[RuntimeBootstrap] Field '{fieldName}' not found on {target.GetType().Name}");
            }
        }
    }

    #endregion
}
