# Users, Roles, and Permissions Architecture

## Overview

The LIMS6000 system implements a sophisticated security model that supports multi-laboratory operations with granular permission control. This document describes the key concepts and proper usage of the various identity and authorization components.

## Key Concepts

### UserClaims vs Permissions

**UserClaims** are specifically for **identifying** the user and should **NOT** be used for authorization:
- Purpose: Store identity attributes (who the user is)
- Examples: Employee ID, department, certifications
- Scope: User-wide, not lab-specific
- Usage: Identity information only

**Permissions** are for **authorization** (what the user can do):
- Implemented via UserLabPermission table
- Scoped to specific laboratories
- Control access to features and operations

### Three-Tier Authorization Model

1. **UserRoles (Global Roles)**
   - Table: AspNetUserRoles (standard Identity table)
   - Purpose: System-wide roles not tied to any specific lab
   - Examples: SuperAdmin, SystemMaintenance
   - Usage: For cross-lab or system-level permissions

2. **UserLabRole (Lab-Specific Roles)**
   - Table: UserLabRole
   - Purpose: Roles that apply within a specific laboratory context
   - Examples: LabManager, Analyst, Technician (in Lab A vs Lab B)
   - Features:
     - Granted by specific users with audit trail
     - Can have expiration dates
     - Unique per User-Lab-Role combination

3. **UserLabPermission (Lab-Specific Permissions)**
   - Table: UserLabPermission
   - Purpose: Granular permissions within a specific laboratory
   - Examples: CanApproveBatches, CanModifyResults
   - Features:
     - Direct permission grants outside of roles
     - Granted by specific users with audit trail
     - Can have expiration dates
     - Unique per User-Lab-Permission combination

## Implementation Details

### Database Schema

```sql
-- Lab-specific role assignments
UserLabRole:
  - UserId (FK to ApplicationUser)
  - LabId (FK to Lab)
  - RoleId (FK to ApplicationRole)
  - GrantedDate
  - GrantedByUserId
  - ExpiresDate (nullable)
  - Notes
  - UNIQUE(UserId, LabId, RoleId)

-- Lab-specific permissions
UserLabPermission:
  - UserId (FK to ApplicationUser)
  - LabId (FK to Lab)
  - PermissionName (max 50 chars)
  - GrantedDate
  - GrantedByUserId
  - ExpiresDate (nullable)
  - Notes
  - UNIQUE(UserId, LabId, PermissionName)
```

### Usage Guidelines

1. **Never use UserClaims for authorization** - They are identity attributes only
2. **Use UserRoles for system-wide permissions** - Things that apply regardless of lab context
3. **Use UserLabRole for lab-specific roles** - When users need different roles in different labs
4. **Use UserLabPermission for granular control** - Fine-grained permissions within a lab

### Example Scenarios

**Scenario 1: Multi-Lab User**
- Jane works in both Lab A and Lab B
- In Lab A: She has the "LabManager" role via UserLabRole
- In Lab B: She has the "Analyst" role via UserLabRole
- System-wide: She has no global roles

**Scenario 2: System Administrator**
- Bob is a system administrator
- Global: Has "SuperAdmin" role via UserRoles
- Lab-specific: May have no lab roles or permissions

**Scenario 3: Temporary Permission**
- Tom needs to approve batches in Lab C for 2 weeks while manager is away
- Granted "CanApproveBatches" via UserLabPermission with ExpiresDate

## Best Practices

1. **Audit Trail**: Always populate GrantedByUserId and GrantedDate for accountability
2. **Expiration**: Use ExpiresDate for temporary assignments
3. **Lab Context**: Always check permissions within the context of the current lab
4. **Principle of Least Privilege**: Grant only necessary permissions
5. **Role vs Permission**: Use roles for common permission sets, individual permissions for exceptions

## Security Considerations

- All permission checks must include lab context
- Expired permissions should be filtered in queries
- UserClaims should never be checked for authorization decisions
- Consider implementing a permission caching strategy for performance