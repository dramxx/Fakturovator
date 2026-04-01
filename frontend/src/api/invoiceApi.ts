import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useNotification } from '../context/NotificationContext';
import { INVOICES_QUERY_KEY, Invoice, CreateInvoiceRequest, UpdateInvoiceRequest } from '../types';
import apiClient from './apiClient';

const fetchInvoices = async (): Promise<Invoice[]> => {
  return apiClient.get<Invoice[]>('/invoices');
};

const fetchInvoice = async (id: number): Promise<Invoice> => {
  return apiClient.get<Invoice>(`/invoices/${id}`);
};

const createInvoice = async (invoice: CreateInvoiceRequest): Promise<Invoice> => {
  return apiClient.post<Invoice>('/invoices', invoice);
};

const updateInvoice = async ({ id, ...invoice }: UpdateInvoiceRequest & { id: number }): Promise<Invoice> => {
  return apiClient.put<Invoice>(`/invoices/${id}`, invoice);
};

const deleteInvoice = async (id: number): Promise<void> => {
  return apiClient.delete(`/invoices/${id}`);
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

export const useInvoices = () => {
  return useQuery({
    queryKey: [INVOICES_QUERY_KEY],
    queryFn: fetchInvoices,
  });
};

export const useInvoice = (id: number) => {
  return useQuery({
    queryKey: [INVOICES_QUERY_KEY, id],
    queryFn: () => fetchInvoice(id),
    enabled: !!id,
  });
};

export const useCreateInvoice = withNotification(createInvoice, {
  successMessage: 'Invoice created successfully',
  invalidateQueries: [INVOICES_QUERY_KEY],
});

export const useUpdateInvoice = withNotification(
  (data: UpdateInvoiceRequest & { id: number }) => updateInvoice(data),
  {
    successMessage: 'Invoice updated successfully',
    invalidateQueries: [INVOICES_QUERY_KEY],
  }
);

export const useDeleteInvoice = withNotification(deleteInvoice, {
  successMessage: 'Invoice deleted successfully',
  invalidateQueries: [INVOICES_QUERY_KEY],
});
