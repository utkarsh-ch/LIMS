import React from 'react';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import { NavMenuItemRs } from './types';

interface NonDraggableChildTableProps {
  parentId: number;
  columns: EditableColumn[];
  childItems: NavMenuItemRs[];
  onSave: (childItem: NavMenuItemRs) => Promise<void>;
  onDelete: (childItem: NavMenuItemRs) => void;
  saving: boolean;
  editOnlyFields: EditableColumn[];
  showDeleteButton: () => boolean;
  modifiedRowIds: Set<number>;
  expandedRowRender: (record: NavMenuItemRs) => React.ReactNode;
  expandedChildRowKeys: Record<number, React.Key[]>;
  handleChildExpand: (parentId: number) => (expanded: boolean, record: NavMenuItemRs) => void;
  highlightedRowId: number | null;
  isRowOrDescendantsModified: (rowId: number) => boolean;
  handleFieldChange: (record: NavMenuItemRs, field: string, newValue: any, oldValue: any) => void;
}

// This component isolates child tables from the parent drag context
const NonDraggableChildTable: React.FC<NonDraggableChildTableProps> = ({
  parentId,
  columns,
  childItems,
  onSave,
  onDelete,
  saving,
  editOnlyFields,
  showDeleteButton,
  modifiedRowIds,
  expandedRowRender,
  expandedChildRowKeys,
  handleChildExpand,
  highlightedRowId,
  isRowOrDescendantsModified,
  handleFieldChange
}) => {
  return (
    <EditableTable
      columns={columns}
      dataSource={childItems}
      rowKey="navMenuItemId"
      onSave={onSave}
      onDelete={onDelete}
      editable={!saving}
      editOnFocus={true}
      showEditButton={false}
      dragEnabled={false} // Explicitly disabled
      showSaveButton={false}
      onFieldChange={handleFieldChange}
      editOnlyFields={editOnlyFields}
      size="small"
      pagination={false}
      tableLayout="fixed"
      scroll={{ x: 'max-content' }}
      showDeleteButton={showDeleteButton}
      showChangeIndicator={(childRecord: NavMenuItemRs) => modifiedRowIds.has(childRecord.navMenuItemId)}
      expandable={{
        expandedRowRender,
        expandRowByClick: false,
        expandedRowKeys: expandedChildRowKeys[parentId] || [],
        onExpand: handleChildExpand(parentId),
        columnWidth: 15,
      }}
      rowClassName={(childRecord: NavMenuItemRs) => {
        let className = '';
        if (childRecord.navMenuItemId === highlightedRowId) {
          className += 'highlighted-row ';
        }
        if (isRowOrDescendantsModified(childRecord.navMenuItemId)) {
          className += 'modified-row ';
        }
        return className.trim();
      }}
    />
  );
};

export default NonDraggableChildTable;