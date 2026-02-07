# 헥사 머지 클론 - 구현 검토 체크리스트

## 문서 정보
- **작성일:** 2026-02-07
- **목적:** 설계 명세 대비 구현 완료 여부 상세 검토
- **검토 방법:** 각 항목별 코드 존재 여부, 기능 동작 여부, 설계 일치 여부 확인

---

## 검토 범례
- [ ] 미검토
- [P] 코드 존재 확인 (Passed)
- [T] 테스트 통과 (Tested)
- [F] 실패/수정 필요 (Failed)
- [N] 해당 없음 (N/A)

---

## 1. Core (핵심 시스템)

### 1.1 GameManager (`Assets/Scripts/Core/GameManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 구현 | `GameManager.Instance` | |
| [ ] | 게임 상태 관리 (MainMenu, Playing, Paused, GameOver, LevelUp) | `GameState` enum, `CurrentState` | |
| [ ] | StartGame 메서드 | `StartGame()` | |
| [ ] | PauseGame 메서드 | `PauseGame()` | |
| [ ] | ResumeGame 메서드 | `ResumeGame()` | |
| [ ] | GameOver 메서드 | `TriggerGameOver()` | |
| [ ] | 게임 재시작 시 상태 완전 초기화 | `RestartGame()`, `ReturnToMainMenu()` | |
| [ ] | Time.timeScale 복원 | `ReturnToMainMenu()` 내부 | |

### 1.2 SeededRandom (`Assets/Scripts/Core/SeededRandom.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 시드 기반 난수 생성 | `SeededRandom` class | |
| [ ] | 일간 시드 생성 (날짜 기반) | `GetDailySeed()` | |
| [ ] | Next(min, max) 범위 난수 | `Next(int min, int max)` | |
| [ ] | NextFloat(min, max) 실수 난수 | `NextFloat(float min, float max)` | |
| [ ] | 시드 저장/복원 | `GetState()`, `SetState()` | |

### 1.3 GameEvents (`Assets/Scripts/Core/GameEvents.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | OnGameStateChanged 이벤트 | `event Action<GameState>` | |
| [ ] | OnScoreChanged 이벤트 | `event Action<int>` | |
| [ ] | OnComboChanged 이벤트 | `event Action<int>` | |
| [ ] | OnLevelUp 이벤트 | `event Action<int>` | |
| [ ] | OnBlockDropped 이벤트 | `event Action<int, Vector2Int>` | |
| [ ] | OnBlocksMerged 이벤트 | `event Action<int, int>` | |
| [ ] | ClearAllEvents 메서드 | `ClearAllEvents()` | |

### 1.4 ScoreManager (`Assets/Scripts/Core/ScoreManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 점수 계산 로직 | `CalculateScore()` | |
| [ ] | 병합 보상 배수 (1개=2배, 2개=4배, 3개=8배) | `GetMergeMultiplier()` | |
| [ ] | 최고 점수 저장 | `SaveHighScore()` | |
| [ ] | 점수 추가 메서드 | `AddScore()` | |

---

## 2. Blocks (블록 시스템)

### 2.1 BlockType (`Assets/Scripts/Blocks/BlockType.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 8종 블록 타입 정의 | `BlockType` enum | |
| [ ] | Metal (금속) | `BlockType.Metal` | |
| [ ] | Gem (보석) | `BlockType.Gem` | |
| [ ] | Glass (유리) | `BlockType.Glass` | |
| [ ] | Gravel (자갈) | `BlockType.Gravel` | |
| [ ] | Wood (나무) | `BlockType.Wood` | |
| [ ] | Earth (흙) | `BlockType.Earth` | |
| [ ] | Water (물) | `BlockType.Water` | |
| [ ] | Fire (불) | `BlockType.Fire` | |

