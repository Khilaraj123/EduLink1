import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Award, Download, ExternalLink, Calendar, AlertCircle, ArrowRight } from 'lucide-react';
import { getMyCertificates, downloadCertificatePdf } from '../api/certificatesApi';
import type { Certificate } from '../types/certificate.types';

export const CertificatesListPage: React.FC = () => {
  const navigate = useNavigate();
  const [certificates, setCertificates] = useState<Certificate[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [downloadingId, setDownloadingId] = useState<string | null>(null);

  useEffect(() => {
    document.title = 'Certificates - EduLink';
    const fetchCertificates = async () => {
      try {
        const data = await getMyCertificates();
        setCertificates(data);
      } catch (err) {
        console.error(err);
        setError('Failed to fetch your certificates.');
      } finally {
        setLoading(false);
      }
    };
    fetchCertificates();
  }, []);

  const handleDownload = async (id: string, openInNewTab = false) => {
    setError(null);
    setDownloadingId(id);
    try {
      const { blob, filename } = await downloadCertificatePdf(id);
      const url = URL.createObjectURL(blob);

      if (openInNewTab) {
        window.open(url, '_blank', 'noopener,noreferrer');
        window.setTimeout(() => URL.revokeObjectURL(url), 60_000);
      } else {
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        link.remove();
        URL.revokeObjectURL(url);
      }
    } catch (err) {
      console.error(err);
      setError('Failed to download certificate. Please try again.');
    } finally {
      setDownloadingId(null);
    }
  };

  return (
    <div className="max-w-7xl mx-auto text-left space-y-6 pb-8">
      {/* Header Toolbar */}
      <header className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 pb-5 border-b border-[#e5e7eb] dark:border-[#262d3d]">
        <div>
          <h1 className="!text-2xl !font-semibold !tracking-[-0.025em] !m-0 text-[#111827] dark:text-[#f8fafc] leading-tight">
            Certificates
          </h1>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1">
            View and download verified credentials for your completed courses.
          </p>
        </div>
        {!loading && certificates.length > 0 && (
          <span className="inline-flex items-center gap-1.5 h-8 px-3 rounded-full bg-[#fffbeb] dark:bg-[#78350f]/35 text-[#b45309] dark:text-[#fde68a] text-xs font-medium tabular-nums shrink-0">
            <Award size={14} />
            {certificates.length} earned
          </span>
        )}
      </header>

      {/* Error Alert */}
      {error && (
        <div
          role="alert"
          className="rounded-xl border border-[#fecaca] dark:border-[#7f1d1d] bg-[#fef2f2] dark:bg-[#450a0a]/40 p-4 flex items-center gap-2.5 text-sm text-[#b91c1c] dark:text-[#fca5a5]"
        >
          <AlertCircle size={16} className="shrink-0" />
          <span>{error}</span>
        </div>
      )}

      {/* Loading Skeleton */}
      {loading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 animate-pulse" aria-busy="true" aria-label="Loading certificates">
          {[0, 1, 2].map((i) => (
            <div
              key={i}
              className="h-48 rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-6 space-y-4"
            >
              <div className="h-9 w-9 rounded-lg bg-[#e5e7eb] dark:bg-[#262d3d]" />
              <div className="h-5 w-3/4 rounded bg-[#e5e7eb] dark:bg-[#262d3d]" />
              <div className="h-4 w-1/2 rounded bg-[#eef0f3] dark:bg-[#1e2534]" />
            </div>
          ))}
        </div>
      ) : certificates.length === 0 ? (
        <div className="rounded-xl border border-dashed border-[#d1d5db] dark:border-[#334155] bg-[#ffffff] dark:bg-[#161b26] py-16 px-6 text-center max-w-lg mx-auto">
          <div className="w-12 h-12 rounded-xl bg-[#fffbeb] dark:bg-[#78350f]/35 text-[#d97706] dark:text-[#fbbf24] flex items-center justify-center mx-auto mb-3">
            <Award size={24} />
          </div>
          <h2 className="!text-base !font-semibold !m-0 text-[#111827] dark:text-[#f8fafc]">
            No certificates earned yet
          </h2>
          <p className="text-sm text-[#6b7280] dark:text-[#94a3b8] mt-1.5 max-w-sm mx-auto">
            Complete 100% of a course&apos;s curriculum to unlock your verified certificate of completion.
          </p>
          <button
            type="button"
            onClick={() => navigate('/courses')}
            className="mt-5 inline-flex items-center gap-2 h-9 px-4 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
          >
            Explore Courses
            <ArrowRight size={14} />
          </button>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {certificates.map((cert) => (
            <article
              key={cert.id}
              className="rounded-xl border border-[#e5e7eb] dark:border-[#262d3d] bg-[#ffffff] dark:bg-[#161b26] p-6 flex flex-col justify-between transition-colors hover:border-[#cfd4dc] dark:hover:border-[#374151]"
            >
              <div>
                <div className="flex items-center justify-between gap-3 mb-4">
                  <span className="inline-flex h-10 w-10 items-center justify-center rounded-lg bg-[#fffbeb] dark:bg-[#78350f]/35 text-[#d97706] dark:text-[#fbbf24]">
                    <Award size={20} />
                  </span>
                  <span className="inline-flex items-center px-2 py-0.5 rounded-md bg-[#ecfdf5] dark:bg-[#064e3b]/40 text-[#047857] dark:text-[#6ee7b7] text-[11px] font-medium">
                    Verified
                  </span>
                </div>

                <h3 className="text-[15px] font-semibold tracking-tight text-[#111827] dark:text-[#f8fafc] leading-snug line-clamp-2">
                  {cert.courseName || 'Certificate of Completion'}
                </h3>

                <p className="mt-2 flex items-center gap-1.5 text-xs text-[#6b7280] dark:text-[#94a3b8] tabular-nums">
                  <Calendar size={13} />
                  <span>
                    Issued {new Date(cert.issuedAt).toLocaleDateString(undefined, {
                      year: 'numeric',
                      month: 'short',
                      day: 'numeric',
                    })}
                  </span>
                </p>
              </div>

              <div className="mt-5 pt-4 border-t border-[#f1f3f5] dark:border-[#222938] flex items-center gap-2">
                <button
                  type="button"
                  disabled={downloadingId === cert.id}
                  onClick={() => handleDownload(cert.id, false)}
                  className="flex-1 inline-flex items-center justify-center gap-2 h-9 px-3 rounded-lg bg-[#1564bf] hover:bg-[#1153a1] disabled:opacity-60 disabled:cursor-not-allowed text-[13px] font-medium text-[#ffffff] transition-colors cursor-pointer"
                >
                  <Download size={14} />
                  <span>{downloadingId === cert.id ? 'Downloading...' : 'Download PDF'}</span>
                </button>
                <button
                  type="button"
                  disabled={downloadingId === cert.id}
                  onClick={() => handleDownload(cert.id, true)}
                  aria-label="Open certificate in new tab"
                  title="Open in new tab"
                  className="inline-flex items-center justify-center h-9 w-9 rounded-lg border border-[#e2e5ea] dark:border-[#334155] hover:bg-[#f9fafb] dark:hover:bg-[#243047] disabled:opacity-60 disabled:cursor-not-allowed text-[#4b5563] dark:text-[#cbd5e1] transition-colors cursor-pointer"
                >
                  <ExternalLink size={14} />
                </button>
              </div>
            </article>
          ))}
        </div>
      )}
    </div>
  );
};

export default CertificatesListPage;
