//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.IO;
//using System.Linq;
//using System.Net.Http;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;
//using Microsoft.Extensions.Configuration;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using NCLims.Business;
//using NCLims.Business.FileStorage;
//using NCLims.Data;
//using NCLims.MetrcApi;
//using NCLims.Models;
//using Microsoft.AspNetCore.Hosting;
//using NCLims.ConfidentCannabisApi;
//using NCLims.Utilities;
//using CcSampleCategory = NCLims.Models.CcSampleCategory;

//namespace SmokeTests;

//[TestClass]
//public class CCApiTest
//{
//    private NCLimsContextFactory _ctxFactory;
//    private HttpClient _httpClient;
//    private JsonSerializerOptions _jsonSerializerOptions;
//    private IFileStorageService _fileStorageService;
//    private string _cnxString = "Server=.;Database=NCLimsQA;Trusted_Connection=True;MultipleActiveResultSets=true;";
//    public CCApiTest()
//    {
//        _httpClient = new HttpClient();

//        var configMoq = new Mock<IConfiguration>();

//        configMoq.SetupGet(x =>
//                x[It.Is<string>(s => s == "ConnectionStrings:NCLimsConnection")])
//            .Returns(_cnxString);

//        var labId = 0;
//        var state = "OH";
//        if (state == "OH")
//        {
//            labId = 1001; // OH
//        }
//        else
//        {
//            labId = 1003; // MI
//        }

//        _ctxFactory = new NCLimsContextFactory(null, configMoq.Object);

//        var fileStorageConfiguration = new FileStorageConfiguration
//        {
//            LocalFolderPath = @"C:\NCLimsFileStorage"
//        };
//        _fileStorageService = new LocalFileStorageService(fileStorageConfiguration);
//        _jsonSerializerOptions = new JsonSerializerOptions() { AllowTrailingCommas = true };
//    }

//    [TestMethod]
//    public async Task CC_Mich_FetchClientsAndUpdateInDb()
//    {
//        var state = "MI";
//        var azureFileStorageFolder = new AzureFileStorageFolder()
//        {
//            ClientLogoFolder = "Client Logos",
//            SampleFolder = "Sample Images",
//            SampleReportFolder = "Sample Reports",
//            RawDataFileFolder = "Raw Data Files",
//            ManifestReportFolder = "Manifest Reports"
//        };

//        var userDetailServiceMock = CreateUDInstance(state);

//        ICcApiService ccApi = new CcApiService(_httpClient, _ctxFactory, userDetailServiceMock, _fileStorageService, azureFileStorageFolder);

//        int limit = 100;
//        var ccClients = new List<CcClient>();

//        try
//        {
//            for (var i = 0; i < 100; i++)
//            {
//                var start = i * 100;

//                var clients = await ccApi.Clients(start, limit);

//                if (clients.Count() == 0) break;

//                ccClients.AddRange(clients);
//            }
//        }
//        catch (Exception ex)
//        {

//        }

//        foreach (var client in ccClients)
//        {
//            var cl = await ccApi.Client(client.Id.ToString());
//            client.PrimaryAddress = cl.PrimaryAddress;
//            client.Licenses = cl.Licenses;
//        }

//        var ctx = _ctxFactory.Create;

//        var licenseTypes = ctx.ClientLicenseTypes.Where(c => c.StateId == 3).ToList();

//        var clientLicenseTypes = ccClients.SelectMany(x => x.Licenses).ToList().Select(x => new { x.LicenseDesignationName, x.LicenseTypeName }).Distinct();

//        foreach (var licT in clientLicenseTypes)
//        {
//            var existingLicenseType = licenseTypes.Where(lt => (lt.Name == licT.LicenseDesignationName + " " + licT.LicenseTypeName) || (lt.Name == licT.LicenseTypeName)).SingleOrDefault();

//            if (existingLicenseType != null || licT.LicenseDesignationName == "Other") continue;

