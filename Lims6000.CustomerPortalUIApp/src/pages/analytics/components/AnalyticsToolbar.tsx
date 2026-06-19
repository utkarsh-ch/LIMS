import { RefreshCw, Download, Filter, Search } from 'lucide-react';
import { NCButton, NCSecondaryButton, NCInput } from '../../../components/base';
import { useCallback, useState } from 'react';

interface AnalyticsToolbarProps {
  onToggleFilters: () => void;
  onRefresh: () => void;
  onExport: () => void;
  onQuickFilter?: (value: string) => void;
}

const AnalyticsToolbar = ({ 
  onToggleFilters, 
  onRefresh, 
  onExport,
  onQuickFilter 
}: AnalyticsToolbarProps) => {
  const [searchValue, setSearchValue] = useState('');

  const handleSearchChange = useCallback((e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setSearchValue(value);
    onQuickFilter?.(value);
  }, [onQuickFilter]);

  const handleClearSearch = useCallback(() => {
    setSearchValue('');
    onQuickFilter?.('');
  }, [onQuickFilter]);

  return (
    <div className="flex items-center justify-between p-4 bg-content1 border-b border-divider">
      <div className="flex items-center gap-3">
        <h1 className="text-xl font-semibold text-foreground">Analytics Summary</h1>
        <div className="text-sm text-default-500">
          Comprehensive test results and analysis data
        </div>
      </div>
      
      <div className="flex items-center gap-2">
        {/* Quick Search */}
        {onQuickFilter && (
          <div className="relative">
            <NCInput
              value={searchValue}
              onChange={handleSearchChange}
              placeholder="Quick search..."
              startContent={<Search className="w-4 h-4 text-default-400" />}
              className="w-64"
              variant="bordered"
              size="sm"
              onClear={handleClearSearch}
              isClearable
            />
          </div>
        )}
        
        {/* Toggle Filters */}
        <NCSecondaryButton
          size="sm"
          onPress={onToggleFilters}
          startContent={<Filter className="w-4 h-4" />}
        >
          Filters
        </NCSecondaryButton>
        
        {/* Refresh */}
        <NCSecondaryButton
          size="sm"
          onPress={onRefresh}
          startContent={<RefreshCw className="w-4 h-4" />}
        >
          Refresh
        </NCSecondaryButton>
        
        {/* Export */}
        <NCButton
          size="sm"
          color="primary"
          onPress={onExport}
          startContent={<Download className="w-4 h-4" />}
        >
          Export CSV
        </NCButton>
      </div>
    </div>
  );
};

export default AnalyticsToolbar;