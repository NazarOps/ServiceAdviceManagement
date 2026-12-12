import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './tests/browser',
  outputDir: '../backend/obj/playwright-results',
  workers: 1,
  timeout: 90000,
  reporter: 'line',
  use: {
    baseURL: 'http://127.0.0.1:5178',
    viewport: { width: 1440, height: 1000 },
    trace: 'retain-on-failure',
  },
  webServer: [
    {
      command:
        'dotnet run --project ../backend/tools/SmokeHost --no-restore --no-launch-profile',
      url: 'http://127.0.0.1:5208/api/health',
      stdout: 'pipe',
      timeout: 120000,
      reuseExistingServer: false,
    },
    {
      command: 'npm run dev -- --port 5178',
      url: 'http://127.0.0.1:5178',
      env: { SAM_API_URL: 'http://127.0.0.1:5208' },
      timeout: 60000,
      reuseExistingServer: false,
    },
  ],
});
