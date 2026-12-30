import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import type { Page } from '@playwright/test';

export const STATE_FILE = join(tmpdir(), 'edulink-playwright-state.json');
export const RATE_LOG_FILE = join(tmpdir(), 'edulink-playwright-rate-log.json');
const RATE_WINDOW_MS = 62_000;
const RATE_BUDGET = Number(process.env.PLAYWRIGHT_RATE_BUDGET || '65');
const trackedPages = new WeakSet<Page>();

function readRateTimestamps(): number[] {
  if (!existsSync(RATE_LOG_FILE)) return [];
  try {
    const raw = readFileSync(RATE_LOG_FILE, 'utf-8');
    const parsed = JSON.parse(raw) as unknown;
    return Array.isArray(parsed) ? parsed.filter((n): n is number => typeof n === 'number') : [];
  } catch {
    return [];
  }
}

export function recordApiCall(): void {
  if (process.env.PLAYWRIGHT_DISABLE_RATE_GUARD === '1') return;
  const now = Date.now();
  const kept = readRateTimestamps().filter((ts) => now - ts < RATE_WINDOW_MS);
  kept.push(now);
  try {
    writeFileSync(RATE_LOG_FILE, JSON.stringify(kept), 'utf-8');
  } catch {
    // Ignore transient file contention.
  }
}

export async function waitForRateBudget(minHeadroom = 10): Promise<void> {
  if (process.env.PLAYWRIGHT_DISABLE_RATE_GUARD === '1') return;
  const limit = Math.max(10, RATE_BUDGET - minHeadroom);

  while (true) {
    const now = Date.now();
    const recent = readRateTimestamps().filter((ts) => now - ts < RATE_WINDOW_MS);
    if (recent.length < limit) {
      return;
    }
    const oldest = Math.min(...recent);
    const waitMs = Math.max(500, RATE_WINDOW_MS - (now - oldest) + 500);
    await new Promise((resolveWait) => setTimeout(resolveWait, Math.min(waitMs, 15_000)));
  }
}

export function trackBrowserApiCalls(page: Page): void {
  if (trackedPages.has(page)) return;
  trackedPages.add(page);
  const apiOriginPrefix = API_URL.replace(/\/api$/, '');
  page.on('request', (req) => {
    const url = req.url();
    if (url.startsWith(`${apiOriginPrefix}/api/`) || url.startsWith(`${API_URL}/`)) {
      recordApiCall();
    }
  });
}

export const API_URL = (
  process.env.PLAYWRIGHT_API_URL || 'http://localhost:5000/api'
).replace(/\/$/, '');

export interface UserSession {
  id: string;
  name: string;
  email: string;
  password: string;
  role: 'student' | 'instructor' | 'admin';
  accessToken: string;
  refreshToken?: string;
}

export interface ProvisionedCourse {
  id: string;
  title: string;
  price: number;
}

export interface ProvisionedClassroom {
  id: string;
  name: string;
  inviteCode: string;
}

export interface ProvisionedAssignment {
  id: string;
  classroomId: string;
  title: string;
}

export interface ProvisionedSubmission {
  id: string;
  assignmentId: string;
  studentId: string;
}

export interface ProvisionedQuestion {
  id: string;
  title: string;
}

export interface ProvisionedCommunityGroup {
  id: string;
  name: string;
}

export interface ProvisionedLiveSession {
  id: string;
  classroomId: string;
  title: string;
}

export interface E2EData {
  instructor: UserSession;
  student: UserSession;
  admin: UserSession | null;
  freeCourse: ProvisionedCourse;
  paidCourse: ProvisionedCourse;
  classroom: ProvisionedClassroom;
  assignment: ProvisionedAssignment | null;
  submission: ProvisionedSubmission | null;
  question: ProvisionedQuestion;
  communityGroup: ProvisionedCommunityGroup | null;
  liveSession: ProvisionedLiveSession | null;
}

const delay = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

