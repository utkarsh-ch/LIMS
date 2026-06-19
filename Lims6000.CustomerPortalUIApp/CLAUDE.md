# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Development Commands

```bash
# Start development server (port 5163)
npm run dev

# Build for production
npm run build

# Run linter
npm run lint

# Preview production build
npm run preview
```

Note: No test commands are currently configured in this project.

## Architecture Overview

This is a React + TypeScript application for a LIMS (Laboratory Information Management System) focused on cannabis sample testing and potency target review. Built with Vite and using modern React patterns.

### Core Technologies
- **React 19** with TypeScript
- **Vite** for build tooling and development server
- **TanStack Query** for server state management
- **Zustand** for client state management
- **React Router** for routing
- **AG-Grid Enterprise** for data grids
- **HeroUI** for UI components
- **Tailwind CSS** for styling

### Project Structure

The application is organized into feature-based modules under `src/pages/`:
- **potency-target-queue**: Cannabis sample review and potency analysis workflows
- **clients**: Client management with licenses and API keys
- **users**: User administration and role management
- **manifests**: Sample manifest management
- **metrc-manifests**: Metrc-specific manifest handling

Each feature module follows a consistent structure:
- `components/`: Feature-specific React components
- `mutations/`: TanStack Query mutations for data updates
- `queries/`: TanStack Query hooks for data fetching
- `hooks/`: Custom React hooks for business logic
- `*.util.ts`: Utility functions and type definitions

### State Management

- **Server State**: TanStack Query for API calls and caching
- **Client State**: Zustand stores in `src/stores/` for global application state
  - `useClientStore`: Client and license type management
  - `useUserStore`: User state management
  - `useManifestStore`: Manifest state management
  - `useCannabisSampleFilterStore`: Filtering for cannabis samples

### API Configuration

- API client is configured in `src/api/agent.ts` with axios
- Currently uses Basic Authentication (being migrated to JWT)
- Vite proxy configuration in `vite.config.ts` redirects `/api` calls to backend server
- Development backend: `http://localhost:50511/`
- QA backend (commented): `https://lims5000-qa.azurewebsites.net`

## JWT Authentication Integration

### Overview
This application is being migrated from Basic Authentication to JWT-based authentication to support individual client user accounts with role-based access control.

### Backend API Endpoints

The backend provides the following authentication endpoints at `/api/client-auth/`:

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `/login` | POST | Login with email/password | No |
| `/refresh` | POST | Refresh access token | No |
| `/me` | GET | Get current user info | Yes |
| `/register` | POST | Register new user | No |
| `/confirm-email` | POST | Confirm email address | No |
| `/forgot-password` | POST | Request password reset | No |
| `/reset-password` | POST | Reset password with token | No |
| `/change-password` | POST | Change password | Yes |
| `/validate-token` | POST | Validate JWT token | Yes |

### Authentication Service Implementation

Create `src/services/auth/clientAuthService.ts`:

