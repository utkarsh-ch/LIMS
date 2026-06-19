import { NCCard, NCCardHeader, NCButton, NCDropdown, NCDropdownTrigger, NCDropdownMenu, NCDropdownItem } from '../../../components/base';
import { ChevronDown, Receipt, BaggageClaim, FileCheck, FilePen, CloudUpload, CloudOff, Scale, UserPen, ChevronRight,  Printer, FolderDown, Mail } from 'lucide-react';
import OrderSamplesGrid from './OrderSamplesGrid';
import type { NCSample } from '../../../types/samples.types';

interface Props {
  rows: NCSample[];
  onExportCsv: () => void;
}

const SamplesOverviewCard = ({ rows, onExportCsv }: Props) => (
  <NCCard className="p-4">
    <NCCardHeader className="pb-2">
      <div className="flex items-center justify-between w-full">
        <span>Sample Overview</span>
        <div className="flex items-center gap-2">
          <NCDropdown>
            <NCDropdownTrigger>
              <NCButton id="order_actions_menu" aria-label="Order Actions" size="sm" variant="bordered" endContent={<ChevronDown className="w-3 h-3" />}>Order Actions</NCButton>
            </NCDropdownTrigger>
            <NCDropdownMenu aria-label="Order actions menu" className="min-w-[240px]">
              <NCDropdownItem key="action_view_invoice" startContent={<Receipt className="w-4 h-4" />}>Invoice</NCDropdownItem>
              <NCDropdownItem key="action_view_chain_of_custody" startContent={<BaggageClaim className="w-4 h-4" />}>Chain of Custody</NCDropdownItem>
              <NCDropdownItem key="action_view_reports" startContent={<FileCheck className="w-4 h-4" />}>View Reports</NCDropdownItem>
              <NCDropdownItem key="action_view_draft_reports" isDisabled startContent={<FilePen className="w-4 h-4" />}>View Draft Reports</NCDropdownItem>
              <NCDropdownItem key="action_publish_reports" isDisabled startContent={<CloudUpload className="w-4 h-4" />}>Publish Results</NCDropdownItem>
              <NCDropdownItem key="action_unpublish_reports" startContent={<CloudOff className="w-4 h-4" />}>Unpublish Results</NCDropdownItem>
              <NCDropdownItem key="action_adjust_weight" startContent={<Scale className="w-4 h-4" />}>Adjust Weight</NCDropdownItem>
              <NCDropdownItem key="action_change_client" isDisabled startContent={<UserPen className="w-4 h-4" />}>Change Client</NCDropdownItem>
              <NCDropdownItem key="sub_menu_print" startContent={<Printer className="w-4 h-4" />} endContent={<ChevronRight className="w-3 h-3" />}>Print</NCDropdownItem>
              <NCDropdownItem key="sub_menu_exports" startContent={<FolderDown className="w-4 h-4" />} endContent={<ChevronRight className="w-3 h-3" />}>Export</NCDropdownItem>
              <NCDropdownItem key="action_email_sample_results" startContent={<Mail className="w-4 h-4" />}>Email Sample Results</NCDropdownItem>
            </NCDropdownMenu>
          </NCDropdown>
          <NCButton size="sm" variant="bordered" onClick={onExportCsv}>Export CSV</NCButton>
        </div>
      </div>
    </NCCardHeader>
    <hr className="border-divider my-2" />
    <div className="pt-0 text-sm">
      <div className="text-xs text-default-500 mb-2">Samples</div>
      <OrderSamplesGrid rows={rows} />
    </div>
  </NCCard>
);

export default SamplesOverviewCard;

