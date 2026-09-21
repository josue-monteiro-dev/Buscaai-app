import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  fullyParallel: false,
  workers: 1,
  use: {
    baseURL: 'http://127.0.0.1:8091',
    channel: process.env.PLAYWRIGHT_CHANNEL ?? (process.platform === 'win32' ? 'msedge' : undefined),
    viewport: { width: 390, height: 844 },
    screenshot: 'only-on-failure',
  },
  webServer: { command: 'node scripts/serve-web.cjs', url: 'http://127.0.0.1:8091', reuseExistingServer: false },
});
