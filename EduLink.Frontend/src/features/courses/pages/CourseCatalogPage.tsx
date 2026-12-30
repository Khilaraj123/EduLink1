import React, { useMemo, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { Search, BookOpen, Plus, Compass } from 'lucide-react';
import useCourses from '../hooks/useCourses';
import CourseCard from '../components/CourseCard';
import useAuth from '../../auth/hooks/useAuth';
import type { CourseLevel } from '../types/course.types';

type ScopeTab = 'explore' | 'mine';
type LevelFilter = 'all' | CourseLevel;
type PriceFilter = 'all' | 'free' | 'paid';

export const CourseCatalogPage: React.FC = () => {
  const { user } = useAuth();
  const { courses, categories, studentDashboard, isLoading } = useCourses();
  const [searchParams, setSearchParams] = useSearchParams();

  const isInstructor = user?.role?.toLowerCase() === 'instructor';
  const isStudent = user?.role?.toLowerCase() === 'student';

  const tabParam = searchParams.get('tab');
  const activeScope: ScopeTab =
    tabParam === 'mine' || tabParam === 'enrolled' || tabParam === 'my'
      ? 'mine'
      : 'explore';

  const setActiveScope = (scope: ScopeTab) => {
    const next = new URLSearchParams(searchParams);
    if (scope === 'explore') {
      next.set('tab', 'explore');
    } else {
      next.set('tab', isInstructor ? 'my' : 'enrolled');
    }
    setSearchParams(next, { replace: true });
  };

  const [searchTerm, setSearchTerm] = useState('');
  const [selectedCategoryId, setSelectedCategoryId] = useState<string | null>(null);
  const [levelFilter, setLevelFilter] = useState<LevelFilter>('all');
  const [priceFilter, setPriceFilter] = useState<PriceFilter>('all');

  const enrolledCourseIds = useMemo(
    () => new Set((studentDashboard?.enrollments ?? []).map((e) => e.courseId)),
    [studentDashboard?.enrollments],
  );

  const scopedCounts = useMemo(() => {
    const exploreCount = courses.filter((course) =>
      isInstructor ? course.status === 'Published' || course.instructorId === user?.id : course.status === 'Published',
    ).length;

    const mineCount = courses.filter((course) => {
      if (isInstructor) return course.instructorId === user?.id;
      if (isStudent) return enrolledCourseIds.has(course.id);
      return false;
    }).length;

    return { exploreCount, mineCount };
  }, [courses, enrolledCourseIds, isInstructor, isStudent, user?.id]);

  const filteredCourses = useMemo(() => {
    const q = searchTerm.trim().toLowerCase();
    const selectedCategory = categories.find((c) => c.id === selectedCategoryId);

    return courses.filter((course) => {
      const matchesScope =
        activeScope === 'explore'
          ? isInstructor
            ? course.status === 'Published' || course.instructorId === user?.id
            : course.status === 'Published'
          : isInstructor
            ? course.instructorId === user?.id
            : isStudent
              ? enrolledCourseIds.has(course.id)
              : true;

      if (!matchesScope) return false;

      const matchesSearch =
        !q ||
        course.title.toLowerCase().includes(q) ||
        course.description.toLowerCase().includes(q);

      const matchesCategory =
        !selectedCategoryId ||
        (selectedCategory &&
          course.tags.some((t) => t.toLowerCase() === selectedCategory.name.toLowerCase()));

      const matchesLevel = levelFilter === 'all' || course.level === levelFilter;

      const matchesPrice =
        priceFilter === 'all' ||
        (priceFilter === 'free' && course.price === 0) ||
        (priceFilter === 'paid' && course.price > 0);

      return matchesSearch && matchesCategory && matchesLevel && matchesPrice;
    });
  }, [
    activeScope,
    categories,
    courses,
    enrolledCourseIds,
    isInstructor,
    isStudent,
    levelFilter,
    priceFilter,
    searchTerm,
    selectedCategoryId,
    user?.id,
  ]);

  const mineLabel = isInstructor ? 'My Courses' : 'Enrolled';

  return (
    <div className="max-w-7xl mx-auto text-left space-y-6 pb-8">
      {/* Header Toolbar */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            Courses
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            {isInstructor
              ? 'Explore published courses or manage the ones you own.'
              : 'Explore structured courses or jump back into your enrolled ones.'}
          </p>
        </div>

        <div className="flex items-center gap-2 shrink-0">
          {activeScope === 'mine' && (
            <button
              type="button"
              onClick={() => setActiveScope('explore')}
              className="inline-flex items-center justify-center gap-2 h-9 px-3.5 rounded-lg border border-[#e2e5ea] dark:border-[#334155] bg-[#ffffff] dark:bg-[#1b2336] hover:bg-[#f9fafb] dark:hover:bg-[#243047] text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] transition-colors cursor-pointer"
            >
              <Compass size={15} className="text-[#1564bf] dark:text-[#60a5fa]" />
              <span>Explore</span>
            </button>
          )}
          {isInstructor && (
            <Link
              to="/courses/create"
              className="inline-flex items-center justify-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] active:bg-[#0d47a1] text-[13px] font-medium text-[#ffffff] transition-colors shrink-0 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#1564bf] focus-visible:ring-offset-2"
            >
              <Plus size={15} />
              <span>Create Course</span>
            </Link>
          )}
        </div>
      </header>

      {/* Scope Tabs (Explore vs Enrolled / My Courses) */}
      {(isInstructor || isStudent) && (
        <nav
          aria-label="Course view"
          className="flex items-center gap-1 border-b border-[#e5e7eb] dark:border-[#262d3d]"
        >
          <button
            type="button"
            onClick={() => setActiveScope('explore')}
            className={`relative flex items-center gap-2 px-3.5 py-2.5 text-[13px] font-medium whitespace-nowrap transition-colors cursor-pointer ${
              activeScope === 'explore'
                ? 'text-[#1564bf] dark:text-[#60a5fa]'
                : 'text-[#6b7280] dark:text-[#94a3b8] hover:text-[#111827] dark:hover:text-[#f8fafc]'
            }`}
          >
            <Compass size={15} />
            <span>Explore</span>
            <span
              className={`inline-flex items-center justify-center min-w-[20px] h-[18px] px-1.5 rounded-full text-[11px] font-medium tabular-nums ${
                activeScope === 'explore'
                  ? 'bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] dark:text-[#93c5fd]'
                  : 'bg-[#f1f3f5] dark:bg-[#222938] text-[#6b7280] dark:text-[#94a3b8]'
              }`}
            >
              {scopedCounts.exploreCount}
            </span>
            {activeScope === 'explore' && (
              <span className="absolute bottom-0 left-0 right-0 h-[2px] bg-[#1564bf] dark:bg-[#60a5fa] rounded-full" />
            )}
          </button>

          <button
            type="button"
            onClick={() => setActiveScope('mine')}
            className={`relative flex items-center gap-2 px-3.5 py-2.5 text-[13px] font-medium whitespace-nowrap transition-colors cursor-pointer ${
              activeScope === 'mine'
                ? 'text-[#1564bf] dark:text-[#60a5fa]'
                : 'text-[#6b7280] dark:text-[#94a3b8] hover:text-[#111827] dark:hover:text-[#f8fafc]'
            }`}
          >
            <BookOpen size={15} />
            <span>{mineLabel}</span>
            <span
              className={`inline-flex items-center justify-center min-w-[20px] h-[18px] px-1.5 rounded-full text-[11px] font-medium tabular-nums ${
                activeScope === 'mine'
                  ? 'bg-[#eff6ff] dark:bg-[#1e3a5f]/60 text-[#1564bf] dark:text-[#93c5fd]'
                  : 'bg-[#f1f3f5] dark:bg-[#222938] text-[#6b7280] dark:text-[#94a3b8]'
              }`}
            >
              {scopedCounts.mineCount}
            </span>
            {activeScope === 'mine' && (
              <span className="absolute bottom-0 left-0 right-0 h-[2px] bg-[#1564bf] dark:bg-[#60a5fa] rounded-full" />
            )}
          </button>
        </nav>
      )}

      {/* Search & Filters */}
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-3">
        <div className="flex flex-col sm:flex-row sm:items-center gap-2.5 flex-1">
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

          <select
            aria-label="Filter by level"
            value={levelFilter}
            onChange={(e) => setLevelFilter(e.target.value as LevelFilter)}
            className="h-10 px-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#161b26] text-xs font-medium text-[#374151] dark:text-[#e2e8f0] outline-none focus:border-[#1564bf] cursor-pointer"
          >
            <option value="all">All Levels</option>
            <option value="Beginner">Beginner</option>
            <option value="Intermediate">Intermediate</option>
            <option value="Advanced">Advanced</option>
          </select>

          <select
            aria-label="Filter by price"
            value={priceFilter}
            onChange={(e) => setPriceFilter(e.target.value as PriceFilter)}
            className="h-10 px-3 rounded-lg border border-[#e2e5ea] dark:border-[#2f384c] bg-[#ffffff] dark:bg-[#161b26] text-xs font-medium text-[#374151] dark:text-[#e2e8f0] outline-none focus:border-[#1564bf] cursor-pointer"
          >
            <option value="all">All Prices</option>
            <option value="free">Free</option>
            <option value="paid">Paid</option>
          </select>
        </div>

        {!isLoading && (
          <span className="text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums shrink-0">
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
            {activeScope === 'mine'
              ? isInstructor
                ? "You don't own any courses yet"
                : "You haven't enrolled in any courses yet"
              : 'No courses found'}
          </h2>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            {activeScope === 'mine'
              ? isInstructor
                ? 'Create your first course or explore what others are teaching.'
                : 'Explore published courses and enroll to start learning.'
              : 'Try adjusting your search or filter selections.'}
          </p>
          {activeScope === 'mine' && (
            <div className="mt-4 flex items-center justify-center gap-2">
              <button
                type="button"
                onClick={() => setActiveScope('explore')}
                className="inline-flex items-center gap-1.5 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
              >
                <Compass size={14} />
                Explore Courses
              </button>
              {isInstructor && (
                <Link
                  to="/courses/create"
                  className="inline-flex items-center gap-1.5 h-9 px-4 rounded-lg border border-[#e2e5ea] dark:border-[#334155] text-[13px] font-medium text-[#374151] dark:text-[#e2e8f0] hover:bg-[#f9fafb] dark:hover:bg-[#243047] transition-colors"
                >
                  <Plus size={14} />
                  Create Course
                </Link>
              )}
            </div>
          )}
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
