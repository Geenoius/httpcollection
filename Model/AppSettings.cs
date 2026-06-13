
using Microsoft.Extensions.Configuration;
using System.IO;
namespace HttpCollection.Model
{
    using HttpCollection.Setting;

    public class AppSettings
    {
        public AppSettings() { }

        public static void Init()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var config = builder.Build();
            var _appSettings = new AppSettings();
            config.Bind(_appSettings);
        }
        public static DbConnectionInfo DbConnectionInfo { get; set; }
        public static string GlobalBind {  get; set; }
    }
}
namespace HttpCollection.Setting
{
   public class DbConnectionInfo
    {
        public string ConnectionString { get; set; }
        public string HangfireConnectionString { get; set; }
        public string DbType { get; set; }
    }
}

