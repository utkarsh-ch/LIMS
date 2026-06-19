using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests;

public class GenerateReportsRequest
{
    public List<int> SampleIds { get; set; } = new();
}