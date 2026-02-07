using System;

namespace HexaMerge.Core
{
    /// <summary>
    /// 게임 전역 이벤트 시스템
    /// </summary>
    public static class GameEvents
    {
        #region 게임 상태 이벤트

        /// <summary>게임 상태 변경 이벤트</summary>
        public static event Action<GameState> OnGameStateChanged;

        /// <summary>게임 시작 이벤트</summary>
        public static event Action OnGameStarted;

        /// <summary>게임 일시정지 이벤트</summary>
        public static event Action OnGamePaused;

        /// <summary>게임 재개 이벤트</summary>
        public static event Action OnGameResumed;

        /// <summary>게임 오버 이벤트</summary>
        public static event Action<int> OnGameOver; // 최종 점수

        /// <summary>게임 재시작 이벤트</summary>
        public static event Action OnGameRestarted;

        #endregion

        #region 점수/콤보 이벤트

        /// <summary>점수 변경 이벤트</summary>
        public static event Action<int> OnScoreChanged;

        /// <summary>콤보 변경 이벤트</summary>
        public static event Action<int> OnComboChanged;

        /// <summary>최고 점수 갱신 이벤트</summary>
        public static event Action<int> OnHighScoreUpdated;

        #endregion

        #region 블록 이벤트

        /// <summary>블록 드롭 이벤트 (블록 타입, 위치)</summary>
        public static event Action<int, UnityEngine.Vector2Int> OnBlockDropped;

        /// <summary>블록 병합 이벤트 (병합된 블록 수, 결과 레벨)</summary>
        public static event Action<int, int> OnBlocksMerged;

        /// <summary>블록 제거 이벤트</summary>
        public static event Action<UnityEngine.Vector2Int> OnBlockRemoved;

        #endregion

        #region 레벨업 이벤트

        /// <summary>레벨업 이벤트 (새 레벨)</summary>
        public static event Action<int> OnLevelUp;

        /// <summary>경험치 변경 이벤트 (현재 경험치, 필요 경험치)</summary>
        public static event Action<int, int> OnExpChanged;

        /// <summary>아이템 획득 이벤트 (아이템 ID)</summary>
        public static event Action<string> OnItemAcquired;

        /// <summary>아이템 사용 이벤트 (아이템 인덱스)</summary>
        public static event Action<int> OnItemUsed;

        #endregion

        #region 이벤트 발생 메서드

        public static void TriggerGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void TriggerGameStarted() => OnGameStarted?.Invoke();
        public static void TriggerGamePaused() => OnGamePaused?.Invoke();
        public static void TriggerGameResumed() => OnGameResumed?.Invoke();
        public static void TriggerGameOver(int finalScore) => OnGameOver?.Invoke(finalScore);
        public static void TriggerGameRestarted() => OnGameRestarted?.Invoke();

        public static void TriggerScoreChanged(int score) => OnScoreChanged?.Invoke(score);
        public static void TriggerComboChanged(int combo) => OnComboChanged?.Invoke(combo);
        public static void TriggerHighScoreUpdated(int highScore) => OnHighScoreUpdated?.Invoke(highScore);

        public static void TriggerBlockDropped(int blockType, UnityEngine.Vector2Int position)
            => OnBlockDropped?.Invoke(blockType, position);
        public static void TriggerBlocksMerged(int count, int resultLevel)
            => OnBlocksMerged?.Invoke(count, resultLevel);
        public static void TriggerBlockRemoved(UnityEngine.Vector2Int position)
            => OnBlockRemoved?.Invoke(position);

        public static void TriggerLevelUp(int newLevel) => OnLevelUp?.Invoke(newLevel);
        public static void TriggerExpChanged(int current, int required) => OnExpChanged?.Invoke(current, required);
        public static void TriggerItemAcquired(string itemId) => OnItemAcquired?.Invoke(itemId);
        public static void TriggerItemUsed(int itemIndex) => OnItemUsed?.Invoke(itemIndex);

        #endregion

        #region 이벤트 정리

        /// <summary>
        /// 모든 이벤트 구독을 해제합니다.
        /// 씬 전환 시 호출하여 메모리 누수를 방지합니다.
        /// </summary>
        public static void ClearAllEvents()
        {
            OnGameStateChanged = null;
            OnGameStarted = null;
            OnGamePaused = null;
            OnGameResumed = null;
            OnGameOver = null;
            OnGameRestarted = null;

            OnScoreChanged = null;
            OnComboChanged = null;
            OnHighScoreUpdated = null;

            OnBlockDropped = null;
            OnBlocksMerged = null;
            OnBlockRemoved = null;

            OnLevelUp = null;
            OnExpChanged = null;
            OnItemAcquired = null;
            OnItemUsed = null;
        }

        #endregion
    }
}
