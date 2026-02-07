# Sound 모듈

## 개요
게임의 모든 사운드를 관리하는 모듈입니다. 블록별 사운드, 콤보 피치, UI 사운드를 포함합니다.

## 책임
- 블록 드롭/병합 사운드 재생
- 콤보에 따른 피치 조절
- UI 사운드 재생
- 사운드 설정 관리
- AudioSource 풀링

## 파일 구조
```
Sound/
├── README.md
├── SoundManager.cs       # 사운드 관리자
├── SoundPool.cs          # AudioSource 풀링
├── SoundData.cs          # 사운드 데이터 SO
└── UISoundType.cs        # UI 사운드 타입
```

## 블록별 사운드

| 블록 | 드롭 사운드 | 병합 사운드 |
|------|------------|------------|
| 금속 | 금속 충돌음 (짧은 쾅) | 금속 타격음 (울림) |
| 보석 | 유리 부딪힘 (맑은 소리) | 반짝이는 소리 (찰랑) |
| 유리 | 유리 소리 (딩) | 깨지는 소리 (파삭) |
| 자갈 | 돌 굴러가는 소리 | 돌 부딪힘 (딱딱) |
| 나무 | 나무 소리 (톡) | 나무 타격음 (퉁) |
| 흙 | 부드러운 착지음 (퍽) | 뭉개지는 소리 (푹) |
| 물 | 물방울 소리 (똑) | 물 튀기는 소리 (첨벙) |
| 불 | 불 타오르는 소리 (훅) | 폭발음 (펑) |

## 콤보 피치 시스템

```csharp
기본 피치: 1.0
콤보당 증가: +0.1
최대 피치: 2.0

피치 계산:
pitch = Mathf.Min(1.0f + (combo * 0.1f), 2.0f)

콤보 0: 1.0
콤보 1: 1.1
콤보 2: 1.2
...
콤보 10+: 2.0 (최대)
```

## 사운드 타이밍

**중요:** 사운드는 애니메이션 시작과 동시에 재생되어야 합니다.
- 드롭 사운드: 블록이 떨어지기 시작할 때
- 병합 사운드: 병합 애니메이션 시작할 때
- 지연 없이 즉시 재생

## 주요 클래스

### SoundManager
```csharp
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public bool SoundEnabled { get; set; } = true;
    public float MasterVolume { get; set; } = 1.0f;
    public float SFXVolume { get; set; } = 1.0f;
    public float MusicVolume { get; set; } = 1.0f;

    // 블록 사운드
    public void PlayDropSound(BlockType type);
    public void PlayMergeSound(BlockType type, int combo = 0);

    // UI 사운드
    public void PlayUISound(UISoundType type);

    // 콤보 피치
    public void SetComboMultiplier(int combo);
    private float GetPitch(int combo);

    // 배경음악
    public void PlayBGM();
    public void StopBGM();
}
```

### SoundPool
```csharp
public class SoundPool : MonoBehaviour
{
    public AudioSource GetAudioSource();
    public void ReturnAudioSource(AudioSource source);
    public void PlayOneShot(AudioClip clip, float volume = 1f, float pitch = 1f);
}
```

### SoundData (ScriptableObject)
```csharp
[CreateAssetMenu(fileName = "SoundData", menuName = "HexaMerge/SoundData")]
public class SoundData : ScriptableObject
{
    [System.Serializable]
    public class BlockSound
    {
        public BlockType type;
        public AudioClip dropSound;
        public AudioClip mergeSound;
    }

    public BlockSound[] blockSounds;
    public AudioClip[] uiSounds;
    public AudioClip bgm;
}
```

### UISoundType
```csharp
public enum UISoundType
{
    ButtonClick,
    MenuOpen,
    MenuClose,
    LevelUp,
    GameOver,
    ComboBreak,
    ItemSelect,
    ScoreUp
}
```

## 사운드 프리로드

게임 시작 시 모든 사운드를 미리 로드하여 재생 지연을 방지합니다.

```csharp
public void PreloadSounds()
{
    foreach (var blockSound in soundData.blockSounds)
    {
        // AudioClip을 미리 로드
        blockSound.dropSound.LoadAudioData();
        blockSound.mergeSound.LoadAudioData();
    }
}
```

## 구현 체크리스트
- [ ] SoundManager 싱글톤 구현
- [ ] SoundPool AudioSource 풀링
- [ ] SoundData ScriptableObject 생성
- [ ] 8종 블록 드롭 사운드 연결
- [ ] 8종 블록 병합 사운드 연결
- [ ] 콤보 피치 조절 구현
- [ ] UI 사운드 구현
- [ ] 배경음악 재생
- [ ] 사운드 설정 저장/로드
- [ ] 사운드 프리로드

## 테스트 항목
- [ ] 8종 블록 드롭 사운드 재생
- [ ] 8종 블록 병합 사운드 재생
- [ ] 콤보 0: 피치 1.0
- [ ] 콤보 5: 피치 1.5
- [ ] 콤보 10+: 피치 2.0 (최대)
- [ ] 사운드 ON/OFF 동작
- [ ] 볼륨 조절 동작
- [ ] 사운드 타이밍 (지연 없음)

## 의존성
- Core (설정)
- Blocks (BlockType)
- Unity Engine (AudioSource, AudioClip)

## 에셋 요구사항
- 16개 블록 사운드 (8종 × 드롭/병합)
- 8개+ UI 사운드
- 배경음악 1개+

## 사운드 분석 도구

FFmpeg를 사용하여 플레이 영상에서 사운드 분석:
```bash
ffmpeg -i res/KakaoTalk_*.mp4 -vn -acodec copy output.aac
ffmpeg -i output.aac -af "silencedetect=noise=-30dB:d=0.5" -f null -
```

## 참고
- 플레이 영상: `res/KakaoTalk_20260122_202322979.mp4`
- 사운드 타이밍 분석 결과를 바탕으로 구현
