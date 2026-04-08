// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Filters;
using AKDEMIC.CORE.Handlers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Hubs;
using AKDEMIC.LAURASSIA.Services.BigBlueButton;
using AKDEMIC.LAURASSIA.Services.ProctorU;
using AKDEMIC.LAURASSIA.Services.Teams;
using AKDEMIC.LAURASSIA.Services.Turnitin;
using AKDEMIC.LAURASSIA.Services.WebEx;
using AKDEMIC.LAURASSIA.Services.WebEx.Models;
using AKDEMIC.LAURASSIA.Services.Zoom;
using AKDEMIC.LAURASSIA.Services.Zoom.Models;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Server.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Server.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Implementations;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using IdentityModel.Client;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace AKDEMIC.LAURASSIA
{
    public class Startup
    {
        private IWebHostEnvironment CurrentEnvironment { get; set; }
        public IConfiguration Configuration { get; }
        private bool HasSSO { get; set; }
        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            Configuration = configuration;
            CurrentEnvironment = env;
            HasSSO = env.IsDevelopment() ? false : ConstantHelpers.Authentication.SingleSignOn.Authorities.ContainsKey(CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value);
        }
        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            #region Database

            services.AddDbContext<AkdemicContext>(options =>
            {
                switch (ConstantHelpers.GENERAL.DATABASES.DATABASE)
                {
                    case ConstantHelpers.DATABASES.MYSQL:
                        options.UseMySql(ConstantHelpers.Connections.Get(CurrentEnvironment.IsDevelopment()),
                            new MySqlServerVersion(ConstantHelpers.DATABASES.VERSIONS.MYSQL.VALUES[ConstantHelpers.DATABASES.VERSIONS.MYSQL.V8021]),
                            mySqlOptions => mySqlOptions.EnableRetryOnFailure());
                        break;
                    case ConstantHelpers.DATABASES.SQL:
                        options.UseSqlServer(ConstantHelpers.Connections.Get(CurrentEnvironment.IsDevelopment()), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());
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

            var auth = services.AddAuthentication(options =>
            {
                if (HasSSO)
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

            if (HasSSO)
            {
                services.AddTransient<CookieEventHandler>();
                services.AddSingleton<IDiscoveryCache>(r =>
                {
                    var factory = r.GetRequiredService<IHttpClientFactory>();
                    return new DiscoveryCache(GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment()), () => factory.CreateClient());
                });
                //services.AddSingleton<LogoutSessionManager>();

                auth.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.SlidingExpiration = true;
                    options.AccessDeniedPath = "/acceso-denegado";

                })
                .AddOpenIdConnect(/*OpenIdConnectDefaults.AuthenticationScheme*/"oidc", options =>
                {
                    options.Authority = GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment());

                    options.RequireHttpsMetadata = false;
                    options.AuthenticationMethod = OpenIdConnectRedirectBehavior.RedirectGet;

                    options.ClientId = "laurassia";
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

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            //services.Configure<EmailConfig>(Configuration.GetSection("Email"));
            services.Configure<ZoomCredentials>(Configuration.GetSection("ZoomCredentials"));
            services.Configure<WebExCredentials>(Configuration.GetSection("WebExCredentials"));

            #region repository

            //// Add application services.
            services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            services.AddTransient<IUserService, UserService>();
            services.AddScoped(typeof(ICourseSyllabusRepository), typeof(CourseSyllabusRepository));
            services.AddTransient<ICourseSyllabusService, CourseSyllabusService>();
            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            services.AddTransient<ITermService, TermService>();
            services.AddScoped(typeof(ICourseRepository), typeof(CourseRepository));
            services.AddTransient<ICourseService, CourseService>();
            services.AddScoped(typeof(ISectionRepository), typeof(SectionRepository));
            services.AddTransient<ISectionService, SectionService>();
            services.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            services.AddTransient<IFacultyService, FacultyService>();
            services.AddScoped(typeof(IDirectedCourseRepository), typeof(DirectedCourseRepository));
            services.AddTransient<IDirectedCourseService, DirectedCourseService>();
            services.AddScoped(typeof(ITeacherSectionRepository), typeof(TeacherSectionRepository));
            services.AddTransient<ITeacherSectionService, TeacherSectionService>();
            services.AddScoped(typeof(IAcademicYearCourseRepository), typeof(AcademicYearCourseRepository));
            services.AddTransient<IAcademicYearCourseService, AcademicYearCourseService>();
            services.AddScoped(typeof(IEvaluationRepository), typeof(EvaluationRepository));
            services.AddTransient<IEvaluationService, EvaluationService>();
            services.AddScoped(typeof(IAcademicYearCoursePreRequisiteRepository), typeof(AcademicYearCoursePreRequisiteRepository));
            services.AddTransient<IAcademicYearCoursePreRequisiteService, AcademicYearCoursePreRequisiteService>();
            services.AddScoped(typeof(ICourseUnitRepository), typeof(CourseUnitRepository));
            services.AddTransient<ICourseUnitService, CourseUnitService>();
            services.AddScoped(typeof(ICourseTermRepository), typeof(CourseTermRepository));
            services.AddTransient<ICourseTermService, CourseTermService>();
            services.AddScoped(typeof(ICourseSyllabusTeacherRepository), typeof(CourseSyllabusTeacherRepository));
            services.AddTransient<ICourseSyllabusTeacherService, CourseSyllabusTeacherService>();
            services.AddScoped(typeof(ICourseSyllabusWeekRepository), typeof(CourseSyllabusWeekRepository));
            services.AddTransient<ICourseSyllabusWeekService, CourseSyllabusWeekService>();
            services.AddScoped(typeof(IAcademicProgramRepository), typeof(AcademicProgramRepository));
            services.AddTransient<IAcademicProgramService, AcademicProgramService>(); ;
            services.AddScoped(typeof(ISyllabusTeacherRepository), typeof(SyllabusTeacherRepository));
            services.AddTransient<ISyllabusTeacherService, SyllabusTeacherService>();
            services.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            services.AddTransient<ICareerService, CareerService>();
            services.AddScoped(typeof(ICourseComponentRepository), typeof(CourseComponentRepository));
            services.AddTransient<ICourseComponentService, CourseComponentService>();
            services.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            services.AddTransient<ITeacherService, TeacherService>();
            services.AddScoped(typeof(IClassScheduleRepository), typeof(ClassScheduleRepository));
            services.AddTransient<IClassScheduleService, ClassScheduleService>();
            services.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            services.AddTransient<IConfigurationService, ConfigurationService>();
            services.AddTransient<ITemporalGradeService, TemporalGradeService>();
            services.AddScoped(typeof(ITemporalGradeRepository), typeof(TemporalGradeRepository));
            services.AddTransient<IGradeService, GradeService>();
            services.AddScoped(typeof(IGradeRepository), typeof(GradeRepository));
            services.AddTransient<IGradeRegistrationService, GradeRegistrationService>();
            services.AddScoped(typeof(IGradeRegistrationRepository), typeof(GradeRegistrationRepository));
            services.AddTransient<IConfigurationService, ConfigurationService>();
            services.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            services.AddTransient<IGeneralLinkService, GeneralLinkService>();
            services.AddScoped(typeof(IGeneralLinkRepository), typeof(GeneralLinkRepository));
            services.AddTransient<IStudentSectionService, StudentSectionService>();
            services.AddScoped(typeof(IStudentSectionRepository), typeof(StudentSectionRepository));

            #endregion repository

            services.AddTransient<CORE.Services.IEmailSender, CORE.Services.EmailSender>();
            services.AddTransient<Services.Email.IEmailSender, Services.Email.EmailSender>();
            services.AddTransient<ISmsService, SmsService>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IWebExService, WebExService>();
            services.AddTransient<IZoomService, ZoomService>();
            services.AddTransient<ITeamService, TeamService>();
            services.AddTransient<IProctorUService, ProctorUService>();
            services.AddTransient<ITurnitinService, TurnitinService>();
            services.AddTransient<IBigBlueButtonService, BigBlueButtonService>();
            services.AddHttpContextAccessor();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            services.AddScoped<IViewRenderService, ViewRenderService>();
            services.AddScoped<ISelect2Service, Select2Service>();
            services.AddScoped<IDataTablesService, DataTablesService>();




            if (!HasSSO)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    options.AccessDeniedPath = "/acceso-denegado";
                    options.LoginPath = "/login";
                    options.Cookie.Name = "LAUXAUTH";
                });
            }

            services.ConfigureNonBreakingSameSiteCookies();

            services.AddCors(options =>
            {
                //options.AddDefaultPolicy(policy =>
                //    policy.SetIsOriginAllowed(_ => true)
                //    .AllowAnyMethod()
                //    .AllowAnyHeader()
                //    .AllowCredentials());

                options.AddPolicy("Google",
                    policy =>
                    {
                        policy.WithOrigins("https://apis.google.com/", "https://accounts.google.com/")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();

                        //policy.SetIsOriginAllowed(_ => true)
                        //.AllowAnyMethod()
                        //.AllowAnyHeader()
                        //.AllowCredentials();
                    });
            });

            Action<MvcOptions> setupAction = (options) => { };

            if (!CurrentEnvironment.IsDevelopment())
            {
                setupAction = (options) =>
                {
                    options.Filters.Add(new ErrorHandlerAttribute());
                };
            }

            services.AddMvc(setupAction)
               .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix, opts => { opts.ResourcesPath = "Resources"; })
                .AddDataAnnotationsLocalization(options =>
                        options.DataAnnotationLocalizerProvider = (type, factory) =>
                        {
                            return factory.Create(typeof(SharedResource));
                        })
                .AddNewtonsoftJson(options =>
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                );
            services.AddSignalR(o =>
            {
                o.EnableDetailedErrors = true;
            });

            services.Configure<RequestLocalizationOptions>(opts =>
            {
                var supportedCultures = new List<CultureInfo> {
                        new CultureInfo("es"),
                        new CultureInfo("en"),
                        new CultureInfo("pt")
                };

                opts.DefaultRequestCulture = new RequestCulture(culture: "es", uiCulture: "es");
                opts.SupportedCultures = supportedCultures;
                opts.SupportedUICultures = supportedCultures;
                opts.RequestCultureProviders = new List<IRequestCultureProvider>
                {
                    new QueryStringRequestCultureProvider(),
                    new CookieRequestCultureProvider()
                };

            });
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseWebSockets();
            app.UseDefaultFiles();
            app.UseFileServer();

            var options = app.ApplicationServices.GetService<IOptions<RequestLocalizationOptions>>();
            app.UseRequestLocalization(options.Value);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseStatusCodePagesWithReExecute("/error/{0}");
                app.UseExceptionHandler("/Home/Error");
            }

            IdentityModelEventSource.ShowPII = true;

            // Install the dependencies packages for HTML to PDF conversion in Linux
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(ConstantHelpers.AzureEnvironment.AZURE_ENVIRONMENT_VARIABLE)))
                GeneralHelpers.ExecuteBashShellScript(Path.Combine(env.ContentRootPath, ConstantHelpers.AzureEnvironment.AZURE_SHELL_SCRIPT_PATH));

            app.UseCookiePolicy();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors();

            if (HasSSO)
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
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapHub<LaurassiaHub>("/hubs/laurassia");
            });
        }

        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }
    }
}
