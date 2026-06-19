import { useState } from 'react';
import { X } from 'lucide-react';
import { NCButton, NCSecondaryButton, NCTextarea } from '../../../components/base';

interface NotesModalProps {
  isOpen: boolean;
  onOpenChange: (open: boolean) => void;
  onSave: (noteData: NoteData) => void;
}

interface NoteData {
  content: string;
}

export const NotesModal: React.FC<NotesModalProps> = ({
  isOpen,
  onOpenChange,
  onSave
}) => {
  const [noteContent, setNoteContent] = useState<string>('');

  const handleSave = () => {
    if (noteContent.trim()) {
      onSave({ content: noteContent.trim() });
      onOpenChange(false);
      setNoteContent('');
    }
  };

  const handleCancel = () => {
    onOpenChange(false);
    setNoteContent('');
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black bg-opacity-40 flex items-center justify-center z-50">
      <div className="bg-content1 rounded-xl shadow-lg w-full max-w-md p-6 mx-4">
        {/* Header */}
        <div className="flex justify-between items-start mb-4">
          <div>
            <h2 className="text-lg font-semibold text-foreground">Notes</h2>
            <p className="text-sm text-default-500">Company notes and comments</p>
          </div>
          <button 
            onClick={handleCancel}
            className="text-default-400 hover:text-foreground"
          >
            <X className="w-5 h-5" />
          </button>
        </div>
        
        {/* Create Note */}
        <div className="mb-4">
          <label className="block text-sm font-medium text-foreground mb-1">
            Create a note
          </label>
          <NCTextarea
            value={noteContent}
            onChange={(e) => setNoteContent(e.target.value)}
            placeholder="Start typing..."
            minRows={4}
            className="w-full resize-none"
          />
        </div>
        
        {/* Footer Buttons */}
        <div className="flex justify-end gap-3 mt-6">
          <NCSecondaryButton onPress={handleCancel}>
            Cancel
          </NCSecondaryButton>
          <NCButton 
            color="success" 
            variant="flat"
            onPress={handleSave}
            isDisabled={!noteContent.trim()}
          >
            Save Note
          </NCButton>
        </div>
      </div>
    </div>
  );
};