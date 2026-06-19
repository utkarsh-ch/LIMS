using System;

namespace NCLims.ConfidentCannabisApi;

public class CcException : SystemException
{
    public decimal Current_Server_Time { get; set; }
    public string Error_Code { get; set; }
    public string Error_Message { get; set; }
    public decimal Request_Timestamp { get; set; }
}