```typescript
import axios from 'axios';
import { apiClient } from '@/api/agent';

interface ClientUser {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  clientId: number;
  clientName: string;
  roles: string[];
  isActive: boolean;
  emailConfirmed: boolean;
  lastLoginDate?: Date;
}

interface AuthTokens {
  token: string;
  refreshToken: string;
  expiresAt: string;
}

class ClientAuthService {
  private readonly TOKEN_KEY = 'client_auth_token';
  private readonly REFRESH_KEY = 'client_refresh_token';
  private readonly USER_KEY = 'client_user';
  private refreshPromise: Promise<AuthTokens> | null = null;

  async login(email: string, password: string): Promise<boolean> {
    try {
      const response = await axios.post('/api/client-auth/login', {
        email,
        password
      });

      if (response.data) {
        this.storeAuthData(response.data);
        this.setupAxiosInterceptors();
        return true;
      }
      return false;
    } catch (error) {
      console.error('Login failed:', error);
      return false;
    }
  }

  private storeAuthData(data: any) {
    localStorage.setItem(this.TOKEN_KEY, data.token);
    localStorage.setItem(this.REFRESH_KEY, data.refreshToken);
    localStorage.setItem(this.USER_KEY, JSON.stringify(data.user));
    
    // Set default auth header
    apiClient.defaults.headers.common['Authorization'] = `Bearer ${data.token}`;
  }

  private setupAxiosInterceptors() {
    // Request interceptor
    apiClient.interceptors.request.use(
      (config) => {
        const token = this.getToken();
        if (token) {
          config.headers['Authorization'] = `Bearer ${token}`;
        }
        
        // Add client context header
        const user = this.getUser();
        if (user) {
          config.headers['X-Client-Id'] = user.clientId.toString();
        }
        
        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor for token refresh
    apiClient.interceptors.response.use(
      (response) => response,
      async (error) => {
        const originalRequest = error.config;
        
        if (error.response?.status === 401 && !originalRequest._retry) {
          originalRequest._retry = true;
          
          try {
            await this.refreshToken();
            const token = this.getToken();
            originalRequest.headers['Authorization'] = `Bearer ${token}`;
            return apiClient(originalRequest);
          } catch (refreshError) {
            this.logout();
            window.location.href = '/login';
            return Promise.reject(refreshError);
          }
        }
        
        return Promise.reject(error);
      }
    );
  }

  async refreshToken(): Promise<AuthTokens> {
    if (this.refreshPromise) {
      return this.refreshPromise;
    }

    this.refreshPromise = this.performRefresh();
    
    try {
      const result = await this.refreshPromise;
      return result;
    } finally {
      this.refreshPromise = null;
    }
  }

  private async performRefresh(): Promise<AuthTokens> {
    const refreshToken = localStorage.getItem(this.REFRESH_KEY);
    
    if (!refreshToken) {
      throw new Error('No refresh token available');
    }

    const response = await axios.post('/api/client-auth/refresh', {
      refreshToken
    });

    if (response.data) {
      localStorage.setItem(this.TOKEN_KEY, response.data.token);
      localStorage.setItem(this.REFRESH_KEY, response.data.refreshToken);
      apiClient.defaults.headers.common['Authorization'] = 
        `Bearer ${response.data.token}`;
      
      return response.data;
    }
    
    throw new Error('Token refresh failed');
  }

  logout() {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.REFRESH_KEY);
    localStorage.removeItem(this.USER_KEY);
    delete apiClient.defaults.headers.common['Authorization'];
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getUser(): ClientUser | null {
    const userJson = localStorage.getItem(this.USER_KEY);
    return userJson ? JSON.parse(userJson) : null;
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  hasRole(role: string): boolean {
    const user = this.getUser();
    return user?.roles?.includes(role) || false;
  }

  initialize() {
    const token = this.getToken();
    if (token) {
      this.setupAxiosInterceptors();
    }
  }
}

export const clientAuthService = new ClientAuthService();
```

### Authentication Context

Create `src/contexts/ClientAuthContext.tsx`:

```typescript
import React, { createContext, useContext, useState, useEffect } from 'react';
import { clientAuthService, ClientUser } from '@/services/auth/clientAuthService';

interface ClientAuthContextType {
  user: ClientUser | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (email: string, password: string) => Promise<boolean>;
  logout: () => void;
  hasRole: (role: string) => boolean;
}

const ClientAuthContext = createContext<ClientAuthContextType>({
  user: null,
  isAuthenticated: false,
  isLoading: true,
  login: async () => false,
  logout: () => {},
  hasRole: () => false
});

export const ClientAuthProvider: React.FC<{ children: React.ReactNode }> = ({ 
  children 
}) => {
  const [user, setUser] = useState<ClientUser | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    clientAuthService.initialize();
    const currentUser = clientAuthService.getUser();
    setUser(currentUser);
    setIsLoading(false);
  }, []);

  const login = async (email: string, password: string): Promise<boolean> => {
    const success = await clientAuthService.login(email, password);
    if (success) {
      setUser(clientAuthService.getUser());
    }
    return success;
  };

  const logout = () => {
    clientAuthService.logout();
    setUser(null);
  };

  const hasRole = (role: string): boolean => {
    return clientAuthService.hasRole(role);
  };

  return (
    <ClientAuthContext.Provider value={{
      user,
      isAuthenticated: !!user,
      isLoading,
      login,
      logout,
      hasRole
    }}>
      {children}
    </ClientAuthContext.Provider>
  );
};

export const useClientAuth = () => useContext(ClientAuthContext);
```

### Login Component Example

