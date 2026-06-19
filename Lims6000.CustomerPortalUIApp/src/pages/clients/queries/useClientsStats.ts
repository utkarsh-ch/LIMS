import { useQuery } from '@tanstack/react-query';
import { clientsService, type ClientsStats } from '../../../services/clients';

export const useClientsStats = () => {
  return useQuery<ClientsStats, Error>({
    queryKey: ['clients', 'stats'],
    queryFn: async () => {
      const response = await clientsService.getClientsStats();
      
      if (!response.success || !response.data) {
        throw new Error(response.message || 'Failed to fetch clients statistics');
      }
      
      return response.data;
    },
    staleTime: 1000 * 60 * 5, // Consider data fresh for 5 minutes
    gcTime: 1000 * 60 * 15, // Keep in cache for 15 minutes
    retry: 2,
  });
};