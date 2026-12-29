import apiClient from '../../../lib/axios';
import type { Comment, CreateCommentInput, UpdateCommentInput, VoteTargetType } from '../types/community.types';

export const getCommentsByTarget = async (
  targetType: VoteTargetType,
  targetId: string
): Promise<Comment[]> => {
  const response = await apiClient.get<Comment[]>('/comments', {
    params: { targetType, targetId },
  });
  return response.data;
};

export const createComment = async (data: CreateCommentInput): Promise<Comment> => {
  const response = await apiClient.post<Comment>('/comments', data);
  return response.data;
};

export const updateComment = async (id: string, data: UpdateCommentInput): Promise<Comment> => {
  const response = await apiClient.put<Comment>(`/comments/${id}`, data);
  return response.data;
};

export const deleteComment = async (id: string): Promise<void> => {
  await apiClient.delete(`/comments/${id}`);
};
