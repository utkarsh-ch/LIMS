import { NCButton, NCSecondaryButton } from '../../../../components/base';

interface Props {
  onNewClient?: () => void;
  onNewTrainingClient?: () => void;
  onExport?: () => void;
}

const ClientTopbar: React.FC<Props> = ({ onNewClient, onNewTrainingClient, onExport }) => {
  return (
    <div className="flex items-center justify-end px-4 py-2 border-b border-divider bg-content1">
      <NCButton size="sm" onClick={onNewClient}>New Client</NCButton>
      <div className="ml-2" />
      <NCSecondaryButton size="sm" onClick={onNewTrainingClient}>New Training Client</NCSecondaryButton>
      <div className="ml-2" />
      <NCSecondaryButton size="sm" onClick={onExport}>Export</NCSecondaryButton>
    </div>
  );
};

export default ClientTopbar;

