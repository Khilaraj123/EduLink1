import apiClient from '../../../lib/axios';

export type CommunityRole = 'Member' | 'Moderator' | 'Admin';

export interface CommunityGroup {
  id: string;
  name: string;
  slug: string;
  description: string;
  isPublic: boolean;
  createdById: string;
  memberCount: number;
  postCount: number;
  isMember: boolean;
  myRole: CommunityRole | null;
  createdAt: string;
}

export interface CommunityMember {
  userId: string;
  fullName: string;
  avatarUrl?: string | null;
  role: CommunityRole;
  joinedAt: string;
}

export interface CommunityPost {
  id: string;
  communityId: string;
  authorId: string;
  authorName: string;
  authorRole: CommunityRole;
  title: string;
  body: string;
  tags: string[];
  upvoteCount: number;
  answerCount: number;
  isAnswered: boolean;
  images: string[];
  createdAt: string;
}

const ROLE_TO_ENUM: Record<CommunityRole, number> = {
  Member: 0,
  Moderator: 1,
  Admin: 2,
};

export const getCommunities = async (): Promise<CommunityGroup[]> => {
  const res = await apiClient.get<CommunityGroup[]>('/communities');
  return Array.isArray(res.data) ? res.data : [];
};

export const getCommunityById = async (id: string): Promise<CommunityGroup> => {
  const res = await apiClient.get<CommunityGroup>(`/communities/${id}`);
  return res.data;
};

export const createCommunity = async (payload: {
  name: string;
  description: string;
  isPublic: boolean;
}): Promise<CommunityGroup> => {
  const res = await apiClient.post<CommunityGroup>('/communities', payload);
  return res.data;
};

export const updateCommunity = async (
  id: string,
  payload: { name: string; description: string; isPublic: boolean }
): Promise<void> => {
  await apiClient.put(`/communities/${id}`, payload);
};

export const deleteCommunity = async (id: string): Promise<void> => {
  await apiClient.delete(`/communities/${id}`);
};

export const joinCommunity = async (id: string): Promise<{ isMember: boolean; myRole: CommunityRole }> => {
  const res = await apiClient.post<{ isMember: boolean; myRole: CommunityRole }>(`/communities/${id}/join`);
  return res.data;
};

export const leaveCommunity = async (id: string): Promise<void> => {
  await apiClient.post(`/communities/${id}/leave`);
};

export const getCommunityMembers = async (id: string): Promise<CommunityMember[]> => {
  const res = await apiClient.get<CommunityMember[]>(`/communities/${id}/members`);
  return Array.isArray(res.data) ? res.data : [];
};

export const updateCommunityMemberRole = async (
  communityId: string,
  targetUserId: string,
  role: CommunityRole
): Promise<void> => {
  await apiClient.put(`/communities/${communityId}/members/${targetUserId}/role`, {
    role: ROLE_TO_ENUM[role],
  });
};

export const removeCommunityMember = async (
  communityId: string,
  targetUserId: string
): Promise<void> => {
  await apiClient.delete(`/communities/${communityId}/members/${targetUserId}`);
};

export const getCommunityPosts = async (id: string): Promise<CommunityPost[]> => {
  const res = await apiClient.get<CommunityPost[]>(`/communities/${id}/posts`);
  return Array.isArray(res.data) ? res.data : [];
};

export const createCommunityPost = async (
  communityId: string,
  payload: { title: string; content: string; tags?: string[] }
): Promise<CommunityPost> => {
  const res = await apiClient.post<CommunityPost>(`/communities/${communityId}/posts`, payload);
  return res.data;
};

export const deleteCommunityPost = async (
  communityId: string,
  postId: string
): Promise<void> => {
  await apiClient.delete(`/communities/${communityId}/posts/${postId}`);
};
