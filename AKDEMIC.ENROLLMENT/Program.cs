using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENROLLMENT.Helpers;
using Microsoft.Extensions.Hosting;

namespace AKDEMIC.ENROLLMENT
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var buildWebHost = CreateWebHostBuilder(args).Build();

            if (ConstantHelpers.Seeder.Enabled)
            {
                using (var scope = buildWebHost.Services.CreateScope())
                {
                    var serviceProvider = scope.ServiceProvider;

                    try
                    {
                        var apiContext = serviceProvider.GetRequiredService<AkdemicContext>();
                        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                        var logger = serviceProvider.GetRequiredService<ILogger<DbInitializer>>();

                        apiContext.Database.EnsureCreated();
                        DbInitializer.Initializer(apiContext, userManager, roleManager, logger).Wait();
                    }
                    catch (Exception e)
                    {
                        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

                        logger.LogCritical(e, "An error occurred while seeding the database.");
                        throw new Exception("An error occurred while seeding the database.", e);
                        //Environment.Exit(0);
                    }
                }
            }

            buildWebHost.Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                config.AddJsonFile("settings.json", optional: true, reloadOnChange: true);
                config.AddEnvironmentVariables();

                if (args != null)
                {
                    config.AddCommandLine(args);
                }
            })
              .UseStartup<Startup>();
    }
}
