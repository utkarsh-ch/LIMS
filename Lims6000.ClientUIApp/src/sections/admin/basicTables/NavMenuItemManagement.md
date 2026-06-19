# Navigation Menu Item Management

## Overview
This document captures the complete implementation of the Navigation Menu Management feature with enhanced EditableTable functionality, including inline additional fields and visual enhancements.

The Navigation Menu Manager is a React-based admin tool for managing the unified navigation system in LIMS6000. It provides comprehensive management of hierarchical navigation menus that control both React and Blazor page access throughout the application.

### 1. Enhanced EditableTable Component
**Location**: `src/sections/shared/components/EditableTable.tsx`
## Key Features

#### Core Enhancements:
- **Click-to-Edit**: Added `editOnFocus` mode for immediate cell editing
- **Multi-row Editing**: Support for editing multiple rows simultaneously
- **Additional Fields Row**: Support for `editOnlyFields` that appear as a second row during editing
- **Enhanced Styling**: Custom row styling with prominent borders and background colors
### Database-Driven Navigation System
- All navigation items stored in `NavMenuItem` database table
- Supports hierarchical menu structures with parent-child relationships
- Provides unified user experience - users don't distinguish between React and Blazor pages
- Supports both React pages (`/client/` URL prefix) and Blazor pages (root path URLs)

#### Key Props Added:
```typescript
interface EditableTableProps {
  editOnFocus?: boolean; // Enable click-to-edit functionality
  showEditButton?: boolean; // Show/hide edit buttons
  showSaveButton?: boolean; // Show/hide save buttons
  onFieldChange?: (record: any, field: string, newValue: any, oldValue: any) => void;
  onCellClick?: (record: any, dataIndex: string) => void;
  isRecordEditing?: (record: any) => boolean;
  editOnlyFields?: EditableColumn[]; // Fields that only appear during editing
}
```
### Management Capabilities
- **Add/Edit/Delete** menu items with comprehensive validation
- **Hierarchical Structure** - supports unlimited nesting of menu items
- **Hierarchical Ordering** - order values reset and scope within each parent level (1,2,3... per parent)
- **Visual Resequencing** - up/down arrow buttons for intuitive reordering within sibling groups
- **Auto-Sorting** - items automatically display in order sequence at all hierarchy levels
- **Bulk Operations** - save all changes in a single atomic transaction
- **Search & Filtering** - filter by text content, hierarchy level, or URL presence
- **Tab Organization** - organized views: all items, main items, child items, with/without URLs
- **Expandable Tables** - manage child items directly inline within parent items

#### Implementation Details:
- **Custom EditableRow Component**: Renders main row + additional fields row
- **State Management**: Uses `editingKeys` Set for multi-row editing
- **Field Focus Management**: Tracks which specific field should be focused
- **Auto-save on Unmount**: Prevents data loss when component unmounts
### Validation Features
- **Circular Reference Prevention** - prevents setting parent relationships that would create loops
- **Unique Constraints** - enforces unique Name+LabId and Slug+LabId combinations
- **Required Field Validation** - ensures critical fields are populated
- **Length Constraints** - validates field lengths per database schema

### 2. Navigation Menu Management
**Location**: `src/sections/admin/basicTables/NavMenuItemManagement.tsx`
## Data Model

#### Features:
- **Hierarchical Menu Structure**: Support for parent-child menu relationships
- **Multiple Field Editing**: Standard columns + additional fields (Special Processing Method, Args, Page Title)
- **Lab Context Integration**: Uses authentication context for proper lab ID
- **Menu Key Management**: Dropdown selection from available menu keys
- **Search and Filtering**: Text search and tab-based filtering
### Core Properties
| Property | Type | Required | Max Length | Description |
|----------|------|----------|------------|-------------|
| `navMenuItemId` | int | Auto | - | Primary key identifier |
| `parentNavMenuItemId` | int? | No | - | Foreign key to parent menu item |
| `menuKey` | string | Yes | - | Menu category (from AdminSelectors dropdown) |
| `name` | string | Yes | 50 | Display name shown in navigation |
| `slug` | string | Yes | 50 | URL slug identifier (unique per lab) |
| `url` | string | No | 250 | Target URL for navigation |
| `urlArgs` | string | No | 250 | Additional URL arguments |
| `icon` | string | No | 500 | Icon identifier for display |
| `order` | int | Yes | - | Display order within parent/level |
| `specialProcessingMethod` | string | No | 250 | Special processing method name |
| `specialProcessingArgs` | string | No | 500 | Arguments for special processing |
| `pageTitle` | string | Yes | 250 | Page title displayed above content |
| `labId` | int | Yes | - | Laboratory context (security isolation) |
| `childItems` | List | No | - | Collection of child menu items |

