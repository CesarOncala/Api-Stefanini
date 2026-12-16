using Cadastro.Application.Cidades;
using Cadastro.Application.Pessoas;
using Microsoft.Extensions.DependencyInjection;

namespace Cadastro.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCadastroApplication(this IServiceCollection services)
    {
        services.AddScoped<ICidadeService, CidadeService>();
        services.AddScoped<IPessoaService, PessoaService>();

        return services;
    }
}
