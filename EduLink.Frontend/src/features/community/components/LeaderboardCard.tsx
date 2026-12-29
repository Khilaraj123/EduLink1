import React from 'react';
import { Trophy } from 'lucide-react';
import { useQuery } from '@tanstack/react-query';
import { getReputationLeaderboard } from '../api/reputationApi';

export const LeaderboardCard: React.FC<{ top?: number }> = ({ top = 5 }) => {
  const { data = [], isLoading } = useQuery({
    queryKey: ['reputation-leaderboard', top],
    queryFn: () => getReputationLeaderboard(top),
  });

  return (
    <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4 space-y-3">
      <div className="flex items-center gap-2 text-sm font-bold text-gray-900 dark:text-white">
        <Trophy size={16} className="text-amber-500" />
        <span>Top Contributors</span>
      </div>
      {isLoading ? (
        <p className="text-xs text-gray-400">Loading leaderboard...</p>
      ) : data.length === 0 ? (
        <p className="text-xs text-gray-400">No reputation points recorded yet.</p>
      ) : (
        <ul className="space-y-2">
          {data.map((entry) => (
            <li key={entry.userId} className="flex items-center justify-between text-xs">
              <div className="flex items-center gap-2 min-w-0">
                <span className="font-bold text-gray-400 w-5">#{entry.rank}</span>
                <span className="font-semibold text-gray-800 dark:text-zinc-200 truncate">
                  {entry.fullName}
                </span>
              </div>
              <span className="font-bold text-violet-600 dark:text-violet-400 shrink-0">
                {entry.totalPoints} pts
              </span>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
};

export default LeaderboardCard;