### Unique Constraints
- **Name + LabId** - Menu item names must be unique within a laboratory
- **Slug + LabId** - URL slugs must be unique within a laboratory
#### Additional Fields Configuration:
```typescript
const editOnlyFields: EditableColumn[] = [
  {
    title: 'Special Processing Method',
    dataIndex: 'specialProcessingMethod',
    key: 'specialProcessingMethod',
    editable: true,
    inputType: 'text',
    rules: [{ max: 250, message: 'Special Processing Method cannot exceed 250 characters' }],
  },
  {
    title: 'Special Processing Args',
    dataIndex: 'specialProcessingArgs', 
    key: 'specialProcessingArgs',
    editable: true,
    inputType: 'text',
    rules: [{ max: 500, message: 'Special Processing Args cannot exceed 500 characters' }],
  },
  {
    title: 'Page Title',
    dataIndex: 'pageTitle',
    key: 'pageTitle', 
    editable: true,
    inputType: 'text',
    rules: [{ required: true, message: 'Page Title is required' }, { max: 100, message: 'Page Title cannot exceed 100 characters' }],
  }
];
```

## Technical Implementation
### 3. Visual Enhancements
**Location**: `src/sections/admin/basicTables/NavMenuItemManagement.css`

### Frontend Architecture
- **Location**: `Lims6000.ClientUIApp/src/sections/admin/basicTables/NavMenuItemManagement.tsx`
- **Styling**: `NavMenuItemManagement.css` contains custom highlight animations and button focus styles
- **Component**: Uses `EditableTable` component for inline editing capabilities
- **State Management**: Local React state with change tracking and row highlighting
- **Temporary IDs**: New items assigned negative IDs (`-Date.now()`) until server persistence
- **Reorder Logic**: Hierarchical order swapping with real-time sorting and visual feedback
#### Edit Row Styling:
- **Enhanced Borders**: 4px solid blue borders on left, right, top (main row) and left, right, bottom (additional fields row)
- **Background Colors**: Light blue background (`#f0f9ff`) with darker hover state
- **Box Shadows**: Subtle shadows for depth and prominence
- **Dark Mode Support**: Consistent styling across light/dark themes

### Backend Architecture
- **Model**: `NCLims.Models.Lims6000.NavMenuItem.cs`
- **API Response**: `Lims6000.ClientUIApiBusiness.Admin.Responses.Basic Tables.NavMenuItemRs.cs`
- **Pattern**: Standard fetch/upsert pattern with complete object graph processing
- **Validation**: Server-side validation with FluentValidation
#### CSS Specificity Strategy:
```css
/* Maximum specificity to override Ant Design defaults */
.ant-table.ant-table-bordered .ant-table-tbody > tr.editing-row,
.ant-table .ant-table-tbody > tr.editing-row,
tr.editing-row {
  background-color: #f0f9ff !important;
  border-left: 4px solid #3b82f6 !important;
  border-right: 4px solid #3b82f6 !important;
  border-top: 4px solid #3b82f6 !important;
  box-shadow: 0 2px 8px rgba(59, 130, 246, 0.2) !important;
}
```

### Database Schema
- **Primary Key**: `NavMenuItemId` (auto-increment integer)
- **Self-Reference**: `ParentItemId` foreign key enables hierarchical structure
- **Lab Isolation**: All data scoped by `LabId` for multi-tenant security
- **Audit Fields**: Inherits from `BaseModel` for creation/modification tracking
#### Additional Fields Layout:
- **Vertical Stacking**: Labels appear above input fields
- **Clean Typography**: 11px labels with no trailing colons
- **Responsive Grid**: Auto-fit grid with minimum 150px columns
- **Proper Spacing**: 8px between form items, 4px between label and field

## Navigation System Integration
### 4. Authentication Integration
**Fixed Issue**: Lab context integration for proper API calls

### Unified Navigation Architecture
The Navigation Menu Manager configures the application's unified navigation system:
#### Before:
```typescript
const defaultLabId = 1001; // Hardcoded
fetchSelectors(defaultLabId);
```

