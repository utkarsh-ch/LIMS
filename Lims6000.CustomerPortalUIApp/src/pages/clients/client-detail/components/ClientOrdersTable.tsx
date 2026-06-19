import { NCCard, NCCardBody, NCStatusChip } from '../../../../components/base';
import type { ClientOrderRow } from '../hooks/useClientDetail';

interface Props {
  rows: ClientOrderRow[];
}

const statusToChip = (status: ClientOrderRow['status']) => {
  switch (status) {
    case 'In Progress':
      return <NCStatusChip status="warning">In Progress</NCStatusChip>;
    case 'Placed':
      return <NCStatusChip status="success">Placed</NCStatusChip>;
    case 'Canceled':
      return <NCStatusChip status="default">Canceled</NCStatusChip>;
  }
};

const paidToChip = (paid: ClientOrderRow['paid']) => {
  return paid === 'Paid'
    ? <NCStatusChip status="success">Paid</NCStatusChip>
    : <NCStatusChip status="danger">Not Paid</NCStatusChip>;
};

const deliveryToChip = (delivery: ClientOrderRow['delivery']) => {
  return <NCStatusChip status="warning">{delivery}</NCStatusChip>;
};

const ClientOrdersTable: React.FC<Props> = ({ rows }) => {
  return (
    <NCCard className="mt-3">
      <NCCardBody className="p-0">
        <div className="overflow-x-auto">
          <table className="min-w-full text-sm">
            <thead className="bg-default-100">
              <tr className="text-left">
                <th className="px-3 py-2 font-semibold">Order</th>
                <th className="px-3 py-2 font-semibold"># Samples</th>
                <th className="px-3 py-2 font-semibold">Status</th>
                <th className="px-3 py-2 font-semibold">Paid</th>
                <th className="px-3 py-2 font-semibold">Delivery</th>
                <th className="px-3 py-2 font-semibold">Invoice</th>
                <th className="px-3 py-2 font-semibold">CoC</th>
                <th className="px-3 py-2 font-semibold">Created</th>
                <th className="px-3 py-2 font-semibold">Verified</th>
                <th className="px-3 py-2 font-semibold">Completed</th>
                <th className="px-3 py-2 font-semibold">Last Updated</th>
              </tr>
            </thead>
            <tbody>
              {rows.map((r) => (
                <tr key={r.orderNumber} className="border-b border-divider hover:bg-default-50">
                  <td className="px-3 py-2 text-foreground font-medium">{r.orderNumber}</td>
                  <td className="px-3 py-2">{r.samplesCount}</td>
                  <td className="px-3 py-2">{statusToChip(r.status)}</td>
                  <td className="px-3 py-2">{paidToChip(r.paid)}</td>
                  <td className="px-3 py-2">{deliveryToChip(r.delivery)}</td>
                  <td className="px-3 py-2 font-mono">{r.invoiceNumber}</td>
                  <td className="px-3 py-2 font-mono">{r.coc}</td>
                  <td className="px-3 py-2">{r.created}</td>
                  <td className="px-3 py-2">{r.verified}</td>
                  <td className="px-3 py-2">{r.completed}</td>
                  <td className="px-3 py-2">{r.lastUpdated}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </NCCardBody>
    </NCCard>
  );
};

export default ClientOrdersTable;
