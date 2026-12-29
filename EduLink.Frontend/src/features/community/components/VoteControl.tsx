import React, { useState, useEffect } from 'react';
import { ArrowUp, ArrowDown } from 'lucide-react';
import type { VoteResult } from '../types/community.types';

interface VoteControlProps {
  initialUpVotes: number;
  initialDownVotes: number;
  fetchUserVote?: () => Promise<{ targetId: string; userVote: number | null }>;
  onVote: (value: 1 | -1) => Promise<VoteResult>;
  disabled?: boolean;
}

export const VoteControl: React.FC<VoteControlProps> = ({
  initialUpVotes,
  initialDownVotes,
  fetchUserVote,
  onVote,
  disabled = false,
}) => {
  const [upVotes, setUpVotes] = useState(initialUpVotes);
  const [downVotes, setDownVotes] = useState(initialDownVotes);
  const [userVote, setUserVote] = useState<number | null>(null);
  const [isPending, setIsPending] = useState(false);

  useEffect(() => {
    setUpVotes(initialUpVotes);
    setDownVotes(initialDownVotes);
  }, [initialUpVotes, initialDownVotes]);

  useEffect(() => {
    if (!fetchUserVote || disabled) return;
    let active = true;
    fetchUserVote()
      .then((res) => {
        if (active) setUserVote(res.userVote);
      })
      .catch(() => {
        // Ignore unauthenticated errors silently
      });
    return () => {
      active = false;
    };
  }, [fetchUserVote, disabled]);

  const handleVote = async (value: 1 | -1) => {
    if (disabled || isPending) return;
    setIsPending(true);
    try {
      const result = await onVote(value);
      setUpVotes(result.upVoteCount);
      setDownVotes(result.downVoteCount);
      setUserVote(result.userVote);
    } finally {
      setIsPending(false);
    }
  };

  const score = upVotes - downVotes;

  return (
    <div className="inline-flex items-center gap-1 rounded-lg border border-gray-200 dark:border-zinc-800 bg-gray-50/50 dark:bg-zinc-900 px-1 py-0.5">
      <button
        type="button"
        onClick={() => handleVote(1)}
        disabled={disabled || isPending}
        title="Upvote"
        className={`p-1 rounded-md transition-all disabled:opacity-50 ${
          userVote === 1
            ? 'text-emerald-600 bg-emerald-50 dark:bg-emerald-950/50 dark:text-emerald-400'
            : 'text-gray-500 hover:text-emerald-600 hover:bg-gray-100 dark:hover:bg-zinc-800'
        }`}
      >
        <ArrowUp size={15} />
      </button>
      <span className="text-xs font-bold min-w-[1.5rem] text-center text-gray-800 dark:text-gray-200">
        {score}
      </span>
      <button
        type="button"
        onClick={() => handleVote(-1)}
        disabled={disabled || isPending}
        title="Downvote"
        className={`p-1 rounded-md transition-all disabled:opacity-50 ${
          userVote === -1
            ? 'text-rose-600 bg-rose-50 dark:bg-rose-950/50 dark:text-rose-400'
            : 'text-gray-500 hover:text-rose-600 hover:bg-gray-100 dark:hover:bg-zinc-800'
        }`}
      >
        <ArrowDown size={15} />
      </button>
    </div>
  );
};

export default VoteControl;