1. **Navigation Loading**: Menu items fetched from `/api/admin/FetchNavMenuItemRss/{labId}`
2. **Smart Routing**: System automatically detects page type from URL patterns
3. **React Integration**: URLs with `/client/` prefix navigate within the SPA
4. **Blazor Integration**: Root path URLs redirect to embedded Blazor display
5. **Seamless Experience**: Users experience both page types identically
#### After:
```typescript
const { currentLab, getEffectiveLabId } = useAuth();
const effectiveLabId = getEffectiveLabId();
if (!effectiveLabId) {
  throw new Error('No lab context available');
}
fetchSelectors(effectiveLabId);
```

### Page Type Detection
- **React Pages**: URLs include `/client/` prefix (e.g., `/client/admin/compound-management`)
- **Blazor Pages**: URLs use root paths (e.g., `/Manifests`, `/receiving/manifests`)
- **Embedded Display**: Blazor pages load in iframe with `?embedded=true` parameter
### 5. Configuration Fixed
**Issue**: JSON syntax error in `appsettings.json`
**Fix**: Removed malformed JSON fragment `"A"` from AppId configuration

## Special Characteristics
## Technical Implementation Details

### Hard Deletion Support
Unlike most LIMS entities, NavMenuItems support permanent deletion:
- **New Items**: Items with temporary negative IDs can be removed from UI
- **Existing Items**: Can be permanently deleted from database
- **Exception**: Most other LIMS entities only support soft deletion (active/inactive flag)
- **Rationale**: Navigation items don't have complex referential dependencies
### EditableRow Component Structure:
```typescript
const EditableRow = (props: any) => {
  // Extract record and editing state
  const rowKeyValue = otherProps['data-row-key'];
  const record = data.find(item => item[rowKey]?.toString() === rowKeyValue?.toString());
  const isEditingRow = record ? isEditing(record) : false;
  
### Hierarchical Relationship Management
- **Navigation Properties**: Uses Entity Framework navigation properties for relationships
- **Bi-directional Consistency**: Maintains both parent→child and child→parent references
- **Recursive Processing**: Supports unlimited nesting levels
- **Transaction Integrity**: All hierarchy changes processed in single database transaction
  return (
    <>
      {/* Main row */}
      <tr className={className} {...otherProps}>
        {mainCells}
      </tr>
      {/* Additional fields row - only when editing */}
      {isEditingRow && editOnlyFields.length > 0 && (
        <tr className="edit-inline-row">
          {/* Positioned between Name and Icon columns */}
          <td colSpan={3} style={{ /* ... */ }}>
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(150px, 1fr))' }}>
              {/* Additional field form items */}
            </div>
          </td>
        </tr>
      )}
    </>
  );
};
```

### Hierarchical Ordering System
- **Scoped Ordering**: Order values are scoped within each parent level (1,2,3... per parent group)
- **Auto-Assignment**: New items automatically receive the next available order within their sibling group
- **Visual Resequencing**: Up/down arrow buttons enable easy reordering without manual number entry
- **Order Swapping**: Moving items swaps order values with adjacent siblings to maintain sequence integrity
- **Real-time Sorting**: Display automatically updates to reflect order changes at all hierarchy levels
- **Consistent Display**: All tables (main and child item tables) respect hierarchical ordering
### Form Integration:
- Uses Ant Design Form.Item components within the additional fields row
- Vertical label/field layout with `flex-direction: column`
- Real-time field change tracking with `onFieldChange` callback
- Proper validation rules and error handling

### Enhanced Reordering User Experience
- **Tooltip-Free Interface**: Arrow buttons have no tooltips to prevent interference during rapid reordering
- **Row Highlighting**: Moving items are highlighted with golden background and animated border
- **Button Focus Navigation**: Target button receives focus and blue highlight after move
- **Visual Continuity**: Easy to see which item moved and where to click next for continued reordering
- **Scroll Management**: Target buttons automatically scroll into view when moved off-screen
- **Click-Click-Click Workflow**: Optimized for rapid sequential reordering without interruption
- **Accessibility Support**: ARIA labels provide screen reader support without visual interference
### State Management Flow:
1. **Click Detection**: EditableCell detects click and calls `onCellClick`
2. **Edit State**: `handleCellClick` updates `editingKeys` Set
3. **Row Rendering**: `EditableRow` checks `isEditing(record)` for additional fields
4. **Form Updates**: Field changes trigger `onFieldChange` for tracking
5. **Save/Cancel**: Traditional save/cancel operations work with all fields

