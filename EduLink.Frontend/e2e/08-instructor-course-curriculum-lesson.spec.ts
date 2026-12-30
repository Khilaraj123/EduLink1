import { test, expect } from './support/fixtures';
import { deleteCourse, uniqueId } from './support/api';

test.describe('Instructor course, curriculum, and lesson creation', () => {
  test('logs in as instructor, creates a course, adds a curriculum section, and adds a lesson', async ({
    page,
    e2eData,
  }) => {
    const courseTitle = `E2E Fullstack Course ${uniqueId('full')}`;
    const sectionTitle = 'Section 1: Getting Started';
    const lessonTitle = 'Welcome and Course Overview';
    let createdCourseId: string | null = null;
    let lessonResponseStatus: number | null = null;
    let lessonResponseBody = '';

    page.on('response', async (res) => {
      if (
        res.request().method() === 'POST' &&
        /\/api\/Curriculum\/sections\/[^/]+\/lessons$/i.test(res.url())
      ) {
        lessonResponseStatus = res.status();
        lessonResponseBody = await res.text().catch(() => '');
      }
    });

    try {
      await test.step('Login as instructor via /login UI', async () => {
        await page.goto('/login');
        await page.locator('#login-email').fill(e2eData.instructor.email);
        await page.locator('#login-password').fill(e2eData.instructor.password);
        await page.getByRole('button', { name: 'Sign in', exact: true }).click();
        await expect(page).toHaveURL(/\/home$/);
      });

      await test.step('Create a new course via /courses/create', async () => {
        await page.goto('/courses/create');
        await expect(page.getByRole('heading', { name: 'Create New Course' })).toBeVisible();

        await page.getByPlaceholder(/Complete React & TypeScript Guide/i).fill(courseTitle);
        await page
          .getByPlaceholder(/Write a brief overview describing what students will learn/i)
          .fill(
            'A complete end-to-end course created via Playwright covering course metadata, curriculum sections, and lessons.',
          );
        await page.getByRole('button', { name: 'Create Course', exact: true }).click();

        await expect(page).toHaveURL(/\/courses\/([^/]+)\/edit$/);
        const match = page.url().match(/\/courses\/([^/]+)\/edit$/);
        createdCourseId = match?.[1] ?? null;
        expect(createdCourseId).toBeTruthy();
        await expect(page.getByRole('heading', { name: courseTitle })).toBeVisible();
      });

      await test.step('Add a curriculum section on the Build Curriculum tab', async () => {
        await page.getByRole('button', { name: 'Build Curriculum' }).click();
        await expect(page.getByRole('heading', { name: 'Course Curriculum' })).toBeVisible();

        await page.getByRole('button', { name: 'Add Section' }).click();
        await page.getByPlaceholder('New Section Title').fill(sectionTitle);
        await page.getByRole('button', { name: 'Create', exact: true }).click();

        await expect(page.getByRole('heading', { name: sectionTitle })).toBeVisible();
      });

      await test.step('Add a lesson inside the new section', async () => {
        await page.getByRole('button', { name: 'Lesson', exact: true }).click();
        await expect(page.getByRole('heading', { name: 'Add New Lesson' })).toBeVisible();

        await page.getByPlaceholder('e.g. Introduction to React').fill(lessonTitle);
        await page.locator('select').first().selectOption('Article');
        await page
          .getByPlaceholder(/Write your lesson text here/i)
          .fill('Welcome to the course! In this lesson we cover the course goals and setup.');
        await page.getByRole('button', { name: 'Create Lesson', exact: true }).click();

        await expect
          .poll(() => lessonResponseStatus, { timeout: 10_000 })
          .not.toBeNull();

        expect(
          lessonResponseStatus,
          `POST lesson failed with HTTP ${lessonResponseStatus}: ${lessonResponseBody}`,
        ).toBeGreaterThanOrEqual(200);
        expect(
          lessonResponseStatus,
          `POST lesson failed with HTTP ${lessonResponseStatus}: ${lessonResponseBody}`,
        ).toBeLessThan(300);

        await expect(page.getByText(lessonTitle)).toBeVisible();
      });

      await test.step('Reload and verify course, section, and lesson persist', async () => {
        await page.reload();
        await page.getByRole('button', { name: 'Build Curriculum' }).click();
        await expect(page.getByRole('heading', { name: sectionTitle })).toBeVisible();
        await expect(page.getByText(lessonTitle)).toBeVisible();
      });
    } finally {
      if (createdCourseId) {
        await deleteCourse(e2eData.instructor.accessToken, createdCourseId);
      }
    }
  });
});
