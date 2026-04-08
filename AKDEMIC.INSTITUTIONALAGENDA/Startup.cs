using System;
using AKDEMIC.CORE.Filters;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALAGENDA.Services.DynamicMenu;
using AKDEMIC.INSTITUTIONALAGENDA.Helpers;
using AKDEMIC.REPOSITORY.Factories;
using AKDEMIC.REPOSITORY.Repositories.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Hosting;
using DinkToPdf.Contracts;
using DinkToPdf;

namespace AKDEMIC.INSTITUTIONALAGENDA
{
    public class Startup
    {
        private IWebHostEnvironment CurrentEnvironment { get; set; }

        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            Configuration = configuration;
            CurrentEnvironment = env;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            #region Database

            // Add application services.
            services.AddDbContext<AkdemicContext>(options =>
            {
                /*if (CurrentEnvironment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }*/

                switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(Configuration.GetConnectionString("MySqlDefaultConnection"),
                            new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]),
                            mySqlOptions => mySqlOptions.EnableRetryOnFailure());

                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        options.UseSqlServer(Configuration.GetConnectionString("SqlDefaultConnection"), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());

                        break;
                }
            });

            services.AddIdentity<ApplicationUser, ApplicationRole>(setup =>
            {
                setup.Password.RequireDigit = false;
                setup.Password.RequiredLength = 5;
                setup.Password.RequireLowercase = false;
                setup.Password.RequireNonAlphanumeric = false;
                setup.Password.RequireUppercase = false;
            })
                .AddEntityFrameworkStores<AkdemicContext>()
                .AddDefaultTokenProviders();

            #endregion 

            #region Logging

            if (CurrentEnvironment.IsDevelopment())
            {
                //IdentityModelEventSource.ShowPII = true;
            }

            #endregion

            #region Other

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));

            #endregion

            #region Repositories/Services

            // General
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            services.AddTransient<ITermService, TermService>();

            // Teacher Management
            services.AddScoped(typeof(ITeacherDedicationRepository), typeof(TeacherDedicationRepository));
            services.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            services.AddTransient<ITermService, TermService>();
            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            services.AddTransient<ITeacherService, TeacherService>();
            services.AddTransient<ITeacherDedicationService, TeacherDedicationService>();

            // Enrollment
            services.AddScoped(typeof(IPostulantRepository), typeof(PostulantRepository));
            services.AddTransient<IPostulantService, PostulantService>();

            #endregion

            #region Application Services
            // Add application services.
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IDynamicMenuService, DynamicMenuService>();

            services.ConfigureApplicationCookie(options => {
                options.LoginPath = "/admin/account/login";
                options.Cookie.Name = "INDXAUTH";
            });

            Action<MvcOptions> setupAction = (options) => { };

            if (!CurrentEnvironment.IsDevelopment())
            {
                setupAction = (options) =>
                {
                    options.Filters.Add(new ErrorHandlerAttribute());
                };
                services.AddControllersWithViews();
            }
            else
            {
                services.AddControllersWithViews().AddRazorRuntimeCompilation();
            }

            services.Configure<KestrelServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            services.AddRazorPages().AddMvcOptions(setupAction);
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            #endregion
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                //app.UseBrowserLink();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseStatusCodePagesWithReExecute("/error/{0}");
                app.UseExceptionHandler("/error/500");
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
