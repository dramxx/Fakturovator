import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useNotification } from '../context/NotificationContext';
import { COMPANIES_QUERY_KEY, Company, CreateCompanyRequest, UpdateCompanyRequest } from '../types';
import apiClient from './apiClient';

const fetchCompanies = async (): Promise<Company[]> => {
  return apiClient.get<Company[]>('/companies');
};

const fetchCompany = async (id: number): Promise<Company> => {
  return apiClient.get<Company>(`/companies/${id}`);
};

const createCompany = async (company: CreateCompanyRequest): Promise<Company> => {
  return apiClient.post<Company>('/companies', company);
};

const updateCompany = async ({ id, ...company }: UpdateCompanyRequest & { id: number }): Promise<Company> => {
  return apiClient.put<Company>(`/companies/${id}`, company);
};

const deleteCompany = async (id: number): Promise<void> => {
  return apiClient.delete(`/companies/${id}`);
};

const withNotification = <TData, TVariables>(
  mutationFn: (variables: TVariables) => Promise<TData>,
  options: { successMessage?: string; invalidateQueries?: string[] }
) => {
  return () => {
    const { showSuccess, showError } = useNotification();
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn,
      onSuccess: () => {
        if (options.successMessage) {
          showSuccess('Success', options.successMessage);
        }
        if (options.invalidateQueries) {
          queryClient.invalidateQueries({ queryKey: options.invalidateQueries });
        }
      },
      onError: (error: unknown) => {
        const message = error instanceof Error ? error.message : 'An error occurred';
        showError('Error', message);
      },
    });
  };
};

export const useCompanies = () => {
  return useQuery({
    queryKey: [COMPANIES_QUERY_KEY],
    queryFn: fetchCompanies,
  });
};

export const useCompany = (id: number) => {
  return useQuery({
    queryKey: [COMPANIES_QUERY_KEY, id],
    queryFn: () => fetchCompany(id),
    enabled: !!id,
  });
};

export const useCreateCompany = withNotification(createCompany, {
  successMessage: 'Company created successfully',
  invalidateQueries: [COMPANIES_QUERY_KEY],
});

export const useUpdateCompany = withNotification(
  (data: UpdateCompanyRequest & { id: number }) => updateCompany(data),
  {
    successMessage: 'Company updated successfully',
    invalidateQueries: [COMPANIES_QUERY_KEY],
  }
);

export const useDeleteCompany = withNotification(deleteCompany, {
  successMessage: 'Company deleted successfully',
  invalidateQueries: [COMPANIES_QUERY_KEY],
});
