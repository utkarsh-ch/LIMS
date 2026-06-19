import { NCCard, NCCardBody, NCTextarea } from '../../../../components/base';

interface Props {
  notes: string;
  setNotes: (v: string) => void;
  openOrders: number;
  completedOrders: number;
  lastActivity: string;
}

const ClientRightbar: React.FC<Props> = ({ notes, setNotes, openOrders, completedOrders, lastActivity }) => {
  return (
    <div className="w-[260px] bg-content1 border-l border-divider p-3">
      <div className="mb-2">
        <NCTextarea
          minRows={4}
          placeholder="Notes"
          value={notes}
          onChange={(e) => setNotes(e.target.value)}
        />
      </div>
      <NCCard className="p-0">
        <NCCardBody className="p-3 text-sm">
          <p className="mb-2"><strong>Open Orders:</strong> {openOrders}</p>
          <p className="mb-2"><strong>Completed Orders:</strong> {completedOrders}</p>
          <p className="mb-0"><strong>Last Activity:</strong> {lastActivity}</p>
        </NCCardBody>
      </NCCard>
    </div>
  );
};

export default ClientRightbar;

