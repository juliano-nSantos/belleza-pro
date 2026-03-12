using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace BellezaPro.Infrastructure.Configs
{
    public static class RateLimiteConfiguration
    {
        public static void ConfigureRateLimit(this IServiceCollection services)
        {
            services.AddRateLimiter(opt =>
            {
                opt.AddFixedWindowLimiter("Fixed", opt =>
                {
                    opt.PermitLimit = 50;
                    opt.Window = TimeSpan.FromSeconds(30);
                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 3;
                });

                opt.OnRejected = (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                        context.HttpContext.Response.Headers["Retry-After"] = retry.TotalSeconds.ToString();

                    return new ValueTask(context.HttpContext.Response.WriteAsync(
                        "Muitas requisições. Tente novamente depois.", token));
                };
            });
        }
    }
}
