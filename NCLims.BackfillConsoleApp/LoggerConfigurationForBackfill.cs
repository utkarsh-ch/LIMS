using Serilog.Exceptions.Core;
using Serilog.Exceptions.EntityFrameworkCore.Destructurers;
using Serilog.Sinks.MSSqlServer.Sinks.MSSqlServer.Options;
using Serilog;
using Serilog.Core;
using Serilog.Exceptions;

namespace NCLims.BackfillConsoleApp
{
    internal class LoggerConfigurationForBackfill
    {
        public static Logger ConfigureLogger(string dbConnectionString)
        {
            var sinkOpts = new SinkOptions();
            sinkOpts.TableName = "SystemLog";

            var loggerConfig = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .Enrich.WithExceptionDetails(
                    new DestructuringOptionsBuilder()
                        .WithDefaultDestructurers()
                        .WithDestructurers(new[] { new DbUpdateExceptionDestructurer() }))
                .MinimumLevel.Verbose()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: dbConnectionString,
                    sinkOptions: sinkOpts)
                .CreateLogger();

            return loggerConfig;
        }
    }
}
