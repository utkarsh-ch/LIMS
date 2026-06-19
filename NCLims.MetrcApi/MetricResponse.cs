using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class MetricResponse<T>
    {
        public List<MetricErrorResponse>? Errors { get; set; }
        public bool Success { get; set; }
        public int RecordsCount { get; set; }
        public T? Content { get; set; }
    }
    public class MetricErrorResponse
    {
        public int Row { get; set; }
        public string Message { get; set; }
    }

    public class MetricResponseV2<T>
    {
        public List<MetricErrorResponse>? Errors { get; set; }
        public T? Data { get; set; }
        public int Total { get; set; }
        public int PageSize { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public bool Success { get; set; }
        public int RecordsCount { get; set; }
    }
}
