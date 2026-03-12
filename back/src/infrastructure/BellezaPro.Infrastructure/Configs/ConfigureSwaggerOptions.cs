using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BellezaPro.Infrastructure.Configs
{
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        readonly IApiVersionDescriptionProvider _provider;

        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) => _provider = provider;

        public void Configure(SwaggerGenOptions options)
        {
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, new OpenApiInfo
                {
                    Title = "Belleza Pro",
                    Version = description.ApiVersion.ToString(),
                    Description = description.IsDeprecated ? "Esta versão da API foi descontinuada" : $"Documentação API versão {description.ApiVersion}",
                    Contact = new OpenApiContact { Name = "Equipe Desenvolvimento - Solumax Tech", Email = "comercial@solumaxtech.com.br" }
                });
            }
        }
    }
}
