using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AKDEMIC.ENTITIES.Models.Generals;
using DinkToPdf.Contracts;
using DinkToPdf;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AKDEMIC.ECONOMICMANAGEMENT.Services.Sunat;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.REPOSITORY.Factories;
using AKDEMIC.CORE.Options;
using Microsoft.AspNetCore.Http.Features;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using AKDEMIC.ECONOMICMANAGEMENT.Services.VisaNet;
using AKDEMIC.ECONOMICMANAGEMENT.Services.Email.Models;
using AKDEMIC.CORE.Structs;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using AKDEMIC.CORE.Filters;
using System.Runtime.InteropServices;
using System.IO;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using AKDEMIC.CORE.Extensions;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Logging;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using System.Collections.Generic;
using IdentityModel.Client;
using System.Net.Http;

namespace AKDEMIC.ECONOMICMANAGEMENT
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
                        //options.UseSqlServer(Configuration.GetConnectionString("MySqlDefaultConnection"), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());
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
                IdentityModelEventSource.ShowPII = true;
            }

            #endregion

            #region OpenIdConnect

            if (CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.AddSingleton<IDiscoveryCache>(r =>
                {
                    var factory = r.GetRequiredService<IHttpClientFactory>();
                    return new DiscoveryCache(CORE.Helpers.GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment()), () => factory.CreateClient());
                });

                services.AddAuthentication(options =>
                {
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = "oidc";
                    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultForbidScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignOutScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                })
                    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                    {
                        options.SlidingExpiration = true;
                        options.AccessDeniedPath = "/acceso-denegado";
                    })
                    .AddOpenIdConnect("oidc", options =>
                    {
                        options.Authority = CORE.Helpers.GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment());

                        options.RequireHttpsMetadata = false;
                        options.AuthenticationMethod = OpenIdConnectRedirectBehavior.RedirectGet;

                        options.ClientId = "economicmanagement";
                        options.ClientSecret = "secret";
                        options.ResponseType = OpenIdConnectResponseType.Code;

                        options.Scope.Clear();
                        options.Scope.Add("openid");
                        options.Scope.Add("profile");
                        options.Scope.Add("roles");

                        // keeps id_token smaller
                        options.GetClaimsFromUserInfoEndpoint = true;
                        options.SaveTokens = true;

                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            NameClaimType = ClaimTypes.Name,
                            RoleClaimType = ClaimTypes.Role,
                        };

                        options.RemoteAuthenticationTimeout = TimeSpan.FromHours(1);
                        options.Events.OnRemoteFailure = RemoteAuthFail;
                    });

                // add automatic token management
                services.AddAccessTokenManagement();
            }
            #endregion OpenIdConnect

            #region Other

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            services.Configure<FormOptions>(x => x.ValueCountLimit = 20480);

            #endregion

            #region Repositories / Services

            services.AddRepository();
            services.AddScopedServices();
            services.AddTransientServices();

            #endregion

            #region Application Services

            // Add application services.
            services.AddApplicationServices();

            services.AddHttpContextAccessor();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            if (!CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    options.LoginPath = "/login";
                    options.Cookie.Name = "ECONOMICXAUTH";
                    options.AccessDeniedPath = "/acceso-denegado";
                });
            }

            services.ConfigureNonBreakingSameSiteCookies();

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

            services.AddSignalR();
            services.AddRazorPages().AddMvcOptions(setupAction);
            services.Configure<AppCustomSettings>(Configuration.GetSection(ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]));
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            services.AddTransient<ITextSharpService, TextSharpService>();

            services.AddDistributedMemoryCache(); // Adds a default in-memory implementation of IDistributedCache
            services.AddSession(opts =>
            {
                opts.Cookie.IsEssential = true; // make the session cookie Essential
            });
            #endregion
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline. 
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //if (env.IsDevelopment())
            //{
            app.UseDeveloperExceptionPage();
            app.UseDatabaseErrorPage();
            //}
            //else
            //{
            //    app.UseStatusCodePagesWithReExecute("/error/{0}");
            //    app.UseExceptionHandler("/error/500");
            //}

            // Install the dependencies packages for HTML to PDF conversion in Linux
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(CORE.Helpers.ConstantHelpers.AzureEnvironment.AZURE_ENVIRONMENT_VARIABLE)))
                CORE.Helpers.GeneralHelpers.ExecuteBashShellScript(Path.Combine(env.ContentRootPath, CORE.Helpers.ConstantHelpers.AzureEnvironment.AZURE_SHELL_SCRIPT_PATH));

            //var cultureInfo = new CultureInfo("en-US");
            //OPCION 1
            //CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            //CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
            //OPCION 2
            //app.UseRequestLocalization(new RequestLocalizationOptions
            //{
            //    DefaultRequestCulture = new RequestCulture(cultureInfo),
            //    SupportedCultures = new List<CultureInfo>
            //    {
            //        cultureInfo,
            //    },
            //    SupportedUICultures = new List<CultureInfo>
            //    {
            //        cultureInfo,
            //    }
            //});

            app.UseCookiePolicy();
            app.UseStaticFiles();
            app.UseRouting();

            //app.UseCors("OidCorsPolicy");
            if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                var forwardOptions = new ForwardedHeadersOptions
                {
                    ForwardedHeaders = ForwardedHeaders.All,
                    //RequireHeaderSymmetry = fale
                };
                forwardOptions.KnownNetworks.Clear();
                forwardOptions.KnownProxies.Clear();
                app.UseForwardedHeaders(forwardOptions);
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            app.UseResponseCaching();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

                //endpoints.MapHub<AkdemicHub>(ConstantHelpers.HUBS.AKDEMIC.CLIENT_PROXY.URL);
                endpoints.MapHub<Hubs.ProgressHub>("/hubs/progress");
            });
        }

        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }
    }
}
