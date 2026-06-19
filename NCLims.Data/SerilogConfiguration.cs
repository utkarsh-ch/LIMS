using System.Collections.ObjectModel;
using System.Data;
using Serilog;
using Serilog.Exceptions;
using Serilog.Exceptions.Core;
using Serilog.Exceptions.EntityFrameworkCore.Destructurers;
using Serilog.Sinks.MSSqlServer;
using Serilog.Sinks.MSSqlServer.Sinks.MSSqlServer.Options;

namespace NCLims.Data;

public class SerilogConfiguration
{
    public static LoggerConfiguration CreateConfiguration(string connectionString)
    {
        var logDB = connectionString;

        var sinkOpts = new SinkOptions();
        sinkOpts.TableName = "SystemLog";

        var columnOptions = new ColumnOptions()
        {
            AdditionalColumns = new Collection<SqlColumn>
            {
                new SqlColumn {ColumnName = "UserName", DataType = SqlDbType.NVarChar, DataLength = 250, AllowNull = true},
                new SqlColumn {ColumnName = "UserId", DataType = SqlDbType.Int, AllowNull = true},
            }
        };

        var logConfig = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .Enrich.WithExceptionDetails(
                new DestructuringOptionsBuilder()
                    .WithDefaultDestructurers()
                    .WithDestructurers(new [] {new DbUpdateExceptionDestructurer() }))
            .MinimumLevel.Warning()
            //     .WriteTo.File(@"C:\logs\log.txt")
            .WriteTo.MSSqlServer(
                connectionString: logDB,
                sinkOptions: sinkOpts,
                columnOptions: columnOptions);

        return logConfig;
    }
}