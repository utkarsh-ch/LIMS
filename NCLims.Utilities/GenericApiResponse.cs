using System;

namespace NCLims.Utilities;

public class GenericApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public int ResultCode { get; set; }
    public string Message { get; set; }
    public Exception Error { get; set; }
    public T Result { get; set; }
}

public class ErrorResponse
{
    public int ErrorCode { get; set; }
    public string Message { get; set; }
    public Exception Exception { get; set; }
}