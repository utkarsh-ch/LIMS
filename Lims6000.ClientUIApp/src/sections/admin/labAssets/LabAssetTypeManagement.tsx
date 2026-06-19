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
  Tabs,
} from 'antd';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';

import { useUnsavedChanges } from '../../../contexts/NavigationProtectionContext';
import { AdminSelectors } from '../../shared/types/common';
import CardSection from '../../shared/components/CardSection';
import PageHeader from '../../shared/components/PageHeader';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import { fetchLabAssetTypes, upsertLabAssetTypes } from './labAssetService';
import { LabAssetTypeRs, ReferenceStandardCompoundRs } from './types';
import DocumentManagerModal from './DocumentManagerModal';

const { Text } = Typography;

type AssetTypeTab = 'DurableAsset' | 'PurchasedReagent' | 'PreparedReagent';

const LabAssetTypeManagement: React.FC = () => {
  const { currentLab } = useLabContext();
  const [assetTypes, setAssetTypes] = useState<LabAssetTypeRs[]>([]);
  const [originalAssetTypes, setOriginalAssetTypes] = useState<LabAssetTypeRs[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredAssetTypes, setFilteredAssetTypes] = useState<LabAssetTypeRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);
  const [activeTab, setActiveTab] = useState<AssetTypeTab>('DurableAsset');

  // Edit mode state
  const [editMode, setEditMode] = useState<boolean>(false);

  // Modal state for adding/editing asset types
  const [modalVisible, setModalVisible] = useState<boolean>(false);
  const [editingAssetType, setEditingAssetType] = useState<LabAssetTypeRs | null>(null);
  const [form] = Form.useForm();

  // Document manager modal state
  const [documentModalVisible, setDocumentModalVisible] = useState<boolean>(false);
  const [documentEntityId, setDocumentEntityId] = useState<number>(0);
  const [documentEntityName, setDocumentEntityName] = useState<string>('');

  // Enhanced change detection: Edit mode OR actual data changes
  const hasDataChanges = useMemo(() => {
    // Only check for changes if both arrays have been loaded
    if (originalAssetTypes.length === 0 && assetTypes.length === 0) return false;
    return JSON.stringify(originalAssetTypes) !== JSON.stringify(assetTypes);
  }, [originalAssetTypes, assetTypes]);
  
  const hasUnsavedChanges = useMemo(() => {
    return editMode || hasDataChanges;
  }, [editMode, hasDataChanges]);

  // Save function with ref to avoid recreation
  const saveAllChanges = useCallback(async (): Promise<boolean> => {
    try {
      setSaving(true);

      // Get current state values directly from state
      const currentAssetTypes = assetTypes;
      const currentOriginalAssetTypes = originalAssetTypes;
      const currentEditMode = editMode;

      // Validation
      const validationErrors: string[] = [];
      currentAssetTypes.forEach((assetType, index) => {
        if (!assetType.category?.trim()) {
          validationErrors.push(`Asset Type #${index + 1}: Category is required`);
        }
        if (!assetType.effectiveOn) {
          validationErrors.push(`${assetType.category || `Asset Type #${index + 1}`}: Effective On date is required`);
        }

        // Validate Reference Standard Compounds
        if (assetType.assetType === 'PurchasedReagent' && assetType.referenceStandardCompoundRss) {
          const activeCompounds = assetType.referenceStandardCompoundRss.filter(c => c.active !== false);
          
          activeCompounds.forEach((compound, compoundIndex) => {
            const compoundPrefix = `${assetType.category || `Asset Type #${index + 1}`} - Compound #${compoundIndex + 1}`;
            
            if (!compound.standardCas?.trim()) {
              validationErrors.push(`${compoundPrefix}: CAS # is required`);
            }
            if (!compound.standardName?.trim()) {
              validationErrors.push(`${compoundPrefix}: Standard Name is required`);
            }
            if (!compound.nominalConcentration || compound.nominalConcentration <= 0) {
              validationErrors.push(`${compoundPrefix}: Nominal Concentration is required and must be greater than 0`);
            }
            if (compound.mixturePercent !== null && compound.mixturePercent !== undefined) {
              if (compound.mixturePercent < 0 || compound.mixturePercent > 100) {
                validationErrors.push(`${compoundPrefix}: Mixture % must be between 0 and 100`);
              }
            }
          });

          // Check for duplicate analytes within the same asset type
          const analyteIds = activeCompounds
            .filter(c => c.analyteId)
            .map(c => c.analyteId);
          const duplicateAnalytes = analyteIds.filter((id, index) => analyteIds.indexOf(id) !== index);
          if (duplicateAnalytes.length > 0) {
            validationErrors.push(`${assetType.category || `Asset Type #${index + 1}`}: Duplicate analytes found. Each analyte can only be associated once per asset type.`);
          }
        }

        // Validate that compounds are only on PurchasedReagent
        if (assetType.referenceStandardCompoundRss && assetType.referenceStandardCompoundRss.length > 0) {
          if (assetType.assetType !== 'PurchasedReagent') {
            validationErrors.push(`${assetType.category || `Asset Type #${index + 1}`}: Reference Standard Compounds can only be added to Purchased Reagent types`);
          }
        }
      });

      // Check for duplicate combinations
      const combinations = currentAssetTypes
        .filter(at => at.category?.trim())
        .map(at => ({
          key: `${at.category?.trim()}_${at.subCategory?.trim() || ''}_${at.subSubCategory?.trim() || ''}`.toLowerCase(),
          display: `${at.category}${at.subCategory ? ' / ' + at.subCategory : ''}${at.subSubCategory ? ' / ' + at.subSubCategory : ''}`
        }));
      const duplicateKeys = combinations.map(c => c.key).filter((key, index, arr) => arr.indexOf(key) !== index);
      if (duplicateKeys.length > 0) {
        const duplicateDisplays = combinations.filter(c => duplicateKeys.includes(c.key)).map(c => c.display);
        validationErrors.push(`Duplicate asset type combinations found: ${Array.from(new Set(duplicateDisplays)).join(', ')}`);
      }

      if (validationErrors.length > 0) {
        message.error(`Please fix the following errors:\n${validationErrors.join('\n')}`);
        return false;
      }

      if (!currentLab?.labId) {
        message.error('No lab context available');
        return false;
      }

      // Only save if there are actual changes
      if (currentEditMode || JSON.stringify(currentOriginalAssetTypes) !== JSON.stringify(currentAssetTypes)) {
        // Auto-set referenceStandard based on presence of active compounds
        const processedAssetTypes = currentAssetTypes.map(assetType => {
          if (assetType.assetType === 'PurchasedReagent' && assetType.referenceStandardCompoundRss) {
            const hasActiveCompounds = assetType.referenceStandardCompoundRss.some(c => c.active !== false);
            return { ...assetType, referenceStandard: hasActiveCompounds };
          }
          return assetType;
        });
        
        await upsertLabAssetTypes(processedAssetTypes, currentLab.labId);
        
        // Re-fetch data to get updated state
        const updatedAssetTypes = await fetchLabAssetTypes(currentLab.labId);
        setAssetTypes(updatedAssetTypes);
        setOriginalAssetTypes(JSON.parse(JSON.stringify(updatedAssetTypes)));
        
        message.success('Lab Asset Types saved successfully');
      }

      setEditMode(false);
      return true;
    } catch (error) {
      console.error('Error saving asset types:', error);
      message.error('Failed to save asset types');
      return false;
    } finally {
      setSaving(false);
    }
  }, [assetTypes, originalAssetTypes, editMode, currentLab?.labId]);

  // Register for navigation protection
  useUnsavedChanges(hasUnsavedChanges, saveAllChanges, 'LabAssetTypeManagement');

  // Load data
  useEffect(() => {
    const loadData = async () => {
      if (!currentLab?.labId) return;

      try {
        setLoading(true);
        setError(null);

        const [assetTypesData, selectorsData] = await Promise.all([
          fetchLabAssetTypes(currentLab.labId),
          fetchSelectors(currentLab.labId),
        ]);

        setAssetTypes(assetTypesData);
        setOriginalAssetTypes(JSON.parse(JSON.stringify(assetTypesData)));
        setSelectors(selectorsData);
      } catch (error) {
        console.error('Error loading data:', error);
        setError('Failed to load lab asset types');
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, [currentLab?.labId]);

  // Filter data based on search, active status, and current tab
  useEffect(() => {
    if (!assetTypes.length) return;

    let filtered = [...assetTypes];

    // Filter by asset type based on active tab
    filtered = filtered.filter(at => at.assetType === activeTab);

    // Filter by active status
    if (!showInactive) {
      filtered = filtered.filter(at => at.active !== false);
    }

    // Filter by search text
    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(at =>
        at.category?.toLowerCase().includes(searchLower) ||
        at.subCategory?.toLowerCase().includes(searchLower) ||
        at.subSubCategory?.toLowerCase().includes(searchLower) ||
        at.specification?.toLowerCase().includes(searchLower) ||
        at.storageConditions?.toLowerCase().includes(searchLower) ||
        at.concentrationUoM?.toLowerCase().includes(searchLower)
      );
    }

    setFilteredAssetTypes(filtered);
  }, [assetTypes, searchText, showInactive, activeTab]);

  // Handle entering edit mode
  const handleStartEdit = () => {
    setEditMode(true);
  };

  // Handle canceling edit mode
  const handleCancelEdit = () => {
    setAssetTypes(JSON.parse(JSON.stringify(originalAssetTypes)));
    setEditMode(false);
    setModalVisible(false);
    setEditingAssetType(null);
    form.resetFields();
    message.info('Changes discarded');
  };

  // Handle adding new asset type
  const handleAddAssetType = () => {
    if (!editMode) {
      message.warning('Enter edit mode to add new asset types');
      return;
    }

    if (!selectors) {
      message.warning('Loading configuration data, please wait...');
      return;
    }

    setEditingAssetType(null);
    form.resetFields();
    setModalVisible(true);
  };

  // Handle editing asset type
  const handleEditAssetType = (assetType: LabAssetTypeRs) => {
    if (!editMode) {
      message.warning('Enter edit mode to edit asset types');
      return;
    }

    if (!selectors) {
      message.warning('Loading configuration data, please wait...');
      return;
    }

    setEditingAssetType(assetType);
    form.setFieldsValue({
      category: assetType.category,
      subCategory: assetType.subCategory,
      subSubCategory: assetType.subSubCategory,
      specification: assetType.specification,
      storageConditions: assetType.storageConditions,
      concentrationUoM: assetType.concentrationUoM,
      effectiveOn: assetType.effectiveOn ? dayjs(assetType.effectiveOn) : null,
      active: assetType.active,
    });
    setModalVisible(true);
  };

  // Check for duplicate combination
  const checkDuplicateCombination = (values: any, currentId?: number) => {
    const isDuplicate = assetTypes.some(at => {
      // Skip if this is the same record we're editing
      if (currentId !== undefined && at.labAssetTypeId === currentId) {
        return false;
      }
      
      // Skip inactive records
      if (at.active === false) {
        return false;
      }
      
      // Compare all fields, treating empty/undefined/null as equivalent and removing spaces for assetType
      const categoryMatch = (at.category || '') === (values.category || '');
      const subCategoryMatch = (at.subCategory || '') === (values.subCategory || '');
      const subSubCategoryMatch = (at.subSubCategory || '') === (values.subSubCategory || '');
      const assetTypeMatch = (at.assetType || '').replace(/\s/g, '') === (values.assetType || '').replace(/\s/g, '');
      
      return categoryMatch && subCategoryMatch && subSubCategoryMatch && assetTypeMatch;
    });

    if (isDuplicate) {
      let categoryPath = values.category;
      if (values.subCategory) categoryPath += ' → ' + values.subCategory;
      if (values.subSubCategory) categoryPath += ' → ' + values.subSubCategory;
      
      const errorMessage = `A lab asset type with the combination '${categoryPath}' and Asset Type '${values.assetType}' already exists. This combination must be unique.`;
      message.error(errorMessage);
      return true;
    }
    return false;
  };

  // Handle modal OK
  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();

      // Check for duplicates before saving
      if (checkDuplicateCombination(values, editingAssetType?.labAssetTypeId)) {
        return;
      }

      const assetTypeData: LabAssetTypeRs = {
        labAssetTypeId: editingAssetType?.labAssetTypeId || 0,
        category: values.category,
        subCategory: values.subCategory || null,
        subSubCategory: values.subSubCategory || null,
        assetType: activeTab,
        specification: values.specification || null,
        storageConditions: values.storageConditions || null,
        concentrationUoM: values.concentrationUoM || null,
        effectiveOn: values.effectiveOn ? values.effectiveOn.toDate() : new Date(),
        referenceStandard: editingAssetType?.referenceStandard || false,
        active: values.active !== false,
        labId: currentLab?.labId || 0,
        referenceStandardCompoundRss: editingAssetType?.referenceStandardCompoundRss || [],
      };

      if (editingAssetType) {
        // Update existing asset type
        const updatedAssetTypes = assetTypes.map(at =>
          at.labAssetTypeId === editingAssetType.labAssetTypeId ? assetTypeData : at
        );
        setAssetTypes(updatedAssetTypes);
        message.success('Asset type updated successfully');
      } else {
        // Add new asset type
        setAssetTypes(prev => [...prev, assetTypeData]);
        message.success('Asset type added successfully');
      }

      setModalVisible(false);
      setEditingAssetType(null);
      form.resetFields();
    } catch (error) {
      console.error('Form validation failed:', error);
    }
  };

  const handleModalCancel = () => {
    setModalVisible(false);
    setEditingAssetType(null);
    form.resetFields();
  };

  // Handle deleting asset type
  const handleDeleteAssetType = (assetTypeId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to delete asset types');
      return;
    }

    const assetType = assetTypes.find(at => at.labAssetTypeId === assetTypeId);
    if (!assetType) {
      message.error('Asset type not found');
      return;
    }

    if (assetTypeId >= 0) {
      // Existing asset type - mark as inactive
      const updatedAssetTypes = assetTypes.map(at =>
        at.labAssetTypeId === assetTypeId ? { ...at, active: false } : at
      );
      setAssetTypes(updatedAssetTypes);
      message.success('Asset type marked as inactive');
    } else {
      // New asset type - remove from list
      const updatedAssetTypes = assetTypes.filter(at => at.labAssetTypeId !== assetTypeId);
      setAssetTypes(updatedAssetTypes);
      message.success('Asset type deleted successfully');
    }
  };

  // Handle toggling inactive items
  const handleShowInactiveChange = (checked: boolean) => {
    setShowInactive(checked);
  };

  // Handle adding/editing/deleting Reference Standard Compounds
  const handleAddCompound = (assetTypeId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to add compounds');
      return;
    }

    const newCompound: ReferenceStandardCompoundRs = {
      referenceStandardCompoundRsId: -Date.now(),
      labAssetTypeId: assetTypeId,
      standardCas: '',
      standardName: '',
      nominalConcentration: null,
      mixturePercent: null,
      analyteId: null,
      active: true,
    };

    setAssetTypes(prev => prev.map(at => {
      if (at.labAssetTypeId === assetTypeId) {
        return {
          ...at,
          referenceStandardCompoundRss: [
            ...(at.referenceStandardCompoundRss || []),
            newCompound
          ]
        };
      }
      return at;
    }));
  };

  const handleUpdateCompound = (assetTypeId: number, compoundId: number, field: string, value: any) => {
    setAssetTypes(prev => prev.map(at => {
      if (at.labAssetTypeId === assetTypeId) {
        return {
          ...at,
          referenceStandardCompoundRss: (at.referenceStandardCompoundRss || []).map(compound => 
            compound.referenceStandardCompoundRsId === compoundId
              ? { ...compound, [field]: value }
              : compound
          )
        };
      }
      return at;
    }));
  };

  const handleDeleteCompound = (assetTypeId: number, compoundId: number) => {
    setAssetTypes(prev => prev.map(at => {
      if (at.labAssetTypeId === assetTypeId) {
        const compound = at.referenceStandardCompoundRss?.find(c => c.referenceStandardCompoundRsId === compoundId);
        if (compound && compoundId >= 0) {
          // Existing compound - mark as inactive
          return {
            ...at,
            referenceStandardCompoundRss: (at.referenceStandardCompoundRss || []).map(c =>
              c.referenceStandardCompoundRsId === compoundId ? { ...c, active: false } : c
            )
          };
        } else {
          // New compound - remove from list
          return {
            ...at,
            referenceStandardCompoundRss: (at.referenceStandardCompoundRss || []).filter(c => 
              c.referenceStandardCompoundRsId !== compoundId
            )
          };
        }
      }
      return at;
    }));
  };

  // Render expanded row with Reference Standard Compounds
  const expandedRowRender = (record: LabAssetTypeRs) => {
    if (record.assetType !== 'PurchasedReagent') {
      return null;
    }

    const compounds = record.referenceStandardCompoundRss || [];
    const activeCompounds = showInactive ? compounds : compounds.filter(c => c.active !== false);

    const compoundColumns: ColumnsType<ReferenceStandardCompoundRs> = [
      {
        title: 'CAS #',
        dataIndex: 'standardCas',
        key: 'standardCas',
        width: 150,
        render: (text, compound) => editMode ? (
          <Input
            value={text}
            onChange={(e) => handleUpdateCompound(record.labAssetTypeId, compound.referenceStandardCompoundRsId, 'standardCas', e.target.value)}
            maxLength={150}
            placeholder="Enter CAS #"
            style={{ opacity: compound.active === false ? 0.5 : 1 }}
          />
        ) : (
          <span style={{ opacity: compound.active === false ? 0.5 : 1 }}>{text || '-'}</span>
        ),
      },
      {
        title: 'Standard Name',
        dataIndex: 'standardName',
        key: 'standardName',
        width: 200,
        render: (text, compound) => editMode ? (
          <Input
            value={text}
            onChange={(e) => handleUpdateCompound(record.labAssetTypeId, compound.referenceStandardCompoundRsId, 'standardName', e.target.value)}
            maxLength={150}
            placeholder="Enter standard name"
            style={{ opacity: compound.active === false ? 0.5 : 1 }}
          />
        ) : (
          <span style={{ opacity: compound.active === false ? 0.5 : 1 }}>{text || '-'}</span>
        ),
      },
      {
        title: 'Nominal Concentration',
        dataIndex: 'nominalConcentration',
        key: 'nominalConcentration',
        width: 150,
        render: (value, compound) => editMode ? (
          <Input
            type="number"
            value={value || ''}
            onChange={(e) => handleUpdateCompound(record.labAssetTypeId, compound.referenceStandardCompoundRsId, 'nominalConcentration', e.target.value ? parseFloat(e.target.value) : null)}
            placeholder="Enter concentration"
            style={{ opacity: compound.active === false ? 0.5 : 1 }}
          />
        ) : (
          <span style={{ opacity: compound.active === false ? 0.5 : 1 }}>{value || '-'}</span>
        ),
      },
      {
        title: 'Mixture %',
        dataIndex: 'mixturePercent',
        key: 'mixturePercent',
        width: 100,
        render: (value, compound) => editMode ? (
          <Input
            type="number"
            value={value || ''}
            onChange={(e) => handleUpdateCompound(record.labAssetTypeId, compound.referenceStandardCompoundRsId, 'mixturePercent', e.target.value ? parseInt(e.target.value) : null)}
            min={0}
            max={100}
            placeholder="0-100"
            style={{ opacity: compound.active === false ? 0.5 : 1 }}
          />
        ) : (
          <span style={{ opacity: compound.active === false ? 0.5 : 1 }}>{value || '-'}</span>
        ),
      },
      {
        title: 'Analyte',
        dataIndex: 'analyteId',
        key: 'analyteId',
        width: 200,
        render: (value, compound) => editMode ? (
          <Select
            value={value}
            onChange={(val) => handleUpdateCompound(record.labAssetTypeId, compound.referenceStandardCompoundRsId, 'analyteId', val)}
            placeholder="Select analyte"
            style={{ width: '100%', opacity: compound.active === false ? 0.5 : 1 }}
            showSearch
            filterOption={(input, option) =>
              (option?.label ?? '').toLowerCase().includes(input.toLowerCase())
            }
            options={selectors?.compounds?.map(c => ({
              value: c.id,
              label: c.label
            })) || []}
          />
        ) : (
          <span style={{ opacity: compound.active === false ? 0.5 : 1 }}>
            {selectors?.compounds?.find(c => c.id === value)?.label || '-'}
          </span>
        ),
      },
      {
        title: 'Status',
        dataIndex: 'active',
        key: 'active',
        width: 80,
        render: (active) => (
          <Text type={active === false ? 'secondary' : undefined}>
            {active === false ? 'Inactive' : 'Active'}
          </Text>
        ),
      },
      {
        title: 'Actions',
        key: 'actions',
        width: 80,
        render: (_, compound) => (
          <Popconfirm
            title={`Are you sure you want to ${compound.referenceStandardCompoundRsId >= 0 ? 'deactivate' : 'delete'} this compound?`}
            onConfirm={() => handleDeleteCompound(record.labAssetTypeId, compound.referenceStandardCompoundRsId)}
            okText="Yes"
            cancelText="No"
            disabled={!editMode}
          >
            <Button
              type="link"
              icon={<DeleteOutlined />}
              danger
              disabled={!editMode || compound.active === false}
              size="small"
            />
          </Popconfirm>
        ),
      },
    ];

    return (
      <>
      <div style={{ margin: '16px 0' }}>
        <div style={{ marginBottom: 8, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Text strong>Reference Standard Compounds</Text>
          <Button
            type="primary"
            size="small"
            icon={<PlusOutlined />}
            onClick={() => handleAddCompound(record.labAssetTypeId)}
            disabled={!editMode}
          >
            Add Compound
          </Button>
        </div>
        <Table
          columns={compoundColumns}
          dataSource={activeCompounds}
          rowKey="referenceStandardCompoundRsId"
          pagination={false}
          size="small"
        />
      </div>
      </>
    );
  };

  // Document manager handlers
  const handleShowDocuments = (assetTypeId: number, assetTypeName: string) => {
    // If modal is already open but for a different entity, just update the entity
    if (documentModalVisible && documentEntityId !== assetTypeId) {
      setDocumentEntityId(assetTypeId);
      setDocumentEntityName(assetTypeName);
    } else {
      // Open modal for new entity
      setDocumentEntityId(assetTypeId);
      setDocumentEntityName(assetTypeName);
      setDocumentModalVisible(true);
    }
  };

  const handleDocumentModalClose = (visible: boolean) => {
    setDocumentModalVisible(visible);
    if (!visible) {
      // Only reset entity info when modal is actually closed
      setDocumentEntityId(0);
      setDocumentEntityName('');
    }
  };

  const baseColumns: ColumnsType<LabAssetTypeRs> = [
    {
      title: 'Category',
      dataIndex: 'category',
      key: 'category',
      width: 200,
      sorter: (a, b) => (a.category || '').localeCompare(b.category || ''),
      render: (text, record) => (
        <span style={{ opacity: record.active === false ? 0.5 : 1 }}>
          {text}
          {record.active === false && <Text type="secondary"> (Inactive)</Text>}
        </span>
      ),
    },
    {
      title: 'Sub Category',
      dataIndex: 'subCategory',
      key: 'subCategory',
      width: 150,
      render: (text) => text || '-',
    },
    {
      title: 'Sub Sub Category',
      dataIndex: 'subSubCategory',
      key: 'subSubCategory',
      width: 150,
      render: (text) => text || '-',
    },
    {
      title: 'Specification',
      dataIndex: 'specification',
      key: 'specification',
      width: 200,
      render: (text) => text || '-',
    },
    {
      title: 'Storage Conditions',
      dataIndex: 'storageConditions',
      key: 'storageConditions',
      width: 200,
      render: (text) => text || '-',
    },
    {
      title: 'Reference Standard',
      dataIndex: 'referenceStandard',
      key: 'referenceStandard',
      width: 120,
      render: (value) => value ? 'Yes' : 'No',
    },
    {
      title: 'Concentration UoM',
      dataIndex: 'concentrationUoM',
      key: 'concentrationUoM',
      width: 150,
      render: (text) => text || '-',
    },
    {
      title: 'Effective On',
      dataIndex: 'effectiveOn',
      key: 'effectiveOn',
      width: 120,
      render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      sorter: (a, b) => {
        const aDate = a.effectiveOn ? new Date(a.effectiveOn).getTime() : 0;
        const bDate = b.effectiveOn ? new Date(b.effectiveOn).getTime() : 0;
        return aDate - bDate;
      },
    },
    {
      title: 'Status',
      dataIndex: 'active',
      key: 'active',
      width: 80,
      render: (active) => (
        <Text type={active === false ? 'secondary' : undefined}>
          {active === false ? 'Inactive' : 'Active'}
        </Text>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 160,
      render: (_, record) => (
        <Space size="small">
          <Button
            type="link"
            icon={<EditOutlined />}
            onClick={() => handleEditAssetType(record)}
            disabled={!editMode}
            size="small"
          />
          <Button
            type="link"
            icon={<PaperClipOutlined />}
            onClick={() => handleShowDocuments(record.labAssetTypeId, `${record.category} - ${record.assetType}`)}
            size="small"
            style={{ color: '#1890ff' }}
            title="Manage Documents"
          />
          <Popconfirm
            title={`Are you sure you want to ${record.labAssetTypeId >= 0 ? 'deactivate' : 'delete'} this asset type?`}
            onConfirm={() => handleDeleteAssetType(record.labAssetTypeId)}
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
        </Space>
      ),
    },
  ];

  // Create columns based on active tab
  const columns = useMemo(() => {
    if (activeTab === 'DurableAsset' || activeTab === 'PreparedReagent') {
      // Remove Reference Standard and Concentration UoM columns for Durable Assets and Prepared Reagents
      return baseColumns.filter(col => 
        col.key !== 'referenceStandard' && col.key !== 'concentrationUoM'
      );
    } else if (activeTab === 'PurchasedReagent') {
      // Remove Reference Standard column for Purchased Reagents (it's auto-managed)
      return baseColumns.filter(col => col.key !== 'referenceStandard');
    }
    return baseColumns;
  }, [activeTab, baseColumns]);

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
        <div style={{ marginTop: 16 }}>Loading lab asset types...</div>
      </div>
    );
  }

  if (error) {
    return (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        style={{ margin: '20px' }}
      />
    );
  }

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
            style={{ backgroundColor: '#52c41a', borderColor: '#52c41a' }}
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

  const actionsExtra = (
    <Space>
      <Input
        placeholder="Search asset types"
        prefix={<SearchOutlined />}
        value={searchText}
        onChange={e => setSearchText(e.target.value)}
        style={{ width: 250 }}
        allowClear
        disabled={saving}
      />
      <Button
        type="primary"
        icon={<PlusOutlined />}
        onClick={handleAddAssetType}
        disabled={!editMode}
      >
        Add Asset Type
      </Button>
      {renderEditModeControls()}
    </Space>
  );

  return (
    <>
    <PageHeader
      title="Lab Asset Types"
      subtitle="Manage laboratory asset type catalog"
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

    <CardSection title="Lab Asset Types" extra={actionsExtra}>
      <Tabs
        activeKey={activeTab}
        onChange={(key) => setActiveTab(key as AssetTypeTab)}
        items={[
          {
            key: 'DurableAsset',
            label: 'Durable Assets',
            children: (
              <>
                <div style={{ marginBottom: 16, textAlign: 'right' }}>
                  <Checkbox
                    checked={showInactive}
                    onChange={e => handleShowInactiveChange(e.target.checked)}
                  >
                    Show Inactive
                  </Checkbox>
                </div>
                <Spin spinning={loading}>
                  <Table
                    columns={columns}
                    dataSource={filteredAssetTypes}
                    rowKey="labAssetTypeId"
                    pagination={{
                      showSizeChanger: true,
                      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} asset types`,
                    }}
                    size="middle"
                  />
                </Spin>
              </>
            ),
          },
          {
            key: 'PurchasedReagent',
            label: 'Purchased Reagents',
            children: (
              <>
                <div style={{ marginBottom: 16, textAlign: 'right' }}>
                  <Checkbox
                    checked={showInactive}
                    onChange={e => handleShowInactiveChange(e.target.checked)}
                  >
                    Show Inactive
                  </Checkbox>
                </div>
                <Spin spinning={loading}>
                  <Table
                    columns={columns}
                    dataSource={filteredAssetTypes}
                    rowKey="labAssetTypeId"
                    expandable={{
                      expandedRowRender,
                      rowExpandable: (record) => record.assetType === 'PurchasedReagent',
                    }}
                    pagination={{
                      showSizeChanger: true,
                      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} asset types`,
                    }}
                    size="middle"
                  />
                </Spin>
              </>
            ),
          },
          {
            key: 'PreparedReagent',
            label: 'Prepared Reagents',
            children: (
              <>
                <div style={{ marginBottom: 16, textAlign: 'right' }}>
                  <Checkbox
                    checked={showInactive}
                    onChange={e => handleShowInactiveChange(e.target.checked)}
                  >
                    Show Inactive
                  </Checkbox>
                </div>
                <Spin spinning={loading}>
                  <Table
                    columns={columns}
                    dataSource={filteredAssetTypes}
                    rowKey="labAssetTypeId"
                    pagination={{
                      showSizeChanger: true,
                      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} asset types`,
                    }}
                    size="middle"
                  />
                </Spin>
              </>
            ),
          },
        ]}
      />
    </CardSection>

    <Modal
      title={editingAssetType ? 'Edit Asset Type' : 'Add New Asset Type'}
      open={modalVisible}
      onOk={handleModalOk}
      onCancel={handleModalCancel}
      width={600}
      destroyOnClose
      confirmLoading={saving}
    >
      <Form
        form={form}
        layout="vertical"
        initialValues={{
          active: true,
        }}
      >
        <Form.Item
          name="category"
          label="Category"
          rules={[{ required: true, message: 'Category is required' }]}
        >
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="subCategory" label="Sub Category">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="subSubCategory" label="Sub Sub Category">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="specification" label="Specification">
          <Input.TextArea rows={2} maxLength={250} />
        </Form.Item>

        <Form.Item name="storageConditions" label="Storage Conditions">
          <Input.TextArea rows={2} maxLength={250} />
        </Form.Item>

        {activeTab === 'PurchasedReagent' && (
          <Form.Item name="concentrationUoM" label="Concentration UoM">
            <Input maxLength={250} />
          </Form.Item>
        )}

        <Form.Item
          name="effectiveOn"
          label="Effective On"
          rules={[{ required: true, message: 'Effective On date is required' }]}
        >
          <DatePicker style={{ width: '100%' }} />
        </Form.Item>


        <Form.Item name="active" valuePropName="checked">
          <Checkbox>Active</Checkbox>
        </Form.Item>
      </Form>
    </Modal>

    {/* Document Manager Modal */}
    <DocumentManagerModal
      visible={documentModalVisible}
      onVisibleChange={handleDocumentModalClose}
      entityType="LabAssetType"
      entityId={documentEntityId}
      entityName={documentEntityName}
    />
    </>
  );
};

export default LabAssetTypeManagement;