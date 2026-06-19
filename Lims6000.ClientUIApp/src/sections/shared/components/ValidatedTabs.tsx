import React, { ReactNode } from 'react';

import { Tabs, Badge } from 'antd';
import { TabsProps } from 'antd/lib/tabs';

import { useValidation } from '../contexts/ValidationContext';

export interface ValidatedTabPane {
  key: string;
  tab: ReactNode;
  children: ReactNode;
  icon?: ReactNode;
  disabled?: boolean;
}

interface ValidatedTabsProps extends Omit<TabsProps, 'items'> {
  items: ValidatedTabPane[];
}

const ValidatedTabs: React.FC<ValidatedTabsProps> = ({ items, ...restProps }) => {
  const { validationState } = useValidation();

  const enhancedItems = items.map(item => {
    const errorCount = validationState.tabErrors[item.key] || 0;
    
    const tabLabel = errorCount > 0 ? (
      <Badge count={errorCount} offset={[10, 0]}>
        <span>
          {item.icon && <span style={{ marginRight: 8 }}>{item.icon}</span>}
          {item.tab}
        </span>
      </Badge>
    ) : (
      <span>
        {item.icon && <span style={{ marginRight: 8 }}>{item.icon}</span>}
        {item.tab}
      </span>
    );

    return {
      key: item.key,
      label: tabLabel,
      children: item.children,
      disabled: item.disabled,
    };
  });

  return <Tabs {...restProps} items={enhancedItems} />;
};

export default ValidatedTabs;