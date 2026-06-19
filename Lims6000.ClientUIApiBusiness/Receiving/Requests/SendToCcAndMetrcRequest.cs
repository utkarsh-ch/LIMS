using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests;

public class SendToCcAndMetrcRequest
{
    public List<int> SampleIds { get; set; } = new();
    public bool IncludeCoaFile { get; set; } = false;
}