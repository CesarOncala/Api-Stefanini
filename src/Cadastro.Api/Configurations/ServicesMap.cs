using Cadastro.Application.CidadeService.Service;
using Cadastro.Application.ExampleService.Service;
using Cadastro.Application.PessoaService.Service;
using Cadastro.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Cadastro.Api.Configurations
{
    public static class ServicesMap
    {
        static void EntityServices(IServiceCollection services)
        {
            services.AddScoped<IExampleService, ExampleService>();
            services.AddScoped<IPessoaService, PessoaService>();
            services.AddScoped<ICidadeService, CidadeService>();
        }

        public static void Services(IServiceCollection services, IConfiguration config)
        {
            EntityServices(services);

            // Add services to the container.

            services.AddControllers()
                .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

            services.AddOpenApi();
            services.AddDbContext<CadastroContext>(o => o.
            UseSqlServer(config.GetConnectionString("DefaultConnection")));
        }
    }
}
