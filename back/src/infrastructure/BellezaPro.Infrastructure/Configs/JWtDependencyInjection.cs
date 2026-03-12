using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BellezaPro.Infrastructure.Security;
using BellezaPro.Shared.Options;
using BellezaPro.Shared.Security;

namespace BellezaPro.Infrastructure.Configs
{
    public static class JWtDependencyInjection
    {
        public static IServiceCollection AddJwtDependency(this IServiceCollection services, TokenConfigurations tokenConfigurations, IHostEnvironment environment)
        {
            services.AddSingleton(tokenConfigurations);

            services.AddScoped<TokenService>();

            var signingConfigurations = new SigningConfigurations(tokenConfigurations);

            services.AddSingleton(signingConfigurations);

            services.AddAuthentication(authOpt =>
            {
                authOpt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                authOpt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
               .AddJwtBearer(bearerOpt =>
               {
                   bearerOpt.RequireHttpsMetadata = !environment.IsDevelopment();
                   bearerOpt.SaveToken = true;

                   var paramsValidation = bearerOpt.TokenValidationParameters;
                   paramsValidation.IssuerSigningKey = signingConfigurations.Key;
                   paramsValidation.ValidAudience = tokenConfigurations.Audience;
                   paramsValidation.ValidIssuer = tokenConfigurations.Issuer;
                   paramsValidation.ValidateIssuerSigningKey = true;
                   paramsValidation.ValidateLifetime = true;
                   paramsValidation.ValidateIssuer = true;
                   paramsValidation.ValidateAudience = true;
                   paramsValidation.ClockSkew = TimeSpan.Zero;


                   bearerOpt.Events = new JwtBearerEvents
                   {
                       OnMessageReceived = context =>
                       {
                           Console.WriteLine($"OnMessageReceived - Path: {context.Request.Path}");
                           var tokenFromHeader = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                           Console.WriteLine($"Token from header: {!string.IsNullOrEmpty(tokenFromHeader)}");
                           if (!string.IsNullOrEmpty(tokenFromHeader))
                           {
                               context.Token = tokenFromHeader;
                               return Task.CompletedTask;
                           }

                           var tokenFromCookie = context.Request.Cookies["accessToken"];
                           Console.WriteLine($"Token from cookie: {!string.IsNullOrEmpty(tokenFromCookie)}");
                           if (!string.IsNullOrEmpty(tokenFromCookie))
                           {
                               context.Token = tokenFromCookie;
                           }

                           return Task.CompletedTask;
                       },
                       OnAuthenticationFailed = context =>
                       {
                           Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                           Console.WriteLine($"Exception: {context.Exception}");
                           return Task.CompletedTask;
                       },
                       OnTokenValidated = context =>
                       {
                           Console.WriteLine($"Token validated for user: {context.Principal.Identity.Name}");

                           return Task.CompletedTask;
                       }
                   };
               });

            services.AddAuthorization();

            return services;
        }
    }
}
