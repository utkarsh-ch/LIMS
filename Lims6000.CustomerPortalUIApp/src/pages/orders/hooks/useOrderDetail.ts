import { useMemo, useState, useCallback, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import type { NCSample } from '../../../types/samples.types';
import { useOrdersNavStore } from '../../../stores/useOrdersNavStore';
import { ordersService, type OrderDetailResponse } from '../services/ordersService';

export const useOrderDetail = () => {
  const { orderId } = useParams<{ orderId: string }>();
  const navigate = useNavigate();
  
  const [data, setData] = useState<OrderDetailResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  // Fetch order details from API
  useEffect(() => {
    const fetchOrderDetail = async () => {
      if (!orderId) {
        setError('Order ID is required');
        setLoading(false);
        return;
      }

      try {
        setLoading(true);
        setError(null);
        
        const response = await ordersService.getOrderById(Number(orderId));
        
        if (response.success) {
          setData(response.data);
        } else {
          setError(response.message || 'Failed to load order details');
        }
      } catch (err) {
        console.error('Error fetching order details:', err);
        setError('Failed to load order details');
      } finally {
        setLoading(false);
      }
    };

    fetchOrderDetail();
  }, [orderId]);

  const sampleRows = useMemo<NCSample[]>(() => {
    if (!data) return [];
    
    return (data.sampleNumbers || []).map((sampleNumber, idx) => {
      return {
        id: idx + 1,
        sampleNumber,
        coa: 'TBD',
        name: 'TBD',
        strain: 'TBD',
        clientName: data.clientName,
        order: data.orderNumber,
        orderStatus: data.status,
        status: 'TBD',
        tests: [],
        lastUpdated: data.lastUpdated,
        compliance: 'TBD',
        metrcSample: 'TBD',
        metrcStatus: 'TBD',
        secondaryClientName: undefined,
        manifestId: 'TBD',
        category: 'TBD',
        type: 'TBD',
        production: undefined,
        externalBatchId: 'TBD',
        batchSize: 'TBD',
        lotId: undefined,
        lotSize: undefined,
        productionRunId: undefined,
        productionRunSize: undefined,
        weightOnHand: undefined,
        dateCreated: data.dateCreated,
        dateReceived: data.dateReceived,
        dateCompleted: data.dateCompleted,
        thcTotal: undefined,
        cbdTotal: undefined,
        licenseNumber: data.licenseNumber || 'TBD',
        labId: 'TBD',
      } as NCSample;
    });
  }, [data]);

  const exportSamplesCsv = useCallback(() => {
    const headers = [
      'Sample ID',
      'Sample Name',
      'Strain',
      'Category',
      'Type',
      'Tests',
      'METRC Sample #',
      'External Batch ID',
      'Batch Size',
    ];
    const rows = sampleRows.map((r) => [
      r.sampleNumber ?? '',
      r.name ?? '',
      r.strain ?? '',
      r.category ?? '',
      r.type ?? '',
      (r.tests || []).join('|'),
      r.metrcSample ?? '',
      r.externalBatchId ?? '',
      r.batchSize ?? '',
    ]);
    const csv = [headers, ...rows]
      .map((line) => line.map((v) => `"${String(v).replace(/"/g, '""')}"`).join(','))
      .join('\n');
    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'samples_detail.csv';
    a.click();
    URL.revokeObjectURL(url);
  }, [sampleRows]);

  const navigatePrev = useCallback(() => {
    if (!data) return;
    
    const ids: number[] = useOrdersNavStore.getState().ids;
    if (ids && ids.length) {
      const idx = ids.findIndex((x: number) => x === data.id);
      if (idx > 0) {
        navigate(`/orders/${ids[idx - 1]}`);
        return;
      }
    }
    navigate(`/orders/${Math.max(1, data.id - 1)}`);
  }, [data, navigate]);

  const navigateNext = useCallback(() => {
    if (!data) return;
    
    const ids: number[] = useOrdersNavStore.getState().ids;
    if (ids && ids.length) {
      const idx = ids.findIndex((x: number) => x === data.id);
      if (idx > -1 && idx < ids.length - 1) {
        navigate(`/orders/${ids[idx + 1]}`);
        return;
      }
    }
    navigate(`/orders/${data.id + 1}`);
  }, [data, navigate]);

  const [logText, setLogText] = useState('');
  const [logSearch, setLogSearch] = useState('');
  const [isPaymentOpen, setIsPaymentOpen] = useState(false);
  const [isOrderDetailsOpen, setIsOrderDetailsOpen] = useState(true);
  const [isPickupOpen, setIsPickupOpen] = useState(true);

  return {
    data,
    loading,
    error,
    sampleRows,
    exportSamplesCsv,
    navigatePrev,
    navigateNext,
    logText,
    setLogText,
    logSearch,
    setLogSearch,
    isPaymentOpen,
    setIsPaymentOpen,
    isOrderDetailsOpen,
    setIsOrderDetailsOpen,
    isPickupOpen,
    setIsPickupOpen,
  };
};
