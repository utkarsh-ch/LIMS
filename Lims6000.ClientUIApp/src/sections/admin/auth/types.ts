// src/features/auth/types.ts

/**
 * UserLab Response
 *
 * Represents a laboratory that a user has access to.
 * This is an advanced selector - no editing capabilities.
 *
 * API Endpoints:
 * - GET: /admin/FetchUserLabRss/{labId}
 */
export interface UserLab {
  /**
   * Primary key identifier
   * @ui No display, not editable
   */
  userLabId: number;

  /**
   * User identifier
   * @ui No display, not editable
   */
  userId: number;

  /**
   * Laboratory identifier
   * @ui No display, not editable
   */
  labId: number;

  /**
   * Name of the laboratory
   * @ui Display only
   */
  labName: string;

  /**
   * State identifier
   * @ui No display, not editable
   */
  stateId: number;

  /**
   * State abbreviation (e.g., "CA", "NY")
   * @ui Display only
   */
  stateAbbreviation: string;

  /**
   * Whether this is the user's default laboratory
   * @ui Display only
   */
  isDefaultLab: boolean;
}

// Backward compatibility alias
export type UserLabRs = UserLab;

/**
 * Role with claims structure from server
 */
export interface RoleWithClaims {
  name: string;
  id: number; // Server returns integer ID, not GUID
  claims: Array<{type: string, value: string}>;
}

/**
 * User claim structure from server  
 */
export interface UserClaim {
  type: string;
  value: string;
}

/**
 * Enhanced user interface that includes laboratory access information
 */
export interface UserWithLabs {
  username: string;
  email?: string; // Added email field to match User interface
  roles: RoleWithClaims[];
  userClaims: UserClaim[];
  userLabs: UserLab[];
  defaultLab?: UserLab;
}