```typescript
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useForm, Controller } from 'react-hook-form';
import { NCInput, NCPrimaryButton, NCCard, NCCardBody } from '@/components/base';
import { useClientAuth } from '@/contexts/ClientAuthContext';
import { addToast } from '@heroui/react';

interface LoginForm {
  email: string;
  password: string;
}

export function Login() {
  const navigate = useNavigate();
  const { login } = useClientAuth();
  const [isLoading, setIsLoading] = useState(false);
  
  const { control, handleSubmit } = useForm<LoginForm>({
    defaultValues: {
      email: '',
      password: ''
    }
  });

  const onSubmit = async (data: LoginForm) => {
    setIsLoading(true);
    try {
      const success = await login(data.email, data.password);
      if (success) {
        addToast({
          title: 'Success',
          description: 'Login successful',
          color: 'success'
        });
        navigate('/dashboard');
      } else {
        addToast({
          title: 'Error',
          description: 'Invalid email or password',
          color: 'danger'
        });
      }
    } catch (error) {
      addToast({
        title: 'Error',
        description: 'An error occurred during login',
        color: 'danger'
      });
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <NCCard className="max-w-md mx-auto mt-20">
      <NCCardBody>
        <h1 className="text-2xl font-bold mb-6">Client Portal Login</h1>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <Controller
            name="email"
            control={control}
            rules={{
              required: 'Email is required',
              pattern: {
                value: /\S+@\S+\.\S+/,
                message: 'Invalid email format'
              }
            }}
            render={({ field, fieldState: { error } }) => (
              <NCInput
                {...field}
                label="Email"
                type="email"
                placeholder="your@email.com"
                isInvalid={!!error}
                errorMessage={error?.message}
              />
            )}
          />
          
          <Controller
            name="password"
            control={control}
            rules={{ required: 'Password is required' }}
            render={({ field, fieldState: { error } }) => (
              <NCInput
                {...field}
                label="Password"
                type="password"
                placeholder="Enter password"
                isInvalid={!!error}
                errorMessage={error?.message}
              />
            )}
          />
          
          <NCPrimaryButton
            type="submit"
            loading={isLoading}
            fullWidth
          >
            Login
          </NCPrimaryButton>
        </form>
      </NCCardBody>
    </NCCard>
  );
}
```

### Protected Route Component

```typescript
import { Navigate } from 'react-router-dom';
import { useClientAuth } from '@/contexts/ClientAuthContext';

interface ProtectedRouteProps {
  children: React.ReactNode;
  requiredRole?: string;
}

export function ProtectedRoute({ children, requiredRole }: ProtectedRouteProps) {
  const { isAuthenticated, hasRole, isLoading } = useClientAuth();
  
  if (isLoading) {
    return <div>Loading...</div>;
  }
  
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }
  
  if (requiredRole && !hasRole(requiredRole)) {
    return <Navigate to="/unauthorized" replace />;
  }
  
  return <>{children}</>;
}
```

### App.tsx Integration

```typescript
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { ClientAuthProvider } from '@/contexts/ClientAuthContext';
import { Login } from '@/pages/Login';
import { Dashboard } from '@/pages/Dashboard';
import { ProtectedRoute } from '@/components/ProtectedRoute';

function App() {
  return (
    <BrowserRouter>
      <ClientAuthProvider>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route 
            path="/dashboard" 
            element={
              <ProtectedRoute>
                <Dashboard />
              </ProtectedRoute>
            } 
          />
          <Route 
            path="/admin/*" 
            element={
              <ProtectedRoute requiredRole="ClientAdmin">
                <AdminSection />
              </ProtectedRoute>
            } 
          />
        </Routes>
      </ClientAuthProvider>
    </BrowserRouter>
  );
}
```

### Migration Strategy

1. **Phase 1**: Implement authentication service and context
2. **Phase 2**: Add login/logout UI components
3. **Phase 3**: Wrap existing routes with protected route component
4. **Phase 4**: Update API calls to use JWT headers instead of Basic Auth
5. **Phase 5**: Remove Basic Auth credentials from agent.ts

### Security Considerations

1. **Token Storage**: Currently using localStorage, consider httpOnly cookies for production
2. **Token Refresh**: Automatic refresh on 401 responses
3. **Session Timeout**: Access tokens expire in 1 hour
4. **XSS Protection**: Sanitize all user inputs
5. **HTTPS Only**: Ensure all API calls use HTTPS in production

### Key Patterns

1. **Data Fetching**: All API calls use TanStack Query hooks for consistent caching and state management
2. **Grid Components**: AG-Grid Enterprise for complex data tables with custom cell renderers
3. **Form Handling**: React Hook Form for form validation and submission
4. **Component Organization**: Feature-first organization with co-located queries, mutations, and components
5. **Type Safety**: TypeScript types defined in `types/` directory for domain models

