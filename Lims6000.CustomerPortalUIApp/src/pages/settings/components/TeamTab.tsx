import React, { useState, useMemo, useRef, useCallback } from 'react';
import { UserPlus, X } from 'lucide-react';
import { AgGridReact } from 'ag-grid-react';
import { ColDef } from 'ag-grid-community';
import { NCButton, NCCard, NCCardBody, NCSelect, SelectItem, NCCheckbox } from '../../../components/base';
import { InviteUserModal } from './InviteUserModal';

interface TeamUser {
  id: string;
  name: string;
  email: string;
  emailSettings: string[];
  role: string;
}

interface TeamTabProps {}

export const TeamTab: React.FC<TeamTabProps> = () => {
  const gridRef = useRef<AgGridReact<TeamUser>>(null);
  const [users, setUsers] = useState<TeamUser[]>([
    { id: '1', name: "Dan Kertson", email: "droninard@gmail.com", emailSettings: ["Placed", "Completed"], role: "owner" },
    { id: '2', name: "Pearce Imiola", email: "pimiola@gmail.com", emailSettings: ["Placed", "Completed"], role: "admin" },
    { id: '3', name: "David Klein", email: "dklein@prl.com", emailSettings: ["Placed", "Completed"], role: "admin" },
    { id: '4', name: "Brittany Polak", email: "bpolak@gmail.com", emailSettings: [], role: "admin" },
    { id: '5', name: "Ubaidat Chaudhary", email: "uchaudhary@intermail.co", emailSettings: ["Placed"], role: "admin" },
    { id: '6', name: "Adam Schaewe", email: "aschaewe@gmail.com", emailSettings: ["Placed", "Completed"], role: "user" },
    { id: '7', name: "Joseph Ball", email: "jball@prl.com", emailSettings: ["Placed", "Completed"], role: "viewer" }
  ]);

  const [inviteModalOpen, setInviteModalOpen] = useState(false);

  const handleAddUser = () => {
    setInviteModalOpen(true);
  };

  const handleInviteUser = (inviteData: { email: string; role: string }) => {
    console.log('Inviting user:', inviteData);
    // TODO: API call to send invitation
    // For now, we'll add a placeholder user to the list
    const newUser: TeamUser = {
      id: Date.now().toString(),
      name: inviteData.email.split('@')[0], // Use email username as temporary name
      email: inviteData.email,
      emailSettings: [],
      role: inviteData.role
    };
    setUsers([...users, newUser]);
  };

  const handleRemoveUser = (userId: string) => {
    setUsers(users.filter(user => user.id !== userId));
    console.log('Remove user:', userId);
  };

  const handleRoleChange = (userId: string, newRole: string) => {
    setUsers(users.map(user => 
      user.id === userId ? { ...user, role: newRole } : user
    ));
    console.log('Role changed to:', newRole, 'for user ID:', userId);
  };


  const handleEmailSettingChange = (userId: string, setting: string, checked: boolean) => {
    setUsers(users.map(user => {
      if (user.id === userId) {
        const emailSettings = checked 
          ? [...user.emailSettings, setting]
          : user.emailSettings.filter(s => s !== setting);
        return { ...user, emailSettings };
      }
      return user;
    }));
  };

  // Column definitions for AG-Grid
  const columnDefs = useMemo<ColDef<TeamUser>[]>(() => [
    { 
      field: 'name', 
      headerName: 'Name', 
      flex: 0.8,
      minWidth: 150,
      cellClass: 'font-medium text-foreground'
    },
    { 
      field: 'email', 
      headerName: 'Email', 
      flex: 1,
      minWidth: 180,
      cellClass: 'text-default-600'
    },
    { 
      field: 'emailSettings', 
      headerName: 'Email Settings', 
      flex: 1.5,
      minWidth: 280,
      cellRenderer: (params: any) => {
        const user = params.data as TeamUser;
        return (
          <div className="flex flex-col gap-1 py-2">
            <NCCheckbox
              isSelected={user.emailSettings.includes('Placed')}
              onValueChange={(checked) => handleEmailSettingChange(user.id, 'Placed', checked)}
              size="sm"
            >
              <span className="text-xs text-default-600">Order Placed/Edited by Client</span>
            </NCCheckbox>
            <NCCheckbox
              isSelected={user.emailSettings.includes('Completed')}
              onValueChange={(checked) => handleEmailSettingChange(user.id, 'Completed', checked)}
              size="sm"
            >
              <span className="text-xs text-default-600">Order Completed</span>
            </NCCheckbox>
          </div>
        );
      },
      suppressSorting: true,
      suppressFilter: true
    },
    { 
      field: 'role', 
      headerName: 'Role', 
      flex: 0.7,
      minWidth: 120,
      cellRenderer: (params: any) => {
        const user = params.data as TeamUser;
        return (
          <NCSelect
            size="sm"
            selectedKeys={new Set([user.role])}
            onSelectionChange={(keys) => {
              const selectedRole = Array.from(keys as Set<string>)[0];
              if (selectedRole) {
                handleRoleChange(user.id, selectedRole);
              }
            }}
            className="min-w-[100px]"
            aria-label="User role"
          >
            <SelectItem key="owner">Owner</SelectItem>
            <SelectItem key="admin">Admin</SelectItem>
            <SelectItem key="user">User</SelectItem>
            <SelectItem key="viewer">Viewer</SelectItem>
          </NCSelect>
        );
      },
      suppressSorting: true,
      suppressFilter: true
    },
    { 
      headerName: 'Action', 
      flex: 0.6,
      minWidth: 120,
      cellRenderer: (params: any) => {
        const user = params.data as TeamUser;
        return (
          <NCButton
            size="sm"
            color="danger"
            variant="flat"
            onPress={() => handleRemoveUser(user.id)}
            startContent={<X className="w-4 h-4" />}
          >
            Remove
          </NCButton>
        );
      },
      suppressSorting: true,
      suppressFilter: true
    }
  ], [users]);

  const defaultColDef = useMemo(() => ({
    sortable: true,
    filter: true,
    resizable: true,
  }), []);

  const getRowId = useCallback((params: { data: TeamUser }) => params.data.id, []);


  return (
    <div className="bg-content1">
      <NCCard>
        <NCCardBody>
          {/* Header */}
          <div className="flex justify-between items-center mb-4">
            <h2 className="text-base font-semibold text-foreground">Team ({users.length})</h2>
            <NCButton
              color="primary"
              onPress={handleAddUser}
              endContent={<UserPlus className="w-4 h-4" />}
            >
              Add New User
            </NCButton>
          </div>

          {/* Team AG-Grid */}
          <div className="h-[500px] w-full border border-divider rounded-lg overflow-hidden">
            <div className="ag-theme-quartz h-full w-full [&_.ag-row]:pt-4 [&_.ag-cell]:flex [&_.ag-cell]:items-start [&_.ag-cell]:pt-2">
              <AgGridReact<TeamUser>
                ref={gridRef}
                rowData={users}
                columnDefs={columnDefs}
                defaultColDef={defaultColDef}
                getRowId={getRowId}
                animateRows={true}
                rowHeight={80}
                suppressMenuHide={false}
                enableRangeSelection={false}
                domLayout="normal"
                rowSelection="single"
                noRowsOverlayComponent={() => (
                  <div className="flex items-center justify-center h-full">
                    <span className="text-default-500 text-sm">No team members found.</span>
                  </div>
                )}
              />
            </div>
          </div>
        </NCCardBody>
      </NCCard>

      {/* Invite User Modal */}
      <InviteUserModal
        isOpen={inviteModalOpen}
        onClose={() => setInviteModalOpen(false)}
        onInvite={handleInviteUser}
      />
    </div>
  );
};