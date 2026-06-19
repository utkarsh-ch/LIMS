import React, { useState, useEffect, useCallback, useMemo } from 'react';
import {
  SearchOutlined,
  PlusOutlined,
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  DeleteOutlined,
  ExperimentOutlined,
  PaperClipOutlined,
} from '@ant-design/icons';
import {
  Typography,
  Spin,
  Alert,
  Input,
  Button,
  Space,
  message,
  Checkbox,
  Table,
  Modal,
  Form,
  Select,
  DatePicker,
  Popconfirm,
  Row,
  Col,
  Tag,
  Tooltip,
} from 'antd';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';

import { useUnsavedChanges } from '../../../contexts/NavigationProtectionContext';
import { AdminSelectors } from '../../shared/types/common';
import PageHeader from '../../shared/components/PageHeader';
import CardSection from '../../shared/components/CardSection';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import {
  fetchPreparedReagentLabAssets,
  upsertPreparedReagentLabAssets,
  fetchLabAssetTypes,
} from './labAssetService';
import { PreparedReagentLabAssetRs, LabAssetTypeRs } from './types';
import DocumentManagerModal from './DocumentManagerModal';
import ReagentPrepBenchSheetModal from './ReagentPrepBenchSheetModal';
import { validateNCTLIds } from './labAssetValidation';

const { Text } = Typography;

// Define interfaces for the hierarchical data structure
interface EnhancedPreparedReagentLabAsset extends PreparedReagentLabAssetRs {
  uniqueId: string;
}

interface EnhancedLabAssetType extends LabAssetTypeRs {
  preparedReagents: EnhancedPreparedReagentLabAsset[];
}

