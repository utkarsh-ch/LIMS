import ClientListSidebar from './components/ClientListSidebar';
import ClientTopbar from './components/ClientTopbar';
import ClientTabs from './components/ClientTabs';
import ClientOrdersTable from './components/ClientOrdersTable';
import ClientRightbar from './components/ClientRightbar';
import ClientInfoSettings from '../components/ClientInfoSettings';
import ClientBillingSettings from '../components/ClientBillingSettings';
import { NCCard, NCCardBody } from '../../../components/base';
import { useClientDetail } from './hooks/useClientDetail';

const ClientDetail: React.FC = () => {
  const {
    // sidebar
    search,
    setSearch,
    clients,
    selectedClientId,
    selectClient,
    // main
    activeTab,
    setActiveTab,
    orders,
    // rightbar
    notes,
    setNotes,
    stats,
    selectedClient,
  } = useClientDetail();

  // Don't render if no client is selected
  if (selectedClientId === null) {
    return (
      <div className="flex min-h-[calc(100vh-56px)] items-center justify-center">
        <div className="text-center text-default-500">
          <p>No clients available</p>
        </div>
      </div>
    );
  }

  const activeClientName = clients.find(c => c.id === selectedClientId)?.name || 'Client';

  return (
    <div className="flex min-h-[calc(100vh-56px)]">{/* match app layout content height */}
      {/* Sidebar */}
      <ClientListSidebar
        clients={clients}
        selectedClientId={selectedClientId}
        onSelect={selectClient}
        search={search}
        setSearch={setSearch}
      />

      {/* Main */}
      <div className="flex-1 flex flex-col bg-default-50">
        <ClientTopbar />
        <div className="p-4 flex-1 overflow-y-auto">
          <NCCard className="p-4">
            <NCCardBody className="p-0">
              <div className="px-1">
                <h2 className="text-xl font-semibold mb-2">{activeClientName} - LIMS Test</h2>
                <div className="text-sm text-default-600 mb-3">
                  <div className="font-mono">License: {selectedClient.licenseNumber}</div>
                  <div>Phone: {selectedClient.phone} · Email: {selectedClient.email}</div>
                  <div>Address: {selectedClient.addressLine1}, {selectedClient.city}, {selectedClient.state}</div>
                </div>
                <ClientTabs active={activeTab} onChange={setActiveTab} />
                {/* Orders tab content */}
                {activeTab === 'Orders' && (
                  <ClientOrdersTable rows={orders} />
                )}
                {activeTab === 'Info' && (
                  <ClientInfoSettings />
                )}
                {activeTab === 'Billing' && (
                  <ClientBillingSettings />
                )}
                {activeTab !== 'Orders' && activeTab !== 'Info' && activeTab !== 'Billing' && (
                  <div className="mt-4 text-sm text-default-500">{activeTab} content coming soon.</div>
                )}
              </div>
            </NCCardBody>
          </NCCard>
        </div>
      </div>

      {/* Rightbar */}
      <ClientRightbar
        notes={notes}
        setNotes={setNotes}
        openOrders={stats.openOrders}
        completedOrders={stats.completedOrders}
        lastActivity={stats.lastActivity}
      />
    </div>
  );
};

export default ClientDetail;
