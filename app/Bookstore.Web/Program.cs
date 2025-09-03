
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using WebMarkupMin.AspNetCore8;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using NLog.Extensions.Logging;
using WebOptimizer;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources from web.config
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add connection string from web.config
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews();

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Configure MVC options if needed
                    })
                    .AddNewtonsoftJson(options => {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Add client validation
                builder.Services.AddRazorPages().AddViewOptions(options => {
                    options.HtmlHelperOptions.ClientValidationEnabled =
                        bool.Parse(builder.Configuration["ClientValidationEnabled"] ?? "true");
                });

                // Add environment settings
                var environment = builder.Configuration["Environment"] ?? "Development";
                var authService = builder.Configuration["Services/Authentication"] ?? "local";
                var dbService = builder.Configuration["Services/Database"] ?? "local";
                var fileService = builder.Configuration["Services/FileService"] ?? "local";
                var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();

                // Add NLog if it was used in the original application
                if (loggingService == "nlog")
                {
                    builder.Logging.AddNLog();
                }

                // Add bundling and minification
                builder.Services.AddWebOptimizer();

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                // Configure error handling
                app.UseExceptionHandler(errorApp => {
                    errorApp.Run(async context => {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        logger.LogError(exception, "Unhandled exception");

                        await context.Response.WriteAsync("An error occurred. Please try again later.");
                    });
                });

                app.UseHttpsRedirection();
                app.UseStaticFiles();
                app.UseWebOptimizer();
                app.UseWebMarkupMin();

                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                // Configure routes
                app.UseEndpoints(endpoints => {
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }