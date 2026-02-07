import { test, expect } from '@playwright/test';

/**
 * Network 모듈 테스트
 * - 연결
 * - 인증
 * - 랭킹
 * - 프로필
 */

test.describe('Network - 연결', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('서버 연결 성공', async ({ page }) => {
    const isConnected = await page.evaluate(() => {
      return (window as any).isNetworkConnected();
    });

    expect(isConnected).toBe(true);
  });

  test('연결 실패 처리', async ({ page }) => {
    // 네트워크 오프라인 시뮬레이션
    await page.evaluate(() => {
      (window as any).simulateNetworkOffline();
    });

    const errorHandled = await page.evaluate(() => {
      return (window as any).wasNetworkErrorHandled();
    });

    expect(errorHandled).toBe(true);
  });

  test('재연결 동작', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).simulateNetworkOffline();
    });

    await page.waitForTimeout(1000);

    await page.evaluate(() => {
      (window as any).simulateNetworkOnline();
    });

    const reconnected = await page.evaluate(() => {
      return (window as any).didReconnect();
    });

    expect(reconnected).toBe(true);
  });
});

test.describe('Network - 인증', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('앱 ID 자동 생성', async ({ page }) => {
    const appId = await page.evaluate(() => {
      return (window as any).getAppId();
    });

    expect(appId).toBeTruthy();
    expect(appId.length).toBeGreaterThan(0);
  });

  test('Google 로그인 성공', async ({ page }) => {
    // 테스트 모드에서 Google 로그인 시뮬레이션
    await page.evaluate(() => {
      (window as any).simulateGoogleSignIn(true);
    });

    const isGoogleSignedIn = await page.evaluate(() => {
      return (window as any).isGoogleSignedIn();
    });

    expect(isGoogleSignedIn).toBe(true);
  });

  test('Google 로그인 실패 처리', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).simulateGoogleSignIn(false);
    });

    const errorHandled = await page.evaluate(() => {
      return (window as any).wasGoogleSignInErrorHandled();
    });

    expect(errorHandled).toBe(true);
  });

  test('로그아웃 동작', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).simulateGoogleSignIn(true);
    });

    await page.evaluate(() => {
      (window as any).googleSignOut();
    });

    const isSignedIn = await page.evaluate(() => {
      return (window as any).isGoogleSignedIn();
    });

    expect(isSignedIn).toBe(false);
  });
});

test.describe('Network - 랭킹', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('랭킹 조회 성공', async ({ page }) => {
    const rankings = await page.evaluate(async () => {
      return await (window as any).getRankings();
    });

    expect(Array.isArray(rankings)).toBe(true);
  });

  test('점수 제출 성공', async ({ page }) => {
    const submitted = await page.evaluate(async () => {
      return await (window as any).submitScore(10000);
    });

    expect(submitted).toBe(true);
  });

  test('일간 랭킹 조회', async ({ page }) => {
    const todaySeed = await page.evaluate(() => {
      return (window as any).getDailySeed();
    });

    const dailyRankings = await page.evaluate(async (seed) => {
      return await (window as any).getDailyRankings(seed);
    }, todaySeed);

    expect(Array.isArray(dailyRankings)).toBe(true);
  });

  test('전체 랭킹 조회', async ({ page }) => {
    const globalRankings = await page.evaluate(async () => {
      return await (window as any).getGlobalRankings();
    });

    expect(Array.isArray(globalRankings)).toBe(true);
  });

  test('실시간 업데이트 확인', async ({ page }) => {
    // 랭킹 구독 시작
    await page.evaluate(() => {
      (window as any).subscribeToRankings();
    });

    // 다른 사용자 점수 시뮬레이션
    await page.evaluate(() => {
      (window as any).simulateOtherUserScore(99999);
    });

    await page.waitForTimeout(1000);

    const wasUpdated = await page.evaluate(() => {
      return (window as any).wasRankingUpdated();
    });

    expect(wasUpdated).toBe(true);
  });
});

test.describe('Network - 프로필', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('닉네임 변경 (로그인 상태)', async ({ page }) => {
    // 로그인
    await page.evaluate(() => {
      (window as any).simulateGoogleSignIn(true);
    });

    // 닉네임 변경
    const success = await page.evaluate(async () => {
      return await (window as any).updateDisplayName('TestUser');
    });

    expect(success).toBe(true);

    // 변경 확인
    const displayName = await page.evaluate(() => {
      return (window as any).getDisplayName();
    });

    expect(displayName).toBe('TestUser');
  });

  test('닉네임 변경 실패 (비로그인 상태)', async ({ page }) => {
    // 로그인하지 않은 상태
    const isSignedIn = await page.evaluate(() => {
      return (window as any).isGoogleSignedIn();
    });

    expect(isSignedIn).toBe(false);

    // 닉네임 변경 시도
    const success = await page.evaluate(async () => {
      return await (window as any).updateDisplayName('TestUser');
    });

    expect(success).toBe(false);
  });

  test('프로필 조회', async ({ page }) => {
    const profile = await page.evaluate(() => {
      return (window as any).getUserProfile();
    });

    expect(profile).toBeDefined();
    expect(profile.appId).toBeTruthy();
  });
});
