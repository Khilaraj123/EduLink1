import { test, expect } from './support/fixtures';
import {
  deleteClassroom,
  deleteCourse,
  deleteQuestion,
  injectSession,
  navigateSpa,
  registerUser,
  uniqueId,
} from './support/api';

test.describe('Core interactive user journeys', () => {
  test('instructor creates course via UI and sees it in catalog and detail page', async ({
    page,
    e2eData,
  }) => {
    const courseTitle = `E2E UI Course ${uniqueId('ui-c')}`;
    let createdCourseId: string | null = null;

    try {
      await injectSession(page, e2eData.instructor);
      await page.goto('/courses/create');

      await page.getByPlaceholder(/Complete React & TypeScript Guide/i).fill(courseTitle);
      await page
        .getByPlaceholder(/Write a brief overview describing what students will learn/i)
        .fill('End-to-end Playwright test verifying course creation, catalog listing, and details.');
      await page.getByRole('button', { name: 'Create Course', exact: true }).click();

      await expect(page).toHaveURL(/\/courses\/([^/]+)\/edit$/);
      const match = page.url().match(/\/courses\/([^/]+)\/edit$/);
      createdCourseId = match?.[1] ?? null;

      await navigateSpa(page, '/courses');
      await page.getByLabel('Search courses').fill(courseTitle);
      await expect(page.getByText(courseTitle).first()).toBeVisible();

      await navigateSpa(page, `/courses/${createdCourseId}`);
      await expect(page.getByRole('heading', { name: courseTitle })).toBeVisible();
    } finally {
      if (createdCourseId) {
        await deleteCourse(e2eData.instructor.accessToken, createdCourseId);
      }
    }
  });

  test('instructor creates classroom via UI and views details', async ({
    page,
    e2eData,
  }) => {
    const classroomName = `E2E UI Class ${uniqueId('ui-cls')}`;
    let createdClassroomId: string | null = null;

    try {
      await injectSession(page, e2eData.instructor);
      await page.goto('/classrooms');
      await page.getByRole('button', { name: 'Create Classroom' }).first().click();

      await page.locator('#classname').fill(classroomName);
      await page.locator('#classdesc').fill('Created during Playwright end-to-end test.');
      await page.getByRole('dialog').getByRole('button', { name: 'Create', exact: true }).click();

      await expect(page.getByText(classroomName).first()).toBeVisible();

      // Open the newly created classroom via its card's "View Class" link
      const classroomCard = page
        .locator('div.rounded-xl')
        .filter({ has: page.getByRole('heading', { name: classroomName }) })
        .first();
      await classroomCard.getByRole('link', { name: 'View Class' }).click();
      await expect(page).toHaveURL(/\/classrooms\/([^/]+)$/);
      createdClassroomId = page.url().split('/').pop() || null;
      await expect(page.getByRole('heading', { name: classroomName })).toBeVisible();
      await expect(page.getByText('Dr. Jane Smith')).toHaveCount(0);

      // Post a real announcement and verify it persists after reload
      const announcementTitle = `Welcome ${uniqueId('ann')}`;
      await page.getByPlaceholder('Announcement Title').fill(announcementTitle);
      await page
        .getByPlaceholder('Write announcement content...')
        .fill('Real persisted announcement stored in PostgreSQL.');
      await page.getByRole('button', { name: 'Post', exact: true }).click();

      await expect(page.getByRole('heading', { name: announcementTitle })).toBeVisible();
      await expect(page.getByText(e2eData.instructor.name).first()).toBeVisible();

      await page.reload();
      await expect(page.getByRole('heading', { name: announcementTitle })).toBeVisible();
      await expect(page.getByText('Dr. Jane Smith')).toHaveCount(0);

      // Schedule tab shows real empty state (no hardcoded mock events)
      await page.getByRole('button', { name: 'Schedule', exact: true }).click();
      await expect(page.getByText('No upcoming events')).toBeVisible();
      await expect(page.getByText('Submit Assignment 1: Introduction to React')).toHaveCount(0);
    } finally {
      if (createdClassroomId) {
        await deleteClassroom(e2eData.instructor.accessToken, createdClassroomId);
      }
    }
  });

  test('only creator and joined members can see a classroom (invite-code join flow)', async ({
    page,
    e2eData,
  }) => {
    const outsider = await registerUser('Student', 'outsider');

    // Outsider who neither created nor joined must not see the classroom
    await injectSession(page, outsider);
    await page.goto('/classrooms');
    await expect(page.getByRole('heading', { name: 'Classrooms', exact: true })).toBeVisible();
    await expect(page.getByText(e2eData.classroom.name)).toHaveCount(0);

    // Direct navigation by outsider must be blocked (403 -> error state)
    await navigateSpa(page, `/classrooms/${e2eData.classroom.id}`);
    await expect(page.getByRole('heading', { name: 'Classroom not found' })).toBeVisible();

    // Joining via invite code grants access
    await navigateSpa(page, '/classrooms/join');
    await page.locator('#inviteCode').fill(e2eData.classroom.inviteCode);
    await page.getByRole('button', { name: 'Join Class' }).click();

    await expect(page).toHaveURL(new RegExp(`/classrooms/${e2eData.classroom.id}$`));
    await expect(
      page.getByRole('heading', { name: e2eData.classroom.name }),
    ).toBeVisible();

    // Now the classroom appears in their /classrooms dashboard
    await navigateSpa(page, '/classrooms');
    await expect(page.getByText(e2eData.classroom.name)).toBeVisible();
  });

  test('student posts a question and submits a persistent answer', async ({
    page,
    e2eData,
  }) => {
    const questionTitle = `E2E Q&A ${uniqueId('ui-q')}`;
    const answerText = `Verified Playwright answer ${uniqueId('ans')}`;
    let createdQuestionId: string | null = null;

    try {
      await injectSession(page, e2eData.student);
      await page.goto('/community');
      await page.getByRole('button', { name: 'Ask Question' }).first().click();

      await page.locator('#qtitle').fill(questionTitle);
      await page
        .locator('#qbody')
        .fill('Testing community question posting and answer persistence with Playwright.');
      await page.locator('#qtags').fill('playwright, e2e');
      await page.getByRole('button', { name: 'Post Question' }).click();

      await expect(page.getByText(questionTitle).first()).toBeVisible();
      await page.getByText(questionTitle).first().click();

      await expect(page).toHaveURL(/\/community\/questions\/([^/]+)$/);
      createdQuestionId = page.url().split('/').pop() || null;
      await expect(page.getByRole('heading', { name: questionTitle })).toBeVisible();

      await page
        .getByPlaceholder(/Support your answer with code examples/i)
        .fill(answerText);
      await page.getByRole('button', { name: 'Post Answer' }).click();

      await expect(page.getByText(answerText)).toBeVisible();
      await page.reload();
      await expect(page.getByText(answerText)).toBeVisible();
    } finally {
      if (createdQuestionId) {
        await deleteQuestion(e2eData.student.accessToken, createdQuestionId);
      }
    }
  });
});