### 2.2 Block (`Assets/Scripts/Blocks/Block.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 블록 타입 속성 | `Type` property | |
| [ ] | 블록 레벨 속성 | `Level` property | |
| [ ] | 그리드 위치 | `GridPosition` property | |
| [ ] | 애니메이션 상태 | `IsAnimating` property | |
| [ ] | 제거 예정 상태 | `IsMarkedForDestroy` property | |
| [ ] | Initialize 메서드 | `Initialize(type, level, data)` | |
| [ ] | CanMergeWith 메서드 | `CanMergeWith(other)` | |
| [ ] | LevelUp 메서드 | `LevelUp()` | |
| [ ] | OnLevelChanged 이벤트 | `event Action<int>` | |
| [ ] | OnTypeChanged 이벤트 | `event Action<BlockType>` | |

### 2.3 BlockFactory (`Assets/Scripts/Blocks/BlockFactory.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `BlockFactory.Instance` | |
| [ ] | CreateBlock 메서드 | `CreateBlock(type, level)` | |
| [ ] | CreateRandomBlock 메서드 | `CreateRandomBlock()` | |
| [ ] | 오브젝트 풀 구현 | `_blockPool` | |
| [ ] | ReturnToPool 메서드 | `ReturnToPool(block)` | |

### 2.4 ProceduralBlockSprites (`Assets/Scripts/Blocks/ProceduralBlockSprites.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 8종 블록 스프라이트 생성 | `CreateBlockSprite()` | |
| [ ] | 헥사곤 형태 렌더링 | `DrawHexagon()` | |
| [ ] | 블록별 고유 효과 적용 | `ApplyBlockEffect()` | |
| [ ] | 금속 광택 효과 | `case BlockType.Metal` | |
| [ ] | 보석 굴절 효과 | `case BlockType.Gem` | |
| [ ] | 유리 투명 효과 | `case BlockType.Glass` | |
| [ ] | 나무결 패턴 | `case BlockType.Wood` | |
| [ ] | 물 파동 효과 | `case BlockType.Water` | |
| [ ] | 불꽃 효과 | `case BlockType.Fire` | |
| [ ] | 레벨별 스프라이트 변형 | `GetSprite(type, level)` | |
| [ ] | 머티리얼 생성 | `GetMaterial(type)` | |

### 2.5 BlockSpriteApplicator (`Assets/Scripts/Blocks/BlockSpriteApplicator.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 스프라이트 자동 적용 | `ApplySprite()` | |
| [ ] | 프로시저럴/에셋 소스 선택 | `SpriteSource` enum | |
| [ ] | 글로우 효과 | `UpdateGlowEffect()` | |
| [ ] | 레벨 인디케이터 | `UpdateLevelIndicator()` | |

---

## 3. Merge (병합 로직)

### 3.1 MergeManager (`Assets/Scripts/Merge/MergeManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `MergeManager.Instance` | |
| [ ] | 그리드 관리 | `_grid` Dictionary | |
| [ ] | 병합 가능 여부 검사 | `CanMerge()` | |
| [ ] | 인접 블록 검사 (좌우, 상하만) | `GetAdjacentBlocks()` | |
| [ ] | 대각선 병합 제외 | 인접 방향 4방향만 | |
| [ ] | 병합 실행 | `ExecuteMerge()` | |
| [ ] | 연쇄 병합 처리 | `ProcessMergeChain()` | |
| [ ] | 미병합 블록 재검증 | `ValidateAndMergeRemainingCoroutine()` | |
| [ ] | 유효하지 않은 블록 정리 | `CleanupInvalidBlocks()` | |

### 3.2 MergeValidator (`Assets/Scripts/Merge/MergeValidator.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 타입 일치 검사 | `ValidateType()` | |
| [ ] | 레벨 일치 검사 | `ValidateLevel()` | |
| [ ] | 인접성 검사 | `ValidateAdjacency()` | |

### 3.3 ComboManager (`Assets/Scripts/Merge/ComboManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 콤보 카운터 | `CurrentCombo` property | |
| [ ] | 콤보 타이머 | `ComboTimer` property | |
| [ ] | 콤보 윈도우 시간 (기본 2초) | `_comboTimeWindow` | |
| [ ] | AddCombo 메서드 | `AddCombo()` | |
| [ ] | ResetCombo 메서드 | `ResetCombo()` | |
| [ ] | 콤보 피치 계산 | `GetCurrentPitch()` | |
| [ ] | OnComboChanged 이벤트 | `event Action<int>` | |

