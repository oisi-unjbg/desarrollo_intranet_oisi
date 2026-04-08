using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Extensions;
using Microsoft.AspNetCore.Hosting;
using DinkToPdf.Contracts;
using ClosedXML.Excel;
using System.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENROLLMENT.Model;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/periodos")]
    public class TermController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ITermService _termService;
        private readonly IResolutionService _resolutionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IAcademicCalendarDateService _academicCalendarDateService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IAdmissionTypeDescountService _admissionTypeDescountService;
        private readonly IConfigurationService _configurationService;

        private readonly IActionContextAccessor _accessor;

        public TermController(
            IDataTablesService dataTablesService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IWebHostEnvironment hostingEnvironment,
            ITermService termService,
            IResolutionService resolutionService,
            IClassScheduleService classScheduleService,
            IAcademicCalendarDateService academicCalendarDateService,
            IAdmissionTypeService admissionTypeService,
            IAdmissionTypeDescountService admissionTypeDescountService,
            IConfigurationService configurationService,
            IActionContextAccessor accessor
            ) : base(dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _termService = termService;
            _storageCredentials = storageCredentials;
            _resolutionService = resolutionService;
            _classScheduleService = classScheduleService;
            _academicCalendarDateService = academicCalendarDateService;
            _admissionTypeService = admissionTypeService;
            _admissionTypeDescountService = admissionTypeDescountService;
            _configurationService = configurationService;
            _accessor = accessor;
        }

        /// <summary>
        /// Retorna la vista inicial de Periodos Académicos.
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista completa de periodos académicos existentes.
        /// </summary>
        /// <returns>Objeto con la lista de periodos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTerms(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _termService.GetTermsDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de creación de nuevo periodo académico
        /// </summary>
        /// <returns>Vista de nuevo periodo académico</returns>
        [HttpGet("registrar")]
        public async Task<IActionResult> Add()
        {
            var accessIp = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.General.ADMINISTRATOR_ACCESS_IP);
            if (!string.IsNullOrEmpty(accessIp) && accessIp != "0.0.0.0")
            {
                var iPAddress = GetRequestIP();
                if (iPAddress != accessIp)
                {
                    ErrorToastMessage("Debe acceder desde la IP configurada");
                    return RedirectToAction("Index");
                }
            }
            return View();
        }

        /// <summary>
        /// Método para registrar un nuevo periodo académico.
        /// </summary>
        /// <param name="model">Objeto con los datos del periodo académico</param>
        /// <returns>Redirige a vista de edición de periodo</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Add(AddTermViewModel model)
        {
            var accessIp = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.General.ADMINISTRATOR_ACCESS_IP);
            if (!string.IsNullOrEmpty(accessIp) && accessIp != "0.0.0.0")
            {
                var iPAddress = GetRequestIP();
                if (iPAddress != accessIp)
                {
                    ErrorToastMessage("Debe acceder desde la IP configurada");
                    return RedirectToAction("Index");
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            if (model.ResolutionFile == null)
            {
                ModelState.AddModelError("AddCurriculumViewModel.ResolutionFile", "Debe ingresar un archivo PDF");
                return View(model);
            }

            var termName = model.Year + "-" + model.Number;

            var term = new Term
            {
                RelationId = $"{model.Year}{model.Number}",
                Name = termName,
                Year = model.Year,
                Number = model.Number,
                MinGrade = model.MinGrade,
                AbsencePercentage = model.AbsencePercentage,
                StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate).AddDays(1).AddSeconds(-1),

                PreEnrollmentStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.PreEnrollmentStartDate),
                PreEnrollmentEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.PreEnrollmentEndDate).AddDays(1).AddSeconds(-1),

                EnrollmentStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EnrollmentStartDate),
                EnrollmentEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EnrollmentEndDate).AddDays(1).AddSeconds(-1),

                ClassStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ClassStartDate),
                ClassEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ClassEndDate).AddDays(1).AddSeconds(-1),

                ResolutionNumber = model.Resolution,
                ResolutionDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),

                ComplementaryEnrollmentStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ComplementaryEnrollmentStartDate),
                ComplementaryEnrollmentEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ComplementaryEnrollmentEndDate).AddDays(1).AddSeconds(-1),

                RectificationStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RectificationStartDate),
                RectificationEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RectificationEndDate).AddDays(1).AddSeconds(-1),

                IsSummer = model.IsSummer
            };

            if (term.PreEnrollmentStartDate < term.StartDate || term.EnrollmentStartDate > term.EndDate
                || term.EnrollmentStartDate < term.StartDate || term.EnrollmentStartDate > term.EndDate
                || term.EnrollmentEndDate < term.StartDate || term.EnrollmentEndDate > term.EndDate
                || term.ClassStartDate < term.StartDate || term.ClassStartDate > term.EndDate
                || term.ClassEndDate < term.StartDate || term.ClassEndDate > term.EndDate
                || term.ComplementaryEnrollmentStartDate < term.StartDate || term.ComplementaryEnrollmentEndDate > term.EndDate)
            {
                ModelState.AddModelError("AddCurriculumViewModel.Year", "Las fechas deben estar dentro del rango del periodo académico");
                return View(model);
            }

            if (await _termService.GetTermByName(term.Name))
            {
                ModelState.AddModelError("AddCurriculumViewModel.Year", "Ya existe un periodo académico con ese año y número");
                return View(model);
            }

            if (await IsInvalidDateRange(term))
            {
                ModelState.AddModelError("AddCurriculumViewModel.StartDate", "El rango de fechas coincide con otro periodo");
                return View(model);
            }

            if (term.StartDate <= DateTime.UtcNow && DateTime.UtcNow <= term.EndDate)
            {
                term.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE;
                var active = await _termService.GetActiveTerm();
                if (active != null)
                {
                    active.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.FINISHED;
                    await _termService.Update(active);
                }
            }

            var storage = new CloudStorageService(_storageCredentials);
            term.ResolutionFile = await storage.UploadFile(model.ResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                Path.GetExtension(model.ResolutionFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);

            await _termService.InsertTerm(term);

            return RedirectToAction("Edit", new { id = term.Id });
        }
        /// <summary>
        /// Retorna la vista de edición del periodo académico
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Vista de edición del periodo</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var isIntegrated = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM));
            var terms = await _termService.GetTermByIdList(id);

            var model = terms
                .Select(t => new EditTermViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    StartDate = $"{t.StartDate.ToLocalDateFormat()}",
                    EndDate = $"{t.EndDate.ToLocalDateFormat()}",
                    PreEnrollmentStartDate = $"{t.PreEnrollmentStartDate.ToLocalDateFormat()}",
                    PreEnrollmentEndDate = $"{t.PreEnrollmentEndDate.ToLocalDateFormat()}",
                    EnrollmentStartDate = $"{t.EnrollmentStartDate.ToLocalDateFormat()}",
                    EnrollmentEndDate = $"{t.EnrollmentEndDate.ToLocalDateFormat()}",
                    ClassStartDate = $"{t.ClassStartDate.ToLocalDateFormat()}",
                    ClassEndDate = $"{t.ClassEndDate.ToLocalDateFormat()}",
                    ComplementaryEnrollmentStartDate = $"{t.ComplementaryEnrollmentStartDate.ToLocalDateFormat()}",
                    ComplementaryEnrollmentEndDate = $"{t.ComplementaryEnrollmentEndDate.ToLocalDateFormat()}",
                    RectificationStartDate = $"{t.RectificationStartDate.ToLocalDateFormat()}",
                    RectificationEndDate = $"{t.RectificationEndDate.ToLocalDateFormat()}",

                    MinGrade = t.MinGrade,
                    AbsencePercentage = t.AbsencePercentage,

                    Resolution = t.ResolutionNumber,
                    ResolutionDate = $"{t.ResolutionDate.ToLocalDateFormat()}",
                    ResolutionFile = null,
                    ResolutionFileUrl = t.ResolutionFile,

                    IsSummer = t.IsSummer,
                    IsIntegrated = isIntegrated
                }).FirstOrDefault();

            return View(model);
        }
        /// <summary>
        /// Método para actualizar los datos del periodo académico
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <param name="model">Parámetros actualizados del periodo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, EditTermViewModel model)
        {
            if (model.ResolutionFile == null) return BadRequest("Debe ingresar un archivo de resolución de cambio.");

            if (!ModelState.IsValid) return BadRequest("Por favor, revise la información ingresada.");

            var term = await _termService.Get(id);
            if (term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.FINISHED) return BadRequest("El periodo académico no puede ser modificado");
            var classEndDateChanged = false;

            //var oldDateModified = false;

            //if (term.StartDate >= DateTime.UtcNow)
            term.StartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            //else if (term.StartDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartDate).Date) oldDateModified = true;

            //if (term.EndDate >= DateTime.UtcNow)
            term.EndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate).AddDays(1).AddSeconds(-1);
            //else if (term.EndDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndDate).Date) oldDateModified = true;

            //if (term.PreEnrollmentStartDate >= DateTime.UtcNow)
            term.PreEnrollmentStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.PreEnrollmentStartDate);
            //else if (term.PreEnrollmentStartDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.PreEnrollmentStartDate).Date) oldDateModified = true;

            //if (term.PreEnrollmentEndDate >= DateTime.UtcNow)
            term.PreEnrollmentEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.PreEnrollmentEndDate).AddDays(1).AddSeconds(-1);
            //else if (term.PreEnrollmentEndDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.PreEnrollmentEndDate).Date) oldDateModified = true;

            //if (term.EnrollmentStartDate >= DateTime.UtcNow)
            term.EnrollmentStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EnrollmentStartDate);
            //else if (term.EnrollmentStartDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EnrollmentStartDate).Date) oldDateModified = true;

            //if (term.EnrollmentEndDate >= DateTime.UtcNow)
            term.EnrollmentEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EnrollmentEndDate).AddDays(1).AddSeconds(-1);
            //else if (term.EnrollmentEndDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EnrollmentEndDate).Date) oldDateModified = true;

            //if (term.ClassStartDate >= DateTime.UtcNow)
            term.ClassStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ClassStartDate);
            //else if (term.ClassStartDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ClassStartDate).Date) oldDateModified = true;

            //if (term.ClassEndDate >= DateTime.UtcNow)
            var classEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ClassEndDate).AddDays(1).AddSeconds(-1);

            if (classEndDate.Date != term.ClassEndDate.Date)
                classEndDateChanged = true;

            term.ClassEndDate = classEndDate;

            //else if (term.ClassEndDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ClassEndDate).Date) oldDateModified = true;

            //if (term.ComplementaryEnrollmentStartDate >= DateTime.UtcNow)
            term.ComplementaryEnrollmentStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ComplementaryEnrollmentStartDate);
            //else if (term.ComplementaryEnrollmentStartDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ComplementaryEnrollmentStartDate).Date) oldDateModified = true;

            //if (term.ComplementaryEnrollmentEndDate >= DateTime.UtcNow)
            term.ComplementaryEnrollmentEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ComplementaryEnrollmentEndDate).AddDays(1).AddSeconds(-1);
            //else if (term.ComplementaryEnrollmentEndDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ComplementaryEnrollmentEndDate).Date) oldDateModified = true;

            //if (term.RectificationStartDate >= DateTime.UtcNow)
            term.RectificationStartDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RectificationStartDate);
            //else if (term.RectificationStartDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RectificationStartDate).Date) oldDateModified = true;

            //if (term.RectificationEndDate >= DateTime.UtcNow)
            term.RectificationEndDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RectificationEndDate).AddDays(1).AddSeconds(-1);
            //else if (term.RectificationEndDate.Date != CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.RectificationEndDate).Date) oldDateModified = true;

            //if (oldDateModified && term.Status != CORE.Helpers.ConstantHelpers.TERM_STATES.INACTIVE) return BadRequest("No puede modificar fechas pasadas del periodo");

            term.ResolutionNumber = model.Resolution;
            term.ResolutionDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate);

            if (await IsInvalidDateRange(term)) return BadRequest("El rango de fechas coincide con otro periodo");

            if (term.StartDate <= DateTime.UtcNow && DateTime.UtcNow <= term.EndDate)
                term.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE;

            if (model.ResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(term.ResolutionFile))
                    await storage.TryDelete(term.ResolutionFile, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);

                term.ResolutionFile = await storage.UploadFile(model.ResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                    Path.GetExtension(model.ResolutionFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);

                var resolution = new Resolution
                {
                    TableName = "Terms",
                    KeyValue = term.Id,
                    Description = $"Periodo académico {term.Name}",
                    Number = model.Resolution,
                    IssueDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                    FilePath = term.ResolutionFile
                };
                await _resolutionService.AddAsync(resolution);
            }

            await _termService.Update(term);

            if (classEndDateChanged && term.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                await _classScheduleService.CompleteClassesToActiveTerm();

            return Ok();
        }
        /// <summary>
        /// Retorna la vista informativa con los datos del periodo académico
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Vista de detalle del periodo</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var model = (await _termService.GetTermByIdList(id))
                .Select(t => new EditTermViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    StartDate = $"{t.StartDate:dd/MM/yyyy}",
                    EndDate = $"{t.EndDate:dd/MM/yyyy}",
                    PreEnrollmentStartDate = $"{t.PreEnrollmentStartDate:dd/MM/yyyy}",
                    PreEnrollmentEndDate = $"{t.PreEnrollmentEndDate:dd/MM/yyyy}",
                    EnrollmentStartDate = $"{t.EnrollmentStartDate:dd/MM/yyyy}",
                    EnrollmentEndDate = $"{t.EnrollmentEndDate:dd/MM/yyyy}",
                    ClassStartDate = $"{t.ClassStartDate:dd/MM/yyyy}",
                    ClassEndDate = $"{t.ClassEndDate:dd/MM/yyyy}",
                    MinGrade = t.MinGrade,
                    AbsencePercentage = t.AbsencePercentage,
                    IsSummer = t.IsSummer,
                    Resolution = t.ResolutionNumber,
                    ResolutionDate = $"{t.ResolutionDate:dd/MM/yyyy}",
                    ResolutionFile = null,
                    ResolutionFileUrl = t.ResolutionFile,

                }).FirstOrDefault();

            return View(model);
        }

        /// <summary>
        /// Método para eliminar un periodo académico.
        /// </summary>
        /// <param name="id">Id del periodo académico a eliminar.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            Term term = await _termService.Get(id);
            if (term.Status != ConstantHelpers.TERM_STATES.INACTIVE) return BadRequest();
            await _termService.DeleteTerm(term);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de fechas académicas registradas en el periodo académico
        /// </summary>
        /// <param name="id">Id del periodo académicoo</param>
        /// <returns>Objeto con la lista de fechas</returns>
        [HttpGet("calendario/{id}/fecha/get")]
        public async Task<IActionResult> GetDates(Guid id)
        {
            var term = await _termService.Get(id);

            var result = await _academicCalendarDateService.GetAcademicCalendarDates(id, term);

            return Ok(result);
        }
        /// <summary>
        /// Método para insertar una nueva fecha al calendario académico
        /// </summary>
        /// <param name="model">Parámetros de la nueva fecha</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("fecha/crear")]
        public async Task<IActionResult> AddDate(DateViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var academicCalendarDate = new AcademicCalendarDate
            {
                Name = model.Name,
                TermId = model.Term,
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                IsRange = model.IsRange,
                EndDate = model.IsRange ? ConvertHelpers.DatepickerToUtcDateTime(model.EndDate).AddDays(1).AddSeconds(-1) : ConvertHelpers.DatepickerToUtcDateTime(model.StartDate).AddDays(1).AddSeconds(-1),
                //ProcedureId = model.Procedure
            };

            await _academicCalendarDateService.Insert(academicCalendarDate);

            return Ok();
        }
        /// <summary>
        /// Método para obtener los datos de la fecha para su edición
        /// </summary>
        /// <param name="id">Id de la fecha del calendario académico</param>
        /// <returns>Objeto con la información de la fecha</returns>
        [HttpGet("fecha/editar/{id}")]
        public async Task<IActionResult> GetDate(Guid id)
        {
            var calendarDetail = await _academicCalendarDateService.GetDateTerm(id);

            return Ok(calendarDetail);
        }
        /// <summary>
        /// Método para actualizar los datos de la fecha del calendario académico
        /// </summary>
        /// <param name="model">Parámetros actualizados de la fecha</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("fecha/editar")]
        public async Task<IActionResult> EditDate(DateViewModel model)
        {
            var academicCalendarDetail = await _academicCalendarDateService.Get(model.Id);

            academicCalendarDetail.Name = model.Name;
            academicCalendarDetail.TermId = model.Term;
            academicCalendarDetail.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            academicCalendarDetail.IsRange = model.IsRange;
            academicCalendarDetail.EndDate = model.IsRange ? ConvertHelpers.DatepickerToUtcDateTime(model.EndDate).AddDays(1).AddSeconds(-1) : ConvertHelpers.DatepickerToUtcDateTime(model.StartDate).AddDays(1).AddSeconds(-1);
            //academicCalendarDetail.ProcedureId = model.Procedure;

            await _academicCalendarDateService.Update(academicCalendarDetail);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar una fecha del calendario académico
        /// </summary>
        /// <param name="id">Id de la fecha</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("fecha/eliminar")]
        public async Task<IActionResult> DeleteDate(Guid id)
        {
            var academicCalendarDetail = await _academicCalendarDateService.Get(id);
            await _academicCalendarDateService.Delete(academicCalendarDetail);
            return Ok();
        }
        /// <summary>
        /// Método para descargar el calendario académico del periodo en formato PDF
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("calendario/{id}/pdf")]
        public async Task<IActionResult> AcademicCalendarPdf(Guid id)
        {
            var term = await _termService.Get(id);

            var model = new AcademicCalendarViewModel
            {
                Term = term.Name,
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

            var dates = await _academicCalendarDateService.GetAcademicCalendarDatesForTerm(id);

            model.Dates = dates
                .Select(x => new AcademicCalendarDateViewModel
                {
                    Activity = x.Name,
                    Date = x.IsRange ? $"{x.StartDate.ToLocalDateFormat()} - {x.EndDate.ToLocalDateFormat()}" : x.StartDate.ToLocalDateFormat(),
                    StartDate = x.StartDate
                }).ToList();

            model.Dates.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Inicio del Periodo Académico",
                Date = $"{term.StartDate:dd/MM/yyyy}",
                StartDate = term.StartDate
            });

            model.Dates.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Fin del Periodo Académico",
                Date = $"{term.EndDate:dd/MM/yyyy}",
                StartDate = term.EndDate
            });

            model.Dates.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Matrícula de Estudiantes",
                Date = $"{term.EnrollmentStartDate:dd/MM/yyyy} - {term.EnrollmentEndDate:dd/MM/yyyy}",
                StartDate = term.EnrollmentStartDate
            });

            model.Dates.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Inicio de Clases",
                Date = $"{term.ClassStartDate:dd/MM/yyyy}",
                StartDate = term.ClassStartDate
            });

            model.Dates.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Fin de Clases",
                Date = $"{term.ClassEndDate:dd/MM/yyyy}",
                StartDate = term.ClassEndDate
            });

            model.Dates = model.Dates.OrderBy(x => x.StartDate).ThenBy(x => x.Activity).ToList();

            //return View(model);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Calendario Academico"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Term/AcademicCalendarPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }
        /// <summary>
        /// Método para descargar el calendario académico del periodo en formato Excel
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("calendario/{id}/excel")]
        public async Task<IActionResult> AcademicCalendarExcel(Guid id)
        {
            var dates = await _academicCalendarDateService.GetAcademicCalendarDatesForTerm(id);
            var model = new List<AcademicCalendarDateViewModel>();
            var term = await _termService.Get(id);

            model = dates
                .Select(x => new AcademicCalendarDateViewModel
                {
                    Activity = x.Name,
                    Date = x.IsRange ? $"{x.StartDate.ToLocalDateFormat()} - {x.EndDate.ToLocalDateFormat()}" : x.StartDate.ToLocalDateFormat(),
                    StartDate = x.StartDate
                }).ToList();

            model.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Inicio del Periodo Académico",
                Date = $"{term.StartDate:dd/MM/yyyy}",
                StartDate = term.StartDate
            });

            model.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Fin del Periodo Académico",
                Date = $"{term.EndDate:dd/MM/yyyy}",
                StartDate = term.EndDate
            });

            model.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Matrícula de Estudiantes",
                Date = $"{term.EnrollmentStartDate:dd/MM/yyyy} - {term.EnrollmentEndDate:dd/MM/yyyy}",
                StartDate = term.EnrollmentStartDate
            });

            model.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Inicio de Clases",
                Date = $"{term.ClassStartDate:dd/MM/yyyy}",
                StartDate = term.ClassStartDate
            });

            model.Add(new AcademicCalendarDateViewModel
            {
                Activity = "Fin de Clases",
                Date = $"{term.ClassEndDate:dd/MM/yyyy}",
                StartDate = term.ClassEndDate
            });

            model = model.OrderBy(x => x.StartDate).ThenBy(x => x.Activity).ToList();

            var dt = new DataTable
            {
                TableName = "CRONOGRAMA DE ACTIVIDADES"
            };

            dt.Columns.Add("ACTIVIDADES");
            dt.Columns.Add("FECHAS");

            foreach (var item in model)
            {
                dt.Rows.Add(item.Activity, item.Date);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Cronograma de Actividades Academicas {term.Name}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"CRONOGRAMA DE ACTIVIDADES ACADÉMICAS {term.Name}", null);
                //ws.AddHeaderToWorkSheet($"CRONOGRAMA DE ACTIVIDADES ACADÉMICAS {term.Name}", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Método para descargar la resolución adjunta al periodo académico
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Archivo adjunto</returns>
        [HttpGet("descargar/{id}")]
        public async Task DownloadResolution(Guid id)
        {
            var term = await _termService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, term.ResolutionFile);

                // Download file             
                var fileName = $"{term.ResolutionNumber}.pdf";
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
        /// <summary>
        /// Retorna la lista de modalidades de admisión y sus descuentos respectivos en el periodo
        /// </summary>
        /// <param name="id">Id del periodo académico</param>
        /// <returns>Objeto con la lista de modalidades de admisión</returns>
        [HttpGet("modalidades/{id}/get")]
        public async Task<IActionResult> GetAdmissionTypes(Guid id)
        {
            var term = await _termService.Get(id);

            var result = await _admissionTypeService.GetAdmissionTypesTerm(term.Id);

            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar la lista de descuentos aplicados a las modalidades de admisión en el periodo académico
        /// </summary>
        /// <param name="model">Parámetros con la lista de modalidades actualizadas</param>
        /// <returns>Cóodigo de estado HTTP</returns>
        [HttpPost("modalidades/actualizar")]
        public async Task<IActionResult> UpdateDescounts(UpdateDescountsViewModel model)
        {
            var admissionTypesDescount = new List<AdmissionTypeDescount>();

            if (model.AdmissionTypes != null)
            {
                foreach (var item in model.AdmissionTypes)
                {
                    var admissionTypeDescount = new AdmissionTypeDescount
                    {
                        AdmissionTypeId = item.Id,
                        Descount = item.Descount,
                        TermId = model.Id
                    };

                    admissionTypesDescount.Add(admissionTypeDescount);
                }

                var existingDescounts = await _admissionTypeDescountService.GetAdmissionTypeDescountByTermId(model.Id);
                _admissionTypeDescountService.RemoveRange(existingDescounts);

                await _admissionTypeDescountService.InsertRange(admissionTypesDescount);
            }

            return Ok();
        }

        #region Helpers
        /// <summary>
        /// Método utilizado para validar que no exista cruce de fechas con otro periodo academico existente.
        /// </summary>
        /// <param name="term">Periodo académico a ser validado.</param>
        /// <returns>Valor bool</returns>
        private async Task<bool> IsInvalidDateRange(Term term)
        {
            return await _termService.IsInvalidDateRange(term);
        }


        private string GetRequestIP(bool tryUseXForwardHeader = true)
        {
            string ip = null;

            // todo support new "Forwarded" header (2014) https://en.wikipedia.org/wiki/X-Forwarded-For

            // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
            // for 99% of cases however it has been suggested that a better (although tedious)
            // approach might be to read each IP from right to left and use the first public IP.
            // http://stackoverflow.com/a/43554000/538763
            //
            if (tryUseXForwardHeader)
            {
                var csvList = GetHeaderValueAs<string>("X-Forwarded-For");
                ip = SplitCsv(csvList).FirstOrDefault();
            }

            // RemoteIpAddress is always null in DNX RC1 Update1 (bug).
            if (string.IsNullOrWhiteSpace(ip) && _accessor.ActionContext.HttpContext?.Connection?.RemoteIpAddress != null)
                ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();

            if (string.IsNullOrWhiteSpace(ip))
                ip = GetHeaderValueAs<string>("REMOTE_ADDR");

            // _httpContextAccessor.HttpContext?.Request?.Host this is the local host.

            if (string.IsNullOrWhiteSpace(ip))
                throw new Exception("Unable to determine caller's IP.");

            return ip;
        }

        private T GetHeaderValueAs<T>(string headerName)
        {
            StringValues values;

            if (_accessor.ActionContext.HttpContext?.Request?.Headers?.TryGetValue(headerName, out values) ?? false)
            {
                string rawValues = values.ToString();   // writes out as Csv when there are multiple.

                if (!string.IsNullOrWhiteSpace(rawValues))
                    return (T)Convert.ChangeType(values.ToString(), typeof(T));
            }
            return default(T);
        }

        private static List<string> SplitCsv(string csvList, bool nullOrWhitespaceInputReturnsNull = false)
        {
            if (string.IsNullOrWhiteSpace(csvList))
                return nullOrWhitespaceInputReturnsNull ? null : new List<string>();

            return csvList
                .TrimEnd(',')
                .Split(',')
                .AsEnumerable<string>()
                .Select(s => s.Trim())
                .ToList();
        }
        #endregion
    }
}
