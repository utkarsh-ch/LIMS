// Authentication Types for LIMS6000

// ============= User Types =============

/**
 * UserRs
 * Main user information from the server
 */
export interface UserRs {
  userId: number;
  userName: string | null;
  email: string | null;
  phoneNumber: string | null;
  twoFactorEnabled: boolean;
  lockoutEnd: string | null; // DateTimeOffset
  accessFailedCount: number | null;
  concurrencyStamp: string | null;
  employeeId: string;
  signature: string | null; // byte[] as base64
  firstName: string;
  lastName: string;
  userInitials: string;
  active: boolean;
  lastActivateDeactivateOn: string | null; // DateTime
  metrcUserKey: string;
  userLabRss: UserLabRs[];
  userLabRoleRss: UserLabRoleRs[];
  userLabPermissionRss: UserLabPermissionRs[];
}

/**
 * UserLabRs
 * Laboratory access for a user
 */
export interface UserLabRs {
  userLabId: number;
  userId: number;
  labId: number;
  labName: string;
  stateId: number;
  stateAbbreviation: string;
  isDefaultLab: boolean;
}

/**
 * RoleRs
 * Role information with claims
 */
export interface RoleRs {
  id: number;
  name: string;
  concurrencyStamp: string | null;
  roleClaimRss: RoleClaimRs[];
}

/**
 * RoleClaimRs
 * Claims associated with a role
 */
export interface RoleClaimRs {
  claimType: string;
  claimValue: string;
}

/**
 * UserClaimRs
 * Direct claims assigned to a user
 */
export interface UserClaimRs {
  id: number;
  userId: number | null;
  claimType: string | null;
  claimValue: string | null;
}

/**
 * UserLabRoleRs
 * Lab-specific role assignment
 */
export interface UserLabRoleRs extends RoleRs {
  labId: number | null;
  userId: number | null;
}

/**
 * UserLabPermissionRs
 * Lab-specific permission assignment
 */
export interface UserLabPermissionRs {
  id: number;
  userId: number | null;
  labId: number | null;
  permissionName: string | null;
  grantedDate: string | null; // DateTime
  expiresDate: string | null; // DateTime
}

// ============= Authentication Response Types =============

/**
 * UserAuthenticationRs
 * Response from login endpoint
 */
export interface UserAuthenticationRs {
  user: UserRs;
  globalRoles: RoleRs[];
  userClaims: UserClaimRs[];
  availableLabs: UserLabRs[];
}

/**
 * UserLabAuthorizationRs
 * Response from lab-permissions endpoint
 */
export interface UserLabAuthorizationRs {
  userId: number;
  labId: number;
  globalRoles: RoleRs[];
  labRoles: UserLabRoleRs[];
  labPermissions: UserLabPermissionRs[];
  effectivePermissions: string[];
}

/**
 * LoginResponse
 * Complete login response including JWT token
 */
export interface LoginResponse {
  token: string;
  user: UserRs;
  globalRoles: RoleRs[];
  userClaims: UserClaimRs[];
  availableLabs: UserLabRs[];
  expires: string;
}

/**
 * CurrentUserResponse
 * Response from /me endpoint
 */
export interface CurrentUserResponse {
  user: UserRs;
  globalRoles: RoleRs[];
  availableLabs: UserLabRs[];
}

// ============= Request Types =============

export interface LoginRequest {
  username: string;
  password: string;
}

// ============= Utility Types =============

/**
 * Permission constants from backend
 */
export enum Permission {
  ADD_USER = 'add_user',
  EDIT_USER = 'edit_user',
  DEACTIVATE_USER = 'deactivate_user',
  ADD_ROLE = 'add_role',
  EDIT_ROLE = 'edit_role',
  DELETE_ROLE = 'delete_role',
}

/**
 * Helper type for permission checking
 */
export interface UserPermissionContext {
  globalRoles: RoleRs[];
  labRoles: UserLabRoleRs[];
  labPermissions: UserLabPermissionRs[];
  effectivePermissions: string[];
}