### 3.4 BottomMergeAnimator (`Assets/Scripts/Animation/BottomMergeAnimator.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 아래쪽 병합 특수 처리 | `PlayBottomMergeAnimation()` | |
| [ ] | 위쪽 블록 중력 애니메이션 | `_topBlockEasing = Gravity` | |
| [ ] | 아래쪽 블록 자석 애니메이션 | `_bottomBlockEasing = Magnet` | |
| [ ] | 50% 지점 겹침 처리 | `_meetingPointRatio = 0.5f` | |
| [ ] | 아래쪽 블록 페이드 아웃 | 코루틴 내 알파 처리 | |
| [ ] | 위쪽 블록 계속 하강 | 2단계 애니메이션 | |
| [ ] | onMeetingPoint 콜백 | 50% 도달 시 호출 | |

---

## 4. Animation (애니메이션 시스템)

### 4.1 EasingFunctions (`Assets/Scripts/Animation/EasingFunctions.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | Gravity easing | `EvaluateGravity()` | |
| [ ] | Magnet easing | `EvaluateMagnet()` | |
| [ ] | Cotton easing | `EvaluateCotton()` | |
| [ ] | Metal easing | `EvaluateMetal()` | |
| [ ] | Jelly easing | `EvaluateJelly()` | |
| [ ] | Evaluate 통합 메서드 | `Evaluate(type, t)` | |

### 4.2 AnimationManager (`Assets/Scripts/Animation/AnimationManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 드롭 애니메이션 | `PlayDropAnimation()` | |
| [ ] | 병합 애니메이션 | `PlayMergeAnimation()` | |
| [ ] | 드롭 속도 설정 (0~1000ms, 20ms 단위) | `SetDropDuration()` | |
| [ ] | 병합 속도 설정 (0~1000ms, 20ms 단위) | `SetMergeDuration()` | |
| [ ] | 젤리 효과 | `PlayJellyEffect()` | |

### 4.3 EffectManager (`Assets/Scripts/Animation/EffectManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 젤리 효과 | `EffectType.Jelly` | |
| [ ] | 물 효과 | `EffectType.Water` | |
| [ ] | 불 효과 | `EffectType.Fire` | |
| [ ] | 금속충돌불꽃 효과 | `EffectType.MetalSpark` | |
| [ ] | 전기스파크 효과 | `EffectType.ElectricSpark` | |
| [ ] | 얼음부서짐 효과 | `EffectType.IceShatter` | |
| [ ] | 빛산란 효과 | `EffectType.LightScatter` | |
| [ ] | 보석난반사반짝임 효과 | `EffectType.GemSparkle` | |
| [ ] | 블록 타입별 효과 매핑 | `GetEffectForBlock()` | |

### 4.4 ParticlePrefabManager (`Assets/Scripts/Animation/ParticlePrefabManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 효과별 파티클 생성 | `CreateParticleSystem()` | |
| [ ] | 파티클 풀링 | `_particlePools` | |
| [ ] | 파티클 자동 반환 | `ReturnAfterPlay()` | |
| [ ] | PlayAt 메서드 | `PlayAt(type, position, color)` | |

### 4.5 DropPreview (`Assets/Scripts/Animation/DropPreview.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 드롭 위치 미리보기 표시 | `Show()` | |
| [ ] | 유효/무효 상태 색상 | `_validColor`, `_invalidColor` | |
| [ ] | 병합 가능 상태 색상 | `_mergeColor` | |
| [ ] | 펄스 애니메이션 | `UpdatePulseAnimation()` | |
| [ ] | 페이드 효과 | `UpdateAlphaFade()` | |

---

## 5. Sound (사운드 시스템)

### 5.1 SoundManager (`Assets/Scripts/Sound/SoundManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `SoundManager.Instance` | |
| [ ] | AudioSource 풀링 | `SoundPool` | |
| [ ] | 볼륨 조절 | `SetMasterVolume()`, `SetSFXVolume()` | |
| [ ] | 사운드 ON/OFF | `SetSoundEnabled()` | |

