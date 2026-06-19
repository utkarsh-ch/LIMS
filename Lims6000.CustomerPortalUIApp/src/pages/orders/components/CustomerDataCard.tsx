import { NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { MapPin } from 'lucide-react';

interface Props {
  clientName: string;
  licenseNumber?: string;
  addressLine1?: string;
  addressLine2?: string;
  city?: string;
  state?: string;
  zip?: string;
  phone?: string;
  email?: string;
  title?: string;
}

const CustomerDataCard = ({
  clientName,
  licenseNumber,
  addressLine1,
  addressLine2,
  city,
  state,
  zip,
  phone,
  email,
  title = "Customer Data",
}: Props) => (
  <NCCard className="p-4">
    <NCCardHeader className="pb-2">
      <div className="flex items-center gap-2">
        <MapPin className="w-4 h-4 text-default-600" />
        <h2 className="font-semibold text-sm text-foreground">{title}</h2>
      </div>
    </NCCardHeader>
    <hr className="border-divider my-2" />
    <NCCardBody className="pt-0">
      <div className="text-sm">
        <table className="w-full">
          <tbody>
            <tr>
              <td className="text-default-500 py-1 pr-4 align-top">Client</td>
              <td className="font-medium text-foreground py-1">
                {clientName}
                {licenseNumber && (
                  <div className="text-default-500 text-xs mt-1">License: {licenseNumber}</div>
                )}
              </td>
            </tr>
            <tr>
              <td className="text-default-500 py-1 pr-4 align-top">Address</td>
              <td className="font-medium leading-tight text-foreground py-1">
                {addressLine1 && <>{addressLine1}<br /></>}
                {addressLine2 && <>{addressLine2}<br /></>}
                {[city, state, zip].filter(Boolean).join(', ')}
              </td>
            </tr>
            {phone && (
              <tr>
                <td className="text-default-500 py-1 pr-4 align-top">Phone Number</td>
                <td className="font-medium text-foreground py-1">
                  <a href={`tel:${phone.replace(/[^0-9+]/g, '')}`} className="text-primary hover:underline">
                    {phone}
                  </a>
                </td>
              </tr>
            )}
            {email && (
              <tr>
                <td className="text-default-500 py-1 pr-4 align-top">Email</td>
                <td className="font-medium py-1">
                  <a href={`mailto:${email}`} className="text-primary hover:underline">
                    {email}
                  </a>
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </NCCardBody>
  </NCCard>
);

export default CustomerDataCard;