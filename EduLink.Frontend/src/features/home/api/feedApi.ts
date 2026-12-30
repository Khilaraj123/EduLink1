import apiClient from '../../../lib/axios';

export type FeedTab = 'all' | 'questions' | 'courses' | 'classrooms' | 'people';

export interface DirectoryPerson {
  id: string;
  fullName: string;
  avatarUrl?: string | null;
  isVerified: boolean;
  role: 'Instructor' | 'Student';
  isPublic: boolean;
  headline?: string | null;
  location?: string | null;
  followerCount: number;
  followingCount: number;
  isFollowing: boolean;
  isSelf: boolean;
}

export interface FeedQuestionData {
  id: string;
  authorId: string;
  authorName: string;
  title: string;
  body: string;
  tags: string[];
  upvoteCount: number;
  downvoteCount: number;
  answerCount: number;
  isAnswered: boolean;
  images?: string[];
  createdAt: string;
}

export interface FeedCourseData {
  id: string;
  instructorId: string;
  instructorName: string;
  title: string;
  description: string;
  thumbnailUrl?: string | null;
  price: number;
  currency: string;
  level: string;
  status: string;
  createdAt: string;
}

export interface FeedClassroomData {
  id: string;
  instructorId: string;
  instructorName: string;
  name: string;
  description?: string | null;
  inviteCode: string;
  memberCount: number;
  createdAt: string;
}

export interface FeedCommunityPostData {
  id: string;
  communityId: string;
  communityName: string;
  communitySlug: string;
  authorId: string;
  authorName: string;
  title: string;
  body: string;
  tags: string[];
  upvoteCount: number;
  answerCount: number;
  isAnswered: boolean;
  images?: string[];
  createdAt: string;
}

export type FeedItem =
  | { id: string; type: 'question'; createdAt: string; data: FeedQuestionData }
  | { id: string; type: 'community_post'; createdAt: string; data: FeedCommunityPostData }
  | { id: string; type: 'course'; createdAt: string; data: FeedCourseData }
  | { id: string; type: 'classroom'; createdAt: string; data: FeedClassroomData };

export interface FeedCounts {
  all: number;
  questions: number;
  courses: number;
  classrooms: number;
}

export interface FeedPage {
  items: FeedItem[];
  nextCursor: string | null;
  hasMore: boolean;
  counts: FeedCounts;
}

export const getFeedPage = async (params: {
  cursor?: string | null;
  limit?: number;
  tab?: FeedTab;
}): Promise<FeedPage> => {
  const response = await apiClient.get<FeedPage>('/feed', {
    params: {
      cursor: params.cursor || undefined,
      limit: params.limit ?? 8,
      tab: params.tab ?? 'all',
    },
  });
  return response.data;
};

export const upvoteFeedQuestion = async (questionId: string): Promise<void> => {
  await apiClient.post(`/questions/${questionId}/upvote`);
};

export const getPeopleDirectory = async (q?: string): Promise<DirectoryPerson[]> => {
  const response = await apiClient.get<DirectoryPerson[]>('/network/directory', {
    params: { q: q?.trim() || undefined },
  });
  return response.data;
};

export const followUser = async (userId: string): Promise<void> => {
  await apiClient.post(`/follow/${userId}/follow`);
};

export const unfollowUser = async (userId: string): Promise<void> => {
  await apiClient.post(`/follow/${userId}/unfollow`);
};