async function apiRequest<T>(
  path: string,
  options: {
    method?: string;
    token?: string;
    body?: unknown;
    retries?: number;
  } = {},
): Promise<T> {
  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
  };
  if (options.token) {
    headers.Authorization = `Bearer ${options.token}`;
  }

  const maxRetries = options.retries ?? 3;
  let lastError: Error | null = null;

  for (let attempt = 0; attempt <= maxRetries; attempt++) {
    recordApiCall();
    const res = await fetch(`${API_URL}${path}`, {
      method: options.method || 'GET',
      headers,
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
    });

    if (res.status === 429 && attempt < maxRetries) {
      await delay(5_000 * (attempt + 1));
      continue;
    }

    if (!res.ok) {
      const text = await res.text().catch(() => '');
      lastError = new Error(
        `API ${options.method || 'GET'} ${path} failed with ${res.status}: ${text}`,
      );
      throw lastError;
    }

    if (res.status === 204) {
      return undefined as T;
    }

    const contentType = res.headers.get('content-type') || '';
    if (contentType.includes('application/json')) {
      return (await res.json()) as T;
    }
    return undefined as T;
  }

  throw lastError || new Error(`API request ${path} failed after retries`);
}

async function safeDelete(path: string, token: string): Promise<void> {
  try {
    await apiRequest(path, { method: 'DELETE', token, retries: 1 });
  } catch {
    // Best-effort cleanup so teardown never masks real test results.
  }
}

export function uniqueId(prefix: string): string {
  const stamp = Date.now().toString(36);
  const rand = Math.random().toString(36).slice(2, 8);
  return `${prefix}-${stamp}-${rand}`;
}

export async function registerUser(
  role: 'Student' | 'Instructor',
  label: string,
): Promise<UserSession> {
  const email = `${uniqueId(label)}@edulink-e2e.test`;
  const password = 'E2eUser@12345!';
  const fullName = `E2E ${role} ${label}`;

  const data = await apiRequest<{
    userId: string;
    fullName: string;
    email: string;
    role: string;
    accessToken: string;
    refreshToken?: string;
  }>('/auth/register', {
    method: 'POST',
    body: {
      fullName,
      email,
      password,
      confirmPassword: password,
      role,
      acceptTerms: true,
    },
  });

  return {
    id: data.userId,
    name: data.fullName || fullName,
    email: data.email || email,
    password,
    role:
      (data.role?.toLowerCase() as UserSession['role']) ||
      (role.toLowerCase() as UserSession['role']),
    accessToken: data.accessToken,
    refreshToken: data.refreshToken,
  };
}

export async function loginUser(
  email: string,
  password: string,
): Promise<UserSession> {
  const data = await apiRequest<{
    userId: string;
    fullName: string;
    email: string;
    role: string;
    accessToken: string;
    refreshToken?: string;
  }>('/auth/login', {
    method: 'POST',
    body: { email, password },
  });

  return {
    id: data.userId,
    name: data.fullName,
    email: data.email,
    password,
    role: (data.role?.toLowerCase() as UserSession['role']) || 'student',
    accessToken: data.accessToken,
    refreshToken: data.refreshToken,
  };
}

export async function createCourse(
  token: string,
  instructorId: string,
  overrides: Partial<{
    title: string;
    description: string;
    price: number;
    level: number;
    language: string;
    tags: string[];
  }> = {},
): Promise<ProvisionedCourse> {
  const title = overrides.title || `E2E Course ${uniqueId('course')}`;
  const data = await apiRequest<{ id: string; title: string; price: number }>(
    '/courses',
    {
      method: 'POST',
      token,
      body: {
        title,
        description:
          overrides.description ||
          'Automated Playwright verification course covering end-to-end route checks.',
        instructorId,
        price: overrides.price ?? 0,
        currency: 'USD',
        level: overrides.level ?? 0,
        language: overrides.language || 'English',
        tags: overrides.tags || ['e2e', 'testing'],
      },
    },
  );
  return {
    id: data.id,
    title: data.title || title,
    price: data.price ?? overrides.price ?? 0,
  };
}

export async function addCourseSection(
  token: string,
  courseId: string,
  title = 'Introduction',
  orderIndex = 0,
): Promise<{ id: string }> {
  return apiRequest<{ id: string }>(`/Curriculum/courses/${courseId}/sections`, {
    method: 'POST',
    token,
    body: { title, orderIndex },
  });
}

export async function addCourseLesson(
  token: string,
  sectionId: string,
  title = 'Welcome Lesson',
  orderIndex = 0,
): Promise<void> {
  await apiRequest(`/Curriculum/sections/${sectionId}/lessons`, {
    method: 'POST',
    token,
    body: {
      title,
      type: 1, // LessonType.Text
      orderIndex,
      durationInSeconds: 60,
      isFree: true,
      content: 'Automated Playwright E2E lesson content.',
    },
  });
}