## Usage Guidelines

### Adding New Pages to Navigation
### 1. CSS Specificity Issues
**Problem**: Ant Design table styles overriding custom border styles
**Solution**: Multiple high-specificity selectors with `!important` declarations

#### For React Pages:
1. Create the React component and route in App.tsx
2. Add NavMenuItem with URL starting with `/client/`
3. Set appropriate parent, order, and menu key
4. Configure page title for display above content
### 2. Submenu Expansion Order
**Problem**: Additional fields row appearing above submenu expansions
**Discussion**: Considered cell merging approach but reverted to separate row for simplicity

### 3. Lab Context Integration
**Problem**: Hardcoded lab IDs causing 500 errors
**Solution**: Proper authentication context integration with `getEffectiveLabId()`

### Best Practices
- **Logical Grouping**: Use parent-child relationships to create logical menu sections
- **Hierarchical Ordering**: Order values automatically reset within each parent group - use up/down arrows for resequencing
- **Rapid Reordering**: Use tooltip-free arrow buttons for click-click-click workflow when repositioning multiple items
- **Visual Feedback**: Watch for golden row highlighting and blue button focus to track moves
- **Descriptive Names**: Use clear, concise names that indicate page purpose
- **Unique Slugs**: Ensure slugs are URL-friendly and unique within the laboratory
- **Page Titles**: Provide descriptive page titles for user orientation
- **Order Management**: Let the system auto-assign order values for new items, then use arrow buttons to reposition as needed
### 4. Form Field Layout
**Problem**: Side-by-side layout cramped in narrow columns
**Solution**: Vertical label/field stacking with responsive grid

## API Endpoints
## Future Considerations

### Fetch Navigation Items
```
GET /api/admin/FetchNavMenuItemRss/{labId}
```
Returns complete hierarchical structure of navigation items for the specified laboratory.
1. **Performance**: Consider virtualization for large menu structures
2. **Accessibility**: Add proper ARIA labels and keyboard navigation
3. **Validation**: Enhanced real-time validation feedback
4. **Drag & Drop**: Reordering functionality for menu items
5. **Bulk Operations**: Multi-select operations for batch updates

### Update Navigation Items
```
PUT /api/admin/UpsertNavMenuItemRss/{labId}
```
Accepts complete object graph with all changes. Server processes to determine creates, updates, and deletes.
## Files Modified/Created

## Security Considerations
### Core Components:
- `src/sections/shared/components/EditableTable.tsx` - Enhanced editable table
- `src/sections/shared/components/EditableCell.tsx` - Click-to-edit cell component

### Laboratory Isolation
- All navigation items scoped by `LabId`
- Users can only manage navigation for their authorized laboratories
- Cross-laboratory access prevented at API level
### Navigation Management:
- `src/sections/admin/basicTables/NavMenuItemManagement.tsx` - Main component
- `src/sections/admin/basicTables/NavMenuItemManagement.css` - Enhanced styling

### Validation Security
- Server-side validation prevents malicious data
- Circular reference detection prevents infinite loops
- Length constraints prevent database overflow attacks
- Required field validation ensures data integrity
### Configuration:
- `NCLims.App/appsettings.json` - Fixed JSON syntax error

## Future Considerations
## Usage Example

### Extensibility
The navigation system is designed to accommodate:
- Additional menu types beyond MainNavMenu
- Custom page rendering logic via special processing methods
- Integration with external systems via special processing arguments
- Role-based navigation filtering (future enhancement)
```tsx
<EditableTable
  columns={mainColumns}
  dataSource={navMenuItems}
  rowKey="navMenuItemId"
  editOnFocus={true}
  showEditButton={false}
  showSaveButton={false}
  onFieldChange={handleFieldChange}
  editOnlyFields={additionalFields}
  // ... other props
/>
```

### Maintenance
- Navigation changes take effect immediately upon save
- No application restart required for navigation updates
- Changes are automatically propagated to all active user sessions
- Audit trail maintained through BaseModel inheritance
This implementation provides a sophisticated, user-friendly interface for managing navigation menu items with immediate visual feedback and seamless editing experience.