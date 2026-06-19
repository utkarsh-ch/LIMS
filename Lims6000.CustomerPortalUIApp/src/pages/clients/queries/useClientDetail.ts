import { useQuery } from '@tanstack/react-query';
import { clientsService, type ClientDetail } from '../../../services/clients';

export const useClientDetail = (clientId: number) => {
  return useQuery<ClientDetail, Error>({
    queryKey: ['clients', 'detail', clientId],
    queryFn: async () => {
      const response = await clientsService.getClientById(clientId);
      
      if (!response.success || !response.data) {
        throw new Error(response.message || 'Failed to fetch client details');
      }
      
      return response.data;
    },
    staleTime: 1000 * 60 * 10, // Consider data fresh for 10 minutes
    gcTime: 1000 * 60 * 30, // Keep in cache for 30 minutes
    retry: 2,
    enabled: !!clientId, // Only run query if clientId is provided
  });
};