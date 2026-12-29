import apiClient from '../../../lib/axios';

export interface ReputationTransaction {
  id: string;
  points: number;
  reason: string;
  sourceType: string;
  sourceId: string;
  createdAt: string;
}

export interface ReputationSummary {
  userId: string;
  totalPoints: number;
  rank: number;
  recentTransactions: ReputationTransaction[];
}

export interface ReputationLeaderboardEntry {
  rank: number;
  userId: string;
  fullName: string;
  avatarUrl?: string | null;
  totalPoints: number;
}

export const getUserReputation = async (userId: string): Promise<ReputationSummary> => {
  const response = await apiClient.get<ReputationSummary>(`/reputation/users/${userId}`);
  return response.data;
};

export const getReputationLeaderboard = async (top = 10): Promise<ReputationLeaderboardEntry[]> => {
  const response = await apiClient.get<ReputationLeaderboardEntry[]>('/reputation/leaderboard', {
    params: { top },
  });
  return response.data;
};
