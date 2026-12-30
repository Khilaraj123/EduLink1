import React, { useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  BookOpen,
  School,
  Send,
  ThumbsUp,
  Loader2,
  Users,
  Compass,
  ArrowRight,
  MessageCircle,
  ChevronRight,
  Tag,
  Share2,
  Check,
  CheckCircle2,
  Sparkles,
  ImagePlus,
  X,
  Search,
  UserPlus,
  UserCheck,
  Lock,
  Globe,
  BadgeCheck,
} from 'lucide-react';
import { useQuery, useInfiniteQuery, useQueryClient } from '@tanstack/react-query';
import { useCourses } from '../../courses/hooks/useCourses';
import { useClassrooms } from '../../classrooms/hooks/useClassrooms';
import { useQuestions } from '../../community/hooks/useQuestions';
import { uploadQuestionImage } from '../../community/api/questionsApi';
import { useAuth } from '../../auth/hooks/useAuth';
import {
  getFeedPage,
  upvoteFeedQuestion,
  getPeopleDirectory,
  followUser,
  unfollowUser,
  type FeedItem,
  type FeedTab,
} from '../api/feedApi';

const postComposerSchema = z.object({
  title: z.string().min(5, 'Title must be at least 5 characters').max(150, 'Title is too long'),
  content: z.string().min(10, 'Details must be at least 10 characters'),
  tags: z.string().optional(),
});

type PostComposerForm = z.infer<typeof postComposerSchema>;

const formatRelativeTime = (iso: string): string => {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return '—';
  const diffSec = Math.floor((Date.now() - date.getTime()) / 1000);
  if (diffSec < 60) return 'Just now';
  if (diffSec < 3600) return `${Math.floor(diffSec / 60)}m`;
  if (diffSec < 86400) return `${Math.floor(diffSec / 3600)}h`;
  if (diffSec < 604800) return `${Math.floor(diffSec / 86400)}d`;
  return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric' });
};

const getInitial = (name?: string): string => (name?.trim()?.charAt(0) || 'U').toUpperCase();

