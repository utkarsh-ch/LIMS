// src/features/basicTables/basicTablesService.ts
import { apiClient } from '../../../api/config';
import { ServiceResponse } from '../../shared/types/common';

import {
  CompoundRs,
  PanelRs,
  PanelGroupRs,
  DbEnumRs,
  NavMenuItemRs,
  NeededByRs,
  TestCategoryRs,
  PotencyCategoryRs,
  CcSampleCategoryRs,
  FileParserRs,
  ItemTypeRs,
  ControlSampleSpecificationRs,
} from './types';

/**
 * Fetches all compounds
 * @returns Promise with array of CompoundRs data
 */
export const fetchCompounds = async (): Promise<CompoundRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<CompoundRs[]>>(
      `/admin/FetchCompoundRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch compounds');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching compounds:', error);
    throw error;
  }
};

/**
 * Saves changes to compounds
 * @param compounds The array of compound data to save
 * @returns Promise with the saved CompoundRs array
 */
export const upsertCompounds = async (compounds: CompoundRs[]): Promise<CompoundRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<CompoundRs[]>>(
      `/admin/UpsertCompoundRss`,
      compounds
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save compounds');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving compounds:', error);
    throw error;
  }
};

/**
 * Fetches all panels for the lab
 * @returns Promise with array of PanelRs data
 */
export const fetchPanels = async (): Promise<PanelRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<PanelRs[]>>(
      `/admin/FetchPanelRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch panels');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching panels:', error);
    throw error;
  }
};

/**
 * Saves changes to panels
 * @param panels The panels array to save
 * @returns Promise with the updated PanelRs array
 */
export const savePanels = async (panels: PanelRs[]): Promise<PanelRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<PanelRs[]>>(
      `/admin/UpsertPanelRss`,
      panels
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save panels');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving panels:', error);
    throw error;
  }
};

/**
 * Fetches all panel groups for the lab
 * @returns Promise with array of PanelGroupRs data
 */
export const fetchPanelGroups = async (): Promise<PanelGroupRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<PanelGroupRs[]>>(
      `/admin/FetchPanelGroupRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch panel groups');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching panel groups:', error);
    throw error;
  }
};

/**
 * Saves changes to panel groups
 * @param panelGroups The array of panel group data to save
 * @returns Promise with the saved PanelGroupRs array
 */
export const upsertPanelGroups = async (panelGroups: PanelGroupRs[]): Promise<PanelGroupRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<PanelGroupRs[]>>(
      `/admin/UpsertPanelGroupRss`,
      panelGroups
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save panel groups');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving panel groups:', error);
    throw error;
  }
};

/**
 * Fetches all database enums for the lab
 * @returns Promise with array of DBEnumRs data
 */
export const fetchDBEnums = async (): Promise<DbEnumRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<DbEnumRs[]>>(
      `/admin/FetchDBEnumRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch DB enums');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching DB enums:', error);
    throw error;
  }
};

/**
 * Saves changes to database enums
 * @param dbEnums The array of DB enum data to save
 * @returns Promise with the saved DBEnumRs array
 */
export const upsertDBEnums = async (dbEnums: DbEnumRs[]): Promise<DbEnumRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<DbEnumRs[]>>(
      `/admin/UpsertDBEnumRss`,
      dbEnums
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save DB enums');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving DB enums:', error);
    throw error;
  }
};

/**
 * Fetches all navigation menu items for the lab
 * @returns Promise with array of NavMenuItemRs data
 */
export const fetchNavMenuItems = async (): Promise<NavMenuItemRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<NavMenuItemRs[]>>(
      `/admin/FetchNavMenuItemRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch navigation menu items');
    }

    const data = response.data.data || [];
    return data;
  } catch (error: any) {
    throw error;
  }
};

/**
 * Saves changes to navigation menu items
 * @param navMenuItems The array of navigation menu item data to save
 * @returns Promise with the saved NavMenuItemRs array
 */
export const upsertNavMenuItems = async (
  navMenuItems: NavMenuItemRs[]
): Promise<NavMenuItemRs[]> => {
  try {
    
    const response = await apiClient.put<ServiceResponse<NavMenuItemRs[]>>(
      `/admin/UpsertNavMenuItemRss`,
      navMenuItems
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save navigation menu items');
    }

    return response.data.data;
  } catch (error: any) {
    throw error;
  }
};

/**
 * Fetches all needed by configurations for the lab
 * @returns Promise with array of NeededByRs data
 */
export const fetchNeededByConfigurations = async (): Promise<NeededByRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<NeededByRs[]>>(
      `/admin/FetchNeededByRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch needed by configurations');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching needed by configurations:', error);
    throw error;
  }
};

/**
 * Saves changes to needed by configurations
 * @param neededByConfigs The array of needed by configuration data to save
 * @returns Promise with the saved NeededByRs array
 */
export const upsertNeededByConfigurations = async (
  neededByConfigs: NeededByRs[]
): Promise<NeededByRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<NeededByRs[]>>(
      `/admin/UpsertNeededByRss`,
      neededByConfigs
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save needed by configurations');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving needed by configurations:', error);
    throw error;
  }
};

/**
 * Fetches all test categories
 * @returns Promise with array of TestCategoryRs data
 */
