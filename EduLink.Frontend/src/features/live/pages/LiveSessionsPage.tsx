import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Video, Plus, Copy, FileText, Trash2, Radio } from 'lucide-react';
import {
  getClassroomSessions,
  createLiveSession,
  getClassroomNotes,
  createClassroomNote,
  deleteClassroomNote,
} from '../api/liveApi';
import { useAuth } from '../../auth/hooks/useAuth';

export const LiveSessionsPage: React.FC = () => {
  const { classroomId } = useParams<{ classroomId: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { user } = useAuth();
  const isHost = user?.role === 'instructor' || user?.role === 'admin';

  const [title, setTitle] = useState('');
  const [noteTitle, setNoteTitle] = useState('');
  const [noteContent, setNoteContent] = useState('');

  const { data: sessions = [] } = useQuery({
    queryKey: ['live-sessions', classroomId],
    queryFn: () => getClassroomSessions(classroomId!),
    enabled: !!classroomId,
  });

  const { data: notes = [] } = useQuery({
    queryKey: ['classroom-notes', classroomId],
    queryFn: () => getClassroomNotes(classroomId!),
    enabled: !!classroomId,
  });

  const startNowMutation = useMutation({
    mutationFn: () =>
      createLiveSession(classroomId!, {
        title: title.trim() || 'Live Class Session',
        startImmediately: true,
      }),
    onSuccess: (created) => {
      queryClient.invalidateQueries({ queryKey: ['live-sessions', classroomId] });
      navigate(`/live/${created.id}`);
    },
  });

  const addNoteMutation = useMutation({
    mutationFn: () =>
      createClassroomNote(classroomId!, {
        title: noteTitle.trim(),
        content: noteContent.trim(),
      }),
    onSuccess: () => {
      setNoteTitle('');
      setNoteContent('');
      queryClient.invalidateQueries({ queryKey: ['classroom-notes', classroomId] });
    },
  });

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-8">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-black text-gray-900 dark:text-white">Live Classes & Notes</h1>
          <p className="text-sm text-gray-500 dark:text-zinc-400">
            Start or join a mediasoup video classroom and access shared notes.
          </p>
        </div>
        {isHost && (
          <div className="flex items-center gap-2">
            <input
              type="text"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              placeholder="Class title..."
              className="px-3 py-2 text-sm border border-gray-200 dark:border-zinc-700 rounded-lg bg-white dark:bg-zinc-900"
            />
            <button
              onClick={() => startNowMutation.mutate()}
              disabled={startNowMutation.isPending}
              className="inline-flex items-center gap-2 px-4 py-2 bg-violet-600 hover:bg-violet-700 text-white text-sm font-bold rounded-lg"
            >
              <Video size={16} />
              Start Live Class
            </button>
          </div>
        )}
      </div>

      <section className="space-y-3">
        <h2 className="text-lg font-bold text-gray-900 dark:text-white">Sessions</h2>
        {sessions.length === 0 ? (
          <p className="text-sm text-gray-400">No live sessions scheduled yet.</p>
        ) : (
          <div className="grid gap-3">
            {sessions.map((s) => (
              <div
                key={s.id}
                className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4 flex items-center justify-between gap-4"
              >
                <div>
                  <div className="flex items-center gap-2">
                    <span className="font-bold text-gray-900 dark:text-white">{s.title}</span>
                    {s.isLive && (
                      <span className="inline-flex items-center gap-1 text-[11px] font-bold px-2 py-0.5 rounded-full bg-red-100 text-red-700 dark:bg-red-950/40 dark:text-red-400">
                        <Radio size={12} /> LIVE
                      </span>
                    )}
                  </div>
                  <p className="text-xs text-gray-500 mt-0.5">
                    Room: {s.meetingRoomId} • {s.attendeeCount} attendees
                  </p>
                </div>
                <div className="flex items-center gap-2">
                  <button
                    onClick={() => navigator.clipboard.writeText(`${window.location.origin}/live/${s.id}`)}
                    className="p-2 border border-gray-200 dark:border-zinc-700 rounded-lg text-gray-600 dark:text-zinc-300 hover:bg-gray-50 dark:hover:bg-zinc-800"
                    title="Copy share link"
                  >
                    <Copy size={14} />
                  </button>
                  {s.isLive && (
                    <button
                      onClick={() => navigate(`/live/${s.id}`)}
                      className="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold rounded-lg"
                    >
                      Join Class
                    </button>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </section>

      <section className="space-y-4">
        <h2 className="text-lg font-bold text-gray-900 dark:text-white flex items-center gap-2">
          <FileText size={18} /> Shared Class Notes
        </h2>
        {isHost && (
          <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4 space-y-3">
            <input
              type="text"
              value={noteTitle}
              onChange={(e) => setNoteTitle(e.target.value)}
              placeholder="Note title..."
              className="w-full px-3 py-2 text-sm border border-gray-200 dark:border-zinc-700 rounded-lg bg-transparent"
            />
            <textarea
              value={noteContent}
              onChange={(e) => setNoteContent(e.target.value)}
              placeholder="Write lecture notes or paste links..."
              rows={3}
              className="w-full px-3 py-2 text-sm border border-gray-200 dark:border-zinc-700 rounded-lg bg-transparent"
            />
            <button
              onClick={() => addNoteMutation.mutate()}
              disabled={!noteTitle.trim() || !noteContent.trim() || addNoteMutation.isPending}
              className="inline-flex items-center gap-1.5 px-4 py-2 bg-violet-600 hover:bg-violet-700 disabled:opacity-50 text-white text-xs font-bold rounded-lg"
            >
              <Plus size={14} /> Post Note
            </button>
          </div>
        )}
        <div className="grid gap-3">
          {notes.map((n) => (
            <div
              key={n.id}
              className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-4 space-y-2"
            >
              <div className="flex items-start justify-between">
                <h3 className="font-bold text-sm text-gray-900 dark:text-white">{n.title}</h3>
                {isHost && (
                  <button
                    onClick={async () => {
                      await deleteClassroomNote(n.id);
                      queryClient.invalidateQueries({ queryKey: ['classroom-notes', classroomId] });
                    }}
                    className="text-gray-400 hover:text-red-500"
                  >
                    <Trash2 size={14} />
                  </button>
                )}
              </div>
              <p className="text-xs text-gray-600 dark:text-zinc-300 whitespace-pre-wrap">{n.content}</p>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
};

export default LiveSessionsPage;
