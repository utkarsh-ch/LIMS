using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NCLims.Business;
using NCLims.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NCLims.Business.FileStorage;

//namespace NCLims.AzureFileMigrationWebJob
//{
//    public class AzureFileMigrationService : IHostedService, IDisposable
//    {
//        private readonly NCLimsContextFactory _ctxFactory;
//        private FileMigrationService _fileMigrationService;
//        public AzureFileMigrationService(IConfiguration config, AzureFileStorageFolder fileStorageFolder, IFileStorageService fileStorageService)
//        {
//            _ctxFactory = new NCLimsContextFactory(new BackgroundUserResolverService(), config);
//            _fileMigrationService = new FileMigrationService(_ctxFactory, fileStorageService, fileStorageFolder); ;
//        }

//        public async Task StartAsync(CancellationToken cancellationToken)
//        {
//            try
//            {
//                await _fileMigrationService.MigrateDBFilesToAzureFileStorage();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Error");
//                Console.WriteLine(ex.Message);
//                throw;
//            }

//        }

//        public Task StopAsync(CancellationToken cancellationToken)
//        {
           
//            return Task.CompletedTask;
//        }

//        public void Dispose()
//        {
//        }

//    }
//}
