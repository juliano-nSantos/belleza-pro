using BellezaPro.API.Filters;
using BellezaPro.API.UserHelper;
using BellezaPro.Infrastructure.Middleware;
using System.Text.Json.Serialization;

namespace BellezaPro.API.Configuration
{
    public static class ApiConfig
    {
        public static void AddApiConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers(opt =>
            {
                opt.Filters.Add<ValidationFilter>();
            })
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    opt.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                })
                .ConfigureApiBehaviorOptions(opt =>
                {
                    opt.SuppressModelStateInvalidFilter = true;
                });

            services.AddCors(opt =>
            {
                opt.AddPolicy("ReactApp",
                    builder =>
                        builder.WithOrigins("http://localhost:3000",
                                            "https://localhost:3000",
                                            "http://localhost:3001",
                                            "https://localhost:3001",
                                            "https://frontend:3443",
                                            "http://localhost:4200"
                        )
                        .AllowCredentials()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithExposedHeaders());
            });

            //services.AddDefaultHealthCheck(configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IAspNetUser, AspNetUser>();
        }

        public static void UseApiConfiguration(this WebApplication app, IWebHostEnvironment env)
        {
            app.UseRateLimiter();
            app.UseRouting();
            app.UseCors("ReactApp");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseMiddleware<ExceptionMiddleware>();
            app.MapControllers().RequireRateLimiting("Fixed");
        }
    }
}
