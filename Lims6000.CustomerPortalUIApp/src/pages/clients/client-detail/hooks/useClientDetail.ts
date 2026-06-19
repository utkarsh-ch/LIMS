import { useState, useCallback, useMemo, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useClientsList } from '../../queries/useClientsList';
import { useClientDetail as useClientDetailQuery } from '../../queries/useClientDetail';
import { useClientStats } from '../../queries/useClientStats';
import { useClientTeam } from '../../queries/useClientTeam';
import { ordersService, type GridFilterRequest } from '../../../orders/services/ordersService';
import type { ClientTeamMember as ApiClientTeamMember } from '../../../../services/clients';

// Legacy types for backward compatibility with existing components
export type ClientSummary = {
  id: number;
  name: string;
};

export type ClientOrderRow = {
  orderNumber: string;
  samplesCount: number;
  status: 'In Progress' | 'Placed' | 'Canceled';
  paid: 'Not Paid' | 'Paid';
  delivery: 'Pickup' | 'Courier';
  invoiceNumber: string;
  coc: string; // Certificate / Chain of Custody ref
  created: string; // Date string
  verified: string; // Date string
  completed: string; // Date string
  lastUpdated: string; // Date string
};

export type ClientDetailVm = {
  name: string;
  licenseNumber?: string;
  phone?: string;
  email?: string;
  addressLine1?: string;
  city?: string;
  state?: string;
};

export type ClientTeamMember = {
  name: string;
  email: string;
  phone: string;
  role: string;
};

