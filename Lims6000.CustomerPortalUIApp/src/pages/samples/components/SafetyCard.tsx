import { NCCard } from '../../../components/base';

interface SafetyTest {
  name: string;
  status: 'pass' | 'fail' | 'completed';
}

interface Props {
  tests?: SafetyTest[];
  overallStatus?: 'pass' | 'fail';
}

const SafetyCard = ({ tests, overallStatus }: Props) => {
  // Default data matching your HTML
  const defaultTests: SafetyTest[] = [
    { name: 'Foreign Matter', status: 'fail' },
    { name: 'Heavy Metals', status: 'pass' },
    { name: 'Microbials', status: 'pass' },
    { name: 'Mycotoxins', status: 'pass' },
    { name: 'Pesticides', status: 'pass' },
    { name: 'Water Activity', status: 'completed' },
    { name: 'Solvents', status: 'completed' },
    { name: 'DNA', status: 'completed' },
  ];

  const displayTests = tests || defaultTests;
  const displayOverallStatus = overallStatus ?? 'fail';

  const getStatusClass = (status: 'pass' | 'fail' | 'completed') => {
    switch (status) {
      case 'pass':
        return 'text-success font-semibold';
      case 'fail':
        return 'text-danger font-semibold';
      case 'completed':
        return 'text-default-500 font-medium';
      default:
        return 'text-default-500';
    }
  };

  const getStatusText = (status: 'pass' | 'fail' | 'completed') => {
    switch (status) {
      case 'pass':
        return 'Pass';
      case 'fail':
        return 'Fail';
      case 'completed':
        return 'Completed';
      default:
        return status;
    }
  };

  return (
    <NCCard className="overflow-hidden h-auto">
      {/* Red Header */}
      <div className="flex justify-between items-center bg-red-50 dark:bg-red-900/20 text-danger px-5 py-4 border-b border-divider">
        <div className="flex items-center gap-2">
          <div className="w-2.5 h-2.5 bg-danger rounded-full"></div>
          <span className="font-medium">Safety</span>
        </div>
        <strong className="font-bold">{displayOverallStatus === 'fail' ? 'Fail' : 'Pass'}</strong>
      </div>
      
      {/* Table */}
      <div className="w-full">
        <table className="w-full border-collapse">
          <thead>
            <tr>
              <th className="text-left py-3 px-5 text-sm font-medium text-default-500 border-b border-divider">
                Test
              </th>
              <th className="text-left py-3 px-5 text-sm font-medium text-default-500 border-b border-divider">
                Status
              </th>
            </tr>
          </thead>
          <tbody>
            {displayTests.map((test, index) => (
              <tr key={index} className={index < displayTests.length - 1 ? "border-b border-divider" : ""}>
                <td className="py-3 px-5 text-sm text-foreground">{test.name}</td>
                <td className={`py-3 px-5 text-sm ${getStatusClass(test.status)}`}>
                  {getStatusText(test.status)}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </NCCard>
  );
};

export default SafetyCard;