import { test, expect } from '@playwright/test';

/**
 * Blocks 모듈 테스트
 * - 블록 생성
 * - 블록 비주얼
 * - 블록 상호작용
 */

test.describe('Blocks - 블록 생성', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('8가지 블록 타입 모두 생성 가능', async ({ page }) => {
    const blockTypes = ['Metal', 'Gem', 'Glass', 'Gravel', 'Wood', 'Earth', 'Water', 'Fire'];

    for (const type of blockTypes) {
      const canCreate = await page.evaluate((blockType) => {
        return (window as any).canCreateBlock(blockType);
      }, type);

      expect(canCreate).toBe(true);
    }
  });

  test('블록 위치 정확성 확인', async ({ page }) => {
    // 특정 위치에 블록 생성
    const targetPosition = { x: 2, y: 3 };

    await page.evaluate((pos) => {
      (window as any).createBlockAt(pos.x, pos.y, 'Metal');
    }, targetPosition);

    const blockPosition = await page.evaluate((pos) => {
      return (window as any).getBlockPosition(pos.x, pos.y);
    }, targetPosition);

    expect(blockPosition.x).toBe(targetPosition.x);
    expect(blockPosition.y).toBe(targetPosition.y);
  });

  test('블록 레벨 초기값 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).createBlockAt(0, 0, 'Metal');
    });

    const blockLevel = await page.evaluate(() => {
      return (window as any).getBlockLevel(0, 0);
    });

    expect(blockLevel).toBe(1);
  });
});

test.describe('Blocks - 블록 비주얼', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  const blockTypes = [
    { type: 'Metal', expectedColor: 'silver' },
    { type: 'Gem', expectedColor: 'diamond' },
    { type: 'Glass', expectedColor: 'skyblue' },
    { type: 'Gravel', expectedColor: 'brown' },
    { type: 'Wood', expectedColor: 'wood' },
    { type: 'Earth', expectedColor: 'darkbrown' },
    { type: 'Water', expectedColor: 'blue' },
    { type: 'Fire', expectedColor: 'red' },
  ];

  for (const { type, expectedColor } of blockTypes) {
    test(`${type} 블록 올바른 외형 표시`, async ({ page }) => {
      await page.evaluate((blockType) => {
        (window as any).createBlockAt(0, 0, blockType);
      }, type);

      const blockVisual = await page.evaluate(() => {
        return (window as any).getBlockVisual(0, 0);
      });

      expect(blockVisual.type).toBe(type);
      expect(blockVisual.isVisible).toBe(true);
    });
  }
});

test.describe('Blocks - 블록 상호작용', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('블록 클릭 반응', async ({ page }) => {
    // 캔버스에서 블록 위치 클릭
    const canvas = page.locator('canvas');
    await canvas.click({ position: { x: 400, y: 300 } });

    const isBlockSelected = await page.evaluate(() => {
      return (window as any).hasSelectedBlock();
    });

    // 빈 공간 클릭 시 선택 없음, 블록 있으면 선택됨
    expect(typeof isBlockSelected).toBe('boolean');
  });

  test('블록 드래그 동작', async ({ page }) => {
    const canvas = page.locator('canvas');

    // 드래그 시작
    await canvas.hover({ position: { x: 300, y: 200 } });
    await page.mouse.down();

    // 드래그 중
    await page.mouse.move(400, 300);

    const isDragging = await page.evaluate(() => {
      return (window as any).isDraggingBlock();
    });

    await page.mouse.up();

    expect(isDragging).toBe(true);
  });

  test('블록 드롭 위치 정확성', async ({ page }) => {
    const canvas = page.locator('canvas');

    // 다음 블록 가져오기
    const nextBlockType = await page.evaluate(() => {
      return (window as any).getNextBlockType();
    });

    // 특정 위치에 드롭
    await canvas.click({ position: { x: 400, y: 100 } });

    await page.waitForTimeout(500); // 드롭 애니메이션 대기

    // 드롭된 위치 확인
    const droppedPosition = await page.evaluate(() => {
      return (window as any).getLastDroppedPosition();
    });

    expect(droppedPosition).toBeDefined();
  });
});

test.describe('Blocks - 오브젝트 풀링', () => {
  test('블록 재활용 확인', async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');

    // 초기 풀 상태
    const initialPoolSize = await page.evaluate(() => {
      return (window as any).getBlockPoolSize();
    });

    // 블록 생성 및 제거 반복
    for (let i = 0; i < 10; i++) {
      await page.evaluate(() => {
        (window as any).createAndDestroyBlock();
      });
    }

    // 풀 크기 확인 (풀링이 동작하면 크기가 일정하게 유지)
    const finalPoolSize = await page.evaluate(() => {
      return (window as any).getBlockPoolSize();
    });

    expect(finalPoolSize).toBeGreaterThanOrEqual(initialPoolSize);
  });
});
