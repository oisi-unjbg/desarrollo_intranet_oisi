using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.IdentityModel.Logging;
using AKDEMIC.CORE.Options;
using Microsoft.AspNetCore.Http.Features;
using AKDEMIC.CORE.Filters;
using DinkToPdf.Contracts;
using DinkToPdf;
using AKDEMIC.CORE.Extensions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.REPOSITORY.Factories;
using AutoMapper;
using AKDEMIC.INSTITUTIONALWELFARE.Profiles;
using AKDEMIC.INSTITUTIONALWELFARE.Hubs;
using Microsoft.Extensions.Hosting;
using System.Runtime.InteropServices;
using System.IO;
using Microsoft.AspNetCore.Authentication.Cookies;
using AKDEMIC.CORE.Structs;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace AKDEMIC.INSTITUTIONALWELFARE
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
                        options.UseMySql(Configuration.GetConnectionString("MySqlDefaultConnection"), new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]), mySqlOptions => mySqlOptions.EnableRetryOnFailure());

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
                IdentityModelEventSource.ShowPII = true;
            }

            #endregion

            #region OpenIdConnect

            if (CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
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

                        options.ClientId = "institutionalwelfare";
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

            #region Mapper
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);
            #endregion


            #region Repositories / Services          
            services.AddRepository();
            services.AddTransientServices();
            services.AddMemoryCache();
            #endregion

            // Add application services.
            services.RemoveCollection<IHtmlGenerator, Microsoft.AspNetCore.Mvc.ViewFeatures.DefaultHtmlGenerator>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IHtmlGenerator, CustomHtmlGenerator>();
            services.AddTransient<IDataTablesService, DataTablesService>();
            services.AddTransient<ISelect2Service, Select2Service>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddScoped<IViewRenderService, ViewRenderService>();
            services.AddTransient<ITextSharpService, TextSharpService>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();


            if (!ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    options.AccessDeniedPath = "/acceso-denegado";
                    options.LoginPath = "/login";
                    options.Cookie.Name = "INTXAUTH";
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
            }

            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddRazorPages().AddMvcOptions(setupAction);
            services.Configure<AppCustomSettings>(Configuration.GetSection(ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]));

            services.AddSignalR();
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            services.AddSession(opts =>
            {
                opts.Cookie.IsEssential = true; // make the session cookie Essential
            });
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
            // Install the dependencies packages for HTML to PDF conversion in Linux
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(CORE.Helpers.ConstantHelpers.AzureEnvironment.AZURE_ENVIRONMENT_VARIABLE)))
                CORE.Helpers.GeneralHelpers.ExecuteBashShellScript(Path.Combine(env.ContentRootPath, CORE.Helpers.ConstantHelpers.AzureEnvironment.AZURE_SHELL_SCRIPT_PATH));

            app.UseCookiePolicy();

            app.UseStaticFiles();
            app.UseRouting();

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

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapHub<AkdemicHub>(ConstantHelpers.HUBS.AKDEMIC.CLIENT_PROXY.URL);
            });
        }

        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }
    }
}
