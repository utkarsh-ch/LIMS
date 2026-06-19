import React from 'react';

interface Tab {
  id: string;
  label: string;
}

interface SettingsTabsProps {
  activeTab: string;
  onTabChange: (tabId: string) => void;
}

const tabs: Tab[] = [
  { id: 'general', label: 'General' },
  { id: 'menu', label: 'Lab Menu' },
  { id: 'pickup', label: 'Pickup' },
  { id: 'addresses', label: 'Addresses' },
  { id: 'team', label: 'Team' },
  { id: 'licenses', label: 'Team Licenses' },
  { id: 'export', label: 'Export' },
  { id: 'regulators', label: 'Regulators' },
  { id: 'credentials', label: 'Credentials' }
];

export const SettingsTabs: React.FC<SettingsTabsProps> = ({ activeTab, onTabChange }) => {
  return (
    <div className="flex bg-content2 p-1.5 rounded-lg w-full border border-divider gap-1">
      {tabs.map((tab) => (
        <button
          key={tab.id}
          className={`
            px-3 py-2 rounded-md text-sm font-medium cursor-pointer transition-all duration-200 flex-1 text-center
            ${activeTab === tab.id 
              ? 'bg-content1 text-foreground shadow-sm border border-divider' 
              : 'text-default-600 hover:bg-content3 hover:text-foreground'
            }
          `}
          onClick={() => onTabChange(tab.id)}
        >
          {tab.label}
        </button>
      ))}
    </div>
  );
};