# UI 모듈

## 개요
게임의 모든 사용자 인터페이스를 담당하는 모듈입니다. 메뉴, 게임 화면, 설정 등을 포함합니다.

## 책임
- 메인 메뉴 UI
- 게임 화면 UI (점수, 콤보, 아이템)
- 헥사곤 그리드 렌더링
- 드롭 위치 미리보기
- 설정 화면
- 일시정지/게임오버 화면
- 레벨업 선택 화면

## 파일 구조
```
UI/
├── README.md
├── UIManager.cs          # UI 관리자
├── MainMenuUI.cs         # 메인 메뉴
├── GameUI.cs             # 게임 화면 UI
├── GridRenderer.cs       # 그리드 렌더링
├── SettingsUI.cs         # 설정 화면
├── PauseMenuUI.cs        # 일시정지 메뉴
├── GameOverUI.cs         # 게임오버 화면
├── LevelUpUI.cs          # 레벨업 선택 화면
└── ItemButton.cs         # 아이템 버튼
```

## 화면 레이아웃

### 게임 화면
```
┌─────────────────────────────────────┐
│  [⚙]  [🏆]     Score: 12,345       │  ← 상단 바 (최소화)
├─────────────────────────────────────┤
│                                     │
│         ┌───┐ ┌───┐ ┌───┐         │
│        │ ● │ │ ● │ │ ● │          │
│         └───┘ └───┘ └───┘         │
│        ┌───┐ ┌───┐ ┌───┐ ┌───┐   │
│       │ ● │ │ ● │ │ ● │ │ ● │    │  ← 헥사곤 그리드 (최대화)
│        └───┘ └───┘ └───┘ └───┘   │
│         ┌───┐ ┌───┐ ┌───┐        │
│        │ ● │ │ ● │ │ ● │         │
│         └───┘ └───┘ └───┘        │
│                                     │
├─────────────────────────────────────┤
│  [다음]    Combo: 5    [🎁][💎][⚡]│  ← 하단 바 (최소화)
└─────────────────────────────────────┘
```

### 디자인 원칙
- **그리드 최대화:** 상단/하단 바를 최소화하여 그리드 영역 최대화
- **반응형:** 다양한 화면 크기에 대응
- **직관적:** 버튼에 아이콘 사용

## 주요 클래스

### UIManager
```csharp
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    // 화면 전환
    public void ShowMainMenu();
    public void ShowGameUI();
    public void ShowPauseMenu();
    public void ShowGameOver(int score, int highScore);
    public void ShowLevelUpSelection(List<Item> items);
    public void ShowSettings();

    // UI 업데이트
    public void UpdateScore(int score);
    public void UpdateCombo(int combo);
    public void UpdateLevel(int level);
    public void UpdateExpBar(float progress);
}
```

### GridRenderer
```csharp
public class GridRenderer : MonoBehaviour
{
    public int GridWidth { get; private set; }
    public int GridHeight { get; private set; }

    public void RenderGrid();
    public Vector2Int WorldToGrid(Vector3 worldPos);
    public Vector3 GridToWorld(Vector2Int gridPos);

    // 드롭 미리보기
    public void ShowDropPreview(Vector2Int position);
    public void HideDropPreview();
    public void UpdateDropPreview(Vector3 mousePosition);
}
```

### GameUI
```csharp
public class GameUI : MonoBehaviour
{
    [Header("상단 바")]
    public Button settingsButton;
    public Button rankingButton;
    public Text scoreText;

    [Header("하단 바")]
    public Image nextBlockPreview;
    public Text comboText;
    public Button[] itemButtons;

    public void SetScore(int score);
    public void SetCombo(int combo);
    public void SetNextBlock(BlockType type);
}
```

### SettingsUI
```csharp
public class SettingsUI : MonoBehaviour
{
    [Header("사운드")]
    public Toggle soundToggle;
    public Toggle vibrationToggle;

    [Header("애니메이션 속도")]
    public Slider dropSpeedSlider;    // 0~1000ms
    public Slider mergeSpeedSlider;   // 0~1000ms

    [Header("게임플레이")]
    public Toggle dropDuringMergeToggle;

    public void LoadSettings();
    public void SaveSettings();
}
```

### LevelUpUI
```csharp
public class LevelUpUI : MonoBehaviour
{
    public ItemCard[] itemCards;  // 3개

    public void ShowItems(List<Item> items);
    public void OnItemSelected(int index);

    public event Action<Item> OnItemChosen;
}
```

## 드롭 위치 미리보기

```csharp
// 마우스/터치 위치에 드롭 위치 음영 표시
// 클릭 시점뿐 아니라 호버 시점에도 표시

void Update()
{
    if (GameManager.Instance.CurrentState == GameState.Playing)
    {
        Vector3 mousePos = Input.mousePosition;
        Vector2Int gridPos = gridRenderer.WorldToGrid(mousePos);

        if (IsValidDropPosition(gridPos))
        {
            gridRenderer.ShowDropPreview(gridPos);
        }
        else
        {
            gridRenderer.HideDropPreview();
        }
    }
}
```

## 알려진 버그 및 수정 필요

| 버그 | 설명 | 상태 |
|------|------|------|
| 하단 3번째 아이템 | 버튼 반응 없음 | 미해결 |
| 우상단 2번째 아이콘 | 버튼 반응 없음 | 미해결 |
| 우상단 3번째 아이콘 | 버튼 반응 없음 | 미해결 |
| 우상단 4번째 아이콘 | 버튼 반응 없음 | 미해결 |

## 구현 체크리스트
- [ ] UIManager 구현
- [ ] MainMenuUI 구현
- [ ] GameUI 구현
- [ ] GridRenderer 구현
- [ ] 드롭 위치 미리보기 (호버 시)
- [ ] SettingsUI 구현
- [ ] PauseMenuUI 구현
- [ ] GameOverUI 구현
- [ ] LevelUpUI 구현
- [ ] ItemButton 이벤트 연결
- [ ] 반응형 레이아웃

## 테스트 항목
- [ ] 메인 메뉴 표시/버튼 동작
- [ ] 게임 화면 UI 업데이트
- [ ] 그리드 렌더링
- [ ] 드롭 미리보기 (호버)
- [ ] 드롭 미리보기 (클릭)
- [ ] 설정 화면 동작
- [ ] 일시정지 메뉴 동작
- [ ] 게임오버 화면 동작
- [ ] 레벨업 선택 화면 동작
- [ ] 하단 아이템 버튼 반응 (버그 수정 확인)
- [ ] 우상단 아이콘 반응 (버그 수정 확인)

## 의존성
- Core (GameManager, GameState)
- Blocks (BlockType, 미리보기용)
- Progression (레벨, 아이템)
- Unity UI (Canvas, Button, Text, etc.)

## 에셋 요구사항
- UI 스프라이트/아이콘
- 폰트
- UI 애니메이션
