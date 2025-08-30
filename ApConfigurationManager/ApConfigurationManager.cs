using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#if NET9_0_OR_GREATER
using Microsoft.Extensions.Configuration;
using System.IO;
#endif

namespace ApConfig
{
    public class ApConfigurationManager
    {
#if NET9_0_OR_GREATER
        private static IConfiguration? _configuration;
        private static IConfiguration Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    var builder = new ConfigurationBuilder()
                        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    
                    _configuration = builder.Build();
                }
                return _configuration;
            }
        }
#endif

        #region AppSettings
        public static System.Collections.Specialized.NameValueCollection _appSettings;
        public static System.Collections.Specialized.NameValueCollection AppSettings
        {
            get
            {
                if (null == _appSettings)
                {
#if NET9_0_OR_GREATER
                    _appSettings = new System.Collections.Specialized.NameValueCollection();
                    var appSettingsSection = Configuration.GetSection("appSettings");
                    foreach (var child in appSettingsSection.GetChildren())
                    {
                        _appSettings[child.Key] = child.Value;
                    }
#else
                    _appSettings = System.Configuration.ConfigurationManager.AppSettings;
#endif
                }

                return _appSettings;
            }
        }
        #endregion

        #region ConnectionStrings
        private static System.Configuration.ConnectionStringSettingsCollection _connectionStrings;
        public static System.Configuration.ConnectionStringSettingsCollection ConnectionStrings
        {
            get
            {
                if (null == _connectionStrings)
                {
#if NET9_0_OR_GREATER
                    _connectionStrings = new System.Configuration.ConnectionStringSettingsCollection();
                    try
                    {
                        var connectionStringsSection = Configuration.GetSection("connectionStrings");
                        if (connectionStringsSection != null && connectionStringsSection.Exists())
                        {
                            foreach (var child in connectionStringsSection.GetChildren())
                            {
                                if (!string.IsNullOrEmpty(child.Value))
                                {
                                    var connectionString = new System.Configuration.ConnectionStringSettings(
                                        child.Key, 
                                        child.Value, 
                                        "System.Data.SqlClient");
                                    _connectionStrings.Add(connectionString);
                                }
                            }
                            
                            // In .NET 9 mode, add EyeDB as an alias to DefaultConnection for backward compatibility
                            var defaultConnection = _connectionStrings["DefaultConnection"];
                            if (defaultConnection != null && _connectionStrings["EyeDB"] == null)
                            {
                                var eyeDbAlias = new System.Configuration.ConnectionStringSettings(
                                    "EyeDB", 
                                    defaultConnection.ConnectionString, 
                                    defaultConnection.ProviderName);
                                _connectionStrings.Add(eyeDbAlias);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Failed to load connection strings from appsettings.json: {ex.Message}", ex);
                    }
#else
                    _connectionStrings = System.Configuration.ConfigurationManager.ConnectionStrings;
#endif
                }

                return _connectionStrings;
            }
        }
        #endregion

        #region GetSection
        public static object GetSection(string sectionName)
        {
#if NET9_0_OR_GREATER
            var section = Configuration.GetSection(sectionName);
            if (!section.Exists())
            {
                throw new System.ArgumentException($"not able to find a section: '{sectionName}'");
            }
            return section;
#else
            var section = System.Configuration.ConfigurationManager.GetSection(sectionName);

            if (null == section)
            {
                throw new System.ArgumentException($"not able to find a section: '{sectionName}'");
            }

            return section;
#endif
        }

        public static Hashtable GetSectionAsHashtable(string sectionName)
        {
#if NET9_0_OR_GREATER
            var section = Configuration.GetSection(sectionName);
            if (!section.Exists())
            {
                throw new System.ArgumentException($"not able to find a section: '{sectionName}'");
            }
            
            var hashtable = new Hashtable();
            foreach (var child in section.GetChildren())
            {
                hashtable[child.Key] = child.Value;
            }
            return hashtable;
#else
            var sectionObject = System.Configuration.ConfigurationManager.GetSection(sectionName);

            if (null == sectionObject)
            {
                throw new System.ArgumentException($"not able to find a section: '{sectionName}'");
            }

            var section = sectionObject as Hashtable;

            return section;
#endif
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Gets a connection string by name with better error handling
        /// </summary>
        /// <param name="connectionName">The name of the connection string</param>
        /// <returns>The connection string value</returns>
        /// <exception cref="ArgumentException">Thrown when the connection string is not found</exception>
        public static string GetConnectionString(string connectionName)
        {
            if (string.IsNullOrEmpty(connectionName))
            {
                throw new ArgumentException("Connection name cannot be null or empty", nameof(connectionName));
            }

#if NET9_0_OR_GREATER
            // In .NET 9 mode, map EyeDB to DefaultConnection for compatibility
            if (string.Equals(connectionName, "EyeDB", StringComparison.OrdinalIgnoreCase))
            {
                connectionName = "DefaultConnection";
            }
#endif

            var connectionStringSettings = ConnectionStrings[connectionName];
            if (connectionStringSettings == null)
            {
                var availableConnections = string.Join(", ", ConnectionStrings.Cast<System.Configuration.ConnectionStringSettings>().Select(cs => cs.Name));
                throw new ArgumentException($"Connection string '{connectionName}' not found. Available connections: {availableConnections}");
            }

            if (string.IsNullOrEmpty(connectionStringSettings.ConnectionString))
            {
                throw new ArgumentException($"Connection string '{connectionName}' is empty or null");
            }

            return connectionStringSettings.ConnectionString;
        }
        #endregion

#if NET9_0_OR_GREATER
        /// <summary>
        /// Allows external configuration to be set (useful for dependency injection scenarios)
        /// </summary>
        /// <param name="configuration">The configuration instance to use</param>
        public static void SetConfiguration(IConfiguration configuration)
        {
            _configuration = configuration;
            // Clear cached values to force re-reading from new configuration
            _appSettings = null;
            _connectionStrings = null;
        }
#endif
    }
}
