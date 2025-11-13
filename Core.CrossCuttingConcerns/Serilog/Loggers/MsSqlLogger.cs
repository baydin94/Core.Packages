using Core.CrossCuttingConcerns.Serilog.ConfigurationModels;
using Core.CrossCuttingConcerns.Serilog.Messages;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Core;
using Serilog.Sinks.MSSqlServer;

namespace Core.CrossCuttingConcerns.Serilog.Loggers;

public class MsSqlLogger : LoggerServiceBase
{
    public MsSqlLogger(IConfiguration configuration)
    {
        MsSqlConfiguration logConfiguration = configuration.GetSection("SeriLogConfigurations:MsSqlConfiguration").Get<MsSqlConfiguration>() ?? throw new Exception(SeriLogMessages.NullOptionsMessage);

        MSSqlServerSinkOptions sinkOptions = new()
        {
            TableName = logConfiguration.TableName,
            AutoCreateSqlDatabase = logConfiguration.AutoCreateSqlDatabase,
            AutoCreateSqlTable = logConfiguration.AutoCreateSqlTable
        };

        ColumnOptions columnOptions = new(); //MsSql'de default olarak kullanılabilir ANCAK PostgreSQL, Oracle'da tablo isimleri küçük harf ister, burada NameSpacing yapman gerekir

        Logger seriLogConfig = new LoggerConfiguration().WriteTo.MSSqlServer(connectionString: logConfiguration.ConnectionString, sinkOptions: sinkOptions, columnOptions: columnOptions).CreateLogger();

        Logger = seriLogConfig;
    }
}
