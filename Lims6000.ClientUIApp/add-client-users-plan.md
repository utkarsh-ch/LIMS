# Plan: Add Client Users Management to LIMS Admin

## Overview
Add a "Client Users" tab to the existing Client Management modal in Lims6000.ClientUIApp, allowing LIMS administrators to create and manage users for each client. These users will be able to log in to the Customer Portal (Lims6000.CustomerPortalUIApp).

## Current Architecture Analysis

### Existing Frontend Infrastructure
1. **Client Management Page** (`/admin/clients`):
   - Located at: `Lims6000.ClientUIApp/src/sections/admin/clients/ClientManagement.tsx`
   - Modal with tabs using Ant Design's `<Tabs>` component
   - Current tabs: "Client Information" (line 660) and "Licenses" (line 831)
   - Uses `EditableTable` component for license management
   - Follows complete object graph pattern with `fetchClients` and `upsertClients`

2. **Client Service** (`clientService.ts`):
   - Fetch endpoint: `/admin/FetchClientRss`
   - Upsert endpoint: `/admin/UpsertClientRss`
   - Returns `ServiceResponse<Client[]>` wrapper

3. **Type Definitions** (`types.ts`):
   - `Client` interface with `clientStateLicenseRss` array
   - Pattern: Temporary negative IDs for new records

### Existing Backend Infrastructure
1. **API Endpoints**: 
   - `FetchClientRss` and `UpsertClientRss` following complete object graph pattern
   - Located in: `Lims6000.ClientUIApiBusiness/Admin/`

2. **Authentication Infrastructure**:
   - `ClientUser`, `ClientRole`, and `ClientUserRole` models created
   - `ClientUserService` for user management
   - `ClientAuthController` for JWT authentication
   - Password hashing and validation already implemented

3. **Database**:
   - Tables: `ClientUsers`, `ClientRoles`, `ClientUserRoles`
   - Foreign key: `ClientUser.ClientId` → `Client.ClientId`
   - Many-to-many: ClientUsers ↔ ClientRoles through ClientUserRoles

## Implementation Plan

### Phase 1: Backend API Extensions (4-6 hours)

#### 1.1 Add ClientUser Response Models
**Location**: `Lims6000.ClientUIApiBusiness/Admin/Responses/Clients/`

**File: ClientUserRs.cs**
```csharp
public class ClientUserRs
{
    /// <summary>
    /// Primary key (no display, not editable)
    /// </summary>
    public int ClientUserId { get; set; }
    
    /// <summary>
    /// User email address (unique within client)
    /// @validation Required, email format, max 256 chars, unique within client
    /// @ui Standard email input
    /// </summary>
    public string Email { get; set; }
    
    /// <summary>
    /// User's first name
    /// @validation Required, max 100 chars
    /// </summary>
    public string FirstName { get; set; }
    
    /// <summary>
    /// User's last name  
    /// @validation Required, max 100 chars
    /// </summary>
    public string LastName { get; set; }
    
    /// <summary>
    /// Foreign key to Client (no display, not editable)
    /// </summary>
    public int ClientId { get; set; }
    
    /// <summary>
    /// Whether user account is active
    /// @default true
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Whether email has been confirmed
    /// @default false for new users
    /// </summary>
    public bool EmailConfirmed { get; set; }
    
    /// <summary>
    /// Last successful login timestamp
    /// @ui Read-only display
    /// </summary>
    public DateTime? LastLoginDate { get; set; }
    
    /// <summary>
    /// List of role IDs assigned to user
    /// @ui Multi-select from AdminSelectors.ClientRoles
    /// @validation At least one role required
    /// </summary>
    public List<int> RoleIds { get; set; } = new();
    
    /// <summary>
    /// Temporary password for new users (not persisted)
    /// @ui Display only after creation
    /// </summary>
    [NotMapped]
    public string? TemporaryPassword { get; set; }
}

**File: ClientRoleRs.cs**
```csharp
public class ClientRoleRs
{
    /// <summary>
    /// Primary key (no display, not editable)
    /// </summary>
    public int ClientRoleId { get; set; }
    
    /// <summary>
    /// Role name
    /// @validation Required, max 50 chars
    /// </summary>
    public string Name { get; set; }
    
    /// <summary>
    /// Role description
    /// @validation Max 200 chars
    /// </summary>
    public string Description { get; set; }
    
