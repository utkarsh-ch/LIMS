import { NCCard } from '../../../components/base';

interface TerpeneResult {
  name: string;
  percentage: string;
  mg_g: string;
}

interface Props {
  results?: TerpeneResult[];
}

const TerpenesCard = ({ results }: Props) => {
  // Default data matching your HTML
  const defaultResults: TerpeneResult[] = [
    { name: 'β-Myrcene', percentage: '1.660%', mg_g: '16.60 mg/g' },
    { name: 'δ-Limonene', percentage: '0.315%', mg_g: '3.15 mg/g' },
    { name: 'β-Caryophyllene', percentage: '0.280%', mg_g: '2.80 mg/g' },
    { name: 'α-Pinene', percentage: '0.277%', mg_g: '2.77 mg/g' },
  ];

  const displayResults = results || defaultResults;

  return (
    <NCCard className="h-auto overflow-hidden">
      <div className="p-5 w-full">
        {/* Header */}
        <h3 className="font-semibold text-foreground mb-4">Terpenes</h3>
        
        {/* Icon row */}
        <div className="flex justify-between text-center mb-4">
          <div className="flex flex-col items-center">
            <div className="w-8 h-8 mb-1 opacity-80 bg-yellow-100 dark:bg-yellow-900/20 rounded-full flex items-center justify-center">
              <span className="text-lg">🍋</span>
            </div>
            <p className="text-sm text-default-600">Lemon</p>
          </div>
          <div className="flex flex-col items-center">
            <div className="w-8 h-8 mb-1 opacity-80 bg-amber-100 dark:bg-amber-900/20 rounded-full flex items-center justify-center">
              <span className="text-lg">🌿</span>
            </div>
            <p className="text-sm text-default-600">Cinnamon</p>
          </div>
          <div className="flex flex-col items-center">
            <div className="w-8 h-8 mb-1 opacity-80 bg-green-100 dark:bg-green-900/20 rounded-full flex items-center justify-center">
              <span className="text-lg">🌾</span>
            </div>
            <p className="text-sm text-default-600">Hops</p>
          </div>
        </div>
        
        {/* Table */}
        <div className="overflow-x-auto">
          <table className="w-full text-sm border-t border-divider">
            <thead className="text-default-500 border-b border-divider">
              <tr>
                <th className="text-left py-2 font-medium">Terpene</th>
                <th className="text-left font-medium">%</th>
                <th className="text-left font-medium">mg/g</th>
              </tr>
            </thead>
            <tbody className="text-foreground">
              {displayResults.map((result, index) => (
                <tr key={index} className={index < displayResults.length - 1 ? "border-b border-divider" : ""}>
                  <td className="py-2">{result.name}</td>
                  <td>{result.percentage}</td>
                  <td>{result.mg_g}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </NCCard>
  );
};

export default TerpenesCard;