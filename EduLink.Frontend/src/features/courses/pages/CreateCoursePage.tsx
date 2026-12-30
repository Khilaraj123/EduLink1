import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { ArrowLeft, Check, ImagePlus, Loader2, Pencil, Plus, Trash2, X } from 'lucide-react';
import useCourses from '../hooks/useCourses';
import useAuth from '../../auth/hooks/useAuth';
import { uploadLessonMedia } from '../api/lessonApi';
import type { CourseLevel } from '../types/course.types';

export const CreateCoursePage: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAuth();
  const {
    createCourse,
    categories,
    isCreating,
    createCategory,
    isCreatingCategory,
    updateCategory,
    isUpdatingCategory,
  } = useCourses();

  // Form states
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [price, setPrice] = useState(0);
  const [level, setLevel] = useState<CourseLevel>('Beginner');
  const [language, setLanguage] = useState('English');
  const [tagsString, setTagsString] = useState('');
  const [selectedCategoryName, setSelectedCategoryName] = useState('');
  const [thumbnailUrl, setThumbnailUrl] = useState<string>('');
  const [isUploadingBanner, setIsUploadingBanner] = useState(false);
  const [bannerError, setBannerError] = useState('');
  const [submitError, setSubmitError] = useState('');

  const handleBannerUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setBannerError('');
    setIsUploadingBanner(true);
    try {
      const uploaded = await uploadLessonMedia(file);
      if (uploaded.kind !== 'image') {
        setBannerError('Please upload an image file (PNG, JPG, GIF, or WebP).');
        return;
      }
      setThumbnailUrl(uploaded.url);
    } catch (err: unknown) {
      const message = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setBannerError(message || 'Failed to upload banner image.');
    } finally {
      setIsUploadingBanner(false);
      e.target.value = '';
    }
  };

  // Inline custom category create/edit state
  const [categoryMode, setCategoryMode] = useState<'none' | 'create' | 'edit'>('none');
  const [categoryNameInput, setCategoryNameInput] = useState('');
  const [categoryDescInput, setCategoryDescInput] = useState('');
  const [categoryError, setCategoryError] = useState('');

  const selectedCategory = categories.find((c) => c.name === selectedCategoryName);
  const canEditSelectedCategory =
    !!selectedCategory &&
    !!user &&
    (user.role === 'admin' || selectedCategory.createdBy === user.id);

  const openCreateCategory = () => {
    setCategoryMode('create');
    setCategoryNameInput('');
    setCategoryDescInput('');
    setCategoryError('');
  };

  const openEditCategory = () => {
    if (!selectedCategory) return;
    setCategoryMode('edit');
    setCategoryNameInput(selectedCategory.name);
    setCategoryDescInput(selectedCategory.description || '');
    setCategoryError('');
  };

  const closeCategoryForm = () => {
    setCategoryMode('none');
    setCategoryNameInput('');
    setCategoryDescInput('');
    setCategoryError('');
  };

  const handleSaveCategory = async () => {
    const trimmedName = categoryNameInput.trim();
    if (!trimmedName) {
      setCategoryError('Category name is required.');
      return;
    }

    setCategoryError('');
    try {
      if (categoryMode === 'create') {
        const created = await createCategory({
          name: trimmedName,
          description: categoryDescInput.trim() || null,
        });
        setSelectedCategoryName(created.name);
        closeCategoryForm();
      } else if (categoryMode === 'edit' && selectedCategory) {
        const updated = await updateCategory({
          id: selectedCategory.id,
          data: {
            name: trimmedName,
            description: categoryDescInput.trim() || null,
          },
        });
        setSelectedCategoryName(updated.name);
        closeCategoryForm();
      }
    } catch (err: unknown) {
      const message =
        (err as { response?: { data?: { message?: string } } })?.response?.data?.message ||
        'Failed to save category. Please try again.';
      setCategoryError(message);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user || !title.trim()) return;

    setSubmitError('');

    if (description.trim().length < 20) {
      setSubmitError('Course description must be at least 20 characters.');
      return;
    }

    // Build tags array
    const tags = tagsString
      .split(',')
      .map((t) => t.trim())
      .filter((t) => t.length > 0);

    if (selectedCategoryName) {
      tags.push(selectedCategoryName);
    }

    try {
      const newCourse = await createCourse({
        title,
        description,
        instructorId: user.id,
        price,
        currency: 'USD',
        level,
        language,
        tags,
        thumbnailUrl: thumbnailUrl || undefined,
      });

      // Redirect to edit page so instructor can build curriculum
      navigate(`/courses/${newCourse.id}/edit`);
    } catch (error: unknown) {
      console.error('Failed to create course', error);
      const data = (error as { response?: { data?: { message?: string; Message?: string; errors?: Record<string, string[]> } } })?.response?.data;
      const validationMessage = data?.errors
        ? Object.values(data.errors).flat().join(' ')
        : undefined;
      setSubmitError(
        validationMessage ||
          data?.message ||
          data?.Message ||
          'Error creating course. Please try again.'
      );
    }
  };

  return (
    <div className="max-w-3xl mx-auto px-4 py-8 space-y-6">
      {/* Header */}
      <div className="flex items-center gap-3 border-b border-gray-150 dark:border-zinc-800 pb-4">
        <Link
          to="/courses"
          className="p-1.5 hover:bg-gray-100 dark:hover:bg-zinc-850 rounded-lg text-gray-500 dark:text-zinc-400 transition-colors"
        >
          <ArrowLeft size={18} />
        </Link>
        <div>
          <h1 className="text-xl font-black text-gray-900 dark:text-white">Create New Course</h1>
          <p className="text-xs text-gray-500 dark:text-zinc-400">Setup your course metadata & configuration</p>
        </div>
      </div>

      {/* Form Card */}
      <form onSubmit={handleSubmit} className="border border-gray-200 dark:border-zinc-800 bg-white dark:bg-zinc-900 rounded-2xl p-6 space-y-6">
        <div className="space-y-4">
          <div>
            <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Course Title</label>
            <input
              type="text"
              required
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              placeholder="e.g. Complete React & TypeScript Guide 2026"
            />
          </div>

          <div>
            <div className="flex items-center justify-between mb-1">
              <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400">Description</label>
              <span className="text-[11px] text-gray-400 dark:text-zinc-500">
                {description.trim().length}/20 min characters
              </span>
            </div>
            <textarea
              required
              minLength={20}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              rows={4}
              className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-855 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              placeholder="Write a brief overview describing what students will learn in this course..."
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Price (USD)</label>
              <input
                type="number"
                min="0"
                required
                value={price}
                onChange={(e) => setPrice(parseFloat(e.target.value) || 0)}
                className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              />
            </div>

            <div>
              <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Course Level</label>
              <select
                value={level}
                onChange={(e) => setLevel(e.target.value as CourseLevel)}
                className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              >
                <option value="Beginner">Beginner Level</option>
                <option value="Intermediate">Intermediate Level</option>
                <option value="Advanced">Advanced Level</option>
              </select>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Language</label>
              <input
                type="text"
                required
                value={language}
                onChange={(e) => setLanguage(e.target.value)}
                className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
                placeholder="e.g. English, Spanish"
              />
            </div>

            <div>
              <div className="flex items-center justify-between mb-1">
                <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400">Category</label>
                <div className="flex items-center gap-2">
                  {canEditSelectedCategory && (
                    <button
                      type="button"
                      onClick={openEditCategory}
                      className="inline-flex items-center gap-1 text-[11px] font-semibold text-gray-600 dark:text-zinc-300 hover:text-violet-600 dark:hover:text-violet-400 transition-colors"
                    >
                      <Pencil size={12} />
                      Edit
                    </button>
                  )}
                  <button
                    type="button"
                    onClick={openCreateCategory}
                    className="inline-flex items-center gap-1 text-[11px] font-semibold text-violet-600 dark:text-violet-400 hover:text-violet-700 dark:hover:text-violet-300 transition-colors"
                  >
                    <Plus size={12} />
                    New
                  </button>
                </div>
              </div>
              <select
                value={selectedCategoryName}
                onChange={(e) => setSelectedCategoryName(e.target.value)}
                className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              >
                <option value="">Select Category</option>
                {categories.map((cat) => (
                  <option key={cat.id} value={cat.name}>
                    {cat.name}
                  </option>
                ))}
              </select>

              {categoryMode !== 'none' && (
                <div className="mt-2.5 p-3 border border-violet-200 dark:border-violet-900/60 bg-violet-50/50 dark:bg-zinc-800/60 rounded-lg space-y-2.5">
                  <div className="flex items-center justify-between">
                    <span className="text-xs font-bold text-gray-800 dark:text-zinc-200">
                      {categoryMode === 'create' ? 'Create Custom Category' : 'Edit Category'}
                    </span>
                    <button
                      type="button"
                      onClick={closeCategoryForm}
                      className="text-gray-400 hover:text-gray-600 dark:hover:text-zinc-200"
                      aria-label="Close category form"
                    >
                      <X size={14} />
                    </button>
                  </div>

                  <input
                    type="text"
                    maxLength={100}
                    value={categoryNameInput}
                    onChange={(e) => setCategoryNameInput(e.target.value)}
                    placeholder="Category name"
                    className="w-full text-xs px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-900 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
                  />

                  <input
                    type="text"
                    maxLength={500}
                    value={categoryDescInput}
                    onChange={(e) => setCategoryDescInput(e.target.value)}
                    placeholder="Description (optional)"
                    className="w-full text-xs px-3 py-2 border border-gray-300 dark:border-zinc-700 rounded-md bg-white dark:bg-zinc-900 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
                  />

                  {categoryError && (
                    <p className="text-[11px] font-medium text-red-600 dark:text-red-400">
                      {categoryError}
                    </p>
                  )}

                  <div className="flex justify-end gap-2">
                    <button
                      type="button"
                      onClick={closeCategoryForm}
                      className="px-2.5 py-1.5 text-[11px] font-semibold text-gray-600 dark:text-zinc-300 hover:bg-gray-200/70 dark:hover:bg-zinc-700 rounded-md transition-colors"
                    >
                      Cancel
                    </button>
                    <button
                      type="button"
                      onClick={handleSaveCategory}
                      disabled={isCreatingCategory || isUpdatingCategory}
                      className="px-3 py-1.5 text-[11px] font-semibold bg-violet-600 hover:bg-violet-700 disabled:bg-violet-400 text-white rounded-md transition-colors"
                    >
                      {isCreatingCategory || isUpdatingCategory
                        ? 'Saving...'
                        : categoryMode === 'create'
                          ? 'Save Category'
                          : 'Update Category'}
                    </button>
                  </div>
                </div>
              )}
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">
              Course Banner Image (16:9 recommended)
            </label>
            {thumbnailUrl ? (
              <div className="relative aspect-[16/9] w-full max-w-md rounded-xl overflow-hidden border border-gray-200 dark:border-zinc-700 bg-gray-100 dark:bg-zinc-800">
                <img src={thumbnailUrl} alt="Course banner preview" className="w-full h-full object-cover" />
                <button
                  type="button"
                  onClick={() => setThumbnailUrl('')}
                  className="absolute top-2 right-2 inline-flex items-center gap-1 px-2.5 py-1 rounded-lg bg-black/70 hover:bg-black/85 text-white text-[11px] font-semibold cursor-pointer"
                >
                  <Trash2 size={12} />
                  Remove
                </button>
              </div>
            ) : (
              <label className="flex flex-col items-center justify-center gap-2 aspect-[16/9] w-full max-w-md rounded-xl border-2 border-dashed border-gray-300 dark:border-zinc-700 hover:border-violet-500 hover:bg-gray-50 dark:hover:bg-zinc-800/60 text-xs font-semibold text-gray-600 dark:text-zinc-300 cursor-pointer transition-colors">
                {isUploadingBanner ? (
                  <>
                    <Loader2 size={22} className="animate-spin text-violet-600" />
                    <span>Uploading banner...</span>
                  </>
                ) : (
                  <>
                    <ImagePlus size={22} className="text-gray-400" />
                    <span>Click to upload course banner (PNG, JPG, WebP)</span>
                  </>
                )}
                <input
                  type="file"
                  accept="image/png,image/jpeg,image/gif,image/webp"
                  disabled={isUploadingBanner}
                  onChange={handleBannerUpload}
                  className="hidden"
                />
              </label>
            )}
            {bannerError && (
              <p className="mt-1.5 text-[11px] font-medium text-red-600 dark:text-red-400">{bannerError}</p>
            )}
          </div>

          <div>
            <label className="block text-xs font-bold text-gray-500 dark:text-zinc-400 mb-1">Tags (Comma separated)</label>
            <input
              type="text"
              value={tagsString}
              onChange={(e) => setTagsString(e.target.value)}
              className="w-full text-sm px-3.5 py-2.5 border border-gray-300 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-850 text-gray-900 dark:text-white focus:outline-none focus:ring-1 focus:ring-violet-500"
              placeholder="e.g. webdev, react, frontend"
            />
          </div>
        </div>

        {submitError && (
          <div className="p-3 rounded-lg border border-red-200 dark:border-red-900/60 bg-red-50 dark:bg-red-950/30 text-xs font-medium text-red-700 dark:text-red-300">
            {submitError}
          </div>
        )}

        <div className="flex justify-end gap-3 border-t border-gray-150 dark:border-zinc-800 pt-4">
          <Link
            to="/courses"
            className="px-4 py-2.5 border border-gray-350 dark:border-zinc-700 text-gray-700 dark:text-zinc-300 text-xs font-bold rounded-lg hover:bg-gray-100 dark:hover:bg-zinc-800 transition-colors"
          >
            Cancel
          </Link>
          <button
            type="submit"
            disabled={isCreating}
            className="inline-flex items-center gap-1.5 px-5 py-2.5 bg-violet-600 hover:bg-violet-750 disabled:bg-violet-400 text-white text-xs font-bold rounded-lg transition-colors shadow-sm"
          >
            <Check size={16} />
            {isCreating ? 'Creating...' : 'Create Course'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default CreateCoursePage;
