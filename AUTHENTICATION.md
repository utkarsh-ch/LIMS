# LIMS 6000 Authentication Architecture

## Overview
The LIMS 6000 system implements multiple authentication strategies to support different user types and integration scenarios. This document describes the current authentication mechanisms and the proposed customer portal authentication strategy.

## Current Authentication Systems

### 1. JWT Authentication (ASP.NET Identity)
**Purpose**: Employee authentication for the React client application

**Implementation Details**:
- **Technology**: ASP.NET Core Identity with JWT Bearer tokens
- **Database**: AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, AspNetRoleClaims tables
- **Token**: JWT with 24-hour expiration, signed with HMAC SHA256
- **Endpoints**: 
  - `/api/auth/login` - User login
  - `/api/auth/me` - Get current user info
  - `/api/auth/lab-permissions/{labId}` - Get lab-specific permissions

**Authentication Flow**:
1. User submits username/password to `JwtAuthController`
2. Server validates credentials using ASP.NET Identity (`UserManager` and `SignInManager`)
3. Server calls `UserAuthorizationService` to retrieve:
   - User roles and claims
   - Available laboratories
   - Default lab assignment
4. Server generates JWT containing user ID, roles, and claims
5. Client stores token in localStorage
6. All subsequent requests include `Authorization: Bearer [token]` header
7. Lab context headers (`X-Lab-Id`, `X-State-Id`) automatically added by axios interceptor

**Multi-Lab Context**:
- Users can have access to multiple laboratories
- Each lab is associated with a specific US state (for regulatory compliance)
- Default lab automatically selected on login
- Users can switch between available labs via UI
- Lab context persisted in localStorage

**Key Components**:
- `NCLims.App/ClientUIApiControllers/JwtAuthController.cs` - Authentication endpoints
- `Lims6000.ClientUIApiBusiness/Admin/Responses/Auth/UserAuthorizationService.cs` - User authorization logic
- `Lims6000.ClientUIApp/src/sections/admin/auth/authService.ts` - Client-side auth service
- `Lims6000.ClientUIApp/src/api/client.ts` - Axios interceptor for auth headers

### 2. HMAC Authentication
**Purpose**: Service-to-service authentication for automated systems

**Use Cases**:
- Laboratory instrument data acquisition service
- Automated file uploads from analytical equipment
- Internal service applications that don't operate under a user context

**Implementation Details**:
- **Technology**: Custom HMAC authentication handler
- **Configuration**: API keys stored in memory/configuration
- **Components**: 
  - `NCLims.Utilities/HmacAuthentication/` - HMAC implementation
  - `NCLims.DataAcquisitionService/` - Example service using HMAC

**Key Features**:
- No user context required
- Suitable for automated/unattended operations
- Secure service-to-service communication

## Proposed Customer Portal Authentication

### Requirements
- External customers (cannabis testing clients) need to log in and view test results
- Support for federated authentication (social logins, enterprise SSO)
- Separate from internal employee authentication
- Scalable to thousands of customers

### Recommended Solution: Azure AD B2C with Custom Database Integration

#### Architecture
```
Customer → Azure AD B2C → Custom REST API → LIMS Database
                ↓
         JWT Token issued
                ↓
        LIMS API validates token
```

#### Implementation Strategy

**1. Azure AD B2C Configuration**:
- Use Azure AD B2C for authentication orchestration
- Configure custom policies (Identity Experience Framework)
- Support multiple authentication methods:
  - Local accounts (email/password)
  - Social providers (Google, Facebook, Microsoft)
  - Enterprise federation (SAML, OAuth2/OIDC)

**2. Custom REST API Integration**:
```csharp
// Identity validation endpoint called by Azure AD B2C
[Route("api/identity")]
[ApiController]
public class IdentityController : ControllerBase
{
    [HttpPost("validate")]
    public async Task<IActionResult> ValidateCredentials([FromBody] B2CValidationRequest request)
    {
        // Validate against CustomerAccount table
        // Return customer claims for token
    }
}
```

