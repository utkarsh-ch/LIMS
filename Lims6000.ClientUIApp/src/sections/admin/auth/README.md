# Lab-Specific Authentication & Authorization System

## Overview

The LIMS6000 authentication system provides multi-laboratory access control with granular permissions at both global and lab-specific levels. Users can have different roles and permissions in different laboratories.

## Key Concepts

### Permission Hierarchy

1. **Global Roles**: Apply across all laboratories (e.g., SystemAdmin)
2. **Lab-Specific Roles**: Apply only within a specific laboratory
3. **Direct Lab Permissions**: Override or supplement role-based permissions
4. **Effective Permissions**: Combined list of all applicable permissions

### Authentication Flow

```mermaid
sequenceDiagram
    participant User
    participant Client
    participant API
    participant Auth Service
    
    User->>Client: Login (username/password)
    Client->>API: POST /auth/login
    API->>Auth Service: Validate credentials
    Auth Service-->>API: User + Global Roles + Labs
    API-->>Client: JWT + User Info + Available Labs
    Client->>Client: Store token & select default lab
    Client->>API: GET /auth/lab-permissions/{labId}
    API-->>Client: Lab-specific roles & permissions
    Client->>Client: Update permission context
```

## API Endpoints

### Authentication Endpoints

#### POST `/api/auth/login`
Returns:
```typescript
{
  token: string;
  user: UserRs;
  globalRoles: RoleRs[];
  userClaims: UserClaimRs[];
  availableLabs: UserLabRs[];
  expires: string;
}
```

#### GET `/api/auth/lab-permissions/{labId}`
Returns lab-specific authorization:
```typescript
{
  userId: number;
  labId: number;
  globalRoles: RoleRs[];
  labRoles: UserLabRoleRs[];
  labPermissions: UserLabPermissionRs[];
  effectivePermissions: string[];
}
```

#### GET `/api/auth/me`
Returns current user information (similar to login response without token).

## Client-Side Usage

### React Context & Hooks

#### `useAuth()`
Main authentication hook providing:
```typescript
{
  user: UserRs | null;
  userLabs: UserLabRs[];
  currentLab: UserLabRs | null;
  permissionContext: UserPermissionContext | null;
  login: (username: string, password: string) => Promise<boolean>;
  logout: () => void;
  hasRole: (role: string) => boolean;
  hasPermission: (permission: string) => boolean;
  switchLab: (labId: number) => Promise<boolean>;
}
```

#### `usePermissions()`
Focused permission checking:
```typescript
{
  hasPermission: (permission: string) => boolean;
  hasRole: (role: string) => boolean;
  getPermissions: () => string[];
}
```

#### `useLabContext()`
Lab context management:
```typescript
{
  currentLab: UserLabRs | null;
  currentStateId: number | null;
  switchLab: (labId: number) => Promise<boolean>;
  hasLabAccess: (labId: number) => boolean;
}
```

### Example Usage

```typescript
// Check permissions in a component
const AddUserButton = () => {
  const { hasPermission } = usePermissions();
  
  if (!hasPermission('add_user')) {
    return null;
  }
  
  return <Button>Add User</Button>;
};

// Switch labs
const LabSelector = () => {
  const { userLabs, currentLab, switchLab } = useAuth();
  
  const handleLabChange = async (labId: number) => {
    await switchLab(labId); // Automatically fetches new permissions
  };
  
  return (
    <Select value={currentLab?.labId} onChange={handleLabChange}>
      {userLabs.map(lab => (
        <Option key={lab.labId} value={lab.labId}>
          {lab.labName}
        </Option>
      ))}
    </Select>
  );
};
```

## Permission Constants

Standard permissions defined in backend:
```typescript
enum Permission {
  ADD_USER = 'add_user',
  EDIT_USER = 'edit_user',
  DEACTIVATE_USER = 'deactivate_user',
  ADD_ROLE = 'add_role',
  EDIT_ROLE = 'edit_role',
  DELETE_ROLE = 'delete_role',
}
```

## Storage & Persistence

The authentication system uses localStorage for persistence:
- `auth_token`: JWT token
- `user_info`: User information (UserRs)
- `user_labs`: Available laboratories
- `current_lab_id`: Currently selected lab
- `lab_permissions`: Current lab's permission context

## Security Considerations

1. **JWT Token**: Included in all API requests via Authorization header
2. **Lab Context**: API requests include X-Lab-Id and X-State-Id headers
3. **Permission Validation**: Server validates all permissions on each request
4. **Token Expiration**: Default 24-hour expiration with refresh capability

## Component Integration

### LabContextDisplay Component

The `LabContextDisplay` component provides a visual representation of the current authentication context:

```typescript
<LabContextDisplay 
  expanded={true}      // Show detailed permissions
  showUserInfo={true}  // Include user information
  compact={false}      // Full display mode
/>
```

In expanded mode, it shows:
- User information and claims
- Global roles with their claims
- Lab-specific roles and claims
- Direct lab permissions
- Effective permissions list

## Data Flow

1. **Login**: User authenticates → Receives JWT + user data + available labs
2. **Lab Selection**: Default lab selected → Permissions fetched for that lab
3. **API Calls**: All requests include JWT token + lab context headers
4. **Lab Switch**: User changes lab → New permissions fetched automatically
5. **Authorization**: Components check permissions before rendering features

## Best Practices

1. **Always check permissions**, not just roles:
   ```typescript
   // Good
   if (hasPermission('edit_user')) { }
   
   // Less flexible
   if (hasRole('Admin')) { }
   ```

2. **Handle permission loading states**:
   ```typescript
   const { isLoading, hasPermission } = useAuth();
   if (isLoading) return <Spinner />;
   ```

3. **Use lab context for API calls**:
   ```typescript
   // Headers automatically added by apiClient
   const data = await apiClient.get('/api/samples');
   ```

4. **Refresh permissions after lab switch**:
   ```typescript
   // Automatic with switchLab()
   await switchLab(newLabId);
   ```

## Troubleshooting

### No permissions showing
- Check if lab permissions endpoint was called after login
- Verify user has access to the current lab
- Check browser console for API errors

### Lab switch not updating UI
- Ensure components use hooks to access permissions
- Verify switchLab() promise completes successfully
- Check that new permissions were fetched

### Permission denied errors
- Verify effective permissions include required permission
- Check if permission is lab-specific vs global
- Ensure current lab context is correct