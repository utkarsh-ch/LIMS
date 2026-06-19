using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests;

public class SendToCcRequest
{
    public List<int> SampleIds { get; set; } = new();
}