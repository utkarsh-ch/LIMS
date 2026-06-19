import React, { useState, useEffect } from 'react';

interface ArchiveConfirmationModalProps {
  isOpen: boolean;
  onClose: () => void;
  packageData: any;
  onArchive: (data: any) => void;
}

export const ArchiveConfirmationModal: React.FC<ArchiveConfirmationModalProps> = ({
  isOpen,
  onClose,
  packageData,
  onArchive
}) => {
  // Check if dark mode is active
  const [isDarkMode, setIsDarkMode] = useState(false);
  
  useEffect(() => {
    const checkDarkMode = () => {
      const isDark = 
        document.documentElement.classList.contains('dark') ||
        document.documentElement.getAttribute('data-theme') === 'dark' ||
        document.body.classList.contains('dark') ||
        localStorage.getItem('theme') === 'dark';
      setIsDarkMode(isDark);
    };
    
    checkDarkMode();
    
    // Watch for theme changes
    const observer = new MutationObserver(checkDarkMode);
    observer.observe(document.documentElement, { 
      attributes: true, 
      attributeFilter: ['class', 'data-theme'] 
    });
    
    return () => observer.disconnect();
  }, []);

  const handleArchive = () => {
    onArchive(packageData);
    onClose();
  };

  if (!isOpen) return null;

  return (
    <>
      {/* Overlay */}
      <div 
        className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center"
        onClick={onClose}
      >
        {/* Archive Confirmation Modal */}
        <div 
          className={`rounded-xl w-[400px] p-6 border shadow-xl text-center ${
            isDarkMode 
              ? 'bg-[#111113] text-gray-200 border-gray-800' 
              : 'bg-white text-gray-900 border-gray-200'
          }`}
          onClick={(e) => e.stopPropagation()}
        >
          {/* Warning Icon */}
          <div className="flex justify-center mb-4">
            <div className="w-16 h-16 rounded-full border-4 border-red-600 flex items-center justify-center">
              <svg 
                xmlns="http://www.w3.org/2000/svg" 
                fill="none" 
                viewBox="0 0 24 24"
                strokeWidth="2" 
                stroke="rgb(239 68 68)" 
                className="w-10 h-10"
              >
                <path 
                  strokeLinecap="round" 
                  strokeLinejoin="round"
                  d="M6 18L18 6M6 6l12 12" 
                />
              </svg>
            </div>
          </div>
          
          {/* Title */}
          <h2 className="text-lg font-semibold mb-2">Archive Test Package?</h2>
          
          {/* Description */}
          <p className={`text-sm mb-6 ${isDarkMode ? 'text-gray-400' : 'text-gray-600'}`}>
            This cannot be undone.
          </p>
          
          {/* Buttons */}
          <div className="flex justify-center gap-3">
            <button
              className={`px-4 py-2 text-sm rounded-md transition-colors ${
                isDarkMode
                  ? 'bg-gray-700 hover:bg-gray-600 text-white'
                  : 'bg-gray-200 hover:bg-gray-300 text-gray-800'
              }`}
              onClick={onClose}
            >
              Cancel
            </button>
            <button
              className="px-4 py-2 bg-red-600 hover:bg-red-500 text-sm rounded-md text-white transition-colors"
              onClick={handleArchive}
            >
              Archive
            </button>
          </div>
        </div>
      </div>
    </>
  );
};