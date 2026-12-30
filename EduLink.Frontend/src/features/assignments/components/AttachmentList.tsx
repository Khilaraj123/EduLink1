import React from 'react';
import { Download, FileText, Trash2, Paperclip } from 'lucide-react';
import type { AssignmentAttachment } from '../api/assignmentsApi';

interface AttachmentListProps {
  attachments: AssignmentAttachment[];
  onDelete?: (attachmentId: string) => void;
  deletingId?: string | null;
  emptyText?: string;
}

const formatBytes = (bytes: number): string => {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
};

const isImage = (ct: string, name: string) =>
  ct.startsWith('image/') || /\.(png|jpe?g|gif|webp|svg)$/i.test(name);

const isVideo = (ct: string, name: string) =>
  ct.startsWith('video/') || /\.(mp4|webm|ogg|mov|m4v)$/i.test(name);

const isAudio = (ct: string, name: string) =>
  ct.startsWith('audio/') || /\.(mp3|wav|m4a|aac)$/i.test(name);

export const AttachmentList: React.FC<AttachmentListProps> = ({
  attachments,
  onDelete,
  deletingId,
  emptyText,
}) => {
  if (attachments.length === 0) {
    return emptyText ? (
      <p className="text-xs text-gray-400 italic">{emptyText}</p>
    ) : null;
  }

  return (
    <div className="space-y-3">
      {attachments.map((att) => {
        const img = isImage(att.contentType, att.fileName);
        const vid = isVideo(att.contentType, att.fileName);
        const aud = isAudio(att.contentType, att.fileName);

        return (
          <div
            key={att.id}
            className="rounded-xl border border-gray-200 dark:border-zinc-800 bg-gray-50/70 dark:bg-zinc-800/40 p-3 space-y-2"
          >
            <div className="flex items-center justify-between gap-3">
              <div className="flex items-center gap-2 min-w-0">
                {img || vid || aud ? (
                  <Paperclip size={14} className="shrink-0 text-violet-600 dark:text-violet-400" />
                ) : (
                  <FileText size={14} className="shrink-0 text-violet-600 dark:text-violet-400" />
                )}
                <a
                  href={att.url}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="text-xs font-semibold text-gray-800 dark:text-zinc-200 hover:underline truncate"
                >
                  {att.fileName}
                </a>
                <span className="text-[10px] text-gray-400 shrink-0 tabular-nums">
                  {formatBytes(att.sizeInBytes)}
                </span>
              </div>

              <div className="flex items-center gap-1.5 shrink-0">
                <a
                  href={att.url}
                  download={att.fileName}
                  target="_blank"
                  rel="noopener noreferrer"
                  title="Download file"
                  className="inline-flex items-center gap-1 px-2 py-1 rounded-md border border-gray-200 dark:border-zinc-700 hover:bg-white dark:hover:bg-zinc-700 text-[10px] font-semibold text-gray-700 dark:text-zinc-200"
                >
                  <Download size={12} />
                  Download
                </a>
                {onDelete && (
                  <button
                    type="button"
                    disabled={deletingId === att.id}
                    onClick={() => onDelete(att.id)}
                    title="Remove attachment"
                    className="inline-flex items-center justify-center p-1 rounded-md border border-red-200 dark:border-red-900/40 text-red-600 dark:text-red-400 hover:bg-red-50 dark:hover:bg-red-950/30 disabled:opacity-50"
                  >
                    <Trash2 size={12} />
                  </button>
                )}
              </div>
            </div>

            {img && (
              <img
                src={att.url}
                alt={att.fileName}
                className="max-h-64 rounded-lg border border-gray-200 dark:border-zinc-700 object-contain bg-white dark:bg-zinc-900"
              />
            )}
            {vid && (
              <video
                src={att.url}
                controls
                className="w-full max-h-72 rounded-lg border border-gray-200 dark:border-zinc-700 bg-black"
              />
            )}
            {aud && (
              <audio src={att.url} controls className="w-full" />
            )}
          </div>
        );
      })}
    </div>
  );
};

export default AttachmentList;
