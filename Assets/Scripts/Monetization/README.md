# Monetization 모듈

## 개요
게임의 수익화 기능을 담당하는 모듈입니다. 광고와 인앱 결제를 포함합니다.

## 책임
- 보상형 광고 관리
- 인앱 결제 처리
- 보상 지급
- 구매 복원

## 파일 구조
```
Monetization/
├── README.md
├── AdManager.cs          # 광고 관리자
├── IAPManager.cs         # 인앱 결제 관리자
├── RewardType.cs         # 보상 타입
└── ProductData.cs        # 상품 데이터
```

## 광고 정책

### 포함
- **보상형 광고 (Rewarded Ads)**
  - 사용자가 선택하여 시청
  - 시청 완료 시 보상 지급

### 제외
- **강제 재생 광고 없음**
  - 전면 광고 (Interstitial) 미사용
  - 배너 광고 미사용
  - 강제 시청 광고 미사용

## 광고 보상

| 보상 타입 | 설명 |
|-----------|------|
| 추가 생명 | 게임오버 시 이어하기 |
| 아이템 획득 | 랜덤 아이템 1개 |
| 점수 부스터 | 30초간 점수 2배 |
| 코인 | 게임 내 재화 |

## 인앱 결제 상품

| 상품 ID | 이름 | 설명 | 가격 (예시) |
|---------|------|------|------------|
| remove_ads | 광고 제거 | 모든 광고 제거 | ₩3,900 |
| starter_pack | 스타터 팩 | 코인 + 아이템 | ₩5,900 |
| coin_small | 소형 코인 | 코인 1,000개 | ₩1,200 |
| coin_medium | 중형 코인 | 코인 5,000개 | ₩4,900 |
| coin_large | 대형 코인 | 코인 15,000개 | ₩12,000 |

## 주요 클래스

### AdManager
```csharp
public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    public bool IsAdFree { get; private set; }  // 광고 제거 구매 여부

    // 보상형 광고
    public bool IsRewardedAdReady();
    public void LoadRewardedAd();
    public void ShowRewardedAd(RewardType rewardType, Action<bool> onComplete);

    // 이벤트
    public event Action<RewardType> OnRewardGranted;
    public event Action OnAdFailed;
}
```

### IAPManager
```csharp
public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    // 초기화
    public void Initialize();
    public bool IsInitialized { get; private set; }

    // 구매
    public void Purchase(string productId, Action<bool> onComplete);
    public void RestorePurchases(Action<bool> onComplete);

    // 상품 정보
    public ProductData GetProduct(string productId);
    public List<ProductData> GetAllProducts();

    // 이벤트
    public event Action<string> OnPurchaseComplete;
    public event Action<string> OnPurchaseFailed;
}
```

### RewardType
```csharp
public enum RewardType
{
    ExtraLife,      // 추가 생명
    RandomItem,     // 랜덤 아이템
    ScoreBooster,   // 점수 부스터
    Coins           // 코인
}
```

### ProductData
```csharp
[System.Serializable]
public class ProductData
{
    public string productId;
    public string displayName;
    public string description;
    public string formattedPrice;
    public ProductType type;  // Consumable, NonConsumable
}
```

## 광고 SDK 연동

### Unity Ads
```csharp
// 초기화
Advertisement.Initialize(gameId, testMode);

// 로드
Advertisement.Load(adUnitId, loadListener);

// 표시
Advertisement.Show(adUnitId, showListener);
```

### AdMob (대안)
```csharp
// 보상형 광고 로드
var request = new AdRequest.Builder().Build();
RewardedAd.Load(adUnitId, request, loadCallback);

// 표시
rewardedAd.Show(rewardCallback);
```

## IAP 연동

### Unity IAP
```csharp
// 초기화
var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
builder.AddProduct("remove_ads", ProductType.NonConsumable);
builder.AddProduct("coin_small", ProductType.Consumable);

UnityPurchasing.Initialize(this, builder);

// 구매
controller.InitiatePurchase(productId);
```

## 구현 체크리스트
- [ ] AdManager 구현
- [ ] Unity Ads 또는 AdMob 연동
- [ ] 보상형 광고 로드/표시
- [ ] 보상 지급 로직
- [ ] IAPManager 구현
- [ ] Unity IAP 연동
- [ ] 상품 등록
- [ ] 구매 처리
- [ ] 구매 복원
- [ ] 광고 제거 상태 관리
- [ ] 에러 처리

## 테스트 항목
- [ ] 보상형 광고 로드 성공
- [ ] 보상형 광고 재생 성공
- [ ] 보상 지급 확인
- [ ] 광고 로드 실패 처리
- [ ] 상품 목록 조회
- [ ] 광고 제거 구매
- [ ] 코인 구매
- [ ] 구매 복원
- [ ] 구매 실패 처리
- [ ] 광고 제거 후 광고 버튼 숨김

## 의존성
- Core (설정)
- UI (광고/구매 버튼)
- Unity Ads SDK 또는 AdMob SDK
- Unity IAP

## 테스트 환경

### 광고 테스트
- Unity Ads: 테스트 모드 활성화
- AdMob: 테스트 기기 등록

### IAP 테스트
- Google Play: 라이선스 테스트 계정
- 샌드박스 환경 사용

## 주의사항
1. 강제 광고 절대 금지 (정책 준수)
2. 실제 결제 테스트 주의
3. 구매 복원 기능 필수 구현
4. 영수증 검증 (서버 사이드 권장)
