using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using System;
using NLog;
using NLog.Config;
using NLog.Targets;
using Autofac;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }

    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Configure NLog
                var config = new LoggingConfiguration();

                // Add console target for local debugging
                var consoleTarget = new ConsoleTarget("console");

                // Set up rules
                config.AddRule(LogLevel.Debug, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                // Log startup message
                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Configuration setup logic
            Console.WriteLine("Configuration setup completed");
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            // Dependency injection setup logic
            var builder = new ContainerBuilder();

            // Register your dependencies here

            var container = builder.Build();

            // Set the dependency resolver
            app.UseAutofacMiddleware(container);

            Console.WriteLine("Dependency injection setup completed");
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            // Authentication setup logic

            // Configure OWIN authentication middleware here

            Console.WriteLine("Authentication setup completed");
        }
    }
}