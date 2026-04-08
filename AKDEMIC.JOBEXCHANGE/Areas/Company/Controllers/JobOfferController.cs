using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AbilityManagementViewModels;
using AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.JobOfferViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.JOBEXCHANGE.Models;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Area("Company")]
    [Route("empresa/ofertas-laborales")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE)]
    public class JobOfferController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICompanyService _companyService;
        private readonly IJobOfferService _jobOfferService;
        private readonly IJobOfferAbilityService _jobOfferAbilityService;
        private readonly IJobOfferCareerService _jobOfferCareerService;
        private readonly IJobOfferLanguageService _jobOfferLanguageService;
        private readonly IJobOfferApplicationService _jobOfferApplicationService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICurriculumVitaeService _curriculumVitaeService;
        private readonly IAbilityService _abilityService;
        private readonly IStudentService _studentService;

        public JobOfferController(
            ICompanyService companyService,
            IJobOfferService jobOfferService,
            IJobOfferAbilityService jobOfferAbilityService,
            IJobOfferCareerService jobOfferCareerService,
            IJobOfferLanguageService jobOfferLanguageService,
            IAbilityService abilityService,
            IJobOfferApplicationService jobOfferApplicationService,
            IDataTablesService dataTablesService,
            ICurriculumVitaeService curriculumVitaeService,
            IStudentService studentService,
            UserManager<ApplicationUser> userManager,
            ICoordinatorCareerService coordinatorCareerService,
            IUserService userService,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(userManager, userService, coordinatorCareerService)
        {
            _storageCredentials = storageCredentials;
            _companyService = companyService;
            _jobOfferService = jobOfferService;
            _jobOfferAbilityService = jobOfferAbilityService;
            _jobOfferCareerService = jobOfferCareerService;
            _jobOfferLanguageService = jobOfferLanguageService;
            _jobOfferApplicationService = jobOfferApplicationService;
            _dataTablesService = dataTablesService;
            _curriculumVitaeService = curriculumVitaeService;
            _studentService = studentService;
            _abilityService = abilityService;
        }

        /// <summary>
        /// Obtiene la vista inicial de ofertas laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista inicial de mis ofertas laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("mis-ofertas")]
        public IActionResult MyOffers()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una vista parcial de las ofertas laborales por pagina
        /// </summary>
        /// <param name="page">Indicador de la pagina</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("get")]
        public async Task<IActionResult> _JobOfferList(int? page)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");
            var pageNumber = page ?? 1;
            var pageSize = 6;
            var query = _jobOfferService.GetAllIQueryable();
            var result = query
                .Where(x => x.CompanyId == company.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new IndexViewModel
                {
                    Id = x.Id,
                    Position = x.Position,
                    Company = x.Company.User.Name,
                    CompanyImage = string.IsNullOrEmpty(x.Company.User.Picture) ? "/images/demo/company.jpg" : "/imagenes/" + x.Company.User.Picture,
                    PublishDate = x.CreatedAt.ToDefaultTimeZone().ToLongDateString(),
                    Salary = x.Salary,
                    Type = ConstantHelpers.JobOffer.Type.VALUES[x.Type],
                    WorkType = ConstantHelpers.JobOffer.WorkType.VALUES[x.WorkType],
                    Functions = x.Functions,
                    Status = x.Status,
                    Location = x.Location,
                    EndDate = x.EndDate
                }).AsNoTracking();

            return PartialView(await PaginatedList<IndexViewModel>.CreateAsync(result, pageNumber, pageSize));
        }




        [HttpPost("cambiar-estado/{id}")]
        public async Task<IActionResult> ChangeOfferStatus(Guid id)
        {
            var joboffer = await _jobOfferService.Get(id);

            if (joboffer.Status == ConstantHelpers.JobOffer.Status.ACTIVE)
                joboffer.Status = ConstantHelpers.JobOffer.Status.CANCELED;
            else if (joboffer.Status == ConstantHelpers.JobOffer.Status.CANCELED)
                joboffer.Status = ConstantHelpers.JobOffer.Status.ACTIVE;

            await _jobOfferService.Update(joboffer);

            return Ok();
        }

        [HttpPost("eliminar-oferta-laboral/{id}")]
        public async Task<IActionResult> DeleteJobOffer(Guid id)
        {
            var joboffer = await _jobOfferService.Get(id);
            await _jobOfferService.Delete(joboffer);
            return Ok();
        }
        [HttpGet("crear")]
        public IActionResult Create()
        {
            var model = new CreateViewModel
            {
                WorkTypes = ConstantHelpers.JobOffer.WorkType.VALUES
                .Select(x => new SelectListItem
                {
                    Value = x.Key.ToString(),
                    Text = x.Value
                }).ToList(),

                Types = ConstantHelpers.JobOffer.Type.VALUES
              .Select(x => new SelectListItem
              {
                  Value = x.Key.ToString(),
                  Text = x.Value
              }).ToList(),

                MinimumFormationRequireds = ConstantHelpers.JobOffer.MinimumFormationRequired.VALUES
              .Select(x => new SelectListItem
              {
                  Value = x.Key.ToString(),
                  Text = x.Value
              }).ToList()
            };

            return View(model);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetCompanyByUserId(user.Id, false);

            var endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            endDate = endDate.AddHours(23).AddMinutes(59);

            var storage = new CloudStorageService(_storageCredentials);
            var joboffer = new JobOffer
            {
                CompanyId = company.Id,
                Position = model.Position,
                Area = model.Area,
                StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = endDate,
                Benefits = model.Benefits,
                Functions = model.Functions,
                JobOfferAbilities = model.Abilities.Select(x => new JobOfferAbility { AbilityId = Guid.Parse(x.Substring(0, x.IndexOf("|"))), Level = byte.Parse(x.Substring(x.IndexOf("|") + 1)) }).ToList(),
                JobOfferCareers = model.Careers.Select(x => new JobOfferCareer { CareerId = x }).ToList(),
                JobOfferLanguages = model.Languages.Select(x => new JobOfferLanguage { LanguageId = Guid.Parse(x.Substring(0, x.IndexOf("|"))), Level = byte.Parse(x.Substring(x.IndexOf("|") + 1)) }).ToList(),
                Requirements = model.Requirements,
                Salary = model.Salary,
                Status = 1,
                Type = model.Type,
                MinimumFormationRequired = model.MinimumFormationRequired,
                Vacancies = model.Vacancies,
                WorkType = model.WorkType,
                Location = model.Location
            };
            if (model.DocumentFile != null)
            {
                if (model.DocumentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 2)
                {
                    return BadRequest($"El tamaño del archivo '{model.DocumentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024 / 2}MB");
                }

                if (!model.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{model.DocumentFile.FileName}' es inválido");
                }
                joboffer.Document = await storage.UploadFile(model.DocumentFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.JOB_OFFERS, Path.GetExtension(model.DocumentFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            await _jobOfferService.Insert(joboffer);
            return RedirectToAction("Index");
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var query = _jobOfferService.GetAllIQueryable();
            var jobOffer = await query.Where(x => x.Id == id).FirstOrDefaultAsync();
            var model = new EditViewModel
            {
                Id = jobOffer.Id,
                Area = jobOffer.Area,
                Benefits = jobOffer.Benefits,
                Functions = jobOffer.Functions,
                Position = jobOffer.Position,
                Requirements = jobOffer.Requirements,
                Salary = jobOffer.Salary,
                StartDate = jobOffer.StartDate.ToLocalDateFormat(),
                EndDate = jobOffer.EndDate.ToLocalDateFormat(),
                WorkType = jobOffer.WorkType,
                MinimumFormationRequired = jobOffer.MinimumFormationRequired,
                HasDocument = String.IsNullOrEmpty(jobOffer.Document),
                Location = jobOffer.Location,

                Abilities = jobOffer.JobOfferAbilities.Select(y => $"{y.Ability.Id}|{y.Level}").ToList(),
                AbilitiesLabels = jobOffer.JobOfferAbilities
                    .Select(y => new
                    {
                        param1 = $"s{y.AbilityId}",
                        param2 = $"{y.Ability.Description} | {ConstantHelpers.AbilityLevel.VALUES[y.Level]}"
                    }).ToDictionary(y => y.param1, y => y.param2),

                Type = jobOffer.Type,
                Vacancies = jobOffer.Vacancies,

                Careers = jobOffer.JobOfferCareers.Select(y => y.CareerId).ToList(),
                CareerSelectItems = jobOffer.JobOfferCareers.Select(y => new SelectListItem { Value = y.CareerId.ToString(), Text = y.Career.Name, Selected = true }).ToList(),

                Languages = jobOffer.JobOfferLanguages.Select(y => $"{y.LanguageId}|{y.Level}").ToList(),

                LaguageLabels = jobOffer.JobOfferLanguages.Select(y => new
                {
                    param1 = $"s{y.LanguageId}",
                    param2 = $"{y.Language.Name} | {ConstantHelpers.LanguageLevel.VALUES[y.Level]}"
                }).ToDictionary(y => y.param1, y => y.param2)
            };


            model.WorkTypes = ConstantHelpers.JobOffer.WorkType.VALUES
             .Select(x => new SelectListItem
             {
                 Value = x.Key.ToString(),
                 Text = x.Value
             }).ToList();

            model.Types = ConstantHelpers.JobOffer.Type.VALUES
              .Select(x => new SelectListItem
              {
                  Value = x.Key.ToString(),
                  Text = x.Value
              }).ToList();

            model.MinimumFormationRequireds = ConstantHelpers.JobOffer.MinimumFormationRequired.VALUES
              .Select(x => new SelectListItem
              {
                  Value = x.Key.ToString(),
                  Text = x.Value
              }).ToList();

            return View(model);
        }

        [HttpPost("editar")]
        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, EditViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);
            var joboffer = await _jobOfferService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);

            if (joboffer.CompanyId != company.Id)
            {
                ErrorToastMessage();
                return RedirectToAction("Index");
            }

            joboffer.Position = model.Position;

            joboffer.Area = model.Area;
            joboffer.Location = model.Location;

            joboffer.StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);

            var endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            endDate = endDate.AddHours(23).AddMinutes(59);

            joboffer.EndDate = endDate;

            joboffer.Benefits = model.Benefits;

            joboffer.Functions = model.Functions;

            var prevAbilities = await _jobOfferAbilityService.GetAllByJobOfferId(joboffer.Id);
            await _jobOfferAbilityService.DeleteRange(prevAbilities);

            joboffer.JobOfferAbilities = model.Abilities
                .Select(x => new JobOfferAbility
                {
                    AbilityId = Guid.Parse(x.Substring(0, x.IndexOf("|"))),
                    Level = byte.Parse(x.Substring(x.IndexOf("|") + 1))
                })
                .ToList();

            var prevCareers = await _jobOfferCareerService.GetAllByJobOfferId(joboffer.Id);
            await _jobOfferCareerService.DeleteRange(prevCareers);

            joboffer.JobOfferCareers = model.Careers
                .Select(x => new JobOfferCareer
                {
                    CareerId = x
                })
                .ToList();

            var prevLanguages = await _jobOfferLanguageService.GetAllByJobOfferId(joboffer.Id);
            await _jobOfferLanguageService.DeleteRange(prevLanguages);

            joboffer.JobOfferLanguages = model.Languages
              .Select(x => new JobOfferLanguage
              {
                  LanguageId = Guid.Parse(x.Substring(0, x.IndexOf("|"))),
                  Level = byte.Parse(x.Substring(x.IndexOf("|") + 1))
              })
              .ToList();

            joboffer.Requirements = model.Requirements;

            joboffer.Salary = model.Salary;

            joboffer.Status = 1;

            joboffer.Type = model.Type;

            joboffer.MinimumFormationRequired = model.MinimumFormationRequired;

            joboffer.Vacancies = model.Vacancies;

            joboffer.WorkType = model.WorkType;

            if (model.DocumentFile != null)
            {
                if (model.DocumentFile.Length > (ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 20) * 2)
                {
                    return BadRequest($"El tamaño del archivo '{model.DocumentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024 / 20}MB");
                }

                if (!model.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{model.DocumentFile.FileName}' es inválido");
                }
                joboffer.Document = await storage.UploadFile(model.DocumentFile.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.JOB_OFFERS, Path.GetExtension(model.DocumentFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _jobOfferService.Update(joboffer);

            SuccessToastMessage();
            return RedirectToAction("Index");
        }

        [HttpGet("postulantes")]
        [HttpGet("postulantes/{id}")]
        public async Task<IActionResult> Applications(Guid? id)
        {
            var user = await GetCurrentUserAsync();
            var query = await _companyService.GetByUserId(user.Id);

            var model = new ApplicationsViewModel
            {
                Company = query?.User.Name ?? "",
                CompanyLogo = string.IsNullOrEmpty(query?.User.Picture ?? "") ? "/images/demo/company.jpg" : query.User.Picture,
                JobOffers = query?.JobOffers
                    .Select(y => new JobOfferViewModel
                    {
                        Id = y.Id,
                        Position = y.Position,
                        Area = y.Area,
                        Applications = y.JobOfferApplications.Count,
                        Type = ConstantHelpers.JobOffer.Type.VALUES[y.Type],
                        Location = y.Location,
                    }).ToList(),
                Sector = query?.Sector?.Description ?? ""
            };

            if (id.HasValue)
            {
                ViewData["JobOffer"] = id;
            }

            return View(model);
        }

        [HttpGet("postulantes/get")]
        public async Task<IActionResult> GetApplications(List<Guid> careers, Guid id, string searchValue, string startDate, string endDate)
        {
            var StartDate = DateTime.MinValue;
            var EndDate = DateTime.MinValue;
            if (!string.IsNullOrEmpty(startDate))
            {
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                EndDate = ConvertHelpers.DatepickerToUtcDateTime(endDate);
            }
            var coordi = await VerifyCoordinatorUser();
            if (coordi.Item1)
                if (careers != null)
                    careers = careers.Where(x => coordi.Item2.Contains(x)).ToList();
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _jobOfferApplicationService.GetByJobOfferDatatable(sentParameters, careers, id, StartDate, EndDate, searchValue);
            return Ok(result);
        }

        [HttpPost("postulantes/aprobar")]
        public async Task<IActionResult> ApproveApplication(Guid id, Guid offerId)
        {
            var student = await _studentService.Get(id);

            var jobOffer = await _jobOfferService.Get(offerId);

            if (jobOffer == null || student == null)
                return BadRequest("Sucedio un error");

            var applications = await _jobOfferApplicationService.GetJobOfferApplications(jobOffer.Id);

            var studentApplication = applications.Where(x => x.StudentId == student.Id).FirstOrDefault();

            if (studentApplication == null)
                return BadRequest("Sucedio un error");

            var acceptedApplications = applications.Where(x => x.Status == ConstantHelpers.JobOfferApplication.Status.ACCEPTED).Count();

            if (acceptedApplications + 1 > jobOffer.Vacancies)
            {
                return BadRequest("No existen mas vacantes para este empleo");
            }

            studentApplication.Status = ConstantHelpers.JobOfferApplication.Status.ACCEPTED;

            await _jobOfferApplicationService.Update(studentApplication);
            return Ok();
        }

        [HttpPost("postulantes/denegar")]
        public async Task<IActionResult> DenyApplication(Guid id, Guid offerId)
        {

            var jobOfferId = offerId;

            var studentId = id;

            var jobOfferApplication = await _jobOfferApplicationService.GetByJobOfferAndStudent(jobOfferId, studentId);

            jobOfferApplication.Status = ConstantHelpers.JobOfferApplication.Status.REJECTED;

            await _jobOfferApplicationService.Update(jobOfferApplication);
            return Ok();
        }

        [HttpGet("historial")]
        public IActionResult History()
        {
            return View();
        }

        [HttpGet("historial/get")]
        public async Task<IActionResult> _HistoryList(int? page)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _companyService.GetByUserId(user.Id);

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            var pageNumber = page ?? 1;
            var pageSize = 6;

            var query = _jobOfferService.GetAllIQueryable();
            var result = query
                .Where(x => x.CompanyId == company.Id && x.Status == ConstantHelpers.JobOffer.Status.ACTIVE)
                .Select(x => new IndexViewModel
                {
                    Id = x.Id,
                    Position = x.Position,
                    Location = x.Location,
                    Company = x.Company.User.Name,
                    CompanyImage = string.IsNullOrEmpty(x.Company.User.Picture) ? "/images/demo/company.jpg" : x.Company.User.Picture,
                    PublishDate = x.CreatedAt.Value.ToDefaultTimeZone().ToLongDateString(),
                    Salary = x.Salary,
                    Type = ConstantHelpers.JobOffer.Type.VALUES[x.Type],
                    WorkType = ConstantHelpers.JobOffer.WorkType.VALUES[x.WorkType],
                    EndDate = x.EndDate,
                    Functions = x.Functions
                }).AsNoTracking();

            ViewData["type"] = "history";

            return PartialView("_JobOfferList", await PaginatedList<IndexViewModel>.CreateAsync(result, pageNumber, pageSize));
        }

        [HttpGet("descargar/{cid}")]
        public async Task Donwload(Guid cid)
        {

            var fileNameToDownload = "";
            var jobbOffer = await _jobOfferService.Get(cid);
            var fileName = "documento_de_oferta_laboral_" + jobbOffer.Position;
            if (!string.IsNullOrEmpty(jobbOffer.Document))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.JOB_OFFERS, jobbOffer.Document.Split('/').Last());

                    fileNameToDownload = $"{fileName}{Path.GetExtension(jobbOffer.Document)}";

                    var text = $"attachment;filename=\"{fileNameToDownload.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }


        }



        [HttpPost("guardar-habilidad")]
        public async Task<IActionResult> SaveAbility(AbilityViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar la habilidad");
            }
            var newAbility = new Ability
            {
                Description = model.Description,
                Status = ConstantHelpers.ABILITY_REQUESTS.REQUESTED
            };
            await _abilityService.Insert(newAbility);
            return Ok();
        }
    }
}
