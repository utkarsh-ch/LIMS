import { useState, useEffect, useMemo } from 'react';

interface UseSampleQrCodeModalProps {
  isOpen: boolean;
  value: string;
  initialSize?: number;
}

export const useSampleQrCodeModal = ({ 
  isOpen, 
  value, 
  initialSize = 128 
}: UseSampleQrCodeModalProps) => {
  const [size, setSize] = useState<number>(initialSize);
  const [tempSize, setTempSize] = useState<string>(String(initialSize));

  // Reset size when modal closes
  useEffect(() => {
    if (!isOpen) {
      setSize(initialSize);
      setTempSize(String(initialSize));
    }
  }, [isOpen, initialSize]);

  // Generate QR code URL using qr-server.com API
  const qrImageUrl = useMemo(() => {
    if (!value) return '';
    
    const encodedValue = encodeURIComponent(value);
    return `https://api.qrserver.com/v1/create-qr-code/?size=${size}x${size}&data=${encodedValue}`;
  }, [value, size]);

  // Handle size input change
  const handleSizeInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setTempSize(e.target.value);
  };

  // Handle size update when user presses Enter or loses focus
  const handleSizeUpdate = () => {
    const parsedSize = parseInt(tempSize, 10);
    if (!isNaN(parsedSize) && parsedSize > 0 && parsedSize <= 1000) {
      setSize(parsedSize);
    } else {
      // Reset to current size if invalid
      setTempSize(String(size));
    }
  };

  // Handle size input key press
  const handleSizeKeyPress = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') {
      handleSizeUpdate();
    }
  };

  // Download QR code as image
  const handleDownload = async () => {
    if (!qrImageUrl) return;

    try {
      // Fetch the image
      const response = await fetch(qrImageUrl);
      const blob = await response.blob();
      
      // Create download link
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `qr-code-${value}-${size}x${size}.png`;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);
    } catch (error) {
      console.error('Failed to download QR code:', error);
    }
  };

  // Preset size options
  const handlePresetSize = (presetSize: number) => {
    setSize(presetSize);
    setTempSize(String(presetSize));
  };

  return {
    // State
    size,
    tempSize,
    qrImageUrl,
    
    // Handlers
    handleSizeInputChange,
    handleSizeUpdate,
    handleSizeKeyPress,
    handleDownload,
    handlePresetSize,
  };
};