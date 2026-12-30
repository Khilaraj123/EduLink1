import { test, expect } from './support/fixtures';
import { injectSession, navigateSpa } from './support/api';

test.describe('Role-based route guards (Layout.tsx)', () => {
  test('student is redirected to /home from admin, instructor, and alert-send routes', async ({
    page,
    e2eData,
  }) => {
    await injectSession(page, e2eData.student);
    await page.goto('/home');
    await expect(page).toHaveURL(/\/home$/);
    await expect(
      page.getByRole('heading', { name: /Good (morning|afternoon|evening)/i }),
    ).toBeVisible();

    const forbiddenForStudent = [
      '/admin',
      '/admin/moderation',
      '/admin/audit-logs',
      '/courses/create',
      `/courses/${e2eData.freeCourse.id}/edit`,
      `/classrooms/${e2eData.classroom.id}/assignments/create`,
      ...(e2eData.assignment ? [`/assignments/${e2eData.assignment.id}/edit`] : []),
      '/notifications/send',
    ];

    for (const routePath of forbiddenForStudent) {
      await navigateSpa(page, routePath);
      await expect(page, `Student should be blocked from ${routePath}`).toHaveURL(
        /\/home$/,
      );
    }
  });

  test('instructor is redirected to /home from admin and student-only routes', async ({
    page,
    e2eData,
  }) => {
    await injectSession(page, e2eData.instructor);
    await page.goto('/home');
    await expect(page).toHaveURL(/\/home$/);
    await expect(
      page.getByRole('heading', { name: /Good (morning|afternoon|evening)/i }),
    ).toBeVisible();

    const forbiddenForInstructor = [
      '/admin',
      '/admin/moderation',
      '/admin/audit-logs',
      '/classrooms/join',
      '/certificates',
      `/checkout/${e2eData.paidCourse.id}`,
    ];

    for (const routePath of forbiddenForInstructor) {
      await navigateSpa(page, routePath);
      await expect(page, `Instructor should be blocked from ${routePath}`).toHaveURL(
        /\/home$/,
      );
    }
  });

  test('admin is redirected to /admin from instructor-only and student-only routes', async ({
    page,
    e2eData,
  }) => {
    test.skip(!e2eData.admin, 'Seeded admin account is unavailable');
    await injectSession(page, e2eData.admin!);
    await page.goto('/admin');
    await expect(page).toHaveURL(/\/admin$/);
    await expect(page.getByRole('heading', { name: 'Admin Overview' })).toBeVisible();

    const forbiddenForAdmin = [
      '/courses/create',
      `/courses/${e2eData.freeCourse.id}/edit`,
      `/classrooms/${e2eData.classroom.id}/assignments/create`,
      ...(e2eData.assignment ? [`/assignments/${e2eData.assignment.id}/edit`] : []),
      '/classrooms/join',
      '/certificates',
      `/checkout/${e2eData.paidCourse.id}`,
    ];

    for (const routePath of forbiddenForAdmin) {
      await navigateSpa(page, routePath);
      await expect(page, `Admin should be blocked from ${routePath}`).toHaveURL(
        /\/admin$/,
      );
    }
  });
});
