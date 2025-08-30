using System;
using Microsoft.Extensions.DependencyInjection;

namespace Audit.Version5.Services
{
    /// <summary>
    /// Static service locator for manual dependency injection in business objects.
    /// This provides a clean way to access services without passing dependencies through method parameters.
    /// </summary>
    public static class AuditEventServiceLocator
    {
        private static IServiceProvider _serviceProvider;
        private static readonly object _lock = new object();

        /// <summary>
        /// Initializes the service locator with a service provider
        /// </summary>
        /// <param name="serviceProvider">The service provider to use</param>
        public static void Initialize(IServiceProvider serviceProvider)
        {
            lock (_lock)
            {
                _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            }
        }

        /// <summary>
        /// Gets a service of the specified type
        /// </summary>
        /// <typeparam name="T">The type of service to get</typeparam>
        /// <returns>The service instance</returns>
        public static T GetService<T>()
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException(
                    "ServiceLocator not initialized. Call Initialize() first with a configured IServiceProvider.");
            }

            return _serviceProvider.GetRequiredService<T>();
        }

        /// <summary>
        /// Gets a service of the specified type, or null if not found
        /// </summary>
        /// <typeparam name="T">The type of service to get</typeparam>
        /// <returns>The service instance or null</returns>
        public static T GetOptionalService<T>()
        {
            if (_serviceProvider == null)
            {
                return default(T);
            }

            return _serviceProvider.GetService<T>();
        }

        /// <summary>
        /// Checks if the service locator is initialized
        /// </summary>
        public static bool IsInitialized => _serviceProvider != null;

        /// <summary>
        /// Resets the service locator (useful for testing)
        /// </summary>
        public static void Reset()
        {
            lock (_lock)
            {
                _serviceProvider = null;
            }
        }

        #region Convenience Methods for Audit Services

        /// <summary>
        /// Gets the AuditEvent data service
        /// </summary>
        public static IAuditEventDataService AuditEventService => GetService<IAuditEventDataService>();

        /// <summary>
        /// Gets the AuditEventAgent data service
        /// </summary>
        public static IAuditEventAgentDataService AuditEventAgentService => GetService<IAuditEventAgentDataService>();

        /// <summary>
        /// Gets the AuditEventEntity data service
        /// </summary>
        public static IAuditEventEntityDataService AuditEventEntityService => GetService<IAuditEventEntityDataService>();

        /// <summary>
        /// Gets the AuditEventAgentList data service
        /// </summary>
        public static IAuditEventAgentListDataService AuditEventAgentListService => GetService<IAuditEventAgentListDataService>();

        /// <summary>
        /// Gets the AuditEventEntityList data service
        /// </summary>
        public static IAuditEventEntityListDataService AuditEventEntityListService => GetService<IAuditEventEntityListDataService>();

        /// <summary>
        /// Gets the AuditEvent command service
        /// </summary>
        public static IAuditEventCommandService CommandService => GetService<IAuditEventCommandService>();

        #endregion
    }
}
