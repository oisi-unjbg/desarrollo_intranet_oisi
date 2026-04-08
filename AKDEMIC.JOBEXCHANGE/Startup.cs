using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Filters;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Hubs;
using AKDEMIC.JOBEXCHANGE.Services.Email.Models;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Factories;
using DinkToPdf;
using DinkToPdf.Contracts;
using IdentityModel.Client;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE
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
                switch (AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case AKDEMIC.CORE.Helpers.ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(Configuration.GetConnectionString("MySqlDefaultConnection"), new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]), mySqlOptions => mySqlOptions.EnableRetryOnFailure());

                        break;
                    case AKDEMIC.CORE.Helpers.ConstantHelpers.DATABASES.SQL:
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
                //setup.User.RequireUniqueEmail = true;
            })
                .AddEntityFrameworkStores<AkdemicContext>()
                .AddDefaultTokenProviders();

            #endregion

            #region Logging
            IdentityModelEventSource.ShowPII = true;
            #endregion

            #region Other
            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            services.Configure<FormOptions>(x => x.ValueCountLimit = 20480);
            #endregion


            services.Configure<EmailConfig>(Configuration.GetSection("Email"));





            #region Repositories/Services
            // Add application services.
            services.AddRepository();
            services.AddTransientServices();
            services.AddMemoryCache();

            services.AddTransient<IDataTablesService, DataTablesService>();
            services.AddTransient<ISelect2Service, Select2Service>();
            services.AddTransient<IRandomPasswordService, RandomPasswordService>();
            #endregion

            #region Application Services

            services.AddTransient<IEmailSender, CORE.Services.EmailSender>();
            services.AddTransient<Services.Email.IEmailSender, Services.Email.EmailSender>();
            services.AddScoped<IViewRenderService, ViewRenderService>();

            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();

            services.AddHttpContextAccessor();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();


            if (!CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    //options.AccessDeniedPath = "/acceso-denegado";
                    options.LoginPath = "/login";
                    options.Cookie.Name = "BOLSAXAUTH";
                });
            }

            var auth = services.AddAuthentication(options =>
            {
                if (AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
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

            if (AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                //services.AddHttpClient<CookieEventHandler>();
                services.AddSingleton<IDiscoveryCache>(r =>
                {
                    var factory = r.GetRequiredService<IHttpClientFactory>();
                    return new DiscoveryCache(GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment()), () => factory.CreateClient());
                });

                auth.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    //options.ExpireTimeSpan = new TimeSpan(0, 0, 5);
                    options.SlidingExpiration = true;
                    options.AccessDeniedPath = "/acceso-denegado";
                })
                .AddOpenIdConnect(/*OpenIdConnectDefaults.AuthenticationScheme*/"oidc", options =>
                {
                    options.Authority = GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment());
                    options.RequireHttpsMetadata = false;
                    options.AuthenticationMethod = OpenIdConnectRedirectBehavior.RedirectGet;

                    options.ClientId = "jobexchange";
                    options.ClientSecret = "secret";
                    options.ResponseType = OpenIdConnectResponseType.Code;

                    options.Scope.Clear();
                    options.Scope.Add("openid");
                    options.Scope.Add("profile");
                    options.Scope.Add("roles");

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

                services.AddAccessTokenManagement();
            }

            #endregion


            services.ConfigureNonBreakingSameSiteCookies();

            Action<MvcOptions> setupAction = (options) => { };

            if (!CurrentEnvironment.IsDevelopment())
            {
                setupAction = (options) =>
                {
                    options.Filters.Add(new ErrorHandlerAttribute());
                };
            }

            services.AddResponseCaching();
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddRazorPages().AddMvcOptions(setupAction);


            if (AKDEMIC.CORE.Helpers.ConstantHelpers.GENERAL.ExternalAuthentication.LINKEDIN)
            {
                auth
                    .AddLinkedIn(linkedinOptions =>
                    {
                        IConfigurationSection linkedinAuthNSection =
                        Configuration.GetSection("Authentication:Linkedin");

                        linkedinOptions.ClientId = linkedinAuthNSection["ClientId"];
                        linkedinOptions.ClientSecret = linkedinAuthNSection["ClientSecret"];
                    });

            }

            services.AddSignalR(o =>
            {
                o.EnableDetailedErrors = true;
            });
            services.AddDistributedMemoryCache(); // Adds a default in-memory implementation of IDistributedCache
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));            
            services.AddSession(opts =>
            {
                opts.Cookie.IsEssential = true; // make the session cookie Essential
            });
            #endregion


            //services.AddControllers().AddNewtonsoftJson(options =>
            //  options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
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

            app.UseCookiePolicy();
            app.UseStaticFiles();
            app.UseRouting();

            if (CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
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

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                name: "areaRoute",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapHub<AkdemicHub>(AKDEMIC.CORE.Helpers.ConstantHelpers.HUBS.AKDEMIC.CLIENT_PROXY.URL);
            });
        }
        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }
    }
}
