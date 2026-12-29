import apiClient from '../../../lib/axios';

export interface LiveSession {
  id: string;
  classroomId: string;
  title: string;
  description?: string | null;
  meetingRoomId: string;
  scheduledAt: string;
  startedAt?: string | null;
  endedAt?: string | null;
  recordingUrl?: string | null;
  attendeeCount: number;
  isLive: boolean;
  sharePath?: string;
  mediaServerUrl: string;
}

export interface ClassroomNote {
  id: string;
  classroomId: string;
  authorId: string;
  title: string;
  content: string;
  fileUrl?: string | null;
  createdAt: string;
}

export const getClassroomSessions = async (classroomId: string): Promise<LiveSession[]> => {
  const res = await apiClient.get<LiveSession[]>(`/livesessions/classroom/${classroomId}`);
  return res.data;
};

export const createLiveSession = async (
  classroomId: string,
  payload: { title: string; description?: string; scheduledAt?: string; startImmediately?: boolean }
): Promise<LiveSession> => {
  const res = await apiClient.post<LiveSession>(`/livesessions/classroom/${classroomId}`, payload);
  return res.data;
};

export const startLiveSession = async (sessionId: string) => {
  const res = await apiClient.post(`/livesessions/${sessionId}/start`);
  return res.data;
};

export const endLiveSession = async (sessionId: string) => {
  const res = await apiClient.post(`/livesessions/${sessionId}/end`);
  return res.data;
};

export const joinLiveSession = async (sessionId: string) => {
  const res = await apiClient.post<{
    id: string;
    classroomId: string;
    title: string;
    meetingRoomId: string;
    mediaServerUrl: string;
    joinedAt: string;
    attendeeCount: number;
  }>(`/livesessions/${sessionId}/join`);
  return res.data;
};

export const leaveLiveSession = async (sessionId: string) => {
  await apiClient.post(`/livesessions/${sessionId}/leave`);
};

export const getClassroomNotes = async (classroomId: string): Promise<ClassroomNote[]> => {
  const res = await apiClient.get<ClassroomNote[]>(`/livesessions/classroom/${classroomId}/notes`);
  return res.data;
};

export const createClassroomNote = async (
  classroomId: string,
  payload: { title: string; content: string; fileUrl?: string }
): Promise<ClassroomNote> => {
  const res = await apiClient.post<ClassroomNote>(`/livesessions/classroom/${classroomId}/notes`, payload);
  return res.data;
};

export const deleteClassroomNote = async (noteId: string) => {
  await apiClient.delete(`/livesessions/notes/${noteId}`);
};
