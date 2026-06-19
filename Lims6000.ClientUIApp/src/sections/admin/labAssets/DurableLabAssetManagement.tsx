import React, { useState, useEffect, useCallback, useMemo } from 'react';
import {
  SearchOutlined,
  PlusOutlined,
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  DeleteOutlined,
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
import { fetchDurableLabAssets, upsertDurableLabAssets, fetchLabAssetTypes } from './labAssetService';
import { DurableLabAssetRs, LabAssetTypeRs } from './types';
import DocumentManagerModal from './DocumentManagerModal';
import { validateNCTLIds } from './labAssetValidation';

const { Text } = Typography;

// Define interfaces for the hierarchical data structure
interface EnhancedDurableLabAsset extends DurableLabAssetRs {
  uniqueId: string;
}

interface EnhancedLabAssetType extends LabAssetTypeRs {
  durableAssets: EnhancedDurableLabAsset[];
}

const DurableLabAssetManagement: React.FC = () => {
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
  const [editingAsset, setEditingAsset] = useState<EnhancedDurableLabAsset | null>(null);
  const [editingAssetTypeId, setEditingAssetTypeId] = useState<number>(0);
  const [form] = Form.useForm();

  // Document manager modal state
  const [documentModalVisible, setDocumentModalVisible] = useState<boolean>(false);
  const [documentEntityId, setDocumentEntityId] = useState<number>(0);
  const [documentEntityName, setDocumentEntityName] = useState<string>('');
  const [documentEntityType, setDocumentEntityType] = useState<'LabAssetType' | 'LabAsset'>('LabAsset');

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
    // Temporarily disable validation check to allow saving
    return false;
  }, [labAssetTypes, editMode]);

  // Helper function to safely compare dates (handles both string and Date types)
  const compareDates = (date1: string | Date | null | undefined, date2: string | Date | null | undefined): boolean => {
    if (!date1 && !date2) return true;
    if (!date1 || !date2) return false;
    
    const time1 = typeof date1 === 'string' ? new Date(date1).getTime() : date1.getTime();
    const time2 = typeof date2 === 'string' ? new Date(date2).getTime() : date2.getTime();
    
    return time1 === time2;
  };

  // Edit mode handlers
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

  // Save all changes
  const saveAllChanges = useCallback(async () => {
    if (!currentLab?.labId || !hasDataChanges) return false;

    try {
      setSaving(true);
      setError(null);

      // Prepare data for save - only send changed/new assets
      const changedAssets: DurableLabAssetRs[] = [];
      
      labAssetTypes.forEach(assetType => {
        const originalAssetType = originalData.find(orig => orig.labAssetTypeId === assetType.labAssetTypeId);
        
        assetType.durableAssets.forEach(asset => {
          let shouldInclude = false;
          
          // Find original asset for comparison
          const originalAsset = originalAssetType?.durableAssets?.find(
            orig => orig.durableLabAssetId === asset.durableLabAssetId
          );
          
          // Check if it's a new asset (ID <= 0)
          if (asset.durableLabAssetId <= 0) {
            shouldInclude = true;
          } else if (originalAsset) {
            // Compare key fields to detect changes
            const hasChanges = (
              originalAsset.nctlId !== asset.nctlId ||
              !compareDates(originalAsset.effectiveOn, asset.effectiveOn) ||
              originalAsset.outOfService !== asset.outOfService ||
              !compareDates(originalAsset.lastCalibratedOn, asset.lastCalibratedOn) ||
              !compareDates(originalAsset.nextCalibrationOn, asset.nextCalibrationOn) ||
              !compareDates(originalAsset.purchasedOn, asset.purchasedOn) ||
              !compareDates(originalAsset.retireOn, asset.retireOn) ||
              originalAsset.location !== asset.location ||
              originalAsset.manufacturer !== asset.manufacturer ||
              originalAsset.model !== asset.model ||
              originalAsset.serialNr !== asset.serialNr ||
              originalAsset.calibrationCoordinatorId !== asset.calibrationCoordinatorId ||
              originalAsset.assetOwnerId !== asset.assetOwnerId ||
              originalAsset.active !== asset.active
            );
            
            if (hasChanges) {
              shouldInclude = true;
            }
          }
          
          if (shouldInclude) {
            changedAssets.push({
              durableLabAssetId: asset.durableLabAssetId <= 0 ? 0 : asset.durableLabAssetId,
              nctlId: asset.nctlId,
              labAssetTypeId: asset.labAssetTypeId,
              labAssetTypeName: asset.labAssetTypeName,
              effectiveOn: asset.effectiveOn,
              outOfService: asset.outOfService,
              lastCalibratedOn: asset.lastCalibratedOn,
              nextCalibrationOn: asset.nextCalibrationOn,
              purchasedOn: asset.purchasedOn,
              retireOn: asset.retireOn,
              location: asset.location,
              manufacturer: asset.manufacturer,
              model: asset.model,
              serialNr: asset.serialNr,
              calibrationCoordinatorId: asset.calibrationCoordinatorId,
              calibrationCoordinatorName: asset.calibrationCoordinatorName,
              assetOwnerId: asset.assetOwnerId,
              assetOwnerName: asset.assetOwnerName,
              active: asset.active,
              labId: currentLab.labId,
            });
          }
        });
      });

      if (changedAssets.length === 0) {
        message.info('No changes to save');
        setEditMode(false);
        return true;
      }

      // Validate NCTL IDs using standardized validation (only within durable assets)
      const allCurrentAssets = labAssetTypes.flatMap(at => at.durableAssets);
      const validationResult = validateNCTLIds(allCurrentAssets, 'durableLabAssetId', {
        includeInactive: false,
        requireNCTLId: false  // Don't require NCTL ID for durable assets
      });

      if (!validationResult.isValid) {
        message.error(`Validation failed:\n${validationResult.errors.join('\n')}`);
        return false;
      }

      console.log(`Saving ${changedAssets.length} changed/new durable lab assets:`, changedAssets);
      await upsertDurableLabAssets(changedAssets, currentLab.labId);
      await loadData();
      setEditMode(false);
      
      message.success('Saved Successfully.');
      return true;
    } catch (error) {
      console.error('Error saving assets:', error);
      message.error('Failed to save durable lab assets');
      return false;
    } finally {
      setSaving(false);
    }
  }, [labAssetTypes, currentLab?.labId, hasDataChanges]);

  // Load data function
  const loadData = useCallback(async () => {
    if (!currentLab?.labId) return;

    try {
      setLoading(true);
      setError(null);

      const [selectorsData, labAssetTypesData, durableAssetsData] = await Promise.all([
        fetchSelectors(currentLab.labId),
        fetchLabAssetTypes(currentLab.labId),
        fetchDurableLabAssets(currentLab.labId)
      ]);

      setSelectors(selectorsData);

      // Group durable assets by lab asset type
      const durableLabAssetTypes = labAssetTypesData
        .filter(lat => lat.assetType === 'DurableAsset')
        .map(assetType => {
          const assetsForType = durableAssetsData
            .filter(asset => asset.labAssetTypeId === assetType.labAssetTypeId)
            .map(asset => ({
              ...asset,
              uniqueId: generateUniqueId(),
            }));

          return {
            ...assetType,
            durableAssets: assetsForType,
          };
        });

      setLabAssetTypes(durableLabAssetTypes);
      setOriginalData(JSON.parse(JSON.stringify(durableLabAssetTypes)));
    } catch (error) {
      console.error('Error loading data:', error);
      setError('Failed to load durable lab assets');
    } finally {
      setLoading(false);
    }
  }, [currentLab?.labId]);

  useUnsavedChanges(hasUnsavedChanges, saveAllChanges);

  // Load data on mount
  useEffect(() => {
    loadData();
  }, [loadData]);

  // Filter data based on search
  useEffect(() => {
    let filtered = labAssetTypes;
    
    if (searchText) {
      filtered = labAssetTypes.filter(assetType =>
        assetType.category?.toLowerCase().includes(searchText.toLowerCase()) ||
        assetType.subCategory?.toLowerCase().includes(searchText.toLowerCase()) ||
        assetType.subSubCategory?.toLowerCase().includes(searchText.toLowerCase()) ||
        assetType.durableAssets.some(asset =>
          asset.nctlId?.toLowerCase().includes(searchText.toLowerCase()) ||
          asset.manufacturer?.toLowerCase().includes(searchText.toLowerCase()) ||
          asset.model?.toLowerCase().includes(searchText.toLowerCase()) ||
          asset.serialNr?.toLowerCase().includes(searchText.toLowerCase())
        )
      );
    }
    
    setFilteredData(filtered);
  }, [labAssetTypes, searchText]);

  // Modal handlers
  const handleAdd = (assetTypeId: number) => {
    setEditingAsset(null);
    setEditingAssetTypeId(assetTypeId);
    form.resetFields();
    form.setFieldsValue({
      active: true,
      effectiveOn: dayjs(),
    });
    setModalVisible(true);
  };

  const handleEditAsset = (asset: EnhancedDurableLabAsset) => {
    setEditingAsset(asset);
    setEditingAssetTypeId(asset.labAssetTypeId);
    form.setFieldsValue({
      nctlId: asset.nctlId,
      effectiveOn: asset.effectiveOn ? dayjs(asset.effectiveOn) : null,
      outOfService: asset.outOfService,
      lastCalibratedOn: asset.lastCalibratedOn ? dayjs(asset.lastCalibratedOn) : null,
      nextCalibrationOn: asset.nextCalibrationOn ? dayjs(asset.nextCalibrationOn) : null,
      purchasedOn: asset.purchasedOn ? dayjs(asset.purchasedOn) : null,
      retireOn: asset.retireOn ? dayjs(asset.retireOn) : null,
      location: asset.location,
      manufacturer: asset.manufacturer,
      model: asset.model,
      serialNr: asset.serialNr,
      calibrationCoordinatorId: asset.calibrationCoordinatorId,
      assetOwnerId: asset.assetOwnerId,
      active: asset.active,
    });
    setModalVisible(true);
  };

  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();

      // Check for duplicate NCTL ID before saving
      const allCurrentAssets = labAssetTypes.flatMap(at => at.durableAssets);
      const duplicateNCTLId = allCurrentAssets.find(asset => 
        asset.nctlId === values.nctlId &&
        asset.durableLabAssetId !== (editingAsset?.durableLabAssetId || -1) &&
        asset.active !== false
      );

      if (duplicateNCTLId) {
        message.error(`NCTL ID "${values.nctlId}" already exists. NCTL IDs must be unique.`);
        return;
      }

      const assetData: EnhancedDurableLabAsset = {
        durableLabAssetId: editingAsset?.durableLabAssetId || -Date.now(),
        nctlId: values.nctlId,
        labAssetTypeId: editingAssetTypeId,
        labAssetTypeName: labAssetTypes.find(at => at.labAssetTypeId === editingAssetTypeId)?.category || '',
        effectiveOn: values.effectiveOn?.toDate() || new Date(),
        outOfService: values.outOfService || false,
        lastCalibratedOn: values.lastCalibratedOn?.toDate() || null,
        nextCalibrationOn: values.nextCalibrationOn?.toDate() || null,
        purchasedOn: values.purchasedOn?.toDate() || null,
        retireOn: values.retireOn?.toDate() || null,
        location: values.location || '',
        manufacturer: values.manufacturer || '',
        model: values.model || '',
        serialNr: values.serialNr || '',
        calibrationCoordinatorId: values.calibrationCoordinatorId || null,
        calibrationCoordinatorName: selectors?.calibrationCoordinators?.find(u => u.id === values.calibrationCoordinatorId)?.label || null,
        assetOwnerId: values.assetOwnerId || null,
        assetOwnerName: selectors?.assetOwners?.find(u => u.id === values.assetOwnerId)?.label || null,
        active: values.active,
        labId: currentLab?.labId || 0,
        uniqueId: editingAsset?.uniqueId || generateUniqueId(),
      };

      if (editingAsset) {
        // Update existing asset
        setLabAssetTypes(prev =>
          prev.map(assetType => {
            if (assetType.labAssetTypeId === editingAssetTypeId) {
              return {
                ...assetType,
                durableAssets: assetType.durableAssets.map(asset =>
                  asset.uniqueId === editingAsset.uniqueId ? assetData : asset
                ),
              };
            }
            return assetType;
          })
        );
      } else {
        // Add new asset
        setLabAssetTypes(prev =>
          prev.map(assetType => {
            if (assetType.labAssetTypeId === editingAssetTypeId) {
              return {
                ...assetType,
                durableAssets: [...assetType.durableAssets, assetData],
              };
            }
            return assetType;
          })
        );
      }

      setModalVisible(false);
      setEditingAsset(null);
      setEditingAssetTypeId(0);
    } catch (error) {
      console.error('Validation failed:', error);
    }
  };

  const handleModalCancel = () => {
    setModalVisible(false);
    setEditingAsset(null);
    setEditingAssetTypeId(0);
    form.resetFields();
  };

  const handleDelete = (asset: EnhancedDurableLabAsset, assetTypeId: number) => {
    if (asset.durableLabAssetId <= 0) {
      // Remove new item immediately
      setLabAssetTypes(prev =>
        prev.map(assetType => {
          if (assetType.labAssetTypeId === assetTypeId) {
            return {
              ...assetType,
              durableAssets: assetType.durableAssets.filter(a => a.uniqueId !== asset.uniqueId),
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
              durableAssets: assetType.durableAssets.map(a =>
                a.uniqueId === asset.uniqueId ? { ...a, active: false } : a
              ),
            };
          }
          return assetType;
        })
      );
    }
  };

  const handleActivate = (asset: EnhancedDurableLabAsset, assetTypeId: number) => {
    setLabAssetTypes(prev =>
      prev.map(assetType => {
        if (assetType.labAssetTypeId === assetTypeId) {
          return {
            ...assetType,
            durableAssets: assetType.durableAssets.map(a =>
              a.uniqueId === asset.uniqueId ? { ...a, active: true } : a
            ),
          };
        }
        return assetType;
      })
    );
  };

  // Document manager handlers
  const handleShowDocuments = (entityId: number, entityName: string, entityType: 'LabAssetType' | 'LabAsset' = 'LabAsset') => {
    // If modal is already open but for a different entity, just update the entity
    if (documentModalVisible && (documentEntityId !== entityId || documentEntityType !== entityType)) {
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
              color: hasValidationErrors ? '#666' : '#fff'
            }}
            title={hasValidationErrors ? 'Please fix validation errors before saving' : 'Save all changes'}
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
      render: (text) => text || '-',
    },
    {
      title: 'Sub Sub Category',
      dataIndex: 'subSubCategory',
      key: 'subSubCategory',
      width: 200,
      render: (text) => text || '-',
    },
    {
      title: 'Count',
      key: 'count',
      width: 100,
      render: (_, record) => {
        const count = showInactive 
          ? record.durableAssets.length
          : record.durableAssets.filter(a => a.active !== false).length;
        return (
          <>
          <Tag color={count > 0 ? 'blue' : 'default'}>
            {count} {count === 1 ? 'Asset' : 'Assets'}
          </Tag>
          </>
        );
      },
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 240,
      render: (_, record) => (
        <Space>
          <Tooltip title="Add Asset">
            <Button
              type="primary"
              size="small"
              icon={<PlusOutlined />}
              onClick={(e) => {
                e.stopPropagation();
                handleAdd(record.labAssetTypeId);
              }}
              disabled={!editMode}
            >
              Add Asset
            </Button>
          </Tooltip>
          <Tooltip title="Manage Documents">
            <Button
              type="link"
              icon={<PaperClipOutlined />}
              onClick={(e) => {
                e.stopPropagation();
                handleShowDocuments(record.labAssetTypeId, `${record.category} - ${record.assetType}`, 'LabAssetType');
              }}
              size="small"
              style={{ color: '#1890ff' }}
            />
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Expandable row render for individual assets
  const expandedRowRender = (record: EnhancedLabAssetType) => {
    const assetColumns: ColumnsType<EnhancedDurableLabAsset> = [
      {
        title: 'NCTL ID',
        dataIndex: 'nctlId',
        key: 'nctlId',
        width: 100,
      },
      {
        title: 'Effective On',
        dataIndex: 'effectiveOn',
        key: 'effectiveOn',
        width: 95,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Out Of Service',
        dataIndex: 'outOfService',
        key: 'outOfService',
        width: 90,
        render: (value) => (
          <Text type={value ? 'danger' : undefined}>
            {value ? 'Yes' : 'No'}
          </Text>
        ),
      },
      {
        title: 'Last Calibration',
        dataIndex: 'lastCalibratedOn',
        key: 'lastCalibratedOn',
        width: 95,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Next Calibration',
        dataIndex: 'nextCalibrationOn',
        key: 'nextCalibrationOn',
        width: 95,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Purchased On',
        dataIndex: 'purchasedOn',
        key: 'purchasedOn',
        width: 95,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Retire On',
        dataIndex: 'retireOn',
        key: 'retireOn',
        width: 95,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Location',
        dataIndex: 'location',
        key: 'location',
        // Auto-width based on content
        render: (text) => text || '-',
      },
      {
        title: 'Manufacturer',
        dataIndex: 'manufacturer',
        key: 'manufacturer',
        // Auto-width based on content
        render: (text) => text || '-',
      },
      {
        title: 'Model',
        dataIndex: 'model',
        key: 'model',
        // Auto-width based on content
        render: (text) => text || '-',
      },
      {
        title: 'Serial #',
        dataIndex: 'serialNr',
        key: 'serialNr',
        // Auto-width based on content
        render: (text) => text || '-',
      },
      {
        title: 'Cal Coordinator',
        dataIndex: 'calibrationCoordinatorName',
        key: 'calibrationCoordinatorName',
        // Auto-width based on content
        render: (text) => text || '-',
      },
      {
        title: 'Asset Owner',
        dataIndex: 'assetOwnerName',
        key: 'assetOwnerName',
        // Auto-width based on content
        render: (text) => text || '-',
      },
      {
        title: 'Status',
        dataIndex: 'active',
        key: 'active',
        width: 70,
        render: (active) => (
          <Text type={active === false ? 'secondary' : undefined}>
            {active === false ? 'Inactive' : 'Active'}
          </Text>
        ),
      },
      {
        title: 'Actions',
        key: 'actions',
        width: 100,
        render: (_, asset) => {
          return (
            <Space size="small">
              <Tooltip title="Edit">
                <Button
                  type="link"
                  icon={<EditOutlined />}
                  onClick={() => handleEditAsset(asset)}
                  disabled={!editMode}
                  size="small"
                />
              </Tooltip>
              {asset.durableLabAssetId > 0 && (
                <Tooltip title="Manage Documents">
                  <Button
                    type="link"
                    icon={<PaperClipOutlined />}
                    onClick={() => handleShowDocuments(asset.durableLabAssetId, asset.nctlId, 'LabAsset')}
                    size="small"
                    style={{ color: '#1890ff' }}
                  />
                </Tooltip>
              )}
              {asset.active !== false ? (
                <Tooltip title="Mark as inactive">
                  <Popconfirm
                    title="Mark as inactive?"
                    description="This will mark the asset as inactive."
                    onConfirm={() => handleDelete(asset, record.labAssetTypeId)}
                    okText="Yes"
                    cancelText="No"
                    disabled={!editMode}
                  >
                    <Button
                      type="link"
                      icon={<DeleteOutlined />}
                      danger
                      disabled={!editMode}
                      size="small"
                    />
                  </Popconfirm>
                </Tooltip>
              ) : (
                <Tooltip title="Activate">
                  <Button
                    type="link"
                    onClick={() => handleActivate(asset, record.labAssetTypeId)}
                    disabled={!editMode}
                    size="small"
                    style={{ color: '#52c41a' }}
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

    // Filter assets based on showInactive prop
    const filteredAssets = record.durableAssets.filter(asset => {
      if (!showInactive && asset.active === false) return false;
      return true;
    });

    return (
      <div className="expanded-row-table-container" style={{ margin: '8px 0' }}>
        <Table
          columns={assetColumns}
          dataSource={filteredAssets}
          pagination={false}
          rowKey="uniqueId"
          size="small"
          rowClassName={(asset: EnhancedDurableLabAsset) =>
            asset.active === false ? 'inactive-row' : ''
          }
        />
      </div>
    );
  };

  const actionsExtra = (
    <Space>
      <Input
        placeholder="Search assets..."
        prefix={<SearchOutlined />}
        value={searchText}
        onChange={(e) => setSearchText(e.target.value)}
        style={{ width: 300 }}
        allowClear
        disabled={saving}
      />
      {renderEditModeControls()}
    </Space>
  );

  return (
    <>
      <style>
        {`
          .inactive-row {
            background-color: #f5f5f5 !important;
          }
          
          .inactive-row:hover {
            background-color: #f5f5f5 !important;
          }
        `}
      </style>

      <PageHeader
        title="Durable Lab Assets"
        subtitle={`Manage durable laboratory equipment for ${currentLab?.labName || 'Unknown Lab'}`}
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

      <CardSection title="Durable Lab Assets" extra={actionsExtra}>
        <div style={{ marginBottom: 16, textAlign: 'right' }}>
          <Space>
            <Checkbox
              checked={showInactive}
              onChange={(e) => setShowInactive(e.target.checked)}
            >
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
              No lab asset types found for durable assets.
            </div>
          )}
        </Spin>
      </CardSection>

      {/* Add/Edit Modal */}
      <Modal
        title={editingAsset?.durableLabAssetId && editingAsset.durableLabAssetId > 0 ? 'Edit Durable Asset' : 'Add Durable Asset'}
        open={modalVisible}
        onOk={handleModalOk}
        onCancel={handleModalCancel}
        width={800}
        okText="Save"
        cancelText="Cancel"
      >
        <Form
          form={form}
          layout="vertical"
          initialValues={{
            active: true,
          }}
        >
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="NCTL ID"
                name="nctlId"
                rules={[
                  { max: 50, message: 'NCTL ID cannot exceed 50 characters' },
                  {
                    validator: (_, value) => {
                      if (!value) return Promise.resolve();
                      
                      const allCurrentAssets = labAssetTypes.flatMap(at => at.durableAssets);
                      const duplicateNCTLId = allCurrentAssets.find(asset => 
                        asset.nctlId === value &&
                        asset.durableLabAssetId !== (editingAsset?.durableLabAssetId || -1) &&
                        asset.active !== false
                      );

                      if (duplicateNCTLId) {
                        return Promise.reject(new Error('NCTL ID already exists. NCTL IDs must be unique.'));
                      }
                      return Promise.resolve();
                    }
                  }
                ]}
              >
                <Input placeholder="Enter NCTL ID" />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Effective On"
                name="effectiveOn"
                rules={[{ required: true, message: 'Effective date is required' }]}
              >
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="Out Of Service"
                name="outOfService"
                valuePropName="checked"
              >
                <Checkbox>Asset is out of service</Checkbox>
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Active"
                name="active"
                valuePropName="checked"
              >
                <Checkbox>Asset is active</Checkbox>
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="Last Calibration"
                name="lastCalibratedOn"
              >
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Next Calibration"
                name="nextCalibrationOn"
              >
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="Purchased On"
                name="purchasedOn"
              >
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Retire On"
                name="retireOn"
              >
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="Location"
                name="location"
              >
                <Input placeholder="Enter location" />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Manufacturer"
                name="manufacturer"
              >
                <Input placeholder="Enter manufacturer" />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="Model"
                name="model"
              >
                <Input placeholder="Enter model" />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Serial Number"
                name="serialNr"
              >
                <Input placeholder="Enter serial number" />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                label="Calibration Coordinator"
                name="calibrationCoordinatorId"
              >
                <Select
                  placeholder="Select coordinator"
                  allowClear
                  showSearch
                  optionFilterProp="children"
                  loading={!selectors}
                >
                  {selectors?.calibrationCoordinators?.map(user => (
                    <Select.Option key={user.id} value={user.id}>
                      {user.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                label="Asset Owner"
                name="assetOwnerId"
              >
                <Select
                  placeholder="Select owner"
                  allowClear
                  showSearch
                  optionFilterProp="children"
                  loading={!selectors}
                >
                  {selectors?.assetOwners?.map(user => (
                    <Select.Option key={user.id} value={user.id}>
                      {user.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
          </Row>
        </Form>
      </Modal>

      {/* Document Manager Modal */}
      <DocumentManagerModal
        visible={documentModalVisible}
        onVisibleChange={handleDocumentModalClose}
        entityType={documentEntityType}
        entityId={documentEntityId}
        entityName={documentEntityName}
      />
    </>
  );
};

export default DurableLabAssetManagement;