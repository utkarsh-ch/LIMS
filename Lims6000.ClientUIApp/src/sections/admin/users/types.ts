// src/sections/admin/users/types.ts
// Type definitions for user administration

/**
 * Role definition for user administration
 * 
 * Represents a role in the Identity system for user authorization.
 * 
 * API Endpoints:
 * - GET: /api/UserAdmin/FetchRoleRss
 * - PUT: /api/UserAdmin/UpsertRoleRss
 */
export interface RoleRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  id: number;

  /**
   * Name of the role
   * @validation Required, max length 256, must be unique
   * @ui Standard text input
   */
  name: string;

  /**
   * Concurrency stamp for optimistic locking
   * @ui Hidden field
   */
  concurrencyStamp?: string;

  /**
   * Role claims (permissions) assigned to this role
   */
  roleClaimRss: RoleClaimRs[];
}

/**
 * Role claim definition for permissions assigned to roles
 * 
 * Represents a specific permission/claim assigned to a role.
 */
export interface RoleClaimRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  roleClaimId: number;

  /**
   * Role ID (foreign key, no display, not editable)
   */
  roleId: number;

  /**
   * Type of the claim (e.g., 'permission', 'capability')
   * @validation Required, max length 125
   * @ui Text input
   */
  claimType: string;

  /**
   * Value of the claim (e.g., 'CanManageUsers', 'CanApproveResults')
   * @validation Required, max length 125
   * @ui Text input
   */
  claimValue: string;
}

/**
 * User definition for user administration
 * 
 * Represents a user in the Identity system with lab-specific assignments.
 * 
 * API Endpoints:
 * - GET: /api/UserAdmin/FetchUserRss/{labId}
 * - PUT: /api/UserAdmin/UpsertUserRss/{labId}
 */
export interface UserRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  userId: number;

  /**
   * Username for login
   * @validation Required, max length 125, must be unique
   * @ui Standard text input
   */
  userName: string;

  /**
   * Email address
   * @validation Required, max length 125, must be unique, valid email
   * @ui Email input
   */
  email: string;

  /**
   * Phone number
   * @validation Max length 125
   * @ui Phone input
   */
  phoneNumber?: string;

  /**
   * Whether two-factor authentication is enabled
   * @ui Toggle switch
   */
  twoFactorEnabled: boolean;

  /**
   * Account lockout end time
   * @ui Date picker (read-only)
   */
  lockoutEnd?: Date;

  /**
   * Access failed count
   * @ui Number input (read-only)
   */
  accessFailedCount: number;

  /**
   * Concurrency stamp for optimistic locking
   * @ui Hidden field
   */
  concurrencyStamp?: string;

  /**
   * Employee ID
   * @validation Max length 50
   * @ui Text input
   */
  employeeId?: string;

  /**
   * Digital signature
   * @ui File upload
   */
  signature?: Uint8Array;

  /**
   * First name
   * @validation Required, max length 125
   * @ui Text input
   */
  firstName: string;

  /**
   * Last name
   * @validation Required, max length 125
   * @ui Text input
   */
  lastName: string;

  /**
   * User initials (unique identifier)
   * @validation Required, max length 10, must be unique
   * @ui Text input
   */
  userInitials: string;

  /**
   * Whether the user is active
   * @ui Toggle switch
   */
  active: boolean;

  /**
   * Last activation/deactivation date
   * @ui Date display (read-only)
   */
  lastActivateDeactivateOn?: Date;

  /**
   * METRC user key for state reporting
   * @validation Max length 125
   * @ui Text input
   */
  metrcUserKey?: string;

  /**
   * Laboratory assignments for this user
   */
  userLabRss: UserLabRs[];

  /**
   * Role assignments for this user
   */
  userLabRoleRss: UserLabRoleRs[];

  /**
   * Permission assignments for this user
   */
  userLabPermissionRss: UserLabPermissionRs[];

  /**
   * Global user claims
   */
  userClaims: UserClaimRs[];

  /**
   * Global user roles (from AspNetUserRoles)
   */
  userRoles: UserRoleRs[];
}

/**
 * User lab assignment definition
 * 
 * Represents a user's assignment to a specific laboratory.
 */
export interface UserLabRs {
  /**
   * Primary key identifier
   */
  userLabId: number;

  /**
   * User ID (foreign key)
   */
  userId: number;

  /**
   * Lab ID (foreign key)
   */
  labId: number;

  /**
   * Lab name (read-only display)
   */
  labName: string;

  /**
   * State ID (foreign key)
   */
  stateId: number;

  /**
   * State abbreviation (read-only display)
   */
  stateAbbreviation: string;

  /**
   * Whether this is the default lab for the user
   */
  isDefaultLab: boolean;
}

/**
 * User role assignment definition
 * 
 * Represents a user's role assignment within a specific laboratory.
 */
export interface UserLabRoleRs {
  /**
   * Primary key identifier
   */
  id: number;

  /**
   * User ID (foreign key)
   */
  userId?: number;

  /**
   * Lab ID (foreign key)
   */
  labId?: number;

  /**
   * Role ID (foreign key to AspNetRoles)
   */
  roleId?: number;

  /**
   * Role name
   */
  name: string;
}

/**
 * User permission assignment definition
 * 
 * Represents a specific permission granted to a user within a laboratory.
 * 
 * API Endpoints:
 * - GET: /api/UserAdmin/FetchUserLabPermissionRss/{labId}
 * - PUT: /api/UserAdmin/UpsertUserLabPermissionRss/{labId}
 */
export interface UserLabPermissionRs {
  /**
   * Primary key identifier
   */
  id: number;

  /**
   * User ID (foreign key)
   */
  userId?: number;

  /**
   * Lab ID (foreign key)
   */
  labId?: number;

  /**
   * Permission name
   * @validation Required, max length 150
   */
  permissionName: string;

  /**
   * Date when permission was granted
   */
  grantedDate?: Date;

  /**
   * Date when permission expires (optional)
   */
  expiresDate?: Date;
}

/**
 * User claim definition
 * 
 * Represents a global claim assigned to a user.
 */
export interface UserClaimRs {
  /**
   * Primary key identifier
   */
  id: number;

  /**
   * User ID (foreign key)
   */
  userId: number;

  /**
   * Claim type
   */
  claimType: string;

  /**
   * Claim value
   */
  claimValue: string;
}

/**
 * User role definition
 * 
 * Represents a global role assigned to a user (from AspNetUserRoles).
 */
export interface UserRoleRs {
  /**
   * User ID (foreign key)
   */
  userId: number;

  /**
   * Role ID (foreign key to AspNetRoles)
   */
  roleId: number;

  /**
   * Role name
   */
  roleName: string;
}