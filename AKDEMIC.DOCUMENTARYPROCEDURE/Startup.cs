using System;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Filters;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Hubs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using AKDEMIC.REPOSITORY.Factories;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.DocumentaryProcedure.Implementations;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Implementations;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using System.Runtime.InteropServices;
using System.IO;
using AKDEMIC.REPOSITORY.Repositories.VisaNet.Interfaces;
using AKDEMIC.SERVICE.Services.VisaNet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.VisaNet.Implementations;
using AKDEMIC.SERVICE.Services.VisaNet.Implementations;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Threading.Tasks;
using Microsoft.AspNetCore.HttpOverrides;
using AKDEMIC.REPOSITORY.Repositories.Server.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Server.Implementations;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Implementations;
using AKDEMIC.PDF.Services.AcademicRecordGenerator;
using AKDEMIC.PDF.Services.CompleteCurriculumGenerator;
using AKDEMIC.PDF.Services.ReportCardGenerator;
using AKDEMIC.PDF.Services.CertificateOfStudiesGenerator;
using AKDEMIC.PDF.Services.CertificateMeritOrderGenerator;
using AKDEMIC.CORE.Handlers;
using IdentityModel.Client;
using System.Net.Http;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Degree.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Degree.Implementations;
using AKDEMIC.SERVICE.Services.Degree.Implementations;
using AKDEMIC.PDF.Services.CertificateGenerator;

namespace AKDEMIC.DOCUMENTARYPROCEDURE
{
    public class Startup
    {
        //private IHostingEnvironment CurrentEnvironment { get; set; }
        private IWebHostEnvironment CurrentEnvironment { get; set; }

        public Startup(/*IHostingEnvironment env*/ IWebHostEnvironment env, IConfiguration configuration)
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

            if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.AddHttpClient<CookieEventHandler>();
                //services.AddSingleton<LogoutSessionManager>();
                //services.AddSingleton<IdentityModel.Client.IDiscoveryCache>();
                services.AddSingleton<IDiscoveryCache>(r =>
                {
                    var factory = r.GetRequiredService<IHttpClientFactory>();
                    return new DiscoveryCache(CORE.Helpers.GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment()), () => factory.CreateClient());
                });

