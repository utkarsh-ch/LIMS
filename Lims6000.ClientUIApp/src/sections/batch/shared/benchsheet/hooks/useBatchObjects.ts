import { useMemo } from 'react';
import { SingleValueBatchObjectVm } from '../../../prepBatch/types';

interface BatchObjectFilters {
  section?: 'basicInfo' | 'equipment' | 'reagents' | 'procedures';
  type?: string;
  required?: boolean;
  readOnly?: boolean;
}

// Get backend-provided section as-is (preserves original spacing and formatting)
const getBackendSection = (bo: any): string | undefined => {
  const s = bo?.section ?? bo?.Section;
  if (typeof s === 'string') {
    const t = s.trim();
    return t.length ? t : undefined;
  }
  return undefined;
};

export const useBatchObjects = (batchObjects: SingleValueBatchObjectVm[] = []) => {
  const categorizeBySection = (batchObject: SingleValueBatchObjectVm): string => {
    const name = (batchObject.displayName || '').toLowerCase();
    const sopFieldName = (batchObject.sopFieldName || '').toLowerCase();

    const equipmentKeywords = [
      'balance','instrument','peripheral','equipment','device','scale','pipette','column','detector','pump','autosampler'
    ];
    const reagentKeywords = [
      'reagent','standard','solvent','solution','chemical','reference','compound','mobile phase','buffer'
    ];
    const basicInfoKeywords = [
      'date','time','analyst','user','created','sample','batch','number','id','name','comment','note'
    ];
    const procedureKeywords = [
      'procedure','step','method','protocol','instruction','temperature','pressure','flow','volume','duration'
    ];

    const searchText = `${name} ${sopFieldName}`;

    if (
      batchObject.$type === 'InstrumentBatchObjectVm' ||
      batchObject.$type === 'InstrumentPeripheralBatchObjectVm' ||
      equipmentKeywords.some(k => searchText.includes(k))
    ) return 'equipment';

    if (
      batchObject.$type === 'LabAssetBatchObjectVm' ||
      reagentKeywords.some(k => searchText.includes(k))
    ) return 'reagents';

    if (
      batchObject.$type === 'TableColumnTextObjectVm' ||
      batchObject.$type === 'TableColumnIntObjectVm' ||
      batchObject.$type === 'TableColumnDoubleObjectVm' ||
      batchObject.$type === 'TableColumnDateTimeObjectVm' ||
      batchObject.$type === 'TableColumnSelectionObjectVm' ||
      procedureKeywords.some(k => searchText.includes(k))
    ) return 'procedures';

    if (basicInfoKeywords.some(k => searchText.includes(k))) return 'basicInfo';

    return 'other';
  };

  const groupedBatchObjects = useMemo<Record<string, SingleValueBatchObjectVm[]>>(() => {
    if (!Array.isArray(batchObjects) || batchObjects.length === 0) return {};

    const groups: Record<string, SingleValueBatchObjectVm[]> = {};

    for (const bo of batchObjects) {
      const sectionName = getBackendSection(bo) ?? categorizeBySection(bo);
      if (!groups[sectionName]) groups[sectionName] = [];
      groups[sectionName].push(bo);
    }

    // Stable sort by numeric row/column
    Object.keys(groups).forEach(sectionName => {
      groups[sectionName].sort((a, b) => {
        const ar = Number(a.row ?? 0);
        const br = Number(b.row ?? 0);
        if (ar !== br) return ar - br;
        return Number(a.column ?? 0) - Number(b.column ?? 0);
      });
    });

    return groups;
  }, [batchObjects]);

  const filterBatchObjects = (filters: BatchObjectFilters): SingleValueBatchObjectVm[] => {
    if (!Array.isArray(batchObjects) || batchObjects.length === 0) return [];

    return batchObjects.filter(bo => {
      if (filters.section) {
        const boSection = getBackendSection(bo) ?? categorizeBySection(bo);
        if (boSection !== filters.section) return false;
      }
      if (filters.type && bo.$type !== filters.type) return false;
      if (filters.required !== undefined && bo.isRequired !== filters.required) return false;
      if (filters.readOnly !== undefined && bo.readOnly !== filters.readOnly) return false;
      return true;
    });
  };

  const getBatchObjectsByType = (types: string[]) =>
    (Array.isArray(batchObjects) ? batchObjects : []).filter(bo => types.includes(bo.$type));

  const getBatchObjectById = (id: number) =>
    (Array.isArray(batchObjects) ? batchObjects : []).find(bo => bo.batchObjectId === id);

  const getBatchObjectsBySopField = (pattern: string) => {
    const regex = new RegExp(pattern, 'i');
    return (Array.isArray(batchObjects) ? batchObjects : []).filter(
      bo => bo.sopFieldName && regex.test(bo.sopFieldName)
    );
  };

  const getSummary = () => {
    const list = Array.isArray(batchObjects) ? batchObjects : [];
    const totalCount = list.length;
    const requiredCount = list.filter(bo => bo.isRequired).length;
    const readOnlyCount = list.filter(bo => bo.readOnly).length;
    const typeDistribution = list.reduce((acc, bo) => {
      acc[bo.$type] = (acc[bo.$type] || 0) + 1;
      return acc;
    }, {} as Record<string, number>);
    const sectionDistribution = Object.fromEntries(
      Object.entries(groupedBatchObjects).map(([k, v]) => [k, v.length])
    );

    return {
      totalCount,
      requiredCount,
      readOnlyCount,
      editableCount: totalCount - readOnlyCount,
      typeDistribution,
      sectionDistribution,
    };
  };

  const sections = Object.keys(groupedBatchObjects).sort((a, b) => {
    const order = (s: string) => {
      const n = s.toLowerCase();
      if (n.includes('header')) return 1;
      if (n.includes('basic')) return 2;
      if (n.includes('equipment')) return 10;
      if (n.includes('reagent')) return 20;
      if (n.includes('procedure')) return 30;
      if (n.includes('sample')) return 40;
      if (n.includes('analysis')) return 50;
      if (n.includes('quality')) return 60;
      if (n.includes('control')) return 70;
      if (n.includes('additional')) return 90;
      if (n.includes('footer')) return 100;
      return 50;
    };
    const pa = order(a), pb = order(b);
    return pa === pb ? a.localeCompare(b) : pa - pb;
  });

  return {
    groupedBatchObjects,
    sections,
    filterBatchObjects,
    getBatchObjectsByType,
    getBatchObjectById,
    getBatchObjectsBySopField,
    categorizeBySection,
    getSummary,
    allBatchObjects: batchObjects ?? [],
    getSectionObjects: (sectionName: string) => groupedBatchObjects[sectionName] || [],
  };
};
