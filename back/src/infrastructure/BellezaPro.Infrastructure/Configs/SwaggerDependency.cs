using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace BellezaPro.Infrastructure.Configs
{
    public static class SwaggerDependency
    {
        public static void AddSwaggerDependency(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.EnableAnnotations();
                c.CustomSchemaIds(type => type.FullName);

                c.DocInclusionPredicate((docName, apiDesc) =>
                {
                    return apiDesc.GroupName == docName;
                });

                c.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "JWT Authorization header using the Bearer scheme. "
                        + "\r\n\r\n Enter 'Bearer' [space] and then your token in the text input below."
                        + "\r\n\r\nExample:\"Bearer 12345abcedre\""
                    });               

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
        }

        public static void UseSwaggerDependency(this IApplicationBuilder app, IApiVersionDescriptionProvider provider)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    c.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                        $"API {description.GroupName.ToUpperInvariant()}");
                }

                c.RoutePrefix = string.Empty;
                c.DocumentTitle = "Belleza Pro";
                c.DocExpansion(DocExpansion.List);
            });
        }

        public static void AddSwaggerVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(opt =>
            {
                opt.AssumeDefaultVersionWhenUnspecified = true;
                opt.DefaultApiVersion = new ApiVersion(1, 0);
                opt.ReportApiVersions = true;
            }).AddApiExplorer(opt =>
            {
                opt.GroupNameFormat = "'v'VVV";
                opt.SubstituteApiVersionInUrl = true;
            });
        }

        public static void AddSwaggerServiceDependency(this IServiceCollection services)
        {
            services.ConfigureOptions<ConfigureSwaggerOptions>();
        }

        public static void UseRedocDependency(this IApplicationBuilder app, IApiVersionDescriptionProvider provider)
        {
            foreach (var description in provider.ApiVersionDescriptions)
            {
                app.UseReDoc(r =>
                {
                    r.DocumentTitle = "Belleza Pro";
                    r.SpecUrl = $"/swagger/{description.GroupName}/swagger.json";
                    r.SpecUrl($"/swagger/{description.GroupName}/swagger.json");
                });
            }
        }
    }
}
