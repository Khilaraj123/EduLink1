import React, { useEffect, useState } from 'react';
import { AlertTriangle, Paperclip, X } from 'lucide-react';
import { useMySubmission, useSubmissionActions } from '../hooks/useSubmissions';
import { getSubmissionAttachments, uploadSubmissionAttachment } from '../api/submissionApi';
import type { AssignmentAttachment } from '../../assignments/api/assignmentsApi';
import AttachmentList from '../../assignments/components/AttachmentList';
import useAuth from '../../auth/hooks/useAuth';

interface SubmissionComposerProps {
  assignmentId: string;
  maxScore: number;
  dueDate: string;
  allowLate: boolean;
}

export const SubmissionComposer: React.FC<SubmissionComposerProps> = ({
  assignmentId,
  maxScore,
  dueDate,
  allowLate,
}) => {
  const { user } = useAuth();
  const { mySubmission, isLoading } = useMySubmission(assignmentId);
  const { submitAssignment, isSubmitting } = useSubmissionActions(assignmentId);

  const [submissionContent, setSubmissionContent] = useState('');
  const [selectedFiles, setSelectedFiles] = useState<File[]>([]);
  const [uploadingFiles, setUploadingFiles] = useState(false);
  const [submittedAttachments, setSubmittedAttachments] = useState<AssignmentAttachment[]>([]);

  useEffect(() => {
    if (!mySubmission?.id) return;
    let active = true;
    getSubmissionAttachments(mySubmission.id)
      .then((list) => {
        if (active) setSubmittedAttachments(list);
      })
      .catch(() => {
        if (active) setSubmittedAttachments([]);
      });
    return () => {
      active = false;
    };
  }, [mySubmission?.id]);

  const isPastDue = new Date(dueDate).getTime() < new Date().getTime();

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(e.target.files ?? []);
    if (files.length > 0) {
      setSelectedFiles((prev) => [...prev, ...files]);
    }
    e.target.value = '';
  };

  const removeSelectedFile = (index: number) => {
    setSelectedFiles((prev) => prev.filter((_, i) => i !== index));
  };

  const handleStudentSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user) return;

    const trimmed = submissionContent.trim();
    if (!trimmed && selectedFiles.length === 0) {
      alert('Please write an answer or attach at least one file.');
      return;
    }

    const contentType = trimmed ? 0 : 1; // 0 = Text, 1 = FileUrl
    const content = trimmed || `Attached files: ${selectedFiles.map((f) => f.name).join(', ')}`;

    try {
      const created = await submitAssignment({
        assignmentId,
        studentId: user.id,
        contentType,
        content,
        textContent: trimmed || undefined,
      });

      if (selectedFiles.length > 0 && created?.id) {
        setUploadingFiles(true);
        const uploaded: AssignmentAttachment[] = [];
        for (const file of selectedFiles) {
          uploaded.push(await uploadSubmissionAttachment(created.id, file));
        }
        setSubmittedAttachments(uploaded);
      }

      setSubmissionContent('');
      setSelectedFiles([]);
      alert('Assignment turned in successfully!');
    } catch (err: unknown) {
      console.error(err);
      const axiosErr = err as { response?: { data?: { message?: string; errors?: Record<string, string[]> } } };
      const data = axiosErr.response?.data;
      const firstValidationErr = data?.errors ? Object.values(data.errors).flat()[0] : undefined;
      alert(data?.message || firstValidationErr || 'Failed to submit assignment.');
    } finally {
      setUploadingFiles(false);
    }
  };

  if (isLoading) {
    return (
      <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-2xl p-6 shadow-sm animate-pulse space-y-4">
        <div className="h-4 bg-gray-200 dark:bg-zinc-800 rounded w-1/3" />
        <div className="h-20 bg-gray-200 dark:bg-zinc-800 rounded" />
      </div>
    );
  }

  return (
    <div className="bg-white dark:bg-zinc-900 border border-gray-250 dark:border-zinc-800 rounded-2xl p-6 space-y-6 shadow-sm">
      <div className="flex justify-between items-start">
        <h4 className="font-bold text-gray-900 dark:text-white text-sm">Your Work</h4>
        {mySubmission ? (
          <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[10px] font-bold uppercase tracking-wider text-emerald-650 bg-emerald-50 dark:bg-emerald-950/20 border border-emerald-250">
            Turned In
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[10px] font-bold uppercase tracking-wider text-amber-650 bg-amber-50 dark:bg-amber-950/20 border border-amber-250">
            Assigned
          </span>
        )}
      </div>

      {mySubmission ? (
        <div className="space-y-4">
          <div className="p-3.5 border border-gray-200 dark:border-zinc-850 rounded-xl bg-gray-50/50 dark:bg-zinc-900/50 space-y-2">
            <span className="text-[10px] text-gray-400 font-bold block uppercase">Submitted Answer:</span>
            <p className="text-xs text-gray-750 dark:text-zinc-350 whitespace-pre-wrap italic">
              "{mySubmission.content || mySubmission.textContent}"
            </p>
            <span className="text-[9px] text-gray-400 block pt-1">
              Submitted: {new Date(mySubmission.submittedAt).toLocaleString()}
            </span>
          </div>

          {submittedAttachments.length > 0 && (
            <div className="space-y-2">
              <span className="text-[10px] text-gray-400 font-bold block uppercase">
                Attached Files ({submittedAttachments.length}):
              </span>
              <AttachmentList attachments={submittedAttachments} />
            </div>
          )}

          {mySubmission.score !== null && mySubmission.score !== undefined ? (
            <div className="p-4 border border-violet-200 dark:border-violet-950/30 rounded-xl bg-violet-50/20 dark:bg-violet-950/10 space-y-2">
              <span className="text-[10px] font-bold text-violet-600 dark:text-violet-400 uppercase tracking-wider block">Graded Score</span>
              <div className="text-2xl font-black text-gray-900 dark:text-white">
                {mySubmission.score} <span className="text-sm font-semibold text-gray-400">/ {maxScore}</span>
              </div>
              {mySubmission.feedback && (
                <div className="border-t border-violet-100 dark:border-violet-950/40 pt-2 mt-2">
                  <span className="text-[10px] text-gray-400 font-bold block uppercase">Feedback:</span>
                  <p className="text-xs text-gray-755 dark:text-zinc-300 italic mt-0.5">"{mySubmission.feedback}"</p>
                </div>
              )}
            </div>
          ) : (
            <div className="text-xs text-gray-400 italic text-center">Pending instructor grade...</div>
          )}
        </div>
      ) : (
        <form onSubmit={handleStudentSubmit} className="space-y-4">
          <div>
            <label className="block text-[11px] font-bold text-gray-500 dark:text-zinc-400 mb-1">
              Compose Text Submission
            </label>
            <textarea
              value={submissionContent}
              onChange={(e) => setSubmissionContent(e.target.value)}
              rows={5}
              className="w-full text-xs px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              placeholder="Write your assignment essay, text, or links here..."
            />
          </div>

          <div className="space-y-2">
            <label className="block text-[11px] font-bold text-gray-500 dark:text-zinc-400">
              Attach Files (Optional)
            </label>
            <label className="w-full inline-flex items-center justify-center gap-2 px-3 py-2 rounded-lg border border-dashed border-gray-300 dark:border-zinc-700 hover:bg-gray-50 dark:hover:bg-zinc-800/60 text-xs font-semibold text-gray-700 dark:text-zinc-300 cursor-pointer transition-colors">
              <Paperclip size={13} />
              <span>Attach PDF, Docs, Images, Video, or ZIP</span>
              <input
                type="file"
                multiple
                onChange={handleFileChange}
                className="hidden"
                accept="image/*,video/*,audio/*,.pdf,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.txt,.md,.csv,.json,.zip,.rar,.7z"
              />
            </label>
            {selectedFiles.length > 0 && (
              <ul className="space-y-1.5">
                {selectedFiles.map((file, idx) => (
                  <li
                    key={`${file.name}-${idx}`}
                    className="flex items-center justify-between gap-2 px-2.5 py-1.5 rounded-lg bg-gray-50 dark:bg-zinc-800/60 border border-gray-200 dark:border-zinc-700 text-[11px]"
                  >
                    <span className="truncate text-gray-700 dark:text-zinc-200">
                      {file.name} ({(file.size / 1024).toFixed(1)} KB)
                    </span>
                    <button
                      type="button"
                      onClick={() => removeSelectedFile(idx)}
                      className="text-gray-400 hover:text-red-500 shrink-0"
                      aria-label={`Remove ${file.name}`}
                    >
                      <X size={13} />
                    </button>
                  </li>
                ))}
              </ul>
            )}
          </div>

          <button
            type="submit"
            disabled={isSubmitting || uploadingFiles || (isPastDue && !allowLate)}
            className="w-full py-2 bg-violet-600 hover:bg-violet-750 disabled:bg-violet-400 text-white text-xs font-bold rounded-lg transition-colors shadow-sm animate-none"
          >
            {isSubmitting || uploadingFiles ? 'Turning In...' : 'Turn In Work'}
          </button>

          {isPastDue && !allowLate && (
            <div className="flex gap-2 items-center bg-red-50 dark:bg-red-950/10 border border-red-200 dark:border-red-900/35 p-2 rounded text-[10px] text-red-750 dark:text-red-300">
              <AlertTriangle size={12} className="shrink-0" />
              <span>Submissions closed. Deadline passed.</span>
            </div>
          )}
        </form>
      )}
    </div>
  );
};

export default SubmissionComposer;