    /// <summary>
    /// Whether role is active
    /// @default true
    /// </summary>
    public bool Active { get; set; } = true;
}
```

#### 1.2 Extend ClientRs Model
**Location**: `Lims6000.ClientUIApiBusiness/Admin/Responses/Clients/ClientRs.cs`

Add to existing ClientRs:
```csharp
public class ClientRs
{
    // ... existing properties ...
    
    /// <summary>
    /// Collection of users for this client
    /// </summary>
    public List<ClientUserRs> ClientUsers { get; set; } = new();
}
```

#### 1.3 Update Fetch and Upsert Methods
**Location**: `Lims6000.ClientUIApiBusiness/Admin/Responses/Clients/_ClientRs.cs`

**Update FetchClientRss:**
```csharp
public static async Task<List<ClientRs>> FetchClientRss(IQueryable<Client> query)
{
    return await query.Select(c => new ClientRs
    {
        ClientId = c.ClientId,
        Name = c.Name,
        // ... existing properties ...
        ClientStateLicenseRss = c.ClientStateLicenses.Select(/* existing */).ToList(),
        ClientUsers = c.ClientUsers.Select(u => new ClientUserRs
        {
            ClientUserId = u.ClientUserId,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            ClientId = u.ClientId,
            IsActive = u.IsActive,
            EmailConfirmed = u.EmailConfirmed,
            LastLoginDate = u.LastLoginDate,
            RoleIds = u.ClientUserRoles.Select(ur => ur.ClientRoleId).ToList()
        }).ToList()
    }).ToListAsync();
}
```

**Update UpsertFromResponse:**
```csharp
public static async Task UpsertFromResponse(
    ClientRs response,
    List<Client> existingClients,
    NCLimsContext context,
    ClientUserService userService)
{
    // ... existing client upsert logic ...
    
    // Process ClientUsers
    if (response.ClientUsers != null)
    {
        foreach (var userRs in response.ClientUsers)
        {
            ClientUser user;
            string? tempPassword = null;
            
            if (userRs.ClientUserId <= 0)
            {
                // New user - generate password
                tempPassword = GenerateSecurePassword();
                user = new ClientUser
                {
                    Email = userRs.Email,
                    FirstName = userRs.FirstName,
                    LastName = userRs.LastName,
                    ClientId = client.ClientId,
                    IsActive = userRs.IsActive,
                    EmailConfirmed = false,
                    PasswordHash = userService.HashPassword(tempPassword)
                };
                context.ClientUsers.Add(user);
                userRs.TemporaryPassword = tempPassword;
            }
            else
            {
                // Existing user - update
                user = await context.ClientUsers
                    .Include(u => u.ClientUserRoles)
                    .FirstOrDefaultAsync(u => u.ClientUserId == userRs.ClientUserId);
                    
                if (user != null)
                {
                    user.Email = userRs.Email;
                    user.FirstName = userRs.FirstName;
                    user.LastName = userRs.LastName;
                    user.IsActive = userRs.IsActive;
                }
            }
            
            // Update roles
            if (user != null)
            {
                // Clear existing roles
                user.ClientUserRoles.Clear();
                
                // Add new roles
                foreach (var roleId in userRs.RoleIds)
                {
                    user.ClientUserRoles.Add(new ClientUserRole
                    {
                        ClientUserId = user.ClientUserId,
                        ClientRoleId = roleId
                    });
                }
            }
        }
    }
}

private static string GenerateSecurePassword()
{
    // Generate a secure 12-character password
    const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%^&*";
    var random = new Random();
    return new string(Enumerable.Repeat(chars, 12)
        .Select(s => s[random.Next(s.Length)]).ToArray());
}

#### 1.4 Add ClientRole Endpoints
**Location**: `Lims6000.ClientUIApiBusiness/Admin/AdminService.cs`

