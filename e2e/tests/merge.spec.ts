import { test, expect } from '@playwright/test';

/**
 * Merge 모듈 테스트
 * - 기본 병합
 * - 방향 검증
 * - 연쇄 병합
 * - 아래쪽 병합 특수 처리
 * - 콤보 시스템
 */

test.describe('Merge - 기본 병합', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('동일 타입 블록 병합 성공', async ({ page }) => {
    // 동일 타입 블록 2개 생성
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
    });

    // 병합 시도
    const mergeResult = await page.evaluate(() => {
      return (window as any).tryMerge(0, 0, 1, 0);
    });

    expect(mergeResult.success).toBe(true);
  });

  test('다른 타입 블록 병합 실패', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Wood', 1);
    });

    const mergeResult = await page.evaluate(() => {
      return (window as any).tryMerge(0, 0, 1, 0);
    });

    expect(mergeResult.success).toBe(false);
  });

  test('동일 레벨 블록만 병합', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
    });

    const mergeResult = await page.evaluate(() => {
      return (window as any).tryMerge(0, 0, 1, 0);
    });

    expect(mergeResult.success).toBe(true);
  });

  test('다른 레벨 블록 병합 실패', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 2);
    });

    const mergeResult = await page.evaluate(() => {
      return (window as any).tryMerge(0, 0, 1, 0);
    });

    expect(mergeResult.success).toBe(false);
  });
});

test.describe('Merge - 방향 검증', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('좌측 인접 블록 병합 성공', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(1, 0, 'Metal', 1);
      (window as any).createBlockAt(0, 0, 'Metal', 1);
    });

    const isAdjacent = await page.evaluate(() => {
      return (window as any).isAdjacent(1, 0, 0, 0);
    });

    expect(isAdjacent).toBe(true);
  });

  test('우측 인접 블록 병합 성공', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
    });

    const isAdjacent = await page.evaluate(() => {
      return (window as any).isAdjacent(0, 0, 1, 0);
    });

    expect(isAdjacent).toBe(true);
  });

  test('상단 인접 블록 병합 성공', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(0, 1, 'Metal', 1);
    });

    const isAdjacent = await page.evaluate(() => {
      return (window as any).isAdjacent(0, 0, 0, 1);
    });

    expect(isAdjacent).toBe(true);
  });

  test('하단 인접 블록 병합 성공', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 1, 'Metal', 1);
      (window as any).createBlockAt(0, 0, 'Metal', 1);
    });

    const isAdjacent = await page.evaluate(() => {
      return (window as any).isAdjacent(0, 1, 0, 0);
    });

    expect(isAdjacent).toBe(true);
  });

  test('대각선 블록 병합 실패 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 1, 'Metal', 1);
    });

    const isAdjacent = await page.evaluate(() => {
      return (window as any).isAdjacent(0, 0, 1, 1);
    });

    expect(isAdjacent).toBe(false);
  });
});

test.describe('Merge - 연쇄 병합', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('2개 연속 병합 동작', async ({ page }) => {
    // 3개 블록 일렬 배치
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
      (window as any).createBlockAt(2, 0, 'Metal', 1);
    });

    // 첫 번째 병합 트리거
    await page.evaluate(() => {
      (window as any).triggerMergeChain(0, 0);
    });

    await page.waitForTimeout(1000); // 애니메이션 대기

    const chainCount = await page.evaluate(() => {
      return (window as any).getLastMergeChainCount();
    });

    expect(chainCount).toBeGreaterThanOrEqual(2);
  });

  test('체인 병합 완료 후 모든 블록 처리 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
      (window as any).createBlockAt(2, 0, 'Metal', 1);
      (window as any).createBlockAt(3, 0, 'Metal', 1);
    });

    await page.evaluate(() => {
      (window as any).triggerMergeChain(0, 0);
    });

    await page.waitForTimeout(2000);

    // 미처리 블록 확인
    const unmergedBlocks = await page.evaluate(() => {
      return (window as any).findUnmergedBlocks();
    });

    expect(unmergedBlocks.length).toBe(0);
  });
});

test.describe('Merge - 아래쪽 병합 특수 처리', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('위쪽 블록 중력 애니메이션 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 2, 'Metal', 1);
      (window as any).createBlockAt(0, 0, 'Metal', 1);
    });

    // 병합 트리거 및 애니메이션 시작
    await page.evaluate(() => {
      (window as any).triggerBottomMerge(0, 2, 0, 0);
    });

    // 중간 상태 확인
    await page.waitForTimeout(100);

    const topBlockMoving = await page.evaluate(() => {
      return (window as any).isBlockAnimating(0, 2);
    });

    expect(topBlockMoving).toBe(true);
  });

  test('아래쪽 블록 자석 애니메이션 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 2, 'Metal', 1);
      (window as any).createBlockAt(0, 0, 'Metal', 1);
    });

    await page.evaluate(() => {
      (window as any).triggerBottomMerge(0, 2, 0, 0);
    });

    await page.waitForTimeout(100);

    const bottomBlockMoving = await page.evaluate(() => {
      return (window as any).isBlockAnimating(0, 0);
    });

    expect(bottomBlockMoving).toBe(true);
  });

  test('아래쪽 블록 제거 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 2, 'Metal', 1);
      (window as any).createBlockAt(0, 0, 'Metal', 1);
    });

    await page.evaluate(() => {
      (window as any).triggerBottomMerge(0, 2, 0, 0);
    });

    await page.waitForTimeout(500); // 전체 애니메이션 대기

    const bottomBlockExists = await page.evaluate(() => {
      return (window as any).blockExistsAt(0, 0);
    });

    // 아래쪽 블록은 제거되고, 위쪽 블록이 해당 위치로 이동
    expect(bottomBlockExists).toBe(true); // 위쪽 블록이 이동해서 존재
  });
});

test.describe('Merge - 콤보 시스템', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('연속 병합 시 콤보 증가', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).resetCombo();
    });

    // 첫 번째 병합
    await page.evaluate(() => {
      (window as any).triggerMerge(1);
    });

    const combo1 = await page.evaluate(() => {
      return (window as any).getCurrentCombo();
    });

    expect(combo1).toBe(1);

    // 두 번째 병합 (타이머 내)
    await page.evaluate(() => {
      (window as any).triggerMerge(1);
    });

    const combo2 = await page.evaluate(() => {
      return (window as any).getCurrentCombo();
    });

    expect(combo2).toBe(2);
  });

  test('콤보 타이머 만료 시 리셋', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).triggerMerge(1);
    });

    // 콤보 타이머 대기 (기본 2초 + 여유)
    await page.waitForTimeout(3000);

    const combo = await page.evaluate(() => {
      return (window as any).getCurrentCombo();
    });

    expect(combo).toBe(0);
  });
});

test.describe('Merge - 병합 검증', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('병합 후 미병합 블록 없음 확인', async ({ page }) => {
    // 복잡한 블록 배치
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
      (window as any).createBlockAt(0, 1, 'Metal', 1);
      (window as any).createBlockAt(1, 1, 'Metal', 1);
    });

    // 병합 체인 트리거
    await page.evaluate(() => {
      (window as any).triggerMergeChain(0, 0);
    });

    await page.waitForTimeout(2000);

    // 검증 로직 실행
    await page.evaluate(() => {
      (window as any).validateAndMergeRemaining();
    });

    const unmerged = await page.evaluate(() => {
      return (window as any).findMergeableBlocks();
    });

    expect(unmerged.length).toBe(0);
  });
});
