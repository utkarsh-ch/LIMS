using System.Collections.Generic;

namespace NCLims.ConfidentCannabisApi;

public class CcLab
{
    public int Id { get; set; }
    public ICollection<CcLicense> Licenses { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public CcAddress Primary_Address { get; set; }
    public string Url { get; set; }
}