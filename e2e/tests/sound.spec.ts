import { test, expect } from '@playwright/test';

/**
 * Sound 모듈 테스트
 * - 블록 사운드
 * - 콤보 피치
 * - 사운드 타이밍
 * - 설정
 */

test.describe('Sound - 블록 사운드', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  const blockTypes = ['Metal', 'Gem', 'Glass', 'Gravel', 'Wood', 'Earth', 'Water', 'Fire'];

  for (const blockType of blockTypes) {
    test(`${blockType} 드롭 사운드 재생`, async ({ page }) => {
      const soundPlayed = await page.evaluate((type) => {
        (window as any).playDropSound(type);
        return (window as any).wasLastSoundPlayed('drop', type);
      }, blockType);

      expect(soundPlayed).toBe(true);
    });

    test(`${blockType} 병합 사운드 재생`, async ({ page }) => {
      const soundPlayed = await page.evaluate((type) => {
        (window as any).playMergeSound(type, 0);
        return (window as any).wasLastSoundPlayed('merge', type);
      }, blockType);

      expect(soundPlayed).toBe(true);
    });
  }
});

test.describe('Sound - 콤보 피치', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('기본 피치 1.0 확인', async ({ page }) => {
    const pitch = await page.evaluate(() => {
      return (window as any).getSoundPitch(0);
    });

    expect(pitch).toBe(1.0);
  });

  test('콤보 1: 피치 1.1 확인', async ({ page }) => {
    const pitch = await page.evaluate(() => {
      return (window as any).getSoundPitch(1);
    });

    expect(pitch).toBeCloseTo(1.1, 2);
  });

  test('콤보 2: 피치 1.2 확인', async ({ page }) => {
    const pitch = await page.evaluate(() => {
      return (window as any).getSoundPitch(2);
    });

    expect(pitch).toBeCloseTo(1.2, 2);
  });

  test('콤보 5: 피치 1.5 확인', async ({ page }) => {
    const pitch = await page.evaluate(() => {
      return (window as any).getSoundPitch(5);
    });

    expect(pitch).toBeCloseTo(1.5, 2);
  });

  test('콤보 10+: 피치 2.0 (최대) 확인', async ({ page }) => {
    const pitch10 = await page.evaluate(() => {
      return (window as any).getSoundPitch(10);
    });

    const pitch15 = await page.evaluate(() => {
      return (window as any).getSoundPitch(15);
    });

    expect(pitch10).toBe(2.0);
    expect(pitch15).toBe(2.0); // 최대값 유지
  });

  test('콤보 리셋 시 피치 1.0 복귀', async ({ page }) => {
    // 콤보 증가
    await page.evaluate(() => {
      (window as any).setCombo(5);
    });

    // 콤보 리셋
    await page.evaluate(() => {
      (window as any).resetCombo();
    });

    const pitch = await page.evaluate(() => {
      return (window as any).getSoundPitch((window as any).getCurrentCombo());
    });

    expect(pitch).toBe(1.0);
  });
});

test.describe('Sound - 타이밍', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
    await page.click('[data-testid="start-button"]');
  });

  test('사운드 애니메이션 동시 시작 확인', async ({ page }) => {
    const result = await page.evaluate(() => {
      const startTime = performance.now();

      // 애니메이션과 사운드 동시 시작
      (window as any).dropBlockWithSound(2, 0);

      const animationStart = (window as any).getLastAnimationStartTime();
      const soundStart = (window as any).getLastSoundStartTime();

      return {
        animationStart,
        soundStart,
        difference: Math.abs(animationStart - soundStart)
      };
    });

    // 10ms 이내 차이
    expect(result.difference).toBeLessThan(10);
  });

  test('지연 없음 확인', async ({ page }) => {
    const delay = await page.evaluate(() => {
      const requestTime = performance.now();
      (window as any).playDropSound('Metal');
      const playTime = (window as any).getLastSoundStartTime();
      return playTime - requestTime;
    });

    // 최소한의 지연 (50ms 이내)
    expect(delay).toBeLessThan(50);
  });
});

test.describe('Sound - 설정', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('사운드 ON/OFF 동작', async ({ page }) => {
    // 사운드 끄기
    await page.evaluate(() => {
      (window as any).setSoundEnabled(false);
    });

    const soundEnabled = await page.evaluate(() => {
      return (window as any).isSoundEnabled();
    });

    expect(soundEnabled).toBe(false);

    // 사운드 켜기
    await page.evaluate(() => {
      (window as any).setSoundEnabled(true);
    });

    const soundEnabledAgain = await page.evaluate(() => {
      return (window as any).isSoundEnabled();
    });

    expect(soundEnabledAgain).toBe(true);
  });

  test('볼륨 조절 동작', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).setMasterVolume(0.5);
    });

    const volume = await page.evaluate(() => {
      return (window as any).getMasterVolume();
    });

    expect(volume).toBe(0.5);
  });

  test('사운드 OFF 시 재생 안됨', async ({ page }) => {
    await page.evaluate(() => {
      (window as any).setSoundEnabled(false);
      (window as any).playDropSound('Metal');
    });

    const wasPlayed = await page.evaluate(() => {
      return (window as any).wasLastSoundActuallyPlayed();
    });

    expect(wasPlayed).toBe(false);
  });
});

test.describe('Sound - UI 사운드', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await page.waitForTimeout(5000);
  });

  test('버튼 클릭 사운드', async ({ page }) => {
    await page.click('[data-testid="start-button"]');

    const soundPlayed = await page.evaluate(() => {
      return (window as any).wasLastSoundPlayed('ui', 'ButtonClick');
    });

    expect(soundPlayed).toBe(true);
  });

  test('레벨업 사운드', async ({ page }) => {
    await page.click('[data-testid="start-button"]');

    await page.evaluate(() => {
      (window as any).triggerLevelUp();
    });

    const soundPlayed = await page.evaluate(() => {
      return (window as any).wasLastSoundPlayed('ui', 'LevelUp');
    });

    expect(soundPlayed).toBe(true);
  });

  test('게임오버 사운드', async ({ page }) => {
    await page.click('[data-testid="start-button"]');

    await page.evaluate(() => {
      (window as any).triggerGameOver();
    });

    const soundPlayed = await page.evaluate(() => {
      return (window as any).wasLastSoundPlayed('ui', 'GameOver');
    });

    expect(soundPlayed).toBe(true);
  });
});
