using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NCLims.Data;

public static class MigrationManager
{
    public static IHost MigrateDatabase(this IHost host)
    {
        using (var scope = host.Services.CreateScope())
        {
            using (var appContext = scope.ServiceProvider.GetRequiredService<NCLimsContext>())
            {
                try
                {
                    //appContext.Database.ExecuteSqlRaw(
                    //    "Use master " +
                    //    "IF DB_ID('NCLims') IS NOT NULL " +
                    //    "Begin " +
                    //    "Alter Database NCLims Set SINGLE_USER with Rollback Immediate " +
                    //    "Drop Database NCLims " +
                    //    "END");

                    appContext.Database.Migrate();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        return host;
    }
}