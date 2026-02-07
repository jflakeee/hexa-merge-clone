# Blocks 모듈

## 개요
8가지 블록 종류를 정의하고 생성/관리하는 모듈입니다.

## 책임
- 블록 타입 정의 및 관리
- 블록 생성 (팩토리 패턴)
- 블록 비주얼 및 속성 관리
- 오브젝트 풀링

## 파일 구조
```
Blocks/
├── README.md
├── BlockType.cs          # 블록 종류 열거형
├── Block.cs              # 블록 컴포넌트
├── BlockFactory.cs       # 블록 생성 팩토리
├── BlockData.cs          # 블록 데이터 ScriptableObject
└── BlockPool.cs          # 오브젝트 풀
```

## 블록 종류 (8가지)

| ID | 이름 | 영문 | 색상 | 특성 |
|----|------|------|------|------|
| 0 | 금속 | Metal | 은색/회색 | 단단함, 금속 충돌 효과 |
| 1 | 보석 | Gem | 다이아몬드색 | 반짝임, 난반사 효과 |
| 2 | 유리 | Glass | 하늘색 투명 | 투명, 빛 산란 효과 |
| 3 | 자갈 | Gravel | 갈색 | 거침, 돌 효과 |
| 4 | 나무 | Wood | 갈색 | 따뜻함, 나무 소리 |
| 5 | 흙 | Earth | 진한 갈색 | 부드러움, 뭉개지는 효과 |
| 6 | 물 | Water | 파란색 | 흐름, 물결 효과 |
| 7 | 불 | Fire | 빨강/주황 | 타오름, 불꽃 효과 |

## 주요 클래스

### BlockType
```csharp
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
```

### Block
```csharp
public class Block : MonoBehaviour
{
    public BlockType Type { get; private set; }
    public Vector2Int GridPosition { get; set; }
    public int Level { get; private set; }

    public void Initialize(BlockType type, int level = 1);
    public void SetPosition(Vector2Int gridPos);
    public void Merge(Block other);
    public void LevelUp();
    public void Destroy();
}
```

### BlockFactory
```csharp
public class BlockFactory : MonoBehaviour
{
    public Block CreateBlock(BlockType type, Vector2Int position);
    public Block CreateRandomBlock(Vector2Int position);
    public Block CreateBlockWithSeed(Vector2Int position, SeededRandom random);
}
```

### BlockData (ScriptableObject)
```csharp
[CreateAssetMenu(fileName = "BlockData", menuName = "HexaMerge/BlockData")]
public class BlockData : ScriptableObject
{
    public BlockType type;
    public Sprite sprite;
    public Color color;
    public AudioClip dropSound;
    public AudioClip mergeSound;
    public GameObject effectPrefab;
}
```

## 블록 레벨 시스템
- 레벨 1부터 시작
- 동일 레벨 블록끼리만 병합 가능
- 병합 시 레벨 +1
- 레벨별 비주얼 차이 (크기, 광택 등)

## 오브젝트 풀링
```csharp
public class BlockPool : MonoBehaviour
{
    public Block GetBlock(BlockType type);
    public void ReturnBlock(Block block);
    public void PrewarmPool(int countPerType);
}
```

## 구현 체크리스트
- [ ] BlockType 열거형 정의
- [ ] Block 컴포넌트 구현
- [ ] BlockFactory 구현
- [ ] BlockData ScriptableObject 생성
- [ ] 8종 블록 프리팹 생성
- [ ] BlockPool 오브젝트 풀링
- [ ] 블록 비주얼 에셋

## 테스트 항목
- [ ] 8가지 블록 타입 생성 테스트
- [ ] 블록 위치 정확성 테스트
- [ ] 블록 레벨 시스템 테스트
- [ ] 오브젝트 풀 동작 테스트

## 의존성
- Core (SeededRandom)
- Unity Engine

## 에셋 요구사항
- 8종 블록 스프라이트 또는 3D 모델
- 레벨별 비주얼 변형
- 블록 머티리얼
