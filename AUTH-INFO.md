# LIMS 6000 - Authentication Architecture Documentation

## Overview
LIMS 6000 implements a **dual JWT authentication** strategy to support two distinct user types:
1. **Lab Users** (Internal staff using Lims6000.ClientUIApp)
2. **Client Portal Users** (External customers using Lims6000.CustomerPortalUIApp)

## Authentication Architecture Comparison

| Aspect | Lab Users | Client Portal Users |
|--------|-----------|---------------------|
| **User Type** | Internal staff (scientists, technicians) | External customers (cannabis businesses) |
| **Frontend App** | Lims6000.ClientUIApp | Lims6000.CustomerPortalUIApp |
| **Auth Scheme** | `JwtBearerDefaults.AuthenticationScheme` | `ClientJwtBearer` |
| **API Endpoints** | `/api/auth/*` | `/api/client-auth/*` |
| **User Model** | `ApplicationUser` (ASP.NET Identity) | `ClientUser` |
| **Role Model** | `ApplicationRole` | `ClientRole` |
| **Multi-tenancy** | Yes (multiple labs) | No (single client) |
| **Context Headers** | `X-Lab-Id`, `X-State-Id` | `X-Client-Id` |

## Client Portal Authentication Implementation

### Database Schema

```sql
-- Client Users Table
ClientUsers
├── Id (PK, int)
├── Email (string, 150, required)
├── FirstName (string, 150, required)
├── LastName (string, 150, required)
├── PasswordHash (string, required)
├── RefreshToken (string, nullable)
├── RefreshTokenExpiry (datetime, nullable)
├── ClientId (FK -> Clients, required)
├── IsActive (bool, default: true)
├── EmailConfirmed (bool, default: false)
├── LastLoginDate (datetime, nullable)
├── PasswordResetToken (string, nullable)
├── PasswordResetTokenExpiry (datetime, nullable)
├── EmailVerificationToken (string, nullable)
├── EmailVerificationTokenExpiry (datetime, nullable)
├── FailedLoginAttempts (int, default: 0)
├── LockoutEndDate (datetime, nullable)
├── Active (bool, from BaseModel)
└── Deleted (bool, from BaseModel)

-- Client Roles Table
ClientRoles
├── Id (PK, int)
├── Name (string, 100, required)
├── Description (string, 250, nullable)
├── Active (bool, from BaseModel)
└── Deleted (bool, from BaseModel)

-- Many-to-Many Junction Table
ClientUserRoles
├── Id (PK, int)
├── ClientUserId (FK -> ClientUsers)
├── ClientRoleId (FK -> ClientRoles)
├── Active (bool, from BaseModel)
└── Deleted (bool, from BaseModel)
```

### API Endpoints

#### Base URL: `/api/client-auth`

| Method | Endpoint | Description | Authentication | Request Body | Response |
|--------|----------|-------------|----------------|--------------|----------|
| POST | `/login` | User login | None | `ClientLoginRequest` | `ClientAuthResponse` |
| POST | `/refresh` | Refresh token | None | `RefreshTokenRequest` | `TokenRefreshResponse` |
| GET | `/me` | Get current user | Bearer token | None | `ClientUserDto` |
| POST | `/validate-token` | Validate token | Bearer token | None | `{ valid: true }` |
| POST | `/register` | Register user | None | `ClientRegisterRequest` | Success message |
| POST | `/confirm-email` | Confirm email | None | `ConfirmEmailRequest` | Success message |
| POST | `/forgot-password` | Request reset | None | `ForgotPasswordRequest` | Success message |
| POST | `/reset-password` | Reset password | None | `ResetPasswordRequest` | Success message |
| POST | `/change-password` | Change password | Bearer token | `ChangePasswordRequest` | Success message |

### Request/Response Models

#### Request Models (Location: `Lims6000.ClientUIApiBusiness/ClientAuth/Requests/`)

```csharp
// ClientLoginRequest.cs
{
    Email: string (required, email format)
    Password: string (required)
}

// RefreshTokenRequest.cs
{
    RefreshToken: string (required)
}

// ClientRegisterRequest.cs
{
    Email: string (required, email format)
    Password: string (required, min 8 chars)
    FirstName: string (required, max 150)
    LastName: string (required, max 150)
    ClientId: int (required)
}

// ChangePasswordRequest.cs
{
    CurrentPassword: string (required)
    NewPassword: string (required, min 8 chars)
}
```

#### Response Models (Location: `Lims6000.ClientUIApiBusiness/ClientAuth/Responses/`)

```csharp
// ClientAuthResponse.cs
{
    Token: string
    RefreshToken: string
    User: ClientUserDto
    ExpiresAt: DateTime
}

// ClientUserDto.cs
{
    Id: int
    Email: string
    FirstName: string
    LastName: string
    ClientId: int
    ClientName: string
    Roles: string[]
    IsActive: bool
    EmailConfirmed: bool
    LastLoginDate: DateTime?
}

// TokenRefreshResponse.cs
{
    Token: string
    RefreshToken: string
    ExpiresAt: DateTime
}
```

### Security Features

#### Password Security
- **Algorithm**: SHA256 with salt
- **Salt Generation**: 32-byte random salt per password
- **Storage Format**: `{salt}:{hash}`
- **Minimum Length**: 8 characters
- **Reset Token Expiry**: 24 hours

#### Account Protection
- **Max Failed Attempts**: 5
- **Lockout Duration**: 30 minutes
- **Email Verification**: Required for login
- **Token Expiry**: 7 days for email verification

