import React, { useState } from 'react';
import { Download } from 'lucide-react';
import { NCButton, NCCard, NCCardHeader, NCCardBody, NCInput, NCSelect, SelectItem } from '../../../components/base';

interface ExportTabProps {}

export const ExportTab: React.FC<ExportTabProps> = () => {
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');
  const [orderStatus, setOrderStatus] = useState('All');

  const formatDate = (dateString: string) => {
    if (!dateString) return 'Not selected';
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { 
      year: 'numeric', 
      month: 'short', 
      day: 'numeric' 
    });
  };

  const handleClientExport = () => {
    console.log('Exporting client information...');
    // TODO: Implement client data export
  };

  const handleOrderExport = () => {
    console.log('Exporting order information...', {
      startDate,
      endDate,
      orderStatus
    });
    // TODO: Implement order data export
  };

  return (
    <div className="h-fit bg-transparent space-y-6">
      {/* Client Information Card */}
      <NCCard>
        <NCCardHeader>
          <h3 className="text-lg font-semibold text-foreground">Client Information</h3>
        </NCCardHeader>
        <NCCardBody>
          
          <div className="text-sm text-default-600 mb-4 space-y-1">
            <div>
              <span className="text-foreground font-semibold">Note:</span> The following{' '}
              <code className="px-1 py-0.5 bg-default-100 dark:bg-default/20 rounded text-default-700 dark:text-default-400">
                .csv
              </code>{' '}
              export is compatible with QuickBooks Desktop only.
            </div>
            <div className="text-default-500">
              Integration with QuickBooks Online and Xero will be available soon.
            </div>
          </div>
          
         

              <NCButton
              color="primary"
              onPress={handleClientExport}
              className="mt-4"
              startContent={<Download className="w-4 h-4" />}
            >
              Export Data
            </NCButton>


        </NCCardBody>
      </NCCard>

      {/* Order Information Card */}
      <NCCard>
        <NCCardHeader>
          <h3 className="text-lg font-semibold text-foreground">Order Information</h3>
        </NCCardHeader>
        <NCCardBody>
          
          <div className="text-sm text-default-600 mb-6">
            <span className="text-foreground font-semibold">Note:</span> The following{' '}
            <code className="px-1 py-0.5 bg-default-100 dark:bg-default/20 rounded text-default-700 dark:text-default-400">
              .csv
            </code>{' '}
            export is compatible with most spreadsheet software and QuickBooks Desktop.
          </div>

          <div className="space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label htmlFor="startDate" className="block text-sm font-medium text-default-600 mb-2">
                  Start:
                </label>
                <NCInput
                  id="startDate"
                  type="date"
                  value={startDate}
                  onChange={(e) => setStartDate(e.target.value)}
                  classNames={{
                    label: "text-foreground",
                    input: "text-foreground",
                    inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
                  }}
                />
              </div>

              <div>
                <label htmlFor="endDate" className="block text-sm font-medium text-default-600 mb-2">
                  End:
                </label>
                <NCInput
                  id="endDate"
                  type="date"
                  value={endDate}
                  onChange={(e) => setEndDate(e.target.value)}
                  classNames={{
                    label: "text-foreground",
                    input: "text-foreground",
                    inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
                  }}
                />
              </div>

              <div>
                <label htmlFor="orderStatus" className="block text-sm font-medium text-default-600 mb-2">
                  Select Order Status:
                </label>
                <NCSelect
                  id="orderStatus"
                  selectedKeys={new Set([orderStatus])}
                  onSelectionChange={(keys) => {
                    const selectedStatus = Array.from(keys as Set<string>)[0];
                    if (selectedStatus) setOrderStatus(selectedStatus);
                  }}
                  classNames={{
                    label: "text-foreground",
                    value: "text-foreground",
                    trigger: "bg-content2 data-[hover=true]:bg-content3",
                  }}
                >
                  <SelectItem key="All" className="text-foreground">All</SelectItem>
                  <SelectItem key="Completed" className="text-foreground">Completed</SelectItem>
                  <SelectItem key="Pending" className="text-foreground">Pending</SelectItem>
                  <SelectItem key="Cancelled" className="text-foreground">Cancelled</SelectItem>
                </NCSelect>
              </div>
            </div>

            <div className="text-sm text-default-500 pt-2">
              Download will include orders between{' '}
              <span className="font-semibold text-foreground">{formatDate(startDate)}</span>{' '}
              and{' '}
              <span className="font-semibold text-foreground">{formatDate(endDate)}</span>
            </div>

            <NCButton
              color="primary"
              onPress={handleOrderExport}
              className="mt-4"
              startContent={<Download className="w-4 h-4" />}
            >
              Export Data
            </NCButton>
          </div>
        </NCCardBody>
      </NCCard>
    </div>
  );
};