import React, { useState, useCallback, useMemo } from 'react';
import { NCCard, NCCardBody, NCButton, NCInput, NCSelect, NCDatePicker } from './base';
import { useLatestOrders } from '../pages/orders/queries/useLatestOrders';
import { ExternalLink, Search, RotateCcw } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { SelectItem } from '@heroui/react';
import type { NCOrder } from '../types/orders.types';
import type { DateValue } from './base';

interface LatestOrdersTableProps {
  limit?: number;
}

interface OrderFilters {
  order: string;
  metrcManifest: string;
  client: string;
  paid: string;
  due: DateValue | null;
  samples: string;
  completed: string;
  created: DateValue | null;
}

const LatestOrdersTable: React.FC<LatestOrdersTableProps> = ({ limit = 5 }) => {
  const navigate = useNavigate();
  
  // Filter state
  const [filters, setFilters] = useState<OrderFilters>({
    order: '',
    metrcManifest: '',
    client: '',
    paid: '',
    due: null,
    samples: '',
    completed: '',
    created: null
  });

  // Convert filters to API format
  const apiFilters = useMemo(() => {
    const filterModel: Record<string, any> = {};
    
    if (filters.order) {
      filterModel.orderNumber = {
        type: 'contains',
        filter: filters.order
      };
    }
    
    if (filters.client) {
      filterModel.clientName = {
        type: 'contains',
        filter: filters.client
      };
    }
    
    if (filters.paid) {
      filterModel.paid = {
        type: 'equals',
        filter: filters.paid === 'Yes'
      };
    }
    
    return Object.keys(filterModel).length > 0 ? filterModel : undefined;
  }, [filters]);

  const { data: orders, isLoading, error } = useLatestOrders(limit, apiFilters);

  // Filter handlers
  const handleFilterChange = useCallback((field: keyof OrderFilters, value: any) => {
    setFilters(prev => ({
      ...prev,
      [field]: value
    }));
  }, []);

  const handleResetFilters = useCallback(() => {
    setFilters({
      order: '',
      metrcManifest: '',
      client: '',
      paid: '',
      due: null,
      samples: '',
      completed: '',
      created: null
    });
  }, []);

  const formatDate = (dateString?: string | null) => {
    if (!dateString) return 'N/A';
    return new Date(dateString).toLocaleDateString('en-US', {
      month: 'short',
      day: '2-digit',
      year: 'numeric'
    });
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'placed':
        return 'bg-blue-100 text-blue-800 dark:bg-blue-900/30 dark:text-blue-300';
      case 'in progress':
      case 'processing':
        return 'bg-amber-100 text-amber-800 dark:bg-amber-900/30 dark:text-amber-300';
      case 'completed':
      case 'complete':
        return 'bg-emerald-100 text-emerald-800 dark:bg-emerald-900/30 dark:text-emerald-300';
      case 'cancelled':
      case 'canceled':
        return 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300';
      default:
        return 'bg-gray-100 text-gray-800 dark:bg-gray-700/30 dark:text-gray-300';
    }
  };

  const getPaidColor = (paid: boolean) => {
    return paid
      ? 'bg-green-100 text-green-800 dark:bg-green-900/30 dark:text-green-300'
      : 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300';
  };

  const handleRowClick = (orderId: number) => {
    navigate(`/orders/${orderId}`);
  };

  const handleViewAllOrders = () => {
    navigate('/orders');
  };

  if (error) {
    return (
      <NCCard>
        <NCCardBody className="p-4 text-center">
          <p className="text-danger mb-2">Failed to load latest orders</p>
          <p className="text-default-500 text-sm">
            {error instanceof Error ? error.message : 'An error occurred'}
          </p>
        </NCCardBody>
      </NCCard>
    );
  }

  return (
    <NCCard>
      <NCCardBody className="p-0">
        {/* Title Header */}
        <div className="flex items-center justify-between p-4 border-b border-divider">
          <h3 className="text-lg font-semibold text-foreground">Latest Orders</h3>
          <div className="flex items-center gap-2">
            <NCButton
              variant="light" 
              size="sm"
              startContent={<RotateCcw className="w-4 h-4" />}
              onPress={handleResetFilters}
              className="text-default-600 hover:text-default-800"
            >
              Reset Filters
            </NCButton>
            <NCButton
              variant="light" 
              size="sm"
              endContent={<ExternalLink className="w-4 h-4" />}
              onPress={handleViewAllOrders}
            >
              View All
            </NCButton>
          </div>
        </div>

        {/* Filter Grid */}
        <div className="p-6 border-b border-divider bg-default-50/50 dark:bg-default-100/50">
          <div className="space-y-4">
            {/* First Row */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
              {/* Order */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide">Order</label>
                <NCInput
                  type="text"
                  placeholder="Search order..."
                  value={filters.order}
                  onChange={(e) => handleFilterChange('order', e.target.value)}
                  endContent={<Search className="w-4 h-4 text-default-400" />}
                  classNames={{
                    input: "text-sm",
                    inputWrapper: "h-10"
                  }}
                />
              </div>

              {/* METRC Manifest */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide">METRC Manifest</label>
                <NCInput
                  type="text"
                  placeholder="Search manifest..."
                  value={filters.metrcManifest}
                  onChange={(e) => handleFilterChange('metrcManifest', e.target.value)}
                  endContent={<Search className="w-4 h-4 text-default-400" />}
                  classNames={{
                    input: "text-sm",
                    inputWrapper: "h-10"
                  }}
                />
              </div>

              {/* Client */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide">Client</label>
                <NCInput
                  type="text"
                  placeholder="Search client..."
                  value={filters.client}
                  onChange={(e) => handleFilterChange('client', e.target.value)}
                  endContent={<Search className="w-4 h-4 text-default-400" />}
                  classNames={{
                    input: "text-sm",
                    inputWrapper: "h-10"
                  }}
                />
              </div>

              {/* Paid */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide">Paid</label>
                <NCSelect
                  placeholder="Select status..."
                  selectedKeys={filters.paid ? new Set([filters.paid]) : new Set<string>()}
                  onSelectionChange={(keys) => {
                    const selectedKey = Array.from(keys as Set<string>)[0] || '';
                    handleFilterChange('paid', selectedKey);
                  }}
                  classNames={{
                    trigger: "h-10",
                    value: "text-sm"
                  }}
                >
                  <SelectItem key="">All</SelectItem>
                  <SelectItem key="Yes">Yes</SelectItem>
                  <SelectItem key="No">No</SelectItem>
                </NCSelect>
              </div>
            </div>

            {/* Second Row */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
              {/* Due */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide">Due Date</label>
                <NCDatePicker
                  value={filters.due}
                  onChange={(value) => handleFilterChange('due', value)}
                  classNames={{
                    input: "text-sm",
                    inputWrapper: "h-10"
                  }}
                />
              </div>

              {/* # Samples */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide"># Samples</label>
                <NCSelect
                  placeholder="Select count..."
                  selectedKeys={filters.samples ? new Set([filters.samples]) : new Set<string>()}
                  onSelectionChange={(keys) => {
                    const selectedKey = Array.from(keys as Set<string>)[0] || '';
                    handleFilterChange('samples', selectedKey);
                  }}
                  classNames={{
                    trigger: "h-10",
                    value: "text-sm"
                  }}
                >
                  <SelectItem key="">All</SelectItem>
                  <SelectItem key="1">1</SelectItem>
                  <SelectItem key="2">2</SelectItem>
                  <SelectItem key="3">3</SelectItem>
                  <SelectItem key="4">4</SelectItem>
                  <SelectItem key="5+">5+</SelectItem>
                </NCSelect>
              </div>

              {/* # Completed */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide"># Completed</label>
                <NCSelect
                  placeholder="Select count..."
                  selectedKeys={filters.completed ? new Set([filters.completed]) : new Set<string>()}
                  onSelectionChange={(keys) => {
                    const selectedKey = Array.from(keys as Set<string>)[0] || '';
                    handleFilterChange('completed', selectedKey);
                  }}
                  classNames={{
                    trigger: "h-10",
                    value: "text-sm"
                  }}
                >
                  <SelectItem key="">All</SelectItem>
                  <SelectItem key="0">0</SelectItem>
                  <SelectItem key="1">1</SelectItem>
                  <SelectItem key="2">2</SelectItem>
                  <SelectItem key="3">3</SelectItem>
                  <SelectItem key="4">4</SelectItem>
                  <SelectItem key="5">5</SelectItem>
                  <SelectItem key="10">10</SelectItem>
                </NCSelect>
              </div>

              {/* Created */}
              <div className="flex flex-col space-y-2">
                <label className="text-xs font-semibold text-default-700 uppercase tracking-wide">Created Date</label>
                <NCDatePicker
                  value={filters.created}
                  onChange={(value) => handleFilterChange('created', value)}
                  classNames={{
                    input: "text-sm",
                    inputWrapper: "h-10"
                  }}
                />
              </div>
            </div>
          </div>
        </div>

        {/* Table */}
        <div className="overflow-x-auto">
          <table className="w-full min-w-[640px]">
            <thead className="bg-default-50 dark:bg-default-100">
              <tr>
                <th className="text-left py-3 px-4 text-sm font-medium text-default-600 whitespace-nowrap">Order #</th>
                <th className="text-left py-3 px-4 text-sm font-medium text-default-600 whitespace-nowrap">Client</th>
                <th className="text-left py-3 px-4 text-sm font-medium text-default-600 whitespace-nowrap">Sample #</th>
                <th className="text-left py-3 px-4 text-sm font-medium text-default-600 whitespace-nowrap">Status</th>
                <th className="text-left py-3 px-4 text-sm font-medium text-default-600 whitespace-nowrap">Paid</th>
                <th className="text-left py-3 px-4 text-sm font-medium text-default-600 whitespace-nowrap">Updated</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                Array.from({ length: limit }, (_, index) => (
                  <tr key={index} className="border-b border-divider">
                    <td className="py-3 px-4">
                      <div className="h-4 bg-default-200 rounded animate-pulse"></div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="h-4 bg-default-200 rounded animate-pulse"></div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="h-4 bg-default-200 rounded animate-pulse"></div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="h-6 bg-default-200 rounded-md animate-pulse"></div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="h-6 bg-default-200 rounded-md animate-pulse"></div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="h-4 bg-default-200 rounded animate-pulse"></div>
                    </td>
                  </tr>
                ))
              ) : orders && orders.length > 0 ? (
                orders.map((order: NCOrder) => (
                  <tr 
                    key={order.id}
                    className="border-b border-divider hover:bg-default-50 dark:hover:bg-default-100 cursor-pointer transition-colors"
                    onClick={() => handleRowClick(order.id)}
                  >
                    <td className="py-3 px-4 whitespace-nowrap">
                      <span className="text-sm font-mono text-foreground">{order.orderNumber}</span>
                    </td>
                    <td className="py-3 px-4 max-w-[150px]">
                      <span className="text-sm text-foreground truncate block" title={order.clientName}>
                        {order.clientName}
                      </span>
                    </td>
                    <td className="py-3 px-4 whitespace-nowrap">
                      <span className="text-sm font-mono text-foreground">{order.sampleNumber}</span>
                    </td>
                    <td className="py-3 px-4 whitespace-nowrap">
                      <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-medium ${getStatusColor(order.status)}`}>
                        {order.status}
                      </span>
                    </td>
                    <td className="py-3 px-4 whitespace-nowrap">
                      <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-medium ${getPaidColor(order.paid)}`}>
                        {order.paid ? 'Paid' : 'Not Paid'}
                      </span>
                    </td>
                    <td className="py-3 px-4 whitespace-nowrap">
                      <span className="text-sm text-default-500">{formatDate(order.lastUpdated)}</span>
                    </td>
                  </tr>
                ))
              ) : (
                <tr>
                  <td colSpan={6} className="py-8 px-4 text-center">
                    <div className="flex flex-col items-center gap-2">
                      <p className="text-default-500">No orders found</p>
                      <NCButton 
                        size="sm" 
                        color="primary"
                        onPress={handleViewAllOrders}
                      >
                        View All Orders
                      </NCButton>
                    </div>
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </NCCardBody>
    </NCCard>
  );
};

export default LatestOrdersTable;