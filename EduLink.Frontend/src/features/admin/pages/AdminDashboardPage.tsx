import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Users,
  BookOpen,
  GraduationCap,
  ShieldAlert,
  FileText,
  UserCheck,
  RefreshCw,
  ArrowRight,
  AlertCircle,
  CheckCircle2,
  Clock,
  Activity,
} from 'lucide-react';
import { getPlatformStats, getContentFlags, getAuditLogs } from '../api/adminApi';
import type { PlatformStats, ContentFlag, AuditLog } from '../types/admin.types';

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

interface DonutGaugeProps {
  percent: number;
  label: string;
  strokeColor: string;
}

const DonutGauge: React.FC<DonutGaugeProps> = ({ percent, label, strokeColor }) => {
  const clamped = Math.max(0, Math.min(100, percent));
  const radius = 50;
  const circumference = 2 * Math.PI * radius;
  const offset = circumference * (1 - clamped / 100);

  return (
    <div className="relative w-32 h-32 flex items-center justify-center shrink-0">
      <svg className="w-full h-full -rotate-90" viewBox="0 0 120 120" aria-hidden="true">
        <circle
          cx="60"
          cy="60"
          r={radius}
          fill="none"
          strokeWidth="10"
          className="stroke-[#eef0f3] dark:stroke-[#262d3d]"
        />
        <circle
          cx="60"
          cy="60"
          r={radius}
          fill="none"
          strokeWidth="10"
          stroke={strokeColor}
          strokeDasharray={circumference}
          strokeDashoffset={offset}
          strokeLinecap="round"
          className="transition-all duration-500 ease-out"
        />
      </svg>
      <div className="absolute inset-0 flex flex-col items-center justify-center">
        <span className="text-2xl font-semibold tracking-tight tabular-nums text-[#111827] dark:text-[#f8fafc]">
          {Math.round(clamped)}%
        </span>
        <span className="text-[11px] font-medium text-[#6b7280] dark:text-[#94a3b8]">
          {label}
        </span>
      </div>
    </div>
  );
};