//            var licenseType = new ClientLicenseType();
//            licenseType.Active = true;
//            licenseType.Name = licT.LicenseDesignationName + " " + licT.LicenseTypeName;
//            licenseType.Description = licT.LicenseDesignationName + " " + licT.LicenseTypeName;
//            licenseType.StateId = 3;
//            licenseType.ClientLicenseCategoryId = licT.LicenseDesignationName == "Adult Use" ? 2 : 1;

//            ctx.ClientLicenseTypes.Add(licenseType);
//        }

//        licenseTypes = ctx.ClientLicenseTypes.Where(c => c.StateId == 3).ToList();

//        var count = 0;
//        try
//        {
//            ctx.SaveChanges();

//            var lt = new List<string>();
//            foreach (var client in ccClients)
//            {
//                count++;

//                try
//                {
//                    var licenses = client.Licenses.Select(x => x.LicenseNumber).ToList();

//                    if (licenses.Count() == 0)
//                        continue;

//                    var existingClient = ctx.Clients.Where(x => x.ClientLicenses.Any(c => licenses.Contains(c.LicenseNumber))).FirstOrDefault();

//                    if (existingClient != null)
//                    {
//                        existingClient.CcClientId = client.Id;
//                        existingClient.CcPrimaryAddressId = client.PrimaryAddress.Id;
//                        foreach (var license in client.Licenses.Where(x => x.LicenseNumber != "MONEYLINE"))
//                        {
//                            var existingLicense = ctx.ClientStateLicenses.Where(x => x.LicenseNumber == license.LicenseNumber).SingleOrDefault();

//                            if (existingLicense != null)
//                            {
//                                existingLicense.CCLicenseId = license.Id;
//                            }
//                            else
//                            {
//                                //if (license.LicenseDesignationName != "Other")
//                                //{
//                                //    var lic = new ClientStateLicense();
//                                //    lic.Active = true;
//                                //    lic.LicenseNumber = license.LicenseNumber;
//                                //    lic.Name = license.LicenseNumber;
//                                //    lic.CCLicenseId = license.Id;

//                                //    var existingLicenseType = licenseTypes.Where(lt => (lt.Name == license.LicenseDesignationName + " " + license.LicenseTypeName) || (lt.Name == license.LicenseTypeName)).Single();

//                                //    lic.ClientLicenseTypeId = existingLicenseType.Id;

//                                //    if (!existingClient.ClientLicenses.Any(cl => cl.LicenseNumber.ToLower() == lic.LicenseNumber.ToLower() && cl.ClientLicenseTypeId == lic.ClientLicenseTypeId))
//                                //        existingClient.ClientLicenses.Add(lic);
//                                //}
//                                //else
//                                //{

//                                //}
//                            }
//                        }

//                        ctx.SaveChanges();
//                    }
//                    else
//                    {
//                        //var c = new Client();
//                        //c.Name = client.Name;
//                        //c.Address1 = client.PrimaryAddress.AddressLine1;
//                        //c.Address2 = client.PrimaryAddress.AddressLine2;
//                        //c.CcClientId = client.Id;
//                        //c.Active = true;
//                        //c.CcPrimaryAddressId = client.PrimaryAddress.Id;
//                        //c.Email = client.Name;
//                        //c.LabId = 1003;
//                        //c.StateId = 3;

//                        //foreach (var license in client.Licenses)
//                        //{
//                        //    var existingLicense = ctx.ClientStateLicenses.Where(x => x.LicenseNumber == license.LicenseNumber).SingleOrDefault();

//                        //    if (existingLicense != null)
//                        //    {
//                        //        existingLicense.CCLicenseId = license.Id;
//                        //    }
//                        //    else
//                        //    {
//                        //        if (license.LicenseDesignationName != "Other")
//                        //        {
//                        //            var lic = new ClientStateLicense();
//                        //            lic.Active = true;
//                        //            lic.LicenseNumber = license.LicenseNumber;
//                        //            lic.Name = license.LicenseNumber;
//                        //            lic.CCLicenseId = license.Id;

