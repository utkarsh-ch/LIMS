import { useQuery } from '@tanstack/react-query';
import { clientsService, type ClientSummary } from '../../../services/clients';

export const useClientsList = (search?: string) => {
  return useQuery<ClientSummary[], Error>({
    queryKey: ['clients', 'list', search],
    queryFn: async () => {
      const response = await clientsService.getClientsList(search);
      
      if (!response.success || !response.data) {
        throw new Error(response.message || 'Failed to fetch clients list');
      }
      
      return response.data;
    },
    staleTime: 1000 * 60 * 5, // Consider data fresh for 5 minutes
    gcTime: 1000 * 60 * 15, // Keep in cache for 15 minutes
    retry: 2,
  });
};