Add methods:
```csharp
[HttpGet("FetchClientRoleRss")]
public async Task<ServiceResponse<List<ClientRoleRs>>> FetchClientRoleRss()
{
    try
    {
        var roles = await _context.ClientRoles
            .Where(r => r.Active)
            .Select(r => new ClientRoleRs
            {
                ClientRoleId = r.ClientRoleId,
                Name = r.Name,
                Description = r.Description,
                Active = r.Active
            })
            .ToListAsync();
            
        return new ServiceResponse<List<ClientRoleRs>>
        {
            Success = true,
            Data = roles
        };
    }
    catch (Exception ex)
    {
        return new ServiceResponse<List<ClientRoleRs>>
        {
            Success = false,
            Message = ex.Message
        };
    }
}

[HttpPost("ResetClientUserPassword/{clientUserId}")]
public async Task<ServiceResponse<string>> ResetClientUserPassword(int clientUserId)
{
    try
    {
        var user = await _context.ClientUsers.FindAsync(clientUserId);
        if (user == null)
            throw new KeyNotFoundException($"Client user {clientUserId} not found");
            
        var tempPassword = GenerateSecurePassword();
        user.PasswordHash = _clientUserService.HashPassword(tempPassword);
        user.EmailConfirmed = false; // Require confirmation after reset
        
        await _context.SaveChangesAsync();
        
        // Send email with new password (implement email service)
        // await _emailService.SendPasswordResetEmail(user.Email, tempPassword);
        
        return new ServiceResponse<string>
        {
            Success = true,
            Data = tempPassword, // Return to admin to share with user
            Message = "Password reset successfully"
        };
    }
    catch (Exception ex)
    {
        return new ServiceResponse<string>
        {
            Success = false,
            Message = ex.Message
        };
    }
}

#### 1.5 Add to Admin Selectors
**Location**: `Lims6000.ClientUIApiBusiness/Admin/Responses/AdminSelectors.cs`

```csharp
public class AdminSelectors
{
    // ... existing properties ...
    
    /// <summary>
    /// Available client roles for dropdown selection
    /// </summary>
    public List<DropDownItem> ClientRoles { get; set; } = new();
}
```

**Update GetAdminSelectors method:**
```csharp
selectors.ClientRoles = await _context.ClientRoles
    .Where(r => r.Active)
    .Select(r => new DropDownItem
    {
        Id = r.ClientRoleId,
        Label = r.Name,
        Value = r.ClientRoleId.ToString()
    })
    .ToListAsync();
```

### Phase 2: Frontend Implementation (6-8 hours)

#### 2.1 Add TypeScript Types
**Location**: `Lims6000.ClientUIApp/src/sections/admin/clients/types.ts`

```typescript
/**
 * Client user for customer portal access
 */
export interface ClientUser {
  /**
   * Primary key (no display, not editable)
   */
  clientUserId: number;
  
  /**
   * User email address
   * @validation Required, email format, max 256 chars, unique within client
   */
  email: string;
  
  /**
   * User's first name
   * @validation Required, max 100 chars
   */
  firstName: string;
  
  /**
   * User's last name
   * @validation Required, max 100 chars
   */
  lastName: string;
  
  /**
   * Foreign key to Client (no display, not editable)
   */
  clientId: number;
  
  /**
   * Whether user account is active
   * @default true
   */
  isActive: boolean;
  
  /**
   * Whether email has been confirmed
   */
  emailConfirmed: boolean;
  
  /**
   * Last successful login timestamp
   */
  lastLoginDate?: string;
  
  /**
   * List of role IDs assigned to user
   * @validation At least one role required
   */
  roleIds: number[];
  
  /**
   * Temporary password for new users (display only)
   */
  temporaryPassword?: string;
}

/**
 * Client role definition
 */
export interface ClientRole {
  /**
   * Primary key
   */
  clientRoleId: number;
  
  /**
   * Role name
   */
  name: string;
  
  /**
   * Role description
   */
  description: string;
  
  /**
   * Whether role is active
   */
  active: boolean;
}

// Update existing Client interface
export interface Client {
  // ... existing properties ...
  
  /**
   * Collection of users for this client
   */
  clientUsers?: ClientUser[];
}
```

#### 2.2 Update Client Service
**Location**: `Lims6000.ClientUIApp/src/sections/admin/clients/clientService.ts`

```typescript
import { ClientUser, ClientRole } from './types';

/**
 * Fetches all client roles
 * @returns Promise with array of ClientRole data
 */
