// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Factories;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Implementations;
using AKDEMIC.REPOSITORY.Repositories.InstitutionalWelfare.Interfaces;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Implementations;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace AKDEMIC.CAFETERIA.Extensions
{
    public static class ConfigureServiceExtensions
    {
        public static void AddRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        }

        public static void AddScopedServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IUnitMeasurementRepository), typeof(UnitMeasurementRepository));
            services.AddScoped(typeof(IPurchaseOrderRepository), typeof(PurchaseOrderRepository));
            services.AddScoped(typeof(ISupplyOrderRepository), typeof(SupplyOrderRepository));
            services.AddScoped(typeof(IPurchaseOrderDetailRepository), typeof(PurchaseOrderDetailRepository));
            services.AddScoped(typeof(ISupplyOrderDetailRepository), typeof(SupplyOrderDetailRepository));
            services.AddScoped(typeof(IMenuPlateRepository), typeof(MenuPlateRepository));
            services.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            services.AddScoped(typeof(ICafeteriaStockRepository), typeof(CafeteriaStockRepository));
            services.AddScoped(typeof(IProviderSupplyRepository), typeof(ProviderSupplyRepository));
            services.AddScoped(typeof(ISupplyPackageRepository), typeof(SupplyPackageRepository));
            services.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            services.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            services.AddScoped(typeof(IDepartmentRepository), typeof(DepartmentRepository));
            services.AddScoped(typeof(IProvinceRepository), typeof(ProvinceRepository));
            services.AddScoped(typeof(IDistrictRepository), typeof(DistrictRepository));
            services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            services.AddScoped(typeof(IProviderRepository), typeof(ProviderRepository));
            services.AddScoped(typeof(ISupplyRepository), typeof(SupplyRepository));
            services.AddScoped(typeof(IKardexRepository), typeof(KardexRepository));
            
            services.AddScoped(typeof(ICafeteriaDayRepository), typeof(CafeteriaDayRepository));

            services.AddScoped(typeof(ICafeteriaStudentManagmentRepository), typeof(CafeteriaStudentManagmentRepository));
            services.AddScoped(typeof(ICafeteriaWeekRepository), typeof(CafeteriaWeekRepository));
            services.AddScoped(typeof(ICafeteriaTermRepository), typeof(CafeteriaTermRepository));
            services.AddScoped(typeof(ICafeteriaAssistanceRepository), typeof(CafeteriaAssistanceRepository));
            services.AddScoped(typeof(ICafeteriaDayRepository), typeof(CafeteriaDayRepository));

            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));

            //INSTITUTIONAL WELFARE

            services.AddScoped(typeof(IInstitutionalRecordCategorizationByStudentRepository), typeof(InstitutionalRecordCategorizationByStudentRepository));
        }

        public static void AddTransientServices(this IServiceCollection services)
        {
            //CAFETERIA            
            services.AddTransient<IUnitMeasurementService, UnitMeasurementService>();
            services.AddTransient<IPurchaseOrderService, PurchaseOrderService>();
            services.AddTransient<ISupplyOrderService, SupplyOrderService>();
            services.AddTransient<IPurchaseOrderDetailService, PurchaseOrderDetailService>();
            services.AddTransient<ISupplyOrderDetailService, SupplyOrderDetailService>();
            services.AddTransient<IMenuPlateService, MenuPlateService>();
            services.AddTransient<IAcademicProgramService, AcademicProgramService>();
            services.AddTransient<ICafeteriaStockService, CafeteriaStockService>();
            services.AddTransient<IProviderSupplyService, ProviderSupplyService>();
            services.AddTransient<ISupplyPackageService, SupplyPackageService>();

            services.AddTransient<ICafeteriaStudentManagmentService, CafeteriaStudentManagmentService>();
            services.AddTransient<ICafeteriaWeekService, CafeteriaWeekService>();
            services.AddTransient<ICafeteriaTermService, CafeteriaTermService>();
            services.AddTransient<ICafeteriaDayService, CafeteriaDayService>();
            services.AddTransient<ICafeteriaAssistanceService, CafeteriaAssistanceService>();

            //GENERALS
            services.AddTransient<IStudentService, StudentService>();
            services.AddTransient<ICareerService, CareerService>();
            services.AddTransient<IDepartmentService, DepartmentService>();
            services.AddTransient<IProvinceService, ProvinceService>();
            services.AddTransient<IDistrictService, DistrictService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IProviderService, ProviderService>();
            services.AddTransient<ISupplyService, SupplyService>();
            services.AddTransient<IKardexService, KardexService>(); 
            services.AddTransient<ICafeteriaDayService, CafeteriaDayService>();

            services.AddTransient<ITermService, TermService>();

            //INSTITUTIONALWELFARE

            services.AddTransient<IInstitutionalRecordCategorizationByStudentService, InstitutionalRecordCategorizationByStudentService>();
        }

        public static void AddApplicationServices(this IServiceCollection services)
        {
            // Add application services.
            services.RemoveCollection<IHtmlGenerator, DefaultHtmlGenerator>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IHtmlGenerator, CustomHtmlGenerator>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddScoped<IViewRenderService, ViewRenderService>();
            services.AddTransient<IDataTablesService, DataTablesService>();
            services.AddTransient<ISelect2Service, Select2Service>();
        }
    }
}
