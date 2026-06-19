import React from 'react';
import { MessageSquare } from 'lucide-react';
import { NCTextarea, NCButton } from '../../../components/base';

interface WelcomeMessageSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const WelcomeMessageSection: React.FC<WelcomeMessageSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <MessageSquare className="w-4 h-4 text-default-600" />
        Welcome Message
      </h2>
      <NCTextarea
        value={value}
        onChange={(e) => onChange(e.target.value)}
        minRows={3}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Welcome Message
      </NCButton>
    </div>
  );
};