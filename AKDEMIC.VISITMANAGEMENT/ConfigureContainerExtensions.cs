using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.VisitManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.VisitManagement.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.VisitManagement.Implementations;
using AKDEMIC.SERVICE.Services.VisitManagement.Interfaces;
using AKDEMIC.VISITMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.VISITMANAGEMENT
{
    public static class ConfigureContainerExtensions
    {
        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            // General
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            serviceCollection.AddScoped(typeof(IVisitRepository), typeof(VisitRepository));
            serviceCollection.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(IVisitInformationRepository), typeof(VisitInformationRepository));
            serviceCollection.AddScoped(typeof(IExternalUserRepository), typeof(ExternalUserRepository));

        }

        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IVisitService, VisitService>();
            serviceCollection.AddTransient<IDependencyService, DependencyService>();
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<IVisitInformationService, VisitInformationService>();
            serviceCollection.AddTransient<IExternalUserService, ExternalUserService>();
        }

        private static string GetDataConnectionStringFromConfig()
        {
            //return new DatabaseConfiguration().GetDataConnectionString();

            switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
            {
                case ConstantHelpers.DATABASES.MYSQL:
                    return "MySqlDefaultConnection";
                case ConstantHelpers.DATABASES.SQL:
                    return "SqlDefaultConnection";
                default:
                    return string.Empty;
            }
        }
    }
}