const PreparedReagentLabAssetManagement: React.FC = () => {
  const { currentLab } = useLabContext();
  const [labAssetTypes, setLabAssetTypes] = useState<EnhancedLabAssetType[]>([]);
  const [originalData, setOriginalData] = useState<EnhancedLabAssetType[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredData, setFilteredData] = useState<EnhancedLabAssetType[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Edit mode state
  const [editMode, setEditMode] = useState<boolean>(false);

  // Modal state for adding/editing assets
  const [modalVisible, setModalVisible] = useState<boolean>(false);
  const [editingAsset, setEditingAsset] = useState<EnhancedPreparedReagentLabAsset | null>(null);
  const [editingAssetTypeId, setEditingAssetTypeId] = useState<number>(0);
  const [form] = Form.useForm();

  // Document manager modal state
  const [documentModalVisible, setDocumentModalVisible] = useState<boolean>(false);
  const [documentEntityId, setDocumentEntityId] = useState<number>(0);
  const [documentEntityName, setDocumentEntityName] = useState<string>('');
  const [documentEntityType, setDocumentEntityType] = useState<'LabAssetType' | 'LabAsset'>(
    'LabAsset'
  );

  // Enhanced change detection
  const hasDataChanges = useMemo(() => {
    if (originalData.length === 0 && labAssetTypes.length === 0) return false;
    return JSON.stringify(originalData) !== JSON.stringify(labAssetTypes);
  }, [originalData, labAssetTypes]);

  const hasUnsavedChanges = useMemo(() => {
    return hasDataChanges;
  }, [hasDataChanges]);

  // Generate unique IDs for tracking
  const generateUniqueId = () => `temp_${Date.now()}_${Math.random()}`;

  // Check for validation errors to disable save button
  const hasValidationErrors = useMemo(() => {
    if (!editMode) return false;

    const allCurrentReagents = labAssetTypes.flatMap(at => at.preparedReagents);
    const validationResult = validateNCTLIds(allCurrentReagents, 'preparedReagentLabAssetId', {
      includeInactive: false,
      requireNCTLId: false, // Don't require NCTL ID for validation check
    });

    return !validationResult.isValid;
  }, [labAssetTypes, editMode]);

  // Save all changes
  const saveAllChanges = useCallback(async () => {
    if (!currentLab?.labId || !hasDataChanges) return false;

    try {
      setSaving(true);
      setError(null);

      // Only send changed and new prepared reagents
      const changedReagents: PreparedReagentLabAssetRs[] = [];

      labAssetTypes.forEach(assetType => {
        const originalAssetType = originalData.find(
          orig => orig.labAssetTypeId === assetType.labAssetTypeId
        );

        assetType.preparedReagents.forEach(reagent => {
          const originalReagent = originalAssetType?.preparedReagents?.find(
            orig => orig.preparedReagentLabAssetId === reagent.preparedReagentLabAssetId
          );

          // Check if this is a new reagent (ID <= 0) or has changes
          const isNewReagent = reagent.preparedReagentLabAssetId <= 0;
          const hasChanges =
            !originalReagent ||
            originalReagent.nctlId !== reagent.nctlId ||
            originalReagent.labAssetTypeId !== reagent.labAssetTypeId ||
            originalReagent.status !== reagent.status ||
            originalReagent.expiresOn?.getTime() !== reagent.expiresOn?.getTime() ||
            originalReagent.reagentPrepLogBatchId !== reagent.reagentPrepLogBatchId ||
            originalReagent.active !== reagent.active;

          if (isNewReagent || hasChanges) {
            // Convert uniqueId back to proper ID for new items
            const preparedReagentId =
              reagent.preparedReagentLabAssetId <= 0 ? 0 : reagent.preparedReagentLabAssetId;

            changedReagents.push({
              preparedReagentLabAssetId: preparedReagentId,
              nctlId: reagent.nctlId,
              labAssetTypeId: reagent.labAssetTypeId,
              labAssetTypeName: reagent.labAssetTypeName,
              effectiveOn: reagent.effectiveOn,
              status: reagent.status,
              expiresOn: reagent.expiresOn,
              reagentPrepLogBatchId: reagent.reagentPrepLogBatchId,
              reagentPrepLogBatchName: reagent.reagentPrepLogBatchName,
              active: reagent.active,
              labId: currentLab.labId,
            });
          }
        });
      });

      // Skip saving if no changes
      if (changedReagents.length === 0) {
        message.info('No changes to save');
        setEditMode(false);
        return true;
      }

      // Validate NCTL IDs using standardized validation (only within prepared reagents)
      const allCurrentReagents = labAssetTypes.flatMap(at => at.preparedReagents);
      const nctlValidationResult = validateNCTLIds(
        allCurrentReagents,
        'preparedReagentLabAssetId',
        {
          includeInactive: false,
          requireNCTLId: false, // Don't require NCTL ID for prepared reagents
        }
      );

      if (!nctlValidationResult.isValid) {
        const errorMessage = nctlValidationResult.errors.join('\n');
        message.error(`Validation failed:\n${errorMessage}`);
        return false;
      }

      const updatedAssets = await upsertPreparedReagentLabAssets(changedReagents, currentLab.labId);

      // Reload data to get the updated structure with real IDs
      await loadData();

      message.success(
        `Successfully saved ${changedReagents.length} prepared reagent lab asset${
          changedReagents.length === 1 ? '' : 's'
        }`
      );
      setEditMode(false);
      return true;
    } catch (error) {
      console.error('Error saving assets:', error);
      message.error('Failed to save prepared reagent lab assets');
      return false;
    } finally {
      setSaving(false);
    }
  }, [labAssetTypes, hasDataChanges, editMode, currentLab?.labId]);

  useUnsavedChanges(hasUnsavedChanges, saveAllChanges);

  // Load data function
  const loadData = useCallback(async () => {
    if (!currentLab?.labId) return;

    try {
      setLoading(true);
      setError(null);

      const [assetsData, assetTypesData, selectorsData] = await Promise.all([
        fetchPreparedReagentLabAssets(currentLab.labId),
        fetchLabAssetTypes(currentLab.labId),
        fetchSelectors(currentLab.labId),
      ]);

      // Filter asset types to only Prepared Reagent types
      const preparedReagentTypes = assetTypesData.filter(at => at.assetType === 'PreparedReagent');

      // Group assets by asset type and enhance with unique IDs
      const enhancedAssetTypes: EnhancedLabAssetType[] = preparedReagentTypes.map(assetType => {
        const reagentsForType = assetsData.filter(
          asset => asset.labAssetTypeId === assetType.labAssetTypeId
        );

        const enhancedReagents: EnhancedPreparedReagentLabAsset[] = reagentsForType.map(
          reagent => ({
            ...reagent,
            uniqueId: generateUniqueId(),
          })
        );

        return {
          ...assetType,
          preparedReagents: enhancedReagents,
        };
      });

      setLabAssetTypes(enhancedAssetTypes);
      setOriginalData(JSON.parse(JSON.stringify(enhancedAssetTypes)));
      setSelectors(selectorsData);
    } catch (error) {
      console.error('Error loading data:', error);
      setError('Failed to load prepared reagent lab assets');
    } finally {
      setLoading(false);
    }
  }, [currentLab?.labId]);

  // Load data on mount
  useEffect(() => {
    loadData();
  }, [loadData]);

  // Filter data based on search and active status
  useEffect(() => {
    let filtered = labAssetTypes;

    // Filter by search text on asset type level (category, subcategory, subsubcategory)
    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(assetType => {
        const assetTypeMatches =
          assetType.category?.toLowerCase().includes(searchLower) ||
          assetType.subCategory?.toLowerCase().includes(searchLower) ||
          assetType.subSubCategory?.toLowerCase().includes(searchLower);

        // Check if any reagents match the search
        const reagentMatches = assetType.preparedReagents.some(
          reagent =>
            reagent.nctlId?.toLowerCase().includes(searchLower) ||
            reagent.status?.toLowerCase().includes(searchLower) ||
            reagent.reagentPrepLogBatchName?.toLowerCase().includes(searchLower)
        );

        return assetTypeMatches || reagentMatches;
      });
    }

    // Filter out asset types that have no reagents (after search filtering)
    if (searchText.trim()) {
      filtered = filtered
        .map(assetType => ({
          ...assetType,
          preparedReagents: assetType.preparedReagents.filter(reagent => {
            if (!showInactive && reagent.active === false) return false;

            const searchLower = searchText.toLowerCase();
            return (
              assetType.category?.toLowerCase().includes(searchLower) ||
              assetType.subCategory?.toLowerCase().includes(searchLower) ||
              assetType.subSubCategory?.toLowerCase().includes(searchLower) ||
              reagent.nctlId?.toLowerCase().includes(searchLower) ||
              reagent.status?.toLowerCase().includes(searchLower) ||
              reagent.reagentPrepLogBatchName?.toLowerCase().includes(searchLower)
            );
          }),
        }))
        .filter(assetType => assetType.preparedReagents.length > 0);
    } else {
      // Apply inactive filter when no search
      if (!showInactive) {
        filtered = filtered.map(assetType => ({
          ...assetType,
          preparedReagents: assetType.preparedReagents.filter(reagent => reagent.active !== false),
        }));
      }
    }

    setFilteredData(filtered);
  }, [labAssetTypes, searchText, showInactive]);

  // Event handlers
  const handleStartEdit = () => {
    setEditMode(true);
  };

  const handleCancelEdit = () => {
    if (hasDataChanges) {
      Modal.confirm({
        title: 'Discard Changes?',
        content: 'You have unsaved changes. Are you sure you want to discard them?',
        onOk: () => {
          setLabAssetTypes(JSON.parse(JSON.stringify(originalData)));
          setEditMode(false);
        },
      });
    } else {
      setEditMode(false);
    }
  };

  const handleAdd = (assetTypeId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to add new reagents');
      return;
    }

    // Find the asset type name for the modal
    const assetType = labAssetTypes.find(at => at.labAssetTypeId === assetTypeId);

    // Always use the comprehensive modal for adding new reagents
    const newAsset: EnhancedPreparedReagentLabAsset = {
      preparedReagentLabAssetId: -Date.now(), // Negative ID indicates new item
      nctlId: '',
      labAssetTypeId: assetTypeId,
      labAssetTypeName: assetType?.category || '',
      effectiveOn: new Date(),
      status: '',
      expiresOn: null,
      reagentPrepLogBatchId: null,
      reagentPrepLogBatchName: null,
      active: true,
      labId: currentLab?.labId || 0,
      uniqueId: generateUniqueId(),
    };

    setEditingAsset(newAsset);
    setEditingAssetTypeId(assetTypeId);
    setModalVisible(true);
  };

  const handleEditAsset = (asset: EnhancedPreparedReagentLabAsset) => {
    if (!editMode) {
      message.warning('Enter edit mode to edit reagents');
      return;
    }

    setEditingAsset({ ...asset });
    setEditingAssetTypeId(asset.labAssetTypeId);
    setModalVisible(true);
  };

  // Handler for the comprehensive bench sheet modal save
  const handleBenchSheetSave = async (reagentData: PreparedReagentLabAssetRs) => {
    try {
      // Additional validation for duplicate NCTL ID
      const allCurrentReagents = labAssetTypes.flatMap(at => at.preparedReagents);
      const duplicateNCTLId = allCurrentReagents.find(
        reagent =>
          reagent.nctlId === reagentData.nctlId &&
          reagent.preparedReagentLabAssetId !== reagentData.preparedReagentLabAssetId &&
          reagent.active !== false
      );

      if (duplicateNCTLId) {
        throw new Error('NCTL ID already exists. NCTL IDs must be unique.');
      }

      const updatedAsset: EnhancedPreparedReagentLabAsset = {
        ...reagentData,
        uniqueId: editingAsset?.uniqueId || generateUniqueId(),
        labAssetTypeName: editingAsset?.labAssetTypeName || '',
        status: editingAsset?.status || '',
        reagentPrepLogBatchId: editingAsset?.reagentPrepLogBatchId || null,
        reagentPrepLogBatchName: editingAsset?.reagentPrepLogBatchName || null,
        labId: currentLab?.labId || 0,
      };

      // Update lab asset types data
      setLabAssetTypes(prev =>
        prev.map(assetType => {
          if (assetType.labAssetTypeId === editingAssetTypeId) {
            if (editingAsset && editingAsset.preparedReagentLabAssetId <= 0) {
              // Adding new asset
              return {
                ...assetType,
                preparedReagents: [...assetType.preparedReagents, updatedAsset],
              };
            } else {
              // Editing existing asset
              return {
                ...assetType,
                preparedReagents: assetType.preparedReagents.map(reagent =>
                  reagent.uniqueId === editingAsset?.uniqueId ? updatedAsset : reagent
                ),
              };
            }
          }
          return assetType;
        })
      );

      // Reset modal state
      setModalVisible(false);
      setEditingAsset(null);
      setEditingAssetTypeId(0);
    } catch (error) {
      console.error('Error saving reagent:', error);
      throw error; // Re-throw so the modal can handle the error
    }
  };

  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();

      if (!editingAsset) return;

      // Additional modal-level NCTL ID validation
      const allCurrentReagents = labAssetTypes.flatMap(at => at.preparedReagents);
      const duplicateNCTLId = allCurrentReagents.find(
        reagent =>
          reagent.nctlId === values.nctlId &&
          reagent.preparedReagentLabAssetId !== (editingAsset?.preparedReagentLabAssetId || -1) &&
          reagent.active !== false
      );

      if (duplicateNCTLId) {
        message.error('NCTL ID already exists. NCTL IDs must be unique.');
        return;
      }

      const updatedAsset: EnhancedPreparedReagentLabAsset = {
        ...editingAsset,
        ...values,
        effectiveOn: new Date(), // Always set to current date
        expiresOn: values.expiresOn ? values.expiresOn.toDate() : null,
      };

      // Update lab asset types data
      setLabAssetTypes(prev =>
        prev.map(assetType => {
          if (assetType.labAssetTypeId === editingAssetTypeId) {
            if (editingAsset.preparedReagentLabAssetId <= 0) {
              // Adding new asset
              return {
                ...assetType,
                preparedReagents: [...assetType.preparedReagents, updatedAsset],
              };
            } else {
              // Editing existing asset
              return {
                ...assetType,
                preparedReagents: assetType.preparedReagents.map(reagent =>
                  reagent.uniqueId === editingAsset.uniqueId ? updatedAsset : reagent
                ),
              };
            }
          }
          return assetType;
        })
      );

      setModalVisible(false);
      setEditingAsset(null);
      setEditingAssetTypeId(0);
      form.resetFields();
    } catch (error) {
      console.error('Validation failed:', error);
    }
  };

  const handleModalCancel = () => {
    setModalVisible(false);
    setEditingAsset(null);
    setEditingAssetTypeId(0);
  };

  const handleDelete = (asset: EnhancedPreparedReagentLabAsset, assetTypeId: number) => {
    if (asset.preparedReagentLabAssetId <= 0) {
      // Remove new item immediately
      setLabAssetTypes(prev =>
        prev.map(assetType => {
          if (assetType.labAssetTypeId === assetTypeId) {
            return {
              ...assetType,
              preparedReagents: assetType.preparedReagents.filter(
                r => r.uniqueId !== asset.uniqueId
              ),
            };
          }
          return assetType;
        })
      );
    } else {
      // Mark existing item as inactive
      setLabAssetTypes(prev =>
        prev.map(assetType => {
          if (assetType.labAssetTypeId === assetTypeId) {
            return {
              ...assetType,
              preparedReagents: assetType.preparedReagents.map(reagent =>
                reagent.uniqueId === asset.uniqueId ? { ...reagent, active: false } : reagent
              ),
            };
          }
          return assetType;
        })
      );
    }
  };

  const handleActivate = (asset: EnhancedPreparedReagentLabAsset, assetTypeId: number) => {
    setLabAssetTypes(prev =>
      prev.map(assetType => {
        if (assetType.labAssetTypeId === assetTypeId) {
          return {
            ...assetType,
            preparedReagents: assetType.preparedReagents.map(reagent =>
              reagent.uniqueId === asset.uniqueId ? { ...reagent, active: true } : reagent
            ),
          };
        }
        return assetType;
      })
    );
  };

  // Document manager handlers
  const handleShowDocuments = (
    entityId: number,
    entityName: string,
    entityType: 'LabAssetType' | 'LabAsset' = 'LabAsset'
  ) => {
    // If modal is already open but for a different entity, just update the entity
    if (
      documentModalVisible &&
      (documentEntityId !== entityId || documentEntityType !== entityType)
    ) {
      setDocumentEntityId(entityId);
      setDocumentEntityName(entityName);
      setDocumentEntityType(entityType);
    } else {
      // Open modal for new entity
      setDocumentEntityId(entityId);
      setDocumentEntityName(entityName);
      setDocumentEntityType(entityType);
      setDocumentModalVisible(true);
    }
  };

  const handleDocumentModalClose = (visible: boolean) => {
    setDocumentModalVisible(visible);
    if (!visible) {
      // Only reset entity info when modal is actually closed
      setDocumentEntityId(0);
      setDocumentEntityName('');
      setDocumentEntityType('LabAsset');
    }
  };

  // Render edit mode controls
  const renderEditModeControls = () => {
    if (editMode) {
      return (
        <Space>
          <Button
            type="primary"
            icon={<SaveOutlined />}
            onClick={saveAllChanges}
            loading={saving}
            disabled={hasValidationErrors}
            style={{
              backgroundColor: hasValidationErrors ? '#f5f5f5' : '#52c41a',
              borderColor: hasValidationErrors ? '#d9d9d9' : '#52c41a',
              color: hasValidationErrors ? '#666' : '#fff',
            }}
            title={
              hasValidationErrors
                ? 'Please fix validation errors before saving'
                : 'Save all changes'
            }
          >
            Save All Changes
          </Button>
          <Button icon={<CloseOutlined />} onClick={handleCancelEdit} disabled={saving}>
            Cancel
          </Button>
        </Space>
      );
    }

    return (
      <Button type="primary" icon={<EditOutlined />} onClick={handleStartEdit}>
        Edit
      </Button>
    );
  };

  // Main table columns for asset types
  const assetTypeColumns: ColumnsType<EnhancedLabAssetType> = [
    {
      title: 'Category',
      dataIndex: 'category',
      key: 'category',
      width: 200,
    },
    {
      title: 'Sub Category',
      dataIndex: 'subCategory',
      key: 'subCategory',
      width: 200,
      render: text => text || '-',
    },
    {
      title: 'Sub Sub Category',
      dataIndex: 'subSubCategory',
      key: 'subSubCategory',
      width: 200,
      render: text => text || '-',
    },
    {
      title: 'Count',
      key: 'count',
      width: 100,
      render: (_, record) => {
        const count = showInactive
          ? record.preparedReagents.length
          : record.preparedReagents.filter(r => r.active !== false).length;
        return (
          <Tag color={count > 0 ? 'blue' : 'default'}>
            {count} {count === 1 ? 'Reagent' : 'Reagents'}
          </Tag>
        );
      },
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 240,
      render: (_, record) => (
        <Space>
          <Tooltip title="Add Reagent">
            <Button
              type="primary"
              size="small"
              icon={<PlusOutlined />}
              onClick={e => {
                e.stopPropagation();
                handleAdd(record.labAssetTypeId);
              }}
              disabled={!editMode}
            >
              Add Reagent
            </Button>
          </Tooltip>
          <Tooltip title="Manage Documents">
            <Button
              type="link"
              icon={<PaperClipOutlined />}
              onClick={e => {
                e.stopPropagation();
                handleShowDocuments(
                  record.labAssetTypeId,
                  `${record.category} - ${record.assetType}`,
                  'LabAssetType'
                );
              }}
              size="small"
              style={{ color: '#1890ff' }}
            />
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Expandable row render for individual reagents
  const expandedRowRender = (record: EnhancedLabAssetType) => {
    // Helper function to check for duplicate NCTL IDs
    const isDuplicateNCTLId = (nctlId: string, currentReagentId: number) => {
      if (!nctlId?.trim()) return false;
      const allReagents = labAssetTypes.flatMap(at => at.preparedReagents);
      return allReagents.some(
        r =>
          r.nctlId === nctlId &&
          r.preparedReagentLabAssetId !== currentReagentId &&
          r.active !== false
      );
    };

    const reagentColumns: ColumnsType<EnhancedPreparedReagentLabAsset> = [
      {
        title: 'NCTL ID',
        dataIndex: 'nctlId',
        key: 'nctlId',
        width: 150,
        render: (value, reagent) => {
          const isDuplicate = isDuplicateNCTLId(value, reagent.preparedReagentLabAssetId);

          return <span style={{ color: isDuplicate ? '#ff4d4f' : 'inherit' }}>{value || '-'}</span>;
        },
      },
      {
        title: 'Effective On',
        dataIndex: 'effectiveOn',
        key: 'effectiveOn',
        width: 120,
        render: date => (date ? dayjs(date).format('MM/DD/YYYY') : '-'),
      },
      {
        title: 'Expires On',
        dataIndex: 'expiresOn',
        key: 'expiresOn',
        width: 120,
        render: date => (date ? dayjs(date).format('MM/DD/YYYY') : '-'),
      },
      {
        title: 'Status',
        dataIndex: 'active',
        key: 'active',
        width: 80,
        render: active => (
          <Text type={active === false ? 'secondary' : undefined}>
            {active === false ? 'Inactive' : 'Active'}
          </Text>
        ),
      },
      {
        title: 'Actions',
        key: 'actions',
        width: 250,
        render: (_, reagent) => {
          return (
            <Space size="small">
              <Tooltip title="Edit Reagent">
                <Button
                  type="link"
                  icon={<EditOutlined />}
                  onClick={() => handleEditAsset(reagent)}
                  size="small"
                  style={{
                    color: editMode ? '#1890ff' : '#d9d9d9',
                    cursor: editMode ? 'pointer' : 'not-allowed',
                  }}
                  disabled={!editMode}
                />
              </Tooltip>
              {reagent.preparedReagentLabAssetId > 0 && (
                <Tooltip title="Manage Documents">
                  <Button
                    type="link"
                    icon={<PaperClipOutlined />}
                    onClick={() =>
                      handleShowDocuments(
                        reagent.preparedReagentLabAssetId,
                        reagent.nctlId,
                        'LabAsset'
                      )
                    }
                    size="small"
                    style={{ color: '#1890ff' }}
                  />
                </Tooltip>
              )}
              {reagent.active !== false ? (
                <Tooltip title="Mark as inactive">
                  <Popconfirm
                    title="Mark as inactive?"
                    description="This will mark the reagent as inactive."
                    onConfirm={() => handleDelete(reagent, record.labAssetTypeId)}
                    okText="Yes"
                    cancelText="No"
                    disabled={!editMode}
                  >
                    <Button
                      type="link"
                      icon={<DeleteOutlined />}
                      danger
                      size="small"
                      disabled={!editMode}
                      style={{
                        color: editMode ? '#ff4d4f' : '#d9d9d9',
                        cursor: editMode ? 'pointer' : 'not-allowed',
                      }}
                    />
                  </Popconfirm>
                </Tooltip>
              ) : (
                <Tooltip title="Activate">
                  <Button
                    type="link"
                    onClick={() => handleActivate(reagent, record.labAssetTypeId)}
                    size="small"
                    style={{
                      color: editMode ? '#52c41a' : '#d9d9d9',
                      cursor: editMode ? 'pointer' : 'not-allowed',
                    }}
                    disabled={!editMode}
                  >
                    Activate
                  </Button>
                </Tooltip>
              )}
            </Space>
          );
        },
      },
    ];

    // Filter reagents based on showInactive prop
    const filteredReagents = record.preparedReagents.filter(reagent => {
      if (!showInactive && reagent.active === false) return false;
      return true;
    });

    return (
      <Table
        columns={reagentColumns}
        dataSource={filteredReagents}
        pagination={false}
        rowKey="uniqueId"
        size="small"
        style={{ margin: '16px 0' }}
        rowClassName={(reagent: EnhancedPreparedReagentLabAsset) => {
          if (reagent.active === false) return 'inactive-row';
          return '';
        }}
      />
    );
  };

  const actionsExtra = (
    <Space>
      <Input
        placeholder="Search assets..."
        prefix={<SearchOutlined />}
        value={searchText}
        onChange={e => setSearchText(e.target.value)}
        style={{ width: 300 }}
        allowClear
        disabled={saving}
      />
      {renderEditModeControls()}
    </Space>
  );

  return (
    <>
      <PageHeader
        title="Prepared Reagent Lab Assets"
        subtitle={`Manage prepared reagent inventory for ${currentLab?.labName || 'Unknown Lab'}`}
        extra={
          hasUnsavedChanges ? (
            <div
              style={{
                padding: '8px 16px',
                background: editMode ? '#fff7e6' : '#fffbe6',
                border: `1px solid ${editMode ? '#ffd591' : '#ffe58f'}`,
                borderRadius: '4px',
              }}
            >
              <Text type="warning">
                {editMode ? '✏️ Edit Mode Active' : '⚠️ You have unsaved changes'}
              </Text>
            </div>
          ) : null
        }
      />

      {error && (
        <Alert
          message="Error"
          description={error}
          type="error"
          showIcon
          style={{ marginBottom: 16 }}
        />
      )}

      <CardSection title="Prepared Reagent Lab Assets" extra={actionsExtra}>
        <div style={{ marginBottom: 16, textAlign: 'right' }}>
          <Space>
            <Checkbox checked={showInactive} onChange={e => setShowInactive(e.target.checked)}>
              Show Inactive
            </Checkbox>
          </Space>
        </div>

        <Spin spinning={loading}>
          <Table
            columns={assetTypeColumns}
            dataSource={filteredData}
            rowKey="labAssetTypeId"
            expandable={{
              expandedRowRender,
              expandRowByClick: true,
            }}
            pagination={{
              showSizeChanger: true,
              showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} asset types`,
            }}
            size="middle"
            rowClassName={(record: EnhancedLabAssetType) =>
              record.active === false ? 'inactive-row' : ''
            }
          />

          {filteredData.length === 0 && !loading && (
            <div style={{ textAlign: 'center', padding: 50, color: '#999' }}>
              No lab asset types found for prepared reagents.
            </div>
          )}
        </Spin>
      </CardSection>

      {/* Comprehensive Reagent Prep Bench Sheet Modal */}
      <ReagentPrepBenchSheetModal
        visible={modalVisible}
        onCancel={handleModalCancel}
        onSave={handleBenchSheetSave}
        editingAsset={editingAsset}
        assetTypeName={
          labAssetTypes.find(at => at.labAssetTypeId === editingAssetTypeId)?.category ||
          'Unknown Asset Type'
        }
        isEditing={
          editingAsset?.preparedReagentLabAssetId !== undefined &&
          editingAsset.preparedReagentLabAssetId > 0
        }
      />

      {/* Document Manager Modal */}
      <DocumentManagerModal
        visible={documentModalVisible}
        onVisibleChange={handleDocumentModalClose}
        entityType={documentEntityType}
        entityId={documentEntityId}
        entityName={documentEntityName}
      />

      {/* Add CSS styles for row states */}
      <style jsx>{`
        :global(.inactive-row) {
          background-color: #f5f5f5 !important;
          color: #999 !important;
        }

        :global(.inactive-row:hover) {
          background-color: #eeeeee !important;
        }
      `}</style>
    </>
  );
};

export default PreparedReagentLabAssetManagement;