export const AdminDashboardPage: React.FC = () => {
  const navigate = useNavigate();
  const [stats, setStats] = useState<PlatformStats | null>(null);
  const [flags, setFlags] = useState<ContentFlag[]>([]);
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadDashboard = useCallback(async (isRefresh = false) => {
    if (isRefresh) {
      setRefreshing(true);
    } else {
      setLoading(true);
    }
    setError(null);

    try {
      const [statsRes, flagsRes, logsRes] = await Promise.allSettled([
        getPlatformStats(),
        getContentFlags(),
        getAuditLogs(),
      ]);

      if (statsRes.status === 'fulfilled') {
        setStats(statsRes.value);
      } else {
        console.error(statsRes.reason);
        setError('Unable to load platform statistics. Please try again.');
      }

      if (flagsRes.status === 'fulfilled') {
        setFlags(flagsRes.value);
      }

      if (logsRes.status === 'fulfilled') {
        setLogs(logsRes.value);
      }
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  }, []);

  useEffect(() => {
    document.title = 'Admin Dashboard - EduLink';
    loadDashboard();
  }, [loadDashboard]);

  if (loading) {
    return (
      <div className="max-w-7xl mx-auto space-y-6 animate-pulse" aria-busy="true" aria-label="Loading admin dashboard">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
          <div className="space-y-2">
            <div className="h-7 w-48 rounded-lg bg-[#e5e7eb] dark:bg-[#262d3d]" />
            <div className="h-4 w-72 rounded-md bg-[#eef0f3] dark:bg-[#1e2534]" />
          </div>
          <div className="flex gap-2.5">
            <div className="h-9 w-24 rounded-lg bg-[#e5e7eb] dark:bg-[#262d3d]" />
            <div className="h-9 w-32 rounded-lg bg-[#e5e7eb] dark:bg-[#262d3d]" />
            <div className="h-9 w-28 rounded-lg bg-[#e5e7eb] dark:bg-[#262d3d]" />
          </div>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
          {[0, 1, 2, 3].map((i) => (
            <div key={i} className="h-28 rounded-xl bg-[#ffffff] dark:bg-[#161b26] border border-[#e5e7eb] dark:border-[#262d3d] p-5" />
          ))}
        </div>
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-4">
          {[0, 1, 2].map((i) => (
            <div key={i} className="h-64 rounded-xl bg-[#ffffff] dark:bg-[#161b26] border border-[#e5e7eb] dark:border-[#262d3d] p-6" />
          ))}
        </div>
      </div>
    );
  }

  if (!stats) {
    return (
      <div className="max-w-lg mx-auto py-20 px-4">
        <div
          role="alert"
          className="rounded-xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 p-6 text-center space-y-4"
        >
          <AlertCircle className="mx-auto text-[#dc2626] dark:text-[#f87171]" size={28} />
          <div className="space-y-1">
            <h2 className="!text-base !font-semibold !m-0 text-[#991b1b] dark:text-[#fecaca]">
              Failed to load dashboard
            </h2>
            <p className="text-sm text-[#b91c1c] dark:text-[#fca5a5]">
              {error || 'An unexpected error occurred while fetching platform metrics.'}
            </p>
          </div>
          <button
            type="button"
            onClick={() => loadDashboard()}
            className="inline-flex items-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[#ffffff] text-sm font-medium transition-colors cursor-pointer"
          >
            <RefreshCw size={15} />
            Retry
          </button>
        </div>
      </div>
    );
  }

  const studentPercent = stats.totalUsers > 0 ? (stats.studentCount / stats.totalUsers) * 100 : 0;
  const instructorPercent = stats.totalUsers > 0 ? (stats.instructorCount / stats.totalUsers) * 100 : 0;
  const adminPercent = stats.totalUsers > 0 ? (stats.adminCount / stats.totalUsers) * 100 : 0;
  const verifiedPercent = stats.totalUsers > 0 ? (stats.verifiedUsers / stats.totalUsers) * 100 : 0;
  const coursePublishPercent = stats.totalCourses > 0 ? (stats.publishedCourses / stats.totalCourses) * 100 : 0;
  const enrollmentCompletionPercent = stats.totalEnrollments > 0 ? (stats.completedEnrollments / stats.totalEnrollments) * 100 : 0;

  const pendingFlags = flags.filter((f) => f.status === 'Pending');
  const recentFlags = flags.slice(0, 4);
  const recentLogs = logs.slice(0, 5);

  const kpiCards = [
    {
      label: 'Total Users',
      value: stats.totalUsers.toLocaleString(),
      meta: `${stats.activeUsers.toLocaleString()} active`,
      subMeta: stats.inactiveUsers > 0 ? `${stats.inactiveUsers.toLocaleString()} inactive` : 'All active',
      icon: Users,
      iconBg: 'bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1564bf] dark:text-[#60a5fa]',
      badgeClass: 'text-[#047857] dark:text-[#34d399] bg-[#ecfdf5] dark:bg-[#064e3b]/40',
    },
    {
      label: 'Courses',
      value: stats.totalCourses.toLocaleString(),
      meta: `${stats.publishedCourses.toLocaleString()} published`,
      subMeta: `${Math.max(0, stats.totalCourses - stats.publishedCourses).toLocaleString()} draft`,
      icon: BookOpen,
      iconBg: 'bg-[#eef2ff] dark:bg-[#312e81]/40 text-[#4f46e5] dark:text-[#818cf8]',
      badgeClass: 'text-[#1d4ed8] dark:text-[#60a5fa] bg-[#eff6ff] dark:bg-[#1e3a5f]/40',
    },
    {
      label: 'Enrollments',
      value: stats.totalEnrollments.toLocaleString(),
      meta: `${stats.completedEnrollments.toLocaleString()} completed`,
      subMeta: `${Math.round(enrollmentCompletionPercent)}% rate`,
      icon: GraduationCap,
      iconBg: 'bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#059669] dark:text-[#34d399]',
      badgeClass: 'text-[#047857] dark:text-[#34d399] bg-[#ecfdf5] dark:bg-[#064e3b]/40',
    },
    {
      label: 'Verified Users',
      value: stats.verifiedUsers.toLocaleString(),
      meta: `${Math.round(verifiedPercent)}% verified`,
      subMeta: `${Math.max(0, stats.totalUsers - stats.verifiedUsers).toLocaleString()} pending`,
      icon: UserCheck,
      iconBg: 'bg-[#fffbeb] dark:bg-[#78350f]/35 text-[#d97706] dark:text-[#fbbf24]',
      badgeClass: 'text-[#b45309] dark:text-[#fbbf24] bg-[#fffbeb] dark:bg-[#78350f]/35',
    },
  ];

  const roleBreakdown = [
    {
      label: 'Students',
      count: stats.studentCount,
      percent: studentPercent,
      color: '#1564bf',
    },
    {
      label: 'Instructors',
      count: stats.instructorCount,
      percent: instructorPercent,
      color: '#6366f1',
    },
    {
      label: 'Administrators',
      count: stats.adminCount,
      percent: adminPercent,
      color: '#f79d00',
    },
  ];

  return (
    <div className="max-w-7xl mx-auto space-y-6 text-left pb-6">
      {/* Header Toolbar */}
      <header className="flex flex-col md:flex-row md:items-center justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            Admin Overview
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            Platform health, user distribution, moderation queue, and recent audit activity.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2.5">
          <button
            type="button"
            onClick={() => loadDashboard(true)}
            disabled={refreshing}
            className="inline-flex items-center gap-2 h-9 px-3.5 rounded-lg border border-[#e2e5ea] dark:border-[#334155] bg-[#ffffff] dark:bg-[#1b2336] hover:bg-[#f9fafb] dark:hover:bg-[#243047] text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] transition-colors cursor-pointer disabled:opacity-60 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf]"
            aria-label="Refresh platform statistics"
          >
            <RefreshCw size={14} className={refreshing ? 'animate-spin' : ''} />
            <span>Refresh</span>
          </button>

          <button
            type="button"
            onClick={() => navigate('/admin/moderation')}
            className="inline-flex items-center gap-2 h-9 px-3.5 rounded-lg border border-[#e2e5ea] dark:border-[#334155] bg-[#ffffff] dark:bg-[#1b2336] hover:bg-[#f9fafb] dark:hover:bg-[#243047] text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] transition-colors cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf]"
          >
            <ShieldAlert size={15} className="text-[#d97706] dark:text-[#fbbf24]" />
            <span>Moderation</span>
            {pendingFlags.length > 0 && (
              <span className="inline-flex items-center justify-center min-w-[20px] h-5 px-1.5 rounded-full bg-[#fef3c7] dark:bg-[#78350f]/60 text-[#b45309] dark:text-[#fde68a] text-[11px] font-semibold tabular-nums">
                {pendingFlags.length}
              </span>
            )}
          </button>

          <button
            type="button"
            onClick={() => navigate('/admin/audit-logs')}
            className="inline-flex items-center gap-2 h-9 px-3.5 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf] focus-visible:ring-offset-2"
          >
            <FileText size={15} />
            <span>Audit Logs</span>
          </button>
        </div>
      </header>

      {/* KPI Status Strip */}
      <section aria-label="Key platform metrics" className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
        {kpiCards.map((card) => {
          const Icon = card.icon;
          return (
            <div
              key={card.label}
              className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
            >
              <div className="flex items-start justify-between gap-3">
                <span className="text-[13px] font-medium text-[#6b7280] dark:text-[#94a3b8]">
                  {card.label}
                </span>
                <span className={`inline-flex h-8 w-8 items-center justify-center rounded-lg shrink-0 ${card.iconBg}`}>
                  <Icon size={16} strokeWidth={2} />
                </span>
              </div>

              <div className="mt-3 flex items-baseline justify-between gap-2">
                <span className="text-[28px] leading-none font-semibold tracking-tight tabular-nums text-[#111827] dark:text-[#f8fafc]">
                  {card.value}
                </span>
                <span className={`inline-flex items-center px-2 py-0.5 rounded-md text-[11px] font-medium tabular-nums ${card.badgeClass}`}>
                  {card.meta}
                </span>
              </div>

              <p className="mt-2.5 text-xs text-[#9ca3af] dark:text-[#64748b] tabular-nums">
                {card.subMeta}
              </p>
            </div>
          );
        })}
      </section>

      {/* Analytics Row */}
      <section aria-label="Platform analytics" className="grid grid-cols-1 lg:grid-cols-3 gap-4">
        {/* User Role Distribution */}
        <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-6 flex flex-col justify-between">
          <div>
            <h2 className="!text-[15px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
              User Role Distribution
            </h2>
            <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1">
              Breakdown across {stats.totalUsers.toLocaleString()} registered accounts.
            </p>

            {/* Stacked proportion bar */}
            <div
              className="mt-5 flex h-2.5 w-full overflow-hidden rounded-full bg-[#eef0f3] dark:bg-[#262d3d]"
              role="img"
              aria-label={`Students ${Math.round(studentPercent)}%, Instructors ${Math.round(instructorPercent)}%, Administrators ${Math.round(adminPercent)}%`}
            >
              {roleBreakdown.map((role) => (
                <div
                  key={role.label}
                  className="h-full transition-all duration-500 ease-out"
                  style={{ width: `${role.percent}%`, backgroundColor: role.color }}
                />
              ))}
            </div>

            {/* Clean legend rows */}
            <div className="mt-5 divide-y divide-[#f1f3f5] dark:divide-[#222938]">
              {roleBreakdown.map((role) => (
                <div key={role.label} className="flex items-center justify-between py-2.5 text-[13px]">
                  <div className="flex items-center gap-2.5">
                    <span
                      className="h-2.5 w-2.5 rounded-full shrink-0"
                      style={{ backgroundColor: role.color }}
                      aria-hidden="true"
                    />
                    <span className="font-medium text-[#374151] dark:text-[#e2e8f0]">
                      {role.label}
                    </span>
                  </div>
                  <div className="flex items-center gap-3 tabular-nums">
                    <span className="font-semibold text-[#111827] dark:text-[#f8fafc]">
                      {role.count.toLocaleString()}
                    </span>
                    <span className="w-10 text-right text-xs text-[#6b7280] dark:text-[#94a3b8]">
                      {Math.round(role.percent)}%
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Course Publishing Rate */}
        <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-6 flex flex-col justify-between">
          <div>
            <h2 className="!text-[15px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
              Course Publishing Rate
            </h2>
            <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1">
              Share of created courses live to students.
            </p>
          </div>

          <div className="flex justify-center py-5">
            <DonutGauge
              percent={coursePublishPercent}
              label="Published"
              strokeColor="#1564bf"
            />
          </div>

          <div className="flex items-center justify-between pt-4 border-t border-[#f1f3f5] dark:border-[#222938] text-xs tabular-nums">
            <span className="text-[#6b7280] dark:text-[#94a3b8]">
              Published: <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{stats.publishedCourses.toLocaleString()}</strong>
            </span>
            <span className="text-[#6b7280] dark:text-[#94a3b8]">
              Draft/Archived: <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{Math.max(0, stats.totalCourses - stats.publishedCourses).toLocaleString()}</strong>
            </span>
          </div>
        </div>

        {/* Enrollment Completion Rate */}
        <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-6 flex flex-col justify-between">
          <div>
            <h2 className="!text-[15px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
              Enrollment Completion
            </h2>
            <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1">
              Ratio of completed student enrollments.
            </p>
          </div>

          <div className="flex justify-center py-5">
            <DonutGauge
              percent={enrollmentCompletionPercent}
              label="Completed"
              strokeColor="#10b981"
            />
          </div>

          <div className="flex items-center justify-between pt-4 border-t border-[#f1f3f5] dark:border-[#222938] text-xs tabular-nums">
            <span className="text-[#6b7280] dark:text-[#94a3b8]">
              Completed: <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{stats.completedEnrollments.toLocaleString()}</strong>
            </span>
            <span className="text-[#6b7280] dark:text-[#94a3b8]">
              In progress: <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{Math.max(0, stats.totalEnrollments - stats.completedEnrollments).toLocaleString()}</strong>
            </span>
          </div>
        </div>
      </section>

      {/* Operational Split Row: Moderation Queue & Recent Audit Logs */}
      <section aria-label="Operations and activity" className="grid grid-cols-1 xl:grid-cols-5 gap-4">
        {/* Moderation Queue Snapshot */}
        <div className="xl:col-span-2 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] flex flex-col">
          <div className="flex items-center justify-between gap-2 px-5 py-4 border-b border-[#f1f3f5] dark:border-[#222938]">
            <div className="flex items-center gap-2">
              <ShieldAlert size={16} className="text-[#d97706] dark:text-[#fbbf24]" />
              <h2 className="!text-[15px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                Moderation Queue
              </h2>
            </div>
            <button
              type="button"
              onClick={() => navigate('/admin/moderation')}
              className="inline-flex items-center gap-1 text-xs font-medium text-[#1564bf] dark:text-[#60a5fa] hover:underline cursor-pointer"
            >
              View all
              <ArrowRight size={13} />
            </button>
          </div>

          {recentFlags.length === 0 ? (
            <div className="flex-1 flex flex-col items-center justify-center p-8 text-center">
              <CheckCircle2 size={24} className="text-[#10b981] mb-2" />
              <p className="text-sm font-medium text-[#111827] dark:text-[#f8fafc]">
                Queue is clear
              </p>
              <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1">
                No content flags need attention right now.
              </p>
            </div>
          ) : (
            <div className="divide-y divide-[#f1f3f5] dark:divide-[#222938]">
              {recentFlags.map((flag) => {
                const statusBadge =
                  flag.status === 'Pending'
                    ? 'bg-[#fffbeb] dark:bg-[#78350f]/40 text-[#b45309] dark:text-[#fde68a]'
                    : flag.status === 'Resolved'
                      ? 'bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7]'
                      : 'bg-[#f3f4f6] dark:bg-[#272f42] text-[#4b5563] dark:text-[#94a3b8]';

                return (
                  <div
                    key={flag.id}
                    className="px-5 py-3.5 flex items-start justify-between gap-3 hover:bg-[#fafafa] dark:hover:bg-[#1b2336]/60 transition-colors"
                  >
                    <div className="min-w-0">
                      <p className="text-[13px] font-medium text-[#111827] dark:text-[#f8fafc] truncate">
                        {flag.reason}
                      </p>
                      <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-0.5 flex items-center gap-1.5">
                        <span className="truncate">{flag.targetType}</span>
                        <span aria-hidden="true">·</span>
                        <span className="inline-flex items-center gap-1 tabular-nums shrink-0">
                          <Clock size={11} />
                          {formatRelativeTime(flag.createdAt)}
                        </span>
                      </p>
                    </div>
                    <span className={`shrink-0 px-2 py-0.5 rounded-md text-[11px] font-medium ${statusBadge}`}>
                      {flag.status}
                    </span>
                  </div>
                );
              })}
            </div>
          )}
        </div>

        {/* Recent Audit Activity Table */}
        <div className="xl:col-span-3 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] flex flex-col">
          <div className="flex items-center justify-between gap-2 px-5 py-4 border-b border-[#f1f3f5] dark:border-[#222938]">
            <div className="flex items-center gap-2">
              <Activity size={16} className="text-[#1564bf] dark:text-[#60a5fa]" />
              <h2 className="!text-[15px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                Recent Audit Logs
              </h2>
            </div>
            <button
              type="button"
              onClick={() => navigate('/admin/audit-logs')}
              className="inline-flex items-center gap-1 text-xs font-medium text-[#1564bf] dark:text-[#60a5fa] hover:underline cursor-pointer"
            >
              View all
              <ArrowRight size={13} />
            </button>
          </div>

          {recentLogs.length === 0 ? (
            <div className="flex-1 flex flex-col items-center justify-center p-8 text-center">
              <FileText size={24} className="text-[#9ca3af] mb-2" />
              <p className="text-sm font-medium text-[#111827] dark:text-[#f8fafc]">
                No recent activity
              </p>
              <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1">
                Administrative actions will appear here automatically.
              </p>
            </div>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="border-b border-[#f1f3f5] dark:border-[#222938] text-[11px] font-semibold uppercase tracking-wider text-[#6b7280] dark:text-[#94a3b8]">
                    <th className="px-5 py-2.5">Action</th>
                    <th className="px-5 py-2.5">Entity</th>
                    <th className="px-5 py-2.5">Actor</th>
                    <th className="px-5 py-2.5 text-right">Time</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-[#f1f3f5] dark:divide-[#222938] text-[13px]">
                  {recentLogs.map((log) => (
                    <tr
                      key={log.id}
                      className="hover:bg-[#fafafa] dark:hover:bg-[#1b2336]/60 transition-colors"
                    >
                      <td className="px-5 py-3 font-medium text-[#111827] dark:text-[#f8fafc] whitespace-nowrap">
                        {log.action}
                      </td>
                      <td className="px-5 py-3 text-[#4b5563] dark:text-[#cbd5e1] whitespace-nowrap">
                        <span className="inline-flex items-center px-2 py-0.5 rounded-md bg-[#f3f4f6] dark:bg-[#272f42] text-[11px] font-medium">
                          {log.entityType}
                        </span>
                      </td>
                      <td className="px-5 py-3 text-[#6b7280] dark:text-[#94a3b8] max-w-[180px] truncate">
                        {log.userEmail || 'System'}
                      </td>
                      <td className="px-5 py-3 text-right text-xs text-[#9ca3af] dark:text-[#64748b] whitespace-nowrap tabular-nums">
                        {formatRelativeTime(log.timestamp)}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </section>
    </div>
  );
};

export default AdminDashboardPage;
