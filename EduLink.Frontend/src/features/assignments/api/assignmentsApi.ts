import apiClient from '../../../lib/axios';
import type {
  Assignment,
  CreateAssignmentInput,
  UpdateAssignmentInput
} from '../types/assignment.types';

// ================= ASSIGNMENTS =================

export const getAssignmentById = async (assignmentId: string): Promise<Assignment> => {
  const response = await apiClient.get<Assignment>(`/assignment/${assignmentId}`);
  return response.data;
};

export const getAssignmentsByClassroom = async (classroomId: string): Promise<Assignment[]> => {
  const response = await apiClient.get<Assignment[]>(`/assignment/classroom/${classroomId}`);
  return response.data;
};

export const createAssignment = async (data: CreateAssignmentInput): Promise<Assignment> => {
  const response = await apiClient.post<Assignment>('/assignment', data);
  return response.data;
};

export const updateAssignment = async (assignmentId: string, data: UpdateAssignmentInput): Promise<Assignment> => {
  const response = await apiClient.put<Assignment>(`/assignment/${assignmentId}`, data);
  return response.data;
};

export const deleteAssignment = async (assignmentId: string): Promise<void> => {
  await apiClient.delete(`/assignment/${assignmentId}`);
};

export interface AssignmentAttachment {
  id: string;
  fileName: string;
  url: string;
  contentType: string;
  sizeInBytes: number;
  uploadedAt: string;
}

export const getAssignmentDetails = async (assignmentId: string): Promise<any> => {
  const response = await apiClient.get(`/assignment/${assignmentId}/details`);
  return response.data;
};

export const getAssignmentAttachments = async (
  assignmentId: string
): Promise<AssignmentAttachment[]> => {
  const response = await apiClient.get<AssignmentAttachment[]>(
    `/assignment/${assignmentId}/attachments`
  );
  return response.data;
};

export const uploadAssignmentAttachment = async (
  assignmentId: string,
  file: File
): Promise<AssignmentAttachment> => {
  const formData = new FormData();
  formData.append('file', file);
  const response = await apiClient.post<AssignmentAttachment>(
    `/assignment/${assignmentId}/attachments`,
    formData,
    { headers: { 'Content-Type': 'multipart/form-data' } }
  );
  return response.data;
};

export const deleteAssignmentAttachment = async (
  assignmentId: string,
  attachmentId: string
): Promise<void> => {
  await apiClient.delete(`/assignment/${assignmentId}/attachments/${attachmentId}`);
};
