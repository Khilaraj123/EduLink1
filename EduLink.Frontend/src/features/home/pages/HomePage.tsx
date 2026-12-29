import React, { useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  BookOpen,
  School,
  Send,
  ThumbsUp,
  Video,
  Loader2,
  Users,
  Compass,
  ArrowRight,
  MessageCircle,
  Clock,
  ChevronRight,
  Tag,
} from 'lucide-react';
import { useCourses } from '../../courses/hooks/useCourses';
import { useClassrooms } from '../../classrooms/hooks/useClassrooms';
import { useQuestions } from '../../community/hooks/useQuestions';
import { useAuth } from '../../auth/hooks/useAuth';

const postComposerSchema = z.object({
  title: z.string().min(5, 'Title must be at least 5 characters').max(150, 'Title is too long'),
  content: z.string().min(10, 'Details must be at least 10 characters'),
  tags: z.string().optional(),
});

type PostComposerForm = z.infer<typeof postComposerSchema>;

type FeedTab = 'all' | 'live' | 'courses' | 'questions';

const getGreeting = (): string => {
  const hour = new Date().getHours();
  if (hour < 12) return 'Good morning';
  if (hour < 18) return 'Good afternoon';
  return 'Good evening';
};

const formatRelativeTime = (iso: string): string => {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return '—';
  const diffSec = Math.floor((Date.now() - date.getTime()) / 1000);
  if (diffSec < 60) return 'Just now';
  if (diffSec < 3600) return `${Math.floor(diffSec / 60)}m ago`;
  if (diffSec < 86400) return `${Math.floor(diffSec / 3600)}h ago`;
  if (diffSec < 604800) return `${Math.floor(diffSec / 86400)}d ago`;
  return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric' });
};

