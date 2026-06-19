import { Filter, RefreshCw, Download } from 'lucide-react';
import { NCButton, NCPrimaryButton } from '../../../components/base';

interface SamplesToolbarProps {
  onToggleFilters: () => void;
  onRefresh: () => void;
  onExport: () => void;
}

const SamplesToolbar = ({ onToggleFilters, onRefresh, onExport }: SamplesToolbarProps) => {
  return (
    <div className="flex items-center gap-2 px-3 py-2 border-b border-divider bg-content2 dark:bg-[#0c0c0d]">
      <NCButton
        onPress={onToggleFilters}
        startContent={<Filter className="w-4 h-4" />}
        variant="flat"
        size="sm"
        className="text-foreground"
        title="Toggle Filters Panel"
      >
        Filters
      </NCButton>
      <NCButton
        onPress={onRefresh}
        startContent={<RefreshCw className="w-4 h-4" />}
        variant="flat"
        size="sm"
        className="text-foreground"
        title="Refresh Data"
      >
        Refresh
      </NCButton>
      <NCPrimaryButton
        onPress={onExport}
        startContent={<Download className="w-4 h-4" />}
        size="sm"
        title="Export to CSV"
      >
        Export
      </NCPrimaryButton>
    </div>
  );
};

export default SamplesToolbar;