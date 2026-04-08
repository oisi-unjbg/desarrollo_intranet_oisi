using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;

namespace AKDEMIC.VISITMANAGEMENT
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //IWebHost buildWebHost = BuildWebHost(args);
            //BuildWebHost(args).Run();

            CreateWebHostBuilder(args).Build().Run();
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
