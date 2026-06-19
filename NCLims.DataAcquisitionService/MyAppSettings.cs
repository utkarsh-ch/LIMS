using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace NCLims.DataAcquisitionService;

public class MyAppSettings
{
    private readonly IConfiguration _configuration;
    public string NCLimsConnectionString { get; set; }
    public string InstrumentFileBaseFolder { get; set; }
    public string ReportFileBaseFolder { get; set; }
    public int LabId { get; set; }
    public Guid LabToken { get; set; }
    public string BaseUri { get; set; }
    public string ApiKey { get; set; }
    public List<string> RawDataFilesAllowedExt { get; set; }
    public List<string> SampleImagesAllowedExt { get; set; }

    public MyAppSettings(IConfiguration configuration)
    {
        _configuration = configuration;
        var connxSection = configuration.GetSection("ConnectionStrings");
        NCLimsConnectionString = connxSection["DefaultConnection"];

        var appSettingsSection = configuration.GetSection("AppSettings");
        InstrumentFileBaseFolder = appSettingsSection["InstrumentFileBaseFolder"];

        ReportFileBaseFolder = appSettingsSection["ReportFileBaseFolder"];
        int labId;
        int.TryParse(appSettingsSection[nameof(LabId)], out labId);
        LabId = labId;

        LabToken = Guid.Parse(appSettingsSection[nameof(LabToken)]) ;

        BaseUri = appSettingsSection[nameof(BaseUri)];
        ApiKey = appSettingsSection[nameof(ApiKey)];

        RawDataFilesAllowedExt = configuration.GetSection("AppSettings").GetSection("RawDataFilesAllowedExt").Get<List<string>>();
        SampleImagesAllowedExt = configuration.GetSection("AppSettings").GetSection("SampleImagesAllowedExt").Get<List<string>>();
    }
}