### Important Notes

- The application currently has hardcoded API credentials in `src/api/agent.ts` that should be moved to environment variables
- The Vite development server proxies API requests to avoid CORS issues
- AG-Grid Enterprise license may be required for production use
- No automated tests are currently configured

### TypeScript Interface Rules (MANDATORY)

**IMPORTANT**: Follow these strict rules for TypeScript interfaces:

1. **Component Props Interfaces**: Can remain in the `.tsx` component file (e.g., `interface ComponentNameProps`)
2. **All Other Interfaces**: Must be moved to the `/src/types/` directory
   - Domain models (e.g., `User`, `Client`, `Sample`)
   - Data transfer objects (DTOs)
   - API response/request types
   - Business logic interfaces
   - Shared utility types

3. **Naming Convention**: 
   - Component props: `ComponentNameProps` (stays in .tsx file)
   - Domain types: Descriptive names in appropriate types file (e.g., `Notification`, `User`)

4. **File Organization**: 
   - Group related interfaces in the same types file (e.g., `navigation.types.ts`, `users.types.ts`)
   - Import types using `import type { ... }` syntax

### Custom Hooks for Business Logic (MANDATORY)

**IMPORTANT**: Extract complex business logic from components into custom hooks:

1. **When to Create Custom Hooks**:
   - When a component has more than 10 lines of business logic (state, effects, computations)
   - When logic could be reused across multiple components
   - When logic involves multiple state variables and effects working together
   - When filtering, sorting, or transforming data based on state

2. **What Should Be Extracted**:
   - State management (useState, useReducer)
   - Side effects (useEffect)
   - Data transformations and filtering
   - Navigation logic
   - API call orchestration
   - Complex computations

3. **What Stays in Components**:
   - JSX structure and presentation
   - Direct event handlers that only update hook-provided functions
   - Simple prop passing

4. **Hook File Location**:
   - Place hooks in the same directory as the component using them
   - Name pattern: `use[HookName].tsx` (e.g., `useSearchNavigation.tsx`)
   - For shared hooks across features, place in feature's `hooks/` folder

5. **Hook Structure Example**:
   ```typescript
   // useSearchNavigation.tsx
   export const useSearchNavigation = (isOpen: boolean, onOpenChange: (isOpen: boolean) => void) => {
     // All state management
     const [searchQuery, setSearchQuery] = useState('');
     
     // All business logic
     const filteredItems = computeFilteredItems(searchQuery);
     
     // All effects
     useEffect(() => { /* ... */ }, []);
     
     // Return interface for component
     return {
       searchQuery,
       setSearchQuery,
       filteredItems,
       handleNavigate
     };
   };
   ```

## Base Components (MANDATORY USAGE)

**IMPORTANT**: Always use these custom base components instead of HeroUI components directly. These provide consistent styling, TypeScript support, and maintainability across the application.

### Component Location
All base components are located in `/src/components/base/` and can be imported from the index:
```typescript
import { NCInput, NCSelect, NCDatePicker, NCSwitch, NCButton } from '@/components/base';
```

### 1. NCInput

**Purpose**: Text input field with consistent styling and autofill fixes.

**Props**: Extends all HeroUI InputProps with custom defaults:
- `variant`: defaults to "bordered"
- `size`: defaults to "md"  
- `fullWidth`: defaults to true

**Usage with react-hook-form Controller**:
```tsx
import { Controller } from 'react-hook-form';
import { NCInput } from '@/components/base';

<Controller
  name="email"
  control={control}
  rules={{
    required: 'Email is required',
    pattern: {
      value: /\S+@\S+\.\S+/,
      message: 'Please enter a valid email'
    }
  }}
  render={({ field, fieldState: { error } }) => (
    <NCInput
      {...field}
      label="Email"
      type="email"
      placeholder="your.email@example.com"
      isInvalid={!!error}
      errorMessage={error?.message}
    />
  )}
/>
```

**Standalone Usage**:
```tsx
<NCInput
  value={value}
  onChange={(e) => setValue(e.target.value)}
  label="Name"
  placeholder="Enter name"
/>
```

### 2. NCSelect

**Purpose**: Dropdown select field with consistent styling.

**Props**: Extends all HeroUI SelectProps with custom defaults:
- `variant`: defaults to "bordered"
- `size`: defaults to "md"
- `fullWidth`: defaults to true

