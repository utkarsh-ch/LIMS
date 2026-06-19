import React from 'react';
import { Checkbox } from 'antd';

interface ProcedureCheckboxProps {
  checked: boolean;
  onChange: () => void;
  style?: React.CSSProperties;
}

/**
 * Checkbox component for procedure completion tracking
 * Following the Preliminary Plan architecture
 */
export const ProcedureCheckbox: React.FC<ProcedureCheckboxProps> = ({
  checked,
  onChange,
  style
}) => {
  return (
    <Checkbox
      checked={checked}
      onChange={onChange}
      style={{
        fontSize: '14px',
        ...style
      }}
    />
  );
};