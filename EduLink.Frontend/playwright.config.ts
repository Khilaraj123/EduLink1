import { defineConfig, devices } from '@playwright/test';

const baseURL = process.env.PLAYWRIGHT_BASE_URL || 'http://localhost:5173';

// Prefer system Chrome locally so no extra browser download is required.
// Set PLAYWRIGHT_CHANNEL="" (or run with CI=true) to use Playwright's bundled Chromium.
const rawChannel = process.env.PLAYWRIGHT_CHANNEL;
const browserChannel =
  rawChannel !== undefined
    ? rawChannel || undefined
    : process.env.CI
      ? undefined
      : 'chrome';

export default defineConfig({
  testDir: './e2e',
  globalSetup: './e2e/global-setup.ts',
  globalTeardown: './e2e/global-teardown.ts',
  fullyParallel: false,
  workers: 1,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 1 : 0,
  timeout: 120_000,
  expect: {
    timeout: 10_000,
  },
  reporter: [
    ['list'],
    ['html', { open: 'never', outputFolder: 'playwright-report' }],
  ],
  use: {
    baseURL,
    channel: browserChannel,
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
    video: 'off',
    actionTimeout: 10_000,
    navigationTimeout: 20_000,
  },
  projects: [
    {
      name: 'desktop',
      testIgnore: /07-responsive\.spec\.ts/,
      use: {
        ...devices['Desktop Chrome'],
        channel: browserChannel,
        viewport: { width: 1280, height: 720 },
      },
    },
    {
      name: 'responsive-desktop',
      testMatch: /07-responsive\.spec\.ts/,
      use: {
        ...devices['Desktop Chrome'],
        channel: browserChannel,
        viewport: { width: 1280, height: 720 },
      },
    },
    {
      name: 'responsive-mobile',
      testMatch: /07-responsive\.spec\.ts/,
      use: {
        ...devices['Desktop Chrome'],
        channel: browserChannel,
        viewport: { width: 390, height: 844 },
        hasTouch: true,
        isMobile: true,
      },
    },
  ],
});
