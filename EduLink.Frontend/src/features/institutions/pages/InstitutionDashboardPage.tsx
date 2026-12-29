import React, { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Building2, Users, GraduationCap, Award, Plus } from 'lucide-react';
import {
  getMyInstitutions,
  createInstitution,
  getInstitutionAnalytics,
  bulkAddInstitutionMembers,
} from '../api/institutionApi';

export const InstitutionDashboardPage: React.FC = () => {
  const queryClient = useQueryClient();
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [name, setName] = useState('');
  const [domain, setDomain] = useState('');
  const [bulkEmails, setBulkEmails] = useState('');

  const { data: institutions = [] } = useQuery({
    queryKey: ['my-institutions'],
    queryFn: getMyInstitutions,
  });

  const activeId = selectedId ?? institutions[0]?.id ?? null;

  const { data: analytics } = useQuery({
    queryKey: ['institution-analytics', activeId],
    queryFn: () => getInstitutionAnalytics(activeId!),
    enabled: !!activeId,
  });

  const createMutation = useMutation({
    mutationFn: () => createInstitution({ name: name.trim(), domain: domain.trim(), plan: 0 }),
    onSuccess: (created) => {
      setName('');
      setDomain('');
      setSelectedId(created.id);
      queryClient.invalidateQueries({ queryKey: ['my-institutions'] });
    },
  });

  const bulkMutation = useMutation({
    mutationFn: () => {
      const emails = bulkEmails
        .split(/[\n,;]+/)
        .map((e) => e.trim())
        .filter(Boolean);
      return bulkAddInstitutionMembers(activeId!, emails, 0);
    },
    onSuccess: () => {
      setBulkEmails('');
      queryClient.invalidateQueries({ queryKey: ['institution-analytics', activeId] });
    },
  });

  return (
    <div className="max-w-6xl mx-auto p-6 space-y-6">
      <div className="flex items-center gap-3">
        <Building2 className="text-violet-600" size={28} />
        <div>
          <h1 className="text-2xl font-black text-gray-900 dark:text-white">Institutional LMS</h1>
          <p className="text-sm text-gray-500 dark:text-zinc-400">
            Manage members, cohorts, bulk onboarding, and organization-wide progress.
          </p>
        </div>
      </div>

      <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4 flex flex-wrap gap-3 items-end">
        <div className="flex-1 min-w-[200px]">
          <label className="text-xs font-bold text-gray-500">Institution Name</label>
          <input
            type="text"
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="e.g. Acme University"
            className="w-full mt-1 px-3 py-2 text-sm border border-gray-200 dark:border-zinc-700 rounded-lg bg-transparent"
          />
        </div>
        <div className="flex-1 min-w-[200px]">
          <label className="text-xs font-bold text-gray-500">Domain</label>
          <input
            type="text"
            value={domain}
            onChange={(e) => setDomain(e.target.value)}
            placeholder="acme.edu"
            className="w-full mt-1 px-3 py-2 text-sm border border-gray-200 dark:border-zinc-700 rounded-lg bg-transparent"
          />
        </div>
        <button
          onClick={() => createMutation.mutate()}
          disabled={!name.trim() || !domain.trim() || createMutation.isPending}
          className="inline-flex items-center gap-1.5 px-4 py-2 bg-violet-600 hover:bg-violet-700 disabled:opacity-50 text-white text-sm font-bold rounded-lg"
        >
          <Plus size={16} /> Create Institution
        </button>
      </div>

      {activeId && analytics && (
        <>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4">
              <Users className="text-violet-500 mb-2" size={20} />
              <div className="text-2xl font-black">{analytics.totalMembers}</div>
              <div className="text-xs text-gray-500">Members</div>
            </div>
            <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4">
              <Building2 className="text-blue-500 mb-2" size={20} />
              <div className="text-2xl font-black">{analytics.totalCohorts}</div>
              <div className="text-xs text-gray-500">Cohorts</div>
            </div>
            <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4">
              <GraduationCap className="text-emerald-500 mb-2" size={20} />
              <div className="text-2xl font-black">{analytics.averageProgressPercent}%</div>
              <div className="text-xs text-gray-500">Avg Progress</div>
            </div>
            <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4">
              <Award className="text-amber-500 mb-2" size={20} />
              <div className="text-2xl font-black">{analytics.certificatesIssued}</div>
              <div className="text-xs text-gray-500">Certificates</div>
            </div>
          </div>

          <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4 space-y-3">
            <h2 className="font-bold text-sm text-gray-900 dark:text-white">Bulk Member Onboarding (Emails)</h2>
            <textarea
              value={bulkEmails}
              onChange={(e) => setBulkEmails(e.target.value)}
              placeholder="Paste emails separated by commas or new lines..."
              rows={3}
              className="w-full px-3 py-2 text-sm border border-gray-200 dark:border-zinc-700 rounded-lg bg-transparent"
            />
            <button
              onClick={() => bulkMutation.mutate()}
              disabled={!bulkEmails.trim() || bulkMutation.isPending}
              className="px-4 py-2 bg-violet-600 hover:bg-violet-700 disabled:opacity-50 text-white text-xs font-bold rounded-lg"
            >
              Add Members
            </button>
            {bulkMutation.data && (
              <p className="text-xs text-emerald-600">
                Added: {bulkMutation.data.added}, Skipped: {bulkMutation.data.skipped}, Not found:{' '}
                {bulkMutation.data.notFound.length}
              </p>
            )}
          </div>
        </>
      )}
    </div>
  );
};

export default InstitutionDashboardPage;
