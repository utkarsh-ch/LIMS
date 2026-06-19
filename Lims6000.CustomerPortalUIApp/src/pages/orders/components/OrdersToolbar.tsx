import { NCButton, NCSwitch } from '../../../components/base';
import { Download, RefreshCw } from 'lucide-react';

interface OrdersToolbarProps {
  onRefresh: () => void;
  onExport: () => void;
  isClientFacing: boolean;
  onViewChange: (isClientFacing: boolean) => void;
}

const OrdersToolbar = ({ onRefresh, onExport, isClientFacing, onViewChange }: OrdersToolbarProps) => {
  return (
    <div className="flex items-center justify-between pt-3 pb-3">
      <div className="flex items-center gap-2">
        <NCButton size="sm" variant="bordered" onClick={onRefresh} startContent={<RefreshCw className="w-4 h-4" />}>Refresh</NCButton>
        <NCButton size="sm" onClick={onExport} startContent={<Download className="w-4 h-4" />}>Export</NCButton>
      </div>
      <div className="flex items-center gap-3 px-4 py-2 bg-default-50 rounded-lg border border-default-200">
        <span className={`text-sm font-medium ${isClientFacing ? 'text-foreground' : 'text-default-500'}`}>
          Client Face
        </span>
        <NCSwitch
          isSelected={!isClientFacing}
          onValueChange={(checked) => onViewChange(!checked)}
          color="primary"
          size="sm"
        />
        <span className={`text-sm font-medium ${!isClientFacing ? 'text-foreground' : 'text-default-500'}`}>
          Lab Face
        </span>
      </div>
    </div>
  );
};

export default OrdersToolbar;

