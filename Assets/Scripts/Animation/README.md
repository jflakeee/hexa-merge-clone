# Animation 모듈

## 개요
게임의 모든 애니메이션과 시각 효과를 담당하는 모듈입니다. Easing 함수, 드롭/병합 애니메이션, 파티클 효과를 포함합니다.

## 책임
- Easing 함수 제공 (5종)
- 드롭 애니메이션
- 병합 애니메이션
- 시각 효과 (8종)
- 파티클 시스템 관리
- 애니메이션 속도 설정

## 파일 구조
```
Animation/
├── README.md
├── AnimationManager.cs   # 애니메이션 관리자
├── EasingFunctions.cs    # Easing 함수 모음
├── EasingType.cs         # Easing 타입 열거형
├── EffectType.cs         # 효과 타입 열거형
├── EffectManager.cs      # 효과 관리자
└── ParticlePool.cs       # 파티클 풀링
```

## Easing 종류 (5가지)

| 이름 | 설명 | 특성 | 사용처 |
|------|------|------|--------|
| Gravity | 중력 | 점점 가속 | 블록 드롭 |
| Magnet | 자석 | 끌려오는 느낌 | 아래쪽 병합 |
| Cotton | 솜 | 부드러운 감속 | 일반 이동 |
| Metal | 금속 | 빠르고 단단함 | 금속 블록 |
| Jelly | 젤리 | 탄성 바운스 | 병합 완료 |

## 효과 종류 (8가지)

| 이름 | 설명 | 적용 블록 |
|------|------|----------|
| Jelly | 탄성 변형 스쿼시 & 스트레치 | 기본/모든 블록 |
| Water | 물결 파동 효과 | 물 |
| Fire | 불꽃 파티클 | 불 |
| MetalSpark | 금속 충돌 불꽃 | 금속 |
| ElectricSpark | 전기 스파크 효과 | 특수 |
| IceShatter | 얼음 파편 효과 | 유리 |
| LightScatter | 프리즘 빛 산란 | 유리 |
| GemSparkle | 보석 난반사 반짝임 | 보석 |

## 속도 설정

### 드롭 애니메이션
- **범위:** 0ms ~ 1000ms
- **단위:** 20ms
- **기본값:** 200ms

### 병합 애니메이션
- **범위:** 0ms ~ 1000ms
- **단위:** 20ms
- **기본값:** 150ms (벤치마크 대비 2배 빠르게)

## 주요 클래스

### AnimationManager
```csharp
public class AnimationManager : MonoBehaviour
{
    public float DropDuration { get; set; } = 0.2f;
    public float MergeDuration { get; set; } = 0.15f;

    public Coroutine PlayDropAnimation(Block block, Vector3 target, EasingType easing);
    public Coroutine PlayMergeAnimation(Block source, Block target);
    public Coroutine PlayBottomMergeAnimation(Block top, Block bottom);
    public void PlayEffect(EffectType effect, Vector3 position);
    public void StopAllAnimations();
}
```

### EasingFunctions
```csharp
public static class EasingFunctions
{
    public static float Gravity(float t);    // t^2 가속
    public static float Magnet(float t);     // 1 - (1-t)^3 끌림
    public static float Cotton(float t);     // 부드러운 감속
    public static float Metal(float t);      // 빠른 선형
    public static float Jelly(float t);      // 오버슈트 바운스

    public static float Evaluate(EasingType type, float t);
}
```

### EasingType
```csharp
public enum EasingType
{
    Gravity,
    Magnet,
    Cotton,
    Metal,
    Jelly
}
```

### EffectType
```csharp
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

### EffectManager
```csharp
public class EffectManager : MonoBehaviour
{
    public void PlayEffect(EffectType type, Vector3 position);
    public void PlayBlockEffect(BlockType blockType, Vector3 position);
    public EffectType GetEffectForBlock(BlockType blockType);
}
```

## 블록-효과 매핑

| 블록 타입 | 효과 타입 |
|-----------|----------|
| Metal | MetalSpark |
| Gem | GemSparkle |
| Glass | LightScatter, IceShatter |
| Gravel | Jelly |
| Wood | Jelly |
| Earth | Jelly |
| Water | Water |
| Fire | Fire |

## 아래쪽 병합 애니메이션 상세

```csharp
public IEnumerator PlayBottomMergeAnimation(Block top, Block bottom)
{
    // 동시 시작
    float elapsed = 0;
    Vector3 topStart = top.transform.position;
    Vector3 bottomStart = bottom.transform.position;
    Vector3 targetPos = bottomStart; // 최종 목표

    while (elapsed < MergeDuration)
    {
        float t = elapsed / MergeDuration;

        // 위쪽 블록: 중력 easing으로 하강
        float topT = EasingFunctions.Gravity(t);
        top.transform.position = Vector3.Lerp(topStart, targetPos, topT);

        // 아래쪽 블록: 자석 easing으로 상승 (50%까지만)
        if (t < 0.5f)
        {
            float bottomT = EasingFunctions.Magnet(t * 2); // 0~1로 정규화
            Vector3 bottomTarget = Vector3.Lerp(bottomStart, topStart, 0.5f);
            bottom.transform.position = Vector3.Lerp(bottomStart, bottomTarget, bottomT);
        }
        else if (bottom.gameObject.activeSelf)
        {
            // 50% 시점에 아래쪽 블록 제거
            bottom.Destroy();
        }

        elapsed += Time.deltaTime;
        yield return null;
    }

    top.transform.position = targetPos;
}
```

## 구현 체크리스트
- [ ] AnimationManager 구현
- [ ] EasingFunctions 5종 구현
- [ ] 드롭 애니메이션 코루틴
- [ ] 병합 애니메이션 코루틴
- [ ] 아래쪽 병합 특수 애니메이션
- [ ] EffectManager 구현
- [ ] 8종 효과 파티클 프리팹
- [ ] ParticlePool 구현
- [ ] 속도 설정 UI 연동

## 테스트 항목
- [ ] 드롭 애니메이션 재생
- [ ] 드롭 속도 설정 반영
- [ ] 병합 애니메이션 재생
- [ ] 병합 속도 설정 반영
- [ ] 5종 Easing 동작 확인
- [ ] 8종 효과 표시 확인
- [ ] 아래쪽 병합 애니메이션 타이밍

## 의존성
- Core (설정)
- Blocks (Block)
- Unity Engine (ParticleSystem, Coroutines)

## 에셋 요구사항
- 8종 효과 파티클 프리팹
- 셰이더 (빛 산란, 물결 등)
- 애니메이션 커브 (옵션)
