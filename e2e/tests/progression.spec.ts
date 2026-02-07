import { test, expect } from '@playwright/test';

/**
 * Progression 모듈 테스트
 * - 경험치
 * - 레벨업
 * - 아이템
 * - 아이템 레벨업
 */

test.describe('Progression - 경험치', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('블록 드롭 시 경험치 획득', async ({ page }) => {
    const initialExp = await page.evaluate(() => {
      return (window as any).getCurrentExp();
    });

    // 블록 드롭
    const canvas = page.locator('canvas');
    await canvas.click({ position: { x: 400, y: 100 } });

    await page.waitForTimeout(500);

    const newExp = await page.evaluate(() => {
      return (window as any).getCurrentExp();
    });

    expect(newExp).toBeGreaterThan(initialExp);
  });

  test('병합 시 추가 경험치', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).resetExp();
      (window as any).createBlockAt(0, 0, 'Metal', 1);
      (window as any).createBlockAt(1, 0, 'Metal', 1);
    });

    const beforeMerge = await page.evaluate(() => {
      return (window as any).getCurrentExp();
    });

    await page.evaluate(() => {
      (window as any).triggerMerge(1);
    });

    const afterMerge = await page.evaluate(() => {
      return (window as any).getCurrentExp();
    });

    // 병합 시 추가 경험치
    expect(afterMerge - beforeMerge).toBeGreaterThan(10);
  });

  test('경험치 바 UI 업데이트', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).setExp(50);
    });

    const expBarProgress = await page.evaluate(() => {
      return (window as any).getExpBarProgress();
    });

    expect(expBarProgress).toBeGreaterThan(0);
    expect(expBarProgress).toBeLessThanOrEqual(1);
  });
});

test.describe('Progression - 레벨업', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('경험치 충족 시 레벨업', async ({ page }) => {
    const initialLevel = await page.evaluate(() => {
      return (window as any).getCurrentLevel();
    });

    // 레벨업에 필요한 경험치 설정
    await page.evaluate(() => {
      const expNeeded = (window as any).getExpToNextLevel();
      (window as any).addExp(expNeeded);
    });

    const newLevel = await page.evaluate(() => {
      return (window as any).getCurrentLevel();
    });

    expect(newLevel).toBe(initialLevel + 1);
  });

  test('레벨업 선택 화면 표시', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).triggerLevelUp();
    });

    const levelUpVisible = await page.evaluate(() => {
      return (window as any).isLevelUpVisible();
    });

    expect(levelUpVisible).toBe(true);
  });

  test('3개 선택지 생성', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).triggerLevelUp();
    });

    const choices = await page.evaluate(() => {
      return (window as any).getLevelUpChoices();
    });

    expect(choices.length).toBe(3);
  });
});

test.describe('Progression - 아이템 효과', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('점수 부스터 효과 확인', async ({ page }) => {
    // 점수 부스터 아이템 획득
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
    });

    // 점수 배율 확인
    const scoreMultiplier = await page.evaluate(() => {
      return (window as any).getScoreMultiplier();
    });

    expect(scoreMultiplier).toBeGreaterThan(1);
  });

  test('경험치 부스터 효과 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).acquireItem('exp_booster');
    });

    const expMultiplier = await page.evaluate(() => {
      return (window as any).getExpMultiplier();
    });

    expect(expMultiplier).toBeGreaterThan(1);
  });

  test('콤보 연장 효과 확인', async ({ page }) => {
    const defaultComboTime = await page.evaluate(() => {
      return (window as any).getComboTime();
    });

    await page.evaluate(() => {
      (window as any).acquireItem('combo_extend');
    });

    const newComboTime = await page.evaluate(() => {
      return (window as any).getComboTime();
    });

    expect(newComboTime).toBeGreaterThan(defaultComboTime);
  });

  test('랜덤 블록 제거 효과 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).acquireItem('random_remove');
    });

    // 아이템 효과 트리거 (예: 10회 드롭 후)
    for (let i = 0; i < 10; i++) {
      await page.evaluate(() => {
        (window as any).simulateDrop();
      });
    }

    const blockRemoved = await page.evaluate(() => {
      return (window as any).wasBlockRemovedByItem();
    });

    expect(blockRemoved).toBe(true);
  });

  test('블록 변환 효과 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).acquireItem('block_transform');
    });

    // 아이템 효과 트리거
    for (let i = 0; i < 20; i++) {
      await page.evaluate(() => {
        (window as any).simulateDrop();
      });
    }

    const blockTransformed = await page.evaluate(() => {
      return (window as any).wasBlockTransformedByItem();
    });

    expect(blockTransformed).toBe(true);
  });
});

test.describe('Progression - 아이템 레벨업', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('동일 아이템 재선택 시 레벨업', async ({ page }) => {
    // 첫 번째 획득
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
    });

    const level1 = await page.evaluate(() => {
      return (window as any).getItemLevel('score_booster');
    });

    expect(level1).toBe(1);

    // 같은 아이템 다시 획득
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
    });

    const level2 = await page.evaluate(() => {
      return (window as any).getItemLevel('score_booster');
    });

    expect(level2).toBe(2);
  });

  test('레벨업 효과 증가 확인', async ({ page }) => {
    // 레벨 1
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
    });

    const multiplier1 = await page.evaluate(() => {
      return (window as any).getScoreMultiplier();
    });

    // 레벨 2
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
    });

    const multiplier2 = await page.evaluate(() => {
      return (window as any).getScoreMultiplier();
    });

    expect(multiplier2).toBeGreaterThan(multiplier1);
  });

  test('최대 레벨 제한 확인', async ({ page }) => {
    // 최대 레벨까지 업그레이드
    for (let i = 0; i < 10; i++) {
      await page.evaluate(() => {
        (window as any).acquireItem('score_booster');
      });
    }

    const level = await page.evaluate(() => {
      return (window as any).getItemLevel('score_booster');
    });

    // 최대 레벨 5
    expect(level).toBeLessThanOrEqual(5);
  });
});

test.describe('Progression - 소유 아이템', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('획득한 아이템 목록 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
      (window as any).acquireItem('exp_booster');
    });

    const ownedItems = await page.evaluate(() => {
      return (window as any).getOwnedItems();
    });

    expect(ownedItems.length).toBe(2);
    expect(ownedItems).toContain('score_booster');
    expect(ownedItems).toContain('exp_booster');
  });

  test('아이템 저장/로드', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).acquireItem('score_booster');
      (window as any).saveProgress();
    });

    // 페이지 새로고침
    await page.reload();
    await page.waitForTimeout(5000);

    // 저장된 아이템 확인
    const ownedItems = await page.evaluate(() => {
      return (window as any).getOwnedItems();
    });

    expect(ownedItems).toContain('score_booster');
  });
});
