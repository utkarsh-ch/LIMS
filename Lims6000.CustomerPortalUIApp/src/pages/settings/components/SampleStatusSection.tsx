import React from 'react';
import { TestTube } from 'lucide-react';

interface SampleStatus {
  id: string;
  label: string;
}

interface SampleStatusSectionProps {
  statuses: SampleStatus[];
}

export const SampleStatusSection: React.FC<SampleStatusSectionProps> = ({ statuses }) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-3 text-foreground flex items-center gap-2">
        <TestTube className="w-4 h-4 text-default-600" />
        Sample Status Options
      </h2>
      <div className="space-y-2 text-sm">
        {statuses.map((status) => (
          <div
            key={status.id}
            className="bg-content2 border border-divider rounded px-3 py-2 text-foreground"
          >
            {status.label}
          </div>
        ))}
      </div>
    </div>
  );
};