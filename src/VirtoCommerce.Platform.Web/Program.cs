// using System.Collections.Generic;
// using System.Linq;
// using System.Reflection;
// using System.IO;
// using Hangfire;
// using Microsoft.AspNetCore.Hosting;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Extensions.Configuration.AzureAppConfiguration;
// using Microsoft.Extensions.Hosting;
// using Microsoft.Extensions.Logging;
// using VirtoCommerce.Platform.Core.Common;
// using VirtoCommerce.Platform.Web.Extensions;
// using Microsoft.AspNetCore.Builder;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.AspNetCore.Cors.Infrastructure;

// namespace VirtoCommerce.Platform.Web
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             CreateHostBuilder(args).Build().Run();
//         }

//         public static IHostBuilder CreateHostBuilder(string[] args) =>
//            Host.CreateDefaultBuilder(args)
//             .ConfigureLogging((_, logging) =>
//             {
//                 logging.ClearProviders();
//             })
//             .ConfigureWebHostDefaults(webBuilder =>
//             {
//                 webBuilder.UseStartup<Startup>();
//                 webBuilder.ConfigureKestrel((_, options) => { options.Limits.MaxRequestBodySize = null; });

//                 webBuilder.ConfigureAppConfiguration((context, configurationBuilder) =>
//                 {
//                     var configuration = configurationBuilder.Build();

//                     // Load configuration from Azure App Configuration
//                     // Azure App Configuration will be loaded last i.e. it will override any existing sections
//                     // configuration loads all keys that have no label and keys that have label based on the environment (Development, Production etc.)
//                     if (configuration.TryGetAzureAppConfigurationConnectionString(out var connectionString))
//                     {
//                         configurationBuilder.AddAzureAppConfiguration(options =>
//                         {
//                             options
//                             .Connect(connectionString)
//                             .Select(KeyFilter.Any)
//                             .Select(KeyFilter.Any, context.HostingEnvironment.EnvironmentName)
//                             .ConfigureRefresh(refreshOptions =>
//                             {
//                                 // Reload all configuration values if the "Sentinel" key value is modified
//                                 refreshOptions.Register("Sentinel", refreshAll: true);
//                             });
//                         });
//                     }
//                 });

//             })
//             .ConfigureServices((hostingContext, services) =>
//             {
//                  services.AddCors(options =>
//                       {
//                           options.AddPolicy("AllowFrontend", builder =>
//                           {
//                               builder.WithOrigins(
//                                   "http://localhost:3000",
//                                   "http://localhost:3001",
//                                   "http://localhost:5001",
//                                   "http://localhost:5002",
//                                   "http://localhost:5003",
//                                   "http://localhost:5004",
//                                   "http://localhost:5005"
//                               )
//                               .AllowAnyHeader()
//                               .AllowAnyMethod()
//                               .AllowCredentials();
//                           });
//                       });

//                 //Conditionally use the hangFire server for this app instance to have possibility to disable processing background jobs
//                 if (hostingContext.Configuration.GetValue("VirtoCommerce:Hangfire:UseHangfireServer", true))
//                 {
//                     // Add & start hangfire server immediately.
//                     // We do this there after all services initialize, to have dependencies in hangfire tasks correctly resolved.
//                     // Hangfire uses the ASP.NET HostedServices to host job background processing tasks.
//                     // According to the official documentation https://docs.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-3.1&tabs=visual-studio#ihostedservice-interface,
//                     // in order to change running hosted services after the app's pipeline, we need to place AddHangfireServer here instead of Startup.
//                     services.AddHangfireServer(options =>
//                     {
//                         var queues = hostingContext.Configuration.GetSection("VirtoCommerce:Hangfire:Queues").Get<List<string>>();
//                         if (!queues.IsNullOrEmpty())
//                         {
//                             queues.Add("default");
//                             options.Queues = queues.Select(x => x.ToLower()).Distinct().ToArray();
//                         }

