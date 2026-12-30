import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ArrowLeft, Check, Paperclip, X } from 'lucide-react';
import { useAssignmentActions } from '../hooks/useAssignments';
import { uploadAssignmentAttachment } from '../api/assignmentsApi';

export const CreateAssignmentPage: React.FC = () => {
  const { classroomId } = useParams<{ classroomId: string }>();
  const navigate = useNavigate();
  
  const { createAssignment, isCreating } = useAssignmentActions(classroomId);

  // Form states
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [dueDate, setDueDate] = useState('');
  const [maxScore, setMaxScore] = useState(100);
  const [allowLate, setAllowLate] = useState(true);
  const [selectedFiles, setSelectedFiles] = useState<File[]>([]);
  const [uploadingFiles, setUploadingFiles] = useState(false);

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

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!classroomId || !title.trim() || !dueDate) return;

    try {
      const created = await createAssignment({
        classroomId,
        title,
        description,
        dueDate: new Date(dueDate).toISOString(),
        maxScore,
        allowLate,
      });

      if (selectedFiles.length > 0 && created?.id) {
        setUploadingFiles(true);
        for (const file of selectedFiles) {
          await uploadAssignmentAttachment(created.id, file);
        }
      }

      navigate(`/classrooms/${classroomId}`);
    } catch (err) {
      console.error(err);
      alert('Error creating assignment or uploading attachments.');
    } finally {
      setUploadingFiles(false);
    }
  };

  return (
    <div className="max-w-2xl mx-auto px-4 py-8 space-y-6">
      {/* Header */}
      <div className="flex items-center gap-3 border-b border-gray-150 dark:border-zinc-800 pb-4">
        <button
          type="button"
          onClick={() => navigate(`/classrooms/${classroomId}`)}
          className="p-1.5 hover:bg-gray-100 dark:hover:bg-zinc-850 rounded-lg text-gray-500 dark:text-zinc-400 transition-colors"
        >
          <ArrowLeft size={18} />
        </button>
        <div>
          <h1 className="text-xl font-black text-gray-900 dark:text-white">Create Classroom Assignment</h1>
          <p className="text-xs text-gray-550 dark:text-zinc-400">Post a new task for your students</p>
        </div>
      </div>

      {/* Form Card */}
      <form onSubmit={handleSubmit} className="border border-gray-200 dark:border-zinc-800 bg-white dark:bg-zinc-900 rounded-2xl p-6 space-y-6">
        <div className="space-y-4">
          <div>
            <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Assignment Title</label>
            <input
              type="text"
              required
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              placeholder="e.g. Midterm Lab Project"
            />
          </div>

          <div>
            <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Description / Instructions</label>
            <textarea
              required
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              rows={5}
              className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-855 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              placeholder="Write detailed instructions for the assignment..."
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Due Date & Time</label>
              <input
                type="datetime-local"
                required
                value={dueDate}
                onChange={(e) => setDueDate(e.target.value)}
                className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-855 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Max Score (Points)</label>
              <input
                type="number"
                min="1"
                required
                value={maxScore}
                onChange={(e) => setMaxScore(parseInt(e.target.value) || 100)}
                className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-855 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              />
            </div>
          </div>

          <div className="flex items-center pt-2">
            <label className="flex items-center gap-2 cursor-pointer text-xs font-bold text-gray-650 dark:text-zinc-350">
              <input
                type="checkbox"
                checked={allowLate}
                onChange={(e) => setAllowLate(e.target.checked)}
                className="rounded text-violet-600 focus:ring-violet-500"
              />
              <span>Allow late submissions after deadline</span>
            </label>
          </div>

          <div className="space-y-2 pt-2 border-t border-gray-150 dark:border-zinc-800">
            <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400">
              Attach Media & Files (Optional)
            </label>
            <label className="inline-flex items-center gap-2 px-3.5 py-2 rounded-lg border border-dashed border-gray-300 dark:border-zinc-700 hover:bg-gray-50 dark:hover:bg-zinc-800/60 text-xs font-semibold text-gray-700 dark:text-zinc-300 cursor-pointer transition-colors">
              <Paperclip size={14} />
              <span>Choose Images, Videos, Audio, PDFs, or Docs</span>
              <input
                type="file"
                multiple
                onChange={handleFileChange}
                className="hidden"
                accept="image/*,video/*,audio/*,.pdf,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.txt,.md,.csv,.json,.zip,.rar,.7z"
              />
            </label>
            {selectedFiles.length > 0 && (
              <ul className="space-y-1.5 pt-1">
                {selectedFiles.map((file, idx) => (
                  <li
                    key={`${file.name}-${idx}`}
                    className="flex items-center justify-between gap-2 px-3 py-1.5 rounded-lg bg-gray-50 dark:bg-zinc-800/60 border border-gray-200 dark:border-zinc-700 text-xs"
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
                      <X size={14} />
                    </button>
                  </li>
                ))}
              </ul>
            )}
          </div>
        </div>

        <div className="flex justify-end gap-3 border-t border-gray-150 dark:border-zinc-800 pt-4">
          <button
            type="button"
            onClick={() => navigate(`/classrooms/${classroomId}`)}
            className="px-4 py-2.5 border border-gray-350 dark:border-zinc-700 text-gray-700 dark:text-zinc-300 text-xs font-bold rounded-lg hover:bg-gray-100 dark:hover:bg-zinc-800 transition-colors"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={isCreating || uploadingFiles}
            className="inline-flex items-center gap-1.5 px-5 py-2.5 bg-violet-600 hover:bg-violet-750 disabled:bg-violet-400 text-white text-xs font-bold rounded-lg transition-colors shadow-sm"
          >
            <Check size={16} />
            {isCreating || uploadingFiles ? 'Posting...' : 'Post Assignment'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default CreateAssignmentPage;
