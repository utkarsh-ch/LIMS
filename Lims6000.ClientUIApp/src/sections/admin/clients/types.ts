// src/features/clients/types.ts
/**
 * Client license category
 */
export interface ClientLicenseCategory {
  /**
   * Primary Key. No display, no edit.
   */
  clientLicenseCategoryId: number;

  /**
   * @validation Uniqueness constraint(Name).
   */
  name: string;

  description?: string;

  /**
   * Set to true on new
   */
  active: boolean;
}

// Backward compatibility aliases
export type ClientLicenseCategoryRs = ClientLicenseCategory;

/**
 * Client state license
 */
export interface ClientStateLicense {
  /**
   * Primary key. No display, no edit
   */
  clientStateLicenseId: number;

  name: string;

  /**
   * @validation Uniqueness constraint(LicenseNumber)
   */
  licenseNumber: string;

  /**
   * Dropdown control. Values come from AdminSelectors.ClientLicenseTypes
   */
  clientLicenseTypeId: number;

  ccLicenseId?: number;

  /**
   * Set to true on new
   */
  active: boolean;
}

// Backward compatibility aliases
export type ClientStateLicenseRs = ClientStateLicense;

/**
 * Client license type
 */
export interface ClientLicenseType {
  /**
   * Primary Key. No display, no edit.
   */
  clientLicenseTypeId: number;

  /**
   * @validation Unique Constraint(Name, StateId).
   */
  name: string;

  description?: string;

  licenseFormat?: string;

  /**
   * No display, no edit.
   * Set to StateId from context on new()
   * @validation Unique Constraint(Name, StateId).
   */
  stateId: number;

  /**
   * Dropdown control. Value comes from AdminSelectors.ClientLicenseCategories.
   */
  clientLicenseCategoryId: number;

  /**
   * Set to true on new
   */
  active: boolean;
}

// Backward compatibility aliases
export type ClientLicenseTypeRs = ClientLicenseType;

/**
 * Client information
 */
export interface Client {
  /**
   * Primary Key. No display, no edit.
   */
  clientId: number;

  /**
   * @validation Uniqueness constraint(Name).
   */
  name: string;

  /**
   * @validation Uniqueness constraint(DbaName) if not null.
   */
  dbaName?: string;

  address1?: string;

  address2?: string;

  ccClientId?: number;

  ccPrimaryAddressId?: number;

  city?: string;

  contactFirstName?: string;

  contactLastName?: string;

  email?: string;

  phone?: string;

  /**
   * @maxLength 10
   */
  postalCode?: string;

  limsClientApiID?: string;

  limsClientApiKey?: string;

  /**
   * Set to true on new
   */
  active: boolean;

  /**
   * Client's state licenses
   */
  clientStateLicenseRss: ClientStateLicense[];
  
  /**
   * Collection of users for this client
   */
  clientUsers?: ClientUser[];
}

// Backward compatibility aliases
export type ClientRs = Client;

/**
 * Client user for customer portal access
 */
export interface ClientUser {
  /**
   * Primary key (no display, not editable)
   */
  clientUserId: number;
  
  /**
   * User email address
   * @validation Required, email format, max 256 chars, unique within client
   */
  email: string;
  
  /**
   * User's first name
   * @validation Required, max 100 chars
   */
  firstName: string;
  
  /**
   * User's last name
   * @validation Required, max 100 chars
   */
  lastName: string;
  
  /**
   * Foreign key to Client (no display, not editable)
   */
  clientId: number;
  
  /**
   * Whether user account is active
   * @default true
   */
  isActive: boolean;
  
  /**
   * Whether email has been confirmed
   */
  emailConfirmed: boolean;
  
  /**
   * Last successful login timestamp
   */
  lastLoginDate?: string;
  
  /**
   * List of role IDs assigned to user
   * @validation At least one role required
   */
  roleIds?: number[];
  
  /**
   * Temporary password for new users (display only)
   */
  temporaryPassword?: string;
}

/**
 * Client role definition
 */
export interface ClientRole {
  /**
   * Primary key
   */
  clientRoleId: number;
  
  /**
   * Role name
   */
  name: string;
  
  /**
   * Role description
   */
  description: string;
  
  /**
   * Whether role is active
   */
  active: boolean;
}