export async function publishCourse(
  adminToken: string,
  courseId: string,
): Promise<void> {
  await apiRequest(`/admin/courses/${courseId}/publish`, {
    method: 'PUT',
    token: adminToken,
  });
}

export const deleteCourse = (token: string, id: string) =>
  safeDelete(`/courses/${id}`, token);

export async function enrollInCourse(
  token: string,
  courseId: string,
  studentId: string,
): Promise<void> {
  await apiRequest(`/courses/${courseId}/enroll`, {
    method: 'POST',
    token,
    body: { studentId },
  });
}

export async function createClassroom(
  token: string,
  instructorId: string,
  overrides: Partial<{ name: string; description: string }> = {},
): Promise<ProvisionedClassroom> {
  const name = overrides.name || `E2E Class ${uniqueId('cls')}`;
  const data = await apiRequest<{ id: string; name: string; inviteCode: string }>(
    '/classroom',
    {
      method: 'POST',
      token,
      body: {
        name,
        description:
          overrides.description || 'Provisioned classroom for Playwright route tests.',
        instructorId,
      },
    },
  );
  return { id: data.id, name: data.name || name, inviteCode: data.inviteCode };
}

export async function joinClassroomByCode(
  token: string,
  inviteCode: string,
): Promise<{ classroomId: string }> {
  return apiRequest<{ classroomId: string }>('/classroom/join', {
    method: 'POST',
    token,
    body: { inviteCode },
    retries: 0,
  });
}

export const deleteClassroom = (token: string, id: string) =>
  safeDelete(`/classroom/${id}`, token);

export async function createAssignment(
  token: string,
  classroomId: string,
  overrides: Partial<{ title: string; description: string; maxScore: number }> = {},
): Promise<ProvisionedAssignment> {
  const title = overrides.title || `E2E Assignment ${uniqueId('asg')}`;
  const dueDate = new Date(Date.now() + 7 * 24 * 60 * 60 * 1000).toISOString();
  const data = await apiRequest<{ id: string; classroomId: string; title: string }>(
    '/assignment',
    {
      method: 'POST',
      token,
      body: {
        classroomId,
        title,
        description:
          overrides.description ||
          'Automated Playwright verification assignment instructions.',
        dueDate,
        maxScore: overrides.maxScore ?? 100,
        allowLate: true,
      },
    },
  );
  return {
    id: data.id,
    classroomId: data.classroomId || classroomId,
    title: data.title || title,
  };
}

export const deleteAssignment = (token: string, id: string) =>
  safeDelete(`/assignment/${id}`, token);

export async function submitAssignment(
  token: string,
  assignmentId: string,
  studentId: string,
): Promise<ProvisionedSubmission> {
  // Backend SubmitAssignmentValidator requires TextContent.length >= 100
  // and currently rejects ContentType = 0 (Text) via FluentValidation .NotEmpty(),
  // so use FileUrl (1) during test data seeding to exercise /submissions/:id.
  const longText =
    'Automated Playwright end-to-end verification submission text exceeding one hundred characters so the backend validation rules accept it cleanly.';
  const data = await apiRequest<{ id: string; assignmentId: string; studentId: string }>(
    '/submission/submit',
    {
      method: 'POST',
      token,
      body: {
        assignmentId,
        studentId,
        contentType: 1,
        content: 'https://example.com/e2e-submission.txt',
        textContent: longText,
      },
      retries: 1,
    },
  );
  return {
    id: data.id,
    assignmentId: data.assignmentId || assignmentId,
    studentId: data.studentId || studentId,
  };
}

export async function createQuestion(
  token: string,
  userId: string,
  overrides: Partial<{ title: string; content: string; tags: string[] }> = {},
): Promise<ProvisionedQuestion> {
  const title = overrides.title || `How does E2E routing work? ${uniqueId('q')}`;
  const data = await apiRequest<{ id: string; title: string }>('/questions', {
    method: 'POST',
    token,
    body: {
      userId,
      title,
      content:
        overrides.content ||
        'Provisioned community question for testing EduLink route rendering.',
      scope: 'Global',
      tags: overrides.tags || ['e2e', 'playwright'],
    },
  });
  return { id: data.id, title: data.title || title };
}

export const deleteQuestion = (token: string, id: string) =>
  safeDelete(`/questions/${id}`, token);

