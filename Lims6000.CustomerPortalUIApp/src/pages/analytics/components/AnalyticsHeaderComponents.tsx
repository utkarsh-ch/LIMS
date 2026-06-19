import React from 'react';
import { IHeaderParams } from 'ag-grid-community';
import { NCInput, NCSelect, NCDatePicker } from '../../../components/base';
import { SelectItem } from '@heroui/react';
import { Search } from 'lucide-react';
import type { DateValue } from '../../../components/base';

// Header component with text input
interface TextHeaderProps extends IHeaderParams {
  filterValue: string;
  onFilterChange: (value: string) => void;
  placeholder?: string;
}

export const TextInputHeader: React.FC<TextHeaderProps> = ({ 
  displayName, 
  filterValue, 
  onFilterChange,
  placeholder 
}) => {
  return (
    <div className="flex flex-col h-full py-1">
      <div className="text-xs font-semibold text-default-600 mb-1">
        {displayName}
      </div>
      <NCInput
        size="sm"
        placeholder={placeholder || `Filter ${displayName?.toLowerCase()}...`}
        value={filterValue}
        onChange={(e) => onFilterChange(e.target.value)}
        endContent={<Search className="w-3 h-3 text-default-400" />}
        classNames={{
          input: "text-xs px-2",
          inputWrapper: "h-7 min-h-7 w-full"
        }}
      />
    </div>
  );
};

// Header component with select dropdown
interface SelectHeaderProps extends IHeaderParams {
  filterValue: string;
  onFilterChange: (value: string) => void;
  options: Array<{ key: string; label: string }>;
}

export const SelectInputHeader: React.FC<SelectHeaderProps> = ({ 
  displayName, 
  filterValue, 
  onFilterChange,
  options 
}) => {
  const allOptions = [{ key: '', label: 'All' }, ...options];
  
  return (
    <div className="flex flex-col h-full py-1">
      <div className="text-xs font-semibold text-default-600 mb-1">
        {displayName}
      </div>
      <NCSelect
        size="sm"
        placeholder={`All ${displayName?.toLowerCase()}`}
        selectedKeys={filterValue ? new Set([filterValue]) : new Set<string>()}
        onSelectionChange={(keys) => {
          const selectedKey = Array.from(keys as Set<string>)[0] || '';
          onFilterChange(selectedKey);
        }}
        classNames={{
          trigger: "h-7 min-h-7 w-full px-2",
          value: "text-xs"
        }}
      >
        {allOptions.map(option => (
          <SelectItem key={option.key}>{option.label}</SelectItem>
        ))}
      </NCSelect>
    </div>
  );
};

// Header component with date picker
interface DateHeaderProps extends IHeaderParams {
  filterValue: DateValue | null;
  onFilterChange: (value: DateValue | null) => void;
}

export const DateInputHeader: React.FC<DateHeaderProps> = ({ 
  displayName, 
  filterValue, 
  onFilterChange 
}) => {
  return (
    <div className="flex flex-col h-full py-1">
      <div className="text-xs font-semibold text-default-600 mb-1">
        {displayName}
      </div>
      <NCDatePicker
        size="sm"
        value={filterValue}
        onChange={onFilterChange}
        classNames={{
          input: "text-xs px-2",
          inputWrapper: "h-7 min-h-7 w-full"
        }}
      />
    </div>
  );
};