import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import {
  ArrowLeft,
  Users,
  Shield,
  Globe,
  Lock,
  Settings,
  Trash2,
  Send,
  Loader2,
  ImagePlus,
  X,
  MessageCircle,
  LogOut,
  UserPlus,
  ThumbsUp,
  Share2,
  Check,
} from 'lucide-react';
import { useAuth } from '../../auth/hooks/useAuth';
import {
  getCommunityById,
  getCommunityMembers,
  getCommunityPosts,
  joinCommunity,
  leaveCommunity,
  createCommunityPost,
  deleteCommunityPost,
  updateCommunity,
  deleteCommunity,
  updateCommunityMemberRole,
  removeCommunityMember,
  type CommunityRole,
} from '../api/communitiesApi';
import { uploadQuestionImage, voteQuestion } from '../api/questionsApi';

const roleBadgeStyle = (role: CommunityRole | null) => {
  if (role === 'Admin') return 'bg-[#fef2f2] dark:bg-[#7f1d1d]/40 text-[#b91c1c] dark:text-[#fca5a5]';
  if (role === 'Moderator') return 'bg-[#eef2ff] dark:bg-[#312e81]/50 text-[#4338ca] dark:text-[#a5b4fc]';
  return 'bg-[#f1f5f9] dark:bg-[#222938] text-[#475569] dark:text-[#cbd5e1]';
};

