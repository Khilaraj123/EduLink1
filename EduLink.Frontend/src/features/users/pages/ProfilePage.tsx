import React, { useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ArrowLeft, AlertCircle } from 'lucide-react';
import { useProfile } from '../hooks/useProfile';
import { useAuth } from '../../auth/hooks/useAuth';
import ProfileHeader from '../components/ProfileHeader';
import ActivityStats from '../components/ActivityStats';

export const ProfilePage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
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
    } catch (error) {
      console.error('Failed to toggle follow status:', error);
    }
  };

  return (
    <div className="max-w-7xl mx-auto text-left space-y-6 pb-8">
      {/* Header Toolbar */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            {isMe ? 'My Profile' : profile?.fullName || 'Profile'}
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            {isMe
              ? 'View your account details, followers, and learning activity.'
              : 'Member profile, connections, and activity overview.'}
          </p>
        </div>

        <button
          type="button"
          onClick={() => navigate(-1)}
          className="inline-flex items-center justify-center gap-1.5 h-9 px-3.5 rounded-lg border border-[#e2e5ea] dark:border-[#334155] bg-[#ffffff] dark:bg-[#1b2336] hover:bg-[#f9fafb] dark:hover:bg-[#243047] text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] transition-colors cursor-pointer shrink-0 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf]"
        >
          <ArrowLeft size={14} />
          <span>Back</span>
        </button>
      </header>

      {/* Loading Skeleton */}
      {isLoadingProfile && (
        <div className="space-y-6 animate-pulse" aria-busy="true" aria-label="Loading profile">
          <div className="h-44 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-6" />
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            {[0, 1, 2, 3].map((i) => (
              <div
                key={i}
                className="h-24 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5"
              />
            ))}
          </div>
        </div>
      )}

      {/* Error State */}
      {profileError && (
        <div
          role="alert"
          className="rounded-xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 p-6 max-w-lg mx-auto text-center space-y-3"
        >
          <AlertCircle className="mx-auto text-[#dc2626] dark:text-[#f87171]" size={28} />
          <div className="space-y-1">
            <h2 className="!text-base !font-semibold !m-0 text-[#991b1b] dark:text-[#fecaca]">
              Failed to load profile
            </h2>
            <p className="text-xs text-[#b91c1c] dark:text-[#fca5a5]">{profileError.message}</p>
          </div>
          <button
            type="button"
            onClick={() => navigate('/home')}
            className="inline-flex items-center justify-center h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
          >
            Go to Home
          </button>
        </div>
      )}

      {/* Profile Content */}
      {!isLoadingProfile && !profileError && profile && (
        <div className="space-y-6">
          <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] overflow-hidden">
            <ProfileHeader
              profile={profile}
              isMe={isMe}
              isFollowing={isFollowing}
              followerCount={followerCount}
              followingCount={followingCount}
              isLoading={isLoadingProfile}
              isFollowingLoading={isLoadingFollowing}
              onFollowToggle={handleFollowToggle}
            />
          </div>

          <section aria-label="Activity and metrics" className="space-y-4">
            <div className="flex items-center justify-between pb-3 border-b border-[#e5e7eb] dark:border-[#262d3d]">
              <h2 className="!text-[16px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                Activity &amp; Metrics
              </h2>
            </div>
            <ActivityStats activity={activity} isLoading={isLoadingActivity} />
          </section>
        </div>
      )}
    </div>
  );
};

export default ProfilePage;
