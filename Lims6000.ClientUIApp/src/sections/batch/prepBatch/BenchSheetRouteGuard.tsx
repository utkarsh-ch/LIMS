import React, { useEffect, useState } from 'react';
import { useParams, useNavigate, useLocation } from 'react-router-dom';
import { message, Result, Button } from 'antd';
import { ExclamationCircleOutlined, ArrowLeftOutlined } from '@ant-design/icons';
import { prepBatchService } from './prepBatchService';
import { PrepBatchState } from './types';

interface BenchSheetRouteGuardProps {
  children: React.ReactNode;
}

/**
 * Route guard component that enforces the two-phase process for bench sheet access:
 * Phase 1: PrepBatch must exist and be in valid state
 * Phase 2: Access must come from proper navigation workflow
 */
export const BenchSheetRouteGuard: React.FC<BenchSheetRouteGuardProps> = ({ children }) => {
  const { batchId } = useParams<{ batchId: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const [isValidating, setIsValidating] = useState(true);
  const [accessGranted, setAccessGranted] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string>('');

  useEffect(() => {
    validateAccess();
  }, [batchId]);

  const validateAccess = async () => {
    if (!batchId) {
      setErrorMessage('Invalid batch ID');
      setIsValidating(false);
      return;
    }

    try {
      // PHASE 1: Validate PrepBatch exists and is in proper state
      const prepBatchId = parseInt(batchId);
      const existingBatch = await prepBatchService.fetchPrepBatchById(prepBatchId);

      if (!existingBatch) {
        setErrorMessage('PrepBatch not found. The batch may have been deleted or you may not have access to it.');
        setIsValidating(false);
        return;
      }

      // Validate state allows bench sheet access (handle both numeric and string values)
      const isValidState = existingBatch.prepBatchState === PrepBatchState.InProcess || 
                           existingBatch.prepBatchState === PrepBatchState.ReadyForAnalysis ||
                           existingBatch.prepBatchState === 10 || // InProcess numeric value
                           existingBatch.prepBatchState === 20 || // ReadyForAnalysis numeric value
                           existingBatch.prepBatchState === 'InProcess' || // String value
                           existingBatch.prepBatchState === 'ReadyForAnalysis'; // String value

      if (!isValidState) {
        setErrorMessage(`This batch is in '${existingBatch.prepBatchState}' state and cannot be modified. Valid states: InProcess(10), ReadyForAnalysis(20)`);
        setIsValidating(false);
        return;
      }

      // PHASE 2: Validate proper navigation workflow
      const navigationState = location.state as any;
      const hasValidSource = navigationState?.source === 'batch-management';
      const hasRecentAccess = navigationState?.accessTime && 
        (Date.now() - new Date(navigationState.accessTime).getTime()) < 5 * 60 * 1000; // 5 minutes

      if (!hasValidSource || !hasRecentAccess) {
        // Allow access but warn about direct URL usage
        message.warning('Direct URL access detected. Please use the batch management interface for best results.');
      }

      setAccessGranted(true);
    } catch (error) {
      console.error('Error validating bench sheet access:', error);
      setErrorMessage('Unable to validate bench sheet access. Please try again.');
    } finally {
      setIsValidating(false);
    }
  };

  const handleGoBack = async () => {
    // Try to determine the assay type from navigation state first
    const navigationState = location.state as any;
    
    if (navigationState?.assayType) {
      // Navigate back to the specific assay type that was passed in navigation state
      navigate(`/client/prep-batch/${navigationState.assayType}`);
      return;
    }

    // Fallback: Try to infer from batch data if we have batchId
    if (batchId) {
      try {
        const prepBatchId = parseInt(batchId);
        const existingBatch = await prepBatchService.fetchPrepBatchById(prepBatchId);
        
        if (existingBatch?.panelGroupName) {
          // Create reverse mapping from display names to assay types
          const assayTypeMapping: Record<string, string> = {
            'Cannabinoids': 'cannabinoids',
            'Terpenes': 'terpenes',
            'Pesticides': 'pesticides',
            'Mycotoxins': 'mycotoxins',
            'Microbials': 'microbials',
            'Heavy Metals': 'heavy-metals',
            'Residual Solvents': 'residual-solvents'
          };
          
          const inferredAssayType = assayTypeMapping[existingBatch.panelGroupName];
          if (inferredAssayType) {
            navigate(`/client/prep-batch/${inferredAssayType}`);
            return;
          }
        }
      } catch (error) {
        console.warn('Could not infer assay type from batch data:', error);
      }
    }

    // Last resort fallback
    navigate('/client/prep-batch/terpenes');
  };

  const handleRetry = () => {
    setIsValidating(true);
    setErrorMessage('');
    validateAccess();
  };

  if (isValidating) {
    return (
      <div style={{ padding: '48px', textAlign: 'center' }}>
        <ExclamationCircleOutlined style={{ fontSize: '48px', color: '#1890ff', marginBottom: '16px' }} />
        <div style={{ fontSize: '18px', fontWeight: 500, marginBottom: '8px' }}>
          Validating Bench Sheet Access
        </div>
        <div style={{ color: '#666', fontSize: '14px' }}>
          Checking PrepBatch state and access permissions...
        </div>
      </div>
    );
  }

  if (!accessGranted) {
    return (
      <div style={{ padding: '48px' }}>
        <Result
          status="error"
          title="Bench Sheet Access Denied"
          subTitle={errorMessage}
          extra={[
            <Button key="back" icon={<ArrowLeftOutlined />} onClick={handleGoBack}>
              Back to Batch Management
            </Button>,
            <Button key="retry" type="primary" onClick={handleRetry}>
              Retry
            </Button>
          ]}
        >
          <div style={{ color: '#666', fontSize: '14px', marginTop: '16px' }}>
            <strong>Two-Phase Process Requirements:</strong>
            <br />
            1. PrepBatch must exist and be in 'In Process' or 'Ready for Analysis' state
            <br />
            2. Access should come from the proper batch management workflow
          </div>
        </Result>
      </div>
    );
  }

  // Access granted - render the protected component
  return <>{children}</>;
};