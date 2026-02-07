# Merge 모듈

## 개요
블록 병합 로직을 담당하는 핵심 모듈입니다. 병합 규칙, 연쇄 병합, 콤보 시스템을 포함합니다.

## 책임
- 병합 가능 여부 판정
- 병합 실행 및 결과 처리
- 연쇄 병합 (체인) 처리
- 아래쪽 병합 특수 처리
- 콤보 시스템 관리
- 병합 완료 후 검증

## 파일 구조
```
Merge/
├── README.md
├── MergeManager.cs       # 병합 관리자
├── MergeValidator.cs     # 병합 유효성 검사
├── MergeResult.cs        # 병합 결과 데이터
├── MergeChain.cs         # 연쇄 병합 처리
└── ComboManager.cs       # 콤보 시스템
```

## 병합 규칙

### 기본 규칙
1. **동일 타입만 병합** - 같은 BlockType끼리만 병합
2. **동일 레벨만 병합** - 같은 Level끼리만 병합
3. **인접 방향만 병합** - 좌우, 상하 (대각선 불가)

### 인접 판정 (헥사곤 그리드)
```
     [상]
[좌]  ●  [우]
     [하]
```
- 좌측: (-1, 0)
- 우측: (+1, 0)
- 상단: (0, +1)
- 하단: (0, -1)
- ❌ 대각선: 병합 불가

### 병합 보상 배수
| 병합 개수 | 배수 |
|-----------|------|
| 1개 | ×2 |
| 2개 | ×4 |
| 3개 | ×8 |

## 아래쪽 병합 특수 처리

위쪽에서 블록이 떨어져 아래쪽 블록과 병합할 때의 특수 처리:

```
1. 위쪽 블록: 중력(Gravity) 애니메이션으로 하강 시작
2. 아래쪽 블록: 자석(Magnet) 애니메이션으로 위로 이동 시작
3. 아래쪽 블록이 50% 이동 시점에 두 블록 겹침
4. 아래쪽 블록 제거
5. 위쪽 블록은 계속 중력으로 목표 위치까지 하강
6. 목표 위치 도달 후 병합 완료 처리
```

## 주요 클래스

### MergeManager
```csharp
public class MergeManager : MonoBehaviour
{
    public event Action<MergeResult> OnMergeComplete;
    public event Action<int> OnComboChanged;

    public bool TryMerge(Block source, Block target);
    public List<Block> FindMergeableBlocks(Block block);
    public void ProcessMergeChain();
    public void ValidateAndMergeRemaining();
}
```

### MergeValidator
```csharp
public class MergeValidator
{
    public bool CanMerge(Block a, Block b);
    public bool IsAdjacent(Vector2Int a, Vector2Int b);
    public bool IsSameType(Block a, Block b);
    public bool IsSameLevel(Block a, Block b);
}
```

### MergeResult
```csharp
public class MergeResult
{
    public Block ResultBlock;      // 결과 블록
    public int MergedCount;        // 병합된 블록 수
    public int ScoreMultiplier;    // 점수 배수
    public int ComboCount;         // 현재 콤보
    public Vector2Int Position;    // 최종 위치
}
```

### ComboManager
```csharp
public class ComboManager
{
    public int CurrentCombo { get; private set; }
    public float ComboTimer { get; private set; }

    public void AddCombo();
    public void ResetCombo();
    public void Update(float deltaTime);

    public event Action<int> OnComboChanged;
}
```

## 연쇄 병합 처리

```csharp
// 병합 체인 처리 플로우
1. 블록 드롭 후 착지
2. 인접 병합 가능 블록 탐색
3. 병합 실행 → MergeResult 생성
4. 결과 블록으로 다시 인접 탐색
5. 병합 가능하면 3-4 반복
6. 더 이상 병합 불가능하면 종료
7. 전체 그리드 스캔하여 미병합 블록 확인
8. 미병합 블록 있으면 추가 병합 시도
```

## 병합 완료 후 검증

```csharp
public void ValidateAndMergeRemaining()
{
    // 전체 그리드 스캔
    foreach (Block block in allBlocks)
    {
        var mergeables = FindMergeableBlocks(block);
        if (mergeables.Count > 0)
        {
            // 미병합 블록 발견 - 추가 병합 시도
            ProcessMergeChain();
        }
    }
}
```

## 콤보 시스템
- 연속 병합 시 콤보 증가
- 콤보 타이머: 2초 (설정 가능)
- 타이머 만료 시 콤보 리셋
- 콤보에 따른 사운드 피치 증가 (Sound 모듈 연동)

## 구현 체크리스트
- [ ] MergeManager 구현
- [ ] MergeValidator 구현
- [ ] 인접 판정 로직 (대각선 제외)
- [ ] 병합 실행 로직
- [ ] 연쇄 병합 처리
- [ ] 아래쪽 병합 특수 처리
- [ ] ComboManager 구현
- [ ] 병합 완료 후 검증 로직
- [ ] 미병합 블록 재처리 로직

## 테스트 항목
- [ ] 동일 타입 병합 성공
- [ ] 다른 타입 병합 실패
- [ ] 좌우 인접 병합
- [ ] 상하 인접 병합
- [ ] 대각선 병합 실패 확인
- [ ] 연쇄 병합 동작
- [ ] 아래쪽 병합 애니메이션
- [ ] 콤보 증가/리셋
- [ ] 병합 후 미병합 블록 없음 확인

## 의존성
- Core (GameManager, Events)
- Blocks (Block, BlockType)
- Animation (드롭/병합 애니메이션)

## 알려진 이슈
- 일부 상황에서 병합되지 않는 블록 존재 → 검증 로직으로 해결
