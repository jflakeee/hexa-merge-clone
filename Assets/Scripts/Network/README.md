# Network 모듈

## 개요
네트워크 기능을 담당하는 모듈입니다. 실시간 랭킹, 사용자 인증, 프로필 관리를 포함합니다.

## 책임
- 실시간 랭킹 대시보드
- Google 로그인 연동
- 앱 ID 기반 임시 사용자
- 사용자 프로필 관리
- 점수 제출

## 파일 구조
```
Network/
├── README.md
├── NetworkManager.cs     # 네트워크 관리자
├── RankingManager.cs     # 랭킹 관리
├── AuthManager.cs        # 인증 관리
├── RankingEntry.cs       # 랭킹 데이터
└── UserProfile.cs        # 사용자 프로필
```

## 인증 시스템

### 앱 ID (비로그인)
- 설치 시 고유 앱 ID 생성 (GUID)
- 로그인 없이도 랭킹 등록 가능
- 닉네임: "Player_XXXX" (자동 생성)

### Google 로그인
- 선택적 Google 로그인
- 로그인 시 닉네임 변경 가능
- 클라우드 저장 연동

```csharp
// 인증 플로우
1. 앱 시작 → 앱 ID 확인/생성
2. (선택) Google 로그인 버튼 클릭
3. Google 인증 완료
4. 앱 ID와 Google ID 연결
5. 닉네임 변경 가능
```

## 랭킹 시스템

### 랭킹 종류
- **전체 랭킹:** 모든 플레이어
- **일간 랭킹:** 일간 시드 기반

### 실시간 업데이트
- WebSocket 또는 Firebase Realtime Database 사용
- 점수 변경 시 실시간 반영

## 주요 클래스

### NetworkManager
```csharp
public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance { get; private set; }

    public bool IsConnected { get; private set; }
    public bool IsAuthenticated { get; private set; }
    public UserProfile CurrentUser { get; private set; }

    public async Task Initialize();
    public async Task<bool> Connect();
    public void Disconnect();
}
```

### AuthManager
```csharp
public class AuthManager : MonoBehaviour
{
    public string AppId { get; private set; }
    public string GoogleId { get; private set; }
    public bool IsGoogleSignedIn => !string.IsNullOrEmpty(GoogleId);

    // 앱 ID
    public string GetOrCreateAppId();

    // Google 로그인
    public async Task<bool> GoogleSignIn();
    public void GoogleSignOut();

    // 프로필
    public async Task<bool> UpdateDisplayName(string name);
}
```

### RankingManager
```csharp
public class RankingManager : MonoBehaviour
{
    public event Action<List<RankingEntry>> OnRankingsUpdated;

    // 랭킹 조회
    public async Task<List<RankingEntry>> GetGlobalRankings(int limit = 100);
    public async Task<List<RankingEntry>> GetDailyRankings(int seed, int limit = 100);

    // 점수 제출
    public async Task<bool> SubmitScore(int score, int? seed = null);

    // 실시간 구독
    public void SubscribeToRankings();
    public void UnsubscribeFromRankings();
}
```

### RankingEntry
```csharp
public class RankingEntry
{
    public string UserId;         // 앱 ID 또는 Google ID
    public string DisplayName;    // 표시 이름
    public int Score;             // 점수
    public int Rank;              // 순위
    public DateTime Timestamp;    // 기록 시간
    public int? DailySeed;        // 일간 목표 시드 (null이면 일반)
}
```

### UserProfile
```csharp
public class UserProfile
{
    public string AppId;          // 기기별 고유 ID
    public string GoogleId;       // Google 로그인 ID (선택)
    public string DisplayName;    // 표시 이름
    public int HighScore;         // 최고 점수
    public DateTime CreatedAt;    // 생성 시간
    public DateTime LastPlayedAt; // 마지막 플레이 시간
}
```

## API 엔드포인트 (예시)

```
GET  /api/rankings?type=global&limit=100
GET  /api/rankings?type=daily&seed=20260205&limit=100
POST /api/scores { score: 12345, seed?: 20260205 }
POST /api/auth/google { idToken: "..." }
PUT  /api/users/me { displayName: "NewName" }
GET  /api/users/me
```

## 에러 처리

```csharp
public enum NetworkError
{
    NoConnection,
    ServerError,
    AuthenticationFailed,
    RateLimited,
    InvalidData
}

// 재연결 로직
public async Task<bool> TryReconnect(int maxAttempts = 3)
{
    for (int i = 0; i < maxAttempts; i++)
    {
        if (await Connect()) return true;
        await Task.Delay(1000 * (i + 1)); // 백오프
    }
    return false;
}
```

## 구현 체크리스트
- [ ] NetworkManager 구현
- [ ] AuthManager 구현
- [ ] 앱 ID 생성/저장
- [ ] Google Sign-In 연동
- [ ] RankingManager 구현
- [ ] 전체 랭킹 조회
- [ ] 일간 랭킹 조회
- [ ] 점수 제출
- [ ] 실시간 랭킹 업데이트
- [ ] UserProfile 관리
- [ ] 닉네임 변경 (로그인 필수)
- [ ] 에러 처리/재연결

## 테스트 항목
- [ ] 서버 연결 성공
- [ ] 연결 실패 처리
- [ ] 앱 ID 자동 생성
- [ ] Google 로그인 성공
- [ ] Google 로그인 실패 처리
- [ ] 랭킹 조회 성공
- [ ] 점수 제출 성공
- [ ] 실시간 업데이트 확인
- [ ] 닉네임 변경 (로그인 상태)
- [ ] 닉네임 변경 실패 (비로그인 상태)

## 의존성
- Core (시드)
- Unity Engine
- Google Sign-In SDK (Android)
- Firebase SDK (옵션)

## 보안 고려사항
- API 키 하드코딩 금지
- HTTPS 통신 필수
- 점수 조작 방지 (서버 검증)
- 토큰 안전 저장
