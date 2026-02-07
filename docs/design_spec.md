# 헥사 머지 클론 - 설계 명세서

## 1. 프로젝트 개요

### 1.1 목적
Unity 기반 헥사곤 머지 퍼즐 게임 클론 개발. 벤치마크 게임의 핵심 메커니즘을 동일하게 구현하며, 웹(WebGL) 및 안드로이드 플랫폼에 배포한다.

### 1.2 벤치마크
- **원본 게임:** [Viral - Simple](https://play.google.com/store/apps/details?id=com.gamegos.viral.simple)
- **참고 자료:** `/res/*.mp4` 플레이 영상

### 1.3 배포 플랫폼
- 웹 (WebGL 빌드)
- 안드로이드

---

## 2. 기술 스택

| 분류 | 기술 |
|------|------|
| 게임 엔진 | Unity (WebGL 빌드) |
| 테스트 프레임워크 | Playwright |
| 리소스 분석 | FFmpeg |
| 네트워크 | Firebase / Custom Backend |
| 인증 | Google Sign-In |

---

## 3. 시스템 아키텍처

```
┌─────────────────────────────────────────────────────────────┐
│                        Unity Application                      │
├─────────────────────────────────────────────────────────────┤
│  ┌─────────┐  ┌─────────┐  ┌─────────┐  ┌─────────────────┐ │
│  │  Core   │  │ Blocks  │  │  Merge  │  │   Animation     │ │
│  └────┬────┘  └────┬────┘  └────┬────┘  └────────┬────────┘ │
│       │            │            │                 │          │
│  ┌────┴────┐  ┌────┴────┐  ┌────┴────┐  ┌────────┴────────┐ │
│  │  Sound  │  │   UI    │  │ Network │  │  Monetization   │ │
│  └────┬────┘  └────┬────┘  └────┬────┘  └────────┬────────┘ │
│       │            │            │                 │          │
│       └────────────┴────────────┴─────────────────┘          │
│                           │                                   │
│                    ┌──────┴──────┐                           │
│                    │ Progression │                           │
│                    └─────────────┘                           │
└─────────────────────────────────────────────────────────────┘
```

---

## 4. 모듈별 상세 설계

### 4.1 Core (핵심 시스템)

#### 4.1.1 책임
- 게임 루프 관리
- 게임 상태 머신 (메인메뉴, 플레이, 일시정지, 게임오버)
- 시드 기반 난수 생성기 (일간 목표용)
- 전역 이벤트 시스템

#### 4.1.2 주요 클래스
```csharp
// GameManager.cs - 싱글톤 게임 관리자
public class GameManager : MonoBehaviour
{
    public GameState CurrentState { get; private set; }
    public SeededRandom Random { get; private set; }

    public void StartGame(int? seed = null);
    public void PauseGame();
    public void ResumeGame();
    public void GameOver();
}

// SeededRandom.cs - 시드 기반 난수 생성기
public class SeededRandom
{
    public SeededRandom(int seed);
    public int Next(int min, int max);
    public float NextFloat();
}

// GameState.cs - 게임 상태 열거형
public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver,
    LevelUp  // 뱀서라이크 레벨업 선택 화면
}
```

#### 4.1.3 이벤트
- `OnGameStateChanged(GameState newState)`
- `OnScoreChanged(int score)`
- `OnComboChanged(int combo)`

---

### 4.2 Blocks (블록 시스템)

#### 4.2.1 블록 종류 (8가지)
| ID | 이름 | 설명 | 색상 |
|----|------|------|------|
| 0 | 금속 (Metal) | 단단한 금속 블록 | 은색/회색 |
| 1 | 보석 (Gem) | 빛나는 보석 | 다이아몬드색 |
| 2 | 유리 (Glass) | 투명한 유리 | 하늘색 투명 |
| 3 | 자갈 (Gravel) | 거친 자갈 | 갈색 |
| 4 | 나무 (Wood) | 따뜻한 나무 | 갈색 |
| 5 | 흙 (Earth) | 부드러운 흙 | 진한 갈색 |
| 6 | 물 (Water) | 흐르는 물 | 파란색 |
| 7 | 불 (Fire) | 타오르는 불 | 빨강/주황 |

#### 4.2.2 주요 클래스
```csharp
// BlockType.cs - 블록 종류 열거형
public enum BlockType
{
    Metal = 0,
    Gem = 1,
    Glass = 2,
    Gravel = 3,
    Wood = 4,
    Earth = 5,
    Water = 6,
    Fire = 7
}

// Block.cs - 블록 컴포넌트
public class Block : MonoBehaviour
{
    public BlockType Type { get; private set; }
    public Vector2Int GridPosition { get; set; }
    public int Level { get; private set; }

    public void Initialize(BlockType type, int level = 1);
    public void Merge(Block other);
}

// BlockFactory.cs - 블록 생성 팩토리
public class BlockFactory : MonoBehaviour
{
    public Block CreateBlock(BlockType type, Vector2Int position);
    public Block CreateRandomBlock(Vector2Int position);
}
```

---

### 4.3 Merge (병합 로직)

#### 4.3.1 병합 규칙
- **인접 방향만 병합:** 좌우, 상하 (대각선 불가)
- **병합 조건:** 동일 타입, 동일 레벨
- **병합 보상 배수:**
  - 1개 블록 병합: 2배
  - 2개 블록 병합: 4배
  - 3개 블록 병합: 8배

#### 4.3.2 아래쪽 병합 특수 처리
```
1. 위쪽 블록이 중력으로 하강 시작
2. 아래쪽 블록이 자석 효과로 위로 이동 시작
3. 아래쪽 블록이 50% 이동 시점에 두 블록 겹침
4. 아래쪽 블록 제거
5. 위쪽 블록은 계속 중력으로 하강
6. 목표 위치 도달 후 병합 완료
```

#### 4.3.3 주요 클래스
```csharp
// MergeManager.cs - 병합 관리자
public class MergeManager : MonoBehaviour
{
    public event Action<MergeResult> OnMergeComplete;

    public bool TryMerge(Block source, Block target);
    public List<Block> FindMergeableBlocks(Block block);
    public void ProcessMergeChain();
}

// MergeResult.cs - 병합 결과
public class MergeResult
{
    public Block ResultBlock;
    public int MergedCount;
    public int ScoreMultiplier;
    public int ComboCount;
}

// MergeValidator.cs - 병합 유효성 검사
public class MergeValidator
{
    public bool CanMerge(Block a, Block b);
    public bool IsAdjacent(Vector2Int a, Vector2Int b);
}
```

#### 4.3.4 콤보 시스템
- 연속 병합 시 콤보 카운터 증가
- 콤보마다 사운드 피치 상승
- 일정 시간 내 추가 병합 없으면 콤보 리셋

---

### 4.4 Animation (애니메이션 시스템)

#### 4.4.1 Easing 종류 (5가지)
| 이름 | 설명 | 사용처 |
|------|------|--------|
| 중력 (Gravity) | 가속도 증가 하강 | 블록 드롭 |
| 자석 (Magnet) | 끌려오는 효과 | 아래쪽 병합 |
| 솜 (Cotton) | 부드러운 감속 | 일반 이동 |
| 금속 (Metal) | 빠르고 단단한 | 금속 블록 |
| 젤리 (Jelly) | 탄성 바운스 | 병합 완료 |

#### 4.4.2 효과 종류 (8가지)
| 이름 | 설명 | 적용 블록 |
|------|------|----------|
| 젤리 | 탄성 변형 | 기본 |
| 물 | 물결 효과 | 물 |
| 불 | 불꽃 파티클 | 불 |
| 금속충돌불꽃 | 스파크 효과 | 금속 |
| 전기스파크 | 전기 효과 | 특수 |
| 얼음부서짐 | 파편 효과 | 유리 |
| 빛산란 | 프리즘 효과 | 유리 |
| 보석난반사반짝임 | 빛 반짝임 | 보석 |

#### 4.4.3 속도 설정
- **드롭 애니메이션:** 0ms ~ 1000ms (20ms 단위)
- **병합 애니메이션:** 0ms ~ 1000ms (20ms 단위)
- **기본값:** 드롭 200ms, 병합 150ms

#### 4.4.4 주요 클래스
```csharp
// AnimationManager.cs
public class AnimationManager : MonoBehaviour
{
    public float DropDuration { get; set; } = 0.2f;
    public float MergeDuration { get; set; } = 0.15f;

    public Coroutine PlayDropAnimation(Block block, Vector3 target, EasingType easing);
    public Coroutine PlayMergeAnimation(Block source, Block target);
    public Coroutine PlayEffect(EffectType effect, Vector3 position);
}

// EasingType.cs
public enum EasingType
{
    Gravity,
    Magnet,
    Cotton,
    Metal,
    Jelly
}

// EffectType.cs
public enum EffectType
{
    Jelly,
    Water,
    Fire,
    MetalSpark,
    ElectricSpark,
    IceShatter,
    LightScatter,
    GemSparkle
}
```

---

### 4.5 Sound (사운드 시스템)

#### 4.5.1 블록별 사운드
| 블록 | 드롭 사운드 | 병합 사운드 |
|------|------------|------------|
| 금속 | 금속 충돌음 | 금속 타격음 |
| 보석 | 유리 부딪힘 | 반짝이는 소리 |
| 유리 | 유리 소리 | 깨지는 소리 |
| 자갈 | 돌 굴러가는 소리 | 돌 부딪힘 |
| 나무 | 나무 소리 | 나무 타격음 |
| 흙 | 부드러운 착지음 | 뭉개지는 소리 |
| 물 | 물방울 소리 | 물 튀기는 소리 |
| 불 | 불 타오르는 소리 | 폭발음 |

#### 4.5.2 콤보 피치
- **기본 피치:** 1.0
- **콤보당 증가:** +0.1
- **최대 피치:** 2.0
- **사운드 시작 타이밍:** 애니메이션 시작과 동시 (빠르게)

#### 4.5.3 주요 클래스
```csharp
// SoundManager.cs
public class SoundManager : MonoBehaviour
{
    public void PlayDropSound(BlockType type);
    public void PlayMergeSound(BlockType type, int combo);
    public void PlayUISound(UISoundType type);
    public void SetComboMultiplier(int combo);
}
```

---

### 4.6 UI (사용자 인터페이스)

#### 4.6.1 화면 구성
```
┌─────────────────────────────────────┐
│  [설정] [랭킹]  점수: 12345         │  ← 상단 바 (최소화)
├─────────────────────────────────────┤
│                                     │
│                                     │
│         ┌───┐ ┌───┐ ┌───┐         │
│        │   │ │   │ │   │          │
│         └───┘ └───┘ └───┘         │
│        ┌───┐ ┌───┐ ┌───┐ ┌───┐   │
│       │   │ │   │ │   │ │   │    │  ← 헥사곤 그리드 (최대화)
│        └───┘ └───┘ └───┘ └───┘   │
│         ┌───┐ ┌───┐ ┌───┐        │
│        │   │ │   │ │   │         │
│         └───┘ └───┘ └───┘        │
│                                     │
├─────────────────────────────────────┤
│  [다음 블록]        [아이템1]       │  ← 하단 바 (최소화)
└─────────────────────────────────────┘
```

#### 4.6.2 UI 요소
- **상단:** 설정 버튼, 랭킹 버튼, 점수 표시
- **중앙:** 헥사곤 그리드 (최대 크기)
- **하단:** 다음 블록 미리보기, 아이템 버튼
- **드롭 위치 표시:** 마우스/터치 위치에 음영 표시

#### 4.6.3 주요 클래스
```csharp
// UIManager.cs
public class UIManager : MonoBehaviour
{
    public void ShowMainMenu();
    public void ShowGameUI();
    public void ShowPauseMenu();
    public void ShowGameOver(int score);
    public void ShowLevelUpSelection(List<Item> items);
    public void UpdateScore(int score);
    public void UpdateCombo(int combo);
}

// GridRenderer.cs
public class GridRenderer : MonoBehaviour
{
    public void RenderGrid();
    public void ShowDropPreview(Vector2Int position);
    public void HideDropPreview();
}
```

---

### 4.7 Network (네트워크/랭킹)

#### 4.7.1 기능
- 실시간 랭킹 대시보드
- Google 로그인 연동
- 비로그인 시 앱 ID로 임시 등록
- 사용자 닉네임 변경 (로그인 필수)

#### 4.7.2 데이터 구조
```csharp
// RankingEntry.cs
public class RankingEntry
{
    public string UserId;
    public string DisplayName;
    public int Score;
    public DateTime Timestamp;
    public int DailySeed;  // 일간 목표 시드
}

// UserProfile.cs
public class UserProfile
{
    public string AppId;  // 기기별 고유 ID
    public string GoogleId;  // Google 로그인 ID (선택)
    public string DisplayName;
    public int HighScore;
}
```

#### 4.7.3 주요 클래스
```csharp
// NetworkManager.cs
public class NetworkManager : MonoBehaviour
{
    public async Task<List<RankingEntry>> GetRankings(int limit = 100);
    public async Task SubmitScore(int score, int seed);
    public async Task<bool> GoogleSignIn();
    public async Task UpdateDisplayName(string name);
}
```

---

### 4.8 Monetization (수익화)

#### 4.8.1 광고 시스템
- **제외:** 강제 재생 광고
- **포함:** 보상형 광고 (리워드 광고)
  - 추가 생명
  - 아이템 획득
  - 점수 부스터

#### 4.8.2 인앱 결제
- 광고 제거
- 프리미엄 아이템 팩
- 코인 패키지

#### 4.8.3 주요 클래스
```csharp
// AdManager.cs
public class AdManager : MonoBehaviour
{
    public void ShowRewardedAd(Action<bool> onComplete);
    public bool IsRewardedAdReady();
}

// IAPManager.cs
public class IAPManager : MonoBehaviour
{
    public void PurchaseRemoveAds();
    public void PurchaseItemPack(string packId);
    public bool IsAdFree();
}
```

---

### 4.9 Progression (성장 시스템)

#### 4.9.1 뱀서라이크 성장 메커니즘
- 블록 드롭마다 경험치 획득
- 경험치 충족 시 레벨업
- 레벨업 시 3개 아이템 중 1개 선택
- 선택한 아이템 레벨업 가능

#### 4.9.2 성장 단계 테마
```
양자파동 → 양자 → 원자 → 분자 → 항성 → 블랙홀 →
세포 → 식물 → 동물 → 영장류 → 도구 → 건물 →
운송기구 → 우주선 → 로봇 → AI → 인조인간
```

#### 4.9.3 아이템 종류 (예시)
| 아이템 | 효과 |
|--------|------|
| 점수 부스터 | 획득 점수 +10% |
| 경험치 부스터 | 획득 경험치 +10% |
| 콤보 연장 | 콤보 유지 시간 +0.5초 |
| 랜덤 블록 제거 | 매 10회 드롭마다 랜덤 블록 1개 제거 |
| 블록 변환 | 매 20회 드롭마다 랜덤 블록 변환 |

#### 4.9.4 주요 클래스
```csharp
// ProgressionManager.cs
public class ProgressionManager : MonoBehaviour
{
    public int CurrentLevel { get; private set; }
    public int CurrentExp { get; private set; }
    public int ExpToNextLevel { get; private set; }

    public void AddExperience(int amount);
    public List<Item> GetLevelUpChoices(int count = 3);
    public void SelectItem(Item item);
}

// Item.cs
public class Item
{
    public string Id;
    public string Name;
    public string Description;
    public int Level;
    public float EffectValue;

    public void Apply();
    public void Upgrade();
}
```

---

## 5. 데이터 저장

### 5.1 로컬 저장
```csharp
// SaveData.cs
public class SaveData
{
    public int HighScore;
    public UserSettings Settings;
    public List<OwnedItem> Items;
    public bool AdFree;
}
```

### 5.2 클라우드 저장 (로그인 시)
- Google Play Games 연동
- 진행 상황 동기화

---

## 6. 설정 옵션

### 6.1 게임플레이 설정
| 설정 | 기본값 | 범위 |
|------|--------|------|
| 병합 중 드롭 | 허용 | 허용/제한 |
| 드롭 속도 | 200ms | 0~1000ms |
| 병합 속도 | 150ms | 0~1000ms |

### 6.2 사운드 설정
| 설정 | 기본값 |
|------|--------|
| 배경음악 | ON |
| 효과음 | ON |
| 진동 | ON |

---

## 7. 알려진 이슈 및 해결 방안

| 이슈 | 상태 | 해결 방안 |
|------|------|----------|
| 블록 병합 불완전 | 미해결 | 병합 완료 후 재검증 로직 추가 |
| 게임오버 후 전환 오류 | 미해결 | 상태 초기화 로직 점검 |
| 하단 3번째 아이템 무반응 | 미해결 | 이벤트 핸들러 연결 확인 |
| 우상단 아이콘 무반응 | 미해결 | 이벤트 핸들러 연결 확인 |

---

## 8. 버전 히스토리

| 버전 | 날짜 | 변경 내용 |
|------|------|----------|
| 0.1.0 | 2026-02-05 | 초기 설계 문서 작성 |