export async function createCommunityGroup(
  token: string,
  overrides: Partial<{ name: string; description: string; isPublic: boolean }> = {},
): Promise<ProvisionedCommunityGroup | null> {
  try {
    const name = overrides.name || `E2E Group ${uniqueId('grp')}`;
    const data = await apiRequest<{ id: string; name: string }>('/communities', {
      method: 'POST',
      token,
      body: {
        name,
        description:
          overrides.description || 'Provisioned community group for Playwright route tests.',
        isPublic: overrides.isPublic ?? true,
      },
      retries: 1,
    });
    return { id: data.id, name: data.name || name };
  } catch {
    return null;
  }
}

export const deleteCommunityGroup = (token: string, id: string) =>
  safeDelete(`/communities/${id}`, token);

export async function createLiveSession(
  token: string,
  classroomId: string,
  title?: string,
): Promise<ProvisionedLiveSession | null> {
  try {
    const resolvedTitle = title || `E2E Live Session ${uniqueId('live')}`;
    const data = await apiRequest<{ id: string; classroomId: string; title: string }>(
      `/livesessions/classroom/${classroomId}`,
      {
        method: 'POST',
        token,
        body: {
          title: resolvedTitle,
          description: 'Provisioned live session for route smoke check.',
          startImmediately: true,
        },
        retries: 1,
      },
    );
    return {
      id: data.id,
      classroomId: data.classroomId || classroomId,
      title: data.title || resolvedTitle,
    };
  } catch {
    return null;
  }
}

export async function endLiveSession(token: string, sessionId: string): Promise<void> {
  try {
    await apiRequest(`/livesessions/${sessionId}/end`, {
      method: 'POST',
      token,
      retries: 1,
    });
  } catch {
    // Best-effort cleanup.
  }
}

/**
 * Seeds localStorage on the frontend origin without running addInitScript,
 * so subsequent logouts and reloads behave exactly like a real browser session.
 */
export async function injectSession(page: Page, session: UserSession): Promise<void> {
  trackBrowserApiCalls(page);
  await waitForRateBudget(12);
  await page.goto('/login', { waitUntil: 'domcontentloaded' });
  await page.evaluate(
    ({ token, refreshToken }) => {
      window.localStorage.setItem('token', token);
      if (refreshToken) {
        window.localStorage.setItem('refreshToken', refreshToken);
      } else {
        window.localStorage.removeItem('refreshToken');
      }
    },
    { token: session.accessToken, refreshToken: session.refreshToken },
  );
}

/**
 * Performs a client-side React Router navigation without reloading the page.
 * Preserves the authenticated store and React Query cache across route sweeps,
 * avoiding redundant /Profile/me calls against the API rate limiter (100 req/min).
 */
export async function navigateSpa(page: Page, routePath: string): Promise<void> {
  await waitForRateBudget(8);
  await page.evaluate((target) => {
    window.history.pushState({}, '', target);
    window.dispatchEvent(new PopStateEvent('popstate'));
  }, routePath);
}

export interface ErrorMonitor {
  pageErrors: string[];
  consoleErrors: string[];
  serverErrors: string[];
  reset: () => void;
  getSummary: () => string[];
}

export function attachErrorMonitor(page: Page): ErrorMonitor {
  trackBrowserApiCalls(page);
  const pageErrors: string[] = [];
  const consoleErrors: string[] = [];
  const serverErrors: string[] = [];

  page.on('pageerror', (err) => {
    pageErrors.push(err.message || String(err));
  });

  page.on('console', (msg) => {
    if (msg.type() === 'error') {
      const text = msg.text();
      if (text.includes('Failed to load resource: the server responded with a status of 4')) {
        return;
      }
      consoleErrors.push(text);
    }
  });

  page.on('response', (res) => {
    if (res.status() >= 500) {
      serverErrors.push(`${res.status()} ${res.request().method()} ${res.url()}`);
    }
  });

  return {
    pageErrors,
    consoleErrors,
    serverErrors,
    reset() {
      pageErrors.length = 0;
      consoleErrors.length = 0;
      serverErrors.length = 0;
    },
    getSummary() {
      return [
        ...pageErrors.map((e) => `pageerror: ${e}`),
        ...serverErrors.map((e) => `http5xx: ${e}`),
        ...consoleErrors.map((e) => `console.error: ${e}`),
      ];
    },
  };
}