//                        //            var existingLicenseType = licenseTypes.Where(lt => (lt.Name == license.LicenseDesignationName + " " + license.LicenseTypeName) || (lt.Name == license.LicenseTypeName)).SingleOrDefault();

//                        //            if (existingLicenseType != null)
//                        //            {
//                        //                lic.ClientLicenseTypeId = existingLicenseType.Id;

//                        //                if (!c.ClientLicenses.Any(cl => cl.LicenseNumber.ToLower() == lic.LicenseNumber.ToLower() && cl.ClientLicenseTypeId == lic.ClientLicenseTypeId))
//                        //                    c.ClientLicenses.Add(lic);
//                        //            }
//                        //        }
//                        //        else
//                        //        {

//                        //        }
//                        //    }
//                        //}

//                        //ctx.Clients.Add(c);

//                        //ctx.SaveChanges();
//                    }
//                }
//                catch (Exception ex)
//                {

//                }
//            }

//        }
//        catch (Exception ex)
//        {
//            var aa = count;
//        }
//    }

//    [TestMethod]
//    public async Task CC_Ohio_FetchClientsAndUpdateInDb()
//    {
//        var state = "OH";
//        var azureFileStorageFolder = new AzureFileStorageFolder()
//        {
//            ClientLogoFolder = "Client Logos",
//            SampleFolder = "Sample Images",
//            SampleReportFolder = "Sample Reports",
//            RawDataFileFolder = "Raw Data Files",
//            ManifestReportFolder = "Manifest Reports"
//        };

//        var userDetailServiceMock = CreateUDInstance(state);

//        ICcApiService ccApi = new CcApiService(_httpClient, _ctxFactory, userDetailServiceMock, _fileStorageService, azureFileStorageFolder);

//        int limit = 100;
//        var ccClients = new List<CcClient>();

//        for (var i = 0; i < 100; i++)
//        {
//            var start = i * 100;

//            var clients = await ccApi.Clients(start, limit);

//            if (clients.Count() == 0) break;

//            ccClients.AddRange(clients);
//        }

//        foreach (var client in ccClients)
//        {
//            var cl = await ccApi.Client(client.Id.ToString());
//            client.PrimaryAddress = cl.PrimaryAddress;
//            client.Licenses = cl.Licenses;
//        }

//        var ctx = _ctxFactory.Create;

//        var licenseTypes = ctx.ClientLicenseTypes.Where(c => c.StateId == 2).ToList();

//        var clientLicenseTypes = ccClients.SelectMany(x => x.Licenses).ToList().Select(x => new { x.LicenseDesignationName, x.LicenseTypeName }).Distinct();

//        foreach (var licT in clientLicenseTypes)
//        {
//            var existingLicenseType = licenseTypes.Where(lt => (lt.Name == licT.LicenseDesignationName + " " + licT.LicenseTypeName) || (lt.Name == licT.LicenseTypeName)).SingleOrDefault();

//            if (existingLicenseType != null || licT.LicenseDesignationName == "Other") continue;

//            var licenseType = new ClientLicenseType();
//            licenseType.Active = true;
//            licenseType.Name = licT.LicenseDesignationName + " " + licT.LicenseTypeName;
//            licenseType.Description = licT.LicenseDesignationName + " " + licT.LicenseTypeName;
//            licenseType.StateId = 2;
//            licenseType.ClientLicenseCategoryId = licT.LicenseDesignationName == "Adult Use" ? 2 : 1;

//            ctx.ClientLicenseTypes.Add(licenseType);
//        }

//        licenseTypes = ctx.ClientLicenseTypes.Where(c => c.StateId == 2).ToList();

//        var count = 0;
//        try
//        {
//            ctx.SaveChanges();

//            var lt = new List<string>();
//            foreach (var client in ccClients)
//            {
//                count++;

//                var licenses = client.Licenses.Select(x => x.LicenseNumber).ToList();

//                if (licenses.Count() == 0)
//                    continue;

