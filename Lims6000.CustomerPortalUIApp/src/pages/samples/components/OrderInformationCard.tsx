import { NCCard, NCCardHeader, NCCardBody, NCButton } from '../../../components/base';
import { FileText, ExternalLink } from 'lucide-react';
import type { SampleData } from '../hooks/useSampleDetail';

interface Props {
  sampleData: SampleData;
  onViewOrder?: () => void;
}

const OrderInformationCard = ({ sampleData, onViewOrder }: Props) => {
  const formatAddress = (addressLine1?: string, city?: string, state?: string, zip?: string) => {
    const parts = [addressLine1, [city, state].filter(Boolean).join(', '), zip].filter(Boolean);
    return parts.join(', ') || 'Address not provided';
  };

  return (
    <NCCard>
      <NCCardHeader className="pb-3">
        <div className="flex items-center justify-between w-full">
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-blue-50 dark:bg-blue-900/20 flex items-center justify-center">
              <FileText className="w-4 h-4 text-blue-600 dark:text-blue-400" />
            </div>
            <h3 className="font-semibold text-sm text-foreground">Order Information</h3>
          </div>
          {onViewOrder && (
            <NCButton 
              size="sm" 
              variant="bordered" 
              color="primary"
              endContent={<ExternalLink className="w-3 h-3" />}
              onPress={onViewOrder}
            >
              View Order
            </NCButton>
          )}
        </div>
      </NCCardHeader>
      
      <NCCardBody className="pt-0">
        <div className="space-y-4">
          {/* Client Information */}
          <div className="flex items-start justify-between gap-4">
            <div className="flex-1">
              <div className="font-semibold text-base text-foreground mb-1">
                {sampleData.clientName || 'Unknown Client'}
              </div>
              <div className="space-y-1">
                <div className="text-xs text-default-500">
                  <span className="font-medium">License:</span> {sampleData.licenseNumber || 'Not provided'}
                </div>
                <div className="text-xs text-default-500">
                  <span className="font-medium">Address:</span>
                </div>
                <div className="text-xs text-default-600 pl-2">
                  {formatAddress(sampleData.addressLine1, sampleData.city, sampleData.state, sampleData.zip)}
                </div>
              </div>
            </div>
            
            {/* Client Logo Placeholder */}
            <div className="w-16 h-12 bg-gradient-to-br from-gray-100 to-gray-200 dark:from-gray-700 dark:to-gray-800 rounded-md flex items-center justify-center flex-shrink-0">
              <span className="text-xs text-default-400 font-medium">LOGO</span>
            </div>
          </div>

          {/* Order Details */}
          <div className="pt-3 border-t border-divider">
            <div className="grid grid-cols-2 gap-4 text-sm">
              <div>
                <div className="text-xs text-default-500 mb-1">Order Number</div>
                <div className="font-semibold text-foreground">{sampleData.orderNumber || 'N/A'}</div>
              </div>
              <div>
                <div className="text-xs text-default-500 mb-1">Order Status</div>
                <div className="font-semibold text-foreground">{sampleData.orderStatus || 'N/A'}</div>
              </div>
              <div>
                <div className="text-xs text-default-500 mb-1">Date Placed</div>
                <div className="font-medium text-foreground">
                  {sampleData.orderDate ? formatDate(sampleData.orderDate) : 'N/A'}
                </div>
              </div>
              <div>
                <div className="text-xs text-default-500 mb-1">Total Samples</div>
                <div className="font-medium text-foreground">{sampleData.totalSamples || '1'}</div>
              </div>
            </div>
          </div>

          {/* Contact Information */}
          {(sampleData.phone || sampleData.email) && (
            <div className="pt-3 border-t border-divider">
              <div className="text-xs text-default-500 mb-2">Contact Information</div>
              <div className="space-y-1">
                {sampleData.phone && (
                  <div className="text-sm">
                    <span className="text-default-500">Phone:</span>
                    <a 
                      href={`tel:${sampleData.phone.replace(/[^0-9+]/g, '')}`}
                      className="ml-2 text-primary hover:underline font-medium"
                    >
                      {sampleData.phone}
                    </a>
                  </div>
                )}
                {sampleData.email && (
                  <div className="text-sm">
                    <span className="text-default-500">Email:</span>
                    <a 
                      href={`mailto:${sampleData.email}`}
                      className="ml-2 text-primary hover:underline font-medium break-all"
                    >
                      {sampleData.email}
                    </a>
                  </div>
                )}
              </div>
            </div>
          )}
        </div>
      </NCCardBody>
    </NCCard>
  );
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

export default OrderInformationCard;