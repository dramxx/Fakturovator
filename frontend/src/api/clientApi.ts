import axios from 'axios';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useNotification } from '../context/NotificationContext';
import { CLIENTS_QUERY_KEY, Client, CreateClientRequest, UpdateClientRequest } from '../types';

const apiClient = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// API functions
const fetchClients = async (): Promise<Client[]> => {
  const { data } = await apiClient.get<Client[]>('/clients');
  return data;
};

const fetchClient = async (id: number): Promise<Client> => {
  const { data } = await apiClient.get<Client>(`/clients/${id}`);
  return data;
};

const createClient = async (client: CreateClientRequest): Promise<Client> => {
  const { data } = await apiClient.post<Client>('/clients', client);
  return data;
};

const updateClient = async ({ id, ...client }: UpdateClientRequest & { id: number }): Promise<Client> => {
  const { data } = await apiClient.put<Client>(`/clients/${id}`, client);
  return data;
};

const deleteClient = async (id: number): Promise<void> => {
  await apiClient.delete(`/clients/${id}`);
};

// Mutation wrapper with notifications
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

// Hooks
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