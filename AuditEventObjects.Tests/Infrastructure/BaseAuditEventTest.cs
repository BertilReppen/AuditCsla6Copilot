using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Csla.Configuration;
using Audit.Version5;
using Audit.Version5.Services;

namespace AuditEventObjects.Tests
{
    /// <summary>
    /// Base test class that provides common test infrastructure for AuditEventObjects tests.
    /// Sets up dependency injection container and CSLA configuration.
    /// </summary>
    [TestFixture]
    public abstract class BaseAuditEventTest
    {
        protected IServiceProvider ServiceProvider { get; private set; }
        protected IHost Host { get; private set; }

        [OneTimeSetUp]
        public virtual void OneTimeSetUp()
        {
            // Build the host with dependency injection
            Host = CreateHost();
            ServiceProvider = Host.Services;

            // Initialize the AuditEventServiceLocator with the service provider
            AuditEventServiceLocator.Initialize(ServiceProvider);
        }

        [OneTimeTearDown]
        public virtual void OneTimeTearDown()
        {
            Host?.Dispose();
        }

        [SetUp]
        public virtual void SetUp()
        {
            // Setup for each test - can be overridden in derived classes
        }

        [TearDown]
        public virtual void TearDown()
        {
            // Cleanup for each test - can be overridden in derived classes
        }

        /// <summary>
        /// Creates and configures the host for dependency injection
        /// </summary>
        protected virtual IHost CreateHost()
        {
            return Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(Array.Empty<string>())
                .ConfigureServices(ConfigureServices)
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                    logging.SetMinimumLevel(LogLevel.Warning); // Reduce noise during testing
                })
                .Build();
        }

        /// <summary>
        /// Configures services for the test host
        /// </summary>
        protected virtual void ConfigureServices(IServiceCollection services)
        {
            // Add CSLA services with basic configuration
            services.AddCsla();

            // Add AuditEvent services - use explicit namespace to avoid ambiguity
            services.AddAuditEventServices();

            // Add any additional test-specific services
            ConfigureTestServices(services);
        }

        /// <summary>
        /// Override this method to add test-specific services
        /// </summary>
        protected virtual void ConfigureTestServices(IServiceCollection services)
        {
            // Override in derived test classes to add specific services
        }

        /// <summary>
        /// Gets a service from the dependency injection container
        /// </summary>
        protected T GetService<T>() => ServiceProvider.GetRequiredService<T>();

        /// <summary>
        /// Gets a service from the dependency injection container or null if not registered
        /// </summary>
        protected T GetOptionalService<T>() => ServiceProvider.GetService<T>();
    }
}