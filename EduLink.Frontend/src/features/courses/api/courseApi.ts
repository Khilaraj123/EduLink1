import apiClient from '../../../lib/axios';
import type {
  Course,
  CourseDetail,
  CourseLevel,
  CourseStatus,
  Category,
  CreateCourseInput,
  UpdateCourseInput,
  CreateCategoryInput,
  UpdateCategoryInput,
} from '../types/course.types';
import type { Lesson, LessonType } from '../types/lesson.types';

const COURSE_LEVEL_TO_ENUM: Record<CourseLevel, number> = {
  Beginner: 0,
  Intermediate: 1,
  Advanced: 2,
};

const normalizeCourseLevel = (level: CourseLevel | number | string | undefined): CourseLevel => {
  if (level === 0 || level === 'Beginner') return 'Beginner';
  if (level === 1 || level === 'Intermediate') return 'Intermediate';
  if (level === 2 || level === 'Advanced') return 'Advanced';
  return 'Beginner';
};

const normalizeCourseStatus = (status: CourseStatus | number | string | undefined): CourseStatus => {
  if (status === 0 || status === 'Draft') return 'Draft';
  if (status === 1 || status === 'Published') return 'Published';
  if (status === 2 || status === 'Archived') return 'Archived';
  return 'Draft';
};

const normalizeLessonType = (type: LessonType | number | string | undefined): LessonType => {
  if (type === 0 || type === 'Video') return 'Video';
  if (type === 1 || type === 'Text' || type === 'Article') return 'Article';
  if (type === 2 || type === 'Quiz') return 'Quiz';
  return 'Video';
};

const normalizeLesson = (lesson: Lesson): Lesson => ({
  ...lesson,
  type: normalizeLessonType(lesson.type),
});

const normalizeCourse = <T extends Course>(course: T): T => ({
  ...course,
  level: normalizeCourseLevel(course.level),
  status: normalizeCourseStatus(course.status),
});

const normalizeCourseDetail = (course: CourseDetail): CourseDetail => ({
  ...normalizeCourse(course),
  sections: Array.isArray(course.sections)
    ? course.sections.map((section) => ({
        ...section,
        lessons: Array.isArray(section.lessons)
          ? section.lessons.map(normalizeLesson)
          : [],
      }))
    : [],
});

export const getAllCourses = async (): Promise<Course[]> => {
  const response = await apiClient.get<Course[]>('/courses');
  return Array.isArray(response.data) ? response.data.map(normalizeCourse) : [];
};

export const getCourseById = async (id: string): Promise<CourseDetail> => {
  const response = await apiClient.get<CourseDetail>(`/courses/${id}`);
  return normalizeCourseDetail(response.data);
};

export const createCourse = async (data: CreateCourseInput): Promise<Course> => {
  const payload = {
    ...data,
    currency: data.currency || 'USD',
    level: COURSE_LEVEL_TO_ENUM[data.level || 'Beginner'],
  };
  const response = await apiClient.post<Course>('/courses', payload);
  return normalizeCourse(response.data);
};

export const updateCourse = async (id: string, data: UpdateCourseInput): Promise<void> => {
  const normalizedLevel = normalizeCourseLevel(data.level);
  const payload = {
    title: data.title,
    description: data.description,
    price: data.price ?? 0,
    currency: 'USD',
    level: COURSE_LEVEL_TO_ENUM[normalizedLevel],
    language: data.language || 'English',
    thumbnailUrl: data.thumbnailUrl ?? null,
  };
  await apiClient.put(`/courses/${id}`, payload);
};

export const publishCourse = async (id: string): Promise<void> => {
  await apiClient.put(`/courses/${id}/publish`);
};

export const archiveCourse = async (id: string): Promise<void> => {
  await apiClient.put(`/courses/${id}/archive`);
};

export const deleteCourse = async (id: string): Promise<void> => {
  await apiClient.delete(`/courses/${id}`);
};

export const getAllCategories = async (): Promise<Category[]> => {
  const response = await apiClient.get<Category[]>('/Categories');
  return response.data;
};

export const getCategoryById = async (id: string): Promise<Category> => {
  const response = await apiClient.get<Category>(`/Categories/${id}`);
  return response.data;
};

export const createCategory = async (data: CreateCategoryInput): Promise<Category> => {
  const response = await apiClient.post<Category>('/Categories', data);
  return response.data;
};

export const updateCategory = async (id: string, data: UpdateCategoryInput): Promise<Category> => {
  const response = await apiClient.put<Category>(`/Categories/update/${id}`, data);
  return response.data;
};
