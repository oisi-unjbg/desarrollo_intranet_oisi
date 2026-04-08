using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AKDEMIC.SERVER.Services;
using OpenIddict.Abstractions;
using Microsoft.IdentityModel.Logging;
using AKDEMIC.SERVER.Helpers;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Filters;
using Microsoft.Extensions.Hosting;
using System.Threading.Tasks;
using IdentityServer4.Configuration;
using AKDEMIC.ENTITIES.Models.Generals;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using AKDEMIC.REPOSITORY.Factories;
using IdentityModel;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using System.Text;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Implementations;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Implementations;
using AKDEMIC.SERVER.Models;
using System.Collections.Generic;
using System.Linq;
using AKDEMIC.REPOSITORY.Repositories.Server.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Server.Implementations;
using AKDEMIC.SERVICE.Services.Server.Implementations;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using AKDEMIC.CORE.Options;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;

namespace AKDEMIC.SERVER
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

        public void ConfigureServices(IServiceCollection services)
        {
            #region Database
            //switch (CORE.Helpers.ConstantHelpers.GENERAL.DATABASES.DATABASE)
            //{
            //    case CORE.Helpers.ConstantHelpers.DATABASES.MYSQL:
            //        services.AddDbContext(Configuration, Configuration.GetConnectionString("MySqlDefaultConnection"));

            //        break;
            //    case CORE.Helpers.ConstantHelpers.DATABASES.SQL:
            //        //services.AddDbContext(Configuration, Configuration.GetConnectionString("SqlDefaultConnection"));
            //        services.AddDbContext(Configuration, Configuration.GetConnectionString("MySqlDefaultConnection"));
            //        break;
            //}

            services.AddDbContext<AkdemicContext>(options =>
            {
                switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(Configuration.GetConnectionString("MySqlDefaultConnection"),
                            new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021])
                            , mySqlOptions => mySqlOptions.EnableRetryOnFailure());
                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        options.UseSqlServer(Configuration.GetConnectionString("SqlDefaultConnection"));//, sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());
                        break;
                }
            });

            //services.AddDefaultIdentity<ApplicationUser>()
            //  .AddEntityFrameworkStores<AkdemicContext>();

            //services.AddIdentity<ApplicationUser, ApplicationRole>()
            //  .AddEntityFrameworkStores<AkdemicContext>()
            //  .AddDefaultTokenProviders();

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
                IdentityModelEventSource.ShowPII = true;
            #endregion

            #region Repositories/Services
            // Add application services.
            services.AddRepository();
            services.AddTransientServices();
            //services.AddMemoryCache();

            // Add application services.
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            #endregion

            //#region OpenIdDict Config

            var builder = services.AddIdentityServer(options =>
            {
                options.Events.RaiseErrorEvents = true;
                options.Events.RaiseInformationEvents = true;
                options.Events.RaiseFailureEvents = true;
                options.Events.RaiseSuccessEvents = true;
                options.UserInteraction.LoginUrl = "/login";
                options.UserInteraction.LogoutUrl = "/logout";
                options.Authentication = new AuthenticationOptions
                {
                    CookieLifetime = TimeSpan.FromHours(10),
                    CookieSlidingExpiration = true,
                };
            })
             .AddInMemoryIdentityResources(Config.GetIdentityResources)
             .AddInMemoryClients(Config.Clients(CurrentEnvironment.IsDevelopment()))
             .AddAspNetIdentity<ApplicationUser>()
             .AddProfileService<ProfileService>();

            //if (CurrentEnvironment.IsDevelopment()) 
            builder.AddDeveloperSigningCredential();
            //else builder.AddSigningCredential(GetCert());           

            //#endregion

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            services.Configure<ReCaptchaCredentials>(Configuration.GetSection("ReCaptchaCredentials"));

            services.AddTransient<IDataTablesService, DataTablesService>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<ISelect2Service, Select2Service>();
            services.AddTransient(typeof(IGoogleReCaptchaService), typeof(GoogleReCaptchaService));

            services.AddScoped(typeof(IGeneralLinkRepository), typeof(GeneralLinkRepository));
            services.AddTransient<IGeneralLinkService, GeneralLinkService>();

            services.AddScoped(typeof(IGeneralLinkRoleRepository), typeof(GeneralLinkRoleRepository));
            services.AddTransient<IGeneralLinkRoleService, GeneralLinkRoleService>();

            services.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            services.AddTransient<IRoleService, RoleService>();

            services.AddScoped(typeof(ISectorRepository), typeof(SectorRepository));
            services.AddTransient<ISectorService, SectorService>();

            services.AddScoped(typeof(IEconomicActivityRepository), typeof(EconomicActivityRepository));
            services.AddTransient<IEconomicActivityService, EconomicActivityService>();

            services.AddScoped(typeof(ICompanyTypeRepository), typeof(CompanyTypeRepository));
            services.AddTransient<ICompanyTypeService, CompanyTypeService>();

            services.AddScoped(typeof(ICompanySizeRepository), typeof(CompanySizeRepository));
            services.AddTransient<ICompanySizeService, CompanySizeService>();

            services.AddScoped(typeof(ICompanyRepository), typeof(CompanyRepository));
            services.AddTransient<ICompanyService, CompanyService>();

            services.AddHttpContextAccessor();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/login";
            });

            var auth = services.AddAuthentication();

            if (ConstantHelpers.GENERAL.ExternalAuthentication.GOOGLE)
            {
                var auths = Configuration.GetSection("GoogleCredentials").GetSection("AuthConfigs").Get<List<GoogleCredential>>();
                var credential = auths.Where(x => x.Institution == GeneralHelpers.GetInstitutionAbbreviation().ToLower()).FirstOrDefault();

                if (credential != null)
                {
                    auth
                        .AddGoogle(options =>
                        {
                            options.ClientId = credential.ClientId;
                            options.ClientSecret = credential.ClientSecret;
                        });
                }

            }

            auth.AddJwtBearer();

            Action<MvcOptions> setupAction = (options) => { };
            if (!CurrentEnvironment.IsDevelopment())
            {
                setupAction = (options) =>
                {
                    options.Filters.Add(new ErrorHandlerAttribute());
                };
            }
            services.AddMvc(setupAction);

            if (CurrentEnvironment.IsDevelopment()) services.AddControllersWithViews().AddRazorRuntimeCompilation();
            else services.AddControllersWithViews();

            //services.AddCors(options =>
            //    options.AddPolicy("OidCorsPolicy", builder =>
            //    {
            //        builder
            //        .WithOrigins(
            //               CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet, CurrentEnvironment.IsDevelopment()),
            //               CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Enrollment, CurrentEnvironment.IsDevelopment())
            //            )
            //        .AllowCredentials()
            //        //.AllowAnyOrigin()
            //        .AllowAnyMethod()
            //        .AllowAnyHeader();
            //    })
            //    );
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //if (env.IsDevelopment())
            //{
            //app.UseBrowserLink();
            app.UseDeveloperExceptionPage();
            app.UseDatabaseErrorPage();
            //}
            //else
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //}

            //app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            //app.UseCors("OidCorsPolicy");

            var forwardOptions = new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.All,
                //RequireHeaderSymmetry = fale
            };
            forwardOptions.KnownNetworks.Clear();
            forwardOptions.KnownProxies.Clear();
            app.UseForwardedHeaders(forwardOptions);

            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            app.UseAuthentication();
            app.UseAuthorization();


            app.UseIdentityServer();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }

        private X509Certificate2 GetCert()
        {
            //// Linux App Service puts keys configured in the App Service in this directory
            //// I have checked - the key is correctly placed here
            //var bytes = System.IO.File.ReadAllBytes("/var/ssl/private/XYZTHUMBPRINTXYZ.p12");
            //return new X509Certificate2(bytes);

            ////Grab key for signing JWT signature
            ////In prod, we'd get this from the certificate store or similar
            return new X509Certificate2("cert.pfx", "secret");
        }
    }
}