export const fetchClientRoles = async (): Promise<ClientRole[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<ClientRole[]>>(
      `/admin/FetchClientRoleRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch client roles');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error fetching client roles:', error);
    throw error;
  }
};

/**
 * Resets a client user's password
 * @param clientUserId The user ID to reset
 * @returns Promise with the new temporary password
 */
export const resetClientUserPassword = async (clientUserId: number): Promise<string> => {
  try {
    const response = await apiClient.post<ServiceResponse<string>>(
      `/admin/ResetClientUserPassword/${clientUserId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to reset password');
    }

    return response.data.data || '';
  } catch (error: any) {
    console.error('Error resetting password:', error);
    throw error;
  }
};

// Note: fetchClients and upsertClients already handle the complete object graph
// They will automatically include clientUsers when the backend is updated
```

#### 2.3 Add Client Users Tab to Modal
**Location**: `Lims6000.ClientUIApp/src/sections/admin/clients/ClientManagement.tsx`

Add import at top:
```typescript
import { TeamOutlined } from '@ant-design/icons';
import ClientUsersTab from './ClientUsersTab';
```

Add new tab after Licenses tab (around line 860):
```typescript
<TabPane
  tab={
    <span>
      <TeamOutlined />
      Client Users
    </span>
  }
  key="users"
>
  <ClientUsersTab
    users={editingClient?.clientUsers || []}
    clientId={editingClient?.clientId}
    clientRoles={selectors?.clientRoles || []}
    onUsersChange={handleUsersChange}
  />
</TabPane>
```

Add handler function (around line 425):
```typescript
// Handle updating client users
const handleUsersChange = (users: ClientUser[]) => {
  if (!editingClient) return;
  
  setEditingClient({
    ...editingClient,
    clientUsers: users,
  });
};
```

#### 2.4 Create ClientUsersTab Component
**Location**: `Lims6000.ClientUIApp/src/sections/admin/clients/ClientUsersTab.tsx`

```typescript
import React, { useState } from 'react';
import {
  Button,
  Tag,
  Space,
  Modal,
  message,
  Typography,
  Alert,
  Tooltip,
} from 'antd';
import {
  PlusOutlined,
  KeyOutlined,
  CopyOutlined,
} from '@ant-design/icons';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import { ClientUser, ClientRole } from './types';
import { resetClientUserPassword } from './clientService';
import { validationRules } from '../../../utils/fieldValidation';
import { DropDownItem } from '../../shared/types/common';

const { Text } = Typography;

interface ClientUsersTabProps {
  users: ClientUser[];
  clientId?: number;
  clientRoles: DropDownItem[];
  onUsersChange: (users: ClientUser[]) => void;
}

