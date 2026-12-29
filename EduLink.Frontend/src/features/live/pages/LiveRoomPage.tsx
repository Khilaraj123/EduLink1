import React, { useEffect, useState, useRef } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Mic, MicOff, Video, VideoOff, PhoneOff, Copy, Check, Users, MonitorUp } from 'lucide-react';
import { joinLiveSession, leaveLiveSession, endLiveSession } from '../api/liveApi';
import { useAuth } from '../../auth/hooks/useAuth';

export const LiveRoomPage: React.FC = () => {
  const { sessionId } = useParams<{ sessionId: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();
  const localVideoRef = useRef<HTMLVideoElement | null>(null);
  const streamRef = useRef<MediaStream | null>(null);

  const [sessionInfo, setSessionInfo] = useState<{
    classroomId: string;
    title: string;
    meetingRoomId: string;
    mediaServerUrl: string;
    attendeeCount: number;
  } | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [micOn, setMicOn] = useState(true);
  const [camOn, setCamOn] = useState(true);
  const [copied, setCopied] = useState(false);

  const isHost = user?.role === 'instructor' || user?.role === 'admin';

  useEffect(() => {
    if (!sessionId) return;
    let active = true;

    joinLiveSession(sessionId)
      .then((info) => {
        if (active) setSessionInfo(info);
      })
      .catch((err) => {
        if (active) setError(err?.response?.data?.message || 'Unable to join live session.');
      });

    navigator.mediaDevices
      ?.getUserMedia({ video: true, audio: true })
      .then((stream) => {
        if (!active) {
          stream.getTracks().forEach((t) => t.stop());
          return;
        }
        streamRef.current = stream;
        if (localVideoRef.current) {
          localVideoRef.current.srcObject = stream;
        }
      })
      .catch(() => {
        // Camera/mic optional when unavailable
      });

    return () => {
      active = false;
      streamRef.current?.getTracks().forEach((t) => t.stop());
      if (sessionId) {
        leaveLiveSession(sessionId).catch(() => {});
      }
    };
  }, [sessionId]);

  const toggleMic = () => {
    streamRef.current?.getAudioTracks().forEach((t) => {
      t.enabled = !micOn;
    });
    setMicOn((v) => !v);
  };

  const toggleCam = () => {
    streamRef.current?.getVideoTracks().forEach((t) => {
      t.enabled = !camOn;
    });
    setCamOn((v) => !v);
  };

  const handleShareScreen = async () => {
    try {
      const screenStream = await navigator.mediaDevices.getDisplayMedia({ video: true });
      if (localVideoRef.current) {
        localVideoRef.current.srcObject = screenStream;
      }
    } catch {
      // User cancelled screen share
    }
  };

  const handleCopyLink = () => {
    navigator.clipboard.writeText(window.location.href);
    setCopied(true);
    setTimeout(() => setCopied(false), 2000);
  };

  const handleLeave = async () => {
    streamRef.current?.getTracks().forEach((t) => t.stop());
    if (sessionId) await leaveLiveSession(sessionId).catch(() => {});
    navigate(sessionInfo ? `/classrooms/${sessionInfo.classroomId}/live` : '/classrooms');
  };

  const handleEndForAll = async () => {
    if (!sessionId) return;
    await endLiveSession(sessionId);
    handleLeave();
  };

  if (error) {
    return (
      <div className="min-h-screen bg-zinc-950 text-white flex flex-col items-center justify-center p-6 gap-4">
        <p className="text-red-400 font-semibold">{error}</p>
        <button
          onClick={() => navigate('/classrooms')}
          className="px-4 py-2 bg-violet-600 rounded-lg text-sm font-bold"
        >
          Back to Classrooms
        </button>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-zinc-950 text-white flex flex-col">
      <header className="px-6 py-3 bg-zinc-900 border-b border-zinc-800 flex items-center justify-between">
        <div>
          <h1 className="font-bold text-base">{sessionInfo?.title || 'Connecting to Live Class...'}</h1>
          <p className="text-xs text-zinc-400">
            Mediasoup Room: {sessionInfo?.meetingRoomId || '...'} • {sessionInfo?.mediaServerUrl}
          </p>
        </div>
        <div className="flex items-center gap-3">
          <span className="inline-flex items-center gap-1.5 text-xs bg-zinc-800 px-3 py-1.5 rounded-full">
            <Users size={14} className="text-emerald-400" />
            {sessionInfo?.attendeeCount ?? 0} joined
          </span>
          <button
            onClick={handleCopyLink}
            className="inline-flex items-center gap-1.5 text-xs font-semibold bg-zinc-800 hover:bg-zinc-700 px-3 py-1.5 rounded-lg"
          >
            {copied ? <Check size={14} className="text-emerald-400" /> : <Copy size={14} />}
            {copied ? 'Link Copied' : 'Copy Join Link'}
          </button>
        </div>
      </header>

      <main className="flex-1 p-6 flex items-center justify-center">
        <div className="w-full max-w-4xl aspect-video bg-zinc-900 border border-zinc-800 rounded-2xl overflow-hidden relative flex items-center justify-center">
          <video ref={localVideoRef} autoPlay playsInline muted className="w-full h-full object-cover" />
          <div className="absolute bottom-3 left-3 bg-black/60 px-3 py-1 rounded-full text-xs font-medium">
            {user?.name || 'You'} {camOn ? '' : '(Camera off)'}
          </div>
        </div>
      </main>

      <footer className="py-4 bg-zinc-900 border-t border-zinc-800 flex items-center justify-center gap-3">
        <button
          onClick={toggleMic}
          className={`p-3 rounded-full ${micOn ? 'bg-zinc-800 hover:bg-zinc-700' : 'bg-red-600'}`}
          title={micOn ? 'Mute' : 'Unmute'}
        >
          {micOn ? <Mic size={20} /> : <MicOff size={20} />}
        </button>
        <button
          onClick={toggleCam}
          className={`p-3 rounded-full ${camOn ? 'bg-zinc-800 hover:bg-zinc-700' : 'bg-red-600'}`}
          title={camOn ? 'Turn off camera' : 'Turn on camera'}
        >
          {camOn ? <Video size={20} /> : <VideoOff size={20} />}
        </button>
        <button
          onClick={handleShareScreen}
          className="p-3 rounded-full bg-zinc-800 hover:bg-zinc-700"
          title="Share screen"
        >
          <MonitorUp size={20} />
        </button>
        <button
          onClick={handleLeave}
          className="px-5 py-3 rounded-full bg-red-600 hover:bg-red-700 inline-flex items-center gap-2 text-sm font-bold"
        >
          <PhoneOff size={18} />
          Leave
        </button>
        {isHost && (
          <button
            onClick={handleEndForAll}
            className="px-4 py-3 rounded-full bg-amber-600 hover:bg-amber-700 text-sm font-bold"
          >
            End for All
          </button>
        )}
      </footer>
    </div>
  );
};

export default LiveRoomPage;
