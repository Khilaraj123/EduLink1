import apiClient from '../../../lib/axios';

export interface Institution {
  id: string;
  name: string;
  domain: string;
  logoUrl?: string | null;
  plan: string;
}

export interface InstitutionAnalytics {
  institutionId: string;
  totalMembers: number;
  totalCohorts: number;
  totalEnrollments: number;
  completedEnrollments: number;
  averageProgressPercent: number;
  certificatesIssued: number;
}

export const getMyInstitutions = async (): Promise<Institution[]> => {
  const res = await apiClient.get<Institution[]>('/institutions');
  return res.data;
};

export const createInstitution = async (payload: {
  name: string;
  domain: string;
  plan: number;
  logoUrl?: string;
}): Promise<Institution> => {
  const res = await apiClient.post<Institution>('/institutions', payload);
  return res.data;
};

export const getInstitutionAnalytics = async (id: string): Promise<InstitutionAnalytics> => {
  const res = await apiClient.get<InstitutionAnalytics>(`/institutions/${id}/analytics`);
  return res.data;
};

export const bulkAddInstitutionMembers = async (
  id: string,
  emails: string[],
  role: number
) => {
  const res = await apiClient.post<{ added: number; skipped: number; notFound: string[] }>(
    `/institutions/${id}/members/bulk`,
    { emails, role }
  );
  return res.data;
};
