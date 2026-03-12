using Microsoft.Extensions.Configuration;

namespace BellezaPro.Shared.Utils
{
    public static class Constants
    {
        private static IConfigurationBuilder GetConfigurationBuilder()
        {
            var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            return new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile($"appsettings.{envName}.json");
        }

        public static string GetConnectionString()
        {
            var builder = GetConfigurationBuilder();
            var config = builder.Build();

            return config[$"ConnectionStrings:Connection"] ?? string.Empty;
        }

        public static string GetConnectionString(string conn)
        {
            var builder = GetConfigurationBuilder();
            var config = builder.Build();

            return config[$"ConnectionStrings:{conn}"] ?? string.Empty;
        }
    }
}
