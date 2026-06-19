# Admin Domain API Documentation

## Overview
The Admin domain handles configuration table management for the LIMS system. This includes managing laboratories, instruments, compounds, panels, and other configuration entities.

## Related Client Documentation
For the React client implementation of admin features, see:
- [Admin Client Section](../../Lims6000.ClientUIApp/src/sections/admin/CLAUDE.md) - Client-side admin implementation

## API Documentation Strategy

### Purpose
This strategy maintains API contract documentation for admin endpoints without needing to continuously reference C# backend source files. Essential documentation from C# model classes is incorporated directly into the response models and client TypeScript interfaces.

### Documentation Approach

#### 1. Embedded Documentation in Response Models
Each response model (Rs suffix) includes:
- Field validations (length constraints, required fields, unique combinations)
- UI control hints (dropdown sources, control types, display requirements)
- Relationship information (parent-child relationships between entities)
- Business rules (special processing requirements, defaults)

#### 2. TypeScript Interface Documentation
The client-side TypeScript interfaces mirror this documentation structure with:
- Comprehensive JSDoc comments for each interface
- Embedded field-level documentation
- API endpoint information
- Validation rules and constraints

### Example Documentation Pattern

```csharp
// C# Response Model
public class InstrumentTypeRs
{
    /// <summary>
    /// Primary key identifier (no display, not editable)
    /// </summary>
    public int InstrumentTypeId { get; set; }

    /// <summary>
    /// Name of the instrument type
    /// @validation Required, max length 150, must be unique
    /// @ui Standard text input
    /// </summary>
    public string Name { get; set; }
    
    // ... additional properties
}
```

Corresponding TypeScript:
```typescript
/**
 * InstrumentTypeRs
 * 
 * Represents an instrument type in the laboratory system.
 * 
 * API Endpoints:
 * - GET: /api/admin/FetchInstrumentTypeRss/{labId}
 * - PUT: /api/admin/UpsertInstrumentTypeRss/{labId}
 */
export interface InstrumentTypeRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  instrumentTypeId: number;

  /**
   * Name of the instrument type
   * @validation Required, max length 150, must be unique
   * @ui Standard text input
   */
  name: string | null;
  
  // ... additional properties
}
```

## Key Patterns

### 1. Fetch/Upsert Pattern
Most admin entities follow a consistent pattern:
- `Fetch[Entity]Rss` - Returns all entities for a lab/state
- `Upsert[Entity]Rss` - Updates or inserts entities (bulk operation)

### 2. Active/Inactive Management
Most configuration entities have an `active` boolean field:
- New records default to `active: true`
- Soft delete by setting `active: false`
- UI typically filters to show only active records by default

### 3. Lab Context
All admin operations are scoped to a laboratory:
- Most endpoints require `labId` parameter
- Entities include `labId` property
- Cross-lab operations are not permitted

### 4. Validation Patterns
Common validation rules:
- Unique constraints (often composite with labId)
- Required fields
- Maximum lengths
- Dropdown validations against selector values

## Benefits of This Approach

1. **Single Source of Truth**: Response models define the API contract
2. **Self-Documenting**: No need to reference separate API documentation
3. **Type Safety**: Strong typing from server to client
4. **Maintainability**: Changes to models are reflected in one place

## Maintenance Guidelines

1. When adding new admin entities:
   - Follow the Fetch/Upsert pattern
   - Include comprehensive XML documentation
   - Add corresponding TypeScript interfaces with matching documentation

2. When modifying existing entities:
   - Update both C# and TypeScript documentation
   - Ensure validation rules are synchronized
   - Update any affected selector endpoints

## Enum Data Management Strategy

### Overview
The admin domain uses a specific pattern for handling enumerations that balances type safety on the server with flexibility for the JavaScript client.

### Enum Flow Pattern

1. **Server to Client**: Enum values are sent as string representations
2. **Client to Server**: Enum values are returned as string representations
3. **Server-side Validation**: String values are validated to ensure they represent valid enum values
4. **Server-side Persistence**: String values are parsed into strongly-typed enum values before database persistence

### Implementation Details

#### 1. Response Objects Use Strings
```csharp
public class NeededByRs
{
    // Enum property represented as string
    public string? ReceivedDow { get; set; }
}
```

#### 2. Fetch Methods Convert Enums to Strings
```csharp
var ret = await query.Select(q => new NeededByRs
{
    ReceivedDow = q.ReceivedDow.ToString(),
    // Other properties...
}).ToListAsync();
```

#### 3. Validation Ensures Valid Enum Values
```csharp
RuleFor(x => x.ReceivedDow)
    .NotEmpty().WithMessage("Received Day of Week is required")
    .Must(BeValidDayOfWeek).WithMessage("Please enter a valid Day of Week");

private bool BeValidDayOfWeek(string dow)
{
    if (string.IsNullOrEmpty(dow)) return false;
    return Enum.TryParse<DayOfWeek>(dow, out _);
}
```

