import { NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { Mail } from 'lucide-react';

interface Props {
  orderCompleteMessage?: string;
  title?: string;
}

const MessagesToClientCard = ({ orderCompleteMessage, title = "Messages to Client" }: Props) => (
  <NCCard className="p-4">
    <NCCardHeader className="pb-2">
      <div className="flex items-center gap-3">
        <div className="w-9 h-9 rounded-lg bg-indigo-50 flex items-center justify-center">
          <Mail className="w-5 h-5 text-indigo-600" />
        </div>
        <h3 className="font-semibold text-sm text-foreground">{title}</h3>
      </div>
    </NCCardHeader>
    <hr className="border-divider my-2" />
    <NCCardBody className="pt-0">
      <div className="mb-2">
        <label className="block text-xs text-default-500 mb-2">
          <strong>Order Complete Message:</strong>
        </label>
        <div className="bg-content1 rounded-lg text-sm text-foreground">
          {orderCompleteMessage || "Corrected CoAs for all Metrc #s in this order."}
        </div>
      </div>
    </NCCardBody>
  </NCCard>
);

export default MessagesToClientCard;