### 5.2 블록별 사운드
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 금속 드롭/병합 사운드 | `PlayBlockSound(Metal)` | |
| [ ] | 보석 드롭/병합 사운드 | `PlayBlockSound(Gem)` | |
| [ ] | 유리 드롭/병합 사운드 | `PlayBlockSound(Glass)` | |
| [ ] | 자갈 드롭/병합 사운드 | `PlayBlockSound(Gravel)` | |
| [ ] | 나무 드롭/병합 사운드 | `PlayBlockSound(Wood)` | |
| [ ] | 흙 드롭/병합 사운드 | `PlayBlockSound(Earth)` | |
| [ ] | 물 드롭/병합 사운드 | `PlayBlockSound(Water)` | |
| [ ] | 불 드롭/병합 사운드 | `PlayBlockSound(Fire)` | |

### 5.3 콤보 피치
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 기본 피치 1.0 | `_basePitch = 1.0f` | |
| [ ] | 콤보당 피치 +0.1 증가 | `GetPitchForCombo()` | |
| [ ] | 최대 피치 2.0 제한 | `Mathf.Min(pitch, 2.0f)` | |
| [ ] | 콤보 리셋 시 피치 초기화 | 콤보 리셋 이벤트 연동 | |

---

## 6. UI (사용자 인터페이스)

### 6.1 MainMenuUI (`Assets/Scripts/UI/MainMenuUI.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 시작 버튼 | `_startButton` | |
| [ ] | 일간 도전 버튼 | `_dailyChallengeButton` | |
| [ ] | 설정 버튼 | `_settingsButton` | |
| [ ] | 랭킹 버튼 | `_rankingButton` | |

### 6.2 GameUI (`Assets/Scripts/UI/GameUI.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 점수 표시 | `SetScore()` | |
| [ ] | 점수 카운트 애니메이션 | `UpdateScoreAnimation()` | |
| [ ] | 콤보 표시 | `SetCombo()` | |
| [ ] | 콤보 하이라이트 (5 이상) | `PlayComboHighlightAnimation()` | |
| [ ] | 레벨 표시 | `SetLevel()` | |
| [ ] | 경험치 바 | `SetExpProgress()` | |
| [ ] | 다음 블록 미리보기 | `SetNextBlock()` | |
| [ ] | 아이템 버튼 | `_itemButtons` | |
| [ ] | 설정/랭킹/일시정지/상점 버튼 | 각 버튼 필드 | |
| [ ] | GameEvents 구독 | `SubscribeToGameEvents()` | |

### 6.3 SettingsUI (`Assets/Scripts/UI/SettingsUI.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 사운드 ON/OFF | 토글 버튼 | |
| [ ] | 진동 ON/OFF | 토글 버튼 | |
| [ ] | 드롭 속도 슬라이더 (0~1000ms) | `_dropSpeedSlider` | |
| [ ] | 병합 속도 슬라이더 (0~1000ms) | `_mergeSpeedSlider` | |
| [ ] | 20ms 단위 조절 | 슬라이더 스텝 | |

### 6.4 LevelUpUI (`Assets/Scripts/UI/LevelUpUI.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 3개 아이템 카드 표시 | `ShowChoices()` | |
| [ ] | 아이템 정보 표시 | 카드 내 정보 | |
| [ ] | 선택 버튼 | 각 카드 버튼 | |
| [ ] | 순차 등장 애니메이션 | `ShowCardsSequentially()` | |

### 6.5 GridRenderer (`Assets/Scripts/UI/GridRenderer.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 헥사곤 그리드 렌더링 | `RenderGrid()` | |
| [ ] | 드롭 위치 음영 표시 | `ShowDropShadow()` | |
| [ ] | 마우스/터치 위치 추적 | `GetGridPositionFromScreen()` | |
| [ ] | 호버 시점 미리보기 | `OnHover()` | |

---

## 7. Network (네트워크/랭킹)

### 7.1 NetworkManager (`Assets/Scripts/Network/NetworkManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `NetworkManager.Instance` | |
| [ ] | 연결 상태 관리 | `ConnectionState` | |
| [ ] | HTTP GET 요청 | `GetRequest()` | |
| [ ] | HTTP POST 요청 | `PostRequest()` | |
| [ ] | 재시도 로직 (최대 3회) | `_maxRetries` | |

