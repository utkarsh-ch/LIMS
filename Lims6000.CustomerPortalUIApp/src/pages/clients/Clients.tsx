import { useState } from 'react';
import { 
  Search, User, Briefcase, Users, 
  Edit, Plus, Download
} from 'lucide-react';
import { NCButton, NCSecondaryButton, NCInput, NCCheckbox } from '../../components/base';
import { CompanyAddressesModal } from './components/CompanyAddressesModal';
import { DiscountModal } from './components/DiscountModal';
import { NotesModal } from './components/NotesModal';
import ClientsGrid, { type Client } from './components/ClientsGrid';
import { useClientsGrid } from './hooks/useClientsGrid';

// Types are now imported from ClientsGrid component

const Clients: React.FC = () => {
  const [selectedClient, setSelectedClient] = useState<Client | null>(null);
  const [isAddressModalOpen, setIsAddressModalOpen] = useState(false);
  const [isDiscountModalOpen, setIsDiscountModalOpen] = useState(false);
  const [isNotesModalOpen, setIsNotesModalOpen] = useState(false);

  // Use the AG-Grid hook for data and functionality
  const {
    gridRef,
    searchQuery,
    filteredClients,
    containerStyle,
    gridClassName,
    onGridReady,
    handleSearch,
    handleExport,
  } = useClientsGrid();

  const totalClients = filteredClients.length;

  const handleNewClient = () => {
    // TODO: Handle new client creation
  };

  const handleNewTrainingClient = () => {
    // TODO: Handle new training client creation
  };

  const handleNewOrder = (_client: Client) => {
    // TODO: Handle new order creation for client
  };

  const handleEditClient = (_client: Client) => {
    // TODO: Handle client editing
  };

  const handleRemoveClient = (_client: Client) => {
    // TODO: Handle client removal
  };

  const handleInviteTeamMember = (_client: Client) => {
    // TODO: Handle team member invitation
  };

  const handleAddLicense = (_client: Client) => {
    // TODO: Handle license addition
  };

  const handleAddDiscount = (_client: Client) => {
    setIsDiscountModalOpen(true);
  };

  const handleAddNote = (_client: Client) => {
    setIsNotesModalOpen(true);
  };

  const handleEditContactInfo = () => {
    setIsAddressModalOpen(true);
  };

  const handleSaveAddress = (addressData: any) => {
    // TODO: Handle address save
    console.log('Saving address data:', addressData);
  };

  const handleSaveDiscount = (discountData: { flatPercent: number }) => {
    // TODO: Handle discount save
    console.log('Saving discount data:', discountData);
  };

  const handleSaveNote = (noteData: { content: string }) => {
    // TODO: Handle note save
    console.log('Saving note data:', noteData);
  };

  const getStatusChipColor = (status: string) => {
    switch (status) {
      case 'In Progress':
        return 'bg-warning/20 text-warning-600';
      case 'Completed':
        return 'bg-primary/20 text-primary-600';
      case 'Cancelled':
        return 'bg-danger/20 text-danger-600';
      default:
        return 'bg-default/20 text-default-600';
    }
  };

  return (
    <div className="max-w-full mx-auto p-6">
      {/* Header */}
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-2xl font-semibold text-foreground">
          Clients <span className="text-default-400">({totalClients})</span>
        </h1>
      </div>
      
      <div className="flex flex-col lg:flex-row gap-6 h-[calc(100vh-8rem)]">
        {/* Left Panel (Table) - Absolute fixed width */}
        <div className="w-full lg:w-[1050px] lg:min-w-[1050px] lg:max-w-[1050px] bg-content1 rounded-xl shadow-sm border border-divider p-5 flex flex-col">
          {/* Actions */}
          <div className="flex flex-wrap items-center justify-between mb-4 gap-3">
            <div className="flex items-center gap-3">
              <NCButton 
                onPress={handleNewClient}
                className="text-gray-800 font-medium transition-colors"
                style={{ backgroundColor: 'rgb(217 249 157 / var(--tw-bg-opacity, 1))' }}
              >
                New Client
              </NCButton>
              <NCSecondaryButton onPress={handleNewTrainingClient}>
                New Training Client
              </NCSecondaryButton>
            </div>
            {/* Search */}
            <div className="relative">
              <Search className="absolute left-3 top-2.5 w-4 h-4 text-default-400" />
              <NCInput
                type="text"
                placeholder="Search"
                value={searchQuery}
                onChange={(e) => handleSearch(e.target.value)}
                className="pl-10 w-64"
                size="sm"
              />
            </div>
          </div>
          
          {/* AG-Grid Table */}
          <div className="flex-1 min-h-0 overflow-hidden">
            <ClientsGrid
              gridRef={gridRef}
              rowData={filteredClients}
              selectedClient={selectedClient}
              onClientSelect={setSelectedClient}
              onNewOrder={handleNewOrder}
              containerStyle={containerStyle}
              gridClassName={gridClassName}
              onGridReady={onGridReady}
            />
          </div>
          
          {/* Grid Info and Export */}
          <div className="flex items-center justify-between text-sm text-default-500 mt-4">
            <div>
              Showing <span className="font-semibold text-foreground">{filteredClients.length}</span> clients
              {searchQuery && <span> filtered from {totalClients} total</span>}
            </div>
            <NCSecondaryButton
              size="sm"
              onPress={handleExport}
              startContent={<Download className="w-4 h-4" />}
            >
              Export CSV
            </NCSecondaryButton>
          </div>
        </div>
        
        {/* Right Panel (Client Details) - Absolute fixed width */}
        <div className="w-full lg:w-[400px] lg:min-w-[400px] lg:max-w-[400px] bg-content1 rounded-xl border border-divider shadow-sm overflow-y-auto">
          {selectedClient ? (
            <div className="p-4 space-y-4">
              {/* Header */}
              <div className="text-center">
                <h1 className="text-base font-semibold text-foreground">{selectedClient.name}</h1>
                <div className="mt-3 flex justify-center gap-2">
                  <NCButton 
                    size="sm"
                    onPress={() => handleNewOrder(selectedClient)}
                    className="text-gray-800 font-medium transition-colors"
                    style={{ backgroundColor: 'rgb(217 249 157 / var(--tw-bg-opacity, 1))' }}
                  >
                    New Order
                  </NCButton>
                </div>
                <div className="flex justify-center gap-2 mt-2">
                  <NCSecondaryButton 
                    size="sm"
                    onPress={() => handleEditClient(selectedClient)}
                  >
                    Edit Client
                  </NCSecondaryButton>
                  <NCButton 
                    color="danger" 
                    variant="flat" 
                    size="sm"
                    onPress={() => handleRemoveClient(selectedClient)}
                  >
                    Remove Client
                  </NCButton>
                </div>
              </div>

              {/* Contact Information */}
              <div className="border border-divider rounded-lg p-3">
                <div className="flex justify-between items-center mb-2">
                  <h2 className="font-semibold text-foreground text-sm flex items-center gap-1">
                    <Briefcase className="w-4 h-4 text-default-500" />
                    Contact Information
                  </h2>
                  <button 
                    onClick={handleEditContactInfo}
                    className="text-sm text-default-500 hover:text-foreground flex items-center gap-1"
                  >
                    Edit
                    <Edit className="w-4 h-4" />
                  </button>
                </div>
                <div className="text-sm text-foreground space-y-1">
                  <p><strong>Email:</strong> {selectedClient.email || 'N/A'}</p>
                  <p><strong>Phone Number:</strong> {selectedClient.phone || 'N/A'}</p>
                  <p><strong>Contact Address:</strong> {selectedClient.contactAddress || 'N/A'}</p>
                  <p><strong>Pickup Address:</strong> {selectedClient.pickupAddress || 'N/A'}</p>
                </div>
                <div className="mt-2">
                  <label className="flex items-center gap-2 text-xs text-default-500">
                    <NCCheckbox size="sm" />
                    Hide Contact Details
                  </label>
                  <NCSecondaryButton size="sm" className="mt-2 w-full text-xs">
                    Save
                  </NCSecondaryButton>
                </div>
              </div>

              {/* Team Members */}
              <div className="border border-divider rounded-lg p-3">
                <div className="flex justify-between items-center mb-2">
                  <h2 className="font-semibold text-foreground text-sm flex items-center gap-1">
                    <Users className="w-4 h-4 text-default-500" />
                    Team Members
                  </h2>
                  <NCButton 
                    color="success" 
                    variant="flat" 
                    size="sm"
                    startContent={<Plus className="w-3 h-3" />}
                    onPress={() => handleInviteTeamMember(selectedClient)}
                  >
                    Invite
                  </NCButton>
                </div>
                <ul className="text-sm text-foreground space-y-1 max-h-32 overflow-y-auto">
                  {selectedClient.teamMembers?.map((member) => (
                    <li key={member.id} className={member.status === 'pending' ? 'text-default-400' : ''}>
                      <strong>{member.name}</strong> 
                      {member.email && <span className="text-default-500"> {member.email}</span>}
                      {' — '}
                      <span className="text-default-600">{member.role}</span>
                      {member.status === 'pending' && ' (Pending)'}
                    </li>
                  )) || <p className="text-default-500 text-xs">No team members</p>}
                </ul>
                {selectedClient.teamMembers?.some(m => m.status === 'pending') && (
                  <div className="flex justify-end gap-2 mt-2">
                    <button className="text-default-500 text-xs">Cancel</button>
                    <button className="text-foreground text-xs font-medium">Resend</button>
                  </div>
                )}
              </div>

              {/* Licenses */}
              <div className="border border-divider rounded-lg p-3">
                <div className="flex justify-between items-center mb-2">
                  <h2 className="font-semibold text-foreground text-sm">Licenses</h2>
                  <NCButton 
                    color="success" 
                    variant="flat" 
                    size="sm"
                    startContent={<Plus className="w-3 h-3" />}
                    onPress={() => handleAddLicense(selectedClient)}
                  >
                    Add License
                  </NCButton>
                </div>
                <div className="text-sm text-foreground space-y-2">
                  {selectedClient.licenses?.map((license) => (
                    <div key={license.id} className="flex justify-between items-center">
                      <div>
                        <p><strong>{license.name}</strong></p>
                        <p className="text-default-500 text-xs">{license.number} ({license.type})</p>
                      </div>
                      <div className="flex gap-1">
                        <button className="text-xs bg-default-100 px-2 py-1 rounded-md">Edit</button>
                        <button className="text-xs bg-danger-100 text-danger-600 px-2 py-1 rounded-md">Remove</button>
                      </div>
                    </div>
                  )) || <p className="text-default-500 text-xs">No licenses</p>}
                </div>
              </div>

              {/* Recent Orders */}
              <div className="border border-divider rounded-lg p-3">
                <h2 className="font-semibold text-foreground text-sm mb-2">Recent Orders</h2>
                <ul className="text-sm text-foreground space-y-2">
                  {selectedClient.recentOrders?.map((order) => (
                    <li key={order.id} className="flex justify-between">
                      <span>{order.id} ({order.sampleCount} Samples)</span>
                      <span className={`text-xs px-2 py-0.5 rounded-md ${getStatusChipColor(order.status)}`}>
                        {order.status}
                      </span>
                    </li>
                  )) || <p className="text-default-500 text-xs">No recent orders</p>}
                </ul>
                <NCSecondaryButton size="sm" className="mt-2 w-full text-xs">
                  See More
                </NCSecondaryButton>
              </div>

              {/* Discounts */}
              <div className="border border-divider rounded-lg p-3">
                <div className="flex justify-between items-center mb-2">
                  <h2 className="font-semibold text-foreground text-sm">Discounts</h2>
                  <NCButton 
                    color="success" 
                    variant="flat" 
                    size="sm"
                    startContent={<Plus className="w-3 h-3" />}
                    onPress={() => handleAddDiscount(selectedClient)}
                  >
                    Add Discount
                  </NCButton>
                </div>
                <p className="text-xs text-default-500">No discounts applied</p>
              </div>

              {/* Notes */}
              <div className="border border-divider rounded-lg p-3">
                <div className="flex justify-between items-center mb-2">
                  <h2 className="font-semibold text-foreground text-sm">Notes</h2>
                  <NCButton 
                    color="success" 
                    variant="flat" 
                    size="sm"
                    startContent={<Plus className="w-3 h-3" />}
                    onPress={() => handleAddNote(selectedClient)}
                  >
                    Add Note
                  </NCButton>
                </div>
                <div className="text-sm text-foreground space-y-2">
                  {selectedClient.notes?.map((note) => (
                    <div key={note.id}>
                      <p><strong>{note.date}</strong></p>
                      <p>{note.content}</p>
                    </div>
                  )) || <p className="text-default-500 text-xs">No notes</p>}
                </div>
              </div>
            </div>
          ) : (
            <div className="flex flex-col items-center justify-center text-center p-8 h-full">
              <User className="w-12 h-12 text-default-400 mb-3" />
              <h3 className="text-lg font-semibold text-foreground mb-1">Client Details</h3>
              <p className="text-default-500 text-sm">
                Select a client to view their contact information and order history
              </p>
            </div>
          )}
        </div>
      </div>
      
      {/* Company Addresses Modal */}
      <CompanyAddressesModal
        isOpen={isAddressModalOpen}
        onOpenChange={setIsAddressModalOpen}
        clientData={selectedClient ? {
          name: selectedClient.name,
          contactAddress: selectedClient.contactAddress || '',
          pickupAddress: selectedClient.pickupAddress || '',
          phone: selectedClient.phone || '',
          email: selectedClient.email || ''
        } : undefined}
        onSave={handleSaveAddress}
      />
      
      {/* Discount Modal */}
      <DiscountModal
        isOpen={isDiscountModalOpen}
        onOpenChange={setIsDiscountModalOpen}
        onSave={handleSaveDiscount}
      />
      
      {/* Notes Modal */}
      <NotesModal
        isOpen={isNotesModalOpen}
        onOpenChange={setIsNotesModalOpen}
        onSave={handleSaveNote}
      />
    </div>
  );
};

export default Clients;
