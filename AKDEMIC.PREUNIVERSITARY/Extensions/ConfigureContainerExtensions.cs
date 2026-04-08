using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using Microsoft.Extensions.Hosting;

namespace AKDEMIC.PREUNIVERSITARY.Extensions
{
    public static class ConfigureContainerExtensions
    {
        public static void AddDbContext(this IServiceCollection serviceCollection,
            IWebHostEnvironment environment, IConfiguration configuration,
            string dataConnectionString = null, string authConnectionString = null)
        {
            serviceCollection.AddDbContext<AkdemicContext>(options =>
            {
                if (environment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }

                options.UseSqlServer(dataConnectionString ?? GetDataConnectionStringFromConfig(configuration));
            });

            serviceCollection.AddIdentity<ApplicationUser, ApplicationRole>(options =>
                {
                    options.Password.RequireDigit = false;
                    options.Password.RequiredLength = 5;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                })
                .AddEntityFrameworkStores<AkdemicContext>()
                .AddDefaultTokenProviders();
        }

        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddTransient<ITermService, TermService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IRoleService, RoleService>();
        }

        private static string GetDataConnectionStringFromConfig(IConfiguration configuration)
        {
            //return new DatabaseConfiguration().GetDataConnectionString();

            switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
            {
                case ConstantHelpers.DATABASES.MYSQL:
                    return configuration.GetConnectionString("MySqlDefaultConnection");
                case ConstantHelpers.DATABASES.SQL:
                    return configuration.GetConnectionString("SqlDefaultConnection");
                default:
                    return string.Empty;
            }
        }
    }
}
