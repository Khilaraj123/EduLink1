import apiClient from '../../../lib/axios';
import type { Section } from '../types/course.types';
import type {
  Lesson,
  LessonType,
  CreateSectionInput,
  UpdateSectionInput,
  CreateLessonInput,
  UpdateLessonInput,
} from '../types/lesson.types';

const LESSON_TYPE_TO_ENUM: Record<LessonType, number> = {
  Video: 0,
  Article: 1,
  Quiz: 2,
};

const normalizeLessonType = (type: LessonType | number | string): LessonType => {
  if (type === 0 || type === 'Video') return 'Video';
  if (type === 1 || type === 'Text' || type === 'Article') return 'Article';
  if (type === 2 || type === 'Quiz') return 'Quiz';
  return 'Video';
};

const normalizeLesson = (lesson: Lesson): Lesson => ({
  ...lesson,
  type: normalizeLessonType(lesson.type),
});

const normalizeSection = (section: Section): Section => ({
  ...section,
  lessons: Array.isArray(section.lessons)
    ? section.lessons.map(normalizeLesson)
    : [],
});

export const getCourseSections = async (courseId: string): Promise<Section[]> => {
  const response = await apiClient.get<Section[]>(`/Curriculum/courses/${courseId}/sections`);
  return Array.isArray(response.data) ? response.data.map(normalizeSection) : [];
};

export const addSection = async (courseId: string, data: CreateSectionInput): Promise<Section> => {
  const response = await apiClient.post<Section>(`/Curriculum/courses/${courseId}/sections`, data);
  return normalizeSection(response.data);
};

export const updateSection = async (sectionId: string, data: UpdateSectionInput): Promise<Section> => {
  const response = await apiClient.put<Section>(`/Curriculum/sections/${sectionId}`, data);
  return normalizeSection(response.data);
};

export const deleteSection = async (sectionId: string): Promise<void> => {
  await apiClient.delete(`/Curriculum/sections/${sectionId}`);
};

export const addLesson = async (sectionId: string, data: CreateLessonInput): Promise<Lesson> => {
  const payload = {
    ...data,
    type: LESSON_TYPE_TO_ENUM[data.type],
  };
  const response = await apiClient.post<Lesson>(`/Curriculum/sections/${sectionId}/lessons`, payload);
  return normalizeLesson(response.data);
};

export const updateLesson = async (lessonId: string, data: UpdateLessonInput): Promise<Lesson> => {
  const response = await apiClient.put<Lesson>(`/Curriculum/lessons/${lessonId}`, data);
  return normalizeLesson(response.data);
};

export const deleteLesson = async (lessonId: string): Promise<void> => {
  await apiClient.delete(`/Curriculum/lessons/${lessonId}`);
};

export interface UploadedMediaResponse {
  url: string;
  fileName: string;
  contentType: string;
  size: number;
  kind: 'video' | 'image';
}

export const uploadLessonMedia = async (
  file: File,
  onProgress?: (percent: number) => void,
): Promise<UploadedMediaResponse> => {
  const formData = new FormData();
  formData.append('file', file);

  const response = await apiClient.post<UploadedMediaResponse>('/media/upload', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
    onUploadProgress: (event) => {
      if (onProgress && event.total) {
        onProgress(Math.round((event.loaded * 100) / event.total));
      }
    },
  });

  return response.data;
};
