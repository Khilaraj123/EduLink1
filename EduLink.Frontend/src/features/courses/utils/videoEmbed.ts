export type ParsedVideoSource =
  | { provider: 'youtube'; embedUrl: string; originalUrl: string }
  | { provider: 'facebook'; embedUrl: string; originalUrl: string }
  | { provider: 'video'; embedUrl: string; originalUrl: string }
  | { provider: 'unknown'; embedUrl: string; originalUrl: string };

const extractYouTubeId = (url: string): string | null => {
  const trimmed = url.trim();
  const patterns = [
    /(?:youtube\.com\/watch\?.*?v=)([a-zA-Z0-9_-]{11})/i,
    /(?:youtu\.be\/)([a-zA-Z0-9_-]{11})/i,
    /(?:youtube\.com\/embed\/)([a-zA-Z0-9_-]{11})/i,
    /(?:youtube\.com\/shorts\/)([a-zA-Z0-9_-]{11})/i,
    /(?:youtube\.com\/live\/)([a-zA-Z0-9_-]{11})/i,
  ];
  for (const pattern of patterns) {
    const match = trimmed.match(pattern);
    if (match?.[1]) return match[1];
  }
  return null;
};

const isFacebookVideoUrl = (url: string): boolean => {
  const lower = url.toLowerCase();
  return (
    lower.includes('facebook.com/') ||
    lower.includes('fb.watch/') ||
    lower.includes('fb.com/')
  );
};

const isDirectVideoUrl = (url: string): boolean => {
  const clean = url.split('?')[0].split('#')[0].toLowerCase();
  return (
    clean.endsWith('.mp4') ||
    clean.endsWith('.webm') ||
    clean.endsWith('.ogg') ||
    clean.endsWith('.mov') ||
    clean.endsWith('.m4v') ||
    clean.includes('/uploads/videos/')
  );
};

export const parseVideoSource = (rawUrl?: string | null): ParsedVideoSource | null => {
  if (!rawUrl || !rawUrl.trim()) return null;
  const url = rawUrl.trim();

  const ytId = extractYouTubeId(url);
  if (ytId) {
    return {
      provider: 'youtube',
      embedUrl: `https://www.youtube.com/embed/${ytId}`,
      originalUrl: url,
    };
  }

  if (isFacebookVideoUrl(url)) {
    if (url.toLowerCase().includes('facebook.com/plugins/video.php')) {
      return { provider: 'facebook', embedUrl: url, originalUrl: url };
    }
    return {
      provider: 'facebook',
      embedUrl: `https://www.facebook.com/plugins/video.php?href=${encodeURIComponent(url)}&show_text=false&width=560`,
      originalUrl: url,
    };
  }

  if (isDirectVideoUrl(url)) {
    return { provider: 'video', embedUrl: url, originalUrl: url };
  }

  // Default fallback: try HTML5 video element for other valid URLs
  return { provider: 'video', embedUrl: url, originalUrl: url };
};
