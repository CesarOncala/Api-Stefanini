using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Cadastro.Domain.PessoaAggregate;
using Cadastro.Infra.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cadastro.Infra.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddCadastroData(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<CadastroContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CadastroContext>());
        services.AddScoped<ICidadeRepository, CidadeRepository>();
        services.AddScoped<IPessoaRepository, PessoaRepository>();

        return services;
    }
}