#### JWT Token Configuration
- **Access Token Expiry**: 1 hour
- **Refresh Token Expiry**: 7 days
- **Refresh Token Rotation**: New refresh token on each refresh
- **Claims Included**: ClientUserId, ClientId, Email, Name, Roles

### Configuration Setup

#### 1. Add to `appsettings.json`:

```json
{
  "ClientJwt": {
    "Key": "B3nF8jK2pL9vQ5wE7tY2uI4oP6aS0dF8gH1jK3mN5bV7cX9zR2qW4eT6yU8iO0pB",
    "Issuer": "NCLims-CustomerPortal",
    "Audience": "NCLims-CustomerPortal-Client"
  }
}
```

#### 2. Service Registration in `Startup.cs`:

```csharp
// In ConfigureServices method:

// Register Client User Service
services.AddScoped<IClientUserService, ClientUserService>();

// Configure dual JWT authentication
services.AddAuthentication()
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options => {
        // Existing lab user JWT configuration
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Configuration["Jwt:Issuer"],
            ValidAudience = Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]))
        };
    })
    .AddJwtBearer("ClientJwtBearer", options => {
        // New client user JWT configuration
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Configuration["ClientJwt:Issuer"],
            ValidAudience = Configuration["ClientJwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Configuration["ClientJwt:Key"]))
        };
    });
```

### Database Setup

#### 1. Create Migration:

```bash
# From the NCLims.Data project directory
dotnet ef migrations add AddClientUserAuthentication -c NCLimsContext -s ../NCLims.App

# Or from solution root
dotnet ef migrations add AddClientUserAuthentication -c NCLimsContext -p NCLims.Data -s NCLims.App
```

#### 2. Update Database:

```bash
dotnet ef database update -c NCLimsContext -s ../NCLims.App
```

#### 3. Seed Default Roles:

```sql
-- Add to migration or run directly
INSERT INTO ClientRoles (Name, Description, Active, Deleted) VALUES
('ClientAdmin', 'Full access to client portal features', 1, 0),
('ClientUser', 'Standard client portal access', 1, 0),
('ClientViewer', 'Read-only access to client portal', 1, 0);
```

### Testing with Postman/curl

#### 1. Register a New User:

```bash
curl -X POST https://localhost:5001/api/client-auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePass123!",
    "firstName": "John",
    "lastName": "Doe",
    "clientId": 1
  }'
```

#### 2. Login:

```bash
curl -X POST https://localhost:5001/api/client-auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePass123!"
  }'
```

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "d2F0Y2hlZCBhIGJlYXIgaW4gdGhlIHdvb2Rz...",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "clientId": 1,
    "clientName": "Example Cannabis Co",
    "roles": ["ClientUser"],
    "isActive": true,
    "emailConfirmed": false,
    "lastLoginDate": null
  },
  "expiresAt": "2024-01-10T15:30:00Z"
}
```

#### 3. Get Current User:

```bash
curl -X GET https://localhost:5001/api/client-auth/me \
  -H "Authorization: Bearer {token}"
```

#### 4. Refresh Token:

```bash
curl -X POST https://localhost:5001/api/client-auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "{refresh_token}"
  }'
```

### Frontend Integration Guide

See `Lims6000.CustomerPortalUIApp/CLAUDE.md` for detailed frontend implementation instructions.

### Controller Usage Examples

#### Protecting Endpoints with Client Authentication:

```csharp
[ApiController]
[Route("api/client-portal")]
[Authorize(AuthenticationSchemes = "ClientJwtBearer")]
public class ClientPortalController : ControllerBase
{
    [HttpGet("samples")]
    public async Task<IActionResult> GetClientSamples()
    {
        // Get client ID from claims
        var clientId = User.FindFirst("ClientId")?.Value;
        
        // Your logic here
        return Ok(samples);
    }
}
```

#### Allowing Both Lab and Client Users:

```csharp
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme + "," + "ClientJwtBearer")]
public async Task<IActionResult> GetSharedResource()
{
    // Check which type of user
    var isLabUser = User.FindFirst("LabId") != null;
    var isClientUser = User.FindFirst("ClientId") != null;
    
    // Handle accordingly
}
```

### Troubleshooting

#### Common Issues:

1. **"Invalid token" error**
   - Check token expiration
   - Verify JWT configuration keys match
   - Ensure correct authentication scheme is specified

2. **"User not found" after login**
   - Check if ClientUser includes navigation properties
   - Verify ClientId foreign key is valid

3. **Migration fails**
   - Ensure all model properties have appropriate attributes
   - Check for circular dependencies in navigation properties

4. **Password validation fails**
   - Verify salt and hash are stored correctly
   - Check password minimum length requirements

### Security Best Practices

1. **Never store JWT keys in source control** - Use Azure Key Vault or environment variables
2. **Use HTTPS in production** - Never send tokens over HTTP
3. **Implement rate limiting** - Prevent brute force attacks
4. **Log authentication events** - Monitor for suspicious activity
5. **Regular token rotation** - Change JWT keys periodically
6. **Input validation** - Always validate and sanitize inputs
7. **Error messages** - Never expose sensitive information

### Future Enhancements

- [ ] Two-factor authentication (2FA)
- [ ] OAuth2/OpenID Connect support
- [ ] API rate limiting per client
- [ ] Comprehensive audit logging
- [ ] Configurable password complexity
- [ ] Session management
- [ ] Remember me functionality
- [ ] Social login integration