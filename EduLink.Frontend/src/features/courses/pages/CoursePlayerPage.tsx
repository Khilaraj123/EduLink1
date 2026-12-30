import React from 'react';
import { useParams, Link } from 'react-router-dom';
import { ArrowLeft, ShieldAlert } from 'lucide-react';
import useCourse from '../hooks/useCourse';
import useCourses from '../hooks/useCourses';
import CoursePlayer from '../components/CoursePlayer';

export const CoursePlayerPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const { studentDashboard } = useCourses();
  const { course, isLoading } = useCourse(id);

  // Get enrollment matching courseId
  const enrollment = studentDashboard?.enrollments.find((e) => e.courseId === id);
  const enrollmentId = enrollment?.enrollmentId;

  if (isLoading) {
    return (
      <div className="h-[80vh] flex items-center justify-center">
        <div className="text-sm text-gray-500 dark:text-zinc-400">Loading classroom player...</div>
      </div>
    );
  }

  if (!course) {
    return (
      <div className="max-w-7xl mx-auto px-4 py-16 text-center">
        <ShieldAlert size={48} className="mx-auto text-red-500 mb-4" />
        <h2 className="text-xl font-bold text-gray-900 dark:text-white">Access Denied</h2>
        <p className="text-xs text-gray-550 dark:text-zinc-400 mt-2">
          Unable to load this course content. Make sure you are enrolled first.
        </p>
        <Link
          to={`/courses/${id}`}
          className="mt-6 inline-flex px-4 py-2 bg-violet-600 text-white font-bold text-xs rounded-lg hover:bg-violet-750"
        >
          View Details
        </Link>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50 dark:bg-zinc-950 flex flex-col">
      {/* Classroom Header */}
      <header className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl px-5 py-3.5 flex items-center justify-between gap-3 sticky top-0 z-30 shadow-xs">
        <div className="flex items-center gap-3 min-w-0">
          <Link
            to={`/courses/${id}`}
            aria-label="Back to course"
            className="p-2 hover:bg-gray-100 dark:hover:bg-zinc-800 rounded-lg text-gray-500 dark:text-zinc-400 transition-colors shrink-0"
          >
            <ArrowLeft size={18} />
          </Link>
          <div className="min-w-0">
            <h1 className="!text-xl !font-bold !leading-snug !m-0 text-gray-900 dark:text-white truncate">
              {course.title}
            </h1>
            <p className="text-xs leading-tight text-gray-500 dark:text-zinc-400 mt-0.5 mb-0">
              Classroom Learn Panel
            </p>
          </div>
        </div>
      </header>

      {/* Classroom Main Layout */}
      <div className="flex-1 pt-4">
        <CoursePlayer courseDetail={course} enrollmentId={enrollmentId} />
      </div>
    </div>
  );
};

export default CoursePlayerPage;