### 7.2 AuthManager (`Assets/Scripts/Network/AuthManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 앱 ID 생성 (비로그인) | `GenerateAppId()` | |
| [ ] | Google Sign-In 연동 | `SignInWithGoogle()` | |
| [ ] | 로그인 상태 관리 | `AuthState` | |
| [ ] | 로그아웃 기능 | `SignOut()` | |
| [ ] | 프로필 관리 | `CurrentProfile` | |

### 7.3 RankingManager (`Assets/Scripts/Network/RankingManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 전체 랭킹 조회 | `GetGlobalRanking()` | |
| [ ] | 일간 랭킹 조회 (시드별) | `GetDailyRanking()` | |
| [ ] | 점수 제출 | `SubmitScore()` | |
| [ ] | 랭킹 캐싱 (60초) | `_cacheExpiration` | |
| [ ] | 내 순위 조회 | `GetMyRank()` | |

### 7.4 RealtimeRankingManager (`Assets/Scripts/Network/RealtimeRankingManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | WebSocket 연결 | `Connect()` | |
| [ ] | 연결 상태 관리 | `RealtimeConnectionState` | |
| [ ] | 랭킹 구독 | `Subscribe()` | |
| [ ] | 실시간 점수 제출 | `SubmitScore()` | |
| [ ] | 폴링 폴백 | `StartPollingFallback()` | |
| [ ] | 내 순위 변경 알림 | `OnMyRankChanged` event | |
| [ ] | 하트비트 | `HeartbeatCoroutine()` | |
| [ ] | 재연결 로직 | `ReconnectCoroutine()` | |

### 7.5 FirebaseManager (`Assets/Scripts/Network/FirebaseConfig.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | Firebase 설정 ScriptableObject | `FirebaseConfig` | |
| [ ] | Firebase 초기화 | `FirebaseManager.Initialize()` | |
| [ ] | 익명 인증 | `SignInAnonymously()` | |
| [ ] | Google 인증 | `SignInWithGoogle()` | |
| [ ] | Database 읽기/쓰기 | `ReadData()`, `WriteData()` | |
| [ ] | Cloud Functions 호출 | `CallFunction()` | |

---

## 8. Monetization (수익화)

### 8.1 AdManager (`Assets/Scripts/Monetization/AdManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `AdManager.Instance` | |
| [ ] | 보상형 광고만 (강제 광고 없음) | 정책 확인 | |
| [ ] | 광고 로드 | `LoadRewardedAd()` | |
| [ ] | 광고 표시 | `ShowRewardedAd()` | |
| [ ] | 보상 지급 | `GrantReward()` | |
| [ ] | 광고 제거 상태 확인 | `IsAdRemoved` | |

### 8.2 IAPManager (`Assets/Scripts/Monetization/IAPManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `IAPManager.Instance` | |
| [ ] | 광고 제거 상품 (₩3,900) | `ProductId: remove_ads` | |
| [ ] | 스타터 팩 | `ProductId: starter_pack` | |
| [ ] | 코인 패키지 (소/중/대) | 각 상품 ID | |
| [ ] | 구매 처리 | `PurchaseProduct()` | |
| [ ] | 구매 복원 | `RestorePurchases()` | |

### 8.3 보상 타입 (`Assets/Scripts/Monetization/RewardType.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 추가 생명 | `RewardType.ExtraLife` | |
| [ ] | 랜덤 아이템 | `RewardType.RandomItem` | |
| [ ] | 점수 부스터 | `RewardType.ScoreBooster` | |
| [ ] | 코인 | `RewardType.Coins` | |
| [ ] | 경험치 부스터 | `RewardType.ExpBooster` | |
| [ ] | 블록 제거 | `RewardType.BlockRemover` | |

---

## 9. Progression (성장 시스템)

### 9.1 ExperienceSystem (`Assets/Scripts/Progression/ExperienceSystem.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 경험치 획득 | `AddExperience()` | |
| [ ] | 레벨별 필요 경험치 (지수 증가) | `GetRequiredExp()` | |
| [ ] | 레벨업 감지 | `CheckLevelUp()` | |

