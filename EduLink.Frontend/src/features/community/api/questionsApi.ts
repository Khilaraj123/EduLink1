import apiClient from '../../../lib/axios';
import type { Question, CreateQuestionInput, UpdateQuestionInput, VoteResult } from '../types/community.types';

export const getAllQuestions = async (): Promise<Question[]> => {
  const response = await apiClient.get<Question[]>('/questions');
  return response.data;
};

export const getQuestionById = async (id: string): Promise<Question> => {
  const response = await apiClient.get<Question>(`/questions/${id}`);
  return response.data;
};

export const createQuestion = async (data: CreateQuestionInput): Promise<Question> => {
  const response = await apiClient.post<Question>('/questions', data);
  return response.data;
};

export const updateQuestion = async (id: string, data: UpdateQuestionInput): Promise<void> => {
  await apiClient.put(`/questions/${id}`, data);
};

export const deleteQuestion = async (id: string): Promise<void> => {
  await apiClient.delete(`/questions/${id}`);
};

export const voteQuestion = async (id: string, value: 1 | -1): Promise<VoteResult> => {
  const response = await apiClient.post<VoteResult>(`/questions/${id}/vote`, { value });
  return response.data;
};

export const getUserQuestionVote = async (id: string): Promise<{ targetId: string; userVote: number | null }> => {
  const response = await apiClient.get<{ targetId: string; userVote: number | null }>(`/questions/${id}/vote`);
  return response.data;
};

export interface QuestionImage {
  id: string;
  fileName: string;
  url: string;
  contentType: string;
  sizeInBytes: number;
  uploadedAt: string;
}

export const getQuestionImages = async (questionId: string): Promise<QuestionImage[]> => {
  const response = await apiClient.get<QuestionImage[]>(`/questions/${questionId}/images`);
  return response.data;
};

export const uploadQuestionImage = async (
  questionId: string,
  file: File
): Promise<QuestionImage> => {
  const formData = new FormData();
  formData.append('file', file);
  const response = await apiClient.post<QuestionImage>(`/questions/${questionId}/images`, formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  });
  return response.data;
};
