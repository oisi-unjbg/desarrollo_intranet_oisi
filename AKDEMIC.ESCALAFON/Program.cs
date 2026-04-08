using System;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ESCALAFON.Helpers;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace AKDEMIC.ESCALAFON
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)

                // custom config file
                .AddJsonFile("settings.json", optional: false, reloadOnChange: true)
                .Build();

            var buildWebHost = CreateWebHostBuilder(args,configuration).Build();

            buildWebHost.Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args, IConfiguration config) =>
            WebHost.CreateDefaultBuilder(args)
                .UseConfiguration(config)
                .UseStartup<Startup>();
    }
}
