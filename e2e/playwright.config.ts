import { defineConfig, devices } from '@playwright/test';

/**
 * Hexa Merge Clone - Playwright E2E 테스트 설정
 *
 * WebGL 빌드를 로컬 서버에서 실행하여 테스트합니다.
 * 테스트 전 Unity WebGL 빌드가 Builds/WebGL 폴더에 있어야 합니다.
 */

export default defineConfig({
  // 테스트 디렉토리
  testDir: './tests',

  // 전체 테스트 타임아웃 (게임 로딩 시간 고려)
  timeout: 60000,

  // 각 테스트 expect 타임아웃
  expect: {
    timeout: 10000,
  },

  // 병렬 실행 설정
  fullyParallel: true,

  // CI에서 재시도 없음, 로컬에서 2회 재시도
  retries: process.env.CI ? 0 : 2,

  // 병렬 워커 수
  workers: process.env.CI ? 1 : undefined,

  // 리포터 설정
  reporter: [
    ['html', { outputFolder: 'playwright-report' }],
    ['list'],
  ],

  // 공통 설정
  use: {
    // WebGL 빌드 URL (로컬 서버)
    baseURL: 'http://localhost:8080',

    // 스크린샷 설정
    screenshot: 'only-on-failure',

    // 비디오 녹화 설정
    video: 'retain-on-failure',

    // 트레이스 설정
    trace: 'on-first-retry',

    // 뷰포트 설정
    viewport: { width: 1280, height: 720 },

    // WebGL 관련 설정
    launchOptions: {
      args: [
        '--enable-webgl',
        '--use-gl=swiftshader',
        '--no-sandbox',
        '--disable-setuid-sandbox',
      ],
    },
  },

  // 프로젝트별 설정 (브라우저)
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
    {
      name: 'firefox',
      use: { ...devices['Desktop Firefox'] },
    },
    {
      name: 'webkit',
      use: { ...devices['Desktop Safari'] },
    },

    // 모바일 뷰포트 테스트
    {
      name: 'mobile-chrome',
      use: { ...devices['Pixel 5'] },
    },
    {
      name: 'mobile-safari',
      use: { ...devices['iPhone 12'] },
    },
  ],

  // 로컬 개발 서버 설정
  webServer: {
    command: 'npx serve ../Builds/WebGL -l 8080',
    url: 'http://localhost:8080',
    reuseExistingServer: !process.env.CI,
    timeout: 120000,
  },
});