**Usage with react-hook-form Controller**:
```tsx
import { Controller } from 'react-hook-form';
import { NCSelect, SelectItem } from '@/components/base';

<Controller
  name="licenseType"
  control={control}
  rules={{ required: 'License type is required' }}
  render={({ field, fieldState: { error } }) => (
    <NCSelect
      {...field}
      label="License Type"
      placeholder="Select a license type"
      selectedKeys={field.value ? new Set([field.value]) : new Set<string>()}
      onSelectionChange={(keys) => {
        const selectedKey = Array.from(keys as Set<string>)[0];
        field.onChange(selectedKey);
      }}
      isInvalid={!!error}
      errorMessage={error?.message}
    >
      {options.map((option) => (
        <SelectItem key={option.value}>
          {option.label}
        </SelectItem>
      ))}
    </NCSelect>
  )}
/>
```

**Important Notes**:
- Always use `selectedKeys` (Set) not `value`
- SelectItem only needs `key` prop, not `value`
- Cast `keys` to `Set<string>` in onSelectionChange

### 3. NCDatePicker

**Purpose**: Date picker with consistent styling.

**Props**: Extends all HeroUI DatePickerProps with custom defaults:
- `variant`: defaults to "bordered"
- `size`: defaults to "md"
- `fullWidth`: defaults to true

**Usage with react-hook-form Controller**:
```tsx
import { Controller } from 'react-hook-form';
import { NCDatePicker } from '@/components/base';
import type { DateValue } from '@/components/base';

// In your form interface
interface FormData {
  startDate: DateValue | null;
  endDate: DateValue | null;
}

<Controller
  name="startDate"
  control={control}
  rules={{ required: 'Start date is required' }}
  render={({ field, fieldState: { error } }) => (
    <NCDatePicker
      {...field}
      label="Start Date"
      isInvalid={!!error}
      errorMessage={error?.message}
    />
  )}
/>
```

**Important Notes**:
- DatePicker does NOT support `placeholder` prop
- Use `DateValue | null` type for date fields in forms

### 4. NCSwitch

**Purpose**: Toggle switch with consistent styling.

**Props**: Extends all HeroUI SwitchProps with custom defaults:
- `size`: defaults to "md"

**Usage with react-hook-form Controller**:
```tsx
import { Controller } from 'react-hook-form';
import { NCSwitch } from '@/components/base';

<Controller
  name="isActive"
  control={control}
  render={({ field: { value, onChange, ...field } }) => (
    <NCSwitch
      {...field}
      isSelected={value}
      onValueChange={onChange}
      color="success"
    >
      Account Active
    </NCSwitch>
  )}
/>

// With validation
<Controller
  name="acceptTerms"
  control={control}
  rules={{ 
    validate: (value) => value === true || 'You must accept the terms'
  }}
  render={({ field: { value, onChange, ...field }, fieldState: { error } }) => (
    <div className="flex flex-col gap-1">
      <NCSwitch
        {...field}
        isSelected={value}
        onValueChange={onChange}
      >
        I accept the terms and conditions
      </NCSwitch>
      {error && (
        <span className="text-xs text-danger">{error.message}</span>
      )}
    </div>
  )}
/>
```

**Important Notes**:
- Use `isSelected` not `checked` or `value`
- Use `onValueChange` not `onChange`

### 5. NCCard

**Purpose**: Card container with variant backgrounds for different container contexts.

**Props**: Extends all HeroUI CardProps with:
- `variant`: Background style - "default" (white) or "elevated" (light gray)
- Default `shadow`: "sm"

**Variants**:
- `NCCard` - Base card with customizable variant
- `NCCardCompact` - Card with compact padding (p-4)
- `NCCardPadded` - Card with extra padding (p-6)

**Sub-components**:
- `NCCardHeader` - Card header section
- `NCCardBody` - Card body section
- `NCCardFooter` - Card footer section

**Usage Examples**:
```tsx
import { NCCard, NCCardHeader, NCCardBody, NCCardFooter } from '@/components/base';

// Default variant (white background) - use on gray containers
<NCCard>
  <NCCardHeader>Card Title</NCCardHeader>
  <NCCardBody>Card content goes here</NCCardBody>
  <NCCardFooter>Footer content</NCCardFooter>
</NCCard>

// Elevated variant (gray background) - use on white containers
<NCCard variant="elevated">
  <NCCardBody>Content on elevated background</NCCardBody>
</NCCard>

// Compact card with less padding
<NCCardCompact>
  <p>Compact content</p>
</NCCardCompact>

// Padded card with more spacing
<NCCardPadded variant="elevated">
  <h2>Well-spaced content</h2>
  <p>With extra padding</p>
</NCCardPadded>
```