export const fetchTestCategories = async (): Promise<TestCategoryRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<TestCategoryRs[]>>(
      `/admin/FetchTestCategoryRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch test categories');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching test categories:', error);
    throw error;
  }
};

/**
 * Saves changes to test categories
 * @param testCategories The array of test category data to save
 * @returns Promise with the saved TestCategoryRs array
 */
export const upsertTestCategories = async (
  testCategories: TestCategoryRs[]
): Promise<TestCategoryRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<TestCategoryRs[]>>(
      `/admin/UpsertTestCategoryRss`,
      testCategories
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save test categories');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving test categories:', error);
    throw error;
  }
};

/**
 * Fetches all potency categories
 * @returns Promise with array of PotencyCategoryRs data
 */
export const fetchPotencyCategories = async (): Promise<PotencyCategoryRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<PotencyCategoryRs[]>>(
      `/admin/FetchPotencyCategoryRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch potency categories');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching potency categories:', error);
    throw error;
  }
};

/**
 * Saves changes to potency categories
 * @param potencyCategories The array of potency category data to save
 * @returns Promise with the saved PotencyCategoryRs array
 */
export const upsertPotencyCategories = async (
  potencyCategories: PotencyCategoryRs[]
): Promise<PotencyCategoryRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<PotencyCategoryRs[]>>(
      `/admin/UpsertPotencyCategoryRss`,
      potencyCategories
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save potency categories');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving potency categories:', error);
    throw error;
  }
};

/**
 * Fetches all CC sample categories
 * @returns Promise with array of CcSampleCategoryRs data
 */
export const fetchCcSampleCategories = async (): Promise<CcSampleCategoryRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<CcSampleCategoryRs[]>>(
      `/admin/FetchCcSampleCategoryRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch CC sample categories');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching CC sample categories:', error);
    throw error;
  }
};

/**
 * Saves changes to CC sample categories
 * @param ccSampleCategories The array of CC sample category data to save
 * @returns Promise with the saved CcSampleCategoryRs array
 */
export const upsertCcSampleCategories = async (
  ccSampleCategories: CcSampleCategoryRs[]
): Promise<CcSampleCategoryRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<CcSampleCategoryRs[]>>(
      `/admin/UpsertCcSampleCategoryRss`,
      ccSampleCategories
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save CC sample categories');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving CC sample categories:', error);
    throw error;
  }
};

/**
 * Fetches all file parsers
 * @returns Promise with array of FileParserRs data
 */
export const fetchFileParsers = async (): Promise<FileParserRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<FileParserRs[]>>(
      `/admin/FetchFileParserRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch file parsers');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching file parsers:', error);
    throw error;
  }
};

/**
 * Saves changes to file parsers
 * @param fileParsers The array of file parser data to save
 * @returns Promise with the saved FileParserRs array
 */
export const upsertFileParsers = async (fileParsers: FileParserRs[]): Promise<FileParserRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<FileParserRs[]>>(
      `/admin/UpsertFileParserRss`,
      fileParsers
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save file parsers');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving file parsers:', error);
    throw error;
  }
};

/**
 * Fetches all item types
 * @returns Promise with array of ItemTypeRs data
 */
export const fetchItemTypes = async (): Promise<ItemTypeRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<ItemTypeRs[]>>(
      `/admin/FetchItemTypeRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch item types');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching item types:', error);
    throw error;
  }
};

/**
 * Saves changes to item types
 * @param itemTypes The array of item type data to save
 * @returns Promise with the saved ItemTypeRs array
 */
export const upsertItemTypes = async (
  itemTypes: ItemTypeRs[]
): Promise<ItemTypeRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<ItemTypeRs[]>>(
      `/admin/UpsertItemTypeRss`,
      itemTypes
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save item types');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving item types:', error);
    throw error;
  }
};

/**
 * Fetches all control sample specifications for the lab
 * @returns Promise with array of ControlSampleSpecificationRs data
 */
export const fetchControlSampleSpecifications = async (): Promise<ControlSampleSpecificationRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<ControlSampleSpecificationRs[]>>(
      `/admin/FetchControlSampleSpecificationRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch control sample specifications');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching control sample specifications:', error);
    throw error;
  }
};

/**
 * Saves changes to control sample specifications
 * @param controlSampleSpecs The array of control sample specification data to save
 * @returns Promise with the saved ControlSampleSpecificationRs array
 */
export const upsertControlSampleSpecifications = async (
  controlSampleSpecs: ControlSampleSpecificationRs[]
): Promise<ControlSampleSpecificationRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<ControlSampleSpecificationRs[]>>(
      `/admin/UpsertControlSampleSpecificationRss`,
      controlSampleSpecs
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save control sample specifications');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving control sample specifications:', error);
    throw error;
  }
};

// Export default object with all service methods
const basicTablesService = {
  // Compound methods
  fetchCompounds,
  upsertCompounds,

  // Panel methods
  fetchPanels,
  savePanels,
  fetchPanelGroups,
  upsertPanelGroups,

  // DB Enum methods
  fetchDBEnums,
  upsertDBEnums,

  // Nav Menu methods
  fetchNavMenuItems,
  upsertNavMenuItems,

  // Needed By methods
  fetchNeededByConfigurations,
  upsertNeededByConfigurations,

  // Test Category methods
  fetchTestCategories,
  upsertTestCategories,

  // Potency Category methods
  fetchPotencyCategories,
  upsertPotencyCategories,

  // CC Sample Category methods
  fetchCcSampleCategories,
  upsertCcSampleCategories,

  // File Parser methods
  fetchFileParsers,
  upsertFileParsers,

  // Item Type methods
  fetchItemTypes,
  upsertItemTypes,

  // Control Sample Specification methods
  fetchControlSampleSpecifications,
  upsertControlSampleSpecifications,
};

export default basicTablesService;
