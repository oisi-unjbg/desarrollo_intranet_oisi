using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.CORE.Filters;
using AKDEMIC.CORE.Options;
using DinkToPdf;
using DinkToPdf.Contracts;
using AKDEMIC.CORE.Extensions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.REPOSITORY.Factories;
using AutoMapper;
using AKDEMIC.TUTORING.Profiles;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.TUTORING.Services.Email.Models;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Features;
using AKDEMIC.CORE.Structs;
using Microsoft.Extensions.Hosting;
using System.Runtime.InteropServices;
using System.IO;
using Microsoft.IdentityModel.Logging;
using Microsoft.AspNetCore.Authentication.Cookies;
using AKDEMIC.CORE.Handlers;
using IdentityModel.Client;
using System.Net.Http;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;

namespace AKDEMIC.TUTORING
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

            #region Repositories / Services

            services.AddRepository();
            services.AddScopedServices();
            services.AddTransientServices();
            services.AddTransient<ITextSharpService, TextSharpService>();

            #endregion

            #region Logging

            //if (CurrentEnvironment.IsDevelopment())
            //{
            IdentityModelEventSource.ShowPII = true;
            //}

            #endregion

            var auth = services.AddAuthentication(options =>
            {
                if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
                {
                    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = /*OpenIdConnectDefaults.AuthenticationScheme*/"oidc";
                    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultForbidScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignOutScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                }
            });

            #region OpenIdConnect

            if (CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                auth.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.SlidingExpiration = true;
                    options.AccessDeniedPath = "/acceso-denegado";
                })
                .AddOpenIdConnect("oidc", options =>
                {
                    options.Authority = CORE.Helpers.GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment());
                
                    options.RequireHttpsMetadata = false;
                    options.AuthenticationMethod = OpenIdConnectRedirectBehavior.RedirectGet;
                
                    options.ClientId = "tutoring";
                    options.ClientSecret = "secret";
                    options.ResponseType = OpenIdConnectResponseType.Code;
                
                    options.Scope.Clear();
                    options.Scope.Add("openid");
                    options.Scope.Add("profile");
                    options.Scope.Add("roles");

                    // keeps id_token smaller
                    options.SaveTokens = true;
                    options.GetClaimsFromUserInfoEndpoint = true;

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

            #region Mapper
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);
            #endregion

            #region Other

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            services.Configure<FormOptions>(x => x.ValueCountLimit = 20480);

            #endregion

            #region Application Services

            // Add application services.

            services.RemoveCollection<IHtmlGenerator, DefaultHtmlGenerator>();
            services.AddHttpContextAccessor();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            if (!ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    options.AccessDeniedPath = "/acceso-denegado";
                    options.LoginPath = "/login";
                    options.Cookie.Name = "DEGXAUTH";
                });
            }

            services.ConfigureNonBreakingSameSiteCookies();

            Action<MvcOptions> setupAction = (options) =>
            {
            };


            services.AddResponseCaching();
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddSignalR();
            services.AddRazorPages().AddMvcOptions(setupAction);



            services.Configure<AppCustomSettings>(Configuration.GetSection(ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value]));


            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            services.AddApplicationServices();

            //services.AddMvc(setupAction).AddSessionStateTempDataProvider();
            //services.AddRazorPages();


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
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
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

            //app.UseHttpsRedirection();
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
            app.UseResponseCaching();
            //app.UseSession();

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
        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }
    }
}
