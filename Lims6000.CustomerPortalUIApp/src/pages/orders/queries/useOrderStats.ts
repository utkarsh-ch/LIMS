import { useQuery } from '@tanstack/react-query';
import { ordersService } from '../services/ordersService';
import type { OrderStatsResponse } from '../services/ordersService';

export const useOrderStats = () => {
  return useQuery({
    queryKey: ['orderStats'],
    queryFn: async () => {
      const response = await ordersService.getOrderStats();
      if (!response.success) {
        throw new Error(response.message || 'Failed to fetch order statistics');
      }
      return response.data;
    },
    staleTime: 5 * 60 * 1000, // 5 minutes
    gcTime: 10 * 60 * 1000, // 10 minutes (formerly cacheTime)
  });
};

export type { OrderStatsResponse };