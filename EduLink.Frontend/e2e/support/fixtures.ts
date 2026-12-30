import { readFileSync } from 'node:fs';
import { test as base, expect } from '@playwright/test';
import { STATE_FILE, type E2EData } from './api';

export const test = base.extend<Record<string, never>, { e2eData: E2EData }>({
  e2eData: [
    // eslint-disable-next-line no-empty-pattern
    async ({}, use) => {
      const data = JSON.parse(readFileSync(STATE_FILE, 'utf-8')) as E2EData;
      await use(data);
    },
    { scope: 'worker' },
  ],
});

export { expect };
export type { E2EData };