export const useClientDetail = () => {
  const { clientId } = useParams<{ clientId: string }>();
  const navigate = useNavigate();
  const [search, setSearch] = useState('');
  const [activeTab, setActiveTab] = useState<'Orders' | 'Team' | 'Info' | 'Billing'>('Orders');
  const [notes, setNotes] = useState('');
  const [orders, setOrders] = useState<ClientOrderRow[]>([]);
  const [ordersLoading, setOrdersLoading] = useState(false);
  
  // Get the first available client if no clientId is provided
  const { data: clientsData = [], isLoading: clientsLoading, error: clientsError } = useClientsList(search);
  
  // Only fetch client details if we have a valid client ID - using first client if no URL param
  const selectedClientId = useMemo(() => {
    if (clientId) return Number(clientId);
    return clientsData.length > 0 ? clientsData[0].id : null;
  }, [clientId, clientsData]);
  
  const { data: clientDetailData, isLoading: clientDetailLoading, error: clientDetailError } = useClientDetailQuery(selectedClientId || 0);
  const { data: clientStatsData, isLoading: statsLoading, error: statsError } = useClientStats(selectedClientId || 0);
  const { data: teamData = [], isLoading: teamLoading, error: teamError } = useClientTeam(selectedClientId || 0);

  // Transform API data to legacy format for existing components
  const clients = useMemo<ClientSummary[]>(() => {
    if (clientsLoading || !clientsData) return [];
    return clientsData.map(client => ({
      id: client.id,
      name: client.preferredName || client.name
    }));
  }, [clientsData, clientsLoading]);

  const filteredClients = useMemo(() => {
    if (search.trim() === '') return clients;
    const q = search.trim().toLowerCase();
    return clients.filter(c => c.name.toLowerCase().includes(q));
  }, [clients, search]);

  // Transform client detail data
  const selectedClient = useMemo<ClientDetailVm>(() => {
    if (!selectedClientId) {
      return {
        name: 'Select a client',
        licenseNumber: '',
        phone: '',
        email: '',
        addressLine1: '',
        city: '',
        state: '',
      };
    }
    
    if (clientDetailLoading || !clientDetailData) {
      return {
        name: 'Loading...',
        licenseNumber: '',
        phone: '',
        email: '',
        addressLine1: '',
        city: '',
        state: '',
      };
    }

    return {
      name: clientDetailData.preferredName || clientDetailData.name,
      licenseNumber: clientDetailData.licenses?.[0]?.licenseNumber || '',
      phone: clientDetailData.phone || '',
      email: clientDetailData.email || '',
      addressLine1: clientDetailData.address1 || '',
      city: clientDetailData.city || '',
      state: clientDetailData.state || '',
    };
  }, [clientDetailData, clientDetailLoading]);

  // Transform stats data
  const stats = useMemo(() => {
    if (!selectedClientId) {
      return {
        openOrders: 0,
        completedOrders: 0,
        lastActivity: 'No client selected'
      };
    }
    
    if (statsLoading || !clientStatsData) {
      return {
        openOrders: 0,
        completedOrders: 0,
        lastActivity: 'Loading...'
      };
    }

    return {
      openOrders: clientStatsData.openOrders,
      completedOrders: clientStatsData.completedOrders,
      lastActivity: clientStatsData.lastActivity 
        ? new Date(clientStatsData.lastActivity).toLocaleDateString()
        : 'No recent activity'
    };
  }, [clientStatsData, statsLoading]);

  // Transform team data to legacy format
  const team = useMemo<ClientTeamMember[]>(() => {
    if (teamLoading || !teamData) return [];
    return teamData.map((member: ApiClientTeamMember) => ({
      name: member.name,
      email: member.email,
      phone: member.phone || '', // API doesn't provide phone for team members
      role: member.role
    }));
  }, [teamData, teamLoading]);

  // Load orders when client changes - using existing orders API
  const loadOrders = useCallback(async () => {
    console.log('🔄 loadOrders called with selectedClientId:', selectedClientId);
    
    if (!selectedClientId) {
      console.log('❌ No selectedClientId, setting empty orders');
      setOrders([]);
      setOrdersLoading(false);
      return;
    }
    
    console.log('📡 Fetching orders for client ID:', selectedClientId);
    setOrdersLoading(true);
    
    try {
      const request: GridFilterRequest = {
        page: 1,
        pageSize: 100,
        filterModel: {
          clientId: {
            filterType: 'number',
            type: 'equals',
            filter: selectedClientId
          }
        },
        sortModel: [{ colId: 'dateCreated', sort: 'desc' }]
      };
      
      console.log('📤 Sending orders API request:', request);
      const response = await ordersService.getOrdersGrid(request);
      console.log('📥 Received orders API response:', response);
      
      if (response.success && response.data.items) {
        // Transform orders data to legacy format
        const transformedOrders: ClientOrderRow[] = response.data.items.map((order: any) => ({
          orderNumber: order.orderNumber || 'N/A',
          samplesCount: order.sampleNumbers?.length || 0,
          status: order.status === 'Complete' ? 'Placed' : 'In Progress',
          paid: order.paid ? 'Paid' : 'Not Paid',
          delivery: order.delivery || 'Pickup',
          invoiceNumber: order.invoiceNumber || 'N/A',
          coc: order.id?.toString() || 'N/A',
          created: order.dateCreated ? new Date(order.dateCreated).toLocaleDateString() : 'N/A',
          verified: order.dateVerified ? new Date(order.dateVerified).toLocaleDateString() : 'N/A',
          completed: order.dateCompleted ? new Date(order.dateCompleted).toLocaleDateString() : 'N/A',
          lastUpdated: order.lastUpdated ? new Date(order.lastUpdated).toLocaleDateString() : 'N/A'
        }));
        
        console.log('✅ Transformed and set orders:', transformedOrders.length, 'items');
        setOrders(transformedOrders);
      } else {
        console.log('⚠️ Orders API response not successful or no items');
        setOrders([]);
      }
    } catch (error) {
      console.error('❌ Failed to load orders:', error);
      setOrders([]); // Set empty array on error
    } finally {
      setOrdersLoading(false);
    }
  }, [selectedClientId]);

  // Load orders when selectedClientId changes
  useEffect(() => {
    loadOrders();
  }, [loadOrders]);

  const selectClient = useCallback((id: number) => {
    console.log('👆 selectClient called with ID:', id);
    navigate(`/clients/${id}`);
  }, [navigate]);

  // Loading and error states
  const isLoading = clientsLoading || clientDetailLoading || statsLoading || teamLoading;
  const hasError = clientsError || clientDetailError || statsError || teamError;

  return {
    // sidebar
    search,
    setSearch,
    clients: filteredClients,
    selectedClientId,
    selectClient,

    // main
    activeTab,
    setActiveTab,
    orders,
    ordersLoading,

    // rightbar
    notes,
    setNotes,
    stats,

    // selected client details
    selectedClient,

    // team
    team,

    // loading and error states
    isLoading,
    hasError,
    error: hasError ? (clientsError || clientDetailError || statsError || teamError) : null,
  };
};