### 9.2 ProgressionManager (`Assets/Scripts/Progression/ProgressionManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `ProgressionManager.Instance` | |
| [ ] | 레벨업 선택지 생성 (3개) | `GenerateChoices()` | |
| [ ] | 아이템 선택 처리 | `SelectItem()` | |
| [ ] | 아이템 효과 적용 | `ApplyItemEffects()` | |

### 9.3 Item (`Assets/Scripts/Progression/Item.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 점수 부스터 | `ItemType.ScoreBooster` | |
| [ ] | 경험치 부스터 | `ItemType.ExpBooster` | |
| [ ] | 콤보 연장 | `ItemType.ComboExtender` | |
| [ ] | 랜덤 블록 제거 | `ItemType.RandomRemover` | |
| [ ] | 블록 변환 | `ItemType.BlockTransformer` | |
| [ ] | 아이템 레벨업 (최대 5레벨) | `LevelUp()` | |
| [ ] | 4등급 희귀도 | `ItemRarity` enum | |

### 9.4 ThemeStageSystem (`Assets/Scripts/Progression/ThemeStageSystem.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 17단계 테마 정의 | `ThemeStage` enum | |
| [ ] | 단계별 비주얼 변경 | `GetThemeVisuals()` | |
| [ ] | 단계별 특수 효과 | `ApplyThemeEffects()` | |
| [ ] | 스코어 기반 테마 전환 | `GetStageForScore()` | |
| [ ] | 배경색 애니메이션 전환 | `TransitionToStage()` | |

---

## 10. 저장/로드

### 10.1 SaveManager (`Assets/Scripts/SaveSystem/SaveManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 싱글톤 패턴 | `SaveManager.Instance` | |
| [ ] | 파일 저장 | `SaveToFile()` | |
| [ ] | PlayerPrefs 저장 | `SaveToPlayerPrefs()` | |
| [ ] | 자동 저장 (60초) | `_autoSaveInterval` | |
| [ ] | AES 암호화 | `EncryptData()` | |
| [ ] | 백업 파일 관리 | `CreateBackup()` | |

### 10.2 SaveData (`Assets/Scripts/SaveSystem/SaveData.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 사용자 정보 | `UserInfo` | |
| [ ] | 점수 데이터 | `ScoreData` | |
| [ ] | 진행 상황 | `ProgressData` | |
| [ ] | 설정 | `SettingsData` | |
| [ ] | 구매 내역 | `PurchaseData` | |
| [ ] | 통계 | `StatsData` | |
| [ ] | 그리드 상태 | `GridState` | |

### 10.3 CloudSaveManager (`Assets/Scripts/SaveSystem/CloudSaveManager.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | 클라우드 저장 | `SaveToCloud()` | |
| [ ] | 클라우드 로드 | `LoadFromCloud()` | |
| [ ] | 로컬-클라우드 동기화 | `SyncWithCloud()` | |
| [ ] | 충돌 해결 (6종 전략) | `ConflictResolutionStrategy` | |

---

## 11. 플랫폼 빌드

### 11.1 WebGL (`Assets/Editor/WebGLOptimizer.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | WebGL 빌드 설정 | `OnPreprocessBuild()` | |
| [ ] | 메모리 최적화 (256MB) | 메모리 설정 | |
| [ ] | Gzip 압축 | 압축 설정 | |
| [ ] | 커스텀 템플릿 | `WebGLTemplates/HexaMerge/` | |
| [ ] | Playwright 테스트 인터페이스 | `index.html` 내 JS | |

### 11.2 Android (`Assets/Editor/AndroidOptimizer.cs`)
| 항목 | 설계 요구사항 | 구현 파일/메서드 | 검토 |
|------|--------------|-----------------|------|
| [ ] | Android 빌드 설정 | `OnPreprocessBuild()` | |
| [ ] | API Level 23~33 | 설정 확인 | |
| [ ] | ARM64 + ARMv7 | 아키텍처 설정 | |
| [ ] | Keystore 설정 가이드 | 문서화 | |
| [ ] | APK/AAB 빌드 메뉴 | `BuildSettings.cs` | |

