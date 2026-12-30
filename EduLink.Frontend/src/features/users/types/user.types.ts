import type { UserRole } from '../../auth/types/auth.types';

export interface UserProfile {
  id: string;
  fullName: string;
  email: string;
  role: UserRole;
  isVerified: boolean;
  isPublic?: boolean;
  isFollowing?: boolean;
  followsYou?: boolean;
  isFriend?: boolean;
  canViewContent?: boolean;
  avatarUrl?: string | null;
  bio?: string | null;
  createdAt: string;
}

export interface ProfilePostItem {
  id: string;
  title: string;
  body: string;
  tags: string[];
  upvoteCount: number;
  answerCount: number;
  isAnswered: boolean;
  images: string[];
  createdAt: string;
}

export interface ProfileCourseItem {
  id: string;
  title: string;
  description: string;
  thumbnailUrl?: string | null;
  price: number;
  currency: string;
  level: string;
  status: string;
  createdAt: string;
}

export interface ProfileContentResponse {
  canViewContent: boolean;
  isPublic: boolean;
  isFriend: boolean;
  posts: ProfilePostItem[];
  courses: ProfileCourseItem[];
}

export interface UserActivity {
  userId: string;
  fullName: string;
  courseEnrollments: number;
  certificatesEarned: number;
  questionsAsked: number;
  answersGiven: number;
  coursesCreated: number;
  joinedDate: string;
  lastActive: string;
  followerCount: number;
  followingCount: number;
}

export interface UpdateUserInput {
  fullName: string;
  bio?: string | null;
  avatarUrl?: string | null;
}
