using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Filipunk.Cms.Infrastructure.Persistence;

/// <summary>
/// Používá se jen pro <c>dotnet ef</c> (migrace) v design-time. Connection string se čte
/// z user-secrets webového projektu nebo z proměnné prostředí
/// <c>ConnectionStrings__DefaultConnection</c> – nikdy není natvrdo v kódu.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    // shodné s <UserSecretsId> ve Filipunk.Cms.Web.csproj
    private const string WebProjectUserSecretsId = "filipunk-cms";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(WebProjectUserSecretsId)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Chybí connection string 'DefaultConnection'. Nastav ho přes user-secrets " +
                "(dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"...\" --project Filipunk.Cms.Web) " +
                "nebo přes proměnnou prostředí ConnectionStrings__DefaultConnection.");

        var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
        builder.UseSqlServer(connectionString);
        return new ApplicationDbContext(builder.Options);
    }
}
