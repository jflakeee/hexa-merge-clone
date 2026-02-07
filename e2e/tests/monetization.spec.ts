import { test, expect } from '@playwright/test';

/**
 * Monetization 모듈 테스트
 * - 광고
 * - 인앱 결제
 * - 광고 제거 상태
 */

test.describe('Monetization - 광고', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('보상형 광고 로드', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).loadRewardedAd();
    });

    await page.waitForTimeout(2000);

    const isLoaded = await page.evaluate(() => {
      return (window as any).isRewardedAdReady();
    });

    expect(isLoaded).toBe(true);
  });

  test('보상형 광고 재생', async ({ page }) => {
    // 광고 로드
    await page.evaluate(() => {
      (window as any).loadRewardedAd();
    });
    await page.waitForTimeout(2000);

    // 광고 재생 (테스트 모드)
    const result = await page.evaluate(async () => {
      return await (window as any).showRewardedAd('ExtraLife');
    });

    expect(result.shown).toBe(true);
  });

  test('보상 지급 확인', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).loadRewardedAd();
    });
    await page.waitForTimeout(2000);

    // 광고 시청 완료 시뮬레이션
    await page.evaluate(async () => {
      await (window as any).simulateRewardedAdComplete('ExtraLife');
    });

    const rewardReceived = await page.evaluate(() => {
      return (window as any).wasRewardReceived('ExtraLife');
    });

    expect(rewardReceived).toBe(true);
  });

  test('광고 로드 실패 처리', async ({ page }) => {
    // 광고 로드 실패 시뮬레이션
    await page.evaluate(() => {
      (window as any).simulateAdLoadFailure();
    });

    const errorHandled = await page.evaluate(() => {
      return (window as any).wasAdErrorHandled();
    });

    expect(errorHandled).toBe(true);
  });
});

test.describe('Monetization - 인앱 결제', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('상품 목록 조회', async ({ page }) => {
    const products = await page.evaluate(() => {
      return (window as any).getIAPProducts();
    });

    expect(Array.isArray(products)).toBe(true);
    expect(products.length).toBeGreaterThan(0);
  });

  test('광고 제거 구매 처리', async ({ page }) => {
    // 구매 시뮬레이션
    const result = await page.evaluate(async () => {
      return await (window as any).simulatePurchase('remove_ads');
    });

    expect(result.success).toBe(true);

    // 광고 제거 상태 확인
    const isAdFree = await page.evaluate(() => {
      return (window as any).isAdFree();
    });

    expect(isAdFree).toBe(true);
  });

  test('아이템 팩 구매 처리', async ({ page }) => {
    const result = await page.evaluate(async () => {
      return await (window as any).simulatePurchase('starter_pack');
    });

    expect(result.success).toBe(true);
  });

  test('구매 복원 동작', async ({ page }) => {
    // 이전에 광고 제거 구매했다고 가정
    await page.evaluate(() => {
      (window as any).setPreviousPurchase('remove_ads');
    });

    // 복원 실행
    const result = await page.evaluate(async () => {
      return await (window as any).restorePurchases();
    });

    expect(result.success).toBe(true);

    // 복원 확인
    const isAdFree = await page.evaluate(() => {
      return (window as any).isAdFree();
    });

    expect(isAdFree).toBe(true);
  });

  test('구매 실패 처리', async ({ page }) => {
    const result = await page.evaluate(async () => {
      return await (window as any).simulatePurchaseFailure('remove_ads');
    });

    expect(result.success).toBe(false);

    const errorHandled = await page.evaluate(() => {
      return (window as any).wasPurchaseErrorHandled();
    });

    expect(errorHandled).toBe(true);
  });
});

test.describe('Monetization - 광고 제거 상태', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('구매 후 광고 버튼 숨김', async ({ page }) => {
    await page.click('[data-testid="start-button"]');

    // 광고 버튼 표시 확인 (구매 전)
    const adButtonVisibleBefore = await page.evaluate(() => {
      return (window as any).isAdButtonVisible();
    });

    expect(adButtonVisibleBefore).toBe(true);

    // 광고 제거 구매
    await page.evaluate(async () => {
      await (window as any).simulatePurchase('remove_ads');
    });

    // 광고 버튼 숨김 확인 (구매 후)
    const adButtonVisibleAfter = await page.evaluate(() => {
      return (window as any).isAdButtonVisible();
    });

    expect(adButtonVisibleAfter).toBe(false);
  });

  test('광고 제거 상태 저장', async ({ page }) => {
    // 광고 제거 구매
    await page.evaluate(async () => {
      await (window as any).simulatePurchase('remove_ads');
    });

    // 페이지 새로고침
    await page.reload();
    await page.waitForTimeout(5000);

    // 상태 유지 확인
    const isAdFree = await page.evaluate(() => {
      return (window as any).isAdFree();
    });

    expect(isAdFree).toBe(true);
  });
});

test.describe('Monetization - 보상 종류', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('추가 생명 보상', async ({ page }) => {
    // 게임오버 상태
    await page.evaluate(() => {
      (window as any).triggerGameOver();
    });

    // 광고 시청 및 보상 수령
    await page.evaluate(async () => {
      await (window as any).simulateRewardedAdComplete('ExtraLife');
    });

    // 게임 계속 가능 확인
    const canContinue = await page.evaluate(() => {
      return (window as any).canContinueAfterGameOver();
    });

    expect(canContinue).toBe(true);
  });

  test('점수 부스터 보상', async ({ page }) => {
    await page.evaluate(async () => {
      await (window as any).simulateRewardedAdComplete('ScoreBooster');
    });

    const hasBooster = await page.evaluate(() => {
      return (window as any).hasScoreBooster();
    });

    expect(hasBooster).toBe(true);
  });
});
