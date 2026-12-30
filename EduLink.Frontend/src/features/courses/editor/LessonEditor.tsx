import React, { useRef, useState } from 'react';
import { Upload, Link2, Image as ImageIcon, Eye, Edit3, Loader2, CheckCircle2 } from 'lucide-react';
import type { Lesson, LessonType } from '../types/lesson.types';
import { uploadLessonMedia } from '../api/lessonApi';
import { parseVideoSource } from '../utils/videoEmbed';
import RichLessonContent from '../components/RichLessonContent';

interface LessonEditorProps {
  initialValues?: Partial<Lesson>;
  onSubmit: (data: {
    title: string;
    type: LessonType;
    content: string;
    videoUrl?: string | null;
    durationInSeconds: number;
    isFree: boolean;
    orderIndex: number;
  }) => void;
  onCancel: () => void;
  defaultOrderIndex?: number;
}

export const LessonEditor: React.FC<LessonEditorProps> = ({
  initialValues,
  onSubmit,
  onCancel,
  defaultOrderIndex = 0,
}) => {
  const [title, setTitle] = useState(initialValues?.title || '');
  const [type, setType] = useState<LessonType>(initialValues?.type || 'Video');
  const [content, setContent] = useState(initialValues?.content || '');
  const [videoUrl, setVideoUrl] = useState(initialValues?.videoUrl || '');
  const [videoMode, setVideoMode] = useState<'embed' | 'upload'>(
    initialValues?.videoUrl?.includes('/uploads/videos/') ? 'upload' : 'embed'
  );
  const [durationMinutes, setDurationMinutes] = useState(
    Math.round((initialValues?.durationInSeconds || 0) / 60)
  );
  const [isFree, setIsFree] = useState(initialValues?.isFree || false);
  const [orderIndex, setOrderIndex] = useState(initialValues?.orderIndex ?? defaultOrderIndex);
  const [articleView, setArticleView] = useState<'write' | 'preview'>('write');

  // Upload states
  const [isUploadingVideo, setIsUploadingVideo] = useState(false);
  const [videoProgress, setVideoProgress] = useState(0);
  const [isUploadingImage, setIsUploadingImage] = useState(false);
  const [uploadError, setUploadError] = useState<string | null>(null);
  const [imageUrlInput, setImageUrlInput] = useState('');
  const [showImageUrlBox, setShowImageUrlBox] = useState(false);

  const videoInputRef = useRef<HTMLInputElement | null>(null);
  const imageInputRef = useRef<HTMLInputElement | null>(null);
  const contentTextareaRef = useRef<HTMLTextAreaElement | null>(null);

  const parsedVideo = type === 'Video' ? parseVideoSource(videoUrl) : null;

  const insertAtCursor = (snippet: string) => {
    const textarea = contentTextareaRef.current;
    if (!textarea) {
      setContent((prev) => `${prev}${prev && !prev.endsWith('\n') ? '\n\n' : ''}${snippet}\n`);
      return;
    }
    const start = textarea.selectionStart ?? content.length;
    const end = textarea.selectionEnd ?? content.length;
    const next = `${content.slice(0, start)}${snippet}${content.slice(end)}`;
    setContent(next);
  };

  const handleVideoFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setUploadError(null);
    setIsUploadingVideo(true);
    setVideoProgress(0);
    try {
      const uploaded = await uploadLessonMedia(file, setVideoProgress);
      setVideoUrl(uploaded.url);
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      setUploadError(axiosErr?.response?.data?.message || 'Failed to upload video.');
    } finally {
      setIsUploadingVideo(false);
      if (videoInputRef.current) videoInputRef.current.value = '';
    }
  };

  const handleImageFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setUploadError(null);
    setIsUploadingImage(true);
    try {
      const uploaded = await uploadLessonMedia(file);
      const altText = file.name.replace(/\.[^.]+$/, '').replace(/[-_]+/g, ' ');
      insertAtCursor(`\n![${altText}](${uploaded.url})\n`);
      setArticleView('write');
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      setUploadError(axiosErr?.response?.data?.message || 'Failed to upload image.');
    } finally {
      setIsUploadingImage(false);
      if (imageInputRef.current) imageInputRef.current.value = '';
    }
  };

  const handleInsertImageUrl = () => {
    const trimmed = imageUrlInput.trim();
    if (!trimmed) return;
    insertAtCursor(`\n![Lesson image](${trimmed})\n`);
    setImageUrlInput('');
    setShowImageUrlBox(false);
    setArticleView('write');
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setUploadError(null);

    if (type === 'Video' && !videoUrl.trim()) {
      setUploadError('Please upload a video file or paste a YouTube / Facebook / MP4 video URL.');
      return;
    }

    if (type === 'Article' && !content.trim()) {
      setUploadError('Please add text or image content for this lesson.');
      return;
    }

    onSubmit({
      title,
      type,
      content,
      videoUrl: type === 'Video' ? videoUrl.trim() : null,
      durationInSeconds: durationMinutes * 60,
      isFree,
      orderIndex,
    });
  };

  return (
    <form
      onSubmit={handleSubmit}
      className="space-y-4 bg-gray-50 dark:bg-zinc-900/50 p-5 rounded-lg border border-gray-200 dark:border-zinc-800"
    >
      <h4 className="text-sm font-bold text-gray-900 dark:text-white">
        {initialValues ? 'Edit Lesson' : 'Add New Lesson'}
      </h4>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div>
          <label className="block text-xs font-semibold text-gray-500 dark:text-zinc-400 mb-1">
            Lesson Title
          </label>
          <input
            type="text"
            required
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            className="w-full text-sm px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
            placeholder="e.g. Introduction to React"
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-gray-500 dark:text-zinc-400 mb-1">
            Lesson Type
          </label>
          <select
            value={type}
            onChange={(e) => {
              setType(e.target.value as LessonType);
              setUploadError(null);
            }}
            className="w-full text-sm px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
          >
            <option value="Video">Video Lesson (Upload / YouTube / Facebook)</option>
            <option value="Article">Text + Image Lesson</option>
            <option value="Quiz">Interactive Quiz</option>
          </select>
        </div>
      </div>

      {/* Video Lesson Authoring */}
      {type === 'Video' && (
        <div className="space-y-3">
          <div className="flex flex-wrap items-center gap-2">
            <button
              type="button"
              onClick={() => setVideoMode('embed')}
              className={`inline-flex items-center gap-1.5 px-3 py-1.5 text-xs font-bold rounded-md border transition-colors ${
                videoMode === 'embed'
                  ? 'bg-violet-600 border-violet-600 text-white'
                  : 'bg-white dark:bg-zinc-800 border-gray-300 dark:border-zinc-700 text-gray-600 dark:text-zinc-300'
              }`}
            >
              <Link2 size={13} />
              YouTube / Facebook / URL
            </button>
            <button
              type="button"
              onClick={() => setVideoMode('upload')}
              className={`inline-flex items-center gap-1.5 px-3 py-1.5 text-xs font-bold rounded-md border transition-colors ${
                videoMode === 'upload'
                  ? 'bg-violet-600 border-violet-600 text-white'
                  : 'bg-white dark:bg-zinc-800 border-gray-300 dark:border-zinc-700 text-gray-600 dark:text-zinc-300'
              }`}
            >
              <Upload size={13} />
              Upload Video File
            </button>
          </div>

          {videoMode === 'embed' ? (
            <div>
              <label className="block text-xs font-semibold text-gray-500 dark:text-zinc-400 mb-1">
                Video URL (YouTube, Facebook, or direct MP4/WebM)
              </label>
              <input
                type="url"
                value={videoUrl}
                onChange={(e) => setVideoUrl(e.target.value)}
                className="w-full text-sm px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
                placeholder="https://www.youtube.com/watch?v=... or https://www.facebook.com/.../videos/..."
              />
            </div>
          ) : (
            <div className="space-y-2">
              <input
                ref={videoInputRef}
                type="file"
                accept="video/mp4,video/webm,video/ogg,video/quicktime,.m4v"
                onChange={handleVideoFileChange}
                className="hidden"
              />
              <button
                type="button"
                disabled={isUploadingVideo}
                onClick={() => videoInputRef.current?.click()}
                className="w-full border-2 border-dashed border-gray-300 dark:border-zinc-700 hover:border-violet-500 rounded-lg p-5 flex flex-col items-center justify-center gap-2 text-xs font-semibold text-gray-600 dark:text-zinc-300 transition-colors cursor-pointer disabled:opacity-60"
              >
                {isUploadingVideo ? (
                  <>
                    <Loader2 className="animate-spin text-violet-600" size={20} />
                    <span>Uploading video... {videoProgress}%</span>
                  </>
                ) : (
                  <>
                    <Upload size={20} className="text-violet-600" />
                    <span>Click to upload MP4, WebM, OGG, or MOV (max 200 MB)</span>
                  </>
                )}
              </button>

              {videoUrl && videoMode === 'upload' && (
                <div className="flex items-center gap-2 text-xs text-emerald-600 dark:text-emerald-400 font-medium">
                  <CheckCircle2 size={14} />
                  <span className="truncate">Video ready: {videoUrl}</span>
                </div>
              )}
            </div>
          )}

          {parsedVideo && (
            <div className="space-y-1">
              <span className="text-[11px] font-semibold uppercase tracking-wider text-gray-400">
                Preview ({parsedVideo.provider})
              </span>
              <div className="aspect-video w-full max-w-lg rounded-lg overflow-hidden bg-black border border-gray-200 dark:border-zinc-800">
                {parsedVideo.provider === 'youtube' || parsedVideo.provider === 'facebook' ? (
                  <iframe
                    src={parsedVideo.embedUrl}
                    title={title || 'Video preview'}
                    className="w-full h-full border-0"
                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
                    allowFullScreen
                  />
                ) : (
                  <video src={parsedVideo.embedUrl} controls className="w-full h-full object-contain" />
                )}
              </div>
            </div>
          )}
        </div>
      )}

      {/* Text + Image Lesson Authoring */}
      {type === 'Article' && (
        <div className="space-y-2.5">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <label className="block text-xs font-semibold text-gray-500 dark:text-zinc-400">
              Lesson Content (Text + Images, Markdown supported)
            </label>

            <div className="flex items-center gap-1.5">
              <input
                ref={imageInputRef}
                type="file"
                accept="image/png,image/jpeg,image/gif,image/webp"
                onChange={handleImageFileChange}
                className="hidden"
              />
              <button
                type="button"
                disabled={isUploadingImage}
                onClick={() => imageInputRef.current?.click()}
                className="inline-flex items-center gap-1 px-2.5 py-1 text-[11px] font-bold rounded border border-gray-300 dark:border-zinc-700 bg-white dark:bg-zinc-800 text-gray-700 dark:text-zinc-200 hover:border-violet-500 transition-colors cursor-pointer"
              >
                {isUploadingImage ? (
                  <Loader2 size={12} className="animate-spin" />
                ) : (
                  <ImageIcon size={12} />
                )}
                Upload Image
              </button>
              <button
                type="button"
                onClick={() => setShowImageUrlBox((v) => !v)}
                className="inline-flex items-center gap-1 px-2.5 py-1 text-[11px] font-bold rounded border border-gray-300 dark:border-zinc-700 bg-white dark:bg-zinc-800 text-gray-700 dark:text-zinc-200 hover:border-violet-500 transition-colors cursor-pointer"
              >
                <Link2 size={12} />
                Image URL
              </button>
              <button
                type="button"
                onClick={() => setArticleView(articleView === 'write' ? 'preview' : 'write')}
                className="inline-flex items-center gap-1 px-2.5 py-1 text-[11px] font-bold rounded border border-violet-300 dark:border-violet-800 bg-violet-50 dark:bg-violet-950/30 text-violet-700 dark:text-violet-300 cursor-pointer"
              >
                {articleView === 'write' ? <Eye size={12} /> : <Edit3 size={12} />}
                {articleView === 'write' ? 'Preview' : 'Write'}
              </button>
            </div>
          </div>

          {showImageUrlBox && (
            <div className="flex items-center gap-2">
              <input
                type="url"
                value={imageUrlInput}
                onChange={(e) => setImageUrlInput(e.target.value)}
                placeholder="https://example.com/diagram.png"
                className="flex-1 text-xs px-3 py-1.5 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              />
              <button
                type="button"
                onClick={handleInsertImageUrl}
                className="px-3 py-1.5 bg-violet-600 hover:bg-violet-700 text-white text-xs font-bold rounded-md"
              >
                Insert
              </button>
            </div>
          )}

          {articleView === 'write' ? (
            <textarea
              ref={contentTextareaRef}
              value={content}
              onChange={(e) => setContent(e.target.value)}
              rows={7}
              className="w-full text-sm px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500 font-mono"
              placeholder={'# Lesson Heading\n\nWrite your lesson text here. Click "Upload Image" above to embed images inline:\n![Diagram](https://example.com/diagram.png)'}
            />
          ) : (
            <div className="min-h-[160px] p-4 border border-gray-200 dark:border-zinc-800 rounded-md bg-white dark:bg-zinc-900">
              <RichLessonContent content={content} />
            </div>
          )}
        </div>
      )}

      {/* Quiz Lesson Authoring */}
      {type === 'Quiz' && (
        <div className="bg-amber-50/40 dark:bg-amber-950/15 border border-amber-200/70 dark:border-amber-900/40 p-3.5 rounded-lg text-xs text-amber-800 dark:text-amber-300 space-y-1.5">
          <p className="font-semibold">
            Interactive Quiz — place it between any lessons using Sort Order below.
          </p>
          <p>
            After clicking <strong>{initialValues ? 'Save Changes' : 'Create Lesson'}</strong>, click <strong>Configure Quiz</strong> on this lesson to add multiple-choice questions and mark the correct answers.
          </p>
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
          <label className="block text-xs font-semibold text-gray-500 dark:text-zinc-400 mb-1">
            Duration (Minutes)
          </label>
          <input
            type="number"
            min="0"
            value={durationMinutes}
            onChange={(e) => setDurationMinutes(parseInt(e.target.value, 10) || 0)}
            className="w-full text-sm px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
          />
        </div>

        <div>
          <label className="block text-xs font-semibold text-gray-500 dark:text-zinc-400 mb-1">
            Sort Order (Index)
          </label>
          <input
            type="number"
            min="0"
            value={orderIndex}
            onChange={(e) => setOrderIndex(parseInt(e.target.value, 10) || 0)}
            className="w-full text-sm px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
          />
        </div>

        <div className="flex items-center pt-5">
          <label className="flex items-center gap-2 cursor-pointer text-xs font-semibold text-gray-600 dark:text-zinc-300">
            <input
              type="checkbox"
              checked={isFree}
              onChange={(e) => setIsFree(e.target.checked)}
              className="rounded text-violet-600 focus:ring-violet-500"
            />
            <span>Free Preview Lesson</span>
          </label>
        </div>
      </div>

      {uploadError && (
        <div
          role="alert"
          className="p-2.5 rounded-md border border-red-200 dark:border-red-900/60 bg-red-50 dark:bg-red-950/30 text-xs font-medium text-red-700 dark:text-red-300"
        >
          {uploadError}
        </div>
      )}

      <div className="flex justify-end gap-2 border-t border-gray-200 dark:border-zinc-800 pt-3">
        <button
          type="button"
          onClick={onCancel}
          className="px-4 py-2 border border-gray-300 dark:border-zinc-700 text-gray-700 dark:text-zinc-300 text-xs font-bold rounded hover:bg-gray-100 dark:hover:bg-zinc-800 transition-colors"
        >
          Cancel
        </button>
        <button
          type="submit"
          disabled={isUploadingVideo || isUploadingImage}
          className="px-4 py-2 bg-violet-600 hover:bg-violet-700 disabled:bg-violet-400 text-white text-xs font-bold rounded transition-colors"
        >
          {initialValues ? 'Save Changes' : 'Create Lesson'}
        </button>
      </div>
    </form>
  );
};

export default LessonEditor;
