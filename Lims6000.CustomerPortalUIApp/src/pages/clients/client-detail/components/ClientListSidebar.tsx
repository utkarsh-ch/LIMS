import { NCInput } from '../../../../components/base';
import { Search } from 'lucide-react';
import type { ClientSummary } from '../hooks/useClientDetail';

interface Props {
  title?: string;
  clients: ClientSummary[];
  selectedClientId: number;
  onSelect: (id: number) => void;
  search: string;
  setSearch: (v: string) => void;
  className?: string;
}

const ClientListSidebar: React.FC<Props> = ({
 
  clients,
  selectedClientId,
  onSelect,
  search,
  setSearch,
  className,
}) => {
  return (
    <div className={`bg-content1 border-r border-divider flex flex-col h-full ${className || ''}`}>
      {/* Header */}
      <div className="p-3 border-b border-divider">
        <h3 className="text-base font-semibold text-foreground mb-2">Clients</h3>
        <NCInput
          size="sm"
          placeholder="Search clients..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          startContent={
            <Search className="w-4 h-4 text-default-600" />
          }
          isClearable
          onClear={() => setSearch('')}
          className="w-full"
          classNames={{
            input: [
              "text-sm",
              "text-foreground",
              "placeholder:text-default-500"
            ].join(" "),
            inputWrapper: [
              "min-h-8 h-8",
              "!border-default-200",
              "hover:!border-default-400",
              "data-[focus=true]:!border-default-foreground"
            ].join(" "),
            clearButton: [
              "text-default-600",
              "hover:text-foreground"
            ].join(" ")
          }}
        />
      </div>
      
      {/* Client List */}
      <div className="flex-1 overflow-y-auto">
        <div className="space-y-1 p-1">
          {clients.map((c) => (
            <button
              key={c.id}
              type="button"
              onClick={() => onSelect(c.id)}
              className={[
                'w-full text-left rounded-lg px-2 py-2 transition-all duration-200',
                'hover:bg-default-100/80 focus:outline-none focus:ring-2 focus:ring-primary/20',
                selectedClientId === c.id 
                  ? 'bg-primary/10 border-l-3 border-primary shadow-sm' 
                  : 'hover:shadow-sm'
              ].join(' ')}
            >
              <div className="flex items-center space-x-2">
                {/* Client Avatar */}
                <div className={[
                  'flex-shrink-0 w-8 h-8 rounded-full flex items-center justify-center text-xs font-semibold',
                  selectedClientId === c.id 
                    ? 'bg-primary text-primary-foreground' 
                    : 'bg-default-200 text-default-600'
                ].join(' ')}>
                  {c.name.split(' ').map(word => word[0]).join('').slice(0, 2).toUpperCase()}
                </div>
                
                {/* Client Info */}
                <div className="flex-1 min-w-0">
                  <div className={[
                    'text-sm font-medium truncate',
                    selectedClientId === c.id ? 'text-primary' : 'text-foreground'
                  ].join(' ')}>
                    {c.name}
                  </div>
                </div>
                
                {/* Active Indicator */}
                {selectedClientId === c.id && (
                  <div className="flex-shrink-0 w-1.5 h-1.5 bg-primary rounded-full"></div>
                )}
              </div>
            </button>
          ))}
          
          {clients.length === 0 && (
            <div className="text-center py-6 text-default-500">
              <div className="text-sm">No clients found</div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default ClientListSidebar;
