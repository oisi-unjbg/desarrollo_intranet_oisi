using System;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AKDEMIC.ECONOMICMANAGEMENT
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IWebHost buildWebHost = BuildWebHost(args);

            if (ConstantHelpers.Seeder.Enabled)
            {
                using (IServiceScope scope = buildWebHost.Services.CreateScope())
                {
                    IServiceProvider serviceProvider = scope.ServiceProvider;

                    try
                    {
                        AkdemicContext apiContext = serviceProvider.GetRequiredService<AkdemicContext>();
                        UserManager<ApplicationUser> userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                        RoleManager<ApplicationRole> roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                        ILogger<DbInitializer> logger = serviceProvider.GetRequiredService<ILogger<DbInitializer>>();

                        apiContext.Database.EnsureCreated();
                        DbInitializer.Initializer(apiContext, userManager, roleManager, logger).Wait();
                    }
                    catch (Exception e)
                    {
                        ILogger<Program> logger = serviceProvider.GetRequiredService<ILogger<Program>>();

                        logger.LogCritical(e, "An error occurred while seeding the database.");
                        throw new Exception("An error occurred while seeding the database.", e);
                        //Environment.Exit(0);
                    }
                }
            }

            buildWebHost.Run();
        }

        //public static IWebHostBuilder CreateWebHostBuilder(string[] args, IConfiguration config) =>
        //     WebHost.CreateDefaultBuilder(args)
        //         .UseConfiguration(config)
        //         .UseStartup<Startup>();

        public static IWebHost BuildWebHost(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
            .UseStartup<Startup>()
            .Build();
    }
}
