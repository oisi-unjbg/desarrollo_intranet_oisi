using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.JOBEXCHANGE.Models;
using AKDEMIC.JOBEXCHANGE.ViewModels.JobOfferViewModels;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using Microsoft.AspNetCore.Hosting;
using DinkToPdf.Contracts;
using System.IO;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using AKDEMIC.ENTITIES.Models.JobExchange;
using System.Data;
using ClosedXML.Excel;
using Newtonsoft.Json;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    [Route("ofertas-laborales")]
    public class JobOfferController : BaseController
    {
        public IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IJobOfferService _jobOfferService;
        private readonly IJobOfferCareerService _jobOfferCareerService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IJobOfferApplicationService _jobOfferApplicationService;
        private readonly IStudentService _studentService;
        private readonly IStudentExperienceService _studentExperienceService;
        private readonly IStudentAcademicEducationService _studentAcademicEducationService;
        private readonly IStudentAbilityService _studentAbilityService;
        private readonly IStudentCertificateService _studentCertificateService;
        private readonly IStudentLanguageService _studentLanguageService;
        private readonly ICurriculumVitaeService _curriculumVitaeService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IWorkInteractionCommunicationService _workInteractionCommunicationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public JobOfferController(
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            ICoordinatorCareerService coordinatorCareerService,
            IConverter dinkConverter,
            IJobOfferService jobOfferService,
            IJobOfferCareerService jobOfferCareerService,
            IDataTablesService dataTablesService,
            IJobOfferApplicationService jobOfferApplicationService,
            IStudentService studentService,
            IStudentExperienceService studentExperienceService,
            IStudentAcademicEducationService studentAcademicEducationService,
            IStudentCertificateService studentCertificateService,
            IStudentLanguageService studentLanguageService,
            IStudentAbilityService studentAbilityService,
            ICurriculumVitaeService curriculumVitaeService,
            IRegistryPatternService registryPatternService,
            IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            IUserService userService,
            IWorkInteractionCommunicationService workInteractionCommunicationService
        ) : base(userManager, userService, coordinatorCareerService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _jobOfferService = jobOfferService;
            _jobOfferCareerService = jobOfferCareerService;
            _dataTablesService = dataTablesService;
            _jobOfferApplicationService = jobOfferApplicationService;
            _studentService = studentService;
            _studentExperienceService = studentExperienceService;
            _studentAcademicEducationService = studentAcademicEducationService;
            _studentAbilityService = studentAbilityService;
            _studentCertificateService = studentCertificateService;
            _studentLanguageService = studentLanguageService;
            _curriculumVitaeService = curriculumVitaeService;
            _registryPatternService = registryPatternService;
            _storageCredentials = storageCredentials;
            _workInteractionCommunicationService = workInteractionCommunicationService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
            {
                var userId = _userManager.GetUserId(User);
                var student = await _studentService.GetStudentByUser(userId);
                var career = await _studentService.GetStudentWithCareerAndUser(student.Id);
                var link = await _workInteractionCommunicationService.GetWorkInteractionByCareer(career.CareerId);

                if (link != null)
                    ViewBag.Link = link.Link;
            }

            return View();
        }

        [HttpGet("historial-de-ofertas")]
        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
        public IActionResult JobOfferHistory() => View();

        [HttpPost("get")]
        public async Task<IActionResult> _JobOfferList(int? page, List<Guid> careers = null, bool historyRecord = false)
        {
            var pageNumber = page ?? 1;
            var pageSize = 6;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            IQueryable<JobOffer> query;

            if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
            {
                var userId = _userManager.GetUserId(User);
                var student = await _studentService.GetStudentByUser(userId);
                query = _jobOfferService.GetAllIQueryable(student.CareerId);
            }
            else
            {
                var userId = _userManager.GetUserId(User);
                var coordi = await VerifyCoordinatorUser();
                if (coordi.Item1)
                    if (careers != null)
                    {
                        if (careers.Contains(Guid.Empty))
                        {
                            careers = coordi.Item2;
                        }
                        else
                        {
                            careers = careers.Where(x => coordi.Item2.Contains(x)).ToList();
                        }
                    }



                query = _jobOfferService.GetAllIQueryable(careers);
            }



            var today = DateTime.UtcNow.ToDefaultTimeZone().Date;
            if (!historyRecord)
            {
                query = query.Where(x => x.Status == ConstantHelpers.JobOffer.Status.ACTIVE && x.EndDate.Date >= today); 
            }

            var result = query.OrderByDescending(x => x.CreatedAt)
               .Select(x => new JobOfferViewModel
               {
                   Id = x.Id,
                   Position = x.Position,
                   Company = x.Company.User.Name,
                   CompanyImage = string.IsNullOrEmpty(x.Company.User.Picture) ? "/images/demo/company.jpg" : "imagenes/" + x.Company.User.Picture,
                   PublishDate = x.CreatedAt.ToDefaultTimeZone().ToLongDateString(),
                   Salary = x.Salary,
                   Type = ConstantHelpers.JobOffer.Type.VALUES[x.Type],
                   WorkType = ConstantHelpers.JobOffer.WorkType.VALUES[x.WorkType],            
                   Functions = x.Functions,
                   EndDate = x.EndDate
               }).AsNoTracking();

            return PartialView(await PaginatedList<JobOfferViewModel>.CreateAsync(result, pageNumber, pageSize));
        }




        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var studentId = Guid.Empty;
            var studentcareerId = Guid.Empty;

            if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
            {
                var userId = _userManager.GetUserId(User);
                var student = await _studentService.GetStudentByUser(userId);
                studentId = student.Id;
                studentcareerId = student.CareerId;
            }

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");
            var jobOffer = await _jobOfferService.GetWithIncludes(id);
            var query = _jobOfferService.GetAllIQueryable();
            var stringTemp = String.Join(", ", jobOffer.JobOfferCareers.Select(c => c.Career.Name).ToList());

            var actualTime = DateTime.UtcNow.ToDefaultTimeZone();
            var endDateJobOffer = jobOffer.EndDate.ToDefaultTimeZone();
            var timeLeftString = (endDateJobOffer - actualTime).ToString(@"hh\:mm\:ss");

            var model = new DetailViewModel
            {
                Id = jobOffer.Id,
                Position = jobOffer.Position,
                Address = jobOffer.Company.User.Address,
                Functions = jobOffer.Functions,
                TimeLeft = (endDateJobOffer - actualTime).TotalDays,
                ActualTime = actualTime,
                EndTime = endDateJobOffer,
                TimeLeftString = timeLeftString,
                DayLeft = (endDateJobOffer - actualTime).Days,
                Salary = jobOffer.Salary,
                ApplicantLevel = ConstantHelpers.JobOffer.Type.VALUES[jobOffer.Type],
                MinimumFormation = ConstantHelpers.JobOffer.MinimumFormationRequired.VALUES[jobOffer.MinimumFormationRequired],
                Type = ConstantHelpers.JobOffer.Type.VALUES[jobOffer.Type],
                WorkType = ConstantHelpers.JobOffer.WorkType.VALUES[jobOffer.WorkType],
                PublishDate = jobOffer.CreatedAt.Value.ToDefaultTimeZone().ToLongDateString(),
                Careers = string.Join(", ", jobOffer.JobOfferCareers.Select(c => c.Career.Name).ToList()),
                Abilities = string.Join(", ", jobOffer.JobOfferAbilities.Select(a => $"{a.Ability.Description} ({ConstantHelpers.AbilityLevel.VALUES[a.Level]})").ToList()),
                AbilitiesCompletes = jobOffer.JobOfferAbilities.Select(a => new AbilitiesViewModel { Name = $"{a.Ability.Description} ({ConstantHelpers.AbilityLevel.VALUES[a.Level]})", Status = a.Ability.Status }).ToList(),
                Languages = string.Join(", ", jobOffer.JobOfferLanguages.Select(l => $"{l.Language.Name} ({ConstantHelpers.LanguageLevel.VALUES[l.Level]})").ToList()),
                CompanyImage = string.IsNullOrEmpty(jobOffer.Company.User.Picture) ? "/images/demo/company.jpg" : "imagenes/" + jobOffer.Company.User.Picture,
                CompanyDescription = jobOffer.Company.Description,
                CompanyRUC = jobOffer.Company.RUC,
                Company = jobOffer.Company.User.Name,
                Applied = (studentId != Guid.Empty) ? jobOffer.JobOfferApplications.Any(a => a.StudentId == studentId) : false,
                SimilarJobOffers = new List<SimilarJobOfferViewModel>(),
                HasDocument = String.IsNullOrEmpty(jobOffer.Document),
                Location = jobOffer.Location,
                Benefits = jobOffer.Benefits,
                Requirements = jobOffer.Requirements,
                HasCareerType = jobOffer.JobOfferCareers.Any(u => u.CareerId == studentcareerId),
                IsStudent = User.IsInRole(ConstantHelpers.ROLES.STUDENTS)
            };


            var dbData = await query.Where(x => x.Id != jobOffer.Id).Select(x => new
            {
                x.Id,
                Company = x.Company.User.Name,
                x.Area,
                x.Position,
                Salary = x.Salary > 0 ? x.Salary.ToString("0.##") : "Monto a tratar",
                CompanyImage = x.Company.User.Picture,
                x.CreatedAt,
                x.JobOfferCareers

            }).ToListAsync();

            var similarJobOfferTemp = dbData
                //.Where(x =>x.JobOfferCareers.Any(y => jobOffer.JobOfferCareers.Any(z => z.CareerId == y.CareerId))                )
                .Where(x => jobOffer.JobOfferCareers.Contains(x.JobOfferCareers))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new SimilarJobOfferViewModel
                {
                    Id = x.Id,
                    Company = x.Company,
                    Area = x.Area,
                    Position = x.Position,
                    Salary = x.Salary,
                    CompanyImage = String.IsNullOrEmpty(x.CompanyImage) ? "/images/demo/company.jpg" : x.CompanyImage,
                    Careers = stringTemp,

                    PublishDate = jobOffer.CreatedAt.ToDefaultTimeZone().ToLongDateString(),
                }).Take(3).ToList();

            model.CurrentEventUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}{HttpContext.Request.Path}";
            model.SimilarJobOffers = similarJobOfferTemp;
            return View(model);
        }

        //[Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
        //[HttpGet("postulantes")]
        //[HttpGet("postulantes/{id}")]
        //public async Task<IActionResult> Applications(Guid id)
        //{
        //    var user = await GetCurrentUserAsync();

        //    var model = await _context.Companies
        //        .Where(x => x.Id == id)
        //        .Select(x => new ApplicationsViewModel
        //        {
        //            Company = x.Name,
        //            CompanyLogo = string.IsNullOrEmpty(x.User.Picture) ? "/images/demo/company.jpg" : x.User.Picture,
        //            JobOffers = x.JobOffers
        //            .Select(y => new JobApplicationViewModel
        //            {
        //                Id = y.Id,
        //                Position = y.Position,
        //                Area = y.Area,
        //                Applications = y.JobOfferApplications.Count
        //            }).ToList(),
        //            Sector = x.Sector.Description
        //        }).FirstOrDefaultAsync();

        //    return View(model);
        //}

        //[Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
        //[HttpGet("postulantes/get")]
        //public async Task<IActionResult> GetApplications(Guid id)
        //{
        //    var paginationParameter = GetDataTablePaginationParameter();

        //    var query = _context.JobOfferApplications
        //        .Where(x => x.JobOfferId == id).AsQueryable();

        //    var filterRecordsAsync = query.CountAsync();

        //    switch (paginationParameter.SortField)
        //    {
        //        default:
        //            query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Date) : query.OrderBy(q => q.Date);
        //            break;
        //    }

        //    var pagedList = await query.Select(x => new
        //    {
        //        id = $"{x.JobOfferId}|{x.StudentId}",
        //        code = x.Student.User.UserName,
        //        name = x.Student.User.FullName,
        //        career = x.Student.Career.Name,
        //        year = x.Student.CurrentAcademicYear,
        //        meritType = CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.VALUES[x.Student.CurrentMeritType],
        //        status = ConstantHelpers.ApplicationStatus.VALUES[x.Status]
        //        //cv = ""
        //        //grade = x.AcademicSummaries.OrderByDescending(y => y.Term.Name).Select(y => y.WeightedAverageCumulative).FirstOrDefault()
        //    }).Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage).ToListAsync();

        //    var filterRecords = await filterRecordsAsync;

        //    var result = GetDataTablePaginationObject(filterRecords, pagedList);

        //    return Ok(result);
        //}

        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
        [HttpGet("postulaciones")]
        public IActionResult Applications(Guid id) => View(id);

        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
        [HttpGet("postulaciones/get")]
        public async Task<IActionResult> GetApplications(string careersv2, string searchValue, Guid id, string startDate, string endDate)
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
            var careers = JsonConvert.DeserializeObject<List<Guid>>(careersv2);
            var coordi = await VerifyCoordinatorUser();


            if (coordi.Item1)
            {
                if (careers != null)
                {
                    if (careers.Contains(Guid.Empty))
                    {
                        careers = coordi.Item2;
                    }
                    else
                    {
                        careers = careers.Where(x => coordi.Item2.Contains(x)).ToList();
                    }
                }
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _jobOfferApplicationService.GetByJobOfferDatatable(sentParameters, careers, id, StartDate, EndDate, searchValue);
            return Ok(result);
        }
        [HttpGet("generar-cv/{studentId}")]
        public async Task<IActionResult> GetDescriptionCV(Guid studentId)
        {

            var student = await _studentService.GetWithIncludes(studentId);

            //var lstStudentAcademicEducations = await _studentAcademicEducationService.GetAllByStudentTemplate(student.Id);
            //var lstStudentExperiences = await _studentExperienceService.GetAllByStudentTemplate(student.Id);
            //var lstStudentAbilities = await _studentAbilityService.GetAllByStudentTemplate(student.Id);
            //var lstFormationDegrees = await _registryPatternService.GetAllByStudentTemplate(student.Id);
            //var lstStudentCertificates = await _studentCertificateService.GetAllByStudentTemplate(student.Id);
            //var lstStudentLanguages = await _studentLanguageService.GetAllByStudentTemplate(student.Id);
            //var lstStudentWorkExperiences = await _studentExperienceService.GetAllByStudentTemplate(student.Id);

            var curriculumVitae = await _curriculumVitaeService.GetByStudent(student.Id);
            if (curriculumVitae != null)
            {
                //var model = new AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates.ProfileDetailTemplate.TemplateDataCV();
                //model.Image = (String.IsNullOrEmpty(student.User.Picture)) ? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images/demo/user.png") : student.User.Picture;
                //model.FullName = student.User.FullName;
                //model.Birthday = student.User.BirthDate.ToLocalDateFormat();
                //model.Career = student.Career.Name;
                //model.Phone = student.User.PhoneNumber;
                //model.Address = student.User.Address;
                //model.Email = student.User.Email;
                //model.DNI = student.User.Dni;
                //model.CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[student.User.CivilStatus];
                //model.Sex = ConstantHelpers.SEX.VALUES[student.User.Sex];
                //model.Description = (curriculumVitae != null) ? curriculumVitae.Description : "";
                //model.LstAcademicFormationDates = lstStudentAcademicEducations;
                //model.LstDegreeDates = lstFormationDegrees;
                //model.LstCertificateDates = lstStudentCertificates;
                //model.LstAbilityDates = lstStudentAbilities;
                //model.LstLanguageDates = lstStudentLanguages;
                //model.LstExperienceDates = lstStudentWorkExperiences;


                //GlobalSettings globalSettings = new GlobalSettings
                //{
                //    ColorMode = ColorMode.Color,
                //    Orientation = Orientation.Portrait,
                //    PaperSize = PaperKind.A4,
                //    Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
                //    DocumentTitle = "CV"
                //};

                //string viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Student/Views/Curriculum/CV{curriculumVitae.Type}.cshtml", model);
                //ObjectSettings objectSettings = new ObjectSettings
                //{
                //    HtmlContent = viewToString,
                //    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\student\curriculum\fontawesome.css"), },
                //};
                //HtmlToPdfDocument pdf = new HtmlToPdfDocument()
                //{
                //    GlobalSettings = globalSettings,
                //    Objects = { objectSettings }
                //};
                //byte[] fileByte = _dinkConverter.Convert(pdf);
                ////HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=false; path=/";
                //return File(fileByte, "application/pdf");
                var fileNameToDownload = "";
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    var stream = await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.CURRICULUM, curriculumVitae.File);

                    stream.CopyTo(mem);
                    var fileByte = mem.ToArray();

                    string mimeType = "";
                    string extension = "";
                    switch (Path.GetExtension(curriculumVitae.File))
                    {
                        case ".doc":
                            mimeType = "application/msword";
                            extension = ".doc";
                            break;
                        case ".dot":
                            mimeType = "application/msword";
                            extension = ".dot";
                            break;
                        case ".docx":
                            mimeType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                            extension = ".docx";
                            break;
                        case ".dotx":
                            mimeType = "application/vnd.openxmlformats-officedocument.wordprocessingml.template";
                            extension = ".dotx";
                            break;
                        case ".pdf":
                            mimeType = "application/pdf";
                            extension = ".pdf";
                            break;

                    }
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(fileByte, mimeType, $"{curriculumVitae.Student.User.FullName}_CV.{extension}");


                    //fileNameToDownload = $"{curriculumVitae.Student.User.FullName}_CV{Path.GetExtension(curriculumVitae.File)}";


                    //byte[] bytes = fs.ToArray();

                    //var text = $"attachment;filename=\"{fileNameToDownload.Normalize().Replace(' ', '_')}\"";
                    //HttpContext.Response.Headers["Content-Disposition"] = text;
                    //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    //mem.Position = 0;
                    //mem.CopyTo(HttpContext.Response.Body);
                    ////HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";


                }
                //return Ok();
            }
            else
            {
                return BadRequest("No se encontró un CV para el estudiante");
            }


        }

        [HttpGet("descargar/{cid}")]
        public async Task Donwload(Guid cid)
        {
            var jobbOffer = await _jobOfferService.Get(cid);
            var fileName = jobbOffer.Document;
            await AKDEMIC.CORE.Helpers.GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.JOB_OFFERS, fileName);

        }

        [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
        [HttpGet("postulaciones/get-excel")]
        public async Task<IActionResult> GetApplicationsExcel(string searchValue, Guid id, string startDate, string endDate)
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

            var result = await _jobOfferApplicationService.GetByJobOfferData(id, StartDate, EndDate, searchValue);

            var dt = new DataTable
            {
                TableName = $"Listado"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Alumno");
            dt.Columns.Add("Escuela");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Obs.");
            dt.Columns.Add("Estado");

            foreach (var item in result)
                dt.Rows.Add(
                    item.code,
                    item.name,
                    item.career,
                    item.year,
                    item.company,
                    item.meritType,
                    item.status
                    );

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Postulantes de oferta laboral.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado postulantes", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
