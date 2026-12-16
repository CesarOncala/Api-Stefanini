using Cadastro.Application.ExampleService.Service;
using Cadastro.Infra.CrossCutting.IoC.Settings;
using Cadastro.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cadastro.Infra.CrossCutting.IoC
{
    public class NativeInjector
    {
        public static void Setup(IServiceCollection services, IConfiguration configuration)
        {
            RegisterServices(services, configuration);
        }

        private static void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {

        }
    }
}
