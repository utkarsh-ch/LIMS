import { NCButton, NCSecondaryButton } from '../../../components/base';
import { NCChip } from '../../../components/base';

interface Props {
  onAddClient?: () => void;
  onExport?: () => void;
}

const ClientsPageHeader: React.FC<Props> = ({ onAddClient, onExport }) => {
  return (
    <div className="w-full bg-content1 border-b border-divider px-4 py-3">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold text-foreground">Clients</h1>       <NCChip color="primary" variant="flat">Open Orders: 283</NCChip>                  <NCChip color="success" variant="flat">Completed Orders: 22487</NCChip>
    
          
        </div>
        <div className="flex items-center gap-2">
          <NCButton size="sm" onClick={onAddClient}>Add Client</NCButton>
          <NCSecondaryButton size="sm" onClick={onExport}>Export</NCSecondaryButton>
        </div>
      </div>
    </div>
  );
};

export default ClientsPageHeader;

