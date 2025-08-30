using System;
using Microsoft.Extensions.DependencyInjection;
using Csla.Configuration;
using Csla;
using Audit.Version5.Services;

namespace Audit.Version5
{
    /// <summary>
    /// Extension methods for configuring CSLA services and Manual DI in dependency injection container
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds CSLA services and configures manual dependency injection for AuditEvent objects
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddAuditEventServices(this IServiceCollection services)
        {
            // Add CSLA services
            services.AddCsla(options =>
            {
                // Configure data portal to use dependency injection
                options.DataPortal(dp =>
                {
                    // Basic DataPortal configuration
                });

                // Configure security
                options.Security(s =>
                {
                    // Basic security configuration
                });
            });

            // Register Manual DI Services
            services.AddScoped<IAuditEventDataService, AuditEventDataService>();
            services.AddScoped<IAuditEventAgentDataService, AuditEventAgentDataService>();
            services.AddScoped<IAuditEventEntityDataService, AuditEventEntityDataService>();
            services.AddScoped<IAuditEventAgentListDataService, AuditEventAgentListDataService>();
            services.AddScoped<IAuditEventEntityListDataService, AuditEventEntityListDataService>();
            services.AddScoped<IAuditEventCommandService, AuditEventCommandService>();

            return services;
        }

        /// <summary>
        /// Adds AuditEvent services with manual DI without CSLA configuration (use when CSLA is already configured)
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddAuditEventManualDI(this IServiceCollection services)
        {
            // Register only the Manual DI Services
            services.AddScoped<IAuditEventDataService, AuditEventDataService>();
            services.AddScoped<IAuditEventAgentDataService, AuditEventAgentDataService>();
            services.AddScoped<IAuditEventEntityDataService, AuditEventEntityDataService>();
            services.AddScoped<IAuditEventAgentListDataService, AuditEventAgentListDataService>();
            services.AddScoped<IAuditEventEntityListDataService, AuditEventEntityListDataService>();
            services.AddScoped<IAuditEventCommandService, AuditEventCommandService>();

            return services;
        }

        /// <summary>
        /// Initializes the service locator with the service provider
        /// Call this in your application startup after building the service provider
        /// </summary>
        /// <param name="serviceProvider">The built service provider</param>
        public static void InitializeAuditEventServiceLocator(this IServiceProvider serviceProvider)
        {
            AuditEventServiceLocator.Initialize(serviceProvider);
        }
    }
}
