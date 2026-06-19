import { NCCard, NCCardHeader, NCCardBody, NCButton, NCTimeline, NCTimelineItem } from '../../../components/base';
import { FlaskConical, Download, RotateCcw } from 'lucide-react';
import type { SampleData } from '../hooks/useSampleDetail';

interface Props {
  sampleData: SampleData;
  onRefresh?: () => void;
  onExport?: () => void;
  timelineStatus?: {
    reported: 'completed' | 'current' | 'pending';
    testing: 'completed' | 'current' | 'pending';
    placed: 'completed' | 'current' | 'pending';
  };
}

const TestInformationCard = ({ sampleData, onRefresh, onExport, timelineStatus }: Props) => {
  const defaultTimelineStatus = {
    reported: 'completed' as const,
    testing: 'completed' as const,
    placed: 'completed' as const,
  };

  const displayTimelineStatus = timelineStatus || defaultTimelineStatus;

  const getStatusColor = (status?: string) => {
    if (!status) return 'default';
    
    switch (status.toLowerCase()) {
      case 'completed':
      case 'complete':
        return 'success';
      case 'in progress':
      case 'testing':
      case 'processing':
        return 'warning';
      case 'pending':
        return 'primary';
      case 'failed':
      case 'error':
        return 'danger';
      default:
        return 'default';
    }
  };

  return (
    <NCCard>
      <NCCardHeader className="pb-3">
        <div className="flex items-center justify-between w-full">
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-orange-50 dark:bg-orange-900/20 flex items-center justify-center">
              <FlaskConical className="w-4 h-4 text-orange-600 dark:text-orange-400" />
            </div>
            <h3 className="font-semibold text-sm text-foreground">Test Information</h3>
          </div>
          <div className="flex items-center gap-2">
            {onRefresh && (
              <NCButton
                size="sm"
                variant="bordered"
                isIconOnly
                onPress={onRefresh}
                aria-label="Refresh data"
              >
                <RotateCcw className="w-3 h-3" />
              </NCButton>
            )}
            {onExport && (
              <NCButton
                size="sm"
                variant="bordered"
                isIconOnly
                onPress={onExport}
                aria-label="Export results"
              >
                <Download className="w-3 h-3" />
              </NCButton>
            )}
          </div>
        </div>
      </NCCardHeader>
      
      <NCCardBody className="pt-0">
        <div className="space-y-4">
          {/* Current Status */}
          <div className="text-center p-4 rounded-lg bg-gradient-to-r from-success-50 to-emerald-50 dark:from-success-900/20 dark:to-emerald-900/20">
            <div className={`text-2xl font-bold text-${getStatusColor(sampleData.status)} mb-1`}>
              {sampleData.status || 'Completed'}
            </div>
            <div className="text-xs text-default-500">Current Status</div>
          </div>

          {/* Test Methods */}
          {sampleData.tests && sampleData.tests.length > 0 && (
            <div>
              <div className="text-xs text-default-500 mb-2 font-medium">Test Methods</div>
              <div className="flex flex-wrap gap-2">
                {sampleData.tests.map((test, index) => (
                  <span
                    key={index}
                    className="inline-flex items-center px-2 py-1 rounded-md text-xs font-medium bg-primary-50 text-primary-700 dark:bg-primary-900/20 dark:text-primary"
                  >
                    {test}
                  </span>
                ))}
              </div>
            </div>
          )}

          {/* Activity Timeline */}
          <div>
            <div className="text-xs text-default-500 mb-3 font-medium">Activity Timeline</div>
            <NCTimeline>
              <NCTimelineItem 
                title="Reported" 
                time="7:02 PM" 
                status={displayTimelineStatus.reported}
                description="Results published and reported to client"
              />
              <NCTimelineItem 
                title="Testing in Progress" 
                time="5:49 PM" 
                status={displayTimelineStatus.testing}
                description="Laboratory analysis in progress"
              />
              <NCTimelineItem 
                title="Sample Received" 
                time="4:07 PM" 
                status={displayTimelineStatus.placed}
                description="Sample logged and queued for testing"
              />
            </NCTimeline>
          </div>

          {/* Test Details */}
          <div className="pt-3 border-t border-divider">
            <div className="grid grid-cols-2 gap-4 text-sm">
              <div>
                <div className="text-xs text-default-500 mb-1">Lab ID</div>
                <div className="font-medium text-foreground">{sampleData.labId || sampleData.sampleNumber}</div>
              </div>
              <div>
                <div className="text-xs text-default-500 mb-1">COA Number</div>
                <div className="font-medium text-foreground">{sampleData.coaNumber || 'Pending'}</div>
              </div>
              <div>
                <div className="text-xs text-default-500 mb-1">Analyst</div>
                <div className="font-medium text-foreground">{sampleData.analyst || 'Lab Team'}</div>
              </div>
              <div>
                <div className="text-xs text-default-500 mb-1">QC Review</div>
                <div className="font-medium text-foreground">{sampleData.qcReview || 'Complete'}</div>
              </div>
            </div>
          </div>

          {/* Dates */}
          <div className="pt-3 border-t border-divider">
            <div className="grid grid-cols-1 gap-2 text-sm">
              {sampleData.dateReceived && (
                <div className="flex justify-between">
                  <span className="text-default-500">Received:</span>
                  <span className="font-medium text-foreground">
                    {formatDate(sampleData.dateReceived)}
                  </span>
                </div>
              )}
              {sampleData.dateCompleted && (
                <div className="flex justify-between">
                  <span className="text-default-500">Completed:</span>
                  <span className="font-medium text-foreground">
                    {formatDate(sampleData.dateCompleted)}
                  </span>
                </div>
              )}
              {sampleData.dateReported && (
                <div className="flex justify-between">
                  <span className="text-default-500">Reported:</span>
                  <span className="font-medium text-foreground">
                    {formatDate(sampleData.dateReported)}
                  </span>
                </div>
              )}
            </div>
          </div>
        </div>
      </NCCardBody>
    </NCCard>
  );
};

const formatDate = (dateString: string) => {
  try {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric'
    });
  } catch {
    return dateString;
  }
};

export default TestInformationCard;