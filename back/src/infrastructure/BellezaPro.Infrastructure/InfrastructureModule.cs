using BellezaPro.Application.Interfaces.Repositories;
using BellezaPro.Infrastructure.Data.ConfigSqlData;
using BellezaPro.Infrastructure.Data.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BellezaPro.Infrastructure
{
    public static class InfrastructureModule
    {
        public static WebApplicationBuilder AddRepositories(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<ISalaoRepository, SalaoRepository>();
            builder.Services.AddScoped<IUnidadeRepository, UnidadeRepository>();
            builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

            return builder;
        }

        public static WebApplicationBuilder AddIdentitiesServices(this WebApplicationBuilder builder)
        {
            return builder;
        }

        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            services.AddScoped<DataBase>(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var connectionString = configuration.GetConnectionString("Connection")!;

                return new DataBase(connectionString);
            });

            return services;
        }
    }
}
