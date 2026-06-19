# Navigation Menu Design and Implementation

## Overview

The LIMS6000 navigation system follows a two-database pattern with a sophisticated synchronization process:
1. **XImport Database** - Staging database containing `xNavMenuItems` table
2. **Main LIMS Database** - Production database containing `NavMenuItem` table

## Architecture Components

### 1. NavMenuItem (Production Model)
Located in: `NCLims.Models/Lims6000/NavMenuItem.cs`

Key properties:
- `MenuKey` - Enum indicating menu type (MainNavMenu = 1)
- `Name` - Display name
- `Slug` - URL-friendly identifier
- `Url` - Target URL for navigation
- `UrlArgs` - Arguments for SOP selection (e.g., "Potency", "Pesticides")
- `Icon` - Icon identifier
- `Order` - Sort order
- `SpecialProcessingMethod` - Reflection-based method name for dynamic behavior
- `SpecialProcessingArgs` - Arguments for special processing
- `ParentItemId` - Hierarchical parent reference
- `LabId` - Multi-tenant lab association

### 2. xNavMenuItems (Staging Table)
Located in: XImport database (external)

Based on SQL scripts, contains similar fields:
- `NavMenuItemId` - Primary key
- `MenuKey`, `Name`, `PageTitle`, `Url`, `UrlArgs`
- `Icon`, `Order`, `Value`
- `SpecialProcessingMethod`, `SpecialProcessingArgs`
- `ParentNavMenuItemId` - Parent reference (or `ParentSlug` in some scripts)
- `Lab` - Lab identifier (string vs int)

## Data Flow

1. **Data Entry**: Navigation items are maintained in the XImport database's `xNavMenuItems` table
2. **Synchronization**: A sync process copies data from `xNavMenuItems` → `NavMenuItem`
3. **Runtime Loading**: `NavMenuService` loads items from `NavMenuItem` table

## Special Features

### SOP Arbitration
When `UrlArgs` contains values like "Potency" or "Pesticides", the system:
1. Queries for available SOPs matching the criteria
2. If multiple SOPs exist, sets `ArbitratorVisible = true`
3. Presents a selection dialog to the user
4. Appends the selected SOP ID to the URL

Example flow:
```
NavMenuItem: 
  - Url: "/prep-batch-assign-samples"
  - UrlArgs: "Potency"
  
System finds 3 SOPs → Shows arbitrator → User selects SOP #16
Final navigation: "/prep-batch-assign-samples/16"
```

### Dynamic Badge Counts
Special processing methods called via reflection:
- `PendingPrepBatchSamples` - Shows count of unbatched samples
- `PendingPrepBatchSamplesRollup` - Aggregates counts for parent items
- `PendingPrepBatchRollup` - Shows prep batch counts
- Methods update the `Value` property to display badges

### Hierarchical Structure
- Parent items have `ParentItemId = null`
- Child items reference their parent
- System builds tree structure at runtime
- Supports multi-level nesting

## React/Blazor Integration

URLs determine page type:
- `/client/*` prefix → React pages
- Root paths → Blazor pages (rendered in iframe)

The React navigation components:
- `MainSidebar` - Vertical sidebar navigation
- `TopNavigation` - Horizontal top navigation
- `NavigationArbitrator` - SOP selection dialog
- `useNavMenuItems` - Hook for fetching navigation data

## Multi-Tenancy
- Each `NavMenuItem` is associated with a specific `LabId`
- Menu items are filtered by current user's lab context
- Allows different navigation structures per laboratory

## Migration Scripts
Two SQL scripts manage staging data:
1. `Admin_Menu_Migration.sql` - Admin section items
2. `Full_Menu_Migration.sql` - Complete navigation structure

These scripts:
- Clear existing items
- Insert hierarchical menu structure
- Use temporary variables to maintain parent-child relationships
- Include verification queries

## Technical Implementation Details

### Backend Service (NavMenuService)
- Loads menu items from database
- Builds hierarchical structure
- Handles SOP resolution
- Executes special processing methods
- Returns `NavMenuItemVm` view models

### Frontend Components
- Fetches data via `/api/admin/FetchNavMenuItemRss/{labId}`
- Processes navigation items for display
- Handles SOP arbitration UI
- Manages React vs Blazor routing

### View Models
- `NavMenuItemVm` - Navigation item with computed properties
- `NavBatchSopVm` - SOP selection options

## Benefits

The system provides a flexible, database-driven navigation that supports:
- Dynamic content (badges/counts)
- SOP selection workflows
- Multi-tenant isolation
- Seamless React/Blazor integration
- Extensibility through reflection-based processing
- Centralized navigation management
- Easy updates without code changes