**Important Notes**:
- Use `variant="default"` (white) when placing on gray/colored backgrounds
- Use `variant="elevated"` (light gray) when placing on white backgrounds
- Sub-components (Header, Body, Footer) are optional

### 6. NCButton

**Purpose**: Button with consistent styling and loading state support.

**Available Variants**:
- `NCButton` - Base button component
- `NCPrimaryButton` - Primary action button (blue)
- `NCSecondaryButton` - Secondary action (flat style)
- `NCDangerButton` - Destructive actions (red)
- `NCGhostButton` - Ghost style button
- `NCIconButton` - Icon-only button

**Props**: Extends all HeroUI ButtonProps with:
- `loading`: Alternative to `isLoading` for loading state
- Default `size`: "md"
- Default `variant`: "solid"

**Usage Examples**:
```tsx
import { NCButton, NCPrimaryButton, NCSecondaryButton } from '@/components/base';

// Primary submit button
<NCPrimaryButton type="submit">
  Submit Form
</NCPrimaryButton>

// Secondary action
<NCSecondaryButton 
  type="button"
  onPress={() => methods.reset()}
>
  Reset Form
</NCSecondaryButton>

// With loading state
<NCButton 
  loading={isSubmitting}
  onPress={handleSubmit}
>
  Save Changes
</NCButton>

// Icon button
<NCIconButton 
  onPress={handleDelete}
  color="danger"
>
  <TrashIcon />
</NCIconButton>
```

## Form Pattern Guidelines

### Standard Form Setup

Always use this pattern for forms with validation:

```tsx
import { useForm, FormProvider, Controller } from 'react-hook-form';
import { NCInput, NCSelect, NCDatePicker, NCSwitch, NCPrimaryButton } from '@/components/base';

interface FormData {
  name: string;
  email: string;
  licenseType: string;
  startDate: DateValue | null;
  isActive: boolean;
}

function MyForm() {
  const methods = useForm<FormData>({
    defaultValues: {
      name: '',
      email: '',
      licenseType: '',
      startDate: null,
      isActive: true
    }
  });

  const onSubmit = (data: FormData) => {
    console.log('Form data:', data);
  };

  return (
    <FormProvider {...methods}>
      <form onSubmit={methods.handleSubmit(onSubmit)}>
        {/* Form fields with Controller */}
      </form>
    </FormProvider>
  );
}
```

### Key Rules

1. **NEVER use HeroUI components directly** - Always use NC* wrapper components
2. **Always use Controller** for form fields - Don't use the removed form-integrated versions
3. **Type your form data** - No `any` types allowed
4. **Handle errors properly** - Pass error state to components
5. **Use proper value/onChange patterns**:
   - NCInput: `value` and `onChange`
   - NCSelect: `selectedKeys` and `onSelectionChange`
   - NCDatePicker: `value` and `onChange`
   - NCSwitch: `isSelected` and `onValueChange`

### Import Pattern

```typescript
// ✅ CORRECT - Import from base components
import { NCInput, NCButton } from '@/components/base';

// ❌ WRONG - Never import HeroUI directly
import { Input, Button } from '@heroui/react';
```

## Icon Usage Guidelines (MANDATORY)

**IMPORTANT**: This project uses **lucide-react** as the ONLY icon library. All icons must be imported from lucide-react.

### Icon Rules

1. **ALWAYS use lucide-react icons** - No other icon libraries are allowed
2. **Never use react-icons** - Even though it's installed, do not use it
3. **Import icons directly** from lucide-react
4. **Use consistent icon sizing** - Default to className="w-4 h-4" for most icons

### Icon Usage Examples

```typescript
// ✅ CORRECT - Use lucide-react
import { Trash2, RefreshCw, Download, Save, Plus, X } from 'lucide-react';

// Usage in component
<NCIconButton onPress={handleDelete}>
  <Trash2 className="w-4 h-4" />
</NCIconButton>

// ❌ WRONG - Never use react-icons
import { FaTrash, FaSync } from 'react-icons/fa';

// ❌ WRONG - Never use other icon libraries
import { TrashIcon } from '@heroicons/react/24/outline';
```

### Common Icon Mappings

