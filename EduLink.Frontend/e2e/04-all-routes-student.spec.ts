import { test, expect } from './support/fixtures';
import { attachErrorMonitor, injectSession, navigateSpa } from './support/api';

test.describe('All student-accessible routes', () => {
  test('visits every student route without crashes or 5xx errors', async ({
    page,
    e2eData,
  }) => {
    const monitor = attachErrorMonitor(page);
    await injectSession(page, e2eData.student);

    const routeChecks: Array<{
      path: string;
      name: string;
      assertVisible: () => Promise<void>;
    }> = [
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
        path: '/courses?tab=enrolled',
        name: 'Course Catalog — Enrolled (/courses?tab=enrolled)',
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
        path: `/checkout/${e2eData.paidCourse.id}`,
        name: 'Checkout (/checkout/:courseId)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Checkout' })).toBeVisible();
          await expect(page.getByText('Select Payment Method')).toBeVisible();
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
        path: '/certificates',
        name: 'Certificates (/certificates)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Certificates', exact: true })).toBeVisible();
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
        path: '/classrooms/join',
        name: 'Join Classroom (/classrooms/join)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: 'Join Classroom' })).toBeVisible();
          await expect(page.locator('#inviteCode')).toBeVisible();
        },
      },
      {
        path: `/classrooms/${e2eData.classroom.id}`,
        name: 'Classroom Details (/classrooms/:id)',
        assertVisible: async () => {
          await expect(page.getByRole('heading', { name: e2eData.classroom.name })).toBeVisible();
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
                for (const tabName of ['members', 'posts']) {
                  await page.getByRole('button', { name: tabName, exact: false }).first().click();
                }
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
        path: '/notifications',
        name: 'Notifications History (/notifications)',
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
        path: `/profile/${e2eData.instructor.id}`,
        name: 'Other User Profile (/profile/:id)',
        assertVisible: async () => {
          await expect(
            page.getByRole('heading', { name: e2eData.instructor.name }).first(),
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

    if (e2eData.liveSession) {
      routeChecks.push({
        path: `/live/${e2eData.liveSession.id}`,
        name: 'Live Room (/live/:sessionId)',
        assertVisible: async () => {
          await expect(page.locator('main').first()).toBeVisible();
          await expect(page.locator('main').first()).not.toBeEmpty();
        },
      });
    }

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
