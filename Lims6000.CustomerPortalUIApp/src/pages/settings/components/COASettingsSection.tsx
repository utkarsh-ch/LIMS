import React from 'react';
import { Settings } from 'lucide-react';
import { NCCheckbox, NCButton } from '../../../components/base';

interface COASettings {
  hideClientInfo: boolean;
  attachLabNotes: boolean;
}

interface COASettingsSectionProps {
  settings: COASettings;
  onChange: (settings: COASettings) => void;
  onUpdate: () => void;
}

export const COASettingsSection: React.FC<COASettingsSectionProps> = ({
  settings,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-3 text-foreground flex items-center gap-2">
        <Settings className="w-4 h-4 text-default-600" />
        COA Settings
      </h2>
      <div className="space-y-2 text-sm">
        <NCCheckbox
          isSelected={settings.hideClientInfo}
          onValueChange={(value) => onChange({ ...settings, hideClientInfo: value })}
        >
          <span className="text-foreground">Hide client information on COA for newly created clients</span>
        </NCCheckbox>
        <NCCheckbox
          isSelected={settings.attachLabNotes}
          onValueChange={(value) => onChange({ ...settings, attachLabNotes: value })}
        >
          <span className="text-foreground">Attach lab notes COA when submitting to Regulator</span>
        </NCCheckbox>
      </div>
      <NCButton
        size="sm"
        onPress={onUpdate}
        className="mt-3"
      >
        Update COA Settings
      </NCButton>
    </div>
  );
};