export const HomePage: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { courses, studentDashboard, isLoading: coursesLoading } = useCourses();
  const { classrooms, isLoading: classroomsLoading } = useClassrooms();
  const { questions, isLoading: questionsLoading, createQuestion } = useQuestions();

  const isTeacher = user?.role?.toLowerCase() === 'instructor';

  const myCoursesCount = useMemo(() => {
    if (!user?.id) return 0;
    if (isTeacher) {
      return courses.filter((c) => c.instructorId === user.id).length;
    }
    return studentDashboard?.enrollments?.length ?? 0;
  }, [courses, isTeacher, studentDashboard?.enrollments, user?.id]);

  const myClassrooms = useMemo(() => {
    if (!user?.id) return [];
    if (isTeacher) {
      return classrooms.filter((c) => c.instructorId === user.id);
    }
    return classrooms;
  }, [classrooms, isTeacher, user?.id]);

  const myPostsCount = useMemo(() => {
    if (!user?.id) return 0;
    return questions.filter((q) => q.authorId === user.id).length;
  }, [questions, user?.id]);
  const [composerError, setComposerError] = useState<string | null>(null);
  const [composerExpanded, setComposerExpanded] = useState(false);
  const [activeTab, setActiveTab] = useState<FeedTab>('all');

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<PostComposerForm>({
    resolver: zodResolver(postComposerSchema),
    defaultValues: { title: '', content: '', tags: '' },
  });

  const handlePostSubmit = async (data: PostComposerForm) => {
    setComposerError(null);
    try {
      const tagArray = data.tags
        ? data.tags.split(',').map((t) => t.trim().toLowerCase()).filter(Boolean)
        : [];

      await createQuestion({
        userId: user?.id || '',
        title: data.title,
        content: data.content,
        scope: 'Global',
        tags: tagArray,
      });
      reset();
      setComposerExpanded(false);
    } catch (err: any) {
      setComposerError(err.response?.data?.message || 'Failed to publish post.');
    }
  };

  const isLoading = coursesLoading || classroomsLoading || questionsLoading;
  const firstName = user?.name?.split(' ')[0] || 'there';
  const userInitial = user?.name?.charAt(0).toUpperCase() || 'U';

  // No live-stream backend endpoint yet; avoid showing placeholder mock sessions.
  const liveSessions = useMemo<
    Array<{
      id: string;
      classroomId: string;
      classroomName: string;
      title: string;
      instructor: string;
      attendees: number;
      startedAt: string;
    }>
  >(() => [], []);

  const feedItems = useMemo(() => {
    const items: Array<{
      id: string;
      type: 'live' | 'course' | 'classroom' | 'question';
      date: string;
      data: any;
    }> = [];

    if (activeTab === 'all' || activeTab === 'live') {
      liveSessions.forEach((ls) => {
        items.push({ id: ls.id, type: 'live', date: ls.startedAt, data: ls });
      });
    }

    const sortable: typeof items = [];

    if (activeTab === 'all' || activeTab === 'courses') {
      courses.forEach((course) => {
        sortable.push({
          id: `course-${course.id}`,
          type: 'course',
          date: course.createdAt || new Date(Date.now() - 2 * 86400000).toISOString(),
          data: course,
        });
      });
      classrooms.forEach((classroom) => {
        sortable.push({
          id: `classroom-${classroom.id}`,
          type: 'classroom',
          date: classroom.createdAt || new Date(Date.now() - 3 * 86400000).toISOString(),
          data: classroom,
        });
      });
    }

    if (activeTab === 'all' || activeTab === 'questions') {
      questions.forEach((question) => {
        sortable.push({
          id: `question-${question.id}`,
          type: 'question',
          date: question.createdAt || new Date(Date.now() - 86400000).toISOString(),
          data: question,
        });
      });
    }

    sortable.sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime());
    return [...items, ...sortable];
  }, [activeTab, classrooms, courses, liveSessions, questions]);

  const tabCounts: Record<FeedTab, number> = {
    all: liveSessions.length + courses.length + classrooms.length + questions.length,
    live: liveSessions.length,
    courses: courses.length + classrooms.length,
    questions: questions.length,
  };

  const tabs: { id: FeedTab; label: string }[] = [
    { id: 'all', label: 'All' },
    { id: 'live', label: 'Live' },
    { id: 'courses', label: 'Courses' },
    { id: 'questions', label: 'Questions' },
  ];

  return (
    <div className="max-w-7xl mx-auto text-left pb-8 space-y-6">
      {/* Greeting Header */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            {getGreeting()}, {firstName}
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            Catch up on live sessions, new courses, and community discussions.
          </p>
        </div>

        <button
          type="button"
          onClick={() => navigate('/courses')}
          className="inline-flex items-center justify-center gap-2 h-9 px-4 rounded-lg border border-[#e2e5ea] dark:border-[#334155] bg-[#ffffff] dark:bg-[#1b2336] hover:bg-[#f9fafb] dark:hover:bg-[#243047] text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] transition-colors cursor-pointer shrink-0 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf]"
        >
          <Compass size={15} className="text-[#1564bf] dark:text-[#60a5fa]" />
          <span>Explore Courses</span>
        </button>
      </header>

      {/* Main 2-Column Workspace */}
      <div className="grid grid-cols-1 xl:grid-cols-12 gap-6 items-start">
        {/* Center Feed Column */}
        <div className="xl:col-span-8 space-y-5 min-w-0">
          {/* Post Composer */}
          <section
            aria-label="Create a post"
            className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-4 sm:p-5"
          >
            <form onSubmit={handleSubmit(handlePostSubmit)} className="space-y-3">
              <div className="flex items-start gap-3">
                <div className="w-9 h-9 rounded-full bg-[#eff6ff] dark:bg-[#1e3a5f]/60 border border-[#dbeafe] dark:border-[#1e40af]/50 flex items-center justify-center text-[#1564bf] dark:text-[#60a5fa] font-semibold text-sm shrink-0 select-none">
                  {userInitial}
                </div>
                <div className="flex-1 min-w-0 space-y-2.5">
                  <input
                    type="text"
                    placeholder="Ask a question or start a discussion..."
                    onFocus={() => setComposerExpanded(true)}
                    className="w-full h-9 px-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none transition-colors focus:bg-[#ffffff] dark:focus:bg-[#161b26] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
                    {...register('title')}
                  />
                  {errors.title && (
                    <p className="text-xs text-[#dc2626] dark:text-[#f87171]">{errors.title.message}</p>
                  )}

                  {(composerExpanded || errors.content || errors.tags) && (
                    <div className="space-y-2.5 pt-1">
                      <textarea
                        rows={3}
                        placeholder="Add context, code snippets, or details..."
                        className="w-full px-3 py-2 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none resize-none transition-colors focus:bg-[#ffffff] dark:focus:bg-[#161b26] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
                        {...register('content')}
                      />
                      {errors.content && (
                        <p className="text-xs text-[#dc2626] dark:text-[#f87171]">{errors.content.message}</p>
                      )}

                      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2.5 pt-1">
                        <div className="relative flex-1 sm:max-w-[260px]">
                          <Tag
                            size={13}
                            className="absolute left-2.5 top-1/2 -translate-y-1/2 text-[#9ca3af] pointer-events-none"
                          />
                          <input
                            type="text"
                            placeholder="Tags (comma-separated)"
                            className="w-full h-8 pl-7 pr-2.5 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#fafafa] dark:bg-[#111520] text-xs text-[#374151] dark:text-[#e2e8f0] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none transition-colors focus:border-[#1564bf]"
                            {...register('tags')}
                          />
                        </div>

                        <div className="flex items-center justify-end gap-2">
                          <button
                            type="button"
                            onClick={() => {
                              reset();
                              setComposerExpanded(false);
                              setComposerError(null);
                            }}
                            className="h-8 px-3 rounded-lg text-xs font-medium text-[#6b7280] dark:text-[#94a3b8] hover:text-[#111827] dark:hover:text-[#f8fafc] hover:bg-[#f3f4f6] dark:hover:bg-[#242c3d] transition-colors cursor-pointer"
                          >
                            Cancel
                          </button>
                          <button
                            type="submit"
                            disabled={isSubmitting}
                            className="inline-flex items-center gap-1.5 h-8 px-3.5 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-xs font-medium text-[#ffffff] transition-colors cursor-pointer disabled:opacity-60 disabled:cursor-not-allowed"
                          >
                            {isSubmitting ? <Loader2 className="animate-spin" size={13} /> : <Send size={13} />}
                            <span>Post</span>
                          </button>
                        </div>
                      </div>
                    </div>
                  )}

                  {composerError && (
                    <div
                      role="alert"
                      className="rounded-lg border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 px-3 py-2 text-xs text-[#b91c1c] dark:text-[#fca5a5]"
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
            className="flex items-center gap-1 border-b border-[#e5e7eb] dark:border-[#262d3d] overflow-x-auto"
          >
            {tabs.map((tab) => {
              const isActive = activeTab === tab.id;
              return (
                <button
                  key={tab.id}
                  type="button"
                  onClick={() => setActiveTab(tab.id)}
                  className={`relative flex items-center gap-2 px-3.5 py-2.5 text-[13px] font-medium whitespace-nowrap transition-colors cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf] rounded-t-md ${
                    isActive
                      ? 'text-[#1564bf] dark:text-[#60a5fa]'
                      : 'text-[#6b7280] dark:text-[#94a3b8] hover:text-[#111827] dark:hover:text-[#f8fafc]'
                  }`}
                >
                  <span>{tab.label}</span>
                  <span
                    className={`inline-flex items-center justify-center min-w-[20px] h-[18px] px-1.5 rounded-full text-[11px] font-medium tabular-nums ${
                      isActive
                        ? 'bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] dark:text-[#93c5fd]'
                        : 'bg-[#f1f3f5] dark:bg-[#222938] text-[#6b7280] dark:text-[#94a3b8]'
                    }`}
                  >
                    {tabCounts[tab.id]}
                  </span>
                  {isActive && (
                    <span className="absolute bottom-0 left-0 right-0 h-[2px] bg-[#1564bf] dark:bg-[#60a5fa] rounded-full" />
                  )}
                </button>
              );
            })}
          </nav>

          {/* Feed Content */}
          {isLoading ? (
            <div className="space-y-3 animate-pulse" aria-busy="true" aria-label="Loading feed">
              {[0, 1, 2].map((i) => (
                <div
                  key={i}
                  className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 space-y-3"
                >
                  <div className="h-3.5 w-28 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
                  <div className="h-5 w-3/4 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
                  <div className="h-4 w-full rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
                  <div className="h-4 w-2/3 rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
                </div>
              ))}
            </div>
          ) : feedItems.length === 0 ? (
            <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-12 text-center">
              <Compass className="mx-auto text-[#9ca3af] dark:text-[#64748b] mb-3" size={28} />
              <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                Nothing here yet
              </h2>
              <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
                Enroll in a course or start a discussion to fill your feed.
              </p>
              <button
                type="button"
                onClick={() => navigate('/courses')}
                className="mt-4 inline-flex items-center gap-1.5 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
              >
                Browse Courses
                <ArrowRight size={14} />
              </button>
            </div>
          ) : (
            <div className="space-y-3">
              {feedItems.map((item) => {
                if (item.type === 'live') {
                  const data = item.data;
                  return (
                    <article
                      key={item.id}
                      className="rounded-xl border border-[#fecdd3] dark:border-[#881337]/60 bg-[#ffffff] dark:bg-[#161b26] p-5 border-l-4 border-l-[#e11d48] transition-colors hover:border-[#fda4af] dark:hover:border-[#9f1239]"
                    >
                      <div className="flex items-center justify-between gap-3 mb-2.5">
                        <div className="flex items-center gap-2 text-[#e11d48] dark:text-[#fb7185] text-xs font-medium">
                          <Video size={14} />
                          <span>Live Session</span>
                        </div>
                        <span className="inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full bg-[#fff1f2] dark:bg-[#881337]/40 text-[#be123c] dark:text-[#fda4af] text-[11px] font-medium">
                          <span className="h-1.5 w-1.5 rounded-full bg-[#e11d48]" aria-hidden="true" />
                          Live now
                        </span>
                      </div>

                      <h3 className="text-[16px] font-semibold tracking-tight text-[#111827] dark:text-[#f8fafc] leading-snug">
                        {data.title}
                      </h3>
                      <p className="text-[13px] text-[#6b7280] dark:text-[#94a3b8] mt-1">
                        Hosted in <span className="font-medium text-[#374151] dark:text-[#e2e8f0]">{data.classroomName}</span> · {data.instructor}
                      </p>

                      <div className="mt-4 pt-3.5 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-3">
                        <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
                          <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{data.attendees}</strong> watching
                        </span>
                        <button
                          type="button"
                          onClick={() => navigate(`/classrooms/${data.classroomId}`)}
                          className="inline-flex items-center gap-1.5 h-8 px-3.5 rounded-lg bg-[#e11d48] hover:bg-[#be123c] text-xs font-medium text-[#ffffff] transition-colors cursor-pointer"
                        >
                          Join stream
                          <ArrowRight size={13} />
                        </button>
                      </div>
                    </article>
                  );
                }

                if (item.type === 'course') {
                  const data = item.data;
                  return (
                    <article
                      key={item.id}
                      className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
                    >
                      <div className="flex items-center justify-between gap-3 mb-2.5">
                        <div className="flex items-center gap-2 text-[#1564bf] dark:text-[#60a5fa] text-xs font-medium">
                          <BookOpen size={14} />
                          <span>Course</span>
                        </div>
                        <span className="inline-flex items-center gap-1 text-xs text-[#9ca3af] dark:text-[#64748b] tabular-nums">
                          <Clock size={11} />
                          {formatRelativeTime(item.date)}
                        </span>
                      </div>

                      <h3 className="text-[16px] font-semibold tracking-tight text-[#111827] dark:text-[#f8fafc] leading-snug">
                        {data.title}
                      </h3>
                      <p className="text-[13px] text-[#6b7280] dark:text-[#94a3b8] leading-relaxed line-clamp-2 mt-1.5">
                        {data.description}
                      </p>

                      <div className="mt-4 pt-3.5 border-t border-[#f1f3f5] dark:border-[#222938] flex flex-wrap items-center justify-between gap-3">
                        <div className="flex items-center gap-2 text-xs text-[#6b7280] dark:text-[#94a3b8]">
                          <span className="inline-flex items-center px-2 py-0.5 rounded-md bg-[#f3f4f6] dark:bg-[#272f42] text-[#374151] dark:text-[#cbd5e1] text-[11px] font-medium">
                            {data.category || 'General'}
                          </span>
                          <span aria-hidden="true">·</span>
                          <span>{data.instructorName || 'Instructor'}</span>
                        </div>

                        <button
                          type="button"
                          onClick={() => navigate(`/courses/${data.id}`)}
                          className="inline-flex items-center gap-1 text-xs font-medium text-[#1564bf] dark:text-[#60a5fa] hover:underline cursor-pointer"
                        >
                          View syllabus
                          <ArrowRight size={13} />
                        </button>
                      </div>
                    </article>
                  );
                }

                if (item.type === 'classroom') {
                  const data = item.data;
                  return (
                    <article
                      key={item.id}
                      className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
                    >
                      <div className="flex items-center justify-between gap-3 mb-2.5">
                        <div className="flex items-center gap-2 text-[#4f46e5] dark:text-[#818cf8] text-xs font-medium">
                          <School size={14} />
                          <span>Classroom</span>
                        </div>
                        <span className="inline-flex items-center gap-1 text-xs text-[#9ca3af] dark:text-[#64748b] tabular-nums">
                          <Clock size={11} />
                          {formatRelativeTime(item.date)}
                        </span>
                      </div>

                      <h3 className="text-[16px] font-semibold tracking-tight text-[#111827] dark:text-[#f8fafc] leading-snug">
                        {data.name}
                      </h3>
                      <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1.5 flex items-center gap-2">
                        <span>Invite code:</span>
                        <code className="px-1.5 py-0.5 rounded bg-[#f3f4f6] dark:bg-[#272f42] border border-[#e5e7eb] dark:border-[#334155] text-[#374151] dark:text-[#e2e8f0] font-mono text-[11px]">
                          {data.inviteCode}
                        </code>
                      </p>

                      <div className="mt-4 pt-3.5 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-3">
                        <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
                          <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{data.memberCount || 0}</strong> members
                        </span>

                        <button
                          type="button"
                          onClick={() => navigate(`/classrooms/${data.id}`)}
                          className="inline-flex items-center gap-1 h-8 px-3 rounded-lg bg-[#eef2ff] dark:bg-[#312e81]/40 hover:bg-[#e0e7ff] dark:hover:bg-[#312e81]/70 text-xs font-medium text-[#4338ca] dark:text-[#a5b4fc] transition-colors cursor-pointer"
                        >
                          Enter room
                        </button>
                      </div>
                    </article>
                  );
                }

                if (item.type === 'question') {
                  const data = item.data;
                  return (
                    <article
                      key={item.id}
                      className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
                    >
                      <div className="flex items-center justify-between gap-3 mb-3">
                        <div className="flex items-center gap-2.5 min-w-0">
                          <div className="w-7 h-7 rounded-full bg-[#f3f4f6] dark:bg-[#272f42] flex items-center justify-center text-[#374151] dark:text-[#e2e8f0] font-semibold text-xs shrink-0 select-none">
                            {(data.authorName || 'S').charAt(0).toUpperCase()}
                          </div>
                          <div className="min-w-0 flex items-center gap-1.5 text-xs">
                            <span className="font-medium text-[#111827] dark:text-[#f8fafc] truncate">
                              {data.authorName || 'Community Member'}
                            </span>
                            <span className="text-[#9ca3af] dark:text-[#64748b]" aria-hidden="true">·</span>
                            <span className="text-[#9ca3af] dark:text-[#64748b] tabular-nums shrink-0">
                              {formatRelativeTime(data.createdAt)}
                            </span>
                          </div>
                        </div>

                        <span className="shrink-0 px-2 py-0.5 rounded-md bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1564bf] dark:text-[#93c5fd] text-[11px] font-medium">
                          Question
                        </span>
                      </div>

                      <h3 className="text-[15px] font-semibold tracking-tight text-[#111827] dark:text-[#f8fafc] leading-snug">
                        {data.title}
                      </h3>
                      <p className="text-[13px] text-[#6b7280] dark:text-[#94a3b8] leading-relaxed line-clamp-3 mt-1.5">
                        {data.body}
                      </p>

                      {data.tags && data.tags.length > 0 && (
                        <div className="flex flex-wrap gap-1.5 mt-3">
                          {data.tags.map((tag: string) => (
                            <span
                              key={tag}
                              className="text-[11px] text-[#6b7280] dark:text-[#94a3b8] bg-[#f3f4f6] dark:bg-[#222938] rounded-md px-2 py-0.5"
                            >
                              #{tag}
                            </span>
                          ))}
                        </div>
                      )}

                      <div className="mt-4 pt-3.5 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center justify-between gap-3">
                        <div className="flex items-center gap-4 text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
                          <span className="inline-flex items-center gap-1.5">
                            <ThumbsUp size={13} />
                            {data.upvoteCount || 0}
                          </span>
                          <button
                            type="button"
                            onClick={() => navigate(`/community/questions/${data.id}`)}
                            className="inline-flex items-center gap-1.5 hover:text-[#1564bf] dark:hover:text-[#60a5fa] transition-colors cursor-pointer"
                          >
                            <MessageCircle size={13} />
                            {data.answerCount || 0} answers
                          </button>
                        </div>

                        <button
                          type="button"
                          onClick={() => navigate(`/community/questions/${data.id}`)}
                          className="inline-flex items-center gap-1 text-xs font-medium text-[#1564bf] dark:text-[#60a5fa] hover:underline cursor-pointer"
                        >
                          Join discussion
                          <ArrowRight size={13} />
                        </button>
                      </div>
                    </article>
                  );
                }

                return null;
              })}
            </div>
          )}
        </div>

        {/* Right Utility Rail */}
        <aside className="xl:col-span-4 space-y-4 xl:sticky xl:top-6">
          {/* Profile Summary Card */}
          <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5">
            <div className="flex items-center gap-3">
              <div className="w-11 h-11 rounded-full bg-[#eff6ff] dark:bg-[#1e3a5f]/60 border border-[#dbeafe] dark:border-[#1e40af]/50 flex items-center justify-center text-[#1564bf] dark:text-[#60a5fa] font-semibold text-base shrink-0 select-none">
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
                onClick={() => navigate('/courses')}
                className="w-full flex items-center justify-between px-2.5 py-2 rounded-lg text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] transition-colors cursor-pointer"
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
                className="w-full flex items-center justify-between px-2.5 py-2 rounded-lg text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] transition-colors cursor-pointer"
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
                className="w-full flex items-center justify-between px-2.5 py-2 rounded-lg text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] transition-colors cursor-pointer"
              >
                <span className="inline-flex items-center gap-2.5">
                  <Users size={15} className="text-[#6b7280] dark:text-[#94a3b8]" />
                  Community hub
                </span>
                <ChevronRight size={14} className="text-[#9ca3af]" />
              </button>
            </div>
          </div>

          {/* My Classrooms List */}
          <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26]">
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
