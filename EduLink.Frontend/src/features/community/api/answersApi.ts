import apiClient from '../../../lib/axios';
import type { Answer, CreateAnswerInput, UpdateAnswerInput, VoteResult } from '../types/community.types';

export const getAnswersByQuestion = async (questionId: string): Promise<Answer[]> => {
  const response = await apiClient.get<Answer[]>(`/answers/question/${questionId}`);
  return response.data;
};

export const createAnswer = async (data: CreateAnswerInput): Promise<Answer> => {
  const response = await apiClient.post<Answer>('/answers', data);
  return response.data;
};

export const updateAnswer = async (id: string, data: UpdateAnswerInput): Promise<void> => {
  await apiClient.put(`/answers/${id}`, data);
};

export const acceptAnswer = async (id: string): Promise<void> => {
  await apiClient.put(`/answers/${id}/accept`);
};

export const upvoteAnswer = async (id: string): Promise<VoteResult> => {
  const response = await apiClient.post<VoteResult>(`/answers/${id}/upvote`);
  return response.data;
};

export const voteAnswer = async (id: string, value: 1 | -1): Promise<VoteResult> => {
  const response = await apiClient.post<VoteResult>(`/answers/${id}/vote`, { value });
  return response.data;
};

export const getUserAnswerVote = async (id: string): Promise<{ targetId: string; userVote: number | null }> => {
  const response = await apiClient.get<{ targetId: string; userVote: number | null }>(`/answers/${id}/vote`);
  return response.data;
};

export const deleteAnswer = async (id: string): Promise<void> => {
  await apiClient.delete(`/answers/${id}`);
};
