# Improved Validation Strategy for Tables and Tabs

## Problem Statement
The current validation in pages with tables and tabs (like PrepBatchSopManagement) has poor UX:
- Generic error messages don't indicate WHERE errors are
- No visual indicators on fields with errors
- Errors in non-visible tabs are hidden
- Table row errors are not highlighted
- No way to navigate to specific errors

## Solution Architecture

### 1. ValidationContext
Central state management for validation errors across components.

**Features:**
- Track errors by field, row, and tab
- Maintain error counts per tab
- Support error severity levels (error/warning)
- Provide hooks for error management

### 2. ValidatedEditableTable
Enhanced table with inline validation display.

**Features:**
- Red underline on fields with errors
- Error tooltips on hover
- Row highlighting for records with errors
- Error badge in actions column
- Validation on save with specific field messages

### 3. ValidatedTabs
Tab component with error badges.

**Features:**
- Badge count shows errors per tab
- Visual indicator helps users find problems
- Integrates with ValidationContext

### 4. ValidationSummary
Comprehensive error listing component.

**Features:**
- List all errors grouped by tab
- Click-to-navigate to specific errors
- Floating or inline display modes
- Clear all errors option
- Collapsible for space saving

### 5. useFormValidation Hook
Simplifies form validation integration.

**Features:**
- Automatic error context management
- Success/error callbacks
- Field-level validation
- Tab-specific error clearing

## Implementation Guide

### Step 1: Wrap Page with ValidationProvider

```tsx
import { ValidationProvider } from '../../shared/contexts/ValidationContext';

const MyPage = () => {
  return (
    <ValidationProvider>
      <MyPageContent />
    </ValidationProvider>
  );
};
```

### Step 2: Replace EditableTable with ValidatedEditableTable

```tsx
import ValidatedEditableTable from '../../shared/components/ValidatedEditableTable';

<ValidatedEditableTable
  columns={columns}
  dataSource={data}
  onSave={handleSave}
  validationTab="samples"  // Tab name for error grouping
  // ... other props
/>
```

### Step 3: Replace Tabs with ValidatedTabs

```tsx
import ValidatedTabs from '../../shared/components/ValidatedTabs';

<ValidatedTabs
  items={[
    {
      key: 'basic',
      tab: 'Basic Info',
      icon: <SettingOutlined />,
      children: <BasicInfoTab />
    },
    // ... other tabs
  ]}
/>
```

### Step 4: Add ValidationSummary

```tsx
import ValidationSummary from '../../shared/components/ValidationSummary';

// Inline summary at top of page
<ValidationSummary
  onNavigateToError={handleNavigateToError}
  defaultExpanded={false}
/>

// Floating summary in corner
<ValidationSummary
  floating
  onNavigateToError={(error) => {
    if (error.tab) setActiveTab(error.tab);
  }}
/>
```

### Step 5: Use Form Validation Hook

```tsx
import { useFormValidation } from '../../shared/hooks/useFormValidation';

const { validateAndSubmit } = useFormValidation({
  form,
  tab: 'basic',
});

const handleSave = async () => {
  await validateAndSubmit(async () => {
    // Your save logic here
    await saveData(formData);
  }, {
    showSuccessMessage: 'Saved successfully',
    showErrorMessage: 'Please fix validation errors',
  });
};
```

## Migration Path

### Phase 1: New Pages
- Use new components for all new admin pages
- Include ValidationProvider wrapper
- Use ValidatedEditableTable and ValidatedTabs

### Phase 2: High-Priority Pages
Convert complex pages with multiple tabs/tables:
- PrepBatchSopManagement
- AnalyticalBatchSopManagement  
- LabAssetManagement
- ClientManagement

### Phase 3: Simple Pages
Convert simpler single-table pages:
- BasicTables pages
- Single-tab configuration pages

## Best Practices

1. **Always provide tab names** when using validation in multi-tab interfaces
2. **Use row keys** for table validation to identify specific rows
3. **Clear errors** when switching contexts or canceling edits
4. **Provide navigation** callbacks to help users find errors
5. **Group related validations** by section/tab for better organization

## Benefits

1. **Clear Error Location**: Users know exactly where problems are
2. **Visual Indicators**: Red highlights, badges, and tooltips
3. **Easy Navigation**: Click to go to specific errors
4. **Persistent State**: Errors remain visible until fixed
5. **Better UX**: Less frustration finding and fixing validation issues