- Delete/Remove: `Trash2`
- Refresh/Reload: `RefreshCw`
- Download: `Download`
- Save: `Save`
- Add/Create: `Plus`
- Close/Cancel: `X`
- Edit: `Pencil`
- Settings: `Settings`
- Search: `Search`
- Filter: `Filter`
- Sort: `ArrowUpDown`
- Info: `Info`
- Warning: `AlertTriangle`
- Error: `AlertCircle`
- Success: `CheckCircle`

### TypeScript Requirements

- All form data must be properly typed
- Use `DateValue | null` for date fields
- Use proper type imports: `import type { DateValue } from '@/components/base';`
- No `any` types in production code

## Toast Notifications (MANDATORY)

**IMPORTANT**: This project uses HeroUI's built-in toast system for all notifications. Do NOT install or use other toast libraries like `sonner`, `react-toastify`, etc.

### Toast Usage

The toast system is already configured with `<ToastProvider />` in main.tsx. Import and use `addToast` as follows:

```typescript
import { addToast } from '@heroui/react';

// Success toast
addToast({
  title: 'Success',
  description: 'Operation completed successfully',
  color: 'success',
});

// Error toast
addToast({
  title: 'Error',
  description: 'Something went wrong',
  color: 'danger',
});

// Info toast
addToast({
  title: 'Information',
  description: 'Please check your email',
  color: 'primary',
});

// Warning toast
addToast({
  title: 'Warning',
  description: 'This action cannot be undone',
  color: 'warning',
});

// Custom styled toast with variant
addToast({
  title: 'Custom Toast',
  description: 'With custom styling',
  color: 'secondary',
  variant: 'solid', // or 'bordered', 'flat'
});
```

### Toast Colors
- `success` - Green toast for successful operations
- `danger` - Red toast for errors
- `primary` - Blue toast for informational messages
- `warning` - Orange toast for warnings
- `secondary` - Purple toast for secondary actions
- `default` - Default styled toast

### Toast Variants
- `solid` - Filled background (default)
- `bordered` - Border with transparent background
- `flat` - Subtle background color

### Best Practices
1. Always provide both `title` and `description` for clarity
2. Use appropriate colors for different scenarios (success, danger, warning)
3. Keep titles short and descriptions concise
4. For form validation errors, prefer inline error messages over toasts
5. Use toasts for async operations (API calls, saves, deletes, etc.)

## Theme-Friendly Development Guidelines

### Text Color Classes

**Primary Text (Main Content)**
- Always use `text-foreground` for primary text that needs maximum contrast
- Examples: Headings, button text, important labels, brand names
- This automatically switches between dark text in light mode and light text in dark mode

**Secondary Text (Supporting Content)**
- Use `text-default-500` for secondary/supporting text
- Use `text-default-600` for slightly more emphasis than 500
- Use `text-default-400` for less emphasis (subdued text)
- Examples: Descriptions, hints, timestamps, secondary information

**Icon Colors**
- Icons should always have explicit color classes
- Use `text-default-600` or `text-default-400` for standard icons
- Use `text-primary`, `text-success`, `text-danger`, etc. for semantic icons
- Never leave icons without color classes as they may become invisible in certain themes

### Working with Dropdown and List Components

**Common Issues and Solutions**

When working with HeroUI's Dropdown and Listbox components, we discovered several theme-related challenges:

1. **Text Visibility Issue**: Menu items and list items often don't automatically inherit theme-friendly colors
   - Solution: Always wrap text in explicit color classes
   ```tsx
   // ❌ Bad - Text may not be visible in dark mode
   <DropdownItem>Settings</DropdownItem>
   
   // ✅ Good - Explicit color class with nested structure
   <DropdownItem className="text-foreground">
     <div className="flex flex-col">
       <span className="text-foreground">Settings</span>
       <span className="text-xs text-default-500">Manage preferences</span>
     </div>
   </DropdownItem>
   ```

2. **Two-Line Layout Pattern**: For menu items with descriptions
   ```tsx
   <DropdownItem>
     <div className="flex flex-col">
       <span className="text-foreground">Main Text</span>
       <span className="text-xs text-default-500">Description text</span>
     </div>
   </DropdownItem>
   ```

3. **Special Handling for Danger Items**: 
   - Logout and destructive actions need special care
   - Use `text-danger` for the default state
   - Add hover states with `group` and `group-hover:text-danger-foreground`
   ```tsx
   <DropdownItem
     color="danger"
     className="text-danger group"
     startContent={<LogOut className="w-4 h-4 text-danger group-hover:text-danger-foreground" />}
   >
     <div className="flex flex-col">
       <span className="font-semibold text-danger group-hover:text-danger-foreground">Log Out</span>
       <span className="text-xs text-danger/80 group-hover:text-danger-foreground/80">Sign out</span>
     </div>
   </DropdownItem>
   ```

