using System;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AKDEMIC.PREUNIVERSITARY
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
                  .UseStartup<Startup>();

        //    public static IWebHost BuildWebHost(string[] args) =>
        //WebHost.CreateDefaultBuilder(args)
        //    .UseStartup<Startup>()
        //    .Build();
    }
}
