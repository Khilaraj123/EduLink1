import { writeFileSync } from 'node:fs';
import {
  addCourseLesson,
  addCourseSection,
  createAssignment,
  createClassroom,
  createCommunityGroup,
  createCourse,
  createLiveSession,
  createQuestion,
  enrollInCourse,
  joinClassroomByCode,
  loginUser,
  publishCourse,
  registerUser,
  STATE_FILE,
  submitAssignment,
  type E2EData,
  type ProvisionedAssignment,
  type ProvisionedSubmission,
  type UserSession,
} from './support/api';

const ADMIN_EMAIL = process.env.E2E_ADMIN_EMAIL || 'admin@edulink.com';
const ADMIN_PASSWORD = process.env.E2E_ADMIN_PASSWORD || 'Admin@12345!';

export default async function globalSetup(): Promise<void> {
  const instructor = await registerUser('Instructor', 'inst');
  const student = await registerUser('Student', 'stud');

  let admin: UserSession | null = null;
  try {
    admin = await loginUser(ADMIN_EMAIL, ADMIN_PASSWORD);
  } catch (err) {
    console.warn('[e2e globalSetup] Admin login unavailable:', err);
  }

  const freeCourse = await createCourse(instructor.accessToken, instructor.id, {
    price: 0,
  });
  const paidCourse = await createCourse(instructor.accessToken, instructor.id, {
    price: 29,
  });

  if (admin) {
    try {
      const freeSection = await addCourseSection(
        instructor.accessToken,
        freeCourse.id,
        'Section 1: Overview',
        0,
      );
      await addCourseLesson(instructor.accessToken, freeSection.id, 'Welcome Lesson', 0);

      const paidSection = await addCourseSection(
        instructor.accessToken,
        paidCourse.id,
        'Section 1: Overview',
        0,
      );
      await addCourseLesson(instructor.accessToken, paidSection.id, 'Welcome Lesson', 0);

      await publishCourse(admin.accessToken, freeCourse.id);
      await publishCourse(admin.accessToken, paidCourse.id);
      await enrollInCourse(student.accessToken, freeCourse.id, student.id);
    } catch (err) {
      console.warn(`[e2e globalSetup] Publish/enroll skipped: ${(err as Error).message.slice(0, 180)}`);
    }
  }

  const classroom = await createClassroom(instructor.accessToken, instructor.id);
  try {
    await joinClassroomByCode(student.accessToken, classroom.inviteCode);
  } catch (err) {
    console.warn(`[e2e globalSetup] Classroom join skipped: ${(err as Error).message.slice(0, 180)}`);
  }

  let assignment: ProvisionedAssignment | null = null;
  let submission: ProvisionedSubmission | null = null;
  try {
    assignment = await createAssignment(instructor.accessToken, classroom.id);
    submission = await submitAssignment(
      student.accessToken,
      assignment.id,
      student.id,
    );
  } catch (err) {
    console.warn(`[e2e globalSetup] Submission skipped: ${(err as Error).message.slice(0, 180)}`);
  }

  const question = await createQuestion(student.accessToken, student.id);
  const communityGroup = await createCommunityGroup(instructor.accessToken);
  const liveSession = await createLiveSession(instructor.accessToken, classroom.id);

  const data: E2EData = {
    instructor,
    student,
    admin,
    freeCourse,
    paidCourse,
    classroom,
    assignment,
    submission,
    question,
    communityGroup,
    liveSession,
  };

  writeFileSync(STATE_FILE, JSON.stringify(data, null, 2), 'utf-8');
}