**3. Database Schema**:
```sql
-- Customer account table (separate from employee tables)
CREATE TABLE CustomerAccount (
    CustomerAccountId int PRIMARY KEY,
    Email nvarchar(255),
    PasswordHash nvarchar(max), -- Only for non-federated accounts
    ClientId int FK,
    FirstName nvarchar(100),
    LastName nvarchar(100),
    Active bit,
    CreatedDate datetime2,
    LastLoginDate datetime2
)

-- Customer access control
CREATE TABLE CustomerAccountAccess (
    CustomerAccountId int FK,
    ClientId int FK,
    Role nvarchar(50) -- 'Owner', 'Viewer', etc.
)
```

**4. API Authentication Configuration**:
```csharp
// Startup.cs - Multiple authentication schemes
services.AddAuthentication()
    .AddJwtBearer("Employee", options => { /* existing employee JWT */ })
    .AddJwtBearer("Customer", options => 
    {
        // Azure AD B2C token validation
        options.MetadataAddress = $"{Configuration["AzureAdB2C:Instance"]}/...";
        options.Audience = Configuration["AzureAdB2C:ClientId"];
    });

// Policy-based authorization
services.AddAuthorization(options =>
{
    options.AddPolicy("InternalUser", policy => 
        policy.AddAuthenticationSchemes("Employee"));
    
    options.AddPolicy("CustomerUser", policy => 
        policy.AddAuthenticationSchemes("Customer"));
});
```

**5. API Structure**:
```
/api/customer/auth/     -- Customer authentication endpoints
/api/customer/samples/  -- Customer sample viewing
/api/customer/coa/      -- Certificate of Analysis retrieval
/api/internal/          -- Existing internal APIs (unchanged)
```

### Benefits of This Architecture

1. **Separation of Concerns**: Customer and employee systems remain isolated
2. **Security**: Customer breaches cannot affect employee systems
3. **Scalability**: Azure AD B2C handles millions of users
4. **Federation Support**: Built-in support for enterprise SSO and social logins
5. **Data Control**: Business data remains in LIMS database
6. **Compliance**: Supports cannabis industry regulatory requirements
7. **Cost Effective**: First 50,000 monthly active users free

### Implementation Considerations

1. **Start Simple**: Use built-in user flows before custom policies
2. **Minimal Claims**: Keep JWT claims lightweight, fetch details from database as needed
3. **Migration Strategy**: Support just-in-time password migration for existing customers
4. **Testing**: Set up test identity providers early for federation scenarios
5. **Monitoring**: Implement comprehensive logging for authentication events

## Security Best Practices

1. **Token Management**:
   - Short-lived tokens (24 hours for employees)
   - Secure storage (httpOnly cookies or secure localStorage)
   - Automatic token refresh where appropriate

2. **Multi-Factor Authentication**:
   - Available through Azure AD B2C for customers
   - Consider requiring for employee accounts

3. **Audit Logging**:
   - Log all authentication attempts
   - Track lab context switches
   - Monitor for suspicious patterns

4. **Data Isolation**:
   - Strict lab-based data segregation
   - Separate customer and employee data
   - Role-based access control

## Future Considerations

1. **API Key Management**: Consider extending HMAC authentication for customer API access
2. **Single Sign-On**: Potential integration with enterprise customer systems
3. **Biometric Authentication**: For high-security lab operations
4. **Zero Trust Architecture**: Progressive enhancement of security boundaries

## Related Documentation

- [Client UI App Documentation](./Lims6000.ClientUIApp/CLAUDE.md)
- [API Business Layer Documentation](./Lims6000.ClientUIApiBusiness/CLAUDE.md)
- [Admin API Documentation](./Lims6000.ClientUIApiBusiness/Admin/CLAUDE.md)