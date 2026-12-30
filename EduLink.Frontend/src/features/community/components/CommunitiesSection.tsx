import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { Plus, Users, Lock, Globe, Shield, ArrowRight, X, Loader2 } from 'lucide-react';
import {
  getCommunities,
  createCommunity,
  joinCommunity,
  type CommunityRole,
} from '../api/communitiesApi';

const roleStyle = (role: CommunityRole) => {
  if (role === 'Admin') return 'bg-[#fef2f2] dark:bg-[#7f1d1d]/40 text-[#b91c1c] dark:text-[#fca5a5]';
  if (role === 'Moderator') return 'bg-[#eef2ff] dark:bg-[#312e81]/50 text-[#4338ca] dark:text-[#a5b4fc]';
  return 'bg-[#f1f5f9] dark:bg-[#222938] text-[#475569] dark:text-[#cbd5e1]';
};

export const CommunitiesSection: React.FC = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [isPublic, setIsPublic] = useState(true);
  const [isCreating, setIsCreating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const { data: communities = [], isLoading } = useQuery({
    queryKey: ['communities'],
    queryFn: getCommunities,
  });

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!name.trim()) return;
    setError(null);
    setIsCreating(true);
    try {
      const created = await createCommunity({
        name: name.trim(),
        description: description.trim(),
        isPublic,
      });
      await queryClient.invalidateQueries({ queryKey: ['communities'] });
      setName('');
      setDescription('');
      setIsPublic(true);
      setIsModalOpen(false);
      navigate(`/community/groups/${created.id}`);
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setError(msg || 'Failed to create community.');
    } finally {
      setIsCreating(false);
    }
  };

  const handleJoin = async (id: string) => {
    try {
      await joinCommunity(id);
      await queryClient.invalidateQueries({ queryKey: ['communities'] });
    } catch (err) {
      console.error('Failed to join community', err);
    }
  };

  return (
    <section className="space-y-3">
      <div className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <Users size={18} className="text-[#1564bf] dark:text-[#60a5fa]" />
          <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
            Communities &amp; Groups
          </h2>
        </div>

        <button
          type="button"
          onClick={() => setIsModalOpen(true)}
          className="inline-flex items-center gap-1.5 h-8 px-3.5 rounded-lg border border-[#e2e5ea] dark:border-[#334155] bg-white dark:bg-[#161b26] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] text-xs font-semibold text-[#111827] dark:text-[#f8fafc] cursor-pointer"
        >
          <Plus size={14} />
          <span>Create Community</span>
        </button>
      </div>

      {isLoading ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3 animate-pulse">
          {[0, 1, 2].map((i) => (
            <div key={i} className="h-28 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26]" />
          ))}
        </div>
      ) : communities.length === 0 ? (
        <div className="rounded-xl border border-dashed border-[#d1d5db] dark:border-[#334155] bg-white dark:bg-[#161b26] p-6 text-center text-xs text-[#6b7280]">
          No communities yet. Create the first one to start a group!
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
          {communities.map((c) => (
            <article
              key={c.id}
              className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] p-4 flex flex-col justify-between gap-3 transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
            >
              <div className="space-y-1.5">
                <div className="flex items-start justify-between gap-2">
                  <button
                    type="button"
                    onClick={() => navigate(`/community/groups/${c.id}`)}
                    className="text-sm font-bold text-[#111827] dark:text-white hover:text-[#1564bf] text-left truncate cursor-pointer"
                  >
                    {c.name}
                  </button>
                  <span className="inline-flex items-center gap-1 px-1.5 py-0.5 rounded bg-[#f3f4f6] dark:bg-[#222938] text-[10px] font-medium text-[#6b7280] shrink-0">
                    {c.isPublic ? <Globe size={10} /> : <Lock size={10} />}
                    {c.isPublic ? 'Public' : 'Private'}
                  </span>
                </div>
                <p className="text-[11px] text-[#6b7280]">c/{c.slug} · {c.memberCount} members · {c.postCount} posts</p>
                {c.description && (
                  <p className="text-xs text-[#4b5563] dark:text-[#cbd5e1] line-clamp-2">{c.description}</p>
                )}
              </div>

              <div className="pt-2 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-2">
                {c.myRole ? (
                  <span className={`inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[10px] font-bold ${roleStyle(c.myRole)}`}>
                    <Shield size={10} />
                    {c.myRole}
                  </span>
                ) : (
                  <span className="text-[11px] text-[#9ca3af]">Not joined</span>
                )}

                {c.isMember ? (
                  <button
                    type="button"
                    onClick={() => navigate(`/community/groups/${c.id}`)}
                    className="inline-flex items-center gap-1 h-7 px-3 rounded-lg bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1564bf] dark:text-[#60a5fa] text-xs font-semibold cursor-pointer"
                  >
                    Open
                    <ArrowRight size={12} />
                  </button>
                ) : (
                  <button
                    type="button"
                    onClick={() => handleJoin(c.id)}
                    className="h-7 px-3 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-white text-xs font-semibold cursor-pointer"
                  >
                    Join
                  </button>
                )}
              </div>
            </article>
          ))}
        </div>
      )}

      {isModalOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-xs">
          <div className="w-full max-w-md rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] p-6 space-y-4">
            <div className="flex items-center justify-between">
              <h3 className="!text-base !font-bold !m-0">Create Community</h3>
              <button type="button" onClick={() => setIsModalOpen(false)} className="text-[#6b7280] hover:text-[#111827] cursor-pointer">
                <X size={18} />
              </button>
            </div>
            <form onSubmit={handleCreate} className="space-y-3">
              <div>
                <label className="block text-xs font-semibold text-[#6b7280] mb-1">Name</label>
                <input
                  type="text"
                  required
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  placeholder="e.g. React Developers"
                  className="w-full h-10 px-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-transparent text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[#6b7280] mb-1">Description</label>
                <textarea
                  rows={3}
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  placeholder="What is this community about?"
                  className="w-full px-3 py-2 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-transparent text-sm"
                />
              </div>
              <label className="flex items-center gap-2 text-xs font-semibold cursor-pointer">
                <input
                  type="checkbox"
                  checked={isPublic}
                  onChange={(e) => setIsPublic(e.target.checked)}
                />
                <span>Public community (anyone can view and join)</span>
              </label>
              {error && (
                <p role="alert" className="text-xs text-[#dc2626]">{error}</p>
              )}
              <div className="flex justify-end gap-2 pt-2">
                <button
                  type="button"
                  onClick={() => setIsModalOpen(false)}
                  className="h-9 px-3.5 rounded-lg text-xs font-medium text-[#6b7280] hover:bg-[#f3f4f6] cursor-pointer"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={isCreating}
                  className="inline-flex items-center gap-1.5 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-white text-xs font-semibold cursor-pointer disabled:opacity-60"
                >
                  {isCreating && <Loader2 size={13} className="animate-spin" />}
                  <span>Create</span>
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </section>
  );
};

export default CommunitiesSection;
