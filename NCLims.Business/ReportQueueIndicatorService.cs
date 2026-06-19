using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NCLims.Business
{
    public interface IReportQueueIndicatorService
    {
        bool AreReportsInQueue(int labId);
        void SetReportInQueue(int labId);
    }
    public class ReportQueueIndicatorService : IReportQueueIndicatorService
    {
        private readonly ReaderWriterLockSlim lockObj;
        private List<ReportQueue> reportQueues;
        private bool isUnitTesting = false;
        private int threadSleepTimeInMS = 0;
        public ReportQueueIndicatorService(bool isUnitTesting = false, int threadSleepTimeInMS = 0)
        {
            lockObj = new ReaderWriterLockSlim();
            reportQueues = new List<ReportQueue>();
            this.isUnitTesting = isUnitTesting;
            this.threadSleepTimeInMS = threadSleepTimeInMS;
        }
        public bool AreReportsInQueue(int labId)
        {
            var report = GetReportQueue(labId);

            if (report == null)
            {
                AddReportQueue(labId, false);
                return true;
            }
            else if (report.IsQueued)
            {
                lockObj.EnterWriteLock();
                try
                {
                    report.IsQueued = false;
                }
                finally
                {
                    lockObj.ExitWriteLock();
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        public void SetReportInQueue(int labId)
        {
            var report = GetReportQueue(labId);
            if (report == null)
            {
                AddReportQueue(labId, true);
            }
            else
            {
                lockObj.EnterWriteLock();
                try
                {
                    report.IsQueued = true;
                }
                finally
                {
                    lockObj.ExitWriteLock();
                }
            }
        }
        private ReportQueue GetReportQueue(int labId)
        {
            ReportQueue report;
            lockObj.EnterReadLock();
            try
            {
                report = reportQueues.Where(l => l.LabId == labId).SingleOrDefault();
            }
            finally
            {
                lockObj.ExitReadLock();
            }
            return report;
        }

        private void AddReportQueue(int labId, bool isQueue)
        {
            lockObj.EnterWriteLock();
            try
            {
                if (isUnitTesting) Thread.Sleep(threadSleepTimeInMS);
                reportQueues.Add(new ReportQueue() { LabId = labId, IsQueued = isQueue });
            }
            finally
            {
                lockObj.ExitWriteLock();
            }
        }
    }

    public class ReportQueue
    {
        public int LabId { get; set; }
        public bool IsQueued { get; set; }
    }
}
