using System.Globalization;
using Asp.Versioning.ApiExplorer;
using BellezaPro.API.Configuration;
using BellezaPro.Application;
using BellezaPro.Application.Validators;
using BellezaPro.Infrastructure;
using BellezaPro.Infrastructure.Configs;
using BellezaPro.Infrastructure.Logging;
using BellezaPro.Shared.Options;
using CryptoConnectionString;
using DotNetEnv;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

try
{
    var builder = WebApplication.CreateBuilder(args);

    Env.Load();

    builder.Services.AddCryptoConnectionString(builder.Configuration);

    builder.AddLokiLogging();

    builder.Services.AddRouting(opt => opt.LowercaseUrls = true);
    builder.Services.AddHttpContextAccessor();

    builder.Services.ConfigureRateLimit();

    var cultureInfo = new CultureInfo("pt-BR");
    CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
    CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
        
    var tokenConfigurations = new TokenConfigurations();
    new ConfigureFromConfigurationOptions<TokenConfigurations>(
            builder.Configuration.GetSection("TokenConfigurations"))
        .Configure(tokenConfigurations);

    builder.Services.AddSingleton(tokenConfigurations);
    builder.Services.AddSingleton<IMemoryCache, MemoryCache>();

    builder.Services.AddValidatorsFromAssemblyContaining<SalaoValidator>();

    //builder.Services.AddIdentityConfiguration(builder.Configuration);
    builder.Services.AddApiConfiguration(builder.Configuration);
    builder.Services.AddJwtDependency(tokenConfigurations, builder.Environment);

    builder.Services.AddSwaggerVersioning();
    builder.Services.AddSwaggerDependency();
    builder.Services.AddSwaggerServiceDependency();

    builder.Services.AddDatabase();
    builder.Services.AddApplicationServices();
    builder.AddRepositories();

    var app = builder.Build();
        
    if (!app.Environment.IsProduction())
    {
        app.UseSwaggerDependency(app.Services.GetRequiredService<IApiVersionDescriptionProvider>());
        app.UseRedocDependency(app.Services.GetRequiredService<IApiVersionDescriptionProvider>());
    }

    app.UseApiConfiguration(app.Environment);

    app.Run();
}
catch (Exception ex)
{
	throw;
}

public partial class Program { }

