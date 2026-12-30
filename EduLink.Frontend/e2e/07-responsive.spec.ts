import { test, expect } from './support/fixtures';
import { injectSession, navigateSpa } from './support/api';

async function expectNoHorizontalOverflow(page: import('@playwright/test').Page, label: string) {
  const { scrollWidth, clientWidth } = await page.evaluate(() => ({
    scrollWidth: document.documentElement.scrollWidth,
    clientWidth: document.documentElement.clientWidth,
  }));
  expect(
    scrollWidth,
    `Horizontal overflow on ${label} (${scrollWidth}px > ${clientWidth}px)`,
  ).toBeLessThanOrEqual(clientWidth + 1);
}

test.describe('Responsive layout checks', () => {
  test('public routes have no horizontal overflow', async ({ page }) => {
    for (const routePath of ['/login', '/register', '/forgot-password']) {
      await page.goto(routePath);
      await expect(page.locator('h1, h2').first()).toBeVisible();
      await expectNoHorizontalOverflow(page, routePath);
    }
  });

  test('student routes have no horizontal overflow and render navigation', async ({
    page,
    e2eData,
  }) => {
    await injectSession(page, e2eData.student);
    const isMobile = (page.viewportSize()?.width ?? 1280) < 768;

    const studentRoutes = [
      '/home',
      '/courses',
      '/classrooms',
      `/classrooms/${e2eData.classroom.id}`,
      '/community',
      ...(e2eData.communityGroup ? [`/community/groups/${e2eData.communityGroup.id}`] : []),
      '/institutions',
      '/profile/me',
    ];
    for (let i = 0; i < studentRoutes.length; i++) {
      const routePath = studentRoutes[i];
      if (i === 0) {
        await page.goto(routePath);
      } else {
        await navigateSpa(page, routePath);
      }
      await expect(page.locator('main')).toBeVisible();

      if (isMobile) {
        await expect(page.locator('header').first()).toBeVisible();
      } else {
        await expect(page.locator('aside').first()).toBeVisible();
      }

      await expectNoHorizontalOverflow(page, routePath);
    }
  });

  test('admin routes have no horizontal overflow', async ({ page, e2eData }) => {
    test.skip(!e2eData.admin, 'Seeded admin account is unavailable');
    await injectSession(page, e2eData.admin!);
    const adminRoutes = ['/admin', '/admin/moderation', '/admin/audit-logs'];
    for (let i = 0; i < adminRoutes.length; i++) {
      const routePath = adminRoutes[i];
      if (i === 0) {
        await page.goto(routePath);
      } else {
        await navigateSpa(page, routePath);
      }
      await expect(page.locator('main')).toBeVisible();
      await expectNoHorizontalOverflow(page, routePath);
    }
  });
});