//                var existingClient = ctx.Clients.Where(x => x.ClientLicenses.Any(c => licenses.Contains(c.LicenseNumber))).FirstOrDefault();

//                if (existingClient != null)
//                {
//                    existingClient.CcClientId = client.Id;
//                    existingClient.CcPrimaryAddressId = client.PrimaryAddress.Id;
//                    foreach (var license in client.Licenses)
//                    {
//                        var existingLicense = ctx.ClientStateLicenses.Where(x => x.LicenseNumber == license.LicenseNumber).SingleOrDefault();

//                        if (existingLicense != null)
//                        {
//                            existingLicense.CCLicenseId = license.Id;
//                        }
//                        else
//                        {
//                            //if (license.LicenseDesignationName != "Other")
//                            //{
//                            //    var lic = new ClientStateLicense();
//                            //    lic.Active = true;
//                            //    lic.LicenseNumber = license.LicenseNumber;
//                            //    lic.Name = license.LicenseNumber;
//                            //    lic.CCLicenseId = license.Id;

//                            //    var existingLicenseType = licenseTypes.Where(lt => (lt.Name == license.LicenseDesignationName + " " + license.LicenseTypeName) || (lt.Name == license.LicenseTypeName)).Single();

//                            //    if (existingLicenseType != null)
//                            //    {
//                            //        lic.ClientLicenseTypeId = existingLicenseType.Id;

//                            //        if (!existingClient.ClientLicenses.Any(cl => cl.LicenseNumber.ToLower() == lic.LicenseNumber.ToLower() && cl.ClientLicenseTypeId == lic.ClientLicenseTypeId))
//                            //            existingClient.ClientLicenses.Add(lic);
//                            //    }
//                            //}
//                            //else
//                            //{

//                            //}
//                        }
//                    }

//                    ctx.SaveChanges();
//                }
//                else
//                {
//                    //var c = new Client();
//                    //c.Name = client.Name;
//                    //c.Address1 = client.PrimaryAddress.AddressLine1;
//                    //c.Address2 = client.PrimaryAddress.AddressLine2;
//                    //c.CcClientId = client.Id;
//                    //c.Active = true;
//                    //c.CcPrimaryAddressId = client.PrimaryAddress.Id;
//                    //c.Email = client.Name;
//                    //c.LabId = 1001;
//                    //c.StateId = 2;

//                    //foreach (var license in client.Licenses)
//                    //{
//                    //    var existingLicense = ctx.ClientStateLicenses.Where(x => x.LicenseNumber == license.LicenseNumber).SingleOrDefault();

//                    //    if (existingLicense != null)
//                    //    {
//                    //        existingLicense.CCLicenseId = license.Id;
//                    //    }
//                    //    else
//                    //    {
//                    //        if (license.LicenseDesignationName != "Other")
//                    //        {
//                    //            var lic = new ClientStateLicense();
//                    //            lic.Active = true;
//                    //            lic.LicenseNumber = license.LicenseNumber;
//                    //            lic.Name = license.LicenseNumber;
//                    //            lic.CCLicenseId = license.Id;

//                    //            var existingLicenseType = licenseTypes.Where(lt => (lt.Name == license.LicenseDesignationName + " " + license.LicenseTypeName) || (lt.Name == license.LicenseTypeName)).SingleOrDefault();

//                    //            if (existingLicenseType != null)
//                    //            {
//                    //                lic.ClientLicenseTypeId = existingLicenseType.Id;

//                    //                if (!c.ClientLicenses.Any(cl => cl.LicenseNumber.ToLower() == lic.LicenseNumber.ToLower() && cl.ClientLicenseTypeId == lic.ClientLicenseTypeId))
//                    //                    c.ClientLicenses.Add(lic);
//                    //            }
//                    //        }
//                    //        else
//                    //        {

//                    //        }
//                    //    }
//                    //}

//                    //ctx.Clients.Add(c);

//                    //ctx.SaveChanges();
//                }
//            }

//        }
//        catch (Exception ex)
//        {
//            var aa = count;
//        }
//    }

