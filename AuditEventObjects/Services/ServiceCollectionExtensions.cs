using Microsoft.Extensions.DependencyInjection;

namespace Audit.Version5.Services
{
    /// <summary>
    /// Extension methods for registering AuditEvent services with dependency injection
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds all AuditEvent services to the dependency injection container
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <returns>The service collection for method chaining</returns>
        public static IServiceCollection AddAuditEventServices(this IServiceCollection services)
        {
            // Register data services
            services.AddTransient<IAuditEventDataService, AuditEventDataService>();
            services.AddTransient<IAuditEventAgentDataService, AuditEventAgentDataService>();
            services.AddTransient<IAuditEventEntityDataService, AuditEventEntityDataService>();
            services.AddTransient<IAuditEventAgentListDataService, AuditEventAgentListDataService>();
            services.AddTransient<IAuditEventEntityListDataService, AuditEventEntityListDataService>();
            services.AddTransient<IAuditEventCommandService, AuditEventCommandService>();

            return services;
        }
    }
}