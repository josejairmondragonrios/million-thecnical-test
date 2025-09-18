using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace million_property_infrastructure.Configurations
{
    public sealed class AppSettings
    {
        static private IConfiguration _configuration = new ConfigurationBuilder().Build();

        static public IConfiguration GetConfiguration()
        {
            if (_configuration.GetSection("Database")["ConnectionString"] is null)
            {
                string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Develpoment";
                
                // Set up configuration sources.
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true);

                _configuration = builder.Build();
            }

            return _configuration;
        }
    }
}