const ClientUsersTab: React.FC<ClientUsersTabProps> = ({
  users,
  clientId,
  clientRoles,
  onUsersChange,
}) => {
  const [passwordModal, setPasswordModal] = useState<{
    visible: boolean;
    password: string;
    email: string;
  }>({
    visible: false,
    password: '',
    email: '',
  });

  // Handle adding a new user
  const handleAddUser = () => {
    const newUser: ClientUser = {
      clientUserId: -Date.now(),
      email: '',
      firstName: '',
      lastName: '',
      clientId: clientId || 0,
      isActive: true,
      emailConfirmed: false,
      roleIds: [],
    };

    onUsersChange([...users, newUser]);
  };

  // Handle saving a user
  const handleSaveUser = (user: ClientUser) => {
    // Check for duplicate emails within this client
    const duplicateEmail = users.find(
      u => u.email === user.email && u.clientUserId !== user.clientUserId
    );
    
    if (duplicateEmail) {
      message.error('Email address already exists for another user');
      return;
    }

    const userIndex = users.findIndex(u => u.clientUserId === user.clientUserId);
    const updatedUsers = [...users];
    
    if (userIndex > -1) {
      updatedUsers[userIndex] = user;
    } else {
      updatedUsers.push(user);
    }

    onUsersChange(updatedUsers);
  };

  // Handle deleting/deactivating a user
  const handleDeleteUser = (user: ClientUser) => {
    if (user.clientUserId < 0) {
      // Remove new users completely
      onUsersChange(users.filter(u => u.clientUserId !== user.clientUserId));
    } else {
      // Deactivate existing users
      const updatedUsers = users.map(u =>
        u.clientUserId === user.clientUserId ? { ...u, isActive: false } : u
      );
      onUsersChange(updatedUsers);
    }
  };

  // Handle password reset
  const handleResetPassword = async (user: ClientUser) => {
    if (user.clientUserId < 0) {
      message.info('Password will be generated when user is saved');
      return;
    }

    try {
      const newPassword = await resetClientUserPassword(user.clientUserId);
      setPasswordModal({
        visible: true,
        password: newPassword,
        email: user.email,
      });
      message.success('Password reset successfully');
    } catch (error) {
      message.error('Failed to reset password');
    }
  };

  // Copy password to clipboard
  const copyToClipboard = (text: string) => {
    navigator.clipboard.writeText(text);
    message.success('Copied to clipboard');
  };

  // Define table columns
  const columns: EditableColumn[] = [
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
      editable: true,
      inputType: 'text',
      rules: [
        validationRules.required('Email is required'),
        { type: 'email', message: 'Please enter a valid email' },
        validationRules.maxLength(256, 'Email cannot exceed 256 characters'),
      ],
      width: 250,
    },
    {
      title: 'First Name',
      dataIndex: 'firstName',
      key: 'firstName',
      editable: true,
      inputType: 'text',
      rules: [
        validationRules.required('First name is required'),
        validationRules.maxLength(100, 'First name cannot exceed 100 characters'),
      ],
    },
    {
      title: 'Last Name',
      dataIndex: 'lastName',
      key: 'lastName',
      editable: true,
      inputType: 'text',
      rules: [
        validationRules.required('Last name is required'),
        validationRules.maxLength(100, 'Last name cannot exceed 100 characters'),
      ],
    },
    {
      title: 'Roles',
      dataIndex: 'roleIds',
      key: 'roleIds',
      editable: true,
      inputType: 'multiselect',
      options: clientRoles.map(role => ({
        value: role.id,
        label: role.label,
      })),
      rules: [
        {
          validator: (_, value) => {
            if (!value || value.length === 0) {
              return Promise.reject('At least one role is required');
            }
            return Promise.resolve();
          },
        },
      ],
      render: (roleIds: number[]) => (
        <Space size="small" wrap>
          {roleIds?.map(roleId => {
            const role = clientRoles.find(r => r.id === roleId);
            return role ? (
              <Tag key={roleId} color="blue">
                {role.label}
              </Tag>
            ) : null;
          })}
        </Space>
      ),
      width: 200,
    },
    {
      title: 'Active',
      dataIndex: 'isActive',
      key: 'isActive',
      editable: true,
      inputType: 'select',
      options: [
        { value: 'true', label: 'Yes' },
        { value: 'false', label: 'No' },
      ],
      render: (isActive: boolean) => (
        <Tag color={isActive ? 'green' : 'red'}>
          {isActive ? 'Active' : 'Inactive'}
        </Tag>
      ),
      width: 100,
    },
    {
      title: 'Email Confirmed',
      dataIndex: 'emailConfirmed',
      key: 'emailConfirmed',
      render: (confirmed: boolean) => (
        <Tag color={confirmed ? 'green' : 'orange'}>
          {confirmed ? 'Confirmed' : 'Pending'}
        </Tag>
      ),
      width: 120,
    },
    {
      title: 'Last Login',
      dataIndex: 'lastLoginDate',
      key: 'lastLoginDate',
      render: (date?: string) => (
        <Text type={date ? undefined : 'secondary'}>
          {date ? new Date(date).toLocaleDateString() : 'Never'}
        </Text>
      ),
      width: 120,
    },
    {
      title: 'Actions',
      key: 'actions',
      render: (_: any, record: ClientUser) => (
        <Tooltip title="Reset Password">
          <Button
            icon={<KeyOutlined />}
            size="small"
            onClick={() => handleResetPassword(record)}
          />
        </Tooltip>
      ),
      width: 80,
    },
  ];

  // Check for new users with temporary passwords
  const newUsersWithPasswords = users.filter(
    u => u.clientUserId < 0 && u.temporaryPassword
  );

  return (
    <>
      {newUsersWithPasswords.length > 0 && (
        <Alert
          message="New User Passwords"
          description={
            <Space direction="vertical">
              {newUsersWithPasswords.map(user => (
                <div key={user.clientUserId}>
                  <Text strong>{user.email}:</Text> {user.temporaryPassword}
                  <Button
                    icon={<CopyOutlined />}
                    size="small"
                    onClick={() => copyToClipboard(user.temporaryPassword!)}
                    style={{ marginLeft: 8 }}
                  />
                </div>
              ))}
              <Text type="warning">
                Save these passwords - they will not be shown again!
              </Text>
            </Space>
          }
          type="warning"
          showIcon
          style={{ marginBottom: 16 }}
        />
      )}

      <Button
        type="primary"
        icon={<PlusOutlined />}
        onClick={handleAddUser}
        style={{ marginBottom: 16 }}
      >
        Add User
      </Button>

      <EditableTable
        columns={columns}
        dataSource={users}
        rowKey="clientUserId"
        onSave={handleSaveUser}
        onDelete={handleDeleteUser}
        pagination={false}
        editable={true}
      />

      <Modal
        title="Password Reset"
        open={passwordModal.visible}
        onOk={() => setPasswordModal({ visible: false, password: '', email: '' })}
        onCancel={() => setPasswordModal({ visible: false, password: '', email: '' })}
      >
        <Space direction="vertical" style={{ width: '100%' }}>
          <Alert
            message="Temporary Password Generated"
            description={
              <Space direction="vertical">
                <div>
                  <Text strong>User:</Text> {passwordModal.email}
                </div>
                <div>
                  <Text strong>Password:</Text> {passwordModal.password}
                  <Button
                    icon={<CopyOutlined />}
                    size="small"
                    onClick={() => copyToClipboard(passwordModal.password)}
                    style={{ marginLeft: 8 }}
                  />
                </div>
              </Space>
            }
            type="info"
            showIcon
          />
          <Text type="warning">
            Please share this password with the user securely.
            They will be prompted to change it on first login.
          </Text>
        </Space>
      </Modal>
    </>
  );
};

