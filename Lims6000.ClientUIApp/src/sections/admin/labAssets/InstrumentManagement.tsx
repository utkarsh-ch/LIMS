import React, { useState, useEffect, useCallback } from 'react';

import {
  SearchOutlined,
  PlusOutlined,
  SettingOutlined,
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  PaperClipOutlined,
  ToolOutlined,
  DeleteOutlined,
  ExperimentOutlined,
} from '@ant-design/icons';
import { 
  Typography, 
  Spin, 
  Alert, 
  Tabs, 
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
  Tooltip,
  Tag,
} from 'antd';

import { useUnsavedChanges } from '../../../contexts/NavigationProtectionContext';
import { AdminSelectors } from '../../shared/types/common';
import CardSection from '../../shared/components/CardSection';
import PageHeader from '../../shared/components/PageHeader';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import { fetchInstrumentTypes, upsertInstrumentTypes, addInstrumentCalibration } from './labAssetService';
import { InstrumentTypeRs, InstrumentRs, InstrumentPeripheralRs, AddInstrumentCalibrationRequest } from './types';
import DocumentManagerModal from './DocumentManagerModal';
import InstrumentEditModal from './InstrumentEditModal';
import PeripheralEditModal from './PeripheralEditModal';
import InstrumentCalibrationModal from './InstrumentCalibrationModal';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';

const { Text } = Typography;
const { Option } = Select;

// Enhanced interfaces for the hierarchical data structure
interface EnhancedInstrumentPeripheral extends InstrumentPeripheralRs {
  uniqueId: string;
}

interface EnhancedInstrument extends InstrumentRs {
  uniqueId: string;
  instrumentPeripheralRss: EnhancedInstrumentPeripheral[];
}

interface EnhancedInstrumentType extends InstrumentTypeRs {
  instrumentRss: EnhancedInstrument[];
}

interface PeripheralModalData {
  visible: boolean;
  peripheral: EnhancedInstrumentPeripheral | null;
  instrumentName: string;
}

interface InstrumentTypeModalData {
  visible: boolean;
  editing: EnhancedInstrumentType | null;
  isNew: boolean;
}

interface InstrumentModalData {
  visible: boolean;
  instrument: EnhancedInstrument | null;
  instrumentTypeName: string;
}

