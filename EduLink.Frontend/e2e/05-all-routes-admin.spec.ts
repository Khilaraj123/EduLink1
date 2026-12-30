import { test, expect } from './support/fixtures';
import { attachErrorMonitor, injectSession, navigateSpa } from './support/api';

test.describe('All admin-accessible routes', () => {
  test('visits every admin-reachable route without crashes or 5xx errors', async ({
    page,
    e2eData,
  }) => {
    test.skip(!e2eData.admin, 'Seeded admin account is unavailable');
    const monitor = attachErrorMonitor(page);
    await injectSession(page, e2eData.admin!);

    const routeChecks: Array<{
      path: string;
      name: string;
      assertVisible: () => Promise<void>;
    }> = [
      {
        path: '/admin',
        name: 'Admin Dashboard (/admin)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Admin Overview' })).toBeVisible();
        },
      },
      {
        path: '/admin/moderation',
        name: 'Content Moderation (/admin/moderation)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Content Moderation' })).toBeVisible();
        },
      },
      {
        path: '/admin/audit-logs',
        name: 'Platform Audit Logs (/admin/audit-logs)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Platform Audit Logs' })).toBeVisible();
        },
      },
      {
        path: '/',
        name: 'Root (/)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: /Good (morning|afternoon|evening)/i }),
          ).toBeVisible();
        },
      },
      {
        path: '/home',
        name: 'Home (/home)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: /Good (morning|afternoon|evening)/i }),
          ).toBeVisible();
        },
      },
      {
        path: '/courses',
        name: 'Course Catalog (/courses)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Courses', exact: true })).toBeVisible();
        },
      },
      {
        path: '/courses?tab=explore',
        name: 'Course Catalog — Explore (/courses?tab=explore)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Courses', exact: true })).toBeVisible();
        },
      },
      {
        path: `/courses/${e2eData.freeCourse.id}`,
        name: 'Course Detail (/courses/:id)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: e2eData.freeCourse.title })).toBeVisible();
        },
      },
      {
        path: `/courses/${e2eData.freeCourse.id}/learn`,
        name: 'Course Player (/courses/:id/learn)',
        assertVisible: async () => {
          await expect(page.getByText('Classroom Learn Panel')).toBeVisible();
        },
      },
      {
        path: `/payment/success/${e2eData.paidCourse.id}`,
        name: 'Payment Success fallback (/payment/success/:courseId)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: 'Verification Failed' }),
          ).toBeVisible();
        },
      },
      {
        path: '/classrooms',
        name: 'Classrooms Dashboard (/classrooms)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Classrooms', exact: true })).toBeVisible();
        },
      },
      {
        path: `/classrooms/${e2eData.classroom.id}`,
        name: 'Classroom Details (/classrooms/:id)',
        assertVisible: async () => {
          await expect(page.locator('main').first()).toBeVisible();
          await expect(page.locator('main').first()).not.toBeEmpty();
        },
      },
      {
        path: `/classrooms/${e2eData.classroom.id}/live`,
        name: 'Live Sessions (/classrooms/:classroomId/live)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: 'Live Classes & Notes' }),
          ).toBeVisible();
        },
      },
      ...(e2eData.liveSession
        ? [
            {
              path: `/live/${e2eData.liveSession.id}`,
              name: 'Live Room (/live/:sessionId)',
              assertVisible: async () => {
                await expect(page.locator('main').first()).toBeVisible();
                await expect(page.locator('main').first()).not.toBeEmpty();
              },
            },
          ]
        : []),
      ...(e2eData.assignment
        ? [
            {
              path: `/assignments/${e2eData.assignment.id}`,
              name: 'Assignment Details (/assignments/:id)',
              assertVisible: async () => {
                await expect(
                  page.getByRole('heading', { name: e2eData.assignment!.title }),
                ).toBeVisible();
              },
            },
          ]
        : []),
      {
        path: `/submissions/${e2eData.submission?.id ?? '00000000-0000-0000-0000-000000000001'}`,
        name: 'Submission Sheet (/submissions/:id)',
        assertVisible: async () => {
          const expectedHeading = e2eData.submission
            ? 'Submission Sheet'
            : 'Submission Not Found';
          await expect(
            page.getByRole('heading', { name: expectedHeading }),
          ).toBeVisible();
        },
      },
      {
        path: '/community',
        name: 'Community Dashboard (/community)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Community', exact: true })).toBeVisible();
        },
      },
      ...(e2eData.communityGroup
        ? [
            {
              path: `/community/groups/${e2eData.communityGroup.id}`,
              name: 'Community Group (/community/groups/:id)',
              assertVisible: async () => {
                await expect(
                  page.getByRole('heading', { name: e2eData.communityGroup!.name }),
                ).toBeVisible();
              },
            },
          ]
        : []),
      {
        path: `/community/questions/${e2eData.question.id}`,
        name: 'Question Details (/community/questions/:id)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: e2eData.question.title })).toBeVisible();
        },
      },
      {
        path: '/institutions',
        name: 'Institutions (/institutions)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Institutional LMS' })).toBeVisible();
        },
      },
      {
        path: '/notifications/send',
        name: 'Send Notification Alert (/notifications/send)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: 'Send Notification Alert' }),
          ).toBeVisible();
        },
      },
      {
        path: '/notifications',
        name: 'Notification History (/notifications)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: 'Notification History' }),
          ).toBeVisible();
        },
      },
      {
        path: '/profile/me',
        name: 'My Profile (/profile/me)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'My Profile' })).toBeVisible();
        },
      },
      {
        path: `/profile/${e2eData.student.id}`,
        name: 'Other User Profile (/profile/:id)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: e2eData.student.name }).first(),
          ).toBeVisible();
        },
      },
      {
        path: '/profile/edit',
        name: 'Edit Profile (/profile/edit)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: 'Edit Profile Details' }),
          ).toBeVisible();
        },
      },
    ];

    for (let i = 0; i < routeChecks.length; i++) {
      const check = routeChecks[i];
      await test.step(check.name, async () => {
        if (i === 0) {
          await page.goto(check.path);
        } else {
          await navigateSpa(page, check.path);
        }
        await check.assertVisible();
        await expect(page.locator('body')).not.toBeEmpty();
      });
    }

    expect(monitor.pageErrors, 'Unexpected uncaught page errors').toEqual([]);
    expect(monitor.serverErrors, 'Unexpected HTTP 5xx responses').toEqual([]);
  });
});