---

## 12. 버그 수정 확인

### 12.1 수정된 버그 검증
| 항목 | 버그 설명 | 수정 내용 | 검토 |
|------|----------|----------|------|
| [ ] | 블록 병합 불완전 | `CleanupInvalidBlocks()` 추가 | |
| [ ] | 게임오버 후 메인화면 전환 오류 | `Time.timeScale` 복원 순서 수정 | |
| [ ] | 하단 3번째 아이템 무반응 | `ignoreCount` 파라미터 추가 | |
| [ ] | 우상단 2,3,4번째 아이콘 무반응 | 버튼 이벤트 연결 | |

---

## 13. 통합 테스트 체크리스트

### 13.1 게임 흐름 테스트
| 항목 | 테스트 내용 | 검토 |
|------|------------|------|
| [ ] | 메인 메뉴 → 게임 시작 | |
| [ ] | 블록 드롭 동작 | |
| [ ] | 블록 병합 동작 | |
| [ ] | 연쇄 병합 동작 | |
| [ ] | 콤보 증가/리셋 | |
| [ ] | 점수 증가 | |
| [ ] | 레벨업 트리거 | |
| [ ] | 레벨업 선택 화면 | |
| [ ] | 게임 오버 조건 | |
| [ ] | 게임 오버 화면 | |
| [ ] | 메인 메뉴 복귀 | |
| [ ] | 게임 재시작 | |

### 13.2 UI 상호작용 테스트
| 항목 | 테스트 내용 | 검토 |
|------|------------|------|
| [ ] | 모든 버튼 클릭 반응 | |
| [ ] | 슬라이더 조작 | |
| [ ] | 설정 저장/로드 | |
| [ ] | 팝업 열기/닫기 | |

### 13.3 애니메이션 테스트
| 항목 | 테스트 내용 | 검토 |
|------|------------|------|
| [ ] | 드롭 애니메이션 부드러움 | |
| [ ] | 병합 애니메이션 부드러움 | |
| [ ] | 아래쪽 병합 50% 겹침 | |
| [ ] | 파티클 효과 표시 | |
| [ ] | UI 전환 애니메이션 | |

### 13.4 사운드 테스트
| 항목 | 테스트 내용 | 검토 |
|------|------------|------|
| [ ] | 블록별 사운드 재생 | |
| [ ] | 콤보 피치 변화 | |
| [ ] | UI 사운드 재생 | |
| [ ] | BGM 재생 | |
| [ ] | 음소거 동작 | |

---

## 14. 성능 체크리스트

### 14.1 메모리 관리
| 항목 | 확인 사항 | 검토 |
|------|----------|------|
| [ ] | 오브젝트 풀 정상 동작 | |
| [ ] | 파티클 풀 정상 동작 | |
| [ ] | 이벤트 구독 해제 | |
| [ ] | 코루틴 정리 | |

### 14.2 프레임 레이트
| 항목 | 확인 사항 | 검토 |
|------|----------|------|
| [ ] | 60fps 유지 (에디터) | |
| [ ] | 병합 시 프레임 드롭 없음 | |
| [ ] | 파티클 다량 생성 시 안정 | |

---

## 검토 결과 요약

| 카테고리 | 총 항목 | 통과 | 실패 | 미검토 |
|----------|--------|------|------|--------|
| Core | | | | |
| Blocks | | | | |
| Merge | | | | |
| Animation | | | | |
| Sound | | | | |
| UI | | | | |
| Network | | | | |
| Monetization | | | | |
| Progression | | | | |
| 저장/로드 | | | | |
| 플랫폼 빌드 | | | | |
| 버그 수정 | | | | |
| 통합 테스트 | | | | |
| 성능 | | | | |
| **총계** | | | | |

---

## 검토자 정보

- **검토자:**
- **검토일:**
- **비고:**

---

## 변경 이력

| 날짜 | 버전 | 변경 내용 |
|------|------|----------|
| 2026-02-07 | 1.0 | 초기 작성 |