//    [TestMethod]
//    public async Task CC_InsertSampleTypesAndCategoriesInDb()
//    {
//        var state = "MI";
//        var azureFileStorageFolder = new AzureFileStorageFolder()
//        {
//            ClientLogoFolder = "Client Logos",
//            SampleFolder = "Sample Images",
//            SampleReportFolder = "Sample Reports",
//            RawDataFileFolder = "Raw Data Files",
//            ManifestReportFolder = "Manifest Reports"
//        };

//        var userDetailServiceMock = CreateUDInstance(state);

//        ICcApiService ccApi = new CcApiService(_httpClient, _ctxFactory, userDetailServiceMock, _fileStorageService, azureFileStorageFolder);

//        var sampleCategories = await ccApi.SampleCategories();
//        var sampleTypes = await ccApi.SampleTypes();

//        var ctx = _ctxFactory.Create;

//        foreach (var samplecategory in sampleCategories)
//        {
//            var ccSampleCategory = new CcSampleCategory();
//            ccSampleCategory.CcId = samplecategory.Id;
//            ccSampleCategory.Name = samplecategory.Name;
//            ccSampleCategory.DefaultCcSampleProductionMethodId = 1;

//            ctx.CcSampleCategories.Add(ccSampleCategory);
//        }

//        ctx.SaveChanges();

//        foreach (var sampleType in sampleTypes)
//        {
//            var ccSampleType = new CCSampleType();
//            ccSampleType.Name = sampleType.Name;
//            ccSampleType.CcSampleCategoryId = sampleType.CategoryId;
//            ccSampleType.CcId = sampleType.Id;

//            ctx.CCSampleTypes.Add(ccSampleType);
//        }

//        ctx.SaveChanges();
//    }

//    [TestMethod]
//    public async Task Metrc_ProcessMetrcTransfers()
//    {
//        int labId = 1003;
//        string ss = await SimpleSymmetricEncryption.Encrypt("3fd171c5-5b9c-4e2e-9868-a6590ee04778");
//        var mockEnvironment = new Mock<IHostingEnvironment>();
//        mockEnvironment.Setup(m => m.EnvironmentName).Returns("Hosting:UnitTestEnvironment");
//        //IMetrcApiService metricApiService = new MetrcApiService(_httpClient, _jsonSerializerOptions, _ctxFactory, _fileStorageService, mockEnvironment.Object, null);

//        //await metricApiService.ProcessTransferData(labId);
//    }

//    public IUserDetailService CreateUDInstance(string stateAbbreviation)
//    {
//        //var state = new StateBrief
//        //{
//        //    Abbreviation = stateAbbreviation
//        //};

//        //var lab = new LabBrief
//        //{
//        //    Name = "Lab Mock",
//        //    USState = state,
//        //    CcApiKey = stateAbbreviation == "MI" ? Guid.Parse("8374CD6E-3A10-4EBC-8E8F-DE5B349D902D") : Guid.Parse("75A6A2D0-6757-433C-B299-D59F76DDBC83"),
//        //    CcSecretKey = stateAbbreviation == "MI" ? SimpleSymmetricEncryption.Encrypt("kraSJhkFnVEx16WMpmeg5SKTwDVCLddUtm7z6VKuxBBfPVcMfeQ7utjeNH8XBqU7").Result : "MrUwvvQ0RnCaEkK0Vtrw8UeukXka2rb8ivEI0yZSjrm1R/LllyUlpTXrg7O4udDR"
//        //};

//        //var thisMock = new UserDetailServiceMock()
//        //{
//        //    User = new UserBrief
//        //    {
//        //        FirstName = "FirstNameMock",
//        //        Lab = lab,
//        //        LastName = "LastNameMock",
//        //        UserName = "FirstNameMock LastNameMock"
//        //    },
//        //    UserFullName = "",
//        //    Lab = lab,
//        //    USState = state,
//        //    StateService = USStateService.Create(stateAbbreviation),
//        //};

//        //return thisMock;

//        return null;
//    }

//}