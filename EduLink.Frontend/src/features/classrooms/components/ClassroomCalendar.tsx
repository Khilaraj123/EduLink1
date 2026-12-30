import React, { useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { Calendar, Clock, Loader2, AlertCircle } from 'lucide-react';
import { getAssignmentsByClassroom } from '../../assignments/api/assignmentsApi';
import { getClassroomSessions } from '../../live/api/liveApi';

interface CalendarEvent {
  id: string;
  title: string;
  date: string;
  type: 'assignment' | 'live';
  href: string;
  meta?: string;
}

interface ClassroomCalendarProps {
  classroomId: string;
}

export const ClassroomCalendar: React.FC<ClassroomCalendarProps> = ({ classroomId }) => {
  const navigate = useNavigate();

  const assignmentsQuery = useQuery({
    queryKey: ['assignments', classroomId],
    queryFn: () => getAssignmentsByClassroom(classroomId),
    enabled: !!classroomId,
  });

  const sessionsQuery = useQuery({
    queryKey: ['live-sessions', classroomId],
    queryFn: () => getClassroomSessions(classroomId),
    enabled: !!classroomId,
  });

  const isLoading = assignmentsQuery.isLoading || sessionsQuery.isLoading;
  const hasError = assignmentsQuery.isError && sessionsQuery.isError;

  const events = useMemo<CalendarEvent[]>(() => {
    const items: CalendarEvent[] = [];

    for (const assignment of assignmentsQuery.data ?? []) {
      items.push({
        id: `assignment-${assignment.id}`,
        title: assignment.title,
        date: assignment.dueDate,
        type: 'assignment',
        href: `/assignments/${assignment.id}`,
        meta: `${assignment.maxScore} pts`,
      });
    }

    for (const session of sessionsQuery.data ?? []) {
      items.push({
        id: `live-${session.id}`,
        title: session.title,
        date: session.scheduledAt,
        type: 'live',
        href: session.isLive ? `/live/${session.id}` : `/classrooms/${classroomId}/live`,
        meta: session.isLive ? 'Live now' : undefined,
      });
    }

    return items.sort(
      (a, b) => new Date(a.date).getTime() - new Date(b.date).getTime(),
    );
  }, [assignmentsQuery.data, sessionsQuery.data, classroomId]);

  return (
    <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-5 shadow-sm">
      <div className="flex items-center gap-2 mb-4 border-b border-gray-100 dark:border-zinc-800 pb-2">
        <Calendar className="text-violet-600" size={18} />
        <h3 className="font-bold text-gray-900 dark:text-white text-base">
          Upcoming Schedule
        </h3>
      </div>

      {isLoading ? (
        <div className="py-10 flex flex-col items-center justify-center gap-2 text-gray-400">
          <Loader2 className="animate-spin text-violet-600" size={24} />
          <span className="text-xs">Loading schedule...</span>
        </div>
      ) : hasError ? (
        <div
          role="alert"
          className="py-8 flex flex-col items-center justify-center gap-2 text-center text-red-500"
        >
          <AlertCircle size={22} />
          <p className="text-xs font-medium">Unable to load classroom schedule.</p>
        </div>
      ) : events.length === 0 ? (
        <div className="py-10 text-center space-y-1">
          <p className="text-sm font-semibold text-gray-700 dark:text-zinc-300">
            No upcoming events
          </p>
          <p className="text-xs text-gray-400">
            Assignments and scheduled live sessions for this classroom will appear here.
          </p>
        </div>
      ) : (
        <div className="space-y-3">
          {events.map((event) => {
            const badgeColors = {
              assignment: 'bg-blue-50 text-blue-700 dark:bg-blue-950/30 dark:text-blue-400',
              live: 'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/30 dark:text-emerald-400',
            };
            const badgeLabel = event.type === 'live' ? 'live session' : 'assignment';

            return (
              <button
                key={event.id}
                type="button"
                onClick={() => navigate(event.href)}
                className="w-full text-left p-3 border border-gray-100 dark:border-zinc-800 hover:border-violet-300 dark:hover:border-violet-700 rounded-lg flex items-center justify-between gap-4 transition-colors cursor-pointer"
              >
                <div className="space-y-1 min-w-0">
                  <div className="flex items-center gap-2">
                    <span className={`px-2 py-0.5 text-xs font-semibold rounded ${badgeColors[event.type]}`}>
                      {badgeLabel}
                    </span>
                    {event.meta && (
                      <span className="text-[11px] font-medium text-gray-400">
                        {event.meta}
                      </span>
                    )}
                  </div>
                  <p className="text-sm font-semibold text-gray-800 dark:text-zinc-200 mt-1 truncate">
                    {event.title}
                  </p>
                </div>

                <div className="flex items-center gap-1.5 text-xs text-gray-400 shrink-0">
                  <Clock size={14} />
                  <span>{new Date(event.date).toLocaleDateString()}</span>
                </div>
              </button>
            );
          })}
        </div>
      )}
    </div>
  );
};

export default ClassroomCalendar;
