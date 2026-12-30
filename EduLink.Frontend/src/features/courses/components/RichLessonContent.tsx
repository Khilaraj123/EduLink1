import React from 'react';

interface RichLessonContentProps {
  content: string;
}

const isSafeUrl = (url: string): boolean => {
  const trimmed = url.trim();
  if (trimmed.startsWith('/')) return true;
  try {
    const parsed = new URL(trimmed);
    return parsed.protocol === 'http:' || parsed.protocol === 'https:';
  } catch {
    return false;
  }
};

const isBareImageUrl = (line: string): boolean => {
  const trimmed = line.trim();
  if (!/^https?:\/\/\S+$/i.test(trimmed)) return false;
  const path = trimmed.split('?')[0].toLowerCase();
  return /\.(png|jpe?g|gif|webp)$/.test(path) || path.includes('/uploads/images/');
};

const renderInline = (text: string, keyPrefix: string): React.ReactNode[] => {
  const nodes: React.ReactNode[] = [];
  const tokenRegex = /(!\[[^\]]*\]\([^)]+\)|\[[^\]]+\]\([^)]+\)|\*\*[^*]+\*\*|`[^`]+`)/g;
  let lastIndex = 0;
  let match: RegExpExecArray | null;
  let partIdx = 0;

  while ((match = tokenRegex.exec(text)) !== null) {
    if (match.index > lastIndex) {
      nodes.push(text.slice(lastIndex, match.index));
    }

    const token = match[0];
    const key = `${keyPrefix}-${partIdx++}`;

    if (token.startsWith('![')) {
      const imgMatch = token.match(/^!\[([^\]]*)\]\(([^)]+)\)$/);
      if (imgMatch && isSafeUrl(imgMatch[2])) {
        nodes.push(
          <img
            key={key}
            src={imgMatch[2].trim()}
            alt={imgMatch[1] || 'Lesson illustration'}
            className="my-3 max-w-full rounded-xl border border-gray-200 dark:border-zinc-800 shadow-xs"
            loading="lazy"
          />
        );
      } else {
        nodes.push(token);
      }
    } else if (token.startsWith('[')) {
      const linkMatch = token.match(/^\[([^\]]+)\]\(([^)]+)\)$/);
      if (linkMatch && isSafeUrl(linkMatch[2])) {
        nodes.push(
          <a
            key={key}
            href={linkMatch[2].trim()}
            target="_blank"
            rel="noopener noreferrer"
            className="text-violet-600 dark:text-violet-400 underline hover:opacity-80"
          >
            {linkMatch[1]}
          </a>
        );
      } else {
        nodes.push(token);
      }
    } else if (token.startsWith('**') && token.endsWith('**')) {
      nodes.push(
        <strong key={key} className="font-bold text-gray-900 dark:text-white">
          {token.slice(2, -2)}
        </strong>
      );
    } else if (token.startsWith('`') && token.endsWith('`')) {
      nodes.push(
        <code
          key={key}
          className="px-1.5 py-0.5 rounded bg-gray-100 dark:bg-zinc-800 text-violet-700 dark:text-violet-300 font-mono text-[13px]"
        >
          {token.slice(1, -1)}
        </code>
      );
    } else {
      nodes.push(token);
    }

    lastIndex = match.index + token.length;
  }

  if (lastIndex < text.length) {
    nodes.push(text.slice(lastIndex));
  }

  return nodes;
};

/**
 * XSS-safe React renderer for Text + Image lesson content (supports markdown
 * headings, bold, inline code, bullet lists, links, markdown images, and bare image URLs).
 */
export const RichLessonContent: React.FC<RichLessonContentProps> = ({ content }) => {
  if (!content.trim()) {
    return (
      <p className="text-sm text-gray-500 dark:text-zinc-400 italic">
        This lesson does not contain any content yet.
      </p>
    );
  }

  const lines = content.split(/\r?\n/);
  const blocks: React.ReactNode[] = [];
  let listItems: string[] = [];

  const flushList = (keyIdx: number) => {
    if (listItems.length === 0) return;
    blocks.push(
      <ul
        key={`list-${keyIdx}`}
        className="list-disc pl-5 space-y-1 text-sm text-gray-700 dark:text-zinc-300"
      >
        {listItems.map((item, idx) => (
          <li key={idx}>{renderInline(item, `li-${keyIdx}-${idx}`)}</li>
        ))}
      </ul>
    );
    listItems = [];
  };

  lines.forEach((rawLine, idx) => {
    const line = rawLine.trim();

    if (!line) {
      flushList(idx);
      return;
    }

    if (line.startsWith('- ') || line.startsWith('* ')) {
      listItems.push(line.slice(2));
      return;
    }

    flushList(idx);

    const standaloneImg = line.match(/^!\[([^\]]*)\]\(([^)]+)\)$/);
    if (standaloneImg && isSafeUrl(standaloneImg[2])) {
      blocks.push(
        <figure key={`img-${idx}`} className="my-4 space-y-1.5">
          <img
            src={standaloneImg[2].trim()}
            alt={standaloneImg[1] || 'Lesson image'}
            className="max-w-full rounded-xl border border-gray-200 dark:border-zinc-800 shadow-xs"
            loading="lazy"
          />
          {standaloneImg[1] && (
            <figcaption className="text-xs text-gray-500 dark:text-zinc-400">
              {standaloneImg[1]}
            </figcaption>
          )}
        </figure>
      );
      return;
    }

    if (isBareImageUrl(line)) {
      blocks.push(
        <figure key={`bare-img-${idx}`} className="my-4">
          <img
            src={line}
            alt="Lesson image"
            className="max-w-full rounded-xl border border-gray-200 dark:border-zinc-800 shadow-xs"
            loading="lazy"
          />
        </figure>
      );
      return;
    }

    if (line.startsWith('### ')) {
      blocks.push(
        <h5 key={`h3-${idx}`} className="text-base font-bold text-gray-900 dark:text-white pt-2">
          {renderInline(line.slice(4), `h3-${idx}`)}
        </h5>
      );
      return;
    }

    if (line.startsWith('## ')) {
      blocks.push(
        <h4 key={`h2-${idx}`} className="text-lg font-bold text-gray-900 dark:text-white pt-2">
          {renderInline(line.slice(3), `h2-${idx}`)}
        </h4>
      );
      return;
    }

    if (line.startsWith('# ')) {
      blocks.push(
        <h3 key={`h1-${idx}`} className="text-xl font-black text-gray-900 dark:text-white pt-2">
          {renderInline(line.slice(2), `h1-${idx}`)}
        </h3>
      );
      return;
    }

    blocks.push(
      <p key={`p-${idx}`} className="text-sm text-gray-700 dark:text-zinc-300 leading-relaxed">
        {renderInline(rawLine, `p-${idx}`)}
      </p>
    );
  });

  flushList(lines.length);

  return <div className="space-y-3">{blocks}</div>;
};

export default RichLessonContent;
