import { useQuery } from '@tanstack/react-query';
import agent from '../../../api/agent';

interface ItemCategory {
  id: number;
  name: string;
}

interface CategoriesResponse {
  success: boolean;
  data: ItemCategory[];
  message: string;
}

export const useSampleCategories = () => {
  return useQuery<ItemCategory[], Error>({
    queryKey: ['sampleCategories'],
    queryFn: async () => {
      const response = await agent.get<CategoriesResponse>('/api/client-portal/samples/categories');
      
      if (!response.success || !response.data) {
        throw new Error(response.message || 'Failed to fetch categories');
      }
      
      return response.data;
    },
    staleTime: 1000 * 60 * 30, // Consider data fresh for 30 minutes
    gcTime: 1000 * 60 * 60, // Keep in cache for 1 hour (formerly cacheTime)
    retry: 2,
  });
};