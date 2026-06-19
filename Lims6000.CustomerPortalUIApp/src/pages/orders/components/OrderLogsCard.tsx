 
import { NCCard, NCButton,  NCTextarea } from '../../../components/base';


interface Props {
  logText: string;
  setLogText: (v: string) => void;
  logSearch: string;
  setLogSearch: (v: string) => void;
}

const OrderLogsCard = ({ logText, setLogText}: Props) => (
  <NCCard className="p-4">
    <div className="flex items-center justify-between mb-3">
      <div className="font-medium">Internal Order Log</div>
      <div className="flex items-center gap-2">
     
      </div>
    </div>
    <hr className="border-divider my-2" />

    {/* Logs */}
    <div className="text-sm mb-4">
      <table className="w-full">
        <tbody>
          <tr>
            <td className="text-default-500 py-1 pr-4 align-top">(Unknown User)</td>
            <td className="py-1">
              <div className="font-medium text-foreground">Created Order</div>
              <div className="text-xs text-default-500 mt-1">9/17/25 12:29 AM</div>
            </td>
          </tr>
          <tr>
            <td className="text-default-500 py-1 pr-4 align-top">Jess Bowersox</td>
            <td className="py-1">
              <div className="font-medium text-foreground">Received Order</div>
              <div className="text-xs text-default-500 mt-1">9/18/25 8:54 PM</div>
            </td>
          </tr>
          <tr>
            <td className="text-default-500 py-1 pr-4 align-top">Brittany Polak</td>
            <td className="py-1">
              <div className="font-medium text-foreground">Completed Order</div>
              <div className="text-xs text-default-500 mt-1">9/19/25 9:57 PM</div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    {/* Add Log box */}
    <div className="mb-3">
      <NCTextarea
        minRows={3}
        placeholder="Add new log entry"
        value={logText}
        onChange={(e) => setLogText(e.target.value)}
        classNames={{ input: 'resize-y' }}
      />
      <NCButton size="sm" className="w-full mt-2" color="primary" onClick={() => setLogText('')}>Add Log</NCButton>
    </div>

    {/* Messages section */}
    
  </NCCard>
);

export default OrderLogsCard;

