# LIMS 6000 Client UI App - Project Documentation

## Important: Solution-Level Context
Please read the solution-level documentation first:
- ../CLAUDE.md

## Project Overview
This is the React TypeScript SPA that serves as the primary user interface shell for the LIMS 6000 system. It provides a unified experience that seamlessly integrates both React components and legacy Blazor pages.

## Related API Documentation
For server-side API documentation and business logic, see:
- [API Business Layer](../Lims6000.ClientUIApiBusiness/CLAUDE.md) - API endpoints and cross-cutting concerns

## Target Users and Usage Pattern

The LIMS Client is designed for:
- A small number of in-house laboratory scientists and technicians
- Users who are domain experts but not necessarily technical UI experts
- Infrequent but mission-critical administrative operations

## Design Philosophy

The application follows these core principles:

1. **Information Density**: Present comprehensive information in a structured format appropriate for expert users
2. **Simplicity over Performance**: Optimize for clarity and reliability rather than maximum performance
3. **Complete Data Graphs**: Work with entire object graphs rather than individual entities
4. **Centralized Logic**: Keep business logic on the server where possible

## Tech Stack
- **React** with TypeScript for type safety
- **Ant Design** for UI components
- **Axios** for API communication
- **React Router** for navigation

## UI Component and Styling Guidelines

### Dividers and Horizontal Rules
When implementing dividers or horizontal rules in the application:

#### Color Standards
- **Light Mode**: Use `#f0f0f0` for subtle dividers
- **Dark Mode**: Use `rgba(255, 255, 255, 0.12)` for proper contrast without being harsh on the eyes

#### Implementation Rules
1. **Avoid Duplicate Dividers**: Ensure only one visual divider appears between sections
   - Card components with titles automatically include dividers - don't add additional ones
   - PageHeader should not include dividers if immediately followed by Cards with titles
   
2. **Use Ant Design Classes**: Prefer `<Divider className="divider-light" />` over custom HR elements

3. **Dark Mode Compatibility**: Always test dividers in both light and dark themes
   - White dividers in dark mode create harsh visual breaks
   - Use subtle transparency-based colors for better UX

#### Example Implementation
```tsx
// Good - Single divider with proper styling
<PageHeader title="Page Title" subtitle="Description" />
<Card title="Content Section">
  {/* Content */}
</Card>

// Bad - Double dividers
<PageHeader title="Page Title" subtitle="Description" />
<Divider /> {/* Unnecessary - Card title creates its own divider */}
<Card title="Content Section">
  {/* Content */}
</Card>
```

## Error Handling and Validation

1. **Client-side Validation** - Immediate feedback for basic validation rules
2. **Server-side Validation** - Comprehensive validation with business logic
3. **Error Messages** - Displayed to users with actionable information

## Lab Context and Multi-Tenancy

### Overview
The LIMS system is multi-tenant, with data segregated by laboratory. Each lab is associated with a specific US state (important for compliance, especially in cannabis testing).

### Lab Context Headers
All API requests automatically include lab context headers:
- `X-Lab-Id`: The current laboratory ID
- `X-State-Id`: The associated state ID for the current lab

These headers are added transparently by the API client (`/src/api/client.ts`) using an Axios request interceptor.

### How Lab Context Works
1. **Authentication**: When users log in, their available labs are fetched and stored
2. **Default Lab**: Each user has a default lab that's automatically selected on login
3. **Lab Switching**: Users can switch between their available labs via the lab selector
4. **Persistence**: The current lab ID is stored in localStorage and survives page refreshes
5. **API Integration**: Every API request includes the current lab's context automatically

### Implementation Details
- **AuthService** (`/src/sections/admin/auth/authService.ts`): Manages lab storage and current lab tracking
- **AuthContext** (`/src/sections/admin/auth/AuthContext.tsx`): Provides React context for lab state management
- **API Client** (`/src/api/client.ts`): Adds lab headers to all outgoing requests
- **Navigation Protection**: When switching labs, users are warned about unsaved changes

### Key Methods
- `authService.getCurrentLab()`: Get the current lab object
- `authService.setCurrentLabId(labId)`: Change the current lab
- `useLabContext()`: React hook for accessing lab context in components

## Project-Specific Guidelines

### Data Integrity and Production Readiness
**IMPORTANT**: This application should only display real data from APIs. 

**Mock Data Policy**:
- ❌ **NO mock data, test data, or hardcoded sample data** should be added to production components
- ❌ **NO hardcoded lab IDs, client IDs, or other entity IDs** - all must come from authenticated user context
- ✅ **Exception**: The dashboard component may contain informational mock data for demonstration purposes
- ✅ **Temporary negative IDs** (`-Date.now()`) are acceptable for new records before server persistence

All data should be fetched from real API endpoints using proper lab context headers. This ensures data integrity and prevents cross-lab data contamination.

### Build Performance Note
This project resides in the Windows file system. Running build commands from WSL/Unix mounted paths (e.g., `/mnt/c/...`) is extremely slow due to file system translation overhead. 

**Recommendation**: Run build commands (`npm run build`, `npm start`, etc.) directly in Windows using Command Prompt, PowerShell, or a Windows-based terminal for optimal performance.

## Unified Navigation Architecture

### Database-Driven Navigation
The application uses a single navigation system driven by the NavMenuItem database table:

1. **Navigation Loading**: 
   - Navigation items are fetched from `/api/admin/FetchNavMenuItemRss/{labId}`
   - The MainSidebar component renders the menu structure
   - Each NavMenuItem includes URL, title, icon, and hierarchy information

2. **Smart Routing**:
   - The `useReactNavigation` hook determines page type from the URL
   - React routes (with `/client/` prefix) navigate within the SPA
   - Blazor routes redirect to `/client/blazor-content/{path}` for embedded display

3. **Blazor Page Integration**:
   - BlazorPageContainer component renders Blazor pages in an iframe
   - Adds `?embedded=true` query parameter to hide Blazor navigation
   - Displays the NavMenuItem's page title above the embedded content
   - Preserves full Blazor functionality including authentication and SignalR

### Key Components

- **MainSidebar** (`/components/MainSidebar.tsx`): Renders database-driven navigation
- **useReactNavigation** (`/hooks/useReactNavigation.ts`): Smart navigation logic
- **BlazorPageContainer**: Embedded in App.tsx, handles Blazor page display
- **NavMenuItem API**: Backend service provides navigation data

### Adding New Pages

When adding pages to the system:

1. **For React Pages**: 
   - Add route to App.tsx
   - Create NavMenuItem with `/client/` prefix URL

2. **For Blazor Pages**:
   - Create page in NCLims.App
   - Create NavMenuItem with root path URL (no `/client/` prefix)

Users experience both page types identically within the unified interface.

### Future Considerations

When extending this application, maintain these principles:

1. Continue working with complete object graphs where appropriate
2. Keep the API surface simple with paired GET/PUT endpoints
3. Leverage server-side validation and business logic
4. Consider the expertise of the user base when designing UI density
5. Prioritize clarity over performance optimization for this admin tool
6. Maintain the unified navigation experience - users should never know whether a page is React or Blazor

This approach ensures the LIMS Client remains maintainable, reliable, and appropriate for its specialized use case.