4. **Collection Component Limitations**:
   - HeroUI's Dropdown and Listbox use a collection system that doesn't allow arbitrary wrapper divs
   - This limits our ability to add custom layouts like blur effects at arbitrary positions
   - Solution: Work within the constraints or use the library components directly when needed
   - Note: We cannot add divs inside collection components for effects like blur gradients

### Best Practices

1. **Always test in both light and dark modes** - Toggle frequently during development
2. **Use semantic color tokens** - `default`, `primary`, `success`, `danger` instead of hardcoded colors
3. **Prefer opacity modifiers** - Use `text-danger/80` for subtle variations
4. **Icon consistency** - Always give icons explicit color classes that match their context
5. **Hover states** - Remember to handle hover color changes, especially for danger/warning states
6. **Brand text** - Always use `text-foreground` for brand names and logos to ensure visibility

## Dark Mode Implementation

The application has full dark mode support with automatic theme detection and persistence.

### Features
- **Automatic Detection**: Detects system theme preference on first load
- **Manual Toggle**: Users can switch between light/dark modes via TopNav
- **Persistence**: Theme preference is saved to localStorage
- **Smooth Transitions**: Animated transitions between themes
- **Full Component Support**: All base components are dark mode compatible

### Theme Colors
- Uses HeroUI's semantic color tokens (bg-content1, bg-content2, etc.)
- Automatically adapts to light/dark modes
- Custom colors defined in `tailwind.config.js`

### Usage in Components
```tsx
// Use semantic colors that adapt to theme
<div className="bg-content1">  // White in light, dark gray in dark
<div className="bg-content2">  // Light gray in light, darker in dark
<div className="border-divider">  // Theme-aware border color
<div className="text-default-500">  // Theme-aware text color

// Dark-specific styles
<div className="bg-white dark:bg-black">
<div className="text-black dark:text-white">
```

### Context API
```tsx
import { useTheme } from '@/contexts/ThemeContext';

const { theme, setTheme, toggleTheme } = useTheme();
// theme: 'light' | 'dark'
// setTheme: (theme: 'light' | 'dark') => void
// toggleTheme: () => void
```

## Import Formatting Rules (MANDATORY)

**IMPORTANT**: Follow these strict rules for import statement formatting to maintain clean, readable code:

### Single Line Import Rule

1. **Keep imports on single lines** - Do not break imports into multiple lines unless the line exceeds 120 characters
2. **Line length limit** - Only break to multiple lines when import statement exceeds 120 characters
3. **Consistent formatting** - All imports from the same source should follow the same pattern

### Examples

```typescript
// ✅ CORRECT - Single line imports (preferred)
import { Navbar, NavbarBrand, NavbarContent, NavbarItem, Badge, Button, Switch } from '@heroui/react';
import { Menu, Search, Bell, Sun, Moon, LogOut, User, Settings, HelpCircle, FileText } from 'lucide-react';
import { NCInput, NCButton, NCSelect, NCDatePicker, NCSwitch } from '@/components/base';

// ✅ ACCEPTABLE - Multi-line only when exceeding 120 characters
import { 
  VeryLongComponentName, AnotherVeryLongComponentName, YetAnotherVeryLongComponentName,
  AndAnotherReallyLongComponentName, FinalLongComponentName 
} from '@some/very-long-package-name';

// ❌ WRONG - Unnecessary multi-line formatting
import {
  Menu,
  Search,
  Bell
} from 'lucide-react';

// ❌ WRONG - Breaking short imports unnecessarily
import { 
  NCInput,
  NCButton 
} from '@/components/base';
```

### Multi-line Import Rules (when necessary)

When imports exceed 120 characters and must be broken:

1. **Opening brace on same line** as import statement
2. **Each import on new line** with consistent indentation
3. **Closing brace on separate line** aligned with import keyword
4. **Trailing comma** on last import

```typescript
// ✅ CORRECT multi-line format (only when line > 120 chars)
import { 
  VeryLongComponentName,
  AnotherVeryLongComponentName,
  YetAnotherVeryLongComponentName,
  AndAnotherReallyLongComponentName,
  FinalLongComponentName,
} from '@some/very-long-package-name';
```