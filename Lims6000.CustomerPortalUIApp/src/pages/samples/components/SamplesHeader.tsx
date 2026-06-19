import { Download, RefreshCw } from 'lucide-react';

interface SamplesHeaderProps {
  onRefresh: () => void;
  onExport: () => void;
}

const SamplesHeader = ({ onRefresh, onExport }: SamplesHeaderProps) => {
  return (
    <div className="flex justify-between items-center">
      <div>
        <h1 className="text-2xl font-bold text-foreground">Samples</h1>
        <p className="text-sm text-default-500 mt-1">
          Manage and review all sample data
        </p>
      </div>
      
      <div className="flex gap-2">
        <button
          onClick={onRefresh}
          className="flex items-center gap-2 px-4 py-2 bg-default-100 hover:bg-default-200 rounded-lg transition-colors"
        >
          <RefreshCw className="w-4 h-4" />
          Refresh
        </button>
        <button
          onClick={onExport}
          className="flex items-center gap-2 px-4 py-2 bg-primary text-white hover:bg-primary-600 rounded-lg transition-colors"
        >
          <Download className="w-4 h-4" />
          Export
        </button>
      </div>
    </div>
  );
};

export default SamplesHeader;