export default ClientUsersTab;
```

#### 2.5 Add Validation

**Client-side validation (implemented in ClientUsersTab):**
- Email format validation using Ant Design rules
- Required fields validation (email, firstName, lastName, roles)
- Duplicate email check within client users
- Maximum length validation for all text fields

**Server-side validation (ClientUserRsValidator.cs):**
```csharp
public class ClientUserRsValidator : AbstractValidator<ClientUserRs>
{
    private readonly NCLimsContext _context;
    private readonly int _clientId;
    
    public ClientUserRsValidator(NCLimsContext context, int clientId)
    {
        _context = context;
        _clientId = clientId;
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(256)
            .MustAsync(BeUniqueEmail).WithMessage("Email already exists for another user");
            
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100);
            
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100);
            
        RuleFor(x => x.RoleIds)
            .NotEmpty().WithMessage("At least one role is required")
            .Must(BeValidRoles).WithMessage("Invalid role selection");
    }
    
    private async Task<bool> BeUniqueEmail(string email, CancellationToken token)
    {
        return !await _context.ClientUsers
            .AnyAsync(u => u.Email == email && 
                          u.ClientId == _clientId && 
                          u.ClientUserId != CurrentUserId, token);
    }
    
    private bool BeValidRoles(List<int> roleIds)
    {
        var validRoleIds = _context.ClientRoles
            .Where(r => r.Active)
            .Select(r => r.ClientRoleId)
            .ToList();
            
        return roleIds.All(id => validRoleIds.Contains(id));
    }
}
```

### Phase 3: Security & Business Logic (2-3 hours)

#### 3.1 Password Management
- Generate secure temporary passwords for new users
- Hash passwords using existing ClientUserService
- Email temporary passwords to users (or display to admin to share)

#### 3.2 Email Notifications
- Welcome email with:
  - Portal URL
  - Username (email)
  - Temporary password
  - Instructions to change password on first login

#### 3.3 Audit Trail
- Track who created/modified users
- Log password resets
- Record last login dates

### Phase 4: Testing & Documentation (2-3 hours)

#### 4.1 Test Scenarios
1. Create new client user with single role
2. Create new client user with multiple roles
3. Edit existing user (change name, roles)
4. Deactivate user
5. Reset user password
6. Validate email uniqueness
7. Test login with created user in Customer Portal

#### 4.2 Documentation Updates
- Update CLAUDE.md files with new functionality
- Add JSDoc comments to new TypeScript interfaces
- Document password policy and user management workflow

## Implementation Order

1. **Backend First**:
   - Extend response models
   - Update fetch/upsert methods
   - Add validation
   - Test with Postman/Swagger

2. **Frontend Second**:
   - Add types
   - Create UI components
   - Wire up to API
   - Add validation

3. **Integration Testing**:
   - Create users through admin
   - Test login in Customer Portal
   - Verify role-based access

## Considerations

### Security
- Passwords must be properly hashed (already handled by ClientUserService)
- Email verification workflow (can be phase 2)
- Account lockout after failed attempts (already implemented)

### User Experience
- Clear indication of temporary password status
- Easy password reset workflow
- Bulk operations (activate/deactivate multiple users)

### Performance
- Lazy load users (if client has many users)
- Pagination for large user lists
- Efficient role assignment queries

### Future Enhancements
1. **Self-Service Registration**: Allow clients to register their own users
2. **Email Verification**: Require email confirmation before activation
3. **Password Policies**: Configurable password complexity requirements
4. **Two-Factor Authentication**: Enhanced security for client users
5. **User Import**: Bulk import users from CSV
6. **Activity Logs**: Detailed audit trail of user actions

## Success Criteria

1. LIMS admin can create client users with roles
2. Client users can log in to Customer Portal
3. Email notifications work for new users
4. Password reset functionality works
5. Role-based access control functions correctly
6. Data integrity maintained (no orphaned users)
7. All validations work as expected

## Risk Mitigation

1. **Data Migration**: Existing clients won't have users initially
   - Solution: Admin can add users as needed
   
2. **Password Security**: Risk of weak passwords
   - Solution: Strong password generation, enforce change on first login
   
3. **Email Delivery**: Emails might not reach users
   - Solution: Display password to admin as backup option

4. **Performance**: Large number of users could slow down client fetch
   - Solution: Consider separate endpoint for user management if needed

## Timeline Estimate

- **Phase 1 - Backend Implementation**: 4-6 hours
  - Response models and validators: 2 hours
  - Fetch/Upsert logic: 2-3 hours
  - Password management & endpoints: 1 hour
  
- **Phase 2 - Frontend Implementation**: 6-8 hours
  - Types and service updates: 1 hour
  - ClientUsersTab component: 3-4 hours
  - Integration with ClientManagement: 1-2 hours
  - Testing and refinement: 1 hour
  
- **Phase 3 - Security & Business Logic**: 2-3 hours
  - Password generation and hashing: 1 hour
  - Email service integration: 1-2 hours
  
- **Phase 4 - Testing & Documentation**: 2-3 hours
  - End-to-end testing: 1-2 hours
  - Documentation updates: 1 hour

**Total: 14-20 hours**

## Implementation Notes

### Key Design Decisions

1. **Complete Object Graph Pattern**: ClientUsers are included in the Client object graph, following the existing LIMS pattern
2. **Temporary Negative IDs**: New users get negative IDs until saved to database
3. **Password Display**: Temporary passwords shown in UI after creation (admin must share securely)
4. **Role Management**: Multi-select dropdown for role assignment, at least one role required
5. **Soft Deletion**: Users with login history are deactivated, not deleted
6. **Email Uniqueness**: Enforced per client, not globally

### Integration Points

1. **Backend**:
   - Extends existing ClientRs response model
   - Uses existing ClientUserService for password hashing
   - Integrates with existing validation patterns
   
2. **Frontend**:
   - New tab in existing Client modal (line 860 in ClientManagement.tsx)
   - Uses existing EditableTable component
   - Follows existing validation patterns

### Security Considerations

1. **Password Generation**: 12-character random passwords with special characters
2. **Password Storage**: Only hashed passwords stored in database
3. **Password Display**: Temporary passwords shown once to admin
4. **Email Confirmation**: Required after password reset
5. **Role-Based Access**: Users must have at least one role

### Future Enhancements

1. **Email Service**: Automated password emails (currently manual)
2. **Bulk Operations**: Import users from CSV
3. **Password Policies**: Configurable complexity requirements
4. **Two-Factor Auth**: Enhanced security option
5. **Self-Service**: User registration and password reset

### Testing Checklist

- [ ] Create new client user with single role
- [ ] Create new client user with multiple roles
- [ ] Edit existing user details
- [ ] Change user roles
- [ ] Deactivate/reactivate user
- [ ] Reset user password
- [ ] Validate email uniqueness within client
- [ ] Validate required fields
- [ ] Test login with created user in Customer Portal
- [ ] Verify role-based access in Customer Portal
- [ ] Test complete save/reload cycle
- [ ] Verify temporary passwords are generated correctly