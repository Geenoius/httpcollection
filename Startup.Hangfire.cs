using Hangfire;

using Microsoft.Extensions.DependencyInjection;

namespace HttpCollection
{
    public static class ExtService
    {
        public static void SetHangfire(this IServiceCollection services)
        {
            // Add Hangfire services.
            services.AddHangfire(configuration => configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(Model.AppSettings.DbConnectionInfo.HangfireConnectionString));

            // Add the processing server as IHostedService
            services.AddHangfireServer();
        }
    }
}