export const CommunityGroupPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { user } = useAuth();

  const [activeTab, setActiveTab] = useState<'posts' | 'members' | 'settings'>('posts');
  const [postTitle, setPostTitle] = useState('');
  const [postContent, setPostContent] = useState('');
  const [postTags, setPostTags] = useState('');
  const [selectedImages, setSelectedImages] = useState<File[]>([]);
  const [isPosting, setIsPosting] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [likingId, setLikingId] = useState<string | null>(null);
  const [copiedId, setCopiedId] = useState<string | null>(null);

  const [editName, setEditName] = useState('');
  const [editDesc, setEditDesc] = useState('');
  const [editPublic, setEditPublic] = useState(true);
  const [settingsInit, setSettingsInit] = useState(false);

  const { data: community, isLoading, error } = useQuery({
    queryKey: ['community', id],
    queryFn: () => getCommunityById(id!),
    enabled: Boolean(id),
  });

  const { data: posts = [] } = useQuery({
    queryKey: ['community-posts', id],
    queryFn: () => getCommunityPosts(id!),
    enabled: Boolean(id) && Boolean(community),
  });

  const { data: members = [] } = useQuery({
    queryKey: ['community-members', id],
    queryFn: () => getCommunityMembers(id!),
    enabled: Boolean(id) && Boolean(community),
  });

  if (community && !settingsInit) {
    setEditName(community.name);
    setEditDesc(community.description);
    setEditPublic(community.isPublic);
    setSettingsInit(true);
  }

  const isAdmin = community?.myRole === 'Admin';
  const isMod = community?.myRole === 'Moderator';
  const isMember = Boolean(community?.isMember);

  const refreshAll = async () => {
    await queryClient.invalidateQueries({ queryKey: ['community', id] });
    await queryClient.invalidateQueries({ queryKey: ['community-posts', id] });
    await queryClient.invalidateQueries({ queryKey: ['community-members', id] });
    await queryClient.invalidateQueries({ queryKey: ['communities'] });
  };

  const handleJoin = async () => {
    if (!id) return;
    setActionError(null);
    try {
      await joinCommunity(id);
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to join community.');
    }
  };

  const handleLeave = async () => {
    if (!id) return;
    setActionError(null);
    try {
      await leaveCommunity(id);
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to leave community.');
    }
  };

  const handleCreatePost = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id || !postTitle.trim() || !postContent.trim()) return;
    setActionError(null);
    setIsPosting(true);
    try {
      const tags = postTags.split(',').map((t) => t.trim().toLowerCase()).filter(Boolean);
      const created = await createCommunityPost(id, {
        title: postTitle.trim(),
        content: postContent.trim(),
        tags,
      });
      if (selectedImages.length > 0 && created?.id) {
        for (const img of selectedImages) {
          await uploadQuestionImage(created.id, img);
        }
      }
      setPostTitle('');
      setPostContent('');
      setPostTags('');
      setSelectedImages([]);
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to post in this community.');
    } finally {
      setIsPosting(false);
    }
  };

  const canDeletePost = (authorId: string, authorRole: CommunityRole) => {
    if (!user) return false;
    if (authorId === user.id) return true;
    if (isAdmin) return true;
    if (isMod && authorRole === 'Member') return true;
    return false;
  };

  const handleDeletePost = async (postId: string) => {
    if (!id) return;
    setActionError(null);
    try {
      await deleteCommunityPost(id, postId);
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'You do not have permission to delete this post.');
    }
  };

  const handleLikePost = async (postId: string) => {
    if (likingId) return;
    setLikingId(postId);
    try {
      await voteQuestion(postId, 1);
      await queryClient.invalidateQueries({ queryKey: ['community-posts', id] });
    } catch (err) {
      console.error('Failed to like post', err);
    } finally {
      setLikingId(null);
    }
  };

  const handleSharePost = async (postId: string) => {
    const url = `${window.location.origin}/community/questions/${postId}`;
    try {
      await navigator.clipboard.writeText(url);
      setCopiedId(postId);
      window.setTimeout(() => setCopiedId((prev) => (prev === postId ? null : prev)), 2000);
    } catch {
      // Clipboard unavailable
    }
  };

  const handleRoleChange = async (targetUserId: string, role: CommunityRole) => {
    if (!id) return;
    setActionError(null);
    try {
      await updateCommunityMemberRole(id, targetUserId, role);
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to update role.');
    }
  };

  const handleRemoveMember = async (targetUserId: string) => {
    if (!id) return;
    setActionError(null);
    try {
      await removeCommunityMember(id, targetUserId);
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to remove member.');
    }
  };

  const handleSaveSettings = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id) return;
    setActionError(null);
    try {
      await updateCommunity(id, {
        name: editName.trim(),
        description: editDesc.trim(),
        isPublic: editPublic,
      });
      await refreshAll();
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to update community.');
    }
  };

  const handleDeleteCommunity = async () => {
    if (!id || !window.confirm('Delete this community and all its posts?')) return;
    try {
      await deleteCommunity(id);
      navigate('/community');
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setActionError(msg || 'Failed to delete community.');
    }
  };

  if (isLoading) {
    return (
      <div className="py-16 flex justify-center">
        <Loader2 className="animate-spin text-[#1564bf]" size={28} />
      </div>
    );
  }

  if (error || !community) {
    return (
      <div className="max-w-lg mx-auto py-16 text-center space-y-3">
        <h2 className="!text-lg !font-bold">Community unavailable</h2>
        <p className="text-sm text-[#6b7280]">You may not have access to this private community.</p>
        <button
          type="button"
          onClick={() => navigate('/community')}
          className="h-9 px-4 rounded-lg bg-[#1564bf] text-white text-xs font-semibold cursor-pointer"
        >
          Back to Communities
        </button>
      </div>
    );
  }

  return (
    <div className="max-w-4xl mx-auto text-left pb-12 space-y-5">
      <button
        type="button"
        onClick={() => navigate('/community')}
        className="inline-flex items-center gap-1.5 text-xs font-semibold text-[#6b7280] hover:text-[#111827] dark:hover:text-white cursor-pointer"
      >
        <ArrowLeft size={14} />
        <span>Back to Communities</span>
      </button>

      {/* Community Header */}
      <section className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] overflow-hidden">
        <div className="h-24 bg-gradient-to-r from-[#1e3a8a] via-[#1564bf] to-[#0284c7]" />
        <div className="p-5 sm:p-6 space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <div className="space-y-1">
              <div className="flex flex-wrap items-center gap-2">
                <h1 className="!text-2xl !font-bold !m-0 text-[#111827] dark:text-white">{community.name}</h1>
                <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-[#f3f4f6] dark:bg-[#222938] text-[11px] font-medium text-[#4b5563] dark:text-[#cbd5e1]">
                  {community.isPublic ? <Globe size={11} /> : <Lock size={11} />}
                  {community.isPublic ? 'Public' : 'Private'}
                </span>
                {community.myRole && (
                  <span className={`inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-[11px] font-bold ${roleBadgeStyle(community.myRole)}`}>
                    <Shield size={11} />
                    {community.myRole}
                  </span>
                )}
              </div>
              <p className="text-xs text-[#6b7280] dark:text-[#94a3b8]">c/{community.slug} · {community.memberCount} members · {community.postCount} posts</p>
              {community.description && (
                <p className="text-sm text-[#4b5563] dark:text-[#cbd5e1] pt-1">{community.description}</p>
              )}
            </div>

            <div className="shrink-0">
              {isMember ? (
                <button
                  type="button"
                  onClick={handleLeave}
                  className="inline-flex items-center gap-1.5 h-9 px-4 rounded-lg border border-[#e5e7eb] dark:border-[#334155] text-xs font-semibold text-[#374151] dark:text-[#e2e8f0] hover:bg-[#fee2e2] hover:text-[#b91c1c] cursor-pointer"
                >
                  <LogOut size={14} />
                  <span>Leave</span>
                </button>
              ) : (
                <button
                  type="button"
                  onClick={handleJoin}
                  className="inline-flex items-center gap-1.5 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white cursor-pointer"
                >
                  <UserPlus size={14} />
                  <span>Join Community</span>
                </button>
              )}
            </div>
          </div>

          <div className="flex items-center gap-1 border-t border-[#f1f3f5] dark:border-[#222938] pt-3">
            {(['posts', 'members'] as const).map((t) => (
              <button
                key={t}
                type="button"
                onClick={() => setActiveTab(t)}
                className={`px-3.5 py-2 rounded-lg text-xs font-semibold capitalize cursor-pointer ${
                  activeTab === t
                    ? 'bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] dark:text-[#60a5fa]'
                    : 'text-[#6b7280] dark:text-[#94a3b8] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738]'
                }`}
              >
                {t}
              </button>
            ))}
            {isAdmin && (
              <button
                type="button"
                onClick={() => setActiveTab('settings')}
                className={`inline-flex items-center gap-1.5 px-3.5 py-2 rounded-lg text-xs font-semibold cursor-pointer ${
                  activeTab === 'settings'
                    ? 'bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] dark:text-[#60a5fa]'
                    : 'text-[#6b7280] dark:text-[#94a3b8] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738]'
                }`}
              >
                <Settings size={13} />
                Settings
              </button>
            )}
          </div>
        </div>
      </section>

      {actionError && (
        <div role="alert" className="rounded-xl border border-[#fecaca] bg-[#fef2f2] px-4 py-2.5 text-xs font-medium text-[#b91c1c]">
          {actionError}
        </div>
      )}

      {activeTab === 'posts' && (
        <div className="space-y-4">
          {isMember ? (
            <form
              onSubmit={handleCreatePost}
              className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] p-4 space-y-3"
            >
              <input
                type="text"
                required
                value={postTitle}
                onChange={(e) => setPostTitle(e.target.value)}
                placeholder="Post title..."
                aria-label="Post title"
                className="w-full h-10 px-3.5 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-sm font-medium outline-none focus:border-[#1564bf]"
              />
              <textarea
                rows={3}
                required
                value={postContent}
                onChange={(e) => setPostContent(e.target.value)}
                placeholder={`Write your post in ${community.name} (won't appear on your profile)...`}
                aria-label="Post content"
                className="w-full px-3.5 py-2.5 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-sm outline-none resize-none focus:border-[#1564bf]"
              />
              <div className="flex flex-wrap items-center justify-between gap-2">
                <div className="flex items-center gap-2">
                  <label className="inline-flex items-center gap-1.5 h-8 px-3 rounded-full border border-[#e2e5ea] dark:border-[#2f384c] text-xs font-medium cursor-pointer hover:bg-[#f3f4f6] dark:hover:bg-[#1f2738]">
                    <ImagePlus size={14} className="text-[#1564bf]" />
                    <span>Image</span>
                    <input
                      type="file"
                      multiple
                      accept="image/png,image/jpeg,image/gif,image/webp"
                      onChange={(e) => {
                        const files = Array.from(e.target.files ?? []).filter((f) => f.type.startsWith('image/'));
                        setSelectedImages((prev) => [...prev, ...files]);
                        e.target.value = '';
                      }}
                      className="hidden"
                    />
                  </label>
                  <input
                    type="text"
                    value={postTags}
                    onChange={(e) => setPostTags(e.target.value)}
                    placeholder="Tags (comma-separated)"
                    className="h-8 px-3 rounded-full border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-xs outline-none focus:border-[#1564bf]"
                  />
                </div>
                <button
                  type="submit"
                  disabled={isPosting}
                  className="inline-flex items-center gap-1.5 h-8 px-4 rounded-full bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white cursor-pointer disabled:opacity-60"
                >
                  {isPosting ? <Loader2 size={13} className="animate-spin" /> : <Send size={13} />}
                  <span>Post</span>
                </button>
              </div>
              {selectedImages.length > 0 && (
                <div className="flex flex-wrap gap-2">
                  {selectedImages.map((f, idx) => (
                    <span key={`${f.name}-${idx}`} className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[#f3f4f6] dark:bg-[#222938] text-[11px]">
                      {f.name}
                      <button type="button" onClick={() => setSelectedImages((prev) => prev.filter((_, i) => i !== idx))}>
                        <X size={11} />
                      </button>
                    </span>
                  ))}
                </div>
              )}
            </form>
          ) : (
            <div className="rounded-xl border border-dashed border-[#cbd5e1] dark:border-[#334155] p-5 text-center text-xs text-[#6b7280]">
              Join this community to create posts.
            </div>
          )}

          {posts.length === 0 ? (
            <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] p-10 text-center text-sm text-[#6b7280]">
              No posts in this community yet.
            </div>
          ) : (
            <div className="space-y-3">
              {posts.map((post) => (
                <article
                  key={post.id}
                  className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] p-5 space-y-2.5"
                >
                  <div className="flex items-center justify-between gap-2">
                    <div className="flex items-center gap-2 text-xs">
                      <span className="font-semibold text-[#111827] dark:text-white">{post.authorName}</span>
                      <span className={`px-1.5 py-0.5 rounded text-[10px] font-bold ${roleBadgeStyle(post.authorRole)}`}>
                        {post.authorRole}
                      </span>
                      <span className="text-[#9ca3af]">{new Date(post.createdAt).toLocaleDateString()}</span>
                    </div>
                    {canDeletePost(post.authorId, post.authorRole) && (
                      <button
                        type="button"
                        onClick={() => handleDeletePost(post.id)}
                        className="inline-flex items-center gap-1 px-2 py-1 rounded text-[11px] font-semibold text-[#dc2626] hover:bg-[#fef2f2] cursor-pointer"
                      >
                        <Trash2 size={12} />
                        Delete
                      </button>
                    )}
                  </div>
                  <h3 className="text-[15px] font-semibold text-[#111827] dark:text-white">{post.title}</h3>
                  <p className="text-[13px] text-[#4b5563] dark:text-[#cbd5e1] whitespace-pre-line">{post.body}</p>
                  {post.images.length > 0 && (
                    <div className={`grid gap-1.5 ${post.images.length === 1 ? 'grid-cols-1' : 'grid-cols-2'}`}>
                      {post.images.map((url) => (
                        <img
                          key={url}
                          src={url}
                          alt={post.title}
                          className={`w-full rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] ${
                            post.images.length === 1
                              ? 'max-h-96 object-contain bg-[#f8fafc] dark:bg-[#111520]'
                              : 'h-48 object-cover'
                          }`}
                        />
                      ))}
                    </div>
                  )}
                  <div className="pt-2.5 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-2 text-xs font-medium text-[#6b7280] dark:text-[#94a3b8]">
                    <button
                      type="button"
                      disabled={likingId === post.id}
                      onClick={() => handleLikePost(post.id)}
                      className="flex-1 inline-flex items-center justify-center gap-1.5 h-8 rounded-lg hover:bg-[#f3f4f6] dark:hover:bg-[#1f2738] hover:text-[#1564bf] dark:hover:text-[#60a5fa] transition-colors cursor-pointer disabled:opacity-60 tabular-nums"
                    >
                      <ThumbsUp size={15} />
                      <span>Like ({post.upvoteCount})</span>
                    </button>
                    <button
                      type="button"
                      onClick={() => navigate(`/community/questions/${post.id}`)}
                      className="flex-1 inline-flex items-center justify-center gap-1.5 h-8 rounded-lg hover:bg-[#f3f4f6] dark:hover:bg-[#1f2738] hover:text-[#1564bf] dark:hover:text-[#60a5fa] transition-colors cursor-pointer tabular-nums"
                    >
                      <MessageCircle size={15} />
                      <span>{post.answerCount} {post.answerCount === 1 ? 'reply' : 'replies'}</span>
                    </button>
                    <button
                      type="button"
                      onClick={() => handleSharePost(post.id)}
                      className="flex-1 inline-flex items-center justify-center gap-1.5 h-8 rounded-lg hover:bg-[#f3f4f6] dark:hover:bg-[#1f2738] hover:text-[#111827] dark:hover:text-white transition-colors cursor-pointer"
                    >
                      {copiedId === post.id ? (
                        <Check size={15} className="text-[#059669]" />
                      ) : (
                        <Share2 size={15} />
                      )}
                      <span>{copiedId === post.id ? 'Copied' : 'Share'}</span>
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}
        </div>
      )}

      {activeTab === 'members' && (
        <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] divide-y divide-[#f1f3f5] dark:divide-[#222938]">
          {members.map((m) => {
            const canRemove =
              m.userId !== user?.id &&
              (isAdmin || (isMod && m.role === 'Member'));
            return (
              <div key={m.userId} className="p-4 flex flex-wrap items-center justify-between gap-3">
                <div className="flex items-center gap-3 min-w-0">
                  <div className="w-9 h-9 rounded-full bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] flex items-center justify-center font-semibold text-sm shrink-0">
                    {m.fullName.charAt(0).toUpperCase()}
                  </div>
                  <div className="min-w-0">
                    <div className="flex items-center gap-2">
                      <span className="text-sm font-semibold text-[#111827] dark:text-white truncate">{m.fullName}</span>
                      <span className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${roleBadgeStyle(m.role)}`}>
                        {m.role}
                      </span>
                    </div>
                    <p className="text-[11px] text-[#6b7280]">Joined {new Date(m.joinedAt).toLocaleDateString()}</p>
                  </div>
                </div>

                <div className="flex items-center gap-2">
                  {isAdmin && (
                    <select
                      value={m.role}
                      onChange={(e) => handleRoleChange(m.userId, e.target.value as CommunityRole)}
                      className="h-8 px-2 rounded-lg border border-[#e5e7eb] dark:border-[#334155] bg-transparent text-xs font-medium"
                    >
                      <option value="Member">Member</option>
                      <option value="Moderator">Moderator</option>
                      <option value="Admin">Admin</option>
                    </select>
                  )}
                  {canRemove && (
                    <button
                      type="button"
                      onClick={() => handleRemoveMember(m.userId)}
                      className="h-8 px-3 rounded-lg border border-[#fecaca] text-[#dc2626] hover:bg-[#fef2f2] text-xs font-semibold cursor-pointer"
                    >
                      Remove
                    </button>
                  )}
                </div>
              </div>
            );
          })}
          {members.length === 0 && (
            <div className="p-8 text-center text-xs text-[#6b7280] flex flex-col items-center gap-2">
              <Users size={22} />
              <span>No members yet.</span>
            </div>
          )}
        </div>
      )}

      {activeTab === 'settings' && isAdmin && (
        <form onSubmit={handleSaveSettings} className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white dark:bg-[#161b26] p-6 space-y-4">
          <div className="space-y-1">
            <label className="text-xs font-semibold text-[#6b7280]">Community Name</label>
            <input
              type="text"
              required
              value={editName}
              onChange={(e) => setEditName(e.target.value)}
              className="w-full h-10 px-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-transparent text-sm"
            />
          </div>
          <div className="space-y-1">
            <label className="text-xs font-semibold text-[#6b7280]">Description</label>
            <textarea
              rows={3}
              value={editDesc}
              onChange={(e) => setEditDesc(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-transparent text-sm"
            />
          </div>
          <label className="flex items-center gap-2 text-xs font-semibold cursor-pointer">
            <input
              type="checkbox"
              checked={editPublic}
              onChange={(e) => setEditPublic(e.target.checked)}
            />
            <span>Public community (anyone can discover and view posts)</span>
          </label>
          <div className="flex items-center justify-between pt-3 border-t border-[#f1f3f5] dark:border-[#222938]">
            <button
              type="button"
              onClick={handleDeleteCommunity}
              className="inline-flex items-center gap-1.5 h-9 px-3.5 rounded-lg border border-[#fecaca] text-[#dc2626] hover:bg-[#fef2f2] text-xs font-semibold cursor-pointer"
            >
              <Trash2 size={14} />
              Delete Community
            </button>
            <button
              type="submit"
              className="h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white cursor-pointer"
            >
              Save Changes
            </button>
          </div>
        </form>
      )}
    </div>
  );
};

export default CommunityGroupPage;
