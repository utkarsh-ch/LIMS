import { NCCard, NCCardHeader, NCCardBody, NCButton, NCCheckbox } from '../../../components/base';
import { Zap, ChevronLeft } from 'lucide-react';
import { useState } from 'react';

interface Props {
  statusText: string;
  dateCompleted?: string;
  dateReceived?: string;
  dateCreated?: string;
  onReturnToInProgress?: () => void;
  onSubmitComplete?: () => void;
  onEditOrder?: () => void;
  onCancelOrder?: () => void;
  onUndoCancelledOrder?: () => void;
}

const OrderStatusCard = ({ 
  statusText, 
  dateCompleted,
  dateReceived,
  dateCreated,
  onReturnToInProgress,
  onSubmitComplete,
  onEditOrder,
  onCancelOrder,
  onUndoCancelledOrder
}: Props) => {
  const [sendEmailToClient, setSendEmailToClient] = useState(false);
  const [submitToMetrc, setSubmitToMetrc] = useState(false);
  const [completePartialOrder, setCompletePartialOrder] = useState(false);
  
  const isCompleted = statusText.toLowerCase() === 'completed' || statusText.toLowerCase() === 'complete';
  const isInProgress = statusText.toLowerCase() === 'in progress' || statusText.toLowerCase() === 'processing';
  const isCancelled = statusText.toLowerCase() === 'cancelled' || statusText.toLowerCase() === 'canceled';

  return (
  <NCCard className="p-4">
    <NCCardHeader className="pb-2">
      <div className="flex items-center justify-between w-full">
        <div className="flex items-center gap-2">
          <Zap className="w-4 h-4 text-default-600" />
          <span>Order Status</span>
        </div>
        <span className="flex items-center gap-1 text-xs bg-blue-100 text-blue-700 px-2 py-0.5 rounded-full">
          <span className="w-2 h-2 bg-blue-600 rounded-full"></span>
          {statusText}
        </span>
      </div>
    </NCCardHeader>
    <hr className="border-divider my-2" />
    <NCCardBody className="pt-0">
      {/* Dates */}
      <div className="text-sm mb-4">
        <table className="w-full">
          <tbody>
            {dateCompleted && (
              <tr>
                <td className="text-default-500 py-1 pr-4 align-top">Date Completed</td>
                <td className="font-medium text-foreground py-1">{dateCompleted}</td>
              </tr>
            )}
            {dateReceived && (
              <tr>
                <td className="text-default-500 py-1 pr-4 align-top">Date Received</td>
                <td className="font-medium text-foreground py-1">{dateReceived}</td>
              </tr>
            )}
            {dateCreated && (
              <tr>
                <td className="text-default-500 py-1 pr-4 align-top">Date Created</td>
                <td className="font-medium text-foreground py-1">{dateCreated}</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {/* Edit Section */}
      <div className="text-sm font-semibold text-foreground mb-3">Edit Order Status</div>

      {/* Conditional Content Based on Status */}
      {isCompleted && onReturnToInProgress && (
        <NCButton
          className="w-full"
          variant="bordered"
          size="sm"
          onPress={onReturnToInProgress}
          startContent={<ChevronLeft className="w-4 h-4" />}
        >
          Return to In Progress
        </NCButton>
      )}

      {isInProgress && (
        <div className="space-y-3">
          {/* Action Buttons */}
          <div className="space-y-2">
            {onSubmitComplete && (
              <NCButton
                className="w-full"
                color="primary"
                size="sm"
                onPress={onSubmitComplete}
              >
                Submit & Complete
              </NCButton>
            )}
            <div className="flex gap-2">
              {onEditOrder && (
                <NCButton
                  className="flex-1"
                  variant="bordered"
                  size="sm"
                  onPress={onEditOrder}
                >
                  Edit Order
                </NCButton>
              )}
              {onCancelOrder && (
                <NCButton
                  className="flex-1"
                  variant="bordered"
                  color="danger"
                  size="sm"
                  onPress={onCancelOrder}
                >
                  Cancel Order
                </NCButton>
              )}
            </div>
          </div>

          {/* Checkboxes - After Buttons */}
          <div className="space-y-2">
            <div>
              <NCCheckbox
                isSelected={sendEmailToClient}
                onValueChange={setSendEmailToClient}
                size="sm"
              >
                Send email to client
              </NCCheckbox>
            </div>
            <div>
              <NCCheckbox
                isSelected={submitToMetrc}
                onValueChange={setSubmitToMetrc}
                size="sm"
              >
                Submit to METRC
              </NCCheckbox>
            </div>
            <div>
              <NCCheckbox
                isSelected={completePartialOrder}
                onValueChange={setCompletePartialOrder}
                size="sm"
              >
                Complete partial order
              </NCCheckbox>
            </div>
          </div>
        </div>
      )}

      {isCancelled && onUndoCancelledOrder && (
        <NCButton
          className="w-full"
          variant="bordered"
          size="sm"
          onPress={onUndoCancelledOrder}
        >
          Undo Cancelled Order
        </NCButton>
      )}
    </NCCardBody>
  </NCCard>
  );
};

export default OrderStatusCard;

