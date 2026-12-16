using Cadastro.Infra.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Cadastro.Api.IntegrationTests;

/// <summary>
/// Boots the real API in memory, swapping SQL Server for an in-memory SQLite database
/// so the tests run anywhere, without Docker. The connection is kept open for the
/// lifetime of the factory because an in-memory SQLite database lives only while it is open.
/// </summary>
public sealed class CadastroApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public async ValueTask InitializeAsync()
    {
        await _connection.OpenAsync();

        await using var scope = Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CadastroContext>();
        await context.Database.EnsureCreatedAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _connection.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders());

        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            // The schema is created with EnsureCreated: the migrations are SQL Server specific.
            ["Database:ApplyMigrationsOnStartup"] = "false",
        }));

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<CadastroContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<CadastroContext>>();
            services.AddDbContext<CadastroContext>(options => options.UseSqlite(_connection));
        });
    }
}
