using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.ComputerManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.ComputerManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.ComputerManagement.Implementations;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.COMPUTERSMANAGEMENT
{
    public static class ConfigureContainerExtensions
    {
        public static void AddDbContext(this IServiceCollection serviceCollection, IConfiguration configuration,
            string dataConnectionString = null, string authConnectionString = null)
        {
            serviceCollection.AddDbContext<AkdemicContext>(options =>
            {
                /*if (CurrentEnvironment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }*/

                switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(dataConnectionString ?? GetDataConnectionStringFromConfig(configuration), new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]), mySqlOptions => mySqlOptions.EnableRetryOnFailure());

                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        options.UseSqlServer(dataConnectionString ?? GetDataConnectionStringFromConfig(configuration), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());

                        break;
                }
            });

            serviceCollection.AddIdentity<ApplicationUser, ApplicationRole>(setup =>
            {
                setup.Password.RequireDigit = false;
                setup.Password.RequiredLength = 5;
                setup.Password.RequireLowercase = false;
                setup.Password.RequireNonAlphanumeric = false;
                setup.Password.RequireUppercase = false;
            })
                .AddEntityFrameworkStores<AkdemicContext>()
                .AddDefaultTokenProviders();
        }
        public static void AddRepository(this IServiceCollection serviceCollection)
        {
            // Base
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // DocumentaryProcedure
            serviceCollection.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            serviceCollection.AddScoped(typeof(IUserDependencyRepository), typeof(UserDependencyRepository));

            //ComputersManagement
            serviceCollection.AddScoped(typeof(IComputerRepository), typeof(ComputerRepository));
            serviceCollection.AddScoped(typeof(IComputerStateRepository), typeof(ComputerStateRepository));
            serviceCollection.AddScoped(typeof(IComputerTypeRepository), typeof(ComputerTypeRepository));
            serviceCollection.AddScoped(typeof(IEquipmentTypeRepository), typeof(EquipmentTypeRepository));
            serviceCollection.AddScoped(typeof(IEquipmentRepository), typeof(EquipmentRepository));
            serviceCollection.AddScoped(typeof(ISoftwareRepository), typeof(SoftwareRepository));
            serviceCollection.AddScoped(typeof(ISoftwareTypeRepository), typeof(SoftwareTypeRepository));
            serviceCollection.AddScoped(typeof(ISoftwareSubTypeRepository), typeof(SoftwareSubTypeRepository));
            serviceCollection.AddScoped(typeof(IHardwareRepository), typeof(HardwareRepository));
            serviceCollection.AddScoped(typeof(IHardwareTypeRepository), typeof(HardwareTypeRepository));
            serviceCollection.AddScoped(typeof(IComputerSupplierRepository), typeof(ComputerSupplierRepository));
            serviceCollection.AddScoped(typeof(IComputerConditionFileRepository), typeof(ComputerConditionFileRepository));

            //EconomicManagement
            serviceCollection.AddScoped(typeof(IClassifierRepository), typeof(ClassifierRepository));
            serviceCollection.AddScoped(typeof(IConceptRepository), typeof(ConceptRepository));

            //Generals
            serviceCollection.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            serviceCollection.AddScoped(typeof(ITermRepository), typeof(TermRepository));


        }
        public static void AddTransientServices(this IServiceCollection serviceCollection)
        {
            //DocumentaryProcedure
            serviceCollection.AddTransient<IDependencyService, DependencyService>();
            serviceCollection.AddTransient<IUserDependencyService, UserDependencyService>();

            //ComputersManagement
            serviceCollection.AddTransient<IComputerService, ComputerService>();
            serviceCollection.AddTransient<IComputerStateService, ComputerStateService>();
            serviceCollection.AddTransient<IComputerTypeService, ComputerTypeService>();
            serviceCollection.AddTransient<IEquipmentTypeService, EquipmentTypeService>();
            serviceCollection.AddTransient<IEquipmentService, EquipmentService>();
            serviceCollection.AddTransient<IHardwareService, HardwareService>();
            serviceCollection.AddTransient<IHardwareTypeService, HardwareTypeService>();
            serviceCollection.AddTransient<ISoftwareService, SoftwareService>();
            serviceCollection.AddTransient<ISoftwareTypeService, SoftwareTypeService>();
            serviceCollection.AddTransient<ISoftwareSubTypeService, SoftwareSubTypeService>();
            serviceCollection.AddTransient<IComputerSupplierService, ComputerSupplierService>();
            serviceCollection.AddTransient<IComputerConditionFileService, ComputerConditionFileService>();

            //EconomicManagement
            serviceCollection.AddTransient<IClassifierService, ClassifierService>();
            serviceCollection.AddTransient<IConceptService, ConceptService>();

            //Generals
            serviceCollection.AddTransient<IUserService, UserService>();
            serviceCollection.AddTransient<ITermService, TermService>();
        }

        private static string GetDataConnectionStringFromConfig(IConfiguration configuration)
        {
            //return new DatabaseConfiguration().GetDataConnectionString();

            switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
            {
                case ConstantHelpers.DATABASES.MYSQL:
                default:
                    return configuration.GetConnectionString("MySqlDefaultConnection");
                case ConstantHelpers.DATABASES.SQL:
                    return configuration.GetConnectionString("SqlDefaultConnection");
            }
        }
    }
}
