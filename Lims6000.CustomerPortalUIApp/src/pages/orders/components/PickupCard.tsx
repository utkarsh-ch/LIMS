import { NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { MapPin } from 'lucide-react';

const PickupCard = () => (
  <NCCard className="p-4">
    <NCCardHeader className="pb-2">
      <div className="flex items-center gap-2">
        <MapPin className="w-4 h-4 text-default-600" />
        <h2 className="font-semibold text-sm text-foreground">Pickup Details</h2>
      </div>
    </NCCardHeader>
    <hr className="border-divider my-2" />
    <NCCardBody className="pt-0">
      <div className="text-sm space-y-2">
        <div>
          <p className="text-default-500">Address</p>
          <p className="font-medium leading-tight text-foreground">
            Greenleaf Cultivation<br />
            15335 Madison Rd.<br />
            Middlefield, OH 44062
          </p>
        </div>
        <div>
          <p className="text-default-500">Phone Number</p>
          <p className="font-medium text-foreground">(888) 888-8888</p>
        </div>
      </div>
    </NCCardBody>
  </NCCard>
);

export default PickupCard;

