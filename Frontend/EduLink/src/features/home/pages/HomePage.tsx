import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  BookOpen,
  School,
  Plus,
  ThumbsUp,
  Video,
  Loader2,
  Users,
  Compass,
  ArrowRight,
  TrendingUp,
  MessageCircle,
} from 'lucide-react';
import { useCourses } from '../../courses/hooks/useCourses';
import { useClassrooms } from '../../classrooms/hooks/useClassrooms';
import { useQuestions } from '../../community/hooks/useQuestions';
import { useAuth } from '../../auth/hooks/useAuth';

// Zod Schema for Post Composer (Question Posting)
const postComposerSchema = z.object({
  title: z.string().min(5, 'Title must be at least 5 characters').max(150, 'Title is too long'),
  content: z.string().min(10, 'Details must be at least 10 characters'),
  tags: z.string().optional(),
});

type PostComposerForm = z.infer<typeof postComposerSchema>;

export const HomePage: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { courses, isLoading: coursesLoading } = useCourses();
  const { classrooms, isLoading: classroomsLoading } = useClassrooms();
  const { questions, isLoading: questionsLoading, createQuestion } = useQuestions();
  const [composerError, setComposerError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<'all' | 'live' | 'courses' | 'questions'>('all');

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
    } catch (err: any) {
      setComposerError(err.response?.data?.message || 'Failed to publish post.');
    }
  };

  const isLoading = coursesLoading || classroomsLoading || questionsLoading;

  // Mock Ongoing Live Sessions based on Classrooms
  const mockLiveSessions = classrooms.length > 0 ? [
    {
      id: 'live-1',
      type: 'live' as const,
      classroomId: classrooms[0].id,
      classroomName: classrooms[0].name,
      title: 'Q&A and Doubt Solving Session',
      instructor: 'Lead Instructor',
      attendees: 34,
      startedAt: new Date(Date.now() - 25 * 60 * 1000).toISOString(),
    }
  ] : [
    {
      id: 'live-1',
      type: 'live' as const,
      classroomId: 'static-classroom-1',
      classroomName: 'Web Programming Class',
      title: 'Vite & React Ecosystem Overview',
      instructor: 'Dr. Sarah Connor',
      attendees: 52,
      startedAt: new Date(Date.now() - 10 * 60 * 1000).toISOString(),
    }
  ];

  // Map Courses to Feed Items
  const courseFeed = courses.map((course) => ({
    id: `course-${course.id}`,
    type: 'course' as const,
    date: course.createdAt || new Date(Date.now() - 2 * 24 * 60 * 60 * 1000).toISOString(),
    data: course,
  }));

  // Map Classrooms to Feed Items
  const classroomFeed = classrooms.map((classroom) => ({
    id: `classroom-${classroom.id}`,
    type: 'classroom' as const,
    date: classroom.createdAt || new Date(Date.now() - 3 * 24 * 60 * 60 * 1000).toISOString(),
    data: classroom,
  }));

  // Map Questions to Feed Items
  const questionFeed = questions.map((question) => ({
    id: `question-${question.id}`,
    type: 'question' as const,
    date: question.createdAt || new Date(Date.now() - 1 * 24 * 60 * 60 * 1000).toISOString(),
    data: question,
  }));

  // Compile full Feed list
  const fullFeed: any[] = [];

  // Live Sessions stay pinned on top if showing all/live
  if (activeTab === 'all' || activeTab === 'live') {
    mockLiveSessions.forEach((ls) => {
      fullFeed.push({
        id: ls.id,
        type: 'live' as const,
        date: ls.startedAt,
        data: ls,
      });
    });
  }

  // Combine others and sort by date descending
  const otherItems = [];
  if (activeTab === 'all' || activeTab === 'courses') {
    otherItems.push(...courseFeed, ...classroomFeed);
  }
  if (activeTab === 'all' || activeTab === 'questions') {
    otherItems.push(...questionFeed);
  }

  otherItems.sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime());
  fullFeed.push(...otherItems);

  return (
    <div className="max-w-7xl mx-auto px-4 py-6">
      {/* 3-Column Layout */}
      <div className="grid grid-cols-1 lg:grid-cols-4 gap-6">
        
        {/* Left Sidebar - Profile & Navigation Shortcuts (Desktop) */}
        <div className="hidden lg:block space-y-6">
          {/* User Profile Card */}
          <div className="bg-white border border-gray-150 rounded-2xl p-5 shadow-[0_2px_8px_rgba(0,0,0,0.02)] text-center">
            <div className="w-16 h-16 rounded-full bg-violet-100 border border-violet-200 flex items-center justify-center text-violet-600 font-extrabold text-2xl mx-auto mb-3 select-none">
              {user?.name.charAt(0).toUpperCase()}
            </div>
            <h3 className="font-bold text-gray-900 text-base truncate">{user?.name}</h3>
            <p className="text-xs text-gray-400 capitalize font-medium mb-4">{user?.role}</p>
            
            <div className="border-t border-gray-100 pt-4 grid grid-cols-3 gap-2 text-center">
              <div>
                <span className="block text-sm font-extrabold text-gray-900">{courses.length}</span>
                <span className="text-[10px] text-gray-400 font-bold uppercase tracking-wider">Courses</span>
              </div>
              <div className="border-x border-gray-100">
                <span className="block text-sm font-extrabold text-gray-900">{classrooms.length}</span>
                <span className="text-[10px] text-gray-400 font-bold uppercase tracking-wider">Classes</span>
              </div>
              <div>
                <span className="block text-sm font-extrabold text-gray-900">{questions.length}</span>
                <span className="text-[10px] text-gray-400 font-bold uppercase tracking-wider">Posts</span>
              </div>
            </div>
          </div>

          {/* Quick Shortcuts */}
          <div className="bg-white border border-gray-150 rounded-2xl p-5 shadow-[0_2px_8px_rgba(0,0,0,0.02)]">
            <h4 className="text-xs font-bold text-gray-400 uppercase tracking-wider mb-4">Quick Navigation</h4>
            <nav className="space-y-1">
              <button
                onClick={() => navigate('/courses')}
                className="w-full flex items-center gap-3 px-3 py-2 text-sm font-semibold text-gray-600 hover:bg-gray-50 hover:text-violet-600 rounded-lg transition-all text-left"
              >
                <Compass size={18} className="text-gray-400" />
                Explore Courses
              </button>
              <button
                onClick={() => navigate('/classrooms')}
                className="w-full flex items-center gap-3 px-3 py-2 text-sm font-semibold text-gray-600 hover:bg-gray-50 hover:text-violet-600 rounded-lg transition-all text-left"
              >
                <School size={18} className="text-gray-400" />
                My Classrooms
              </button>
              <button
                onClick={() => navigate('/community')}
                className="w-full flex items-center gap-3 px-3 py-2 text-sm font-semibold text-gray-600 hover:bg-gray-50 hover:text-violet-600 rounded-lg transition-all text-left"
              >
                <Users size={18} className="text-gray-400" />
                Community Hub
              </button>
            </nav>
          </div>
        </div>

        {/* Center Column - Feed */}
        <div className="lg:col-span-2 space-y-6">
          
          {/* Post Composer (Like Facebook "What's on your mind?") */}
          <div className="bg-white border border-gray-150 rounded-2xl p-5 shadow-[0_2px_8px_rgba(0,0,0,0.02)]">
            <div className="flex gap-3 items-start">
              <div className="w-10 h-10 rounded-full bg-violet-100 border border-violet-200 flex items-center justify-center text-violet-600 font-extrabold text-md select-none shrink-0">
                {user?.name.charAt(0).toUpperCase()}
              </div>
              <div className="flex-1">
                <form onSubmit={handleSubmit(handlePostSubmit)} className="space-y-3">
                  <input
                    type="text"
                    placeholder="Ask a question or start a topic..."
                    className="w-full border-b border-gray-100 pb-2 outline-none text-sm text-gray-900 font-semibold placeholder-gray-455 focus:border-violet-600 transition-colors"
                    {...register('title')}
                  />
                  {errors.title && (
                    <p className="text-red-500 text-[11px] font-semibold">{errors.title.message}</p>
                  )}
                  
                  <textarea
                    placeholder={`What's on your mind, ${user?.name.split(' ')[0]}?`}
                    rows={2}
                    className="w-full resize-none border-none outline-none text-sm text-gray-500 placeholder-gray-400 mt-1"
                    {...register('content')}
                  />
                  {errors.content && (
                    <p className="text-red-500 text-[11px] font-semibold">{errors.content.message}</p>
                  )}

                  <div className="flex justify-between items-center pt-2 border-t border-gray-100">
                    <input
                      type="text"
                      placeholder="Tags (separated by comma)"
                      className="text-xs bg-gray-50 border border-gray-200 rounded-lg px-2.5 py-1.5 outline-none text-gray-600 focus:border-violet-500"
                      {...register('tags')}
                    />
                    
                    <button
                      type="submit"
                      disabled={isSubmitting}
                      className="px-4 py-2 bg-violet-600 hover:bg-violet-750 text-white font-bold text-xs rounded-xl shadow-sm hover:translate-y-[-1px] active:translate-y-[0] transition-all flex items-center gap-1.5"
                    >
                      {isSubmitting ? <Loader2 className="animate-spin" size={13} /> : <Plus size={13} />}
                      Share Post
                    </button>
                  </div>
                  {composerError && (
                    <p className="text-red-500 text-xs font-semibold text-center">{composerError}</p>
                  )}
                </form>
              </div>
            </div>
          </div>

          {/* Feed Filter Tabs */}
          <div className="flex gap-2 bg-gray-100 border border-gray-200 rounded-xl p-1">
            {(['all', 'live', 'courses', 'questions'] as const).map((tab) => (
              <button
                key={tab}
                onClick={() => setActiveTab(tab)}
                className={`flex-1 py-2 text-xs font-bold rounded-lg transition-all capitalize ${
                  activeTab === tab
                    ? 'bg-white text-violet-600 shadow-xs border border-gray-150'
                    : 'text-gray-500 hover:text-gray-700'
                }`}
              >
                {tab}
              </button>
            ))}
          </div>

          {/* Feed List */}
          {isLoading ? (
            <div className="flex flex-col items-center justify-center py-20 gap-3">
              <Loader2 className="animate-spin text-violet-600" size={32} />
              <span className="text-xs text-gray-400 font-semibold">Generating your feed...</span>
            </div>
          ) : fullFeed.length === 0 ? (
            <div className="bg-white border border-gray-150 rounded-2xl p-12 text-center shadow-[0_2px_8px_rgba(0,0,0,0.02)]">
              <Compass className="mx-auto text-gray-300 mb-2" size={40} />
              <h3 className="font-bold text-gray-750">Your feed is quiet</h3>
              <p className="text-xs text-gray-400 mt-1">Start by enrolling in courses or asking questions!</p>
            </div>
          ) : (
            <div className="space-y-4">
              {fullFeed.map((item) => {
                if (item.type === 'live') {
                  const data = item.data;
                  return (
                    <div
                      key={item.id}
                      className="bg-white border border-rose-100 rounded-2xl p-6 shadow-[0_4px_16px_rgba(244,63,94,0.03)] relative overflow-hidden"
                    >
                      {/* Live Indicator Badge */}
                      <div className="absolute top-4 right-4 flex items-center gap-1.5 bg-rose-50 border border-rose-100 text-rose-600 px-2.5 py-1 rounded-full text-[10px] font-black uppercase tracking-wider animate-[pulse_2s_infinite]">
                        <span className="w-1.5 h-1.5 rounded-full bg-rose-600 inline-block animate-ping"></span>
                        Live Now
                      </div>

                      <div className="flex gap-3 items-center text-rose-600 mb-3">
                        <Video size={18} />
                        <span className="text-xs font-bold uppercase tracking-widest">Active Live Broadcast</span>
                      </div>

                      <h3 className="text-lg font-black text-gray-900 tracking-tight leading-snug mb-1">{data.title}</h3>
                      <p className="text-xs text-gray-500 font-semibold mb-4">
                        Hosted inside <span className="text-violet-600">{data.classroomName}</span>
                      </p>

                      <div className="flex justify-between items-center pt-4 border-t border-gray-100">
                        <div className="text-xs text-gray-450 font-medium">
                          Instructor: <span className="font-semibold text-gray-750">{data.instructor}</span>
                          <span className="mx-2">•</span>
                          <span className="font-semibold text-rose-600">{data.attendees} watching</span>
                        </div>
                        
                        <button
                          onClick={() => navigate(`/classrooms/${data.classroomId}`)}
                          className="px-4 py-2 bg-rose-600 hover:bg-rose-700 text-white font-bold text-xs rounded-xl shadow-sm hover:translate-y-[-1px] active:translate-y-[0] transition-all flex items-center gap-1"
                        >
                          Join Stream
                          <ArrowRight size={12} />
                        </button>
                      </div>
                    </div>
                  );
                }

                if (item.type === 'course') {
                  const data = item.data;
                  return (
                    <div
                      key={item.id}
                      className="bg-white border border-gray-150 rounded-2xl p-6 shadow-[0_2px_8px_rgba(0,0,0,0.02)]"
                    >
                      <div className="flex gap-2 items-center text-violet-600 mb-3">
                        <BookOpen size={16} />
                        <span className="text-xs font-bold uppercase tracking-wider">New Course Published</span>
                      </div>

                      <h3 className="text-lg font-black text-gray-900 tracking-tight leading-snug mb-2">{data.title}</h3>
                      <p className="text-xs text-gray-450 leading-relaxed line-clamp-2 mb-4">{data.description}</p>

                      <div className="flex justify-between items-center pt-4 border-t border-gray-100">
                        <div className="flex items-center gap-1.5 text-xs text-gray-500 font-bold">
                          <span className="bg-gray-100 px-2 py-1 rounded text-gray-600 text-[10px] uppercase font-bold tracking-wide">
                            {data.category || 'General'}
                          </span>
                          <span>•</span>
                          <span className="text-gray-700 font-semibold">{data.instructorName || 'Lead Professor'}</span>
                        </div>

                        <button
                          onClick={() => navigate(`/courses/${data.id}`)}
                          className="text-xs font-bold text-violet-600 hover:text-violet-750 flex items-center gap-1 hover:underline transition-all"
                        >
                          View Syllabus
                          <ArrowRight size={13} />
                        </button>
                      </div>
                    </div>
                  );
                }

                if (item.type === 'classroom') {
                  const data = item.data;
                  return (
                    <div
                      key={item.id}
                      className="bg-white border border-gray-150 rounded-2xl p-6 shadow-[0_2px_8px_rgba(0,0,0,0.02)]"
                    >
                      <div className="flex gap-2 items-center text-indigo-600 mb-3">
                        <School size={16} />
                        <span className="text-xs font-bold uppercase tracking-wider">Classroom Space Created</span>
                      </div>

                      <h3 className="text-lg font-black text-gray-900 tracking-tight leading-snug mb-1">{data.name}</h3>
                      <p className="text-xs text-gray-500 font-semibold mb-4">
                        Code: <code className="bg-gray-50 border border-gray-200 px-1.5 py-0.5 rounded text-gray-600 font-mono text-[11px]">{data.inviteCode}</code>
                      </p>

                      <div className="flex justify-between items-center pt-4 border-t border-gray-100">
                        <span className="text-xs text-gray-500 font-medium">
                          Members: <span className="font-semibold text-gray-750">{data.memberCount || 0} enrolled</span>
                        </span>
                        
                        <button
                          onClick={() => navigate(`/classrooms/${data.id}`)}
                          className="px-3.5 py-2 bg-indigo-50 hover:bg-indigo-100 text-indigo-600 font-bold text-xs rounded-xl transition-all"
                        >
                          Enter Room
                        </button>
                      </div>
                    </div>
                  );
                }

                if (item.type === 'question') {
                  const data = item.data;
                  return (
                    <div
                      key={item.id}
                      className="bg-white border border-gray-150 rounded-2xl p-6 shadow-[0_2px_8px_rgba(0,0,0,0.02)]"
                    >
                      <div className="flex justify-between items-start mb-4">
                        <div className="flex gap-2.5 items-center">
                          <div className="w-8 h-8 rounded-full bg-violet-55 border border-violet-100 flex items-center justify-center text-violet-600 font-extrabold text-sm select-none">
                            {(data.authorName || 'Student').charAt(0).toUpperCase()}
                          </div>
                          <div>
                            <span className="block text-xs font-bold text-gray-900 leading-none mb-0.5">{data.authorName || 'Community Member'}</span>
                            <span className="text-[10px] text-gray-400 font-semibold">
                              {new Date(data.createdAt).toLocaleDateString()}
                            </span>
                          </div>
                        </div>

                        <span className="bg-violet-50 border border-violet-100 text-violet-600 px-2 py-0.5 rounded-full text-[9px] font-bold uppercase tracking-wider select-none">
                          Question
                        </span>
                      </div>

                      <h3 className="text-base font-bold text-gray-900 tracking-tight leading-snug mb-1.5">{data.title}</h3>
                      <p className="text-xs text-gray-500 leading-relaxed line-clamp-3 mb-4">{data.body}</p>

                      {data.tags && data.tags.length > 0 && (
                        <div className="flex flex-wrap gap-1.5 mb-4">
                          {data.tags.map((tag: string) => (
                            <span key={tag} className="text-[10px] font-bold text-gray-400 bg-gray-50 border border-gray-150 rounded px-1.5 py-0.5">
                              #{tag}
                            </span>
                          ))}
                        </div>
                      )}

                      <div className="flex justify-between items-center pt-4 border-t border-gray-100">
                        <div className="flex gap-4 text-gray-400">
                          <button className="flex items-center gap-1 hover:text-violet-600 transition-colors text-xs font-bold cursor-pointer">
                            <ThumbsUp size={14} />
                            <span>{data.upvoteCount || 0}</span>
                          </button>
                          <button
                            onClick={() => navigate(`/community/questions/${data.id}`)}
                            className="flex items-center gap-1 hover:text-violet-600 transition-colors text-xs font-bold cursor-pointer"
                          >
                            <MessageCircle size={14} />
                            <span>{data.answerCount || 0} Answers</span>
                          </button>
                        </div>

                        <button
                          onClick={() => navigate(`/community/questions/${data.id}`)}
                          className="text-xs font-extrabold text-violet-600 hover:text-violet-750 hover:underline cursor-pointer"
                        >
                          Join Discussion
                        </button>
                      </div>
                    </div>
                  );
                }

                return null;
              })}
            </div>
          )}
        </div>

        {/* Right Sidebar - Widgets */}
        <div className="hidden lg:block space-y-6">
          {/* Live Sessions Widgets */}
          <div className="bg-white border border-gray-150 rounded-2xl p-5 shadow-[0_2px_8px_rgba(0,0,0,0.02)]">
            <h4 className="text-xs font-bold text-gray-400 uppercase tracking-wider mb-4 flex items-center gap-1.5">
              <span className="w-2 h-2 rounded-full bg-rose-600 animate-ping"></span>
              Live Broadcasts
            </h4>
            
            {mockLiveSessions.length > 0 ? (
              <div className="space-y-4">
                {mockLiveSessions.map((ls) => (
                  <div key={ls.id} className="group relative">
                    <h5 className="text-xs font-extrabold text-gray-900 line-clamp-1 group-hover:text-rose-600 transition-colors cursor-pointer" onClick={() => navigate(`/classrooms/${ls.classroomId}`)}>
                      {ls.title}
                    </h5>
                    <p className="text-[10px] text-gray-400 font-semibold mb-1">{ls.classroomName}</p>
                    <div className="flex items-center justify-between text-[10px] text-rose-600 font-bold">
                      <span>{ls.attendees} attendees</span>
                      <button
                        onClick={() => navigate(`/classrooms/${ls.classroomId}`)}
                        className="text-rose-600 hover:underline flex items-center gap-0.5"
                      >
                        Join Live
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            ) : (
              <p className="text-xs text-gray-450">No live sessions now.</p>
            )}
          </div>

          {/* Popular Classrooms */}
          <div className="bg-white border border-gray-150 rounded-2xl p-5 shadow-[0_2px_8px_rgba(0,0,0,0.02)]">
            <h4 className="text-xs font-bold text-gray-400 uppercase tracking-wider mb-4 flex items-center gap-1.5">
              <TrendingUp size={14} className="text-violet-600" />
              My Classrooms
            </h4>
            
            {classrooms.length > 0 ? (
              <div className="space-y-3.5">
                {classrooms.slice(0, 4).map((c) => (
                  <div
                    key={c.id}
                    className="flex justify-between items-center gap-2 cursor-pointer group"
                    onClick={() => navigate(`/classrooms/${c.id}`)}
                  >
                    <div className="flex gap-2 items-center min-w-0">
                      <div className="w-8 h-8 rounded-lg bg-gray-50 border border-gray-200 flex items-center justify-center text-gray-500 shrink-0 group-hover:bg-violet-50 group-hover:border-violet-100 group-hover:text-violet-600 transition-colors">
                        <School size={15} />
                      </div>
                      <span className="text-xs font-bold text-gray-700 truncate group-hover:text-violet-600 transition-colors">
                        {c.name}
                      </span>
                    </div>
                    <ArrowRight size={12} className="text-gray-300 opacity-0 group-hover:opacity-100 group-hover:text-violet-600 transition-all transform translate-x-[-2px] group-hover:translate-x-0 shrink-0" />
                  </div>
                ))}
              </div>
            ) : (
              <p className="text-xs text-gray-450">Not enrolled in any classrooms.</p>
            )}
          </div>
        </div>

      </div>
    </div>
  );
};

export default HomePage;
