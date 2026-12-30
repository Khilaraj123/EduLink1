import apiClient from '../../../lib/axios';
import type { Announcement } from '../types/classroom.types';

export const getAnnouncements = async (classroomId: string): Promise<Announcement[]> => {
  const response = await apiClient.get<Announcement[]>(`/classroom/${classroomId}/announcements`);
  return response.data;
};

export const createAnnouncement = async (
  classroomId: string,
  data: { title: string; content: string }
): Promise<Announcement> => {
  const response = await apiClient.post<Announcement>(`/classroom/${classroomId}/announcements`, data);
  return response.data;
};

export const deleteAnnouncement = async (classroomId: string, announcementId: string): Promise<void> => {
  await apiClient.delete(`/classroom/${classroomId}/announcements/${announcementId}`);
};
