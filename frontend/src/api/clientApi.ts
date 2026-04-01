import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useNotification } from '../context/NotificationContext';
import { CLIENTS_QUERY_KEY, Client, CreateClientRequest, UpdateClientRequest } from '../types';
import apiClient from './apiClient';

const fetchClients = async (): Promise<Client[]> => {
  return apiClient.get<Client[]>('/clients');
};

const fetchClient = async (id: number): Promise<Client> => {
  return apiClient.get<Client>(`/clients/${id}`);
};

const createClient = async (client: CreateClientRequest): Promise<Client> => {
  return apiClient.post<Client>('/clients', client);
};

const updateClient = async ({ id, ...client }: UpdateClientRequest & { id: number }): Promise<Client> => {
  return apiClient.put<Client>(`/clients/${id}`, client);
};

const deleteClient = async (id: number): Promise<void> => {
  return apiClient.delete(`/clients/${id}`);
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

export const useClients = () => {
  return useQuery({
    queryKey: [CLIENTS_QUERY_KEY],
    queryFn: fetchClients,
  });
};

export const useClient = (id: number) => {
  return useQuery({
    queryKey: [CLIENTS_QUERY_KEY, id],
    queryFn: () => fetchClient(id),
    enabled: !!id,
  });
};

export const useCreateClient = withNotification(createClient, {
  successMessage: 'Client created successfully',
  invalidateQueries: [CLIENTS_QUERY_KEY],
});

export const useUpdateClient = withNotification(
  (data: UpdateClientRequest & { id: number }) => updateClient(data),
  {
    successMessage: 'Client updated successfully',
    invalidateQueries: [CLIENTS_QUERY_KEY],
  }
);

export const useDeleteClient = withNotification(deleteClient, {
  successMessage: 'Client deleted successfully',
  invalidateQueries: [CLIENTS_QUERY_KEY],
});
