using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ChatViewModels;
using AKDEMIC.JOBEXCHANGE.Hubs;
using AKDEMIC.JOBEXCHANGE.ViewModels;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using System;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.JOBEXCHANGE.ViewModels.HomeViewModels;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using AKDEMIC.JOBEXCHANGE.Models;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.CORE.Services;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IHubContext<AkdemicHub> _hubContext;
        private readonly ISurveyUserService _surveyUserService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IJobOfferService _jobOfferService;
        private readonly IUserService _userService;
        private readonly ICompanyService _companyService;
        private readonly IStudentService _studentService;
        private readonly ICoordinatorCareerService _coordinatorCareerService;
        private readonly ITutoringAnnouncementService _tutoringAnnouncementService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public HomeController(
            UserManager<ApplicationUser> userManager,
            ITutoringAnnouncementService tutoringAnnouncementService,
            IDataTablesService dataTablesService,
            ICoordinatorCareerService coordinatorCareerService,
            IHubContext<AkdemicHub> hubContext,
            ISurveyUserService surveyUserService,
            IJobOfferService jobOfferService,
            IUserService userService,
            ICompanyService companyService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IStudentService studentService
        ) : base(userManager)
        {
            _hubContext = hubContext;
            _surveyUserService = surveyUserService;
            _dataTablesService = dataTablesService;
            _jobOfferService = jobOfferService;
            _userService = userService;
            _companyService = companyService;
            _studentService = studentService;
            _tutoringAnnouncementService = tutoringAnnouncementService;
            _coordinatorCareerService = coordinatorCareerService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial de inicio
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userService.GetRoles(user);
            var isEnterprise = false;
            var isStudent = false;
            var isJobExchangeAdmin = false;
            var isJobExchangeCoordinator = false;
            var isSuperadmin = false;


            var model = new HomeViewModel
            {
                HomeStudentViewModel = new HomeStudentViewModel(),
                HomeEnterpriseViewModel = new HomeEnterpriseViewModel(),
                HomeAdminViewModel = new HomeAdminViewModel()
            };

            if (roles.Any(r => r == ConstantHelpers.ROLES.SUPERADMIN) || roles.Any(r => r == ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN))
            {
                model.HomeAdminViewModel = await GetViewModelForAdmin();
            }
            else if (roles.Any(r => r == ConstantHelpers.ROLES.STUDENTS))
            {
                model.HomeStudentViewModel = await GetViewModelForStudent();
            }
            else if (roles.Any(r => r == ConstantHelpers.ROLES.ENTERPRISE))
            {
                model.HomeEnterpriseViewModel = await GetViewModelForEnterprise();
            }

            //Si usuario es Alumno , llenar model
            var careerList = new List<Guid>();

            if (!roles.Any(r => r == ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN || r == ConstantHelpers.ROLES.SUPERADMIN ))
            {
                if (roles.Any(r => r == ConstantHelpers.ROLES.STUDENTS))
                {
                    var student = await _studentService.GetStudentByUser(user.Id);
                    if (student != null)
                    {
                        isStudent = true;
                        careerList.Add(student.CareerId);
                    }
                }
                if (roles.Any(r => r == ConstantHelpers.ROLES.ENTERPRISE))
                {
                    var enterprise = await _companyService.GetByUserId(user.Id);
                    if (enterprise != null)
                    {
                        isEnterprise = true;
                    }
                }
                if (roles.Any(r => r == ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
                {
                    var jobExchangeCoordinator = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                    if (jobExchangeCoordinator != null)
                    {
                        isJobExchangeCoordinator = true;
                        careerList.AddRange(jobExchangeCoordinator.Select(x => x.CareerId));
                    }
                }
            }
            else
            {
                isSuperadmin = true;
            }

            var announcements = Enumerable.Empty<TutoringAnnouncement>();
            if (isSuperadmin || isJobExchangeAdmin || isEnterprise || isStudent || isJobExchangeCoordinator)
            {
                announcements = await _tutoringAnnouncementService.GetAllByRolesAndCareer(roles.ToArray(), ConstantHelpers.SYSTEMS.JOBEXCHANGE, careerList);
            }

            var Announcements = announcements.Select(x => new AnnouncementViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Message = x.Message,
                AllRoles = x.AllRoles,
                AllCareers = x.AllCareers,
                DisplayTime = x.DisplayTime,
                Roles = x.TutoringAnnouncementRoles.Select(tr => tr.Role.Name).ToList(),
                Careers = x.TutoringAnnouncementCareers.Select(tc => tc.Career.Name).ToList(),
                HasFile = !String.IsNullOrEmpty(x.File)
            }).ToList();

            if (announcements.Count() > 0)
            {
                model.Announcements = Announcements;
            }

            return View(model);
        }

        private async Task<HomeStudentViewModel> GetViewModelForStudent()
        {
            var model = new HomeStudentViewModel
            {
                Surveys = new List<HomeSurvey>(),
                JobOffers = new List<HomeJobOffer>()
            };

            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return model;

            int countSurvey = 5;
            int countJobOffer = 5;
            var system = ConstantHelpers.Solution.JobExchange;

            var lastSurveys = await _surveyUserService.GetLastPendingSurveyByUser(countSurvey, user.Id, system);
            var lastJobOffers = await _jobOfferService.GetLastJobOffersAvailable(countJobOffer, student.CareerId);

            if (lastSurveys != null)
            {
                model.Surveys = lastSurveys
                    .Select(x => new HomeSurvey
                    {
                        SurveyUserId = x.Id,
                        Code = x.Survey.Code,
                        FinishDate = x.Survey.FinishDate.ToLocalDateFormat(),
                        Title = x.Survey.Name
                    })
                    .ToList();
            }

            if (lastJobOffers != null)
            {
                model.JobOffers = lastJobOffers
                    .Select(x => new HomeJobOffer
                    {
                        JobOfferId = x.Id,
                        CompanyName = x.Company.Description,
                        Position = x.Position,
                        WorkType = ConstantHelpers.JobOffer.WorkType.VALUES.ContainsKey(x.WorkType)
                                    ? ConstantHelpers.JobOffer.WorkType.VALUES[x.WorkType]
                                    : "--",
                        Salary = x.Salary.ToString("0.##"),
                        Applied = x.JobOfferApplications.Any(y => y.Student.UserId == user.Id),
                        CreatedAt = x.CreatedAt.ToLocalDateFormat(),
                        TimeLeft = (x.EndDate.ToDefaultTimeZone() - DateTime.UtcNow.ToDefaultTimeZone()).Days
                    })
                    .ToList();
            }

            return model;
        }

        private async Task<HomeEnterpriseViewModel> GetViewModelForEnterprise()
        {
            var model = new HomeEnterpriseViewModel
            {
                JobOffersEnterprise = new List<JobOfferEnterpriseViewModel>(),
            };

            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);

            if (company == null)
                return model;

            model.JobOffersEnterprise = company.JobOffers
                .OrderByDescending(x => x.CreatedAt)
                .Select(y => new JobOfferEnterpriseViewModel
                {
                    Id = y.Id,
                    Position = y.Position,
                    Area = y.Area,
                    Applications = y.JobOfferApplications.Count,
                    Type = ConstantHelpers.JobOffer.Type.VALUES[y.Type],
                    Location = y.Location,
                })
                .Take(5)
                .ToList();

            return model;
        }

        private async Task<HomeAdminViewModel> GetViewModelForAdmin()
        {
            var model = new HomeAdminViewModel
            {
                JobOffers = new List<JobOfferAdminViewModel>(),
            };

            int countTake = 10;
            var jobOffers = await _jobOfferService.GetLastJobOffersAvailable(countTake, null);

            model.JobOffers = jobOffers
                .Select(y => new JobOfferAdminViewModel
                {
                    Position = y.Position,
                    CompanyName = y.Company.User.FullName,
                    Type = ConstantHelpers.JobOffer.Type.VALUES.ContainsKey(y.Type) ? ConstantHelpers.JobOffer.Type.VALUES[y.Type] : "",
                })
                .ToList();

            return model;
        }

        [HttpGet("home/ofertas-trabajo/datatable/get")]
        public async Task<IActionResult> GetJobOffersDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _jobOfferService.GetHomeJobsOffersDatatable(sentParameters);
            return Ok(result);
        }


        [HttpGet("home/ultima-actividad-estudiantes/datatable/get")]
        public async Task<ActionResult> GetUserLoginDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetHomeLoginsDatatable(sentParameters, ConstantHelpers.SYSTEMS.JOBEXCHANGE);
            return Ok(result);
        }

        [HttpGet("home/solicitudes-empresa/datatable/get")]
        public async Task<ActionResult> GetCompanyRequestDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _companyService.GetHomePendingCompaniesDatatable(sentParameters);
            return Ok(result);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Obtiene las conecciones del signalR
        /// </summary>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("getUserConection")]
        public async Task<IActionResult> GetUserOnConnected()
        {

            var connectedUser = await _userManager.GetUserAsync(User);
            if (!UserHandler.ConnectedIds.Any(x => x == connectedUser.Id))
            {
                UserHandler.ConnectedIds.Add(connectedUser.Id);
            }
            var resultuser = new ConnectedUsersViewModels
            {
                Id = connectedUser.Id,
                User = connectedUser.FullName
            };
            foreach (var item in UserHandler.ConnectedIds)
            {
                if (item != connectedUser.Id)
                {
                    await _hubContext.Clients.Users(item).SendAsync("UserHasBeenConnected", resultuser);
                }
            }
            return Ok();
        }

        /// <summary>
        /// Descarga el comunicado en pdf
        /// </summary>
        /// <param name="id">Identificador del comunicado de tutoria</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("descargar-comunicado/pdf/{id}")]
        public async Task Download(Guid id)
        {
            var announcement = await _tutoringAnnouncementService.Get(id);
            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_ANNOUNCEMENTS, announcement.File);
        }
    }
}
