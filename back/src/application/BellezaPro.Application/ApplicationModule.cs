using BellezaPro.Application.ApplicationServices;
using BellezaPro.Application.Interfaces.ApplicationServices;
using Microsoft.Extensions.DependencyInjection;

namespace BellezaPro.Application
{
    public static class ApplicationModule
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ISalaoApplicationService, SalaoApplicationService>();
            services.AddScoped<IUnidadeApplicationService, UnidadeApplicationService>();
            services.AddScoped<IClienteApplicationService, ClienteApplicationService>();

            return services;
        }
    }
}
