using System;
using System.Collections.Generic;

namespace NCLims.Business;

public class UserBrief
{
    public int Id { get; set;  }
    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MetrcUserKey { get; set; }
    public string Initials { get; set; }
    public LabBrief Lab { get; set; }
}

public class LabBrief
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Guid LabToken { get; set; }
    public Guid? CcApiKey { get; set; }
    public string CcSecretKey { get; set; }
    public StateBrief USState { get; set; }
    public string MetrcVendorKey { get; set; }
    public string Slug { get; set; }
    public List<LabLicenseBrief> LabLicenses { get; set; } = new List<LabLicenseBrief>();
}

public class StateBrief
{
    public int Id { get; set; }
    public string Abbreviation { get; set; }
    public bool IncludeCoaFile { get; set; }
}

public class LabLicenseBrief
{
    public int Id { get; set; }
    public string License { get; set; }
    public string SandboxLicense { get; set; }
    public int StateId { get; set; }
    public int ClientLicenseCategoryId { get; set; }
}