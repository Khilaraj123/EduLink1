import React, { useEffect, useState } from 'react';
import { Download, Share, X } from 'lucide-react';

interface BeforeInstallPromptEvent extends Event {
  prompt: () => Promise<void>;
  userChoice: Promise<{ outcome: 'accepted' | 'dismissed' }>;
}

const DISMISS_KEY = 'edulink-pwa-install-dismissed';

export const InstallPrompt: React.FC = () => {
  const [deferredPrompt, setDeferredPrompt] = useState<BeforeInstallPromptEvent | null>(null);
  const [showIosTip, setShowIosTip] = useState(false);
  const [dismissed, setDismissed] = useState(() => {
    try {
      return localStorage.getItem(DISMISS_KEY) === '1';
    } catch {
      return false;
    }
  });

  useEffect(() => {
    if (dismissed) return;

    const isStandalone =
      window.matchMedia('(display-mode: standalone)').matches ||
      (window.navigator as Navigator & { standalone?: boolean }).standalone === true;
    if (isStandalone) return;

    const ua = window.navigator.userAgent.toLowerCase();
    const isIos = /iphone|ipad|ipod/.test(ua);
    const isSafari = /safari/.test(ua) && !/crios|fxios|edgios/.test(ua);
    if (isIos && isSafari) {
      const timer = window.setTimeout(() => setShowIosTip(true), 0);
      return () => window.clearTimeout(timer);
    }

    const onBeforeInstall = (e: Event) => {
      e.preventDefault();
      setDeferredPrompt(e as BeforeInstallPromptEvent);
    };

    window.addEventListener('beforeinstallprompt', onBeforeInstall);
    return () => window.removeEventListener('beforeinstallprompt', onBeforeInstall);
  }, [dismissed]);

  const handleDismiss = () => {
    setDismissed(true);
    setDeferredPrompt(null);
    setShowIosTip(false);
    try {
      localStorage.setItem(DISMISS_KEY, '1');
    } catch {
      // ignore storage errors
    }
  };

  const handleInstall = async () => {
    if (!deferredPrompt) return;
    await deferredPrompt.prompt();
    const { outcome } = await deferredPrompt.userChoice;
    if (outcome === 'accepted') {
      handleDismiss();
    } else {
      setDeferredPrompt(null);
    }
  };

  if (dismissed || (!deferredPrompt && !showIosTip)) return null;

  return (
    <div className="md:hidden fixed left-3 right-3 bottom-[calc(4.5rem+env(safe-area-inset-bottom))] z-40 rounded-2xl border border-[#e5e7eb] dark:border-[#262d3d] bg-white/95 dark:bg-[#161b26]/95 backdrop-blur-xl shadow-lg p-3 flex items-center gap-3">
      <img
        src="/icons/icon-192.png"
        alt="EduLink"
        className="w-10 h-10 rounded-xl shrink-0"
      />
      <div className="flex-1 min-w-0">
        <p className="text-xs font-bold text-[#111827] dark:text-white leading-tight">
          Install EduLink App
        </p>
        {showIosTip ? (
          <p className="text-[11px] text-[#6b7280] dark:text-[#94a3b8] leading-snug mt-0.5 flex items-center gap-1 flex-wrap">
            Tap <Share size={11} className="inline text-[#1564bf]" /> then <strong>Add to Home Screen</strong>
          </p>
        ) : (
          <p className="text-[11px] text-[#6b7280] dark:text-[#94a3b8] truncate mt-0.5">
            Get the full native mobile experience
          </p>
        )}
      </div>

      {deferredPrompt && (
        <button
          type="button"
          onClick={handleInstall}
          className="inline-flex items-center gap-1 h-8 px-3 rounded-full bg-[#1564bf] text-white text-xs font-semibold shrink-0 active:scale-95 transition-transform"
        >
          <Download size={12} />
          Install
        </button>
      )}
      <button
        type="button"
        onClick={handleDismiss}
        aria-label="Dismiss install banner"
        className="p-1.5 text-[#9ca3af] hover:text-[#111827] dark:hover:text-white shrink-0"
      >
        <X size={15} />
      </button>
    </div>
  );
};

export default InstallPrompt;