                auth.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.SlidingExpiration = true;
                    options.AccessDeniedPath = "/acceso-denegado";
                })
                .AddOpenIdConnect(/*OpenIdConnectDefaults.AuthenticationScheme*/"oidc", options =>
                {
                    options.Authority = CORE.Helpers.GeneralHelpers.GetAuthority(CurrentEnvironment.IsDevelopment());

                    options.RequireHttpsMetadata = false;
                    options.AuthenticationMethod = OpenIdConnectRedirectBehavior.RedirectGet;

                    options.ClientId = "documentaryprocedure";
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

            #endregion OpenIdConnect

            #region Other

            services.Configure<CloudStorageCredentials>(Configuration.GetSection("AzureStorageCredentials"));
            services.Configure<FormOptions>(x => x.ValueCountLimit = 20480);

            #endregion

            #region Repositories / Services

            // General
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddScoped(typeof(ICareerRepository), typeof(CareerRepository));
            services.AddTransient<ICareerService, CareerService>();

            services.AddScoped(typeof(IUserRoleRepository), typeof(UserRoleRepository));
            services.AddTransient<IUserRoleService, UserRoleService>();

            services.AddScoped(typeof(ICampusRepository), typeof(CampusRepository));
            services.AddTransient<ICampusService, CampusService>();

            services.AddScoped(typeof(IRecordHistoryRepository), typeof(RecordHistoryRepository));
            services.AddTransient<IRecordHistoryService, RecordHistoryService>();

            services.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            services.AddTransient<IStudentService, StudentService>();

            services.AddScoped(typeof(ITermRepository), typeof(TermRepository));
            services.AddTransient<ITermService, TermService>();

            services.AddScoped(typeof(IUserNotificationRepository), typeof(UserNotificationRepository));
            services.AddTransient<IUserNotificationService, UserNotificationService>();

            services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
            services.AddTransient<IUserService, UserService>();


            services.AddScoped(typeof(IConfigurationRepository), typeof(ConfigurationRepository));
            services.AddTransient<IConfigurationService, ConfigurationService>();

            // DocumentaryProcedure
            services.AddScoped(typeof(IDependencyRepository), typeof(DependencyRepository));
            services.AddTransient<IDependencyService, DependencyService>();

            services.AddScoped(typeof(IDocumentaryRecordTypeRepository), typeof(DocumentaryRecordTypeRepository));
            services.AddTransient<IDocumentaryRecordTypeService, DocumentaryRecordTypeService>();

            services.AddScoped(typeof(IDocumentTypeRepository), typeof(DocumentTypeRepository));
            services.AddTransient<IDocumentTypeService, DocumentTypeService>();

            services.AddScoped(typeof(IExternalProcedureRepository), typeof(ExternalProcedureRepository));
            services.AddTransient<IExternalProcedureService, ExternalProcedureService>();

            services.AddScoped(typeof(IExternalUserRepository), typeof(ExternalUserRepository));
            services.AddTransient<IExternalUserService, ExternalUserService>();

            services.AddScoped(typeof(IFacultyRepository), typeof(FacultyRepository));
            services.AddTransient<IFacultyService, FacultyService>();

            services.AddScoped(typeof(IInternalProcedureRepository), typeof(InternalProcedureRepository));
            services.AddTransient<IInternalProcedureService, InternalProcedureService>();

            services.AddScoped(typeof(IInternalProcedureFileRepository), typeof(InternalProcedureFileRepository));
            services.AddTransient<IInternalProcedureFileService, InternalProcedureFileService>();

            services.AddScoped(typeof(IInternalProcedureReferenceRepository), typeof(InternalProcedureReferenceRepository));
            services.AddTransient<IInternalProcedureReferenceService, InternalProcedureReferenceService>();

            services.AddScoped(typeof(IPaymentRepository), typeof(PaymentRepository));
            services.AddTransient<IPaymentService, PaymentService>();

            services.AddScoped(typeof(IProcedureCategoryRepository), typeof(ProcedureCategoryRepository));
            services.AddTransient<IProcedureCategoryService, ProcedureCategoryService>();

            services.AddScoped(typeof(IProcedureDependencyRepository), typeof(ProcedureDependencyRepository));
            services.AddTransient<IProcedureDependencyService, ProcedureDependencyService>();

            services.AddScoped(typeof(IProcedureRequirementRepository), typeof(ProcedureRequirementRepository));
            services.AddTransient<IProcedureRequirementService, ProcedureRequirementService>();

            services.AddScoped(typeof(IProcedureResolutionRepository), typeof(ProcedureResolutionRepository));
            services.AddTransient<IProcedureResolutionService, ProcedureResolutionService>();

            services.AddScoped(typeof(IProcedureRoleRepository), typeof(ProcedureRoleRepository));
            services.AddTransient<IProcedureRoleService, ProcedureRoleService>();

            services.AddScoped(typeof(IProcedureRepository), typeof(ProcedureRepository));
            services.AddTransient<IProcedureService, ProcedureService>();

            services.AddScoped(typeof(IProcedureSubcategoryRepository), typeof(ProcedureSubcategoryRepository));
            services.AddTransient<IProcedureSubcategoryService, ProcedureSubcategoryService>();

            services.AddScoped(typeof(IRecordSubjectTypeRepository), typeof(RecordSubjectTypeRepository));
            services.AddTransient<IRecordSubjectTypeService, RecordSubjectTypeService>();

            services.AddScoped(typeof(IRoleRepository), typeof(RoleRepository));
            services.AddTransient<IRoleService, RoleService>();

            services.AddScoped(typeof(IUITRepository), typeof(UITRepository));
            services.AddTransient<IUITService, UITService>();

            services.AddScoped(typeof(IUserDependencyRepository), typeof(UserDependencyRepository));
            services.AddTransient<IUserDependencyService, UserDependencyService>();

            services.AddScoped(typeof(IUserExternalProcedureRepository), typeof(UserExternalProcedureRepository));
            services.AddTransient<IUserExternalProcedureService, UserExternalProcedureService>();

            services.AddScoped(typeof(IUserExternalProcedureRecordDocumentRepository), typeof(UserExternalProcedureRecordDocumentRepository));
            services.AddTransient<IUserExternalProcedureRecordDocumentService, UserExternalProcedureRecordDocumentService>();

            services.AddScoped(typeof(IUserExternalProcedureRecordRepository), typeof(UserExternalProcedureRecordRepository));
            services.AddTransient<IUserExternalProcedureRecordService, UserExternalProcedureRecordService>();

            services.AddScoped(typeof(IUserInternalProcedureRepository), typeof(UserInternalProcedureRepository));
            services.AddTransient<IUserInternalProcedureService, UserInternalProcedureService>();

            services.AddScoped(typeof(IUserProcedureDerivationFileRepository), typeof(UserProcedureDerivationFileRepository));
            services.AddTransient<IUserProcedureDerivationFileService, UserProcedureDerivationFileService>();

            services.AddScoped(typeof(IUserProcedureDerivationRepository), typeof(UserProcedureDerivationRepository));
            services.AddTransient<IUserProcedureDerivationService, UserProcedureDerivationService>();

            services.AddScoped(typeof(IUserProcedureRecordDocumentRepository), typeof(UserProcedureRecordDocumentRepository));
            services.AddTransient<IUserProcedureRecordDocumentService, UserProcedureRecordDocumentService>();

            services.AddScoped(typeof(IUserProcedureRecordRepository), typeof(UserProcedureRecordRepository));
            services.AddTransient<IUserProcedureRecordService, UserProcedureRecordService>();

            services.AddScoped(typeof(IUserProcedureRecordRequirementRepository), typeof(UserProcedureRecordRequirementRepository));
            services.AddTransient<IUserProcedureRecordRequirementService, UserProcedureRecordRequirementService>();

            services.AddScoped(typeof(IUserProcedureRepository), typeof(UserProcedureRepository));
            services.AddTransient<IUserProcedureService, UserProcedureService>();

            services.AddScoped(typeof(IUserProcedureFileRepository), typeof(UserProcedureFileRepository));
            services.AddTransient<IUserProcedureFileService, UserProcedureFileService>();

            services.AddScoped(typeof(IUserExternalProcedureFileRepository), typeof(UserExternalProcedureFileRepository));
            services.AddTransient<IUserExternalProcedureFileService, UserExternalProcedureFileService>();

            services.AddScoped(typeof(IComplaintsBookRepository), typeof(ComplaintsBookRepository));
            services.AddTransient<IComplaintsBookService, ComplaintsBookService>();
            // EconomicManagement

            services.AddScoped(typeof(IClassifierRepository), typeof(ClassifierRepository));
            services.AddTransient<IClassifierService, ClassifierService>();

            services.AddScoped(typeof(IEnrollmentTurnRepository), typeof(EnrollmentTurnRepository));
            services.AddTransient<IEnrollmentTurnService, EnrollmentTurnService>();

            // Enrollment
            /*services.AddScoped(typeof(IAcademicYearRepository), typeof(AcademicYearRepository));
            services.AddTransient<IAcademicYearService, AcademicYearService>();*/

            services.AddTransient<ICampusService, CampusService>();

            services.AddScoped(typeof(ITeacherRepository), typeof(TeacherRepository));
            services.AddTransient<ITeacherService, TeacherService>();

            services.AddScoped(typeof(IConceptRepository), typeof(ConceptRepository));
            services.AddTransient<IConceptService, ConceptService>();

            services.AddScoped(typeof(IActivityProcedureRepository), typeof(ActivityProcedureRepository));
            services.AddTransient<IActivityProcedureService, ActivityProcedureService>();

            services.AddScoped(typeof(ISignedDocumentRepository), typeof(SignedDocumentRepository));
            services.AddTransient<ISignedDocumentService, SignedDocumentService>();

            services.AddScoped(typeof(IDocumentTemplateRepository), typeof(DocumentTemplateRepository));
            services.AddTransient<IDocumentTemplateService, DocumentTemplateService>();

            services.AddScoped(typeof(IProcedureFolderRepository), typeof(ProcedureFolderRepository));
            services.AddTransient<IProcedureFolderService, ProcedureFolderService>();

            services.AddScoped(typeof(IProcedureTaskRepository), typeof(ProcedureTaskRepository));
            services.AddTransient<IProcedureTaskService, ProcedureTaskService>();

            services.AddScoped(typeof(ICareerEnrollmentShiftRepository), typeof(CareerEnrollmentShiftRepository));
            services.AddTransient<ICareerEnrollmentShiftService, CareerEnrollmentShiftService>();

            services.AddScoped(typeof(IStudentUserProcedureRepository), typeof(StudentUserProcedureRepository));
            services.AddTransient<IStudentUserProcedureService, StudentUserProcedureService>();

            services.AddScoped(typeof(IGeneralLinkRepository), typeof(GeneralLinkRepository));
            services.AddTransient<IGeneralLinkService, GeneralLinkService>();

            services.AddScoped(typeof(IProcedureAdmissionTypeRepository), typeof(ProcedureAdmissionTypeRepository));
            services.AddTransient<IProcedureAdmissionTypeService, ProcedureAdmissionTypeService>();

            services.AddScoped(typeof(IStudentPortfolioRepository), typeof(StudentPortfolioRepository));
            services.AddTransient<IStudentPortfolioService, StudentPortfolioService>();


            services.AddScoped(typeof(IUniversityAuthorityRepository), typeof(UniversityAuthorityRepository));
            services.AddTransient<IUniversityAuthorityService, UniversityAuthorityService>();

            services.AddScoped(typeof(IRegistryPatternRepository), typeof(RegistryPatternRepository));
            services.AddTransient<IRegistryPatternService, RegistryPatternService>();

            services.AddScoped(typeof(IDocumentFormatRepository), typeof(DocumentFormatRepository));
            services.AddTransient<IDocumentFormatService, DocumentFormatService>();

            services.AddTransient<ITextSharpService, TextSharpService>();

            services.AddTransient<ICompleteCurriculumGeneratorService, CompleteCurriculumGeneratorService>();
            services.AddTransient<IReportCardGeneratorService, ReportCardGeneratorService>();
            services.AddTransient<ICertificateOfStudiesGeneratorService, CertificateOfStudiesGeneratorService>();
            services.AddTransient<ICertificateMeritOrderGeneratorService, CertificateMeritOrderGeneratorService>();
            services.AddTransient<IAcademicRecordGeneratorService, AcademicRecordGeneratorService>();
            services.AddTransient<ICertificateGeneratorService, CertificateGeneratorService>();



            //VisaNET
            services.AddScoped(typeof(IVisaNetPaymentRepository), typeof(VisaNetPaymentRepository));
            services.AddTransient<IVisaNetPaymentService, VisaNetPaymentService>();


            services.AddHttpContextAccessor();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            #endregion

            #region Application Services

            // Add application services.
            services.RemoveCollection<IHtmlGenerator, DefaultHtmlGenerator>();
            services.AddTransient<ICloudStorageService, CloudStorageService>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IHtmlGenerator, CustomHtmlGenerator>();
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<IDataTablesService, DataTablesService>();
            services.AddTransient<ISelect2Service, Select2Service>();
            //services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, AKDEMIC.DOCUMENTARYPROCEDURE.Factories.ClaimsPrincipalFactory>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ClaimsPrincipalFactory>();
            services.AddScoped<IViewRenderService, ViewRenderService>();

            if (!CORE.Helpers.ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            {
                services.ConfigureApplicationCookie(options =>
                {
                    options.LoginPath = "/login";
                    options.Cookie.Name = "DOCXAUTH";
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
            }

            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddSignalR();
            services.AddRazorPages().AddMvcOptions(setupAction);

            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            services.AddDistributedMemoryCache(); // Adds a default in-memory implementation of IDistributedCache
            services.AddSession(opts =>
            {
                opts.Cookie.IsEssential = true; // make the session cookie Essential
            });

            services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = null;
            });

            #endregion
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env /*IHostingEnvironment env*/)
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

            //app.UseHttpsRedirection();

            app.UseCookiePolicy();
            app.UseStaticFiles();
            app.UseRouting();


            //app.UseCors("OidCorsPolicy");
            //if (ConstantHelpers.GENERAL.Authentication.SSO_ENABLED)
            //{
            var forwardOptions = new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.All,
                //RequireHeaderSymmetry = fale
            };
            forwardOptions.KnownNetworks.Clear();
            forwardOptions.KnownProxies.Clear();
            app.UseForwardedHeaders(forwardOptions);
            //}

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

                endpoints.MapHub<AkdemicHub>(CORE.Helpers.ConstantHelpers.HUBS.AKDEMIC.CLIENT_PROXY.URL);
            });
        }

        private Task RemoteAuthFail(RemoteFailureContext context) { context.Response.Redirect("/"); context.HandleResponse(); return Task.CompletedTask; }

    }
}
