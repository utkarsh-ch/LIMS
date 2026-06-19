import { NCCard, NCCardBody, NCChip } from '../../../components/base';
import { Package } from 'lucide-react';
import type { SampleData } from '../hooks/useSampleDetail';

interface Props {
  sampleData: SampleData;
  onImageClick?: () => void;
}

const SampleInfoCard = ({ sampleData, onImageClick }: Props) => {
  return (
    <NCCard className="overflow-hidden">
      {/* Sample Image Placeholder */}
      <div 
        className="h-48 bg-gradient-to-br from-gray-100 to-gray-200 dark:from-gray-800 dark:to-gray-900 flex items-center justify-center cursor-pointer hover:opacity-80 transition-opacity"
        onClick={onImageClick}
      >
        <Package className="w-12 h-12 text-default-400" />
      </div>
      
      <NCCardBody className="p-4">
        <div className="space-y-3">
          {/* Sample Number */}
          <div>
            <div className="text-xs text-default-500 mb-1">Sample #</div>
            <div className="text-xl font-bold text-foreground">{sampleData.sampleNumber}</div>
          </div>

          {/* Strain */}
          <div>
            <div className="text-xs text-default-500 mb-1">Strain</div>
            <div className="text-sm font-medium text-foreground">{sampleData.strain || 'Unknown Strain'}</div>
          </div>

          {/* Sample Type */}
          <div>
            <div className="text-xs text-default-500 mb-1">Sample Type</div>
            <div className="text-sm font-medium text-foreground">{sampleData.sampleType || 'Not Specified'}</div>
          </div>

          {/* Status */}
          <div>
            <div className="text-xs text-default-500 mb-1">Status</div>
            <NCChip 
              size="sm" 
              color={getStatusColor(sampleData.status)} 
              variant="flat"
            >
              {sampleData.status || 'Unknown'}
            </NCChip>
          </div>

          {/* Date Received */}
          {sampleData.dateReceived && (
            <div>
              <div className="text-xs text-default-500 mb-1">Date Received</div>
              <div className="text-sm font-medium text-foreground">
                {formatDate(sampleData.dateReceived)}
              </div>
            </div>
          )}

          {/* Client */}
          <div>
            <div className="text-xs text-default-500 mb-1">Client</div>
            <div className="text-sm font-medium text-foreground">{sampleData.clientName || 'Unknown Client'}</div>
          </div>
        </div>
      </NCCardBody>
    </NCCard>
  );
};

const getStatusColor = (status?: string) => {
  if (!status) return 'default';
  
  switch (status.toLowerCase()) {
    case 'completed':
    case 'complete':
      return 'success';
    case 'in progress':
    case 'processing':
      return 'warning';
    case 'pending':
      return 'primary';
    case 'failed':
    case 'error':
      return 'danger';
    default:
      return 'default';
  }
};

const formatDate = (dateString: string) => {
  try {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric'
    });
  } catch {
    return dateString;
  }
};

export default SampleInfoCard;