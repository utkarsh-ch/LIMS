import { useQuery } from '@tanstack/react-query';
import { ordersService } from '../services/ordersService';
import type { NCOrder } from '../../../types/orders.types';

export const useLatestOrders = (limit: number = 5, filters?: Record<string, any>) => {
  return useQuery({
    queryKey: ['latestOrders', limit, filters],
    queryFn: async () => {
      const response = await ordersService.getLatestOrders(limit, filters);
      if (!response.success) {
        throw new Error(response.message || 'Failed to fetch latest orders');
      }
      return response.data;
    },
    staleTime: 2 * 60 * 1000, // 2 minutes
    gcTime: 5 * 60 * 1000, // 5 minutes (formerly cacheTime)
  });
};

export type { NCOrder };