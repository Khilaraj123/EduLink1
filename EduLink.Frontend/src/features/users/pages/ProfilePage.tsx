import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import {
  ArrowLeft,
  AlertCircle,
  Lock,
  Globe,
  BadgeCheck,
  UserPlus,
  UserCheck,
  Pencil,
  BookOpen,
  MessageCircle,
  ThumbsUp,
  CheckCircle2,
  Calendar,
  Users,
  ArrowRight,
  Loader2,
  Camera,
} from 'lucide-react';
import { useProfile } from '../hooks/useProfile';
import { useAuth } from '../../auth/hooks/useAuth';
import { getProfileContent, updateMyProfileVisibility, uploadMyAvatar } from '../api/usersApi';
import ActivityStats from '../components/ActivityStats';

type ProfileTab = 'posts' | 'courses' | 'about';

const formatRelativeTime = (iso: string): string => {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return '—';
  const diffSec = Math.floor((Date.now() - date.getTime()) / 1000);
  if (diffSec < 60) return 'Just now';
  if (diffSec < 3600) return `${Math.floor(diffSec / 60)}m ago`;
  if (diffSec < 86400) return `${Math.floor(diffSec / 3600)}h ago`;
  if (diffSec < 604800) return `${Math.floor(diffSec / 86400)}d ago`;
  return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' });
};