const InstrumentManagement: React.FC = () => {
  const { currentLab } = useLabContext();
  const [instrumentTypes, setInstrumentTypes] = useState<EnhancedInstrumentType[]>([]);
  const [originalData, setOriginalData] = useState<EnhancedInstrumentType[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredData, setFilteredData] = useState<EnhancedInstrumentType[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Edit mode state
  const [editMode, setEditMode] = useState<boolean>(false);

  // Document manager modal state
  const [documentModalVisible, setDocumentModalVisible] = useState<boolean>(false);
  const [documentEntityId, setDocumentEntityId] = useState<number>(0);
  const [documentEntityName, setDocumentEntityName] = useState<string>('');
  const [documentEntityType, setDocumentEntityType] = useState<'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument'>('LabAsset');

  // Modal states
  const [instrumentTypeModal, setInstrumentTypeModal] = useState<InstrumentTypeModalData>({
    visible: false,
    editing: null,
    isNew: false,
  });
  const [instrumentModal, setInstrumentModal] = useState<InstrumentModalData>({
    visible: false,
    instrument: null,
    instrumentTypeName: '',
  });
  const [peripheralModal, setPeripheralModal] = useState<PeripheralModalData>({
    visible: false,
    peripheral: null,
    instrumentName: '',
  });
  const [calibrationModal, setCalibrationModal] = useState<{
    visible: boolean;
    instrumentId: number;
    instrumentName: string;
  }>({
    visible: false,
    instrumentId: 0,
    instrumentName: '',
  });

  // Form instances
  const [instrumentTypeForm] = Form.useForm();

  // Enhanced change detection
  const hasDataChanges = JSON.stringify(originalData) !== JSON.stringify(instrumentTypes);
  const hasUnsavedChanges = editMode || hasDataChanges;

  // Generate unique IDs for tracking
  const generateUniqueId = () => `temp_${Date.now()}_${Math.random()}`;

  // Save function
  const saveAllChanges = useCallback(async (): Promise<boolean> => {
    try {
      setSaving(true);

      // Validation
      const validationErrors: string[] = [];
      instrumentTypes.forEach((instrumentType, index) => {
        if (!instrumentType.name?.trim()) {
          validationErrors.push(`Instrument Type #${index + 1}: Name is required`);
        }
        if (!instrumentType.measurementType?.trim()) {
          validationErrors.push(`${instrumentType.name || `Instrument Type #${index + 1}`}: Measurement Type is required`);
        }
        if (!instrumentType.dataFolder?.trim()) {
          validationErrors.push(`${instrumentType.name || `Instrument Type #${index + 1}`}: Data Folder is required`);
        }
        if (!instrumentType.instrumentFileParser || instrumentType.instrumentFileParser.trim() === '') {
          validationErrors.push(`${instrumentType.name || `Instrument Type #${index + 1}`}: File Parser is required`);
        }

        instrumentType.instrumentRss?.forEach((instrument, instIndex) => {
          if (!instrument.name?.trim()) {
            validationErrors.push(`${instrumentType.name}: Instrument #${instIndex + 1} name is required`);
          }
        });
      });

      if (validationErrors.length > 0) {
        message.error(`Cannot save: ${validationErrors.join(', ')}`);
        return false;
      }

      // Filter items that need saving
      const itemsToSave = instrumentTypes.filter(instrumentType => {
        if (instrumentType.instrumentTypeId <= 0) return true;

        const originalItem = originalData.find(
          orig => orig.instrumentTypeId === instrumentType.instrumentTypeId
        );
        return originalItem && JSON.stringify(originalItem) !== JSON.stringify(instrumentType);
      });

      if (itemsToSave.length === 0) {
        message.info('No changes to save');
        return true;
      }

      // Clean up uniqueId fields before saving
      const cleanedItemsToSave = itemsToSave.map(instrumentType => ({
        ...instrumentType,
        instrumentRss: instrumentType.instrumentRss?.map(instrument => ({
          ...instrument,
          instrumentPeripheralRss: instrument.instrumentPeripheralRss?.map(peripheral => {
            const { uniqueId, ...cleanPeripheral } = peripheral;
            return cleanPeripheral;
          }),
        })),
      }));

      console.log('Saving items:', cleanedItemsToSave);
      const savedItems = await upsertInstrumentTypes(cleanedItemsToSave);
      console.log('Server response:', savedItems);

      let updatedTypes = [...instrumentTypes];
      savedItems.forEach(savedItem => {
        const index = updatedTypes.findIndex(
          item =>
            item.instrumentTypeId === savedItem.instrumentTypeId ||
            (item.instrumentTypeId < 0 && item.name === savedItem.name)
        );

        if (index >= 0) {
          // Add uniqueId back to the saved data
          const enhancedSavedItem: EnhancedInstrumentType = {
            ...savedItem,
            instrumentRss: savedItem.instrumentRss?.map(instrument => ({
              ...instrument,
              uniqueId: generateUniqueId(),
              instrumentPeripheralRss: instrument.instrumentPeripheralRss?.map(peripheral => ({
                ...peripheral,
                uniqueId: generateUniqueId(),
              })) || [],
            })) || [],
          };
          updatedTypes[index] = enhancedSavedItem;
        }
      });

      setInstrumentTypes(updatedTypes);
      setOriginalData(JSON.parse(JSON.stringify(updatedTypes)));
      setEditMode(false);

      message.success(`Successfully saved ${itemsToSave.length} instrument type(s)`);
      return true;
    } catch (error: any) {
      console.error('Save failed:', error);
      message.error(`Failed to save changes: ${error.message}`);
      return false;
    } finally {
      setSaving(false);
    }
  }, [instrumentTypes, originalData]);

  // Register for navigation protection
  useUnsavedChanges(hasUnsavedChanges, saveAllChanges, 'InstrumentManagement');

  // Debug change detection
  useEffect(() => {
    console.log('🔍 Change detection:', {
      editMode,
      hasDataChanges,
      hasUnsavedChanges,
      originalCount: originalData.length,
      currentCount: instrumentTypes.length,
    });
  }, [
    editMode,
    hasDataChanges,
    hasUnsavedChanges,
    originalData.length,
    instrumentTypes.length,
  ]);

  // Handle entering edit mode
  const handleStartEdit = () => {
    console.log('📝 Entering edit mode');
    setEditMode(true);
  };

  // Handle canceling edit mode
  const handleCancelEdit = () => {
    console.log('❌ Canceling edit mode');
    // Restore original data
    setInstrumentTypes(JSON.parse(JSON.stringify(originalData)));
    setEditMode(false);
    message.info('Changes discarded');
  };

  // Load data
  useEffect(() => {
    const loadData = async () => {
      try {
        if (!currentLab) {
          console.error('No lab context available');
          return;
        }

        setLoading(true);
        const [instrumentTypesData, selectorsData] = await Promise.all([
          fetchInstrumentTypes(),
          fetchSelectors(currentLab.labId),
        ]);

        // Enhance data with unique IDs
        const enhancedData: EnhancedInstrumentType[] = instrumentTypesData.map(instrumentType => ({
          ...instrumentType,
          instrumentRss: instrumentType.instrumentRss?.map(instrument => ({
            ...instrument,
            uniqueId: generateUniqueId(),
            instrumentPeripheralRss: instrument.instrumentPeripheralRss?.map(peripheral => ({
              ...peripheral,
              uniqueId: generateUniqueId(),
            })) || [],
          })) || [],
        }));

        setInstrumentTypes(enhancedData);
        setOriginalData(JSON.parse(JSON.stringify(enhancedData)));
        setSelectors(selectorsData);
        setError(null);
      } catch (err: any) {
        setError(err.message || 'Failed to load instrument types');
        message.error('Failed to load instrument types');
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  // Filter instrument types based on search text and active status
  useEffect(() => {
    if (!instrumentTypes.length) return;

    let filtered = [...instrumentTypes];

    if (!showInactive) {
      filtered = filtered.filter(type => type.active !== false);
    }

    if (searchText) {
      filtered = filtered.filter(
        type =>
          type.name?.toLowerCase().includes(searchText.toLowerCase()) ||
          type.measurementType?.toLowerCase().includes(searchText.toLowerCase()) ||
          type.dataFolder?.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    setFilteredData(filtered);
  }, [searchText, instrumentTypes, showInactive]);

  // Handle creating a new instrument type
  const handleAddInstrumentType = () => {
    if (!editMode) {
      message.warning('Enter edit mode to add new instrument types');
      return;
    }

    const newInstrumentType: EnhancedInstrumentType = {
      instrumentTypeId: 0,
      name: '',
      measurementType: '',
      dataFolder: '',
      peakAreaSaturationThreshold: null,
      instrumentFileParser: null,
      active: true,
      labId: currentLab?.labId || 0,
      instrumentRss: [],
      instrumentTypeAnalyteRss: [],
    };

    setInstrumentTypeModal({
      visible: true,
      editing: newInstrumentType,
      isNew: true,
    });
  };

  // Handle editing an existing instrument type
  const handleEditInstrumentType = (instrumentType: EnhancedInstrumentType) => {
    console.log('Edit instrument type clicked:', instrumentType);
    if (!editMode) {
      message.warning('Enter edit mode to edit instrument types');
      return;
    }

    console.log('Opening instrument type modal with:', instrumentType);
    setInstrumentTypeModal({
      visible: true,
      editing: { ...instrumentType },
      isNew: false,
    });
  };

  // Handle creating a new instrument for a specific instrument type
  const handleAddInstrument = (instrumentTypeId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to add new instruments');
      return;
    }

    const instrumentType = instrumentTypes.find(type => type.instrumentTypeId === instrumentTypeId);
    if (!instrumentType) {
      message.error('Instrument type not found');
      return;
    }

    const newInstrument: EnhancedInstrument = {
      instrumentId: 0,
      instrumentTypeId: instrumentTypeId,
      name: '',
      lastPM: null,
      nextPm: null,
      outOfService: false,
      active: true,
      uniqueId: generateUniqueId(),
      instrumentPeripheralRss: [],
    };

    setInstrumentModal({
      visible: true,
      instrument: newInstrument,
      instrumentTypeName: instrumentType.name || 'Unknown',
    });
  };

  // Handle editing an existing instrument
  const handleEditInstrument = (instrument: EnhancedInstrument) => {
    if (!editMode) {
      message.warning('Enter edit mode to edit instruments');
      return;
    }

    const instrumentType = instrumentTypes.find(type => type.instrumentTypeId === instrument.instrumentTypeId);
    if (!instrumentType) {
      message.error('Instrument type not found');
      return;
    }

    setInstrumentModal({
      visible: true,
      instrument: { ...instrument },
      instrumentTypeName: instrumentType.name || 'Unknown',
    });
  };

  // Handle creating a new peripheral for a specific instrument
  const handleAddPeripheral = (instrumentId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to add peripherals');
      return;
    }

    const instrument = instrumentTypes
      .flatMap(type => type.instrumentRss)
      .find(inst => inst.instrumentId === instrumentId);

    if (!instrument) {
      message.error('Instrument not found');
      return;
    }

    const newPeripheral: EnhancedInstrumentPeripheral = {
      instrumentPeripheralId: 0,
      instrumentId: instrumentId,
      durableLabAssetId: null,
      peripheralType: '',
      uniqueId: generateUniqueId(),
    };

    setPeripheralModal({
      visible: true,
      peripheral: newPeripheral,
      instrumentName: instrument.name || 'Unknown',
    });
  };

  // Handle deleting an instrument
  const handleDeleteInstrument = (instrumentId: number, instrumentTypeId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to delete instruments');
      return;
    }

    const instrument = instrumentTypes
      .flatMap(type => type.instrumentRss)
      .find(inst => inst.instrumentId === instrumentId);

    if (!instrument) {
      message.error('Instrument not found');
      return;
    }

    if (instrumentId > 0) {
      message.error('Cannot delete existing instrument. Set it to inactive instead.');
      return;
    }

    if (instrument.instrumentPeripheralRss && instrument.instrumentPeripheralRss.length > 0) {
      message.error('Cannot delete instrument with associated peripherals');
      return;
    }

    setInstrumentTypes(prev => prev.map(type => 
      type.instrumentTypeId === instrumentTypeId 
        ? { ...type, instrumentRss: type.instrumentRss.filter(inst => inst.instrumentId !== instrumentId) }
        : type
    ));

    message.success('Instrument deleted successfully');
  };

  // Document manager functions
  const handleShowDocuments = (entityId: number, entityName: string, entityType: 'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument') => {
    setDocumentEntityId(entityId);
    setDocumentEntityName(entityName);
    setDocumentEntityType(entityType);
    setDocumentModalVisible(true);
  };

  const handleCloseDocuments = () => {
    setDocumentModalVisible(false);
    setDocumentEntityId(0);
    setDocumentEntityName('');
  };

  // Handle deleting an instrument type
  const handleDeleteInstrumentType = (instrumentTypeId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to delete instrument types');
      return;
    }

    const instrumentType = instrumentTypes.find(t => t.instrumentTypeId === instrumentTypeId);

    if (!instrumentType) {
      message.error('Instrument type not found');
      return;
    }

    if (instrumentTypeId > 0) {
      message.error('Cannot delete existing instrument type. Set it to inactive instead.');
      return;
    }

    if (instrumentType.instrumentRss && instrumentType.instrumentRss.length > 0) {
      message.error('Cannot delete instrument type with associated instruments');
      return;
    }

    setInstrumentTypes(prev => prev.filter(t => t.instrumentTypeId !== instrumentTypeId));
    message.success('Instrument type deleted successfully');
  };

  // Handle toggling inactive items
  const handleShowInactiveChange = (checked: boolean) => {
    setShowInactive(checked);
  };

  // Handle instrument type modal save
  const handleInstrumentTypeSave = (instrumentType: EnhancedInstrumentType) => {
    if (instrumentTypeModal.isNew) {
      setInstrumentTypes(prev => [...prev, instrumentType]);
      message.success('Instrument type added successfully');
    } else {
      setInstrumentTypes(prev => prev.map(type => 
        type.instrumentTypeId === instrumentType.instrumentTypeId ? instrumentType : type
      ));
      message.success('Instrument type updated successfully');
    }

    setInstrumentTypeModal({
      visible: false,
      editing: null,
      isNew: false,
    });
  };

  // Handle instrument modal save
  const handleInstrumentSave = (instrument: InstrumentRs) => {
    const isNew = !instrumentModal.instrument || instrumentModal.instrument.instrumentId <= 0;
    
    setInstrumentTypes(prev => prev.map(type => {
      if (type.instrumentTypeId === instrument.instrumentTypeId) {
        if (isNew) {
          return {
            ...type,
            instrumentRss: [...type.instrumentRss, instrument as EnhancedInstrument]
          };
        } else {
          return {
            ...type,
            instrumentRss: type.instrumentRss.map(inst => 
              inst.instrumentId === instrument.instrumentId ? instrument as EnhancedInstrument : inst
            )
          };
        }
      }
      return type;
    }));
  };

  // Handle instrument modal close
  const handleInstrumentModalClose = () => {
    setInstrumentModal({
      visible: false,
      instrument: null,
      instrumentTypeName: '',
    });
  };

  // Handle modal cancellations
  const handleInstrumentTypeCancel = () => {
    setInstrumentTypeModal({
      visible: false,
      editing: null,
      isNew: false,
    });
    instrumentTypeForm.resetFields();
  };


  // Handle peripheral modal save
  const handlePeripheralSave = (peripheral: InstrumentPeripheralRs) => {
    const isNew = !peripheralModal.peripheral || peripheralModal.peripheral.instrumentPeripheralId <= 0;
    
    setInstrumentTypes(prev => prev.map(type => ({
      ...type,
      instrumentRss: type.instrumentRss.map(instrument =>
        instrument.instrumentId === peripheral.instrumentId
          ? {
              ...instrument,
              instrumentPeripheralRss: isNew
                ? [...instrument.instrumentPeripheralRss, { 
                    ...peripheral, 
                    uniqueId: (peripheralModal.peripheral as EnhancedInstrumentPeripheral)?.uniqueId || generateUniqueId()
                  } as EnhancedInstrumentPeripheral]
                : instrument.instrumentPeripheralRss.map(p => 
                    p.uniqueId === (peripheralModal.peripheral as EnhancedInstrumentPeripheral)?.uniqueId 
                      ? { ...peripheral, uniqueId: p.uniqueId } as EnhancedInstrumentPeripheral 
                      : p
                  )
            }
          : instrument
      )
    })));
  };

  // Handle peripheral modal close
  const handlePeripheralModalClose = () => {
    setPeripheralModal({
      visible: false,
      peripheral: null,
      instrumentName: '',
    });
  };

  // Handle peripheral edit
  const handleEditPeripheral = (peripheral: EnhancedInstrumentPeripheral) => {
    if (!editMode) {
      message.warning('Enter edit mode to edit peripherals');
      return;
    }

    const instrument = instrumentTypes
      .flatMap(type => type.instrumentRss)
      .find(inst => inst.instrumentId === peripheral.instrumentId);

    if (!instrument) {
      message.error('Instrument not found');
      return;
    }

    setPeripheralModal({
      visible: true,
      peripheral: { ...peripheral },
      instrumentName: instrument.name || 'Unknown',
    });
  };

  // Handle peripheral delete
  const handleDeletePeripheral = (peripheralId: number, instrumentId: number) => {
    setInstrumentTypes(prev => prev.map(type => ({
      ...type,
      instrumentRss: type.instrumentRss.map(instrument =>
        instrument.instrumentId === instrumentId
          ? {
              ...instrument,
              instrumentPeripheralRss: instrument.instrumentPeripheralRss.filter(p =>
                p.instrumentPeripheralId !== peripheralId
              )
            }
          : instrument
      )
    })));

    message.success('Peripheral deleted successfully');
  };

  // Handle opening calibration modal
  const handleAddCalibration = (instrumentId: number) => {
    const instrument = instrumentTypes
      .flatMap(type => type.instrumentRss)
      .find(inst => inst.instrumentId === instrumentId);

    if (!instrument) {
      message.error('Instrument not found');
      return;
    }

    if (instrumentId <= 0) {
      message.error('Cannot add calibration to unsaved instrument. Please save the instrument first.');
      return;
    }

    setCalibrationModal({
      visible: true,
      instrumentId: instrumentId,
      instrumentName: instrument.name || 'Unknown',
    });
  };

  // Handle saving calibration
  const handleSaveCalibration = async (request: AddInstrumentCalibrationRequest) => {
    try {
      const savedCalibration = await addInstrumentCalibration(request);

      // Update the instrument's lastCalibratedOn date
      setInstrumentTypes(prev => prev.map(type => ({
        ...type,
        instrumentRss: type.instrumentRss.map(instrument =>
          instrument.instrumentId === request.instrumentId
            ? { ...instrument, lastPM: request.calibrationDate }
            : instrument
        )
      })));

      // Close the modal
      setCalibrationModal({
        visible: false,
        instrumentId: 0,
        instrumentName: '',
      });

      message.success('Calibration record added successfully');
    } catch (error: any) {
      message.error(`Failed to add calibration: ${error.message || 'Unknown error'}`);
      throw error;
    }
  };

  // Handle closing calibration modal
  const handleCloseCalibrationModal = () => {
    setCalibrationModal({
      visible: false,
      instrumentId: 0,
      instrumentName: '',
    });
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

  const headerExtra = (
    <Space>
      <Input
        placeholder="Search instruments"
        prefix={<SearchOutlined />}
        value={searchText}
        onChange={e => setSearchText(e.target.value)}
        style={{ width: 250 }}
        allowClear
        disabled={saving}
      />
      {renderEditModeControls()}
    </Space>
  );

  // Define hierarchical table columns
  const instrumentTypeColumns: ColumnsType<EnhancedInstrumentType> = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      width: 200,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Measurement Type',
      dataIndex: 'measurementType',
      key: 'measurementType',
      width: 150,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Data Folder',
      dataIndex: 'dataFolder',
      key: 'dataFolder',
      width: 150,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'File Parser',
      dataIndex: 'instrumentFileParser',
      key: 'instrumentFileParser',
      width: 150,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Active',
      dataIndex: 'active',
      key: 'active',
      width: 80,
      render: (value) => (
        <Tag color={value !== false ? 'green' : 'red'}>
          {value !== false ? 'Yes' : 'No'}
        </Tag>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 250,
      render: (_, record) => (
        <Space>
          <Tooltip key="add-instrument" title="Add Instrument">
            <Button
              type="link"
              icon={<PlusOutlined />}
              onClick={() => handleAddInstrument(record.instrumentTypeId)}
              disabled={!editMode}
              size="small"
              style={{ color: editMode ? '#52c41a' : '#d9d9d9' }}
            />
          </Tooltip>
          {editMode && record.instrumentTypeId <= 0 && (
            <Tooltip key="delete-type" title="Delete Instrument Type">
              <Popconfirm
                title="Are you sure you want to delete this instrument type?"
                onConfirm={() => handleDeleteInstrumentType(record.instrumentTypeId)}
                okText="Yes"
                cancelText="No"
              >
                <Button
                  type="link"
                  icon={<DeleteOutlined />}
                  size="small"
                  style={{ color: '#ff4d4f' }}
                />
              </Popconfirm>
            </Tooltip>
          )}
          {record.instrumentTypeId > 0 && (
            <Tooltip key="docs-type" title="Manage Documents">
              <Button
                type="link"
                icon={<PaperClipOutlined />}
                onClick={() => handleShowDocuments(record.instrumentTypeId, record.name || 'Unknown', 'InstrumentType')}
                size="small"
                style={{ color: '#1890ff' }}
              />
            </Tooltip>
          )}
        </Space>
      ),
    },
  ];

  const instrumentColumns: ColumnsType<EnhancedInstrument> = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      width: 200,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Last PM',
      dataIndex: 'lastPM',
      key: 'lastPM',
      width: 50,
      render: (value) => <span>{value ? dayjs(value).format('MM/DD/YYYY') : '-'}</span>,
    },
    {
      title: 'Next PM',
      dataIndex: 'nextPm',
      key: 'nextPm',
      width: 50,
      render: (value) => <span>{value ? dayjs(value).format('MM/DD/YYYY') : '-'}</span>,
    },
    {
      title: 'Software Version',
      dataIndex: 'softwareVersion',
      key: 'softwareVersion',
      width: 50,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Firmware Version',
      dataIndex: 'firmwareVersion',
      key: 'firmwareVersion',
      width: 50,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Out of Service',
      dataIndex: 'outOfService',
      key: 'outOfService',
      width: 50,
      render: (value) => (
        <Tag color={value ? 'red' : 'green'}>
          {value ? 'Yes' : 'No'}
        </Tag>
      ),
    },
    {
      title: 'Active',
      dataIndex: 'active',
      key: 'active',
      width: 50,
      render: (value) => (
        <Tag color={value !== false ? 'green' : 'red'}>
          {value !== false ? 'Yes' : 'No'}
        </Tag>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 80,
      render: (_, record) => (
        <Space>
          <Tooltip key="edit-instrument" title="Edit Instrument">
            <Button
              type="link"
              icon={<EditOutlined />}
              onClick={() => handleEditInstrument(record)}
              disabled={!editMode}
              size="small"
              style={{ color: editMode ? '#1890ff' : '#d9d9d9' }}
            />
          </Tooltip>
          <Tooltip key="add-peripheral" title="Add Peripheral">
            <Button
              type="link"
              icon={<PlusOutlined />}
              onClick={() => handleAddPeripheral(record.instrumentId)}
              disabled={!editMode}
              size="small"
              style={{ color: editMode ? '#52c41a' : '#d9d9d9' }}
            />
          </Tooltip>
          {editMode && record.instrumentId <= 0 && (
            <Tooltip key="delete-instrument" title="Delete Instrument">
              <Popconfirm
                title="Are you sure you want to delete this instrument?"
                onConfirm={() => handleDeleteInstrument(record.instrumentId, record.instrumentTypeId)}
                okText="Yes"
                cancelText="No"
              >
                <Button
                  type="link"
                  icon={<DeleteOutlined />}
                  size="small"
                  style={{ color: '#ff4d4f' }}
                />
              </Popconfirm>
            </Tooltip>
          )}
          {record.instrumentId > 0 && (
            <>
              <Tooltip key="calibration-instrument" title="Add Calibration">
                <Button
                  type="link"
                  icon={<ExperimentOutlined />}
                  onClick={() => handleAddCalibration(record.instrumentId)}
                  size="small"
                  style={{ color: '#52c41a' }}
                />
              </Tooltip>
              <Tooltip key="docs-instrument" title="Manage Documents">
                <Button
                  type="link"
                  icon={<PaperClipOutlined />}
                  onClick={() => handleShowDocuments(record.instrumentId, record.name || 'Unknown', 'Instrument')}
                  size="small"
                  style={{ color: '#1890ff' }}
                />
              </Tooltip>
            </>
          )}
        </Space>
      ),
    },
  ];

  const peripheralColumns: ColumnsType<EnhancedInstrumentPeripheral> = [
    {
      title: 'Peripheral Type',
      dataIndex: 'peripheralType',
      key: 'peripheralType',
      width: 200,
      render: (value) => <span>{value || '-'}</span>,
    },
    {
      title: 'Durable Asset',
      dataIndex: 'durableLabAssetId',
      key: 'durableLabAssetId',
      width: 200,
      render: (value) => {
        const asset = selectors?.durableLabAssets?.find(a => a.id === value);
        return <span>{asset?.label.split(':')[1].trim() || '-'}</span>;
      },
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 100,
      render: (_, record) => (
        <Space>
          <Tooltip title="Edit Peripheral">
            <Button
              type="link"
              icon={<EditOutlined />}
              onClick={() => handleEditPeripheral(record)}
              disabled={!editMode}
              size="small"
              style={{ color: editMode ? '#1890ff' : '#d9d9d9' }}
            />
          </Tooltip>
          <Tooltip title="Delete Peripheral">
            <Popconfirm
              title="Are you sure you want to delete this peripheral?"
              onConfirm={() => handleDeletePeripheral(record.instrumentPeripheralId, record.instrumentId)}
              okText="Yes"
              cancelText="No"
            >
              <Button
                type="link"
                icon={<DeleteOutlined />}
                disabled={!editMode}
                size="small"
                style={{ color: editMode ? '#ff4d4f' : '#d9d9d9' }}
              />
            </Popconfirm>
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Instrument Type modal component
  const InstrumentTypeModal: React.FC = () => {
    useEffect(() => {
      if (instrumentTypeModal.visible && instrumentTypeModal.editing) {
        instrumentTypeForm.resetFields();
        instrumentTypeForm.setFieldsValue({
          name: instrumentTypeModal.editing.name || '',
          measurementType: instrumentTypeModal.editing.measurementType || '',
          dataFolder: instrumentTypeModal.editing.dataFolder || '',
          peakAreaSaturationThreshold: instrumentTypeModal.editing.peakAreaSaturationThreshold || '',
          instrumentFileParser: instrumentTypeModal.editing.instrumentFileParser || undefined,
          active: instrumentTypeModal.editing.active !== false,
        });
      }
    }, [instrumentTypeModal.visible, instrumentTypeModal.editing]);

    const handleSave = () => {
      instrumentTypeForm.validateFields().then(values => {
        if (!values.instrumentFileParser) {
          message.error('Please select a file parser');
          return;
        }
        
        const updatedInstrumentType: EnhancedInstrumentType = {
          ...instrumentTypeModal.editing!,
          name: values.name,
          measurementType: values.measurementType,
          dataFolder: values.dataFolder,
          peakAreaSaturationThreshold: values.peakAreaSaturationThreshold ? parseInt(values.peakAreaSaturationThreshold) : null,
          instrumentFileParser: values.instrumentFileParser,
          active: values.active !== false, // Default to true if not explicitly false
        };

        console.log('Updated instrument type:', updatedInstrumentType);
        handleInstrumentTypeSave(updatedInstrumentType);
        instrumentTypeForm.resetFields();
      }).catch(error => {
        console.error('Form validation failed:', error);
        message.error('Please fill in all required fields');
      });
    };

    return (
      <Modal
        title={`${instrumentTypeModal.isNew ? 'Add' : 'Edit'} Instrument Type`}
        open={instrumentTypeModal.visible}
        onOk={handleSave}
        onCancel={handleInstrumentTypeCancel}
        width={600}
      >
        <Form form={instrumentTypeForm} layout="vertical">
          <Form.Item
            label="Name"
            name="name"
            rules={[{ required: true, message: 'Please enter instrument type name' }]}
          >
            <Input placeholder="Enter instrument type name" autoComplete="off" />
          </Form.Item>
          <Form.Item
            label="Measurement Type"
            name="measurementType"
            rules={[{ required: true, message: 'Please enter measurement type' }]}
          >
            <Input placeholder="Enter measurement type" autoComplete="off" />
          </Form.Item>
          <Form.Item
            label="Data Folder"
            name="dataFolder"
            rules={[{ required: true, message: 'Please enter data folder' }]}
          >
            <Input placeholder="Enter data folder path" autoComplete="off" />
          </Form.Item>
          <Form.Item
            label="Peak Area Saturation Threshold"
            name="peakAreaSaturationThreshold"
          >
            <Input type="number" placeholder="Enter threshold (optional)" autoComplete="off" />
          </Form.Item>
          <Form.Item
            label="File Parser"
            name="instrumentFileParser"
            rules={[{ required: true, message: 'Please select file parser' }]}
          >
            <Select placeholder="Select file parser" allowClear>
              {selectors?.instrumentFileParserTypes && selectors.instrumentFileParserTypes.length > 0 ? (
                selectors.instrumentFileParserTypes.map((parser, index) => (
                  <Option key={`parser-${parser.id}-${index}`} value={parser.label}>
                    {parser.label}
                  </Option>
                ))
              ) : (
                <Option disabled value="">No file parsers available</Option>
              )}
            </Select>
          </Form.Item>
          <Form.Item
            label="Active"
            name="active"
            valuePropName="checked"
          >
            <Checkbox>Active</Checkbox>
          </Form.Item>
        </Form>
      </Modal>
    );
  };



  return (
    <>
      <PageHeader
      title="Instrument Management"
      subtitle="Manage instrument types, instruments, and peripherals used in the laboratory"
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

    <CardSection
      title="Instrument Types"
      extra={headerExtra}
      style={{ marginBottom: 16 }}
    >

      <Spin spinning={loading}>
        <Table<EnhancedInstrumentType>
          columns={instrumentTypeColumns}
          dataSource={filteredData}
          rowKey="instrumentTypeId"
          pagination={false}
          expandable={{
            expandedRowRender: (instrumentType) => (
              <div style={{ margin: 0 }}>
                <Table<EnhancedInstrument>
                  columns={instrumentColumns}
                  dataSource={instrumentType.instrumentRss}
                  rowKey="uniqueId"
                  pagination={false}
                  size="small"
                  expandable={{
                    expandedRowRender: (instrument) => (
                      <div style={{ margin: 0 }}>
                        <Table<EnhancedInstrumentPeripheral>
                          columns={peripheralColumns}
                          dataSource={instrument.instrumentPeripheralRss}
                          rowKey="uniqueId"
                          pagination={false}
                          size="small"
                          locale={{
                            emptyText: 'No peripherals configured'
                          }}
                        />
                      </div>
                    ),
                    rowExpandable: (instrument) => instrument.instrumentPeripheralRss.length > 0,
                  }}
                  locale={{
                    emptyText: 'No instruments configured'
                  }}
                />
              </div>
            ),
            rowExpandable: (instrumentType) => instrumentType.instrumentRss.length > 0,
          }}
          locale={{
            emptyText: 'No instrument types found'
          }}
        />
      </Spin>
    </CardSection>

    <InstrumentEditModal
      visible={instrumentModal.visible}
      onClose={handleInstrumentModalClose}
      instrument={instrumentModal.instrument}
      instrumentTypeName={instrumentModal.instrumentTypeName}
      onSave={handleInstrumentSave}
    />
    
    <PeripheralEditModal
      visible={peripheralModal.visible}
      onClose={handlePeripheralModalClose}
      peripheral={peripheralModal.peripheral}
      instrumentName={peripheralModal.instrumentName}
      selectors={selectors}
      onSave={handlePeripheralSave}
    />

    <InstrumentCalibrationModal
      visible={calibrationModal.visible}
      onClose={handleCloseCalibrationModal}
      instrumentId={calibrationModal.instrumentId}
      instrumentName={calibrationModal.instrumentName}
      labId={currentLab?.labId || 0}
      selectors={selectors}
      onSave={handleSaveCalibration}
    />

    <DocumentManagerModal
      visible={documentModalVisible}
      onClose={handleCloseDocuments}
      entityId={documentEntityId}
      entityName={documentEntityName}
      entityType={documentEntityType}
    />
    </>
  );
};

export default InstrumentManagement;
