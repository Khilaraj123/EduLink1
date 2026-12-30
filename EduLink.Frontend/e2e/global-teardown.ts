import { existsSync, readFileSync, unlinkSync } from 'node:fs';
import {
  deleteAssignment,
  deleteClassroom,
  deleteCommunityGroup,
  deleteCourse,
  deleteQuestion,
  endLiveSession,
  RATE_LOG_FILE,
  STATE_FILE,
  type E2EData,
} from './support/api';

export default async function globalTeardown(): Promise<void> {
  if (!existsSync(STATE_FILE)) return;

  try {
    const raw = readFileSync(STATE_FILE, 'utf-8');
    const data = JSON.parse(raw) as E2EData;

    if (data.liveSession) {
      await endLiveSession(data.instructor.accessToken, data.liveSession.id);
    }
    if (data.assignment) {
      await deleteAssignment(data.instructor.accessToken, data.assignment.id);
    }
    if (data.communityGroup) {
      await deleteCommunityGroup(data.instructor.accessToken, data.communityGroup.id);
    }
    await deleteQuestion(data.student.accessToken, data.question.id);
    await deleteClassroom(data.instructor.accessToken, data.classroom.id);
    await deleteCourse(data.instructor.accessToken, data.freeCourse.id);
    await deleteCourse(data.instructor.accessToken, data.paidCourse.id);
  } catch (err) {
    console.warn('[e2e globalTeardown] Cleanup warning:', err);
  } finally {
    try {
      unlinkSync(STATE_FILE);
    } catch {
      // Ignore missing temp state file.
    }
    try {
      unlinkSync(RATE_LOG_FILE);
    } catch {
      // Ignore missing temp rate log file.
    }
  }
}
