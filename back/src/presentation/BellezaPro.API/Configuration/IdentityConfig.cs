using Microsoft.AspNetCore.Identity;

namespace BellezaPro.API.Configuration
{
    public static class IdentityConfig
    {
        public static IServiceCollection AddIdentityConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            //services.AddIdentity<User, Role>(o =>
            //{
            //    o.Password.RequireDigit = false;
            //    o.Password.RequireLowercase = false;
            //    o.Password.RequireNonAlphanumeric = false;
            //    o.Password.RequireUppercase = false;
            //    o.Password.RequiredUniqueChars = 0;
            //    o.Password.RequiredLength = 8;
            //})
            //    .AddEntityFrameworkStores<ApplicationDbContext>()
            //    .AddDefaultTokenProviders();

            return services;
        }
    }
}
