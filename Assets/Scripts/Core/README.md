# Core 모듈

## 개요
게임의 핵심 시스템을 담당하는 모듈입니다. 게임 루프, 상태 관리, 시드 기반 난수 생성, 이벤트 시스템을 포함합니다.

## 책임
- 게임 루프 관리
- 게임 상태 머신 (MainMenu, Playing, Paused, GameOver, LevelUp)
- 시드 기반 난수 생성기 (일간 목표용)
- 전역 이벤트 시스템
- 점수 계산 및 관리

## 파일 구조
```
Core/
├── README.md
├── GameManager.cs        # 게임 관리자 싱글톤
├── GameState.cs          # 게임 상태 열거형
├── SeededRandom.cs       # 시드 기반 난수 생성기
├── ScoreManager.cs       # 점수 관리
└── EventManager.cs       # 이벤트 시스템
```

## 주요 클래스

### GameManager
게임의 중앙 관리자 역할을 하는 싱글톤 클래스입니다.

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; }
    public SeededRandom Random { get; private set; }

    public void StartGame(int? seed = null);
    public void PauseGame();
    public void ResumeGame();
    public void GameOver();
    public void RestartGame();
}
```

### SeededRandom
시드 기반 난수 생성기로, 동일한 시드로 동일한 결과를 보장합니다.

```csharp
public class SeededRandom
{
    public SeededRandom(int seed);
    public int Next(int min, int max);
    public float NextFloat();
    public int GetCurrentSeed();

    public static int GetDailySeed(); // 오늘 날짜 기반 시드
}
```

### GameState
```csharp
public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver,
    LevelUp
}
```

## 이벤트
- `OnGameStateChanged(GameState newState)` - 게임 상태 변경 시
- `OnScoreChanged(int score)` - 점수 변경 시
- `OnComboChanged(int combo)` - 콤보 변경 시
- `OnLevelUp(int level)` - 레벨업 시

## 점수 계산
```
기본 점수 = 블록 레벨 × 10
병합 보상:
- 1개 병합: 기본 점수 × 2
- 2개 병합: 기본 점수 × 4
- 3개 병합: 기본 점수 × 8
```

## 구현 체크리스트
- [ ] GameManager 싱글톤 구현
- [ ] 게임 상태 전환 로직
- [ ] 게임 초기화/재시작 로직
- [ ] SeededRandom 클래스
- [ ] 일간 시드 생성
- [ ] 이벤트 시스템
- [ ] 점수 계산 로직

## 테스트 항목
- [ ] 게임 상태 전환 테스트
- [ ] 시드 기반 난수 일관성 테스트
- [ ] 점수 계산 정확성 테스트
- [ ] 게임 재시작 초기화 테스트

## 의존성
- Unity Engine
- 없음 (다른 모듈들이 Core에 의존)

## 주의사항
1. GameManager는 DontDestroyOnLoad로 씬 전환에도 유지
2. 게임오버 후 재시작 시 모든 상태 완전 초기화 필수
3. 시드 기반 난수는 일간 목표 모드에서만 사용
