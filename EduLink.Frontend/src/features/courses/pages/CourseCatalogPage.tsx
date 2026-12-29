import React, { useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { Search, BookOpen, Plus } from 'lucide-react';
import useCourses from '../hooks/useCourses';
import CourseCard from '../components/CourseCard';
import useAuth from '../../auth/hooks/useAuth';

export const CourseCatalogPage: React.FC = () => {
  const { user } = useAuth();
  const { courses, categories, isLoading } = useCourses();
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedCategoryId, setSelectedCategoryId] = useState<string | null>(null);

  const isInstructor = user?.role?.toLowerCase() === 'instructor';

  const filteredCourses = useMemo(() => {
    const q = searchTerm.trim().toLowerCase();
    const selectedCategory = categories.find((c) => c.id === selectedCategoryId);

    return courses.filter((course) => {
      const matchesSearch =
        !q ||
        course.title.toLowerCase().includes(q) ||
        course.description.toLowerCase().includes(q);
      const matchesCategory =
        !selectedCategoryId ||
        (selectedCategory &&
          course.tags.some((t) => t.toLowerCase() === selectedCategory.name.toLowerCase()));
      return matchesSearch && matchesCategory;
    });
  }, [categories, courses, searchTerm, selectedCategoryId]);

  return (
    <div className="max-w-7xl mx-auto text-left space-y-6 pb-8">
      {/* Header Toolbar */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            Courses
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            Explore structured courses taught by EduLink instructors.
          </p>
        </div>

        {isInstructor && (
          <Link
            to="/courses/create"
            className="inline-flex items-center justify-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-[13px] font-medium text-[#ffffff] transition-colors shrink-0 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf] focus-visible:ring-offset-2"
          >
            <Plus size={15} />
            <span>Create Course</span>
          </Link>
        )}
      </header>

      {/* Search & Count */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="relative flex-1 max-w-md">
          <Search
            size={15}
            className="absolute left-3 top-1/2 -translate-y-1/2 text-[#9ca3af] pointer-events-none"
          />
          <input
            type="text"
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            placeholder="Search courses by title or keyword..."
            aria-label="Search courses"
            className="w-full h-10 pl-9 pr-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#161b26] text-sm text-[#111827] dark:text-[#f8fafc] placeholder-[#9ca3af] dark:placeholder-[#64748b] outline-none transition-colors focus:border-[#1564bf] focus:ring-2 focus:ring-[#1564bf]/12"
          />
        </div>
        {!isLoading && (
          <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
            <strong className="font-semibold text-[#111827] dark:text-[#f8fafc]">{filteredCourses.length}</strong>{' '}
            {filteredCourses.length === 1 ? 'course' : 'courses'}
          </span>
        )}
      </div>

      {/* Category Filter Strip */}
      {categories.length > 0 && (
        <div className="flex items-center gap-2 overflow-x-auto pb-1">
          <button
            type="button"
            onClick={() => setSelectedCategoryId(null)}
            className={`h-8 px-3.5 rounded-full text-xs font-medium whitespace-nowrap transition-colors border cursor-pointer shrink-0 ${
              selectedCategoryId === null
                ? 'bg-[#1564bf] border-[#1564bf] text-[#ffffff]'
                : 'bg-[#ffffff] dark:bg-[#161b26] border-[#e2e5ea] dark:border-[#2f384c] text-[#4b5563] dark:text-[#cbd5e1] hover:border-[#cfd4dc] dark:hover:border-[#475569]'
            }`}
          >
            All Categories
          </button>
          {categories.map((category) => (
            <button
              key={category.id}
              type="button"
              onClick={() => setSelectedCategoryId(category.id)}
              className={`h-8 px-3.5 rounded-full text-xs font-medium whitespace-nowrap transition-colors border cursor-pointer shrink-0 ${
                selectedCategoryId === category.id
                  ? 'bg-[#1564bf] border-[#1564bf] text-[#ffffff]'
                  : 'bg-[#ffffff] dark:bg-[#161b26] border-[#e2e5ea] dark:border-[#2f384c] text-[#4b5563] dark:text-[#cbd5e1] hover:border-[#cfd4dc] dark:hover:border-[#475569]'
              }`}
            >
              {category.name}
            </button>
          ))}
        </div>
      )}

      {/* Course Grid */}
      {isLoading ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 animate-pulse" aria-busy="true" aria-label="Loading courses">
          {[0, 1, 2, 3, 4, 5].map((n) => (
            <div
              key={n}
              className="h-72 border border-[#e5e7eb] dark:border-[#262d3d] rounded-xl bg-[#ffffff] dark:bg-[#161b26]"
            />
          ))}
        </div>
      ) : filteredCourses.length === 0 ? (
        <div className="rounded-xl border border-dashed border-[#d1d5db] dark:border-[#334155] bg-[#ffffff] dark:bg-[#161b26] py-16 px-6 text-center max-w-lg mx-auto">
          <div className="w-12 h-12 rounded-xl bg-[#eff6ff] dark:bg-[#1e3a5f]/50 text-[#1564bf] dark:text-[#60a5fa] flex items-center justify-center mx-auto mb-3">
            <BookOpen size={24} />
          </div>
          <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
            No courses found
          </h2>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            Try adjusting your search or selecting a different category.
          </p>
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          {filteredCourses.map((course) => (
            <CourseCard key={course.id} course={course} />
          ))}
        </div>
      )}
    </div>
  );
};

export default CourseCatalogPage;
