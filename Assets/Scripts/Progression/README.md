# Progression 모듈

## 개요
뱀서라이크 스타일의 성장 시스템을 담당하는 모듈입니다. 경험치, 레벨업, 아이템 선택을 포함합니다.

## 책임
- 경험치 시스템
- 레벨업 처리
- 아이템 선택 제공
- 아이템 효과 적용
- 성장 테마 관리

## 파일 구조
```
Progression/
├── README.md
├── ProgressionManager.cs # 성장 관리자
├── ExperienceSystem.cs   # 경험치 시스템
├── Item.cs               # 아이템 클래스
├── ItemDatabase.cs       # 아이템 데이터베이스
├── ItemEffect.cs         # 아이템 효과
└── ProgressionTheme.cs   # 성장 테마
```

## 경험치 시스템

### 경험치 획득
- **블록 드롭:** 기본 경험치 획득
- **병합:** 추가 경험치 (병합 수에 비례)
- **콤보:** 콤보 보너스 경험치

```csharp
// 경험치 계산
int baseExp = 10;
int dropExp = baseExp;
int mergeExp = baseExp * mergedCount;
int comboExp = baseExp * comboCount;
```

### 레벨별 필요 경험치
```csharp
// 레벨업에 필요한 경험치 (지수 증가)
int GetExpForLevel(int level)
{
    return 100 * (int)Math.Pow(1.2, level - 1);
}

// 예시
Level 1: 100 exp
Level 2: 120 exp
Level 3: 144 exp
Level 5: 207 exp
Level 10: 515 exp
```

## 레벨업 시스템

```
1. 경험치 충족 시 레벨업 발생
2. 게임 일시정지
3. 3개 아이템 선택지 표시
4. 플레이어가 1개 선택
5. 선택한 아이템 효과 적용
6. 게임 재개
```

## 아이템 시스템

### 아이템 종류

| 아이템 | 효과 | 레벨당 증가 |
|--------|------|------------|
| 점수 부스터 | 획득 점수 +% | +10% |
| 경험치 부스터 | 획득 경험치 +% | +10% |
| 콤보 연장 | 콤보 유지 시간 +초 | +0.5초 |
| 랜덤 블록 제거 | N회 드롭마다 랜덤 블록 제거 | 빈도 증가 |
| 블록 변환 | N회 드롭마다 랜덤 블록 변환 | 빈도 증가 |
| 시작 레벨 | 블록 시작 레벨 +1 | +1 |
| 병합 범위 | 병합 가능 범위 확대 | +1칸 |
| 자석 | 같은 블록끼리 끌어당김 | 효과 강화 |

### 아이템 등급

| 등급 | 색상 | 출현 확률 |
|------|------|----------|
| 일반 | 흰색 | 60% |
| 희귀 | 파란색 | 30% |
| 전설 | 금색 | 10% |

### 아이템 레벨업

동일 아이템 재선택 시 레벨업:
```
Level 1 → Level 2: 효과 +100%
Level 2 → Level 3: 효과 +50%
Level 3 → Level 4: 효과 +33%
...
최대 레벨: 5
```

## 주요 클래스

### ProgressionManager
```csharp
public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    public int CurrentLevel { get; private set; }
    public int CurrentExp { get; private set; }
    public int ExpToNextLevel { get; private set; }
    public List<Item> OwnedItems { get; private set; }

    // 경험치
    public void AddExperience(int amount);
    public float GetExpProgress(); // 0~1

    // 레벨업
    public List<Item> GetLevelUpChoices(int count = 3);
    public void SelectItem(Item item);

    // 이벤트
    public event Action<int> OnLevelUp;
    public event Action<Item> OnItemAcquired;
}
```

### Item
```csharp
[System.Serializable]
public class Item
{
    public string id;
    public string displayName;
    public string description;
    public Sprite icon;
    public ItemRarity rarity;
    public int level = 1;
    public int maxLevel = 5;

    public virtual void Apply();
    public virtual void Upgrade();
    public virtual void Remove();

    public string GetDescription(); // 현재 레벨 기준 설명
}
```

### ItemEffect
```csharp
public abstract class ItemEffect
{
    public abstract void OnApply(Item item);
    public abstract void OnUpgrade(Item item);
    public abstract void OnRemove(Item item);
}

// 예: 점수 부스터
public class ScoreBoosterEffect : ItemEffect
{
    public override void OnApply(Item item)
    {
        float bonus = 0.1f * item.level; // 레벨당 10%
        ScoreManager.Instance.SetScoreMultiplier(1 + bonus);
    }
}
```

### ItemDatabase
```csharp
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "HexaMerge/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    public List<Item> allItems;

    public Item GetItem(string id);
    public List<Item> GetItemsByRarity(ItemRarity rarity);
    public List<Item> GetRandomItems(int count);
}
```

## 성장 테마

17단계 성장 테마 (비주얼 변화):

```
1. 양자파동
2. 양자
3. 원자
4. 분자
5. 항성
6. 블랙홀
7. 세포
8. 식물
9. 동물
10. 영장류
11. 도구
12. 건물
13. 운송기구
14. 우주선
15. 로봇
16. AI
17. 인조인간
```

### 테마 적용
```csharp
public class ProgressionTheme
{
    public string name;
    public Sprite background;
    public Color primaryColor;
    public Color secondaryColor;
    public AudioClip bgm;
    public GameObject[] effectPrefabs;
}
```

## 구현 체크리스트
- [ ] ProgressionManager 구현
- [ ] 경험치 획득 로직
- [ ] 레벨업 감지/처리
- [ ] Item 클래스 구현
- [ ] ItemDatabase ScriptableObject
- [ ] 8종+ 아이템 정의
- [ ] 아이템 효과 구현
- [ ] 아이템 레벨업 로직
- [ ] 레벨업 선택 UI 연동
- [ ] 성장 테마 시스템 (옵션)

## 테스트 항목
- [ ] 블록 드롭 시 경험치 획득
- [ ] 병합 시 추가 경험치
- [ ] 경험치 충족 시 레벨업
- [ ] 레벨업 선택 화면 표시
- [ ] 3개 선택지 생성
- [ ] 아이템 선택 처리
- [ ] 점수 부스터 효과 확인
- [ ] 경험치 부스터 효과 확인
- [ ] 아이템 레벨업 효과 확인
- [ ] 경험치 바 UI 업데이트

## 의존성
- Core (GameManager, 이벤트)
- UI (레벨업 선택 화면)
- Merge (병합 이벤트)
- Sound (레벨업 사운드)

## 밸런스 고려사항
- 레벨업 빈도: 너무 자주/드물지 않게
- 아이템 효과: 너무 강하지 않게
- 등급별 출현율: 적절한 희귀도
- 최대 레벨: 무한 성장 방지
