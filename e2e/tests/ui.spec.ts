import { test, expect } from '@playwright/test';

/**
 * UI 모듈 테스트
 * - 메인 메뉴
 * - 게임 화면
 * - 그리드
 * - 설정
 * - 게임오버
 * - 버튼 반응
 */

test.describe('UI - 메인 메뉴', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('메인 메뉴 표시 확인', async ({ page }) => {
    const mainMenu = await page.evaluate(() => {
      return (window as any).isMainMenuVisible();
    });

    expect(mainMenu).toBe(true);
  });

  test('시작 버튼 동작', async ({ page }) => {
    await page.click('[data-testid="start-button"]');

    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Playing');
  });

  test('설정 버튼 동작', async ({ page }) => {
    await page.click('[data-testid="settings-button"]');

    const settingsVisible = await page.evaluate(() => {
      return (window as any).isSettingsVisible();
    });

    expect(settingsVisible).toBe(true);
  });

  test('랭킹 버튼 동작', async ({ page }) => {
    await page.click('[data-testid="ranking-button"]');

    const rankingVisible = await page.evaluate(() => {
      return (window as any).isRankingVisible();
    });

    expect(rankingVisible).toBe(true);
  });
});

test.describe('UI - 게임 화면', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('상단 바 표시 확인', async ({ page }) => {
    const topBarVisible = await page.evaluate(() => {
      return (window as any).isTopBarVisible();
    });

    expect(topBarVisible).toBe(true);
  });

  test('점수 표시 업데이트', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).setScore(12345);
    });

    const displayedScore = await page.evaluate(() => {
      return (window as any).getDisplayedScore();
    });

    expect(displayedScore).toBe(12345);
  });

  test('설정 버튼 동작 (게임 중)', async ({ page }) => {
    await page.click('[data-testid="game-settings-button"]');

    const settingsVisible = await page.evaluate(() => {
      return (window as any).isSettingsVisible();
    });

    expect(settingsVisible).toBe(true);
  });
});

test.describe('UI - 그리드', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('헥사곤 그리드 렌더링', async ({ page }) => {
    const gridRendered = await page.evaluate(() => {
      return (window as any).isGridRendered();
    });

    expect(gridRendered).toBe(true);
  });

  test('그리드 크기 최대화 확인', async ({ page }) => {
    const gridSize = await page.evaluate(() => {
      return (window as any).getGridSize();
    });

    // 화면 높이의 60% 이상 차지해야 함
    const viewportHeight = await page.evaluate(() => window.innerHeight);
    expect(gridSize.height).toBeGreaterThan(viewportHeight * 0.6);
  });

  test('드롭 위치 음영 표시 (호버)', async ({ page }) => {
    const canvas = page.locator('canvas');
    await canvas.hover({ position: { x: 400, y: 200 } });

    const previewVisible = await page.evaluate(() => {
      return (window as any).isDropPreviewVisible();
    });

    expect(previewVisible).toBe(true);
  });

  test('드롭 위치 음영 표시 (클릭)', async ({ page }) => {
    const canvas = page.locator('canvas');
    await canvas.click({ position: { x: 400, y: 200 } });

    // 클릭 직전 미리보기가 표시되었는지
    const previewWasVisible = await page.evaluate(() => {
      return (window as any).wasDropPreviewVisibleBeforeClick();
    });

    expect(previewWasVisible).toBe(true);
  });
});

test.describe('UI - 하단 바', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('다음 블록 미리보기 표시', async ({ page }) => {
    const nextBlockVisible = await page.evaluate(() => {
      return (window as any).isNextBlockPreviewVisible();
    });

    expect(nextBlockVisible).toBe(true);
  });

  test('아이템 버튼 1 동작', async ({ page }) => {
    await page.click('[data-testid="item-button-1"]');

    const itemUsed = await page.evaluate(() => {
      return (window as any).wasItemUsed(1);
    });

    expect(itemUsed).toBe(true);
  });

  test('아이템 버튼 2 동작', async ({ page }) => {
    await page.click('[data-testid="item-button-2"]');

    const itemUsed = await page.evaluate(() => {
      return (window as any).wasItemUsed(2);
    });

    expect(itemUsed).toBe(true);
  });

  test('아이템 버튼 3 동작 (버그 수정 확인)', async ({ page }) => {
    await page.click('[data-testid="item-button-3"]');

    const itemUsed = await page.evaluate(() => {
      return (window as any).wasItemUsed(3);
    });

    // 이전 버그: 반응 없음 - 수정 후 true 예상
    expect(itemUsed).toBe(true);
  });
});

test.describe('UI - 일시정지', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
    await page.click('[data-testid="pause-button"]');
  });

  test('일시정지 메뉴 표시', async ({ page }) => {
    const pauseMenuVisible = await page.evaluate(() => {
      return (window as any).isPauseMenuVisible();
    });

    expect(pauseMenuVisible).toBe(true);
  });

  test('계속하기 버튼 동작', async ({ page }) => {
    await page.click('[data-testid="resume-button"]');

    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Playing');
  });

  test('메인메뉴 버튼 동작', async ({ page }) => {
    await page.click('[data-testid="main-menu-button"]');

    const mainMenuVisible = await page.evaluate(() => {
      return (window as any).isMainMenuVisible();
    });

    expect(mainMenuVisible).toBe(true);
  });
});

test.describe('UI - 게임오버', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
    await page.evaluate(() => {
      (window as any).triggerGameOver();
    });
  });

  test('게임오버 화면 표시', async ({ page }) => {
    const gameOverVisible = await page.evaluate(() => {
      return (window as any).isGameOverVisible();
    });

    expect(gameOverVisible).toBe(true);
  });

  test('최종 점수 표시', async ({ page }) => {
    const scoreDisplayed = await page.evaluate(() => {
      return (window as any).isScoreDisplayedOnGameOver();
    });

    expect(scoreDisplayed).toBe(true);
  });

  test('다시하기 버튼 동작', async ({ page }) => {
    await page.click('[data-testid="restart-button"]');

    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Playing');
  });
});

test.describe('UI - 설정', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="settings-button"]');
  });

  test('사운드 토글 동작', async ({ page }) => {
    const initialState = await page.evaluate(() => {
      return (window as any).isSoundEnabled();
    });

    await page.click('[data-testid="sound-toggle"]');

    const newState = await page.evaluate(() => {
      return (window as any).isSoundEnabled();
    });

    expect(newState).toBe(!initialState);
  });

  test('드롭 속도 슬라이더 동작', async ({ page }) => {
    // 슬라이더를 50% 위치로 이동
    const slider = page.locator('[data-testid="drop-speed-slider"]');
    await slider.fill('500');

    const dropSpeed = await page.evaluate(() => {
      return (window as any).getDropDuration();
    });

    expect(dropSpeed).toBe(500);
  });

  test('병합 속도 슬라이더 동작', async ({ page }) => {
    const slider = page.locator('[data-testid="merge-speed-slider"]');
    await slider.fill('300');

    const mergeSpeed = await page.evaluate(() => {
      return (window as any).getMergeDuration();
    });

    expect(mergeSpeed).toBe(300);
  });
});

test.describe('UI - 레벨업', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
    await page.evaluate(() => {
      (window as any).triggerLevelUp();
    });
  });

  test('레벨업 화면 표시', async ({ page }) => {
    const levelUpVisible = await page.evaluate(() => {
      return (window as any).isLevelUpVisible();
    });

    expect(levelUpVisible).toBe(true);
  });

  test('3개 아이템 카드 표시', async ({ page }) => {
    const cardCount = await page.evaluate(() => {
      return (window as any).getLevelUpCardCount();
    });

    expect(cardCount).toBe(3);
  });

  test('아이템 선택 동작', async ({ page }) => {
    await page.click('[data-testid="item-card-1"]');

    const itemSelected = await page.evaluate(() => {
      return (window as any).wasLevelUpItemSelected();
    });

    expect(itemSelected).toBe(true);

    // 게임 재개 확인
    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Playing');
  });
});

test.describe('UI - 버튼 반응 (버그 검증)', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('하단 3번째 아이템 반응 확인', async ({ page }) => {
    const buttonClickable = await page.evaluate(() => {
      return (window as any).isButtonClickable('item-button-3');
    });

    expect(buttonClickable).toBe(true);
  });

  test('우상단 2번째 아이콘 반응 확인', async ({ page }) => {
    const buttonClickable = await page.evaluate(() => {
      return (window as any).isButtonClickable('top-icon-2');
    });

    expect(buttonClickable).toBe(true);
  });

  test('우상단 3번째 아이콘 반응 확인', async ({ page }) => {
    const buttonClickable = await page.evaluate(() => {
      return (window as any).isButtonClickable('top-icon-3');
    });

    expect(buttonClickable).toBe(true);
  });

  test('우상단 4번째 아이콘 반응 확인', async ({ page }) => {
    const buttonClickable = await page.evaluate(() => {
      return (window as any).isButtonClickable('top-icon-4');
    });

    expect(buttonClickable).toBe(true);
  });
});
