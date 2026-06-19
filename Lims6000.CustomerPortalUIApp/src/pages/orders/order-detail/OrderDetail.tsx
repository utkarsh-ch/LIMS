import { NCButton, NCSwitch } from '../../../components/base';
import OrderStatusCard from '../components/OrderStatusCard';
import CustomerDataCard from '../components/CustomerDataCard';
import InvoiceCard from '../components/InvoiceCard';
import PickupCard from '../components/PickupCard';
import MessagesToClientCard from '../components/MessagesToClientCard';
import OrderLogsCard from '../components/OrderLogsCard';
import SamplesOverviewCard from '../components/SamplesOverviewCard';
import OrderDetailsCard from '../components/OrderDetailsCard';
import RecordPaymentDrawer from '../components/RecordPaymentDrawer';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import { useState } from 'react';
import { useOrderDetail } from '../hooks/useOrderDetail';


const OrderDetail = () => {
  const {
    data,
    loading,
    error,
    sampleRows,
    exportSamplesCsv,
    navigatePrev,
    navigateNext,
    logText,
    setLogText,
    logSearch,
    setLogSearch,
    isPaymentOpen,
    setIsPaymentOpen,
  } = useOrderDetail();

  // State for client-face/lab-face toggle
  const [isClientFace, setIsClientFace] = useState(true);

  // Helper function to check if value should show TBD
  const shouldShowTBD = (value: any) => {
    return !value || value === 'TBD' || value === '-' || value === '';
  };

  // Helper function to render a simple chip
  const renderChip = (value: any, type: 'status' | 'delivery' | 'paid') => {
    if (shouldShowTBD(value)) {
      return <span className="text-default-400 text-sm">TBD</span>;
    }

    let colorClasses = '';
    let displayText = '';

    if (type === 'status') {
      displayText = value;
      switch (value?.toLowerCase()) {
        case 'placed':
          colorClasses = 'bg-blue-100 text-blue-800 dark:bg-blue-900/30 dark:text-blue-300';
          break;
        case 'in progress':
        case 'processing':
          colorClasses = 'bg-amber-100 text-amber-800 dark:bg-amber-900/30 dark:text-amber-300';
          break;
        case 'completed':
        case 'complete':
          colorClasses = 'bg-emerald-100 text-emerald-800 dark:bg-emerald-900/30 dark:text-emerald-300';
          break;
        case 'cancelled':
        case 'canceled':
          colorClasses = 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300';
          break;
        default:
          colorClasses = 'bg-gray-100 text-gray-800 dark:bg-gray-700/30 dark:text-gray-300';
      }
    } else if (type === 'delivery') {
      displayText = value;
      switch (value?.toLowerCase()) {
        case 'pickup':
          colorClasses = 'bg-purple-100 text-purple-800 dark:bg-purple-900/30 dark:text-purple-300';
          break;
        case 'delivery':
          colorClasses = 'bg-indigo-100 text-indigo-800 dark:bg-indigo-900/30 dark:text-indigo-300';
          break;
        default:
          colorClasses = 'bg-gray-100 text-gray-800 dark:bg-gray-700/30 dark:text-gray-300';
      }
    } else if (type === 'paid') {
      const isPaid = typeof value === 'boolean' ? value : value?.toLowerCase() === 'paid';
      displayText = typeof value === 'boolean' ? (value ? 'Paid' : 'Not Paid') : value;
      colorClasses = isPaid
        ? 'bg-green-100 text-green-800 dark:bg-green-900/30 dark:text-green-300'
        : 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300';
    }

    return (
      <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-medium ${colorClasses}`}>
        {displayText}
      </span>
    );
  };

  const fmtMDY = (value?: string | null) => {
    if (!value) return '-';
    try {
      const d = new Date(value);
      return isNaN(d.getTime()) ? '-' : d.toLocaleDateString('en-US');
    } catch {
      return '-';
    }
  };

  if (loading) {
    return (
      <div className="p-4 flex items-center justify-center min-h-[400px]">
        <div className="text-center">
          <div className="text-default-500">Loading order details...</div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="p-4 flex items-center justify-center min-h-[400px]">
        <div className="text-center">
          <div className="text-danger mb-2">Error loading order</div>
          <div className="text-default-500">{error}</div>
        </div>
      </div>
    );
  }

  if (!data) {
    return (
      <div className="p-4 flex items-center justify-center min-h-[400px]">
        <div className="text-center">
          <div className="text-default-500">Order not found</div>
        </div>
      </div>
    );
  }

  return (
    <div className="flex-1 overflow-auto">
      <div className="p-4 min-h-full">
        {/* Prev/Next order controls */}
        <div className="flex items-center justify-between mb-6">
          {/* Client Face / Lab Face Toggle */}
          <div className="flex items-center gap-3">
            <span className="text-sm text-default-600">Lab Face</span>
            <NCSwitch
              isSelected={isClientFace}
              onValueChange={setIsClientFace}
              color="primary"
              size="sm"
            />
            <span className="text-sm text-default-600">Client Face</span>
          </div>
          
          <div></div>
        </div>
        {/* Header strip */}
        <div className="bg-content1 border-b border-divider rounded-none -mx-4 -mt-4 px-4 py-3 mb-4">
        <div className="flex items-center justify-between">


          <div>
            <div className="text-lg font-semibold text-foreground">View Order # {data.orderNumber} - {data.clientName}{data.labName ? ` - ${data.labName}` : ''}</div>
            
           <div className="flex items-center gap-2 mt-3">
            <NCButton size="sm" variant="bordered" startContent={<ChevronLeft className="w-4 h-4" />} onClick={navigatePrev}>
              Previous Order
            </NCButton>
            <NCButton size="sm" variant="bordered" endContent={<ChevronRight className="w-4 h-4" />} onClick={navigateNext}>
              Next Order
            </NCButton>
          </div>

            <div className="mt-1 flex flex-col gap-0.5">
            </div>
          </div>
          <div className="flex items-center gap-2 flex-wrap">
            {data && (
              <>
                {renderChip(data.paid, 'paid')}
                {renderChip(data.status, 'status')}
                {renderChip(data.delivery, 'delivery')}
              </>
            )}
          </div>
        </div>
      </div>

      {isClientFace ? (
        /* CLIENT FACE VIEW */
        <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
          {/* Left: Overview + Order Summary (3 cols) */}
          <div className="lg:col-span-3 flex flex-col gap-4">
            <SamplesOverviewCard rows={sampleRows} onExportCsv={exportSamplesCsv} />

            <InvoiceCard
              invoiceNumber={data.invoiceNumber}
              totalAmount={data.totalAmount}
              dateCreated={data.dateCreated}
              lastUpdated={data.lastUpdated}
              title={isClientFace ? "Order Summary" : "Invoice"}
              onRecordPayment={() => setIsPaymentOpen(true)}
              onDownloadInvoice={() => console.log('Download invoice clicked')}
              hidepricing={isClientFace}
            />
          </div>

          {/* Right: Order Details + Pickup (2 cols) */}
          <div className="lg:col-span-2 flex flex-col gap-4">
            <CustomerDataCard
              clientName={data.clientName}
              licenseNumber={data.licenseNumber}
              addressLine1={data.addressLine1}
              addressLine2={data.addressLine2}
              city={data.city}
              state={data.state}
              zip={data.zip}
              phone={data.phone}
              email={data.email}
              title="My Data"
            />

            <OrderDetailsCard
              clientName={data.clientName}
              labName={data.labName}
              licenseNumber={data.licenseNumber}
              phone={data.phone}
              email={data.email}
              addressLine1={data.addressLine1}
              city={data.city}
              state={data.state}
              dateCreated={data.dateCreated}
              dateReceived={data.dateReceived}
              dateCompleted={data.dateCompleted}
            />

            <PickupCard />
            
            <MessagesToClientCard title={isClientFace ? "Messages" : "Messages to Client"} />
          </div>
        </div>
      ) : (
        /* LAB FACE VIEW */
        <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
          {/* Left: Overview + Order Summary (3 cols) */}
          <div className="lg:col-span-3 flex flex-col gap-4">
            <SamplesOverviewCard rows={sampleRows} onExportCsv={exportSamplesCsv} />

            <InvoiceCard
              invoiceNumber={data.invoiceNumber}
              totalAmount={data.totalAmount}
              dateCreated={data.dateCreated}
              lastUpdated={data.lastUpdated}
              title={isClientFace ? "Order Summary" : "Invoice"}
              onRecordPayment={() => setIsPaymentOpen(true)}
              onDownloadInvoice={() => console.log('Download invoice clicked')}
              hidepricing={isClientFace}
            />
          </div>

          {/* Right: Status + Details + Logs + Pickup (2 cols) */}
          <div className="lg:col-span-2 flex flex-col gap-4">
            <OrderStatusCard 
              statusText={data.status || "Completed"} 
              dateCompleted={fmtMDY(data.dateCompleted)}
              dateReceived={fmtMDY(data.dateReceived)}
              dateCreated={fmtMDY(data.dateCreated)}
              onReturnToInProgress={() => console.log('Return to In Progress')}
              onSubmitComplete={() => console.log('Submit & Complete')}
              onEditOrder={() => console.log('Edit Order')}
              onCancelOrder={() => console.log('Cancel Order')}
              onUndoCancelledOrder={() => console.log('Undo Cancelled Order')}
            />

            <CustomerDataCard
              clientName={data.clientName}
              licenseNumber={data.licenseNumber}
              addressLine1={data.addressLine1}
              addressLine2={data.addressLine2}
              city={data.city}
              state={data.state}
              zip={data.zip}
              phone={data.phone}
              email={data.email}
              title="Customer Data"
            />

            <OrderDetailsCard
              clientName={data.clientName}
              labName={data.labName}
              licenseNumber={data.licenseNumber}
              phone={data.phone}
              email={data.email}
              addressLine1={data.addressLine1}
              city={data.city}
              state={data.state}
              dateCreated={data.dateCreated}
              dateReceived={data.dateReceived}
              dateCompleted={data.dateCompleted}
            />

            <OrderLogsCard
              logText={logText}
              setLogText={setLogText}
              logSearch={logSearch}
              setLogSearch={setLogSearch}
            />

            <PickupCard />
            
            <MessagesToClientCard title={isClientFace ? "Messages" : "Messages to Client"} />
          </div>
        </div>
      )}
        <RecordPaymentDrawer isOpen={isPaymentOpen} onOpenChange={setIsPaymentOpen} />
      </div>
    </div>
  );
};

export default OrderDetail;
