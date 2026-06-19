import React, { useState, useEffect } from 'react';

interface EditPackageModalProps {
  isOpen: boolean;
  onClose: () => void;
  packageData: any;
  onSave: (data: any) => void;
}

export const EditPackageModal: React.FC<EditPackageModalProps> = ({
  isOpen,
  onClose,
  packageData,
  onSave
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
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    price: '',
    minSize: '',
    compliance: true,
    sampleCategories: {
      other: true,
      plant: true,
      concentrates: true,
      ingestible: true,
      topical: false
    },
    tests: {
      flavonoids: false,
      peptides: false,
      miscellaneous: false,
      alkaloids: false,
      cannabinoids: true,
      terpenes: false,
      requiredSolvents: true,
      requiredMicrobials: false,
      requiredPesticides: true,
      mycotoxins: false,
      heavyMetals: false,
      dna: false,
      homogeneity: false,
      moisture: true,
      waterActivity: false,
      additionalPesticides: false,
      additionalMicrobials: false,
      additionalSolvents: false,
      ratio: false,
      foreignMatter: true,
      other: false,
      ph: false,
      shelfLife: false,
      nutrients: false
    },
    status: 'published'
  });

  useEffect(() => {
    if (packageData) {
      setFormData(prev => ({
        ...prev,
        name: packageData.name || 'Processor Plant Material',
        description: packageData.description || 'Medical Marijuana Flower or Trim being sold to a Processor',
        price: packageData.price?.replace('$', '').replace('.00', '') || '365',
        minSize: packageData.minSize?.replace('g', '') || '6.9'
      }));
    }
  }, [packageData]);

  const handleSubmit = () => {
    onSave(formData);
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
        {/* Modal Content */}
        <div 
          className={`rounded-xl w-[420px] max-h-[800px] overflow-y-auto shadow-xl p-5 border ${
            isDarkMode 
              ? 'bg-[#111113] text-gray-200 border-gray-800' 
              : 'bg-white text-gray-900 border-gray-200'
          }`}
          onClick={(e) => e.stopPropagation()}
        >
          <div className="flex justify-between items-center mb-4">
            <h2 className="text-lg font-semibold">Testing Package</h2>
            <button 
              className={`text-xl transition-colors ${
                isDarkMode 
                  ? 'text-gray-400 hover:text-white' 
                  : 'text-gray-500 hover:text-gray-800'
              }`}
              onClick={onClose}
            >
              ×
            </button>
          </div>
          
          {/* Name */}
          <div className="mb-4">
            <label className="block text-sm mb-1">Name</label>
            <input 
              type="text" 
              value={formData.name}
              onChange={(e) => setFormData({...formData, name: e.target.value})}
              className={`w-full rounded-md p-2 text-sm focus:outline-none focus:border-indigo-500 ${
                isDarkMode
                  ? 'bg-[#1C1C1F] border-gray-700 text-gray-200'
                  : 'bg-gray-50 border-gray-300 text-gray-900'
              }`}
            />
          </div>
          
          {/* Description */}
          <div className="mb-4">
            <label className="block text-sm mb-1">Description</label>
            <textarea 
              rows={2} 
              value={formData.description}
              onChange={(e) => setFormData({...formData, description: e.target.value})}
              className={`w-full rounded-md p-2 text-sm focus:outline-none focus:border-indigo-500 ${
                isDarkMode
                  ? 'bg-[#1C1C1F] border-gray-700 text-gray-200'
                  : 'bg-gray-50 border-gray-300 text-gray-900'
              }`}
            />
          </div>
          
          {/* Price */}
          <div className="mb-4">
            <label className="block text-sm mb-1">Price</label>
            <div className="flex items-center gap-2">
              <input 
                type="number" 
                value={formData.price}
                onChange={(e) => setFormData({...formData, price: e.target.value})}
                className={`flex-1 rounded-md p-2 text-sm focus:outline-none focus:border-indigo-500 ${
                  isDarkMode
                    ? 'bg-[#1C1C1F] border-gray-700 text-gray-200'
                    : 'bg-gray-50 border-gray-300 text-gray-900'
                }`}
              />
              <span className={isDarkMode ? 'text-gray-400 text-sm' : 'text-gray-600 text-sm'}>$</span>
            </div>
            <p className={`text-xs mt-1 ${isDarkMode ? 'text-gray-500' : 'text-gray-600'}`}>
              The price of the test package. Entering a price of zero will appear as 'Submit Order for Quote'.
            </p>
          </div>
          
          {/* Sample Size */}
          <div className="mb-4">
            <label className="block text-sm mb-1">Sample size</label>
            <input 
              type="number" 
              value={formData.minSize}
              onChange={(e) => setFormData({...formData, minSize: e.target.value})}
              className={`w-full rounded-md p-2 text-sm focus:outline-none focus:border-indigo-500 ${
                isDarkMode
                  ? 'bg-[#1C1C1F] border-gray-700 text-gray-200'
                  : 'bg-gray-50 border-gray-300 text-gray-900'
              }`}
            />
            <p className={`text-xs mt-1 ${isDarkMode ? 'text-gray-500' : 'text-gray-600'}`}>
              The minimum sample size required to fulfil this Testing Package.
            </p>
          </div>
          
          {/* Compliance */}
          <div className="mb-4 flex items-start gap-2">
            <input 
              type="checkbox" 
              checked={formData.compliance}
              onChange={(e) => setFormData({...formData, compliance: e.target.checked})}
              className={`mt-1 accent-indigo-600 rounded-sm ${
                isDarkMode ? 'bg-[#1C1C1F] border-gray-700' : 'bg-gray-50 border-gray-300'
              }`}
            />
            <div>
              <label className="font-medium text-sm">Compliance</label>
              <p className={`text-xs ${isDarkMode ? 'text-gray-500' : 'text-gray-600'}`}>
                This Testing Package is intended to be used for regulatory and/or compliance purposes.
              </p>
            </div>
          </div>
          
          {/* Sample Category */}
          <div className="mb-4">
            <h3 className="text-sm font-medium mb-2">Sample category</h3>
            <div className="grid grid-cols-2 gap-2">
              <label className="flex items-center gap-2">
                <input 
                  type="checkbox" 
                  className="accent-indigo-600" 
                  checked={formData.sampleCategories.other}
                  onChange={(e) => setFormData({
                    ...formData, 
                    sampleCategories: {...formData.sampleCategories, other: e.target.checked}
                  })}
                /> 
                Other
              </label>
              <label className="flex items-center gap-2">
                <input 
                  type="checkbox" 
                  className="accent-indigo-600" 
                  checked={formData.sampleCategories.plant}
                  onChange={(e) => setFormData({
                    ...formData, 
                    sampleCategories: {...formData.sampleCategories, plant: e.target.checked}
                  })}
                /> 
                Plant
              </label>
              <label className="flex items-center gap-2">
                <input 
                  type="checkbox" 
                  className="accent-indigo-600" 
                  checked={formData.sampleCategories.concentrates}
                  onChange={(e) => setFormData({
                    ...formData, 
                    sampleCategories: {...formData.sampleCategories, concentrates: e.target.checked}
                  })}
                /> 
                Concentrates & Extracts
              </label>
              <label className="flex items-center gap-2">
                <input 
                  type="checkbox" 
                  className="accent-indigo-600" 
                  checked={formData.sampleCategories.ingestible}
                  onChange={(e) => setFormData({
                    ...formData, 
                    sampleCategories: {...formData.sampleCategories, ingestible: e.target.checked}
                  })}
                /> 
                Ingestible
              </label>
              <label className="flex items-center gap-2">
                <input 
                  type="checkbox" 
                  className="accent-indigo-600"
                  checked={formData.sampleCategories.topical}
                  onChange={(e) => setFormData({
                    ...formData, 
                    sampleCategories: {...formData.sampleCategories, topical: e.target.checked}
                  })}
                /> 
                Topical
              </label>
            </div>
          </div>
          
          {/* Tests */}
          <div className="mb-4">
            <h3 className="text-sm font-medium mb-2">Tests</h3>
            <div className="grid grid-cols-2 gap-2 text-sm">
              <label><input type="checkbox" className="accent-indigo-600"/> Flavonoids</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Peptides</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Miscellaneous</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Alkaloids</label>
              <label><input type="checkbox" className="accent-indigo-600" checked={formData.tests.cannabinoids}/> Cannabinoids</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Terpenes</label>
              <label><input type="checkbox" className="accent-indigo-600" checked={formData.tests.requiredSolvents}/> Required Solvents</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Required Microbials</label>
              <label><input type="checkbox" className="accent-indigo-600" checked={formData.tests.requiredPesticides}/> Required Pesticides</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Mycotoxins</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Heavy Metals</label>
              <label><input type="checkbox" className="accent-indigo-600"/> DNA</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Homogeneity</label>
              <label><input type="checkbox" className="accent-indigo-600" checked={formData.tests.moisture}/> Moisture</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Water Activity</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Additional Pesticides</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Additional Microbials</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Additional Solvents</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Ratio</label>
              <label><input type="checkbox" className="accent-indigo-600" checked={formData.tests.foreignMatter}/> Foreign Matter</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Other</label>
              <label><input type="checkbox" className="accent-indigo-600"/> pH</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Shelf Life</label>
              <label><input type="checkbox" className="accent-indigo-600"/> Nutrients</label>
            </div>
          </div>
          
          {/* Status */}
          <div className={`pt-4 mt-4 border-t ${isDarkMode ? 'border-gray-700' : 'border-gray-300'}`}>
            <h3 className="text-sm font-medium mb-2">Status</h3>
            <p className={`text-xs mb-2 ${isDarkMode ? 'text-gray-500' : 'text-gray-600'}`}>
              Determines who can see this Testing Package when placing an order.
            </p>
            <label className="flex items-center gap-2 mb-1">
              <input 
                type="radio" 
                name="status" 
                className="accent-indigo-600" 
                checked={formData.status === 'published'}
                onChange={() => setFormData({...formData, status: 'published'})}
              />
              Published <span className={`text-xs ${isDarkMode ? 'text-gray-500' : 'text-gray-600'}`}>(Visible to clients and internal users)</span>
            </label>
            <label className="flex items-center gap-2">
              <input 
                type="radio" 
                name="status" 
                className="accent-indigo-600"
                checked={formData.status === 'unpublished'}
                onChange={() => setFormData({...formData, status: 'unpublished'})}
              />
              Unpublished <span className={`text-xs ${isDarkMode ? 'text-gray-500' : 'text-gray-600'}`}>(Visible to internal users only)</span>
            </label>
          </div>
          
          {/* Footer */}
          <div className={`flex justify-end gap-2 pt-4 mt-4 border-t ${isDarkMode ? 'border-gray-700' : 'border-gray-300'}`}>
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
              className="px-4 py-2 bg-indigo-600 hover:bg-indigo-500 text-sm rounded-md text-white transition-colors"
              onClick={handleSubmit}
            >
              Save
            </button>
          </div>
        </div>
      </div>
    </>
  );
};