import React, { useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Plus, Loader2, School, AlertCircle, Search, X } from 'lucide-react';
import { useClassrooms } from '../hooks/useClassrooms';
import { useAuth } from '../../auth/hooks/useAuth';
import ClassroomCard from '../components/ClassroomCard';

const createClassroomSchema = z.object({
  name: z.string().min(3, 'Classroom name must contain at least 3 characters'),
  description: z.string().optional(),
});

type CreateClassroomForm = z.infer<typeof createClassroomSchema>;

export const ClassroomDashboard: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { classrooms, isLoading, error, createClassroom } = useClassrooms();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const [searchQuery, setSearchQuery] = useState('');

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<CreateClassroomForm>({
    resolver: zodResolver(createClassroomSchema),
    defaultValues: { name: '', description: '' },
  });

  const onSubmit = async (data: CreateClassroomForm) => {
    setModalError(null);
    try {
      await createClassroom({
        name: data.name,
        description: data.description,
        instructorId: user?.id || '',
      });
      reset();
      setIsModalOpen(false);
    } catch (err: any) {
      setModalError(err.response?.data?.message || 'Failed to create classroom.');
    }
  };

  const isInstructor = user?.role?.toLowerCase() === 'instructor';
  const isStudent = user?.role?.toLowerCase() === 'student';

  const filteredClassrooms = useMemo(() => {
    const q = searchQuery.trim().toLowerCase();
    if (!q) return classrooms;
    return classrooms.filter(
      (c) =>
        c.name.toLowerCase().includes(q) ||
        (c.description && c.description.toLowerCase().includes(q)) ||
        (c.inviteCode && c.inviteCode.toLowerCase().includes(q)),
    );
  }, [classrooms, searchQuery]);

  return (
    <div className="max-w-7xl mx-auto text-left space-y-6 pb-8">
      {/* Header Toolbar */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            Classrooms
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            Manage and access your registered learning spaces.
          </p>
        </div>

        {(isInstructor || isStudent) && (
          <button
            type="button"
            onClick={() => (isInstructor ? setIsModalOpen(true) : navigate('/classrooms/join'))}
            className="inline-flex items-center justify-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer shrink-0 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf] focus-visible:ring-offset-2"
          >
            <Plus size={15} />
            <span>{isInstructor ? 'Create Classroom' : 'Join Classroom'}</span>
          </button>
        )}
      </header>

      {/* Search Bar & Count */}
      {!isLoading && !error && classrooms.length > 0 && (
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <div className="relative flex-1 max-w-md">
            <Search
              size={15}
              className="absolute left-3 top-1/2 -translate-y-1/2 text-[#9ca3af] pointer-events-none"
            />
            <input
              type="text"
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Search classrooms or invite code..."
              aria-label="Search classrooms"
              className="w-full h-10 pl-9 pr-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#161b26] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none transition-colors focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
            />
          </div>
          <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
            Showing <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{filteredClassrooms.length}</strong> of {classrooms.length}
          </span>
        </div>
      )}

      {/* Loading Skeleton */}
      {isLoading && (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 animate-pulse" aria-busy="true" aria-label="Loading classrooms">
          {[0, 1, 2, 3, 4, 5].map((i) => (
            <div
              key={i}
              className="h-44 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 space-y-3"
            >
              <div className="h-5 w-2/3 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
              <div className="h-4 w-full rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
              <div className="h-4 w-1/2 rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
            </div>
          ))}
        </div>
      )}

      {/* Error State */}
      {error && (
        <div
          role="alert"
          className="rounded-xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 p-5 flex items-start gap-3 max-w-lg"
        >
          <AlertCircle className="text-[#dc2626] dark:text-[#f87171] shrink-0 mt-0.5" size={18} />
          <div>
            <h3 className="text-sm font-semibold text-[#991b1b] dark:text-[#fecaca]">
              Failed to load classrooms
            </h3>
            <p className="text-xs text-[#b91c1c] dark:text-[#fca5a5] mt-0.5">{error.message}</p>
          </div>
        </div>
      )}

      {/* Grid / Empty States */}
      {!isLoading && !error && (
        <>
          {classrooms.length === 0 ? (
            <div className="rounded-xl border border-dashed border-[#d1d5db] dark:border-[#334155] bg-[#ffffff] dark:bg-[#161b26] py-16 px-6 text-center max-w-lg mx-auto">
              <div className="w-12 h-12 rounded-xl bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1564bf] dark:text-[#60a5fa] flex items-center justify-center mx-auto mb-3">
                <School size={24} />
              </div>
              <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                No classrooms yet
              </h2>
              <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1.5 max-w-sm mx-auto">
                {isInstructor
                  ? 'Create a classroom to share lectures, assignments, and live sessions.'
                  : 'Join a classroom using the invite code shared by your instructor.'}
              </p>
              <button
                type="button"
                onClick={() => (isInstructor ? setIsModalOpen(true) : navigate('/classrooms/join'))}
                className="mt-5 inline-flex items-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
              >
                <Plus size={14} />
                {isInstructor ? 'Create Classroom' : 'Join Classroom'}
              </button>
            </div>
          ) : filteredClassrooms.length === 0 ? (
            <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] py-12 px-6 text-center">
              <p className="text-sm font-medium text-[#111827] dark:text-[#f8fafc]">
                No matching classrooms
              </p>
              <p className="text-xs text-[#6b7280] dark:text-[#94a3b8] mt-1">
                Try a different keyword or invite code.
              </p>
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {filteredClassrooms.map((c) => (
                <ClassroomCard key={c.id} classroom={c} />
              ))}
            </div>
          )}
        </>
      )}

      {/* Create Classroom Modal */}
      {isModalOpen && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/45 backdrop-blur-[2px] px-4"
          role="dialog"
          aria-modal="true"
          aria-labelledby="create-classroom-title"
        >
          <div className="bg-[#ffffff] dark:bg-[#161b26] border border-[#e5e7eb] dark:border-[#262d3d] rounded-2xl p-6 w-full max-w-md shadow-xl">
            <div className="flex items-center justify-between mb-5">
              <h2
                id="create-classroom-title"
                className="!text-lg !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]"
              >
                Create Classroom
              </h2>
              <button
                type="button"
                onClick={() => {
                  setIsModalOpen(false);
                  reset();
                  setModalError(null);
                }}
                aria-label="Close modal"
                className="p-1.5 rounded-lg text-[#6b7280] hover:text-[#111827] dark:hover:text-[#f8fafc] hover:bg-[#f3f4f6] dark:hover:bg-[#242c3d] transition-colors cursor-pointer"
              >
                <X size={16} />
              </button>
            </div>

            <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
              <div className="space-y-1.5">
                <label className="block text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1]" htmlFor="classname">
                  Classroom Name
                </label>
                <input
                  id="classname"
                  type="text"
                  placeholder="e.g. Physics 101"
                  className={`w-full h-10 px-3 rounded-lg border bg-[#ffffff] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] outline-none transition-colors ${
                    errors.name
                      ? 'border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                      : 'border-[#e2e5ea] dark:border-[#2f384c] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
                  }`}
                  {...register('name')}
                />
                {errors.name && (
                  <p className="text-xs text-[#dc2626] dark:text-[#f87171]">{errors.name.message}</p>
                )}
              </div>

              <div className="space-y-1.5">
                <label className="block text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1]" htmlFor="classdesc">
                  Description <span className="text-[#9ca3af] font-normal">(optional)</span>
                </label>
                <textarea
                  id="classdesc"
                  rows={3}
                  placeholder="Class guidelines, schedules, or topics..."
                  className="w-full px-3 py-2 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] outline-none resize-none transition-colors focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
                  {...register('description')}
                />
              </div>

              {modalError && (
                <div role="alert" className="rounded-lg border border-[#fecaca] bg-[#fef2f2] px-3 py-2 text-xs text-[#b91c1c]">
                  {modalError}
                </div>
              )}

              <div className="flex items-center justify-end gap-2.5 pt-2">
                <button
                  type="button"
                  onClick={() => {
                    setIsModalOpen(false);
                    reset();
                    setModalError(null);
                  }}
                  className="h-9 px-3.5 rounded-lg text-[13px] font-medium text-[#6b7280] dark:text-[#94a3b8] hover:bg-[#f3f4f6] dark:hover:bg-[#242c3d] transition-colors cursor-pointer"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={isSubmitting}
                  className="inline-flex items-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer disabled:opacity-60"
                >
                  {isSubmitting && <Loader2 className="animate-spin" size={14} />}
                  Create
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default ClassroomDashboard;
