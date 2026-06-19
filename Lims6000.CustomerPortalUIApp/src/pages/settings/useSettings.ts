import { useState } from 'react';

interface SampleStatus {
  id: string;
  label: string;
}

interface COASettings {
  hideClientInfo: boolean;
  attachLabNotes: boolean;
}

export const useSettings = () => {
  const [activeTab, setActiveTab] = useState('general');
  
  // Organization settings
  const [organizationName, setOrganizationName] = useState('North Coast Testing Laboratories, LLC');
  const [website, setWebsite] = useState('http://www.nctl.com');
  const [salesTax, setSalesTax] = useState(7.5);
  const [email, setEmail] = useState('morrison@nctl.com');
  const [phone, setPhone] = useState('+1 (123) 478-1860');
  
  // Messages
  const [welcomeMessage, setWelcomeMessage] = useState('@Welcome to North Coast Testing Laboratories, LLC');
  const [paymentMethods, setPaymentMethods] = useState('');
  const [newOrderMessage, setNewOrderMessage] = useState('');
  
  // Sample statuses
  const [sampleStatuses] = useState<SampleStatus[]>([
    { id: '1', label: 'Not Started' },
    { id: '2', label: 'Prepped' },
    { id: '3', label: 'In Progress' },
    { id: '4', label: 'Reach Review' },
    { id: '5', label: 'QA Review' },
    { id: '6', label: 'QC Review' },
    { id: '7', label: 'Received' }
  ]);
  
  // COA Settings
  const [coaSettings, setCoaSettings] = useState<COASettings>({
    hideClientInfo: false,
    attachLabNotes: false
  });
  
  // Options
  const [submitToRegulatorByDefault, setSubmitToRegulatorByDefault] = useState(false);
  const [showInvoices, setShowInvoices] = useState(false);

  // Update handlers
  const handleUpdateOrganizationName = () => {
    console.log('Updating organization name:', organizationName);
    // TODO: Implement API call
  };

  const handleUpdateWebsite = () => {
    console.log('Updating website:', website);
    // TODO: Implement API call
  };

  const handleUpdateSalesTax = () => {
    console.log('Updating sales tax:', salesTax);
    // TODO: Implement API call
  };

  const handleUpdateEmail = () => {
    console.log('Updating email:', email);
    // TODO: Implement API call
  };

  const handleUpdatePhone = () => {
    console.log('Updating phone:', phone);
    // TODO: Implement API call
  };

  const handleUpdateWelcomeMessage = () => {
    console.log('Updating welcome message:', welcomeMessage);
    // TODO: Implement API call
  };

  const handleUpdatePaymentMethods = () => {
    console.log('Updating payment methods:', paymentMethods);
    // TODO: Implement API call
  };

  const handleUpdateNewOrderMessage = () => {
    console.log('Updating new order message:', newOrderMessage);
    // TODO: Implement API call
  };

  const handleUpdateCOASettings = () => {
    console.log('Updating COA settings:', coaSettings);
    // TODO: Implement API call
  };

  const handleUpdateRegulatorOptions = () => {
    console.log('Updating regulator options:', submitToRegulatorByDefault);
    // TODO: Implement API call
  };

  const handleUpdateInvoiceOptions = () => {
    console.log('Updating invoice options:', showInvoices);
    // TODO: Implement API call
  };

  const handleConnectQuickBooks = () => {
    console.log('Connecting to QuickBooks');
    // TODO: Implement QuickBooks OAuth flow
  };

  return {
    activeTab,
    setActiveTab,
    
    // Organization data
    organizationName,
    setOrganizationName,
    website,
    setWebsite,
    salesTax,
    setSalesTax,
    email,
    setEmail,
    phone,
    setPhone,
    
    // Messages
    welcomeMessage,
    setWelcomeMessage,
    paymentMethods,
    setPaymentMethods,
    newOrderMessage,
    setNewOrderMessage,
    
    // Sample statuses
    sampleStatuses,
    
    // Settings
    coaSettings,
    setCoaSettings,
    submitToRegulatorByDefault,
    setSubmitToRegulatorByDefault,
    showInvoices,
    setShowInvoices,
    
    // Update handlers
    handleUpdateOrganizationName,
    handleUpdateWebsite,
    handleUpdateSalesTax,
    handleUpdateEmail,
    handleUpdatePhone,
    handleUpdateWelcomeMessage,
    handleUpdatePaymentMethods,
    handleUpdateNewOrderMessage,
    handleUpdateCOASettings,
    handleUpdateRegulatorOptions,
    handleUpdateInvoiceOptions,
    handleConnectQuickBooks
  };
};