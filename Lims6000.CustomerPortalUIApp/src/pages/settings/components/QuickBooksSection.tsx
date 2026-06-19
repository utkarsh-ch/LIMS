import React from 'react';
import { Briefcase } from 'lucide-react';
import { NCButton } from '../../../components/base';

interface QuickBooksSectionProps {
  onConnect: () => void;
}

export const QuickBooksSection: React.FC<QuickBooksSectionProps> = ({ onConnect }) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <Briefcase className="w-4 h-4 text-default-600" />
        QuickBooks
      </h2>
      <p className="text-xs text-default-500 mb-2">
        This will take you to QuickBooks Online to provide authorization for your account.
      </p>
      <NCButton
        size="sm"
        onPress={onConnect}
      >
        Connect
      </NCButton>
    </div>
  );
};