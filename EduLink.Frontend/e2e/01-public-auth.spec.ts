import { test, expect } from './support/fixtures';
import { attachErrorMonitor, uniqueId } from './support/api';

test.describe('Public routes, authentication, and unauthenticated guards', () => {
  test('renders /login and rejects invalid credentials', async ({ page }) => {
    const monitor = attachErrorMonitor(page);

    await page.goto('/login');
    await expect(page.getByRole('heading', { name: 'Sign in' })).toBeVisible();

    await page.locator('#login-email').fill('nonexistent@edulink-e2e.test');
    await page.locator('#login-password').fill('WrongPass@123!');
    await page.getByRole('button', { name: 'Sign in', exact: true }).click();

    await expect(page.getByRole('alert')).toBeVisible();
    await expect(page).toHaveURL(/\/login$/);
    expect(monitor.pageErrors).toEqual([]);
    expect(monitor.serverErrors).toEqual([]);
  });

  test('renders /register, toggles role, and registers a new student account', async ({
    page,
  }) => {
    const monitor = attachErrorMonitor(page);
    const email = `${uniqueId('ui-reg')}@edulink-e2e.test`;

    await page.goto('/register');
    await expect(page.getByRole('heading', { name: 'Create account' })).toBeVisible();

    // Toggle Instructor -> Student to exercise role selector
    await page.getByRole('button', { name: 'Instructor' }).click();
    await page.getByRole('button', { name: 'Student' }).click();

    await page.locator('#register-name').fill('E2E UI Student');
    await page.locator('#register-email').fill(email);
    await page.locator('#register-password').fill('E2ePass@12345!');
    await page.locator('#register-confirmPassword').fill('E2ePass@12345!');
    await page.getByRole('button', { name: 'Create account' }).click();

    await expect(page).toHaveURL(/\/verify-email/);
    await expect(page.getByRole('heading', { name: 'Verify Your Email' })).toBeVisible();
    expect(monitor.pageErrors).toEqual([]);
    expect(monitor.serverErrors).toEqual([]);
  });

  test('renders /forgot-password and submits email request', async ({ page }) => {
    const monitor = attachErrorMonitor(page);

    await page.goto('/forgot-password');
    await expect(page.getByRole('heading', { name: 'Forgot Password' })).toBeVisible();

    await page.locator('#email').fill('unknown-user@edulink-e2e.test');
    await page.getByRole('button', { name: 'Send Reset Link' }).click();

    await expect(page.getByText('Check your email')).toBeVisible();
    expect(monitor.pageErrors).toEqual([]);
    expect(monitor.serverErrors).toEqual([]);
  });

  test('renders /reset-password without params and warns cleanly', async ({ page }) => {
    const monitor = attachErrorMonitor(page);

    await page.goto('/reset-password');
    await expect(page.getByRole('heading', { name: 'Reset Password' })).toBeVisible();
    await expect(
      page.getByText('Warning: Reset parameters (token/email) are missing from the URL.'),
    ).toBeVisible();
    expect(monitor.pageErrors).toEqual([]);
    expect(monitor.serverErrors).toEqual([]);
  });

  test('renders /verify-email idle state and handles invalid token', async ({ page }) => {
    const monitor = attachErrorMonitor(page);

    await page.goto('/verify-email');
    await expect(page.getByRole('heading', { name: 'Verify Your Email' })).toBeVisible();

    await page.goto('/verify-email?email=bad@edulink-e2e.test&token=invalid-token');
    await expect(
      page.getByRole('heading', { name: 'Verification Failed' }),
    ).toBeVisible();
    expect(monitor.pageErrors).toEqual([]);
    expect(monitor.serverErrors).toEqual([]);
  });

  test('redirects wildcard unknown route (*) to /login', async ({ page }) => {
    await page.goto('/this-route-definitely-does-not-exist-e2e');
    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByRole('heading', { name: 'Sign in' })).toBeVisible();
  });

  test('redirects unauthenticated visitors from protected routes to /login', async ({
    page,
  }) => {
    const protectedPaths = [
      '/',
      '/home',
      '/courses',
      '/courses/create',
      '/classrooms',
      '/classrooms/join',
      '/community',
      '/notifications',
      '/notifications/send',
      '/certificates',
      '/institutions',
      '/profile/me',
      '/profile/edit',
      '/admin',
      '/admin/moderation',
      '/admin/audit-logs',
    ];

    for (const routePath of protectedPaths) {
      await page.goto(routePath);
      await expect(page, `Expected ${routePath} to redirect to /login`).toHaveURL(
        /\/login$/,
      );
    }
  });

  test('completes full login -> reload persistence -> logout cycle', async ({
    page,
    e2eData,
  }) => {
    const monitor = attachErrorMonitor(page);

    await page.goto('/login');
    await page.locator('#login-email').fill(e2eData.student.email);
    await page.locator('#login-password').fill(e2eData.student.password);
    await page.getByRole('button', { name: 'Sign in', exact: true }).click();

    await expect(page).toHaveURL(/\/home$/);
    await expect(
      page.getByRole('heading', { name: /Good (morning|afternoon|evening)/i }),
    ).toBeVisible();

    // Verify session persists across full reload
    await page.reload();
    await expect(page).toHaveURL(/\/home$/);
    await expect(
      page.getByRole('heading', { name: /Good (morning|afternoon|evening)/i }),
    ).toBeVisible();

    // Logout clears localStorage asynchronously (Layout.tsx does not await logout())
    await page.locator('aside').first().getByRole('button', { name: 'Logout' }).click();
    await expect(page).toHaveURL(/\/login$/);

    await expect
      .poll(() => page.evaluate(() => window.localStorage.getItem('token')))
      .toBeNull();
    expect(monitor.pageErrors).toEqual([]);
    expect(monitor.serverErrors).toEqual([]);
  });
});
