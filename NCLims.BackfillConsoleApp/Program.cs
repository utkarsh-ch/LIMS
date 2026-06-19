// See https://aka.ms/new-console-template for more information

using NCLims.BackfillConsoleApp;
using Serilog;

var ctxString = string.Empty;

//ctxString = @"Server =.;
//            Database=NCLimsQALocal;
//            Trusted_Connection=True;
//            MultipleActiveResultSets=true;
//            Connection Timeout=30;
//            ConnectRetryCount=5;
//            ConnectRetryInterval=10";
  ctxString = @"Server=tcp:lims5000.database.windows.net,1433;
                Initial Catalog=NCLimsQA;
                Persist Security Info=False;
                User ID=limsadmin;
                Password=YXx2enk$HKvY1H&Bz&m770FY;
                MultipleActiveResultSets=False;
                Encrypt=True;
                TrustServerCertificate=False;
                Connection Timeout=30;
                 ConnectRetryCount=5;
                ConnectRetryInterval=10";

Log.Logger = LoggerConfigurationForBackfill.ConfigureLogger(ctxString);

try
{

    // Don't run any of these.  They are done with SQL scripts now.
    // This is left here as an example of one needs to create a webjob.

    // Replace this with a call to your static backfill method.
 //   SamplePanelAnalyteConstituentGenerator.DoIt(ctxString);
 //   BackfillSamplePanelFlags.Doit(ctxString);
}
catch (Exception ex)
{
    Log.Logger.Error(ex, $"Backfill webjob exception");
    throw;
}
finally
{
    Log.CloseAndFlush();
}