export const HomePage: React.FC = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { user } = useAuth();
  const { courses, studentDashboard } = useCourses();
  const { classrooms } = useClassrooms();
  const { questions, createQuestion } = useQuestions();

  const [activeTab, setActiveTab] = useState<FeedTab>('all');
  const [composerExpanded, setComposerExpanded] = useState(false);
  const [composerError, setComposerError] = useState<string | null>(null);
  const [selectedImages, setSelectedImages] = useState<File[]>([]);
  const [imagePreviews, setImagePreviews] = useState<string[]>([]);
  const [copiedId, setCopiedId] = useState<string | null>(null);

  const handleImagePick = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(e.target.files ?? []).filter((f) => f.type.startsWith('image/'));
    if (files.length === 0) return;
    setSelectedImages((prev) => [...prev, ...files]);
    setImagePreviews((prev) => [...prev, ...files.map((f) => URL.createObjectURL(f))]);
    setComposerExpanded(true);
    e.target.value = '';
  };

  const removeSelectedImage = (index: number) => {
    URL.revokeObjectURL(imagePreviews[index]);
    setSelectedImages((prev) => prev.filter((_, i) => i !== index));
    setImagePreviews((prev) => prev.filter((_, i) => i !== index));
  };

  const clearSelectedImages = () => {
    imagePreviews.forEach((url) => URL.revokeObjectURL(url));
    setSelectedImages([]);
    setImagePreviews([]);
  };
  const [votingId, setVotingId] = useState<string | null>(null);
  const [peopleSearch, setPeopleSearch] = useState('');
  const [togglingFollowId, setTogglingFollowId] = useState<string | null>(null);
  const sentinelRef = useRef<HTMLDivElement | null>(null);

  const isTeacher = user?.role?.toLowerCase() === 'instructor';
  const userInitial = getInitial(user?.name);

  const {
    data,
    isLoading,
    isError,
    fetchNextPage,
    hasNextPage,
    isFetchingNextPage,
    refetch,
  } = useInfiniteQuery({
    queryKey: ['home-feed', activeTab],
    queryFn: ({ pageParam }) => getFeedPage({ cursor: pageParam, limit: 8, tab: activeTab }),
    initialPageParam: null as string | null,
    getNextPageParam: (lastPage) => (lastPage.hasMore ? lastPage.nextCursor : undefined),
    enabled: activeTab !== 'people',
  });

  const {
    data: people = [],
    isLoading: peopleLoading,
    refetch: refetchPeople,
  } = useQuery({
    queryKey: ['people-directory', peopleSearch],
    queryFn: () => getPeopleDirectory(peopleSearch),
    enabled: activeTab === 'people',
  });

  const handleToggleFollow = async (personId: string, currentlyFollowing: boolean) => {
    setTogglingFollowId(personId);
    try {
      if (currentlyFollowing) {
        await unfollowUser(personId);
      } else {
        await followUser(personId);
      }
      await refetchPeople();
    } catch (err) {
      console.error('Failed to update follow status', err);
    } finally {
      setTogglingFollowId(null);
    }
  };

  // Infinite scroll using IntersectionObserver
  useEffect(() => {
    const el = sentinelRef.current;
    if (!el || !hasNextPage || isFetchingNextPage) return;

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries[0]?.isIntersecting && hasNextPage && !isFetchingNextPage) {
          fetchNextPage();
        }
      },
      { rootMargin: '200px' }
    );

    observer.observe(el);
    return () => observer.disconnect();
  }, [fetchNextPage, hasNextPage, isFetchingNextPage]);

  const feedItems = useMemo<FeedItem[]>(() => {
    if (!data?.pages) return [];
    const seen = new Set<string>();
    const merged: FeedItem[] = [];
    for (const page of data.pages) {
      for (const item of page.items) {
        if (!seen.has(item.id)) {
          seen.add(item.id);
          merged.push(item);
        }
      }
    }
    return merged;
  }, [data]);

  const counts = data?.pages?.[0]?.counts ?? {
    all: 0,
    questions: 0,
    courses: 0,
    classrooms: 0,
  };

  const myCoursesCount = useMemo(() => {
    if (!user?.id) return 0;
    if (isTeacher) {
      return courses.filter((c) => c.instructorId === user.id).length;
    }
    return studentDashboard?.enrollments?.length ?? 0;
  }, [courses, isTeacher, studentDashboard?.enrollments, user]);

  const myClassrooms = useMemo(() => {
    if (!user?.id) return [];
    if (isTeacher) {
      return classrooms.filter((c) => c.instructorId === user.id);
    }
    return classrooms;
  }, [classrooms, isTeacher, user]);

  const myPostsCount = useMemo(() => {
    if (!user?.id) return 0;
    return questions.filter((q) => q.authorId === user.id).length;
  }, [questions, user]);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<PostComposerForm>({
    resolver: zodResolver(postComposerSchema),
    defaultValues: { title: '', content: '', tags: '' },
  });

  const handlePostSubmit = async (form: PostComposerForm) => {
    setComposerError(null);
    try {
      const tagArray = form.tags
        ? form.tags.split(',').map((t) => t.trim().toLowerCase()).filter(Boolean)
        : [];

      const created = await createQuestion({
        userId: user?.id || '',
        title: form.title,
        content: form.content,
        scope: 'Global',
        tags: tagArray,
      });

      if (selectedImages.length > 0 && created?.id) {
        for (const img of selectedImages) {
          await uploadQuestionImage(created.id, img);
        }
      }

      reset();
      clearSelectedImages();
      setComposerExpanded(false);
      await queryClient.invalidateQueries({ queryKey: ['home-feed'] });
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      setComposerError(axiosErr.response?.data?.message || 'Failed to publish post.');
    }
  };

  const handleUpvote = async (questionId: string) => {
    if (votingId) return;
    setVotingId(questionId);
    try {
      await upvoteFeedQuestion(questionId);
      await queryClient.invalidateQueries({ queryKey: ['home-feed'] });
    } catch (err) {
      console.error('Failed to upvote', err);
    } finally {
      setVotingId(null);
    }
  };

  const handleShare = async (itemId: string, path: string) => {
    const url = `${window.location.origin}${path}`;
    try {
      await navigator.clipboard.writeText(url);
      setCopiedId(itemId);
      window.setTimeout(() => setCopiedId((prev) => (prev === itemId ? null : prev)), 2000);
    } catch {
      // Fallback ignored silently if clipboard is unavailable
    }
  };

  const tabs: { id: FeedTab; label: string; count: number }[] = [
    { id: 'all', label: 'For You', count: counts.all },
    { id: 'questions', label: 'Posts', count: counts.questions },
    { id: 'courses', label: 'Courses', count: counts.courses },
    { id: 'classrooms', label: 'Classrooms', count: counts.classrooms },
    { id: 'people', label: 'People', count: people.length },
  ];

  return (
    <div className="max-w-6xl mx-auto text-left pb-12">
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        {/* Main Social Feed Stream */}
        <div className="lg:col-span-8 space-y-4 min-w-0">
          {/* Post Composer */}
          <section
            aria-label="Create a post"
            className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-4 shadow-xs"
          >
            <form onSubmit={handleSubmit(handlePostSubmit)} className="space-y-3">
              <div className="flex items-start gap-3">
                <div className="w-10 h-10 rounded-full bg-gradient-to-br from-[#1564bf] to-[#4f46e5] flex items-center justify-center text-white font-semibold text-sm shrink-0 select-none">
                  {userInitial}
                </div>
                <div className="flex-1 min-w-0 space-y-2.5">
                  <input
                    type="text"
                    placeholder={`Share a question or idea, ${user?.name?.split(' ')[0] || 'there'}...`}
                    onFocus={() => setComposerExpanded(true)}
                    className="w-full h-10 px-4 rounded-full border border-[#e2e5ea] dark:border-[#2f384c] bg-[#f4f6f8] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#6b7280] dark:placeholder-[#64748b] outline-none transition-colors focus:bg-[#ffffff] dark:focus:bg-[#161b26] focus:border-[#1564bf]"
                    {...register('title')}
                  />
                  {errors.title && (
                    <p className="text-xs text-[#dc2626] dark:text-[#f87171] px-2">{errors.title.message}</p>
                  )}

                  {(composerExpanded || errors.content || errors.tags) && (
                    <div className="space-y-2.5 pt-1">
                      <textarea
                        rows={3}
                        placeholder="Write your thoughts, code snippets, or details..."
                        className="w-full px-3.5 py-2.5 rounded-xl border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none resize-none transition-colors focus:bg-[#ffffff] dark:focus:bg-[#161b26] focus:border-[#1564bf]"
                        {...register('content')}
                      />
                      {errors.content && (
                        <p className="text-xs text-[#dc2626] dark:text-[#f87171]">{errors.content.message}</p>
                      )}

                      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2.5">
                        <div className="flex items-center gap-2 flex-1 min-w-0">
                          <label className="inline-flex items-center gap-1.5 h-8 px-3 rounded-full border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] hover:bg-[#eff6ff] dark:hover:bg-[#1e3a5f]/40 hover:border-[#93c5fd] text-xs font-medium text-[#374151] dark:text-[#e2e8f0] cursor-pointer shrink-0 transition-colors">
                            <ImagePlus size={14} className="text-[#1564bf] dark:text-[#60a5fa]" />
                            <span>Image</span>
                            <input
                              type="file"
                              multiple
                              accept="image/png,image/jpeg,image/gif,image/webp"
                              onChange={handleImagePick}
                              className="hidden"
                            />
                          </label>
                          <div className="relative flex-1 sm:max-w-[220px]">
                            <Tag
                              size={13}
                              className="absolute left-3 top-1/2 -translate-y-1/2 text-[#9ca3af] pointer-events-none"
                            />
                            <input
                              type="text"
                              placeholder="Tags (comma-separated)"
                              className="w-full h-8 pl-8 pr-3 rounded-full border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-xs text-[#374151] dark:text-[#e2e8f0] placeholder-[#9ca3af] outline-none focus:border-[#1564bf]"
                              {...register('tags')}
                            />
                          </div>
                        </div>

                        <div className="flex items-center justify-end gap-2">
                          <button
                            type="button"
                            onClick={() => {
                              reset();
                              clearSelectedImages();
                              setComposerExpanded(false);
                              setComposerError(null);
                            }}
                            className="h-8 px-3 rounded-full text-xs font-medium text-[#6b7280] dark:text-[#94a3b8] hover:bg-[#f3f4f6] dark:hover:bg-[#242c3d] cursor-pointer"
                          >
                            Cancel
                          </button>
                          <button
                            type="submit"
                            disabled={isSubmitting}
                            className="inline-flex items-center gap-1.5 h-8 px-4 rounded-full bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white cursor-pointer disabled:opacity-60"
                          >
                            {isSubmitting ? <Loader2 className="animate-spin" size={13} /> : <Send size={13} />}
                            <span>Post</span>
                          </button>
                        </div>
                      </div>

                      {imagePreviews.length > 0 && (
                        <div className="flex flex-wrap gap-2 pt-1">
                          {imagePreviews.map((url, idx) => (
                            <div
                              key={url}
                              className="relative w-20 h-20 rounded-xl overflow-hidden border border-[#e2e5ea] dark:border-[#2f384c] bg-[#f4f6f8] dark:bg-[#111520]"
                            >
                              <img src={url} alt={`Preview ${idx + 1}`} className="w-full h-full object-cover" />
                              <button
                                type="button"
                                onClick={() => removeSelectedImage(idx)}
                                aria-label="Remove image"
                                className="absolute top-1 right-1 w-5 h-5 rounded-full bg-black/70 text-white flex items-center justify-center hover:bg-black cursor-pointer"
                              >
                                <X size={11} />
                              </button>
                            </div>
                          ))}
                        </div>
                      )}
                    </div>
                  )}

                  {composerError && (
                    <div
                      role="alert"
                      className="rounded-xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 px-3 py-2 text-xs text-[#b91c1c] dark:text-[#fca5a5]"
                    >
                      {composerError}
                    </div>
                  )}
                </div>
              </div>
            </form>
          </section>

          {/* Feed Tabs */}
          <nav
            aria-label="Filter feed"
            className="flex items-center gap-1 rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] px-2 py-1.5 overflow-x-auto"
          >
            {tabs.map((tab) => {
              const isActive = activeTab === tab.id;
              return (
                <button
                  key={tab.id}
                  type="button"
                  onClick={() => setActiveTab(tab.id)}
                  className={`flex items-center gap-1.5 px-3.5 py-2 rounded-xl text-[13px] font-semibold whitespace-nowrap transition-colors cursor-pointer ${
                    isActive
                      ? 'bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] dark:text-[#60a5fa]'
                      : 'text-[#6b7280] dark:text-[#94a3b8] hover:bg-[#f9fafb] dark:hover:bg-[#1e2638]'
                  }`}
                >
                  <span>{tab.label}</span>
                </button>
              );
            })}
          </nav>

          {/* People Directory Tab vs Feed Posts */}
          {activeTab === 'people' ? (
            <div className="space-y-4">
              <div className="relative">
                <Search
                  size={15}
                  className="absolute left-3.5 top-1/2 -translate-y-1/2 text-[#9ca3af] pointer-events-none"
                />
                <input
                  type="text"
                  value={peopleSearch}
                  onChange={(e) => setPeopleSearch(e.target.value)}
                  placeholder="Search students and instructors..."
                  className="w-full h-10 pl-10 pr-4 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] outline-none focus:border-[#1564bf]"
                />
              </div>

              {peopleLoading ? (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 animate-pulse">
                  {[0, 1, 2, 3].map((i) => (
                    <div
                      key={i}
                      className="h-32 rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-4"
                    />
                  ))}
                </div>
              ) : people.length === 0 ? (
                <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-10 text-center">
                  <Users className="mx-auto text-[#9ca3af] mb-2" size={26} />
                  <p className="text-sm font-medium text-[#374151] dark:text-[#cbd5e1]">
                    No people found.
                  </p>
                </div>
              ) : (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                  {people.map((person) => (
                    <article
                      key={person.id}
                      className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-4 flex flex-col justify-between gap-3 transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
                    >
                      <div className="flex items-start gap-3">
                        <button
                          type="button"
                          onClick={() => navigate(`/profile/${person.id}`)}
                          className="w-11 h-11 rounded-full bg-gradient-to-br from-[#1564bf] to-[#4f46e5] text-white font-semibold text-sm flex items-center justify-center shrink-0 overflow-hidden cursor-pointer"
                        >
                          {person.avatarUrl ? (
                            <img
                              src={person.avatarUrl}
                              alt={person.fullName}
                              className="w-full h-full object-cover"
                            />
                          ) : (
                            getInitial(person.fullName)
                          )}
                        </button>

                        <div className="flex-1 min-w-0 space-y-1">
                          <div className="flex items-center gap-1.5 min-w-0">
                            <button
                              type="button"
                              onClick={() => navigate(`/profile/${person.id}`)}
                              className="text-sm font-semibold text-[#111827] dark:text-[#f8fafc] hover:text-[#1564bf] dark:hover:text-[#60a5fa] truncate cursor-pointer"
                            >
                              {person.fullName}
                            </button>
                            {person.isVerified && (
                              <BadgeCheck size={14} className="text-[#1564bf] shrink-0" />
                            )}
                          </div>

                          <div className="flex flex-wrap items-center gap-1.5">
                            <span
                              className={`px-2 py-0.5 rounded-full text-[10px] font-semibold ${
                                person.role === 'Instructor'
                                  ? 'bg-[#eef2ff] dark:bg-[#312e81]/50 text-[#4338ca] dark:text-[#a5b4fc]'
                                  : 'bg-[#f1f5f9] dark:bg-[#222938] text-[#475569] dark:text-[#cbd5e1]'
                              }`}
                            >
                              {person.role}
                            </span>
                            <span
                              className={`inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[10px] font-medium ${
                                person.isPublic
                                  ? 'bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7]'
                                  : 'bg-[#f3f4f6] dark:bg-[#272f42] text-[#6b7280] dark:text-[#94a3b8]'
                              }`}
                            >
                              {person.isPublic ? <Globe size={10} /> : <Lock size={10} />}
                              {person.isPublic ? 'Public' : 'Private'}
                            </span>
                          </div>

                          {person.isPublic && person.headline && (
                            <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] line-clamp-1">
                              {person.headline}
                            </p>
                          )}
                        </div>
                      </div>

                      <div className="pt-2.5 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-2">
                        <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
                          <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">
                            {person.followerCount}
                          </strong>{' '}
                          {person.followerCount === 1 ? 'follower' : 'followers'}
                        </span>

                        {person.isSelf ? (
                          <button
                            type="button"
                            onClick={() => navigate('/profile/me')}
                            className="h-8 px-3 rounded-lg border border-[#e5e7eb] dark:border-[#334155] text-xs font-semibold text-[#374151] dark:text-[#e2e8f0] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] cursor-pointer"
                          >
                            View yours
                          </button>
                        ) : (
                          <button
                            type="button"
                            disabled={togglingFollowId === person.id}
                            onClick={() => handleToggleFollow(person.id, person.isFollowing)}
                            className={`inline-flex items-center gap-1.5 h-8 px-3.5 rounded-lg text-xs font-semibold transition-colors cursor-pointer disabled:opacity-60 ${
                              person.isFollowing
                                ? 'border border-[#e5e7eb] dark:border-[#334155] bg-[#f8fafc] dark:bg-[#1f2738] text-[#374151] dark:text-[#e2e8f0] hover:bg-[#fee2e2] hover:text-[#b91c1c] hover:border-[#fecaca]'
                                : 'bg-[#1564bf] hover:bg-[#1153a1] text-white'
                            }`}
                          >
                            {person.isFollowing ? <UserCheck size={13} /> : <UserPlus size={13} />}
                            <span>{person.isFollowing ? 'Following' : 'Follow'}</span>
                          </button>
                        )}
                      </div>
                    </article>
                  ))}
                </div>
              )}
            </div>
          ) : isLoading ? (
            <div className="space-y-4 animate-pulse" aria-busy="true" aria-label="Loading feed">
              {[0, 1, 2].map((i) => (
                <div
                  key={i}
                  className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 space-y-3"
                >
                  <div className="flex items-center gap-3">
                    <div className="w-10 h-10 rounded-full bg-[#e5e7eb] dark:bg-[#262d3d]" />
                    <div className="space-y-1.5 flex-1">
                      <div className="h-3.5 w-32 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
                      <div className="h-3 w-20 rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
                    </div>
                  </div>
                  <div className="h-4 w-3/4 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
                  <div className="h-4 w-full rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
                </div>
              ))}
            </div>
          ) : isError ? (
            <div className="rounded-2xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/30 p-8 text-center space-y-3">
              <p className="text-sm font-medium text-[#b91c1c] dark:text-[#fca5a5]">
                Couldn&apos;t load your feed right now.
              </p>
              <button
                type="button"
                onClick={() => refetch()}
                className="h-8 px-4 rounded-full bg-[#1564bf] text-white text-xs font-semibold cursor-pointer"
              >
                Retry
              </button>
            </div>
          ) : feedItems.length === 0 ? (
            <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-12 text-center">
              <Sparkles className="mx-auto text-[#9ca3af] dark:text-[#64748b] mb-3" size={28} />
              <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                Your feed is quiet
              </h2>
              <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
                Publish a post or explore courses to see updates here.
              </p>
              <button
                type="button"
                onClick={() => navigate('/courses')}
                className="mt-4 inline-flex items-center gap-1.5 h-9 px-4 rounded-full bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-white cursor-pointer"
              >
                Explore Courses
                <ArrowRight size={14} />
              </button>
            </div>
          ) : (
            <div className="space-y-4">
              {feedItems.map((item) => {
                if (item.type === 'community_post') {
                  const cp = item.data;
                  const postPath = `/community/questions/${cp.id}`;
                  const groupPath = `/community/groups/${cp.communityId}`;
                  return (
                    <article
                      key={item.id}
                      className="rounded-2xl border border-[#a7f3d0] dark:border-[#065f46]/70 border-l-4 border-l-[#059669] dark:border-l-[#34d399] bg-[#ffffff] dark:bg-[#161b26] overflow-hidden transition-colors hover:border-[#6ee7b7] dark:hover:border-[#10b981]"
                    >
                      {/* Distinct Emerald Group Strip */}
                      <div className="px-4 py-2 bg-[#ecfdf5] dark:bg-[#064e3b]/40 border-b border-[#d1fae5] dark:border-[#065f46]/60 flex items-center justify-between gap-2">
                        <button
                          type="button"
                          onClick={() => navigate(groupPath)}
                          className="inline-flex items-center gap-1.5 text-xs font-bold text-[#047857] dark:text-[#6ee7b7] hover:underline cursor-pointer truncate"
                        >
                          <Users size={13} />
                          <span className="truncate">{cp.communityName}</span>
                          <span className="font-mono font-medium opacity-75">c/{cp.communitySlug}</span>
                        </button>
                        <span className="px-2 py-0.5 rounded-full bg-[#059669] text-white text-[10px] font-bold uppercase tracking-wider shrink-0">
                          Group Post
                        </span>
                      </div>

                      <div className="p-4 sm:p-5 space-y-2.5">
                        <div className="flex items-center gap-2 text-xs">
                          <span className="font-semibold text-[#111827] dark:text-[#f8fafc]">{cp.authorName}</span>
                          <span className="text-[#9ca3af]">·</span>
                          <span className="text-[#6b7280] dark:text-[#94a3b8] tabular-nums">{formatRelativeTime(cp.createdAt)}</span>
                        </div>

                        <button
                          type="button"
                          onClick={() => navigate(postPath)}
                          className="block w-full text-left space-y-1 cursor-pointer group"
                        >
                          <h3 className="text-[16px] font-bold text-[#111827] dark:text-[#f8fafc] group-hover:text-[#059669] dark:group-hover:text-[#34d399] transition-colors leading-snug">
                            {cp.title}
                          </h3>
                          <p className="text-[13.5px] text-[#4b5563] dark:text-[#cbd5e1] line-clamp-3 whitespace-pre-line">
                            {cp.body}
                          </p>
                        </button>

                        {cp.images && cp.images.length > 0 && (
                          <div className={`grid gap-1.5 ${cp.images.length === 1 ? 'grid-cols-1' : 'grid-cols-2'}`}>
                            {cp.images.map((url) => (
                              <img
                                key={url}
                                src={url}
                                alt={cp.title}
                                className={`w-full rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] ${
                                  cp.images!.length === 1
                                    ? 'max-h-80 object-contain bg-[#f8fafc] dark:bg-[#111520]'
                                    : 'h-40 object-cover'
                                }`}
                              />
                            ))}
                          </div>
                        )}

                        <div className="pt-2.5 border-t border-[#ecfdf5] dark:border-[#222938] flex items-center justify-between gap-2 text-xs font-medium text-[#6b7280] dark:text-[#94a3b8]">
                          <div className="flex items-center gap-4">
                            <button
                              type="button"
                              disabled={votingId === cp.id}
                              onClick={() => handleUpvote(cp.id)}
                              className="inline-flex items-center gap-1.5 hover:text-[#059669] cursor-pointer disabled:opacity-60 tabular-nums"
                            >
                              <ThumbsUp size={14} />
                              <span>{cp.upvoteCount}</span>
                            </button>
                            <button
                              type="button"
                              onClick={() => navigate(postPath)}
                              className="inline-flex items-center gap-1.5 hover:text-[#059669] cursor-pointer tabular-nums"
                            >
                              <MessageCircle size={14} />
                              <span>{cp.answerCount} {cp.answerCount === 1 ? 'reply' : 'replies'}</span>
                            </button>
                            <button
                              type="button"
                              onClick={() => handleShare(item.id, postPath)}
                              className="inline-flex items-center gap-1.5 hover:text-[#111827] dark:hover:text-white cursor-pointer"
                            >
                              {copiedId === item.id ? <Check size={14} className="text-[#059669]" /> : <Share2 size={14} />}
                              <span>{copiedId === item.id ? 'Copied' : 'Share'}</span>
                            </button>
                          </div>

                          <button
                            type="button"
                            onClick={() => navigate(groupPath)}
                            className="inline-flex items-center gap-1 text-[#047857] dark:text-[#34d399] font-semibold hover:underline cursor-pointer"
                          >
                            Open Group
                            <ArrowRight size={13} />
                          </button>
                        </div>
                      </div>
                    </article>
                  );
                }

                if (item.type === 'question') {
                  const q = item.data;
                  const path = `/community/questions/${q.id}`;
                  return (
                    <article
                      key={item.id}
                      className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] border-l-4 border-l-[#0284c7] dark:border-l-[#38bdf8] bg-[#ffffff] dark:bg-[#161b26] p-4 sm:p-5 transition-colors hover:border-[#bae6fd] dark:hover:border-[#0369a1]"
                    >
                      <div className="flex gap-3.5 items-start">
                        {/* Left Vertical Vote Rail */}
                        <div className="flex flex-col items-center shrink-0 pt-0.5">
                          <button
                            type="button"
                            disabled={votingId === q.id}
                            onClick={() => handleUpvote(q.id)}
                            aria-label="Upvote question"
                            className="w-11 py-1.5 rounded-xl border border-[#e0f2fe] dark:border-[#0c4a6e] bg-[#f0f9ff] dark:bg-[#082f49]/60 hover:bg-[#e0f2fe] dark:hover:bg-[#0c4a6e] text-[#0284c7] dark:text-[#38bdf8] flex flex-col items-center gap-0.5 transition-colors cursor-pointer disabled:opacity-60 tabular-nums"
                          >
                            <ThumbsUp size={14} />
                            <span className="text-xs font-bold leading-none">{q.upvoteCount}</span>
                          </button>
                        </div>

                        {/* Thread Body */}
                        <div className="flex-1 min-w-0 space-y-2">
                          <div className="flex flex-wrap items-center justify-between gap-2">
                            <div className="flex items-center gap-2 min-w-0">
                              <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-md bg-[#e0f2fe] dark:bg-[#0c4a6e]/60 text-[#0369a1] dark:text-[#7dd3fc] text-[10px] font-bold uppercase tracking-wider shrink-0">
                                <MessageCircle size={11} />
                                Q&amp;A
                              </span>
                              <span className="text-xs font-semibold text-[#111827] dark:text-[#f8fafc] truncate">
                                {q.authorName}
                              </span>
                              <span className="text-xs text-[#9ca3af] dark:text-[#64748b]">·</span>
                              <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums shrink-0">
                                {formatRelativeTime(q.createdAt)}
                              </span>
                            </div>

                            {q.isAnswered && (
                              <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7] text-[11px] font-medium shrink-0">
                                <CheckCircle2 size={12} />
                                Answered
                              </span>
                            )}
                          </div>

                          <button
                            type="button"
                            onClick={() => navigate(path)}
                            className="block w-full text-left space-y-1 cursor-pointer group"
                          >
                            <h3 className="text-[15px] font-semibold tracking-tight text-[#111827] dark:text-[#f8fafc] group-hover:text-[#0284c7] dark:group-hover:text-[#38bdf8] transition-colors leading-snug">
                              {q.title}
                            </h3>
                            <p className="text-[13px] text-[#4b5563] dark:text-[#cbd5e1] leading-relaxed whitespace-pre-line line-clamp-3">
                              {q.body}
                            </p>
                          </button>

                          {q.images && q.images.length > 0 && (
                            <div
                              className={`grid gap-1.5 pt-0.5 ${
                                q.images.length === 1 ? 'grid-cols-1' : 'grid-cols-2'
                              }`}
                            >
                              {q.images.map((url) => (
                                <button
                                  key={url}
                                  type="button"
                                  onClick={() => navigate(path)}
                                  className="block rounded-xl overflow-hidden border border-[#e5e7eb] dark:border-[#262d3d] bg-[#f8fafc] dark:bg-[#111520] cursor-pointer"
                                >
                                  <img
                                    src={url}
                                    alt={q.title}
                                    className={`w-full object-cover ${
                                      q.images!.length === 1 ? 'max-h-72' : 'h-40'
                                    }`}
                                  />
                                </button>
                              ))}
                            </div>
                          )}

                          {q.tags.length > 0 && (
                            <div className="flex flex-wrap gap-1.5">
                              {q.tags.map((tag) => (
                                <span
                                  key={tag}
                                  className="text-[11px] font-medium text-[#0369a1] dark:text-[#7dd3fc] bg-[#f0f9ff] dark:bg-[#082f49]/40 rounded-md px-2 py-0.5"
                                >
                                  #{tag}
                                </span>
                              ))}
                            </div>
                          )}

                          <div className="pt-2 flex items-center justify-between gap-3 border-t border-[#f1f5f9] dark:border-[#222938] text-xs font-medium text-[#6b7280] dark:text-[#94a3b8]">
                            <div className="flex items-center gap-4">
                              <button
                                type="button"
                                onClick={() => navigate(path)}
                                className="inline-flex items-center gap-1.5 hover:text-[#0284c7] dark:hover:text-[#38bdf8] transition-colors cursor-pointer tabular-nums"
                              >
                                <MessageCircle size={14} />
                                <span>{q.answerCount} {q.answerCount === 1 ? 'answer' : 'answers'}</span>
                              </button>
                              <button
                                type="button"
                                onClick={() => handleShare(item.id, path)}
                                className="inline-flex items-center gap-1.5 hover:text-[#111827] dark:hover:text-[#f8fafc] transition-colors cursor-pointer"
                              >
                                {copiedId === item.id ? <Check size={14} className="text-[#059669]" /> : <Share2 size={14} />}
                                <span>{copiedId === item.id ? 'Copied' : 'Share'}</span>
                              </button>
                            </div>
                            <button
                              type="button"
                              onClick={() => navigate(path)}
                              className="inline-flex items-center gap-1 text-[#0284c7] dark:text-[#38bdf8] hover:underline cursor-pointer"
                            >
                              View thread
                              <ArrowRight size={13} />
                            </button>
                          </div>
                        </div>
                      </div>
                    </article>
                  );
                }

                if (item.type === 'course') {
                  const c = item.data;
                  const path = `/courses/${c.id}`;
                  return (
                    <article
                      key={item.id}
                      className="rounded-3xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] overflow-hidden shadow-xs transition-all hover:shadow-md hover:border-[#c7d2fe] dark:hover:border-[#3730a3]"
                    >
                      {/* 16:9 Widescreen Hero Cover */}
                      <button
                        type="button"
                        onClick={() => navigate(path)}
                        className="relative block w-full aspect-[16/9] overflow-hidden cursor-pointer group bg-gradient-to-br from-[#0f172a] via-[#1e3a8a] to-[#1564bf] text-left"
                      >
                        {c.thumbnailUrl ? (
                          <img
                            src={c.thumbnailUrl}
                            alt={c.title}
                            className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-[1.02]"
                          />
                        ) : (
                          <div className="w-full h-full flex flex-col items-center justify-center p-6 text-center bg-gradient-to-br from-[#0f172a] via-[#1d4ed8] to-[#0ea5e9]">
                            <div className="w-16 h-16 rounded-2xl bg-white/15 backdrop-blur-sm border border-white/25 flex items-center justify-center text-white mb-3">
                              <BookOpen size={30} />
                            </div>
                            <span className="text-white/95 font-bold text-lg sm:text-xl max-w-md line-clamp-2 leading-snug">
                              {c.title}
                            </span>
                            <span className="text-white/70 text-xs mt-1.5 font-medium">
                              {c.level} Course
                            </span>
                          </div>
                        )}

                        <div className="absolute inset-x-0 top-0 p-4 flex items-start justify-between gap-2 bg-gradient-to-b from-black/45 to-transparent">
                          <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-white/95 text-[#1e3a8a] text-[10px] font-bold uppercase tracking-wider shadow-sm">
                            <BookOpen size={11} />
                            Course
                          </span>
                          <span className="px-3 py-1 rounded-full bg-[#111827]/85 backdrop-blur-sm text-white text-xs font-bold tabular-nums shadow-sm">
                            {c.price > 0 ? `$${c.price}` : 'Free'}
                          </span>
                        </div>
                      </button>

                      {/* Course Details */}
                      <div className="p-5 space-y-3">
                        <div className="flex items-center justify-between gap-3">
                          <div className="flex items-center gap-2.5 min-w-0">
                            <div className="w-7 h-7 rounded-full bg-[#1e3a8a] text-white flex items-center justify-center font-semibold text-xs shrink-0 select-none">
                              {getInitial(c.instructorName)}
                            </div>
                            <div className="min-w-0 flex items-center gap-1.5 text-xs">
                              <span className="font-semibold text-[#111827] dark:text-[#f8fafc] truncate">
                                {c.instructorName}
                              </span>
                              <span className="text-[#9ca3af] dark:text-[#64748b]">·</span>
                              <span className="text-[#6b7280] dark:text-[#94a3b8] tabular-nums shrink-0">
                                {formatRelativeTime(c.createdAt)}
                              </span>
                            </div>
                          </div>

                          <div className="flex items-center gap-1.5 shrink-0">
                            <span className="px-2 py-0.5 rounded-md bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1d4ed8] dark:text-[#93c5fd] text-[11px] font-semibold">
                              {c.level}
                            </span>
                            {c.status !== 'Published' && (
                              <span className="px-2 py-0.5 rounded-md bg-[#fef3c7] dark:bg-[#78350f]/40 text-[#b45309] dark:text-[#fde68a] text-[11px] font-semibold">
                                {c.status}
                              </span>
                            )}
                          </div>
                        </div>

                        <button
                          type="button"
                          onClick={() => navigate(path)}
                          className="block w-full text-left space-y-1 cursor-pointer group"
                        >
                          <h3 className="text-[18px] font-bold tracking-tight text-[#111827] dark:text-[#f8fafc] group-hover:text-[#1564bf] dark:group-hover:text-[#60a5fa] transition-colors leading-snug">
                            {c.title}
                          </h3>
                          <p className="text-[13.5px] text-[#4b5563] dark:text-[#cbd5e1] line-clamp-2 leading-relaxed">
                            {c.description}
                          </p>
                        </button>

                        <div className="pt-3 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-2">
                          <button
                            type="button"
                            onClick={() => navigate(path)}
                            className="inline-flex items-center gap-2 h-9 px-4 rounded-xl bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white transition-colors cursor-pointer"
                          >
                            <span>View Course</span>
                            <ArrowRight size={14} />
                          </button>
                          <button
                            type="button"
                            onClick={() => handleShare(item.id, path)}
                            className="inline-flex items-center gap-1.5 h-9 px-3 rounded-xl border border-[#e5e7eb] dark:border-[#2f384c] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] text-xs font-medium text-[#4b5563] dark:text-[#cbd5e1] transition-colors cursor-pointer"
                          >
                            {copiedId === item.id ? <Check size={14} className="text-[#059669]" /> : <Share2 size={14} />}
                            <span>{copiedId === item.id ? 'Copied' : 'Share'}</span>
                          </button>
                        </div>
                      </div>
                    </article>
                  );
                }

                // Classroom item: horizontal split ticket card with 4:3 room tile
                const cl = item.data;
                const path = `/classrooms/${cl.id}`;
                return (
                  <article
                    key={item.id}
                    className="rounded-2xl border border-[#ddd6fe] dark:border-[#4c1d95]/60 bg-[#faf5ff]/60 dark:bg-[#1a162b] overflow-hidden transition-colors hover:border-[#a78bfa] dark:hover:border-[#7c3aed]"
                  >
                    <div className="flex flex-col sm:flex-row">
                      {/* 4:3 Classroom Room Tile */}
                      <button
                        type="button"
                        onClick={() => navigate(path)}
                        className="relative sm:w-48 shrink-0 aspect-[4/3] bg-gradient-to-br from-[#6d28d9] via-[#7c3aed] to-[#a855f7] p-4 flex flex-col justify-between text-left text-white cursor-pointer group overflow-hidden"
                      >
                        <div className="flex items-center justify-between w-full">
                          <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-white/20 backdrop-blur-sm text-[10px] font-bold uppercase tracking-wider">
                            <School size={11} />
                            Classroom
                          </span>
                        </div>

                        <div className="my-auto py-2">
                          <School size={28} className="text-white/90 transition-transform duration-200 group-hover:scale-110" />
                        </div>

                        <div className="flex items-center gap-1.5 text-[11px] font-semibold text-white/90 tabular-nums">
                          <Users size={12} />
                          <span>{cl.memberCount} {cl.memberCount === 1 ? 'member' : 'members'}</span>
                        </div>
                      </button>

                      {/* Dashed ticket separator on desktop + content */}
                      <div className="flex-1 min-w-0 p-4 sm:p-5 flex flex-col justify-between gap-3 sm:border-l sm:border-dashed sm:border-[#c4b5fd] dark:sm:border-[#5b21b6]">
                        <div className="space-y-1.5">
                          <div className="flex items-center justify-between gap-2 text-xs">
                            <span className="font-semibold text-[#5b21b6] dark:text-[#c4b5fd] truncate">
                              {cl.instructorName}
                            </span>
                            <span className="text-[#7c3aed]/75 dark:text-[#a78bfa]/75 tabular-nums shrink-0">
                              {formatRelativeTime(cl.createdAt)}
                            </span>
                          </div>

                          <button
                            type="button"
                            onClick={() => navigate(path)}
                            className="block w-full text-left cursor-pointer group"
                          >
                            <h3 className="text-[16px] font-bold text-[#1e1b4b] dark:text-[#f5f3ff] group-hover:text-[#6d28d9] dark:group-hover:text-[#c4b5fd] transition-colors leading-snug">
                              {cl.name}
                            </h3>
                            {cl.description && (
                              <p className="text-[13px] text-[#4c1d95]/80 dark:text-[#ddd6fe]/75 line-clamp-2 mt-1">
                                {cl.description}
                              </p>
                            )}
                          </button>
                        </div>

                        <div className="flex flex-wrap items-center justify-between gap-2 pt-2 border-t border-[#ede9fe] dark:border-[#3b2f63]">
                          <div className="inline-flex items-center gap-1.5 text-[11px] text-[#5b21b6] dark:text-[#c4b5fd]">
                            <span className="font-medium">Code:</span>
                            <code className="px-2 py-0.5 rounded-md bg-white dark:bg-[#2a2244] border border-[#ddd6fe] dark:border-[#5b21b6] text-[#4c1d95] dark:text-[#ede9fe] font-mono font-bold tracking-wider">
                              {cl.inviteCode}
                            </code>
                          </div>

                          <div className="flex items-center gap-1.5">
                            <button
                              type="button"
                              onClick={() => handleShare(item.id, path)}
                              aria-label="Share classroom link"
                              className="inline-flex items-center justify-center h-8 w-8 rounded-lg border border-[#ddd6fe] dark:border-[#5b21b6] bg-white/80 dark:bg-[#2a2244] hover:bg-white dark:hover:bg-[#352b57] text-[#5b21b6] dark:text-[#c4b5fd] transition-colors cursor-pointer"
                            >
                              {copiedId === item.id ? <Check size={14} className="text-[#059669]" /> : <Share2 size={14} />}
                            </button>
                            <button
                              type="button"
                              onClick={() => navigate(path)}
                              className="inline-flex items-center gap-1.5 h-8 px-3.5 rounded-lg bg-[#6d28d9] hover:bg-[#5b21b6] text-xs font-semibold text-white transition-colors cursor-pointer"
                            >
                              <span>Enter Room</span>
                              <ArrowRight size={13} />
                            </button>
                          </div>
                        </div>
                      </div>
                    </div>
                  </article>
                );
              })}

              {/* Cursor Pagination Sentinel + Explicit Button */}
              <div ref={sentinelRef} className="pt-2 pb-4 flex flex-col items-center justify-center gap-2">
                {hasNextPage ? (
                  <button
                    type="button"
                    disabled={isFetchingNextPage}
                    onClick={() => fetchNextPage()}
                    className="inline-flex items-center gap-2 h-9 px-5 rounded-full border border-[#e2e5ea] dark:border-[#334155] bg-[#ffffff] dark:bg-[#161b26] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] text-xs font-semibold text-[#374151] dark:text-[#e2e8f0] transition-colors cursor-pointer disabled:opacity-60"
                  >
                    {isFetchingNextPage && <Loader2 className="animate-spin" size={14} />}
                    <span>{isFetchingNextPage ? 'Loading more...' : 'Load more posts'}</span>
                  </button>
                ) : (
                  <p className="text-xs text-[#9ca3af] dark:text-[#64748b] py-2">
                    You&apos;re all caught up.
                  </p>
                )}
              </div>
            </div>
          )}
        </div>

        {/* Right Sticky Utility Rail */}
        <aside className="lg:col-span-4 space-y-4 lg:sticky lg:top-6">
          <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5">
            <div className="flex items-center gap-3">
              <div className="w-11 h-11 rounded-full bg-gradient-to-br from-[#1564bf] to-[#4f46e5] flex items-center justify-center text-white font-semibold text-base shrink-0 select-none">
                {userInitial}
              </div>
              <div className="min-w-0">
                <p className="text-[15px] font-semibold text-[#111827] dark:text-[#f8fafc] truncate">
                  {user?.name}
                </p>
                <p className="text-xs text-[#6b7280] dark:text-[#94a3b8]">
                  {isTeacher ? 'Teacher' : user?.role}
                </p>
              </div>
            </div>

            <div className="mt-4 pt-4 border-t border-[#f1f3f5] dark:border-[#222938] grid grid-cols-3 gap-2 text-center tabular-nums">
              <div>
                <span className="block text-lg font-semibold text-[#111827] dark:text-[#f8fafc]">
                  {myCoursesCount}
                </span>
                <span className="text-[11px] text-[#6b7280] dark:text-[#94a3b8]">Courses</span>
              </div>
              <div className="border-x border-[#f1f3f5] dark:border-[#222938]">
                <span className="block text-lg font-semibold text-[#111827] dark:text-[#f8fafc]">
                  {myClassrooms.length}
                </span>
                <span className="text-[11px] text-[#6b7280] dark:text-[#94a3b8]">Classes</span>
              </div>
              <div>
                <span className="block text-lg font-semibold text-[#111827] dark:text-[#f8fafc]">
                  {myPostsCount}
                </span>
                <span className="text-[11px] text-[#6b7280] dark:text-[#94a3b8]">Posts</span>
              </div>
            </div>

            <div className="mt-4 pt-3 border-t border-[#f1f3f5] dark:border-[#222938] space-y-0.5">
              <button
                type="button"
                onClick={() => navigate('/courses?tab=explore')}
                className="w-full flex items-center justify-between px-2.5 py-2 rounded-lg text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] cursor-pointer"
              >
                <span className="inline-flex items-center gap-2.5">
                  <Compass size={15} className="text-[#6b7280] dark:text-[#94a3b8]" />
                  Explore courses
                </span>
                <ChevronRight size={14} className="text-[#9ca3af]" />
              </button>
              <button
                type="button"
                onClick={() => navigate('/classrooms')}
                className="w-full flex items-center justify-between px-2.5 py-2 rounded-lg text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] cursor-pointer"
              >
                <span className="inline-flex items-center gap-2.5">
                  <School size={15} className="text-[#6b7280] dark:text-[#94a3b8]" />
                  My classrooms
                </span>
                <ChevronRight size={14} className="text-[#9ca3af]" />
              </button>
              <button
                type="button"
                onClick={() => navigate('/community')}
                className="w-full flex items-center justify-between px-2.5 py-2 rounded-lg text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] cursor-pointer"
              >
                <span className="inline-flex items-center gap-2.5">
                  <Users size={15} className="text-[#6b7280] dark:text-[#94a3b8]" />
                  Community hub
                </span>
                <ChevronRight size={14} className="text-[#9ca3af]" />
              </button>
            </div>
          </div>

          <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26]">
            <div className="flex items-center justify-between px-5 py-3.5 border-b border-[#f1f3f5] dark:border-[#222938]">
              <h2 className="!text-[14px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                My Classrooms
              </h2>
              {myClassrooms.length > 0 && (
                <button
                  type="button"
                  onClick={() => navigate('/classrooms')}
                  className="text-xs font-medium text-[#1564bf] dark:text-[#60a5fa] hover:underline cursor-pointer"
                >
                  See all
                </button>
              )}
            </div>

            {myClassrooms.length === 0 ? (
              <p className="px-5 py-6 text-xs text-[#6b7280] dark:text-[#94a3b8] text-center">
                {isTeacher
                  ? "You haven't created any classrooms yet."
                  : "You haven't joined any classrooms yet."}
              </p>
            ) : (
              <div className="divide-y divide-[#f1f3f5] dark:divide-[#222938]">
                {myClassrooms.slice(0, 5).map((c) => (
                  <button
                    key={c.id}
                    type="button"
                    onClick={() => navigate(`/classrooms/${c.id}`)}
                    className="w-full px-5 py-3 flex items-center justify-between gap-3 text-left hover:bg-[#fafafa] dark:hover:bg-[#1b2336]/60 transition-colors cursor-pointer group"
                  >
                    <div className="flex items-center gap-3 min-w-0">
                      <span className="w-8 h-8 rounded-lg bg-[#eef2ff] dark:bg-[#312e81]/40 text-[#4f46e5] dark:text-[#818cf8] flex items-center justify-center shrink-0">
                        <School size={15} />
                      </span>
                      <span className="text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] group-hover:text-[#1564bf] dark:group-hover:text-[#60a5fa] truncate transition-colors">
                        {c.name}
                      </span>
                    </div>
                    <ChevronRight
                      size={14}
                      className="text-[#9ca3af] group-hover:text-[#1564bf] dark:group-hover:text-[#60a5fa] shrink-0 transition-colors"
                    />
                  </button>
                ))}
              </div>
            )}
          </div>
        </aside>
      </div>
    </div>
  );
};

export default HomePage;
