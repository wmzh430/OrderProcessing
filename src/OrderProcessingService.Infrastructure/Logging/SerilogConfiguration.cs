using Microsoft.Extensions.Configuration;
using Serilog;

namespace OrderProcessingService.Infrastructure.Logging
{
    public static class SerilogConfiguration
    {
        public static void Configure(IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();
        }
    }
} 