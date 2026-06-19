import { NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { MapPin, Phone, CreditCard } from 'lucide-react';

interface Props {
  clientName: string;
  labName?: string;
  licenseNumber?: string;
  phone?: string;
  email?: string;
  addressLine1?: string;
  city?: string;
  state?: string;
  dateCreated?: string | null;
  dateReceived?: string | null;
  dateCompleted?: string | null;
}

const formatDateMDY = (value?: string | null) => {
  if (!value) return '-';
  try {
    const d = new Date(value);
    return isNaN(d.getTime()) ? value : d.toLocaleDateString('en-US');
  } catch {
    return value;
  }
};

const OrderDetailsCard = ({
  clientName,
  labName,
  licenseNumber,
  phone,
  email,
  addressLine1,
  city,
  state,
  dateCreated,
  dateReceived,
  dateCompleted,
}: Props) => (
  <NCCard className="p-4">
    <NCCardHeader className="pb-2">
      <div className="flex items-center justify-between w-full">
        <span>Order Details</span>
      </div>
    </NCCardHeader>
    <hr className="border-divider my-2" />
    <NCCardBody className="pt-0 text-sm">
      {/* Client Section */}
      <div className="text-sm font-semibold text-foreground mb-2">Client</div>
      <div className="ml-2 space-y-1">
        <div className="font-medium">{`${clientName}${labName ? ' - ' + labName : ''}`}</div>
        {licenseNumber && (
          <div className="flex items-center gap-1 text-foreground">
            <CreditCard className="w-4 h-4 text-default-500" />
            <span>{licenseNumber}</span>
          </div>
        )}
        {phone && (
          <div className="flex items-center gap-1">
            <Phone className="w-4 h-4 text-default-500" />
            <a href={`tel:${phone.replace(/[^0-9+]/g, '')}`} className="text-primary hover:underline">{phone}</a>
          </div>
        )}
        {email && (
          <div>
            <span className="mr-1">✉️</span>
            <a href={`mailto:${email}`} className="text-primary hover:underline">{email}</a>
          </div>
        )}
        <div className="text-foreground flex items-start gap-1">
          <MapPin className="w-4 h-4 mt-0.5 text-default-500" />
          <div>
            {addressLine1 || '-'}
            <br />
            {[city, state].filter(Boolean).join(', ')}
          </div>
        </div>
      </div>

      {/* Dates */}
      <div className="mt-4 text-sm text-foreground space-y-1">
        <div><span className="font-medium">Order Created:</span> {formatDateMDY(dateCreated)}</div>
        <div><span className="font-medium">Date Received:</span> {formatDateMDY(dateReceived)}</div>
        <div><span className="font-medium">Date Completed:</span> {formatDateMDY(dateCompleted)}</div>
      </div>
    </NCCardBody>
  </NCCard>
);

export default OrderDetailsCard;