export const ProfilePage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { user: currentUser } = useAuth();

  const userId = id && id !== 'me' ? id : currentUser?.id;

  const {
    profile,
    isLoadingProfile,
    profileError,
    activity,
    isLoadingActivity,
    isFollowing,
    isLoadingFollowing,
    followerCount,
    followingCount,
    follow,
    unfollow,
    isMe,
  } = useProfile(userId);

  const [activeTab, setActiveTab] = useState<ProfileTab>('posts');
  const [isTogglingVisibility, setIsTogglingVisibility] = useState(false);
  const [isUploadingAvatar, setIsUploadingAvatar] = useState(false);
  const [avatarError, setAvatarError] = useState<string | null>(null);

  const handleAvatarUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file || !isMe) return;
    setAvatarError(null);
    setIsUploadingAvatar(true);
    try {
      await uploadMyAvatar(file);
      await queryClient.invalidateQueries({ queryKey: ['profile', userId] });
      await queryClient.invalidateQueries({ queryKey: ['my-profile'] });
      await queryClient.invalidateQueries({ queryKey: ['people-directory'] });
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setAvatarError(msg || 'Failed to upload avatar.');
    } finally {
      setIsUploadingAvatar(false);
      e.target.value = '';
    }
  };

  const { data: content, isLoading: isLoadingContent } = useQuery({
    queryKey: ['profile-content', userId],
    queryFn: () => getProfileContent(userId!),
    enabled: Boolean(userId),
  });

  const isPublic = profile?.isPublic ?? true;
  const isFriend = Boolean(profile?.isFriend);
  const followsYou = Boolean(profile?.followsYou);
  const canViewContent = isMe || Boolean(profile?.canViewContent ?? content?.canViewContent ?? isPublic);

  useEffect(() => {
    document.title = isMe
      ? 'My Profile - EduLink'
      : profile?.fullName
        ? `${profile.fullName} - EduLink`
        : 'Profile - EduLink';
  }, [isMe, profile?.fullName]);

  const handleFollowToggle = async () => {
    try {
      if (isFollowing) {
        await unfollow();
      } else {
        await follow();
      }
      await queryClient.invalidateQueries({ queryKey: ['profile', userId] });
      await queryClient.invalidateQueries({ queryKey: ['profile-content', userId] });
      await queryClient.invalidateQueries({ queryKey: ['people-directory'] });
      await queryClient.invalidateQueries({ queryKey: ['home-feed'] });
    } catch (error) {
      console.error('Failed to toggle follow status:', error);
    }
  };

  const handleVisibilityToggle = async () => {
    if (!isMe || isTogglingVisibility) return;
    setIsTogglingVisibility(true);
    try {
      await updateMyProfileVisibility(!isPublic);
      await queryClient.invalidateQueries({ queryKey: ['profile', userId] });
      await queryClient.invalidateQueries({ queryKey: ['profile-content', userId] });
      await queryClient.invalidateQueries({ queryKey: ['people-directory'] });
      await queryClient.invalidateQueries({ queryKey: ['home-feed'] });
    } catch (error) {
      console.error('Failed to change visibility:', error);
    } finally {
      setIsTogglingVisibility(false);
    }
  };

  const initial = (profile?.fullName?.trim()?.charAt(0) || 'U').toUpperCase();
  const posts = content?.posts ?? [];
  const courses = content?.courses ?? [];

  return (
    <div className="max-w-4xl mx-auto text-left pb-12 space-y-5">
      <button
        type="button"
        onClick={() => navigate(-1)}
        className="inline-flex items-center gap-1.5 text-xs font-semibold text-[#6b7280] dark:text-[#94a3b8] hover:text-[#111827] dark:hover:text-[#f8fafc] cursor-pointer"
      >
        <ArrowLeft size={14} />
        <span>Back</span>
      </button>

      {isLoadingProfile ? (
        <div className="rounded-3xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] overflow-hidden animate-pulse">
          <div className="h-40 bg-[#e5e7eb] dark:bg-[#262d3d]" />
          <div className="p-6 space-y-3">
            <div className="h-6 w-48 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
            <div className="h-4 w-72 rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
          </div>
        </div>
      ) : profileError || !profile ? (
        <div
          role="alert"
          className="rounded-2xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 p-8 max-w-lg mx-auto text-center space-y-3"
        >
          <AlertCircle className="mx-auto text-[#dc2626] dark:text-[#f87171]" size={28} />
          <h2 className="!text-base !font-semibold !m-0 text-[#991b1b] dark:text-[#fecaca]">
            Profile not available
          </h2>
          <p className="text-xs text-[#b91c1c] dark:text-[#fca5a5]">
            {profileError?.message || 'This profile does not exist or is not visible.'}
          </p>
          <button
            type="button"
            onClick={() => navigate('/home')}
            className="h-9 px-4 rounded-full bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white cursor-pointer"
          >
            Go to Home
          </button>
        </div>
      ) : (
        <>
          {/* Social Profile Hero Card */}
          <section className="rounded-3xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] overflow-hidden shadow-xs">
            {/* Cover Banner */}
            <div className="h-32 sm:h-40 bg-gradient-to-r from-[#0f172a] via-[#1564bf] to-[#6d28d9] relative z-0" />

            <div className="px-5 sm:px-7 pb-6 relative z-10">
              {/* Avatar + Actions Row */}
              <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 -mt-12 sm:-mt-14 mb-4">
                <div className="relative shrink-0 w-24 h-24 sm:w-28 sm:h-28">
                  <div className="w-full h-full rounded-full border-4 border-white dark:border-[#161b26] bg-gradient-to-br from-[#1564bf] to-[#4f46e5] text-white text-3xl font-bold flex items-center justify-center overflow-hidden shadow-md select-none">
                    {profile.avatarUrl ? (
                      <img
                        src={profile.avatarUrl}
                        alt={profile.fullName}
                        className="w-full h-full object-cover"
                      />
                    ) : (
                      initial
                    )}
                  </div>

                  {isMe && (
                    <label
                      title="Upload profile picture"
                      className="absolute bottom-0.5 right-0.5 w-8 h-8 rounded-full bg-[#111827] hover:bg-[#1f2937] text-white border-2 border-white dark:border-[#161b26] flex items-center justify-center shadow cursor-pointer transition-colors"
                    >
                      {isUploadingAvatar ? (
                        <Loader2 size={14} className="animate-spin" />
                      ) : (
                        <Camera size={14} />
                      )}
                      <input
                        type="file"
                        accept="image/png,image/jpeg,image/gif,image/webp"
                        disabled={isUploadingAvatar}
                        onChange={handleAvatarUpload}
                        className="hidden"
                      />
                    </label>
                  )}
                </div>

                <div className="flex flex-wrap items-center gap-2">
                  {isMe ? (
                    <>
                      <button
                        type="button"
                        disabled={isTogglingVisibility}
                        onClick={handleVisibilityToggle}
                        className={`inline-flex items-center gap-1.5 h-9 px-4 rounded-full border text-xs font-semibold transition-colors cursor-pointer disabled:opacity-60 ${
                          isPublic
                            ? 'border-[#bbf7d0] dark:border-[#065f46] bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7] hover:bg-[#d1fae5]'
                            : 'border-[#cbd5e1] dark:border-[#334155] bg-[#f1f5f9] dark:bg-[#1f2738] text-[#334155] dark:text-[#e2e8f0] hover:bg-[#e2e8f0]'
                        }`}
                        title="Click to switch between Public and Private profile"
                      >
                        {isTogglingVisibility ? (
                          <Loader2 size={13} className="animate-spin" />
                        ) : isPublic ? (
                          <Globe size={13} />
                        ) : (
                          <Lock size={13} />
                        )}
                        <span>{isPublic ? 'Public Profile' : 'Private Profile'}</span>
                      </button>

                      <button
                        type="button"
                        onClick={() => navigate('/profile/edit')}
                        className="inline-flex items-center gap-1.5 h-9 px-4 rounded-full border border-[#e2e5ea] dark:border-[#334155] bg-white dark:bg-[#1b2336] hover:bg-[#f9fafb] dark:hover:bg-[#243047] text-xs font-semibold text-[#111827] dark:text-[#f8fafc] cursor-pointer"
                      >
                        <Pencil size={13} />
                        <span>Edit Profile</span>
                      </button>
                    </>
                  ) : (
                    <>
                      {isFriend && (
                        <span className="inline-flex items-center gap-1 h-9 px-3 rounded-full bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7] text-xs font-semibold">
                          <Users size={13} />
                          Friends
                        </span>
                      )}
                      <button
                        type="button"
                        disabled={isLoadingFollowing}
                        onClick={handleFollowToggle}
                        className={`inline-flex items-center gap-1.5 h-9 px-5 rounded-full text-xs font-semibold transition-colors cursor-pointer disabled:opacity-60 ${
                          isFollowing
                            ? 'border border-[#e2e5ea] dark:border-[#334155] bg-[#f8fafc] dark:bg-[#1f2738] text-[#111827] dark:text-[#f8fafc] hover:bg-[#fee2e2] hover:text-[#b91c1c] hover:border-[#fecaca]'
                            : 'bg-[#1564bf] hover:bg-[#1153a1] text-white'
                        }`}
                      >
                        {isFollowing ? <UserCheck size={14} /> : <UserPlus size={14} />}
                        <span>
                          {isFollowing ? 'Following' : followsYou ? 'Follow Back' : 'Follow'}
                        </span>
                      </button>
                    </>
                  )}
                </div>
              </div>

              {/* Name & Metadata */}
              <div className="space-y-2">
                {avatarError && (
                  <p role="alert" className="text-xs font-medium text-[#dc2626] dark:text-[#f87171]">
                    {avatarError}
                  </p>
                )}
                <div className="flex flex-wrap items-center gap-2">
                  <h1 className="!text-2xl !font-bold !m-0 text-[#111827] dark:text-[#f8fafc]">
                    {profile.fullName}
                  </h1>
                  {profile.isVerified && (
                    <BadgeCheck size={20} className="text-[#1564bf] shrink-0" />
                  )}
                  <span
                    className={`inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[11px] font-medium ${
                      isPublic
                        ? 'bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7]'
                        : 'bg-[#f3f4f6] dark:bg-[#272f42] text-[#6b7280] dark:text-[#94a3b8]'
                    }`}
                  >
                    {isPublic ? <Globe size={11} /> : <Lock size={11} />}
                    {isPublic ? 'Public' : 'Private'}
                  </span>
                </div>

                {canViewContent && profile.bio && (
                  <p className="text-sm text-[#374151] dark:text-[#cbd5e1] max-w-2xl leading-relaxed">
                    {profile.bio}
                  </p>
                )}

                <div className="flex flex-wrap items-center gap-x-5 gap-y-2 pt-1 text-xs text-[#6b7280] dark:text-[#94a3b8]">
                  <span className="inline-flex items-center gap-1.5">
                    <Calendar size={13} />
                    Joined {new Date(profile.createdAt).toLocaleDateString(undefined, { month: 'short', year: 'numeric' })}
                  </span>
                  {profile.role && (
                    <span className="capitalize font-medium text-[#4f46e5] dark:text-[#a5b4fc]">
                      {profile.role}
                    </span>
                  )}
                </div>

                {/* Inline Social Counters */}
                <div className="flex flex-wrap items-center gap-5 pt-2 text-sm tabular-nums">
                  <span>
                    <strong className="font-bold text-[#111827] dark:text-[#f8fafc]">{followerCount}</strong>{' '}
                    <span className="text-[#6b7280] dark:text-[#94a3b8] text-xs">Followers</span>
                  </span>
                  <span>
                    <strong className="font-bold text-[#111827] dark:text-[#f8fafc]">{followingCount}</strong>{' '}
                    <span className="text-[#6b7280] dark:text-[#94a3b8] text-xs">Following</span>
                  </span>
                  {canViewContent && (
                    <>
                      <span>
                        <strong className="font-bold text-[#111827] dark:text-[#f8fafc]">{posts.length}</strong>{' '}
                        <span className="text-[#6b7280] dark:text-[#94a3b8] text-xs">Posts</span>
                      </span>
                      <span>
                        <strong className="font-bold text-[#111827] dark:text-[#f8fafc]">{courses.length}</strong>{' '}
                        <span className="text-[#6b7280] dark:text-[#94a3b8] text-xs">Courses</span>
                      </span>
                    </>
                  )}
                </div>
              </div>
            </div>

            {/* Profile Tabs */}
            <nav className="flex items-center border-t border-[#e5e7eb] dark:border-[#262d3d] px-4 sm:px-6 overflow-x-auto">
              {(
                [
                  { id: 'posts', label: 'Posts' },
                  { id: 'courses', label: 'Courses' },
                  { id: 'about', label: 'About & Stats' },
                ] as const
              ).map((tab) => {
                const active = activeTab === tab.id;
                return (
                  <button
                    key={tab.id}
                    type="button"
                    onClick={() => setActiveTab(tab.id)}
                    className={`relative px-4 py-3.5 text-sm font-semibold whitespace-nowrap transition-colors cursor-pointer ${
                      active
                        ? 'text-[#1564bf] dark:text-[#60a5fa]'
                        : 'text-[#6b7280] dark:text-[#94a3b8] hover:text-[#111827] dark:hover:text-[#f8fafc]'
                    }`}
                  >
                    {tab.label}
                    {active && (
                      <span className="absolute bottom-0 left-2 right-2 h-[2.5px] rounded-full bg-[#1564bf] dark:bg-[#60a5fa]" />
                    )}
                  </button>
                );
              })}
            </nav>
          </section>

          {/* Content Area or Private Lock */}
          {!canViewContent ? (
            <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-12 text-center space-y-3">
              <div className="w-14 h-14 rounded-full bg-[#f3f4f6] dark:bg-[#222938] text-[#6b7280] dark:text-[#94a3b8] flex items-center justify-center mx-auto">
                <Lock size={24} />
              </div>
              <h2 className="!text-lg !font-bold !m-0 text-[#111827] dark:text-[#f8fafc]">
                This profile is private
              </h2>
              <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] max-w-md mx-auto">
                {followsYou
                  ? `${profile.fullName} follows you! Follow them back to become friends and view their posts, courses, and activity.`
                  : `Follow each other with ${profile.fullName} to become friends and view their posts, courses, and activity.`}
              </p>
            </div>
          ) : isLoadingContent && activeTab !== 'about' ? (
            <div className="space-y-3 animate-pulse">
              {[0, 1].map((i) => (
                <div key={i} className="h-32 rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26]" />
              ))}
            </div>
          ) : activeTab === 'posts' ? (
            posts.length === 0 ? (
              <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-10 text-center text-sm text-[#6b7280] dark:text-[#94a3b8]">
                No posts yet.
              </div>
            ) : (
              <div className="space-y-3">
                {posts.map((post) => (
                  <article
                    key={post.id}
                    className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] border-l-4 border-l-[#0284c7] bg-[#ffffff] dark:bg-[#161b26] p-5 space-y-2.5"
                  >
                    <div className="flex items-center justify-between gap-2 text-xs text-[#6b7280] dark:text-[#94a3b8]">
                      <span>{formatRelativeTime(post.createdAt)}</span>
                      {post.isAnswered && (
                        <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7] text-[11px] font-medium">
                          <CheckCircle2 size={12} />
                          Answered
                        </span>
                      )}
                    </div>
                    <button
                      type="button"
                      onClick={() => navigate(`/community/questions/${post.id}`)}
                      className="block w-full text-left cursor-pointer group space-y-1"
                    >
                      <h3 className="text-[15px] font-semibold text-[#111827] dark:text-[#f8fafc] group-hover:text-[#0284c7] transition-colors">
                        {post.title}
                      </h3>
                      <p className="text-[13px] text-[#4b5563] dark:text-[#cbd5e1] line-clamp-3">
                        {post.body}
                      </p>
                    </button>
                    {post.images.length > 0 && (
                      <div className={`grid gap-1.5 ${post.images.length === 1 ? 'grid-cols-1' : 'grid-cols-2'}`}>
                        {post.images.map((url) => (
                          <img
                            key={url}
                            src={url}
                            alt={post.title}
                            className={`w-full rounded-xl object-cover border border-[#e5e7eb] dark:border-[#262d3d] ${
                              post.images.length === 1 ? 'max-h-72' : 'h-40'
                            }`}
                          />
                        ))}
                      </div>
                    )}
                    <div className="flex items-center justify-between pt-2 border-t border-[#f1f3f5] dark:border-[#222938] text-xs text-[#6b7280] dark:text-[#94a3b8]">
                      <div className="flex items-center gap-4 tabular-nums">
                        <span className="inline-flex items-center gap-1">
                          <ThumbsUp size={13} />
                          {post.upvoteCount}
                        </span>
                        <span className="inline-flex items-center gap-1">
                          <MessageCircle size={13} />
                          {post.answerCount} answers
                        </span>
                      </div>
                      <button
                        type="button"
                        onClick={() => navigate(`/community/questions/${post.id}`)}
                        className="inline-flex items-center gap-1 font-medium text-[#0284c7] hover:underline cursor-pointer"
                      >
                        View thread
                        <ArrowRight size={13} />
                      </button>
                    </div>
                  </article>
                ))}
              </div>
            )
          ) : activeTab === 'courses' ? (
            courses.length === 0 ? (
              <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-10 text-center text-sm text-[#6b7280] dark:text-[#94a3b8]">
                No courses published yet.
              </div>
            ) : (
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                {courses.map((course) => (
                  <article
                    key={course.id}
                    className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] overflow-hidden flex flex-col"
                  >
                    <button
                      type="button"
                      onClick={() => navigate(`/courses/${course.id}`)}
                      className="relative aspect-[16/9] w-full bg-gradient-to-br from-[#0f172a] via-[#1d4ed8] to-[#0ea5e9] overflow-hidden cursor-pointer"
                    >
                      {course.thumbnailUrl ? (
                        <img src={course.thumbnailUrl} alt={course.title} className="w-full h-full object-cover" />
                      ) : (
                        <div className="w-full h-full flex items-center justify-center text-white/85">
                          <BookOpen size={36} />
                        </div>
                      )}
                      <span className="absolute top-2.5 right-2.5 px-2.5 py-0.5 rounded-full bg-black/75 text-white text-xs font-bold tabular-nums">
                        {course.price > 0 ? `$${course.price}` : 'Free'}
                      </span>
                    </button>
                    <div className="p-4 flex-1 flex flex-col justify-between gap-3">
                      <div className="space-y-1">
                        <div className="flex items-center gap-1.5 text-[11px] font-semibold text-[#1564bf] dark:text-[#60a5fa]">
                          <span>{course.level}</span>
                          {course.status !== 'Published' && (
                            <span className="px-1.5 py-0.5 rounded bg-[#fef3c7] text-[#b45309]">
                              {course.status}
                            </span>
                          )}
                        </div>
                        <h3 className="text-[15px] font-bold text-[#111827] dark:text-[#f8fafc] line-clamp-1">
                          {course.title}
                        </h3>
                        <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] line-clamp-2">
                          {course.description}
                        </p>
                      </div>
                      <button
                        type="button"
                        onClick={() => navigate(`/courses/${course.id}`)}
                        className="inline-flex items-center justify-center gap-1.5 h-8 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-xs font-semibold text-white cursor-pointer"
                      >
                        View Course
                        <ArrowRight size={13} />
                      </button>
                    </div>
                  </article>
                ))}
              </div>
            )
          ) : (
            <section className="space-y-4">
              {profile.bio && (
                <div className="rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 space-y-1.5">
                  <h2 className="!text-sm !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">Bio</h2>
                  <p className="text-sm text-[#4b5563] dark:text-[#cbd5e1] leading-relaxed">{profile.bio}</p>
                </div>
              )}
              <ActivityStats activity={activity} isLoading={isLoadingActivity} />
            </section>
          )}
        </>
      )}
    </div>
  );
};

export default ProfilePage;
