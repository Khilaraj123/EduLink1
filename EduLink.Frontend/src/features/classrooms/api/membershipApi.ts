import apiClient from '../../../lib/axios';
import type { ClassroomMember } from '../types/classroom.types';

export const getClassroomMembers = async (classroomId: string): Promise<ClassroomMember[]> => {
  const response = await apiClient.get<ClassroomMember[]>(`/classroom/${classroomId}/members`);
  return response.data;
};

export const joinClassroom = async (inviteCode: string): Promise<{ classroomId: string }> => {
  const response = await apiClient.post<{ classroomId: string }>('/classroom/join', { inviteCode });
  return response.data;
};

export const removeMember = async (classroomId: string, userId: string): Promise<void> => {
  await apiClient.delete(`/classroom/${classroomId}/members/${userId}`);
};
