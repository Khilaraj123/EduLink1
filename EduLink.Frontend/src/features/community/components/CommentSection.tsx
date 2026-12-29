import React, { useState, useEffect, useCallback } from 'react';
import { MessageSquare, Send, Trash2 } from 'lucide-react';
import { useAuth } from '../../auth/hooks/useAuth';
import { getCommentsByTarget, createComment, deleteComment } from '../api/commentsApi';
import type { Comment, VoteTargetType } from '../types/community.types';

interface CommentSectionProps {
  targetType: VoteTargetType;
  targetId: string;
}

export const CommentSection: React.FC<CommentSectionProps> = ({ targetType, targetId }) => {
  const { user } = useAuth();
  const [comments, setComments] = useState<Comment[]>([]);
  const [body, setBody] = useState('');
  const [isOpen, setIsOpen] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const loadComments = useCallback(async () => {
    setIsLoading(true);
    try {
      const data = await getCommentsByTarget(targetType, targetId);
      setComments(data);
    } finally {
      setIsLoading(false);
    }
  }, [targetType, targetId]);

  useEffect(() => {
    if (isOpen) {
      loadComments();
    }
  }, [isOpen, loadComments]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    const trimmed = body.trim();
    if (!trimmed || !user) return;
    setIsSubmitting(true);
    try {
      const created = await createComment({ targetType, targetId, body: trimmed });
      setComments((prev) => [...prev, created]);
      setBody('');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleDelete = async (id: string) => {
    await deleteComment(id);
    setComments((prev) => prev.filter((c) => c.id !== id));
  };

  return (
    <div className="pt-2 border-t border-gray-100 dark:border-zinc-800/70">
      <button
        type="button"
        onClick={() => setIsOpen((v) => !v)}
        className="inline-flex items-center gap-1.5 text-xs font-medium text-gray-500 hover:text-violet-600 dark:text-zinc-400 dark:hover:text-violet-400 transition-colors"
      >
        <MessageSquare size={13} />
        <span>
          {isOpen ? 'Hide comments' : 'Comments'}
          {comments.length > 0 ? ` (${comments.length})` : ''}
        </span>
      </button>

      {isOpen && (
        <div className="mt-3 space-y-2.5 pl-3 border-l-2 border-gray-100 dark:border-zinc-800">
          {isLoading ? (
            <p className="text-xs text-gray-400">Loading comments...</p>
          ) : comments.length === 0 ? (
            <p className="text-xs text-gray-400">No comments yet. Start a quick discussion below.</p>
          ) : (
            <ul className="space-y-2">
              {comments.map((comment) => (
                <li
                  key={comment.id}
                  className="text-xs text-gray-700 dark:text-zinc-300 bg-gray-50 dark:bg-zinc-800/60 rounded-lg px-3 py-2 flex items-start justify-between gap-2"
                >
                  <div>
                    <p className="whitespace-pre-wrap">{comment.body}</p>
                    <span className="text-[10px] text-gray-400 mt-1 block">
                      {new Date(comment.createdAt).toLocaleString()}
                    </span>
                  </div>
                  {user?.id === comment.authorId && (
                    <button
                      type="button"
                      onClick={() => handleDelete(comment.id)}
                      className="text-gray-400 hover:text-red-500 transition-colors shrink-0"
                      title="Delete comment"
                    >
                      <Trash2 size={12} />
                    </button>
                  )}
                </li>
              ))}
            </ul>
          )}

          {user && (
            <form onSubmit={handleSubmit} className="flex items-center gap-2">
              <input
                type="text"
                value={body}
                onChange={(e) => setBody(e.target.value)}
                placeholder="Add a comment..."
                maxLength={2000}
                className="flex-1 text-xs rounded-lg border border-gray-200 dark:border-zinc-700 bg-white dark:bg-zinc-900 px-3 py-1.5 text-gray-800 dark:text-gray-100 focus:outline-none focus:ring-1 focus:ring-violet-500"
              />
              <button
                type="submit"
                disabled={!body.trim() || isSubmitting}
                className="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-lg bg-violet-600 text-white text-xs font-semibold hover:bg-violet-700 disabled:opacity-50 transition-all"
              >
                <Send size={12} />
                Post
              </button>
            </form>
          )}
        </div>
      )}
    </div>
  );
};

export default CommentSection;
