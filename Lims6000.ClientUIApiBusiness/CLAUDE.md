# Lims6000 Client UI API Business Layer

## Overview
This project contains the business logic and response models for the LIMS6000 client UI API endpoints. It serves as the bridge between the React client and the core LIMS business logic.

## Related Client Documentation
For the React client that consumes these APIs, see:
- [React Client](../Lims6000.ClientUIApp/CLAUDE.md) - Client application documentation

## Project Structure
- **Admin/**: Admin-specific services and endpoints for configuration table management
- **ServiceResponse.cs**: Standard API response wrapper
- **ValidationError.cs & ValidationResult.cs**: Validation infrastructure

## Cross-Cutting Concerns

### User Login and Lab Context Workflow

The LIMS system supports multi-lab operations where users can have access to multiple laboratories. The lab context is a critical aspect of the system that affects all API operations.

#### Key Workflow:

1. **Login** → User authenticates and labs are fetched automatically
2. **Context Establishment** → Default lab becomes current context
3. **Lab Switching** → Users can switch between available labs via the LabSelector
4. **API Calls** → All subsequent API calls automatically use the current lab context
5. **Context Validation** → Services validate context before making API calls

#### Implementation Details:

- Lab context is maintained on the client side
- Most API endpoints require a `labId` parameter
- The client automatically includes the current lab context in API calls
- Services should validate that the user has access to the requested lab

#### Security Considerations:

- Lab access is controlled server-side
- Users can only access labs they are authorized for
- Lab context switching requires re-validation of permissions

## API Response Pattern

All API responses use the `ServiceResponse<T>` wrapper:
```csharp
public class ServiceResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public List<ValidationError> ValidationErrors { get; set; }
}
```

## Adding New Domains

When adding new domain APIs (beyond Admin):
1. Create a new folder for the domain (e.g., `Samples/`, `Batches/`)
2. Follow the existing pattern of Service classes and Response models
3. Ensure all endpoints respect lab context
4. Use the standard ServiceResponse wrapper