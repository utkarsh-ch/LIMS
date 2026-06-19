import { NCCard, NCCardBody, NCButton } from '../../../components/base';
import { Download } from 'lucide-react';

interface Props {
  invoiceNumber: string;
  totalAmount: string;
  dateCreated?: string | null;
  lastUpdated?: string | null;
  title?: string;
  onRecordPayment: () => void;
  onDownloadInvoice?: () => void;
  hidepricing?: boolean;
}

const formatDate = (value?: string | null) => {
  if (!value) return '-';
  try {
    const d = new Date(value);
    return isNaN(d.getTime()) ? value : d.toLocaleDateString();
  } catch {
    return value;
  }
};

const InvoiceCard = ({ invoiceNumber, totalAmount, dateCreated, lastUpdated, title = "Order Summary", onRecordPayment, onDownloadInvoice, hidepricing = false }: Props) => (
  <NCCard className="p-4">
    <div className="flex items-center justify-between mb-3">
      <div className="font-medium">{title}</div>
      <div className="flex items-center gap-2">
        <NCButton size="sm" variant="bordered" onClick={onRecordPayment}>Record Payment</NCButton>
        {onDownloadInvoice && (
          <NCButton 
            size="sm" 
            variant="bordered" 
            onClick={onDownloadInvoice}
            startContent={<Download className="w-4 h-4" />}
          >
            Download Invoice
          </NCButton>
        )}
      </div>
    </div>
    <hr className="border-divider my-2" />
    <NCCardBody className="pt-0 text-sm">
      <div className="grid grid-cols-2 gap-4">
        <div>
          <div className="text-xs text-default-500">Invoice #</div>
          <div className="text-foreground">{invoiceNumber}</div>
        </div>
        <div>
          <div className="text-xs text-default-500">Total</div>
          <div className="text-foreground">{totalAmount}</div>
        </div>
        <div>
          <div className="text-xs text-default-500">Created</div>
          <div className="text-foreground">{formatDate(dateCreated)}</div>
        </div>
        <div>
          <div className="text-xs text-default-500">Last Updated</div>
          <div className="text-foreground">{formatDate(lastUpdated)}</div>
        </div>
      </div>

      <hr className="border-divider my-3" />

      {/* Invoice Lines */}
      <div className="text-xs text-default-500 mb-2">Tests Ordered</div>
      <div className="grid grid-cols-12 gap-2 font-medium text-default-600">
        <div className="col-span-6">Item</div>
        <div className="col-span-2 text-right">Quantity</div>
        <div className="col-span-2 text-right">Unit Price</div>
        <div className="col-span-2 text-right">Total Price</div>
      </div>
      <div className="border-t border-divider my-2" />

      {/* Line: Processed Product */}
      <div className="grid grid-cols-12 gap-2 items-start py-1">
        <div className="col-span-6">
          <div className="text-foreground">Processed Product (Previously Tested)</div>
          <div className="text-xs text-default-500">Foreign Matter, Microbial, Potency</div>
        </div>
        <div className="col-span-2 text-right">2</div>
        <div className="col-span-2 text-right">$240.00</div>
        <div className="col-span-2 text-right">$480.00</div>
      </div>

      <div className="border-t border-divider my-2" />

      {/* Line: Pick Up Charge */}
      <div className="grid grid-cols-12 gap-2 items-start py-2">
        <div className="col-span-12">
          <div className="text-foreground">Pick Up Charge</div>
          <div className="text-xs text-default-500 mb-2">Please look below for instructions</div>
          <div className="flex items-center gap-2">
            <NCButton size="sm" color="primary">Submit Order for Quote</NCButton>
            <NCButton size="sm" variant="bordered">Submit Order for Quote</NCButton>
          </div>
        </div>
      </div>

      {!hidepricing && (
        <>
          <div className="border-t border-divider my-2" />
          {/* Totals */}
          <div className="flex flex-col items-end gap-1 text-sm">
            <div className="flex items-center gap-6">
              <span className="text-default-600">SUBTOTAL:</span>
              <span className="font-medium text-foreground">$480.00</span>
            </div>
            <div className="flex items-center gap-6">
              <span className="text-default-600">TAX (0%):</span>
              <span className="font-medium text-foreground">$0.00</span>
            </div>
            <div className="flex items-center gap-6">
              <span className="text-default-600">TOTAL:</span>
              <span className="font-semibold text-foreground">$480.00</span>
            </div>
          </div>
        </>
      )}
    </NCCardBody>
  </NCCard>
);

export default InvoiceCard;