//                         var workerCount = hostingContext.Configuration.GetValue<int?>("VirtoCommerce:Hangfire:WorkerCount", null);
//                         if (workerCount != null)
//                         {
//                             options.WorkerCount = workerCount.Value;
//                         }
//                     });
//                 }
//             });
//     }
// }


using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;
using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VirtoCommerce.Platform.Core.Common;
using VirtoCommerce.Platform.Web.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Cors.Infrastructure;
using System; // 👈 make sure this is here

namespace VirtoCommerce.Platform.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // ✅ Fixed path for module loading (use real app_data path)
AppDomain.CurrentDomain.AssemblyResolve += (sender, eventArgs) =>
{
    var assemblyName = new AssemblyName(eventArgs.Name).Name + ".dll";
    var baseDir = AppContext.BaseDirectory;

    // 🔧 Go up to root if we're in /bin/Debug/net8.0
    var rootDir = Directory.GetParent(baseDir)?.Parent?.Parent?.Parent?.FullName ?? baseDir;
    var modulesPath = Path.Combine(rootDir, "app_data", "modules");

    if (!Directory.Exists(modulesPath))
    {
        Console.WriteLine($"⚠️ Modules path not found: {modulesPath}");
        return null;
    }

    var foundAssembly = Directory.GetFiles(modulesPath, assemblyName, SearchOption.AllDirectories)
                                 .FirstOrDefault();

    if (foundAssembly != null && File.Exists(foundAssembly))
    {
        Console.WriteLine($"[AssemblyResolve] Loading missing assembly: {foundAssembly}");
        return Assembly.LoadFrom(foundAssembly);
    }

    return null;
};

            // 🚀 Run Virto platform as usual
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
           Host.CreateDefaultBuilder(args)
            .ConfigureLogging((_, logging) =>
            {
                logging.ClearProviders();
            })
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
                webBuilder.ConfigureKestrel((_, options) => { options.Limits.MaxRequestBodySize = null; });

                webBuilder.ConfigureAppConfiguration((context, configurationBuilder) =>
                {
                    var configuration = configurationBuilder.Build();

                    // Load configuration from Azure App Configuration
                    if (configuration.TryGetAzureAppConfigurationConnectionString(out var connectionString))
                    {
                        configurationBuilder.AddAzureAppConfiguration(options =>
                        {
                            options
                            .Connect(connectionString)
                            .Select(KeyFilter.Any)
                            .Select(KeyFilter.Any, context.HostingEnvironment.EnvironmentName)
                            .ConfigureRefresh(refreshOptions =>
                            {
                                refreshOptions.Register("Sentinel", refreshAll: true);
                            });
                        });
                    }
                });
            })
            .ConfigureServices((hostingContext, services) =>
            {
                services.AddCors(options =>
                {
                    options.AddPolicy("AllowFrontend", builder =>
                    {
                        builder.WithOrigins(
                            "http://localhost:3000",
                            "http://localhost:3001",
                            "http://localhost:5001",
                            "http://localhost:5002",
                            "http://localhost:5003",
                            "http://localhost:5004",
                            "http://localhost:5005"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                    });
                });

                // Conditionally use the HangFire server
                if (hostingContext.Configuration.GetValue("VirtoCommerce:Hangfire:UseHangfireServer", true))
                {
                    services.AddHangfireServer(options =>
                    {
                        var queues = hostingContext.Configuration.GetSection("VirtoCommerce:Hangfire:Queues").Get<List<string>>();
                        if (!queues.IsNullOrEmpty())
                        {
                            queues.Add("default");
                            options.Queues = queues.Select(x => x.ToLower()).Distinct().ToArray();
                        }

                        var workerCount = hostingContext.Configuration.GetValue<int?>("VirtoCommerce:Hangfire:WorkerCount", null);
                        if (workerCount != null)
                        {
                            options.WorkerCount = workerCount.Value;
                        }
                    });
                }
            });
    }
}