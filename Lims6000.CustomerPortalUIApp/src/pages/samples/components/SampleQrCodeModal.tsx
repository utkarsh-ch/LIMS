import { NCModal, NCButton, NCInput, ModalHeader, ModalBody, ModalContent, ModalFooter } from '../../../components/base';
import { useSampleQrCodeModal } from '../hooks/useSampleQrCodeModal';

interface SampleQrCodeModalProps {
    isOpen: boolean;
    onOpenChange: (open: boolean) => void;
    value: string; // data to encode in QR
    initialSize?: number; // px
}

const SampleQrCodeModal = ({ isOpen, onOpenChange, value, initialSize = 128 }: SampleQrCodeModalProps) => {
    const {
        size,
        tempSize,
        qrImageUrl,
        handleSizeInputChange,
        handleSizeKeyPress,
    } = useSampleQrCodeModal({ isOpen, value, initialSize });

    const displaySize = Math.min(size, 480);

    return (
        <NCModal
            isOpen={isOpen}
            onOpenChange={onOpenChange}
            size="sm"
            className="modal"
            placement="center"
            scrollBehavior="inside"
            classNames={{
                wrapper: 'items-center justify-center',
                base: 'w-[30vw] max-w-[92vw] h-[85vh]'
            }}
        >
            <ModalContent>
                {() => (
                    <>
                        <ModalHeader className="justify-center text-center text-[1.375rem] font-semibold text-[#333333]">Download QR Code</ModalHeader>
                        <ModalBody>
                            <div className="flex flex-col gap-3 mx-auto h-full">
                                <hr className="border-divider" />
                                <div className="text-[0.9375rem] font-normal text-[#555555] text-center mt-2">To download this sample's QR code:</div>
                                <div className="text-[0.9375rem] font-normal text-[#555555] text-center">Right click on the image &gt; Choose: Save image as</div>
                                <hr className="border-divider" />
                                <div className="text-sm text-default-500">If you would like to change the size of the image, input your desired image size and press generate. QR codes are square images so the width and height will be the same.</div>
                                <div className="flex items-center justify-center">
                                    <div className="w-[240px] mx-auto">
                                        <NCInput
                                            type="text"
                                            inputMode="numeric"
                                            pattern="[0-9]*"
                                            value={tempSize}
                                            onChange={handleSizeInputChange}
                                            onKeyPress={handleSizeKeyPress}
                                            placeholder="e.g., 256"
                                        />
                                    </div>
                                </div>
                                <div className="flex items-center justify-center py-4 mt-[15%]">
                                    <img src={qrImageUrl} alt="QR preview" style={{ width: displaySize, height: displaySize }} className="mt-3 border border-divider rounded bg-content1" />
                                </div>
                            </div>
                        </ModalBody>
                        <ModalFooter>
                            <div className="w-full">
                                <hr className="border-divider mb-2" />
                                <div className="flex justify-end gap-2 w-full">
                                    <NCButton variant="flat" color="default" onClick={() => onOpenChange(false)}>Close</NCButton>
                                    <NCButton color="primary" onClick={() => window.print?.()}>Print</NCButton>
                                </div>
                            </div>
                        </ModalFooter>
                    </>
                )}
            </ModalContent>
        </NCModal>
    );
};

export default SampleQrCodeModal;
