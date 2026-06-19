import { NCInput } from '../../../components/base';
import { Search } from 'lucide-react';

interface SamplesFiltersProps {
  searchQuery: string;
  onSearchChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
}

const SamplesFilters = ({ searchQuery, onSearchChange }: SamplesFiltersProps) => {
  return (
    <div className="flex gap-4 items-center">
      <NCInput
        value={searchQuery}
        onChange={onSearchChange}
        placeholder="Search samples by number, name, client..."
        startContent={<Search className="w-4 h-4 text-default-400" />}
        className="flex-1 max-w-md"
      />
      
      {/* Additional filters can be added here in the future */}
    </div>
  );
};

export default SamplesFilters;