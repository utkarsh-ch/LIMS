import { NCCard, NCCardBody } from '../../../../components/base';
import type { ClientTeamMember } from '../hooks/useClientDetail';

interface Props {
  rows: ClientTeamMember[];
}

const ClientTeamTable: React.FC<Props> = ({ rows }) => {
  return (
    <NCCard className="mt-3">
      <NCCardBody className="p-0">
        <div className="overflow-x-auto">
          <table className="min-w-full text-sm">
            <thead className="bg-default-100">
              <tr className="text-left">
                <th className="px-3 py-2 font-semibold">Name</th>
                <th className="px-3 py-2 font-semibold">Email</th>
                <th className="px-3 py-2 font-semibold">Phone</th>
                <th className="px-3 py-2 font-semibold">Role</th>
              </tr>
            </thead>
            <tbody>
              {rows.map((r, idx) => (
                <tr key={idx} className="border-b border-divider hover:bg-default-50">
                  <td className="px-3 py-2 text-foreground font-medium">{r.name}</td>
                  <td className="px-3 py-2 font-mono">{r.email}</td>
                  <td className="px-3 py-2">{r.phone}</td>
                  <td className="px-3 py-2">{r.role}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </NCCardBody>
    </NCCard>
  );
};

export default ClientTeamTable;

