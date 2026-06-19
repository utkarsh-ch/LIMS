using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace NCLims.Data;

public interface INCLimsContextFactory
{
    NCLimsContext Create { get; }
}

public class NCLimsContextFactory : INCLimsContextFactory
{
    private readonly DbContextOptions<NCLimsContext> _options;
    private readonly IUserResolverService _userService;

    public NCLimsContext Create => new NCLimsContext(_options, _userService);
    public NCLimsContext CreateWithNoUserService => new (_options);

    public string DatabaseName { get; private set; }

    public NCLimsContextFactory(IUserResolverService userService, IConfiguration config)
    {
        _userService = userService;
        var builder = new DbContextOptionsBuilder<NCLimsContext>();
        var connxString = config["ConnectionStrings:NCLimsConnection"];
        builder.UseSqlServer(connxString, sqlServerOptions => sqlServerOptions.CommandTimeout(260))
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging();
        _options = builder.Options;

        //var userBuilder = new DbContextOptionsBuilder<UserDetailsContext>();
        //userBuilder.UseSqlServer(connxString, sqlServerOptions => sqlServerOptions.CommandTimeout(260))
        //    .EnableDetailedErrors()
        //    .EnableSensitiveDataLogging();
        //_userDetailsOptions = userBuilder.Options;

        var cnxBuilder = new SqlConnectionStringBuilder(connxString);
        DatabaseName = cnxBuilder.InitialCatalog;
    }

    public NCLimsContextFactory(IUserResolverService userService, string connxString)
    {
        var builder = new DbContextOptionsBuilder<NCLimsContext>();
        builder.UseSqlServer(connxString, sqlServerOptions => sqlServerOptions.CommandTimeout(260))
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging();
        _options = builder.Options;

    }

}