#### 4. Upsert Methods Parse Back to Enums
```csharp
// This will throw if response.ReceivedDow is null or invalid
neededBy.ReceivedDow = Enum.Parse<DayOfWeek>(response.ReceivedDow!);
```

### Key Principles

1. **Fail Fast Philosophy**: Invalid enum values trigger explicit exceptions rather than silent failures
2. **Comprehensive Validation**: All enum fields are validated before persistence
3. **Clean API Contract**: String representations make the API more accessible to JavaScript clients

### Admin Selectors
The AdminSelectors class provides dropdown options for all enum types:
```csharp
public class AdminSelectors
{
    public List<DropDownItem> DayOfWeeks { get; set; }
    public List<DropDownItem> PanelTypes { get; set; }
    // ... other enum selectors
}
```

### Benefits
- Type safety maintained on server
- Client flexibility with string values
- Data integrity through validation
- Better user experience with readable values
- Explicit error handling

### Guidelines for New Enums
1. Define enums in the Models project
2. Use string representation in response classes
3. Add validation in the validator class
4. Parse back to enum type in upsert methods
5. Add corresponding selector to AdminSelectors
6. Use null-forgiving operator (!) when parsing to signal validated values

## Foreign Key and Enum Property Standards

### Overview
Response objects follow specific patterns for foreign keys and enums to ensure consistency between the API contract and UI implementation.

### Foreign Key Properties in Response Objects

Foreign key properties follow different patterns based on their purpose and editability:

#### Non-Editable/Non-Displayed Foreign Keys
Foreign keys used for context and upsert operations but not displayed or editable:
- **Type**: Use `int` (non-nullable integer)
- **Annotation**: Comment as "no display, not editable" or similar
- **Purpose**: Maintain context for proper upsert operations (e.g., LabId)

```csharp
public class SampleRs
{
    /// <summary>
    /// Lab identifier (no display, not editable)
    /// </summary>
    public int LabId { get; set; }
}
```

#### Editable Foreign Keys  
Foreign keys that will be bound to dropdown controls for user selection:
- **Type**: Use `int?` (nullable integer)
- **Annotation**: Include a comment specifying which AdminSelector should be used for dropdown choices
- **Purpose**: User selection via dropdown controls

```csharp
public class SampleRs
{
    /// <summary>
    /// Reference to the client that owns this sample
    /// @ui AdminSelectors.Clients dropdown
    /// </summary>
    public int? ClientId { get; set; }
    
    /// <summary>
    /// Reference to the sample type for preparation guidance
    /// @ui AdminSelectors.SampleTypes dropdown
    /// </summary>
    public int? SampleTypeId { get; set; }
}
```

### Enum Properties in Response Objects

All enum properties in editable response objects should follow these rules:

1. **Type**: Use `string?` (nullable string) for all enum properties
2. **Annotation**: Include a comment specifying which AdminSelector should be used for dropdown choices
3. **Purpose**: User selection via dropdown with string-to-enum conversion

#### Example:
```csharp
public class NeededByRs
{
    /// <summary>
    /// Day of week when samples are received
    /// @ui AdminSelectors.DayOfWeeks dropdown
    /// </summary>
    public string? ReceivedDow { get; set; }
    
    /// <summary>
    /// Type of panel for testing requirements
    /// @ui AdminSelectors.PanelTypes dropdown
    /// </summary>
    public string? PanelType { get; set; }
}
```

### Implementation Requirements

#### Fetch Methods
- **Non-Editable Foreign Keys**: Include the foreign key value as int
- **Editable Foreign Keys**: Include the foreign key value as int?
- **Enums**: Convert enum values to strings using `.ToString()`

```csharp
var ret = await query.Select(q => new SampleRs
{
    LabId = q.LabId,  // int - non-editable, for context
    ClientId = q.ClientId,  // int? - editable with dropdown
    ReceivedDow = q.ReceivedDow.ToString(),  // enum to string
}).ToListAsync();
```

#### Validation
- **Editable Foreign Keys**: Validate that the ID exists in the referenced table
- **Enums**: Validate that the string represents a valid enum value
- **Non-Editable Foreign Keys**: Typically validated at the service level for context

```csharp
RuleFor(x => x.ClientId)
    .Must(BeValidClientId).WithMessage("Please select a valid Client");

RuleFor(x => x.ReceivedDow)
    .Must(BeValidDayOfWeek).WithMessage("Please enter a valid Day of Week");
```

#### Upsert Methods
- **Non-Editable Foreign Keys**: Assign the int value directly to maintain context
- **Editable Foreign Keys**: Assign the int? value directly to the entity property
- **Enums**: Parse the string back to the enum type using `Enum.Parse<T>`

