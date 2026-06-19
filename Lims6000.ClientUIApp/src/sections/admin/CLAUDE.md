# Admin Section Documentation

## Overview
The admin section handles configuration table management for the LIMS system, including laboratories, instruments, compounds, panels, and other configuration entities.

## Related Server-Side Documentation
For comprehensive API patterns and server-side implementation details, see:
- [Admin API Documentation](../../../../../Lims6000.ClientUIApiBusiness/Admin/CLAUDE.md) - Server-side admin patterns, validation, and business logic

## Navigation Menu Management Refinements (August 2025)

### Recent Improvements
The NavMenuItemManagement component underwent significant refinements for better UX:

#### Edit Mode Enhancements
1. **Select-on-Focus**: All edit fields automatically select text when focused (both main row and second row edit-only fields)
2. **Second Row Edit Fields**: Added inline edit-only fields (like Slug, URL, URL Args) that appear as a second row during editing
3. **Improved Focus Handling**: Fixed tab behavior so edit mode stays active when tabbing between fields within the editing context
4. **Click Detection**: Enhanced click outside detection to include both main editing row (`.editing-row`) and second row (`.edit-inline-row`)

#### Layout and Responsive Design
1. **Full-Height Tables**: Main tables now fill available screen height with responsive padding
2. **Symmetrical Margins**: Added matching bottom margins to top/left/right for better visual balance
3. **Child Table Scrollbars**: Removed unnecessary scrollbars from child submenu tables
4. **Viewport Overflow Fix**: Fixed horizontal scrolling issues across admin pages by updating MainLayout.tsx

#### Technical Implementation Details
- **EditableTable.tsx**: Enhanced with dual-row editing support, comprehensive click detection, and disabled focusout handling
- **MainLayout.tsx**: Updated to use responsive margins instead of fixed padding for better viewport handling
- **global.css**: Added comprehensive responsive layout system with proper height calculations
- **NavMenuItemManagement.css**: Enhanced styling for both `.editing-row` and `.edit-inline-row` with visual borders and hover states

#### Key Files Modified
- `src/sections/shared/components/EditableTable.tsx`: Core editing logic and click detection
- `src/components/MainLayout.tsx`: Responsive layout fixes
- `src/styles/global.css`: Full-height responsive system
- `src/sections/admin/basicTables/NavMenuItemManagement.css`: Enhanced edit row styling
- `src/sections/admin/basicTables/NavMenuItemManagement.tsx`: Integration with EditableTable improvements

## Data Management Approach

### Client-Server Communication

The admin section uses a simplified API approach:

- **One GET endpoint per major entity type** - Retrieves the complete object graph for a subject area
- **One PUT endpoint per major entity type** - Submits the entire object graph with all changes

This approach has several advantages:

- Reduces API complexity
- Ensures data consistency through atomic updates
- Minimizes the need for complex state management on the client
- Leverages Entity Framework's change tracking capabilities

### Handling Data Modifications

The client application manages data modifications following this pattern:

1. Load the complete data structure from the server
2. Allow users to modify the data structure in memory (add, edit, delete)
3. Assign temporary negative IDs to new records for identification
4. On submission, send the entire structure back to the server
5. Server processes the structure to determine what to create, update, or delete:
   - Records with IDs <= 0 are treated as new and inserted
   - Records with positive IDs that exist in the database are updated
   - Records in the database that aren't in the submitted data are deleted (if applicable)

### Example: Instrument Management

For an entity like InstrumentType with child Instruments:

1. User adds a new InstrumentType → client assigns a temporary negative ID
2. User adds Instruments to the new InstrumentType → each gets a temporary negative ID
3. On submission, the server:
   - Creates the new InstrumentType, generating a real ID
   - Creates the new Instruments with reference to the new InstrumentType ID
   - Returns the complete updated structure with real IDs

## UI Component Strategy

The admin UI is organized around:

1. **List/Management Pages** - Display all entities of a type with basic information
2. **Detail Pages** - Show and edit the complete object graph for a single entity
3. **Tab-based Organization** - Group related data on detail pages
4. **Editable Tables** - Allow inline editing of tabular data
5. **Modal Forms** - For adding new items or detailed editing

## Folder Structure

- **analyticalBatchSop/** - Analytical batch SOP management
- **auth/** - Authentication and lab context management
- **basicTables/** - Simple configuration table management
- **clients/** - Client and license management
- **dashboard/** - Admin dashboard
- **labAssets/** - Laboratory instruments and analytes
- **prepBatchSop/** - Prep batch SOP management

## Key Patterns

### Temporary ID Pattern
New records are assigned negative IDs on the client side. This allows:
- Tracking relationships between new parent and child records
- Distinguishing between new and existing records
- Maintaining referential integrity before server persistence

### Complete Object Graph Pattern
Each admin entity type works with its complete object graph:
- Fetch operations return parent and all related children
- Upsert operations submit the entire graph
- Server handles all create/update/delete operations atomically

### Active/Inactive Pattern
Most admin entities support soft deletion:
- New records with negative IDs can be removed from the UI
- Existing records are marked inactive rather than deleted
- UI provides toggle to show/hide inactive records

## Authentication System Notes

### Server Response Structure
The JWT authentication endpoints return structured role and claim data:

**Login Response:**
- `roles`: Array of `RoleWithClaims` objects with `{name: string, id: number, claims: Array}`
- `userClaims`: Array of user-specific claims
- Role IDs are integers, not GUIDs

**GetCurrentUser (/me) Response:**
- Includes `email` field in addition to login response fields
- Same role/claim structure as login

### Key Implementation Details
- **PrivateRoute.tsx**: Role checking must use `userRole.name === role` (not `roles.includes()`)
- **LabContextDisplay**: Expanded mode shows hierarchical role → claims mapping
- **AuthService**: Handles both login and /me endpoints with proper type safety