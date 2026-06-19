using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class MetricException : SystemException
    {
        public decimal Current_Server_Time { get; set; }
        public string Error_Code { get; set; }
        public string Error_Message { get; set; }
        public decimal Request_Timestamp { get; set; }
    }
}
