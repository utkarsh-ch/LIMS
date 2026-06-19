import { useState } from 'react';
import { NCDrawer, NCDrawerContent, NCDrawerHeader, NCDrawerBody, NCDrawerFooter, NCButton, NCInput, NCTextarea, NCCheckbox, NCDatePicker, type DateValue } from '../../../components/base';

interface RecordPaymentDrawerProps {
  isOpen: boolean;
  onOpenChange: (open: boolean) => void;
}

const RecordPaymentDrawer = ({ isOpen, onOpenChange }: RecordPaymentDrawerProps) => {
  const [amount, setAmount] = useState<string>('');
  const [paymentDate, setPaymentDate] = useState<DateValue | null>(null);
  const [paidInFull, setPaidInFull] = useState<boolean>(false);
  const [memo, setMemo] = useState<string>('');

  const handleClose = () => onOpenChange(false);
  const handleSave = () => {
    // TODO: integrate API call
    onOpenChange(false);
  };

  return (
    <NCDrawer isOpen={isOpen} onClose={handleClose} size="md">
      <NCDrawerContent>
        {() => (
          <>
            <NCDrawerHeader className="flex flex-col gap-1">Record a Payment</NCDrawerHeader>
            <NCDrawerBody>
              <div className="grid grid-cols-1 gap-4">
                <div>
                  <div className="text-sm text-default-600 mb-1">Amount</div>
                  <NCInput placeholder="Enter amount" value={amount} onChange={(e) => setAmount(e.target.value)} />
                </div>
                <div>
                  <div className="text-sm text-default-600 mb-1">Payment Date</div>
                  <NCDatePicker value={paymentDate as any} onChange={setPaymentDate as any} />
                </div>
                <div>
                  <NCCheckbox isSelected={paidInFull} onValueChange={setPaidInFull}>Paid In Full</NCCheckbox>
                </div>
                <div>
                  <div className="text-sm text-default-600 mb-1">Memo</div>
                  <NCTextarea minRows={4} value={memo} onChange={(e) => setMemo(e.target.value)} />
                </div>
              </div>
            </NCDrawerBody>
            <NCDrawerFooter>
              <div className="flex justify-end gap-2 w-full">
                <NCButton variant="flat" onClick={handleClose}>Cancel</NCButton>
                <NCButton color="primary" onClick={handleSave}>Save</NCButton>
              </div>
            </NCDrawerFooter>
          </>
        )}
      </NCDrawerContent>
    </NCDrawer>
  );
};

export default RecordPaymentDrawer;

