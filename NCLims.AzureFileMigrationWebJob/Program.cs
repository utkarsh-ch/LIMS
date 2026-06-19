using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NCLims.Business;
using NCLims.Business.FileStorage;

//namespace NCLims.AzureFileMigrationWebJob
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            CreateHostBuilder(args).Build().Run();
//        }

//        public static IHostBuilder CreateHostBuilder(string[] args) =>
//            Host.CreateDefaultBuilder(args)
//                .ConfigureServices((hostContext, services) =>
//                {
//                    var azureFileStorageConfiguration = hostContext.Configuration
//                 .GetSection("FileStorage")
//                 .GetSection("Configuration")
//                 .Get<FileStorageConfiguration>();
//                    services.AddScoped(provider => azureFileStorageConfiguration);

//                    var azureFileStorageFolder = hostContext.Configuration
//                        .GetSection("FileStorage")
//                         .GetSection("Folder")
//                        .Get<AzureFileStorageFolder>();
//                    services.AddScoped(provider => azureFileStorageFolder);

//                    services.AddScoped<IFileStorageService, AzureFileStorageService>();

//                    services.AddHostedService<AzureFileMigrationService>();
//                });
//    }
//}
