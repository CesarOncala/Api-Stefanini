using Cadastro.Application;
using Cadastro.Infra.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cadastro.Infra.CrossCutting.IoC;

/// <summary>
/// Composition root for the application and infrastructure layers, so the API only
/// needs a single call to wire everything up.
/// </summary>
public static class DependencyInjection
{
    public const string ConnectionStringName = "DefaultConnection";

    public static IServiceCollection AddCadastro(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        return services
            .AddCadastroApplication()
            .AddCadastroData(connectionString);
    }
}
