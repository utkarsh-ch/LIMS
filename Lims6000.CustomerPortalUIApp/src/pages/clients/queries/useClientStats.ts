import { useQuery } from '@tanstack/react-query';
import { clientsService, type ClientStats } from '../../../services/clients';

export const useClientStats = (clientId: number) => {
  return useQuery<ClientStats, Error>({
    queryKey: ['clients', 'stats', clientId],
    queryFn: async () => {
      const response = await clientsService.getClientStats(clientId);
      
      if (!response.success || !response.data) {
        throw new Error(response.message || 'Failed to fetch client statistics');
      }
      
      return response.data;
    },
    staleTime: 1000 * 60 * 2, // Consider data fresh for 2 minutes (stats change frequently)
    gcTime: 1000 * 60 * 10, // Keep in cache for 10 minutes
    retry: 2,
    enabled: !!clientId, // Only run query if clientId is provided
    refetchInterval: 1000 * 60 * 5, // Refetch every 5 minutes for live stats
  });
};