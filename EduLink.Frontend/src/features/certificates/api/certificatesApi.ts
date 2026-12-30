import apiClient from '../../../lib/axios';
import type { Certificate } from '../types/certificate.types';

export const getMyCertificates = async (): Promise<Certificate[]> => {
  const response = await apiClient.get<Certificate[]>('/Certificates/user/my-certificates');
  return response.data;
};

export const getCertificateById = async (id: string): Promise<Certificate> => {
  const response = await apiClient.get<Certificate>(`/Certificates/${id}`);
  return response.data;
};

export const getCertificateDownloadUrl = (id: string): string => {
  const baseURL = apiClient.defaults.baseURL || 'http://localhost:5000/api';
  return `${baseURL}/Certificates/${id}/download`;
};

export const downloadCertificatePdf = async (
  id: string
): Promise<{ blob: Blob; filename: string }> => {
  const response = await apiClient.get<Blob>(`/Certificates/${id}/download`, {
    responseType: 'blob',
  });

  const contentDisposition = response.headers['content-disposition'] as string | undefined;
  let filename = `certificate-${id}.pdf`;
  if (contentDisposition) {
    const match = contentDisposition.match(/filename\*?=(?:UTF-8'')?["']?([^"';]+)["']?/i);
    if (match?.[1]) {
      filename = decodeURIComponent(match[1].trim());
    }
  }

  return { blob: response.data, filename };
};
