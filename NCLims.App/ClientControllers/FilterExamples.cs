using NCLims.ClientApiBusiness.RequestModels;
using NCLims.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Collections.Generic;

namespace NCLims.App.ClientControllers
{
    public class FilterExamples
    {
        public class AnalytesBulkExportRequestExample : IExamplesProvider<AnalytesBulkExportRequest>
        {
            public AnalytesBulkExportRequest GetExamples()
            {
                return new AnalytesBulkExportRequest
                {
                    ReceivedStartDate = "10-01-2024",
                    ReceivedEndDate = "10-31-2024",
                    Analytes = new List<string> { "total_aflatoxins" },
                    Tests = new List<string> { "MICRO" },
                    TestCategories = new List<string> { "Raw Plant Material" }
                };
            }
        }

        public class PotencyTargetReviewQueueRequestExample : IExamplesProvider<PotencyTargetReviewQueueRequest>
        {
            public PotencyTargetReviewQueueRequest GetExamples()
            {
                return new PotencyTargetReviewQueueRequest
                {
                    ReceivedStartDate = "10-01-2024",
                    ReceivedEndDate = "10-31-2024",
                    HistoricalDays = 548,
                    Clients = new List<string>()
                };
            }
        }

        public class HistoricalSamplesRequestExample : IExamplesProvider<HistoricalSampleRequest>
        {
            public HistoricalSampleRequest GetExamples()
            {
                return new HistoricalSampleRequest
                {
                    SampleAssayId = 1,
                    HistoricalDays = 548
                };
            }
        }

        public class CreateReplicateRequestExample : IExamplesProvider<CreateReplicateRequest>
        {
            public CreateReplicateRequest GetExamples()
            {
                return new CreateReplicateRequest
                {
                    SampleAssayId = 1,
                    Replicates = 1,
                    Notes = "Test"
                };
            }
        }

        public class AliquotRequestExample : IExamplesProvider<AliquotRequest>
        {
            public AliquotRequest GetExamples()
            {
                return new AliquotRequest
                {
                    ReceivedStartDate = "10-01-2024",
                    ReceivedEndDate = "10-31-2024"
                };
            }
        }
    }
}
