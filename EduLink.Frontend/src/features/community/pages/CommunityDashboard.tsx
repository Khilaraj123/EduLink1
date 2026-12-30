import React, { useMemo, useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Plus, Search, MessageSquare, Loader2, AlertCircle, Tags, X, ImagePlus } from 'lucide-react';
import { useQuestions } from '../hooks/useQuestions';
import { uploadQuestionImage } from '../api/questionsApi';
import { useAuth } from '../../auth/hooks/useAuth';
import QuestionCard from '../components/QuestionCard';
import CommunitiesSection from '../components/CommunitiesSection';

const askQuestionSchema = z.object({
  title: z.string().min(5, 'Question title must be at least 5 characters').max(150, 'Title cannot exceed 150 characters'),
  content: z.string().min(10, 'Please explain your question in at least 10 characters'),
  tags: z.string().optional(),
});

type AskQuestionForm = z.infer<typeof askQuestionSchema>;

export const CommunityDashboard: React.FC = () => {
  const { user } = useAuth();
  const { questions, isLoading, error, createQuestion } = useQuestions();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const [selectedImages, setSelectedImages] = useState<File[]>([]);
  const [imagePreviews, setImagePreviews] = useState<string[]>([]);
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedTag, setSelectedTag] = useState<string | null>(null);

  const handleImagePick = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(e.target.files ?? []).filter((f) => f.type.startsWith('image/'));
    if (files.length === 0) return;
    setSelectedImages((prev) => [...prev, ...files]);
    setImagePreviews((prev) => [...prev, ...files.map((f) => URL.createObjectURL(f))]);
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

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<AskQuestionForm>({
    resolver: zodResolver(askQuestionSchema),
    defaultValues: { title: '', content: '', tags: '' },
  });

  const onSubmit = async (data: AskQuestionForm) => {
    setModalError(null);
    try {
      const tagArray = data.tags
        ? data.tags.split(',').map((t) => t.trim().toLowerCase()).filter(Boolean)
        : [];

      const created = await createQuestion({
        userId: user?.id || '',
        title: data.title,
        content: data.content,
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
      setIsModalOpen(false);
    } catch (err: any) {
      setModalError(err.response?.data?.message || 'Failed to post question.');
    }
  };

  const allTags = useMemo(
    () => Array.from(new Set(questions.flatMap((q) => q.tags || []))).slice(0, 12),
    [questions],
  );

  const filteredQuestions = useMemo(() => {
    const q = searchQuery.trim().toLowerCase();
    return questions.filter((item) => {
      const matchesSearch =
        !q ||
        item.title.toLowerCase().includes(q) ||
        item.body.toLowerCase().includes(q);
      const matchesTag = !selectedTag || (item.tags && item.tags.includes(selectedTag));
      return matchesSearch && matchesTag;
    });
  }, [questions, searchQuery, selectedTag]);

  return (
    <div className="max-w-7xl mx-auto text-left space-y-6 pb-8">
      {/* Header Toolbar */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            Community
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            Ask questions, share solutions, and learn together.
          </p>
        </div>

        <button
          type="button"
          onClick={() => setIsModalOpen(true)}
          className="inline-flex items-center justify-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer shrink-0 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf] focus-visible:ring-offset-2"
        >
          <Plus size={15} />
          <span>Ask Question</span>
        </button>
      </header>

      {/* Communities / Groups */}
      <CommunitiesSection />

      {/* Main 2-Column Layout */}
      <div className="grid grid-cols-1 xl:grid-cols-12 gap-6 items-start">
        {/* Questions List */}
        <div className="xl:col-span-8 space-y-4 min-w-0">
          {/* Search Bar */}
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="relative flex-1 max-w-md">
              <Search
                size={15}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-[#9ca3af] pointer-events-none"
              />
              <input
                type="text"
                placeholder="Search questions by keyword..."
                aria-label="Search questions"
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="w-full h-10 pl-9 pr-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#161b26] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none transition-colors focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
              />
            </div>
            {!isLoading && !error && (
              <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
                <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{filteredQuestions.length}</strong>{' '}
                {filteredQuestions.length === 1 ? 'question' : 'questions'}
              </span>
            )}
          </div>

          {/* Loading Skeleton */}
          {isLoading && (
            <div className="space-y-3 animate-pulse" aria-busy="true" aria-label="Loading questions">
              {[0, 1, 2].map((i) => (
                <div
                  key={i}
                  className="h-32 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5 space-y-3"
                >
                  <div className="h-5 w-2/3 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
                  <div className="h-4 w-full rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
                  <div className="h-3.5 w-1/3 rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
                </div>
              ))}
            </div>
          )}

          {/* Error State */}
          {error && (
            <div
              role="alert"
              className="rounded-xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 p-5 flex items-start gap-3"
            >
              <AlertCircle className="text-[#dc2626] dark:text-[#f87171] shrink-0 mt-0.5" size={18} />
              <div>
                <h3 className="text-sm font-semibold text-[#991b1b] dark:text-[#fecaca]">
                  Failed to load questions
                </h3>
                <p className="text-xs text-[#b91c1c] dark:text-[#fca5a5] mt-0.5">{error.message}</p>
              </div>
            </div>
          )}

          {/* Questions */}
          {!isLoading && !error && (
            <>
              {filteredQuestions.length === 0 ? (
                <div className="rounded-xl border border-dashed border-[#d1d5db] dark:border-[#334155] bg-[#ffffff] dark:bg-[#161b26] py-16 px-6 text-center">
                  <div className="w-12 h-12 rounded-xl bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1564bf] dark:text-[#60a5fa] flex items-center justify-center mx-auto mb-3">
                    <MessageSquare size={24} />
                  </div>
                  <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                    No questions found
                  </h2>
                  <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
                    {selectedTag || searchQuery
                      ? 'Try clearing your filter or searching with different keywords.'
                      : 'Be the first to start a discussion with the community.'}
                  </p>
                  {!selectedTag && !searchQuery && (
                    <button
                      type="button"
                      onClick={() => setIsModalOpen(true)}
                      className="mt-5 inline-flex items-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
                    >
                      <Plus size={14} />
                      Ask Question
                    </button>
                  )}
                </div>
              ) : (
                <div className="space-y-3">
                  {filteredQuestions.map((q) => (
                    <QuestionCard key={q.id} question={q} />
                  ))}
                </div>
              )}
            </>
          )}
        </div>

        {/* Right Sidebar: Popular Tags */}
        <aside className="xl:col-span-4 xl:sticky xl:top-6">
          <div className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-5">
            <div className="flex items-center gap-2 pb-3 mb-3.5 border-b border-[#f1f3f5] dark:border-[#222938]">
              <Tags size={15} className="text-[#1564bf] dark:text-[#60a5fa]" />
              <h2 className="!text-[14px] !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
                Popular Tags
              </h2>
            </div>

            <div className="flex flex-wrap gap-1.5">
              <button
                type="button"
                onClick={() => setSelectedTag(null)}
                className={`h-7 px-2.5 rounded-md text-xs font-medium transition-colors cursor-pointer ${
                  selectedTag === null
                    ? 'bg-[#1564bf] text-[#ffffff]'
                    : 'bg-[#f3f4f6] dark:bg-[#222938] text-[#4b5563] dark:text-[#cbd5e1] hover:bg-[#e5e7eb] dark:hover:bg-[#2d364a]'
                }`}
              >
                All tags
              </button>

              {allTags.map((tag) => (
                <button
                  key={tag}
                  type="button"
                  onClick={() => setSelectedTag(tag)}
                  className={`h-7 px-2.5 rounded-md text-xs font-medium transition-colors cursor-pointer ${
                    selectedTag === tag
                      ? 'bg-[#1564bf] text-[#ffffff]'
                      : 'bg-[#f3f4f6] dark:bg-[#222938] text-[#4b5563] dark:text-[#cbd5e1] hover:bg-[#e5e7eb] dark:hover:bg-[#2d364a]'
                  }`}
                >
                  #{tag}
                </button>
              ))}
            </div>
          </div>
        </aside>
      </div>

      {/* Ask Question Modal */}
      {isModalOpen && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/45 backdrop-blur-[2px] px-4"
          role="dialog"
          aria-modal="true"
          aria-labelledby="ask-question-title"
        >
          <div className="bg-[#ffffff] dark:bg-[#161b26] border border-[#e5e7eb] dark:border-[#262d3d] rounded-2xl p-6 w-full max-w-lg shadow-xl">
            <div className="flex items-center justify-between mb-5">
              <h2
                id="ask-question-title"
                className="!text-lg !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]"
              >
                Ask a Question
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
                <label className="block text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1]" htmlFor="qtitle">
                  Question Title
                </label>
                <input
                  id="qtitle"
                  type="text"
                  placeholder="e.g. How to use Axios interceptors in React?"
                  className={`w-full h-10 px-3 rounded-lg border bg-[#ffffff] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] outline-none transition-colors ${
                    errors.title
                      ? 'border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                      : 'border-[#e2e5ea] dark:border-[#2f384c] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
                  }`}
                  {...register('title')}
                />
                {errors.title && (
                  <p className="text-xs text-[#dc2626] dark:text-[#f87171]">{errors.title.message}</p>
                )}
              </div>

              <div className="space-y-1.5">
                <label className="block text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1]" htmlFor="qbody">
                  Details
                </label>
                <textarea
                  id="qbody"
                  rows={5}
                  placeholder="Describe your issue with context, error logs, or code snippets..."
                  className={`w-full px-3 py-2 rounded-lg border bg-[#ffffff] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] outline-none resize-none transition-colors ${
                    errors.content
                      ? 'border-[#ef4444] focus:ring-2 focus:ring-[#ef4444]/15'
                      : 'border-[#e2e5ea] dark:border-[#2f384c] focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12'
                  }`}
                  {...register('content')}
                />
                {errors.content && (
                  <p className="text-xs text-[#dc2626] dark:text-[#f87171]">{errors.content.message}</p>
                )}
              </div>

              <div className="space-y-1.5">
                <label className="block text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1]" htmlFor="qtags">
                  Tags <span className="text-[#9ca3af] font-normal">(comma-separated)</span>
                </label>
                <input
                  id="qtags"
                  type="text"
                  placeholder="react, axios, typescript"
                  className="w-full h-10 px-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#111520] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] outline-none transition-colors focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
                  {...register('tags')}
                />
              </div>

              <div className="space-y-2">
                <label className="block text-[13px] font-medium text-[#374151] dark:text-[#cbd5e1]">
                  Attach Images <span className="text-[#9ca3af] font-normal">(optional, PNG/JPG/GIF/WebP)</span>
                </label>
                <label className="inline-flex items-center gap-2 h-9 px-3.5 rounded-lg border border-dashed border-[#cbd5e1] dark:border-[#334155] hover:bg-[#f9fafb] dark:hover:bg-[#1f2738] text-xs font-medium text-[#374151] dark:text-[#e2e8f0] cursor-pointer transition-colors">
                  <ImagePlus size={15} className="text-[#1564bf] dark:text-[#60a5fa]" />
                  <span>Choose images</span>
                  <input
                    type="file"
                    multiple
                    accept="image/png,image/jpeg,image/gif,image/webp"
                    onChange={handleImagePick}
                    className="hidden"
                  />
                </label>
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
                    clearSelectedImages();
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
                  Post Question
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default CommunityDashboard;
