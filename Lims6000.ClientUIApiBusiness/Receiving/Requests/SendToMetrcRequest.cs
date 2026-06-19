using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests;

public class SendToMetrcRequest
{
    public List<int> SampleIds { get; set; } = new();
}