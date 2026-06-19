namespace Lims6000.ClientUIApiBusiness.Admin;

public class ServiceResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public List<ValidationError> ValidationErrors { get; set; } = [];
}