```csharp
entity.LabId = response.LabId;  // int assignment for context
entity.ClientId = response.ClientId;  // int? assignment
entity.ReceivedDow = Enum.Parse<DayOfWeek>(response.ReceivedDow!);  // string to enum
```

### Benefits of This Standardization

1. **Clear Intent**: Distinction between context, editable, and enum properties
2. **Context Preservation**: Non-displayed foreign keys maintain necessary context for upserts
3. **UI Integration**: Clear mapping to AdminSelector dropdown sources for editable fields
4. **Type Safety**: Proper validation ensures data integrity
5. **Consistency**: All response objects follow the same pattern
6. **Maintainability**: Standardized approach simplifies code maintenance
7. **Documentation**: Self-documenting through consistent annotations

## Active/Inactive Management Pattern

### Overview
The admin domain implements a consistent soft-deletion approach using an "Active" flag rather than permanently deleting records that may be referenced elsewhere in the system.

### Key Concepts

1. **Active Flag**
   - All major entity types include an optional `active` property (boolean)
   - Records with `active=true` or undefined are considered active
   - Records with `active=false` are considered inactive

2. **Default Behavior**
   - New records are created with `active=true`
   - Only active records are shown by default in UI
   - Inactive records can be optionally displayed

3. **Deletion Rules**
   - Only newly created records with temporary IDs (negative values) can be truly deleted
   - Existing persisted records can only be marked as inactive
   - This preserves referential integrity

### Implementation in Response Models

```csharp
public class InstrumentTypeRs
{
    // ... other properties
    
    /// <summary>
    /// Whether the instrument type is active
    /// @default true (for new records)
    /// </summary>
    public bool Active { get; set; }
}
```

### Fetch Methods Include All Records
```csharp
// Fetch methods return both active and inactive records
var ret = await query.Select(q => new InstrumentTypeRs
{
    Active = q.Active,
    // ... other properties
}).ToListAsync();
```

### Upsert Methods Handle Active Flag
```csharp
public static async Task<InstrumentType> UpsertFromResponse(
    InstrumentTypeRs response,
    List<InstrumentType> existingTypes,
    NCLimsContext context)
{
    // ... find or create entity
    
    instrumentType.Active = response.Active;
    
    // ... other property assignments
}
```

### Client-Side Filtering Pattern
The React client implements filtering:
```typescript
// Filter records based on active status
const filteredRecords = showInactive
  ? records
  : records.filter(record => record.active !== false);
```

### Benefits
- **Data Integrity**: Referenced records are never truly deleted
- **Audit Trail**: Historical data is preserved
- **Reversibility**: Inactive records can be reactivated
- **Flexibility**: Users can view historical/inactive data when needed

### Guidelines
1. All admin entities should include the `active` property
2. Default new records to `active: true`
3. Never hard-delete persisted records
4. Always return all records from fetch methods (let client filter)
5. Include active status in all upsert operations
6. Document the active flag behavior in response model comments

## Handling Hierarchical Relationships

### Overview
Many admin entities have parent-child relationships (e.g., navigation menus, item types with categories). Special care is needed to properly persist these relationships, especially when creating new items at multiple hierarchy levels in a single operation.

### Core Principles

1. **Use Navigation Properties**: Work with Entity Framework navigation properties, not foreign key IDs
2. **Build Complete Object Graphs**: Create the entire hierarchy in memory before saving
3. **Bi-directional Consistency**: Set both sides of relationships (`parent.Children.Add(child)` and `child.Parent = parent`)
4. **Single Transaction**: One SaveChanges call for all updates

### Implementation Pattern

```csharp
public static async Task<NavMenuItem> UpsertFromResponse(
    NavMenuItemRs response,
    List<NavMenuItem> existingItems,
    NCLimsContext context)
{
    // Create or find the entity
    NavMenuItem entity;
    if (response.NavMenuItemId <= 0)
    {
        // New entity
        entity = new NavMenuItem();
        context.NavMenuItem.Add(entity);
    }
    else
    {
        // Existing entity
        entity = existingItems.SingleOrDefault(e => e.Id == response.NavMenuItemId)
            ?? throw new KeyNotFoundException($"NavMenuItem {response.NavMenuItemId} not found");
    }

    // Update properties
    entity.Name = response.Name;
    entity.Slug = response.Slug;
    // ... other properties

    // Process child items
    if (response.ChildItems != null && response.ChildItems.Any())
    {
        entity.ChildNavMenuItems ??= new List<NavMenuItem>();

        foreach (var childResponse in response.ChildItems)
        {
            var childEntity = await UpsertFromResponse(childResponse, existingItems, context);
            
            // Set up parent-child relationship
            childEntity.ParentNavMenuItem = entity;
            if (!entity.ChildNavMenuItems.Contains(childEntity))
            {
                entity.ChildNavMenuItems.Add(childEntity);
            }
        }
    }

    return entity;
}
```

### Key Benefits

- **Referential Integrity**: Parent-child relationships are correctly maintained
- **Handles Temporary IDs**: New entities with negative IDs work correctly
- **Transaction Atomicity**: All changes succeed or fail together
- **Simplified Code**: Following EF patterns makes code cleaner

### Anti-patterns to Avoid

1. **Multiple SaveChanges**: Don't save to get real IDs mid-process
2. **ID Mapping Logic**: Avoid complex temporary-to-real ID mappings
3. **Direct FK Manipulation**: Let EF handle foreign keys through navigation properties

### Common Hierarchical Entities in Admin

- **NavMenuItem**: Navigation menu with nested submenus
- **ItemType/ItemCategory**: Item types contain categories
- **FileParser/FileParserField**: Parsers contain field definitions
- **Any entity with parent-child relationships**

### Guidelines

1. Always use navigation properties for relationships
2. Build complete object graphs before saving
3. Ensure bi-directional relationship consistency
4. Handle both new (negative ID) and existing entities
5. Use recursive patterns for multi-level hierarchies
6. Include proper null checks and initialization of collections

## LIMS Admin Data Management Strategy

### Overview
The admin domain follows a comprehensive data management strategy for configuration data that consists of complex object graphs with parent-child relationships.

### Core Principles

1. **Aggregate Root Pattern**: Each major entity type has an aggregate root that encapsulates fetch, validate, and upsert behavior
2. **Complete Object Graphs**: Work with entire object graphs rather than individual entities
3. **Active/Inactive Instead of Deletion**: Records are soft-deleted via the active flag (with rare exceptions)
4. **Client-Side Temporary IDs**: New records use negative IDs until saved
5. **Laboratory Context Security**: All data is isolated by laboratory through LabId

### Data Flow Pattern

#### Fetching Data
```csharp
// Service method calls static fetch on response class
var response = await InstrumentTypeRs.FetchInstrumentTypes(query);
```

#### Saving Data
```csharp
// 1. Validate the response
var validationResult = InstrumentTypeRs.Validate(submittedResponse, labId);
if (!validationResult.IsValid) return ValidationError(validationResult);

// 2. Load existing models
var existingModels = await context.InstrumentTypes
    .Include(it => it.Instruments)
    .Where(it => it.LabId == labId)
    .ToListAsync();

// 3. Upsert the data
await InstrumentTypeRs.UpsertFromResponse(submittedResponse, existingModels, context);

// 4. Save all changes in one transaction
await context.SaveChanges();
```

### Complete Response Class Pattern
```csharp
public class InstrumentTypeRs
{
    // Properties
    public int InstrumentTypeId { get; set; }
    public string Name { get; set; }
    public bool Active { get; set; } = true;
    public int LabId { get; set; }
    public List<InstrumentRs> InstrumentRss { get; set; } = new();

    // Static fetch method
    public static async Task<List<InstrumentTypeRs>> FetchInstrumentTypes(
        IQueryable<InstrumentType> query)
    {
        return await query.Select(it => new InstrumentTypeRs
        {
            InstrumentTypeId = it.Id,
            Name = it.Name,
            Active = it.Active,
            LabId = it.LabId,
            InstrumentRss = it.Instruments.Select(/*...*/).ToList()
        }).ToListAsync();
    }

    // Static validation method
    public static ValidationResult Validate(InstrumentTypeRs response, int labId)
    {
        var validator = new InstrumentTypeRsValidator(labId);
        return validator.Validate(response);
    }

    // Static upsert method
    public static async Task UpsertFromResponse(
        InstrumentTypeRs response,
        List<InstrumentType> existingTypes,
        NCLimsContext context)
    {
        // Handle new vs existing
        // Update properties
        // Process child collections recursively
    }
}
```

### Security Context

#### Laboratory Isolation
- All configuration data scoped by LabId
- Validation ensures correct lab context
- Prevents cross-laboratory data access

#### State Context
- Labs exist within US states with specific regulations
- State context (StateId) is equally important
- User operates within both Lab and State context

### Key Benefits

1. **Data Consistency**: Complete object graphs ensure referential integrity
2. **Simplified API**: One GET and one PUT per entity type
3. **Atomic Updates**: All changes in single transaction
4. **Maintainable Structure**: Each response type encapsulates its operations
5. **Audit Trail**: Soft deletes preserve history
6. **Security**: Clear laboratory boundaries

### Implementation Guidelines

1. Response classes mirror domain models with DTO optimizations
2. Use static methods for fetch, validate, and upsert operations
3. Validate lab context in all operations
4. Process child collections recursively
5. Handle new (negative ID) and existing entities
6. Single SaveChanges() for transaction integrity
7. Pass parent objects to maintain relationships