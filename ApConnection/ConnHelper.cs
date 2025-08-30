using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApConnection
{
    public static class ConnHelper
    {
        private static string defaultConnectionString = string.Empty;


#if NET7_0

        public static string GetDefaultConnString()
        {
            if (string.IsNullOrEmpty(defaultConnectionString))
            {
                var configJson = GetIConfigurationRoot(Directory.GetCurrentDirectory());
                defaultConnectionString = configJson.GetSection("connectionStrings")["EyeDB"];
            }

            return defaultConnectionString;
        }

        public static string GetConnString(string connectionName)
        {
            var configJson = GetIConfigurationRoot(Directory.GetCurrentDirectory());
            var connectionString = configJson.GetSection("connectionStrings")[connectionName];

            return connectionString;
        }

        #region Helpers
        public static IConfigurationRoot GetIConfigurationRoot(string outputPath)
        {
            return new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .SetBasePath(outputPath)
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
        }
        #endregion
#else
        public static string GetDefaultConnString()
        {
            if (string.IsNullOrEmpty(defaultConnectionString))
            {
                if (null == ApConfig.ApConfigurationManager.ConnectionStrings["EyeDB"])
                {
                    throw new Exception("Database section'EyeDB' could not be found");
                }

                defaultConnectionString = ApConfig.ApConfigurationManager.ConnectionStrings["EyeDB"].ConnectionString;
            }

            return defaultConnectionString;
        }

        public static string GetConnString(string connectionName)
        {
            if (null == ApConfig.ApConfigurationManager.ConnectionStrings[connectionName])
            {
                throw new Exception($"Database section could not be found: {connectionName}");
            }

            var connectionString = ApConfig.ApConfigurationManager.ConnectionStrings[connectionName].ConnectionString;

            return connectionString;
        }
#endif
    }

}