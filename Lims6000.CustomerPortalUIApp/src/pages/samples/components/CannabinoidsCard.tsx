import { NCCard } from '../../../components/base';

interface CannabinoidResult {
  name: string;
  percentage: string;
  mg_g: string;
  isLoq?: boolean;
}

interface Props {
  results?: CannabinoidResult[];
  totalThc?: string;
  totalCbd?: string;
  moisture?: string;
}

const CannabinoidsCard = ({ results, totalThc, totalCbd, moisture }: Props) => {
  // Default data matching your HTML
  const defaultResults: CannabinoidResult[] = [
    { name: 'THCa', percentage: '23.500%', mg_g: '235.00 mg/g' },
    { name: 'Δ9-THC', percentage: '1.600%', mg_g: '16.00 mg/g' },
    { name: 'Δ8-THC', percentage: '<LOQ', mg_g: '<LOQ', isLoq: true },
    { name: 'THCV', percentage: '<LOQ', mg_g: 'LOQ', isLoq: true },
  ];

  const displayResults = results || defaultResults;
  const displayTotalThc = totalThc ?? '22.200%';
  const displayTotalCbd = totalCbd ?? '0.077%';
  const displayMoisture = moisture ?? '9.910%';

  return (
    <NCCard className="overflow-hidden h-auto">
      {/* Header */}
      <div className="text-lg font-semibold px-5 py-4 border-b border-divider text-foreground">
        Cannabinoids
      </div>
      
      {/* Summary Grid */}
      <div className="grid grid-cols-3 text-center border-b border-divider">
        <div className="px-2.5 py-3.5">
          <div className="text-lg font-bold text-foreground">{displayTotalThc}</div>
          <span className="block text-xs text-default-500 mt-1">Total THC</span>
        </div>
        <div className="px-2.5 py-3.5">
          <div className="text-lg font-bold text-foreground">{displayTotalCbd}</div>
          <span className="block text-xs text-default-500 mt-1">Total CBD</span>
        </div>
        <div className="px-2.5 py-3.5">
          <div className="text-lg font-bold text-foreground">{displayMoisture}</div>
          <span className="block text-xs text-default-500 mt-1">Moisture</span>
        </div>
      </div>
      
      {/* Table */}
      <div className="w-full">
        <table className="w-full border-collapse">
          <thead>
            <tr>
              <th className="text-left py-3 px-5 text-sm font-medium text-default-500 border-b border-divider">
                Cannabinoids
              </th>
              <th className="text-left py-3 px-5 text-sm font-medium text-default-500 border-b border-divider">
                Mass (%)
              </th>
              <th className="text-left py-3 px-5 text-sm font-medium text-default-500 border-b border-divider">
                Mass (mg/g)
              </th>
            </tr>
          </thead>
          <tbody>
            {displayResults.map((result, index) => (
              <tr key={index} className={index < displayResults.length - 1 ? "border-b border-divider" : ""}>
                <td className="py-3 px-5 text-sm text-foreground">{result.name}</td>
                <td className={`py-3 px-5 text-sm ${result.isLoq ? 'text-default-400 italic' : 'text-foreground'}`}>
                  {result.percentage}
                </td>
                <td className={`py-3 px-5 text-sm ${result.isLoq ? 'text-default-400 italic' : 'text-foreground'}`}>
                  {result.mg_g}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </NCCard>
  );
};

export default CannabinoidsCard;