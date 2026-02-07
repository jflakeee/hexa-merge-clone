import { test, expect } from '@playwright/test';

/**
 * Core 모듈 테스트
 * - 게임 상태 관리
 * - 시드 기반 난수
 * - 점수 시스템
 */

test.describe('Core - 게임 상태', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    // WebGL 로딩 대기
    await page.waitForTimeout(5000);
  });

  test('게임 시작 시 Playing 상태로 전환', async ({ page }) => {
    // 시작 버튼 클릭
    await page.click('[data-testid="start-button"]');

    // 게임 상태 확인 (Unity에서 노출한 값)
    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Playing');
  });

  test('일시정지 버튼 클릭 시 Paused 상태로 전환', async ({ page }) => {
    await page.click('[data-testid="start-button"]');
    await page.waitForTimeout(1000);

    // 일시정지 버튼 클릭
    await page.click('[data-testid="pause-button"]');

    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Paused');
  });

  test('재개 시 Playing 상태로 복귀', async ({ page }) => {
    await page.click('[data-testid="start-button"]');
    await page.click('[data-testid="pause-button"]');
    await page.click('[data-testid="resume-button"]');

    const gameState = await page.evaluate(() => {
      return (window as any).gameState;
    });

    expect(gameState).toBe('Playing');
  });

  test('게임오버 후 재시작 시 정상 초기화', async ({ page }) => {
    // 게임오버 상태 트리거 (테스트용)
    await page.evaluate(() => {
      (window as any).triggerGameOver();
    });

    // 다시하기 버튼 클릭
    await page.click('[data-testid="restart-button"]');

    // 점수가 0으로 초기화되었는지 확인
    const score = await page.evaluate(() => {
      return (window as any).currentScore;
    });

    expect(score).toBe(0);
  });
});

test.describe('Core - 시드 기반 난수', () => {
  test('동일 시드로 동일한 블록 순서 생성', async ({ page }) => {
    const seed = 12345;

    // 첫 번째 실행
    await page.goto(`/?seed=${seed}`);
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');

    const firstSequence = await page.evaluate(() => {
      return (window as any).getBlockSequence(10);
    });

    // 페이지 새로고침 후 같은 시드로 다시 실행
    await page.goto(`/?seed=${seed}`);
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');

    const secondSequence = await page.evaluate(() => {
      return (window as any).getBlockSequence(10);
    });

    expect(firstSequence).toEqual(secondSequence);
  });

  test('다른 시드로 다른 블록 순서 생성', async ({ page }) => {
    await page.goto('/?seed=11111');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');

    const sequence1 = await page.evaluate(() => {
      return (window as any).getBlockSequence(10);
    });

    await page.goto('/?seed=22222');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');

    const sequence2 = await page.evaluate(() => {
      return (window as any).getBlockSequence(10);
    });

    expect(sequence1).not.toEqual(sequence2);
  });
});

test.describe('Core - 점수 시스템', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('병합 시 점수 증가', async ({ page }) => {
    const initialScore = await page.evaluate(() => {
      return (window as any).currentScore;
    });

    // 블록 병합 트리거 (테스트용)
    await page.evaluate(() => {
      (window as any).triggerMerge(1);
    });

    const newScore = await page.evaluate(() => {
      return (window as any).currentScore;
    });

    expect(newScore).toBeGreaterThan(initialScore);
  });

  test('1개 병합 시 2배 점수', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).resetScore();
    });

    await page.evaluate(() => {
      (window as any).triggerMerge(1);
    });

    const score = await page.evaluate(() => {
      return (window as any).currentScore;
    });

    // 기본 점수 10 * 2배 = 20
    expect(score).toBe(20);
  });

  test('2개 병합 시 4배 점수', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).resetScore();
    });

    await page.evaluate(() => {
      (window as any).triggerMerge(2);
    });

    const score = await page.evaluate(() => {
      return (window as any).currentScore;
    });

    // 기본 점수 10 * 4배 = 40
    expect(score).toBe(40);
  });

  test('3개 병합 시 8배 점수', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).resetScore();
    });

    await page.evaluate(() => {
      (window as any).triggerMerge(3);
    });

    const score = await page.evaluate(() => {
      return (window as any).currentScore;
    });

    // 기본 점수 10 * 8배 = 80
    expect(score).toBe(80);
  });

  test('최고 점수 저장 확인', async ({ page }) => {
    // 높은 점수 기록
    await page.evaluate(() => {
      (window as any).setScore(10000);
    });

    // 게임오버
    await page.evaluate(() => {
      (window as any).triggerGameOver();
    });

    // 최고 점수 확인
    const highScore = await page.evaluate(() => {
      return (window as any).highScore;
    });

    expect(highScore).toBeGreaterThanOrEqual(10000);
  });
});
