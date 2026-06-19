interface Props {
  active: 'Orders' | 'Team' | 'Info' | 'Billing';
  onChange: (tab: 'Orders' | 'Team' | 'Info' | 'Billing') => void;
}

const tabs: Array<'Orders' | 'Team' | 'Info' | 'Billing'> = ['Orders', 'Team', 'Info', 'Billing'];

const ClientTabs: React.FC<Props> = ({ active, onChange }) => {
  return (
    <div className="border-b border-divider mt-2">
      {tabs.map(t => (
        <button
          key={t}
          type="button"
          onClick={() => onChange(t)}
          className={[
            'inline-block px-3 py-2 text-sm font-medium',
            active === t ? 'text-primary border-b-2 border-primary' : 'text-default-600 hover:text-foreground'
          ].join(' ')}
        >
          {t}
        </button>
      ))}
    </div>
  );
};

export default ClientTabs;

