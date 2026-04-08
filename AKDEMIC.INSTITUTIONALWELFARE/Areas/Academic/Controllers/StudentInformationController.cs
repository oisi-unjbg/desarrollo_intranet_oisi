using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Academic.ViewModels.StudentInformation;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AutoMapper;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Academic.Controllers
{
    [Area("Academic")]
    [Route("academico/alumnos")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.SOCIAL_SERVICE + "," + ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    public class StudentInformationController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IAcademicHistoryDocumentService _academicHistoryDocumentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IResolutionService _resolutionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IClassStudentService _classStudentService;
        private readonly IPostulantService _postulantService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ICareerService _careerService;
        private readonly IEnrollmentReservationService _enrollmentReservationService;
        private readonly IStudentObservationService _studentObservationService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IRecordHistoryService _recordHistoryService;
        private readonly IConfigurationService _configurationService;
        private readonly IDirectedCourseService _directedCourseService;
        private readonly ICourseTermService _courseTermService;
        private readonly IInvoiceService _invoiceService;
        private readonly IConceptService _conceptService;
        private readonly IPaymentService _paymentService;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IAcademicRecordDepartmentService _academicRecordDepartmentService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly IProcedureService _procedureService;
        private readonly ITextSharpService _pdfSharpService;
        private readonly IStudentIncomeScoreService _studentIncomeScoreService;

        public StudentInformationController(AkdemicContext context, UserManager<ApplicationUser> userManager,
            IConverter dinkConverter, IViewRenderService viewRenderService, IWebHostEnvironment environment,
            IOptions<CloudStorageCredentials> storageCredentials,
            IStudentService studentService,
            IDataTablesService dataTablesService,
            IAcademicHistoryDocumentService academicHistoryDocumentService,
            IMapper mapper,
            IUserService userService,
            ITermService termService,
            IAcademicYearCourseService academicYearCourseService,
            IStudentSectionService studentSectionService,
            IResolutionService resolutionService,
            IClassScheduleService classScheduleService,
            IClassStudentService classStudentService,
            IPostulantService postulantService,
            IAcademicSummariesService academicSummariesService,
            IAcademicHistoryService academicHistoryService,
            IAcademicProgramService academicProgramService,
            ICareerService careerService,
            IEnrollmentReservationService enrollmentReservationService,
            IStudentObservationService studentObservationService,
            IRegistryPatternService registryPatternService,
            IRecordHistoryService recordHistoryService,
            IConfigurationService configurationService,
            IDirectedCourseService directedCourseService,
            ICourseTermService courseTermService,
            IInvoiceService invoiceService,
            IConceptService conceptService,
            IPaymentService paymentService,
            IProcedureDependencyService procedureDependencyService,
            IAcademicRecordDepartmentService academicRecordDepartmentService,
            IUserProcedureService userProcedureService,
            IProcedureRequirementService procedureRequirementService,
            IProcedureService procedureService,
            ITextSharpService pdfSharpService,
            IStudentIncomeScoreService studentIncomeScoreService) : base(context, userManager, userService, termService, dataTablesService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _studentService = studentService;
            _mapper = mapper;
            _academicYearCourseService = academicYearCourseService;
            _studentSectionService = studentSectionService;
            _resolutionService = resolutionService;
            _classScheduleService = classScheduleService;
            _classStudentService = classStudentService;
            _postulantService = postulantService;
            _academicSummariesService = academicSummariesService;
            _academicHistoryService = academicHistoryService;
            _academicProgramService = academicProgramService;
            _careerService = careerService;
            _academicHistoryDocumentService = academicHistoryDocumentService;
            _enrollmentReservationService = enrollmentReservationService;
            _studentObservationService = studentObservationService;
            _registryPatternService = registryPatternService;
            _recordHistoryService = recordHistoryService;
            _configurationService = configurationService;
            _directedCourseService = directedCourseService;
            _courseTermService = courseTermService;
            _invoiceService = invoiceService;
            _conceptService = conceptService;
            _paymentService = paymentService;
            _procedureDependencyService = procedureDependencyService;
            _academicRecordDepartmentService = academicRecordDepartmentService;
            _userProcedureService = userProcedureService;
            _procedureRequirementService = procedureRequirementService;
            _procedureService = procedureService;
            _pdfSharpService = pdfSharpService;
            _studentIncomeScoreService = studentIncomeScoreService;
        }

        /// <summary>
        /// Obtiene la situacion academica
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de estudiantes segun los filtros
        /// </summary>
        /// <param name="faculty">Identificador de Facultad</param>
        /// <param name="career">Identificador de Escuela Profesional</param>
        /// <param name="academicProgram">Identificador de Programa Academico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, Guid academicProgram, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                var userId = _userManager.GetUserId(User);
                var careers = await _careerService.GetCareerByUserCoordinatorId(userId);
                career = careers.Any() ? careers.FirstOrDefault().Id : Guid.Empty;

                var result = await _studentService.GetStudentsByFacultyAndCareerAndAcademicProgramDatatable(sentParameters, null, career, null, search);
                return Ok(result);
            }
            else
            {
                var result = await _studentService.GetStudentsByFacultyAndCareerAndAcademicProgramDatatable(sentParameters, faculty, career, academicProgram, search,User);
                return Ok(result);
            }
        }

        /// <summary>
        /// Obtiene la vista parcial de la situacion del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/estudiante/situacion")]
        public IActionResult _StudentSituation(Guid id)
        {
            return PartialView(id);
        }

        /// <summary>
        /// Obtiene la vista parcial del Historial del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/estudiante/historial")]
        public IActionResult _StudentRecord(Guid id)
        {
            return PartialView(id);
        }

        /// <summary>
        /// Busca en los estudiantes por el termino de busqueda
        /// </summary>
        /// <param name="term">Texto de busqueda</param>
        /// <returns>Retorna una lista para un select de busqueda</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var students = await _studentService.SearchStudentByTerm(term, null, User);
            return Ok(new { items = students });
        }

        /// <summary>
        /// Obtiene la vista inicial de la informacion del estudiante
        /// </summary>
        /// <param name="id">Identificador de estudiante</param>
        /// <returns>Retorna una vista inicial con algunos campos del estudiante</returns>
        [HttpGet("informacion/{id}")]
        public async Task<IActionResult> Information(Guid id)
        {
            var model = await _studentService.GetStudentinformationById(id);
            var result = _mapper.Map<StudentViewModel>(model);
            return View(result);
        }

        /// <summary>
        /// Obtiene la vista parcial de las opciones que muestra la vista de informacion
        /// </summary>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/opciones")]
        public IActionResult _Options()
        {
            return PartialView();
        }

        /// <summary>
        /// Obtiene los datos generales del estudiante en una vista parcial
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/datos-generales")]
        public async Task<IActionResult> _GeneralData(Guid id)
        {
            var model = await _studentService.GetStudentGeneralDataById(id);
            var result = _mapper.Map<GeneralDataViewModel>(model);

            return PartialView(result);
        }

        /// <summary>
        /// Actualiza datos personales del usuario, correos , telefonos
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="model">Modelo que contiene los parametros a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("informacion/{id}/datos-generales")]
        public async Task<IActionResult> _GeneralData(Guid id, GeneralDataViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Valores ingresados incorrectos. Revise la información.");

            if (await _studentService.ValidateUserEmail(model.Email, model.Id))
                ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var student = await _studentService.Get(model.Id);
            var user = await _userService.Get(student.UserId);
            user.Email = model.Email;
            user.PersonalEmail = model.PersonalEmail;
            user.PhoneNumber = model.PhoneNumber;

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un problema al actualizar.");

            return Ok();
        }

        /// <summary>
        /// Obtiene la vista parcial para cambiar clave
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/cambiar-clave")]
        public IActionResult _ChangePassword(Guid id)
        {
            return PartialView();
        }

        /// <summary>
        /// Cambia la contraseña del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="model">Modelo que contiene los parametros para cambiar la contraseña</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("informacion/{id}/cambiar-clave")]
        public async Task<IActionResult> _ChangePassword(Guid id, ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Información inválida");
            }

            var student = await _studentService.Get(id);
            var user = await _userService.Get(student.UserId);

            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);
            await _userService.Update(user);

            return Ok();
        }

        /// <summary>
        /// Obtiene la vista parcial de tramites del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/tramites")]
        public IActionResult _Procedures(Guid id)
        {
            return PartialView();
        }

        /// <summary>
        /// Obtiene una lista de los tramites del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/tramites/get")]
        public async Task<IActionResult> GetUserProcedures(Guid id, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetUserProceduresDatatable(sentParameters, id, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista parcial de la matricula del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/matricula-actual")]
        public IActionResult _Enrollment(Guid id)
        {
            return PartialView();
        }

        /// <summary>
        /// Obtiene una lista de los cursos matriculados de tipo regular y dirigidos para el estudiante por periodo académico
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/matriculas/get")]
        public async Task<IActionResult> GetEnrolledCourses(Guid id, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetEnrolledCoursesDatatable(sentParameters, id, termId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las lista de otros cursos matriculados para el estudiante por el periodo academico que no son tipo regular , ni dirigidos
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/matriculas/otros-cursos/get")]
        public async Task<IActionResult> GetOtherEnrolledCourses(Guid id, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetOthersEnrolledCoursesDatatable(sentParameters, id, termId);
            return Ok(result);
        }

        /// <summary>
        /// Método para generar la ficha de matrícula del estudiante del periodo inidicado
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="pronabec">Flag si mostrar datos de Pronabec</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("informacion/{id}/matriculas/reporte")]
        [HttpGet("informacion/{id}/matriculas/reporte/{termId}")]
        public async Task<IActionResult> EnrollmentReport(Guid id, Guid termId, bool pronabec = false)
        {
            var includeExtraordinary = false;
            if (!pronabec)
                includeExtraordinary = true;

            var url = string.Empty;
            if (ConstantHelpers.Solution.Routes.Keys.Contains(ConstantHelpers.GENERAL.Institution.Value))
            {
                var baseUrl = ConstantHelpers.Solution.Routes[ConstantHelpers.GENERAL.Institution.Value][CORE.Helpers.ConstantHelpers.Solution.Enrollment];
                url = $"{baseUrl}admin/matricula/alumno/{id}/detalle-cursos-matriculados";
            }

            var template = await _studentSectionService.GetEnrollmentReportTemplate(id, termId, pronabec: pronabec, qrUrl: url, includeExtraordinaryEvaluations: includeExtraordinary);

            template.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var storage = new CloudStorageService(_storageCredentials);

            var signatureImageUrl = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.IMAGE_CERTIFICATE_SIGNATURE);
            var signatureBase64 = string.Empty;

            if (!string.IsNullOrEmpty(signatureImageUrl))
            {
                using (var mem = new MemoryStream())
                {
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, signatureImageUrl);
                    signatureBase64 = $"data:image/png;base64, {Convert.ToBase64String(mem.ToArray())}";
                }
            }

            template.SignatuareImgBase64 = signatureBase64;

            var orientation = DinkToPdf.Orientation.Portrait;
            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                orientation = DinkToPdf.Orientation.Portrait;

            var margin = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 15, Right = 15 };
            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                margin = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = orientation,
                PaperSize = DinkToPdf.PaperKind.Letter,
                Margins = margin,
                DPI = 290
            };

            var objectSettings = new DinkToPdf.ObjectSettings();

            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
            {
                template.PrintingDate = DateTime.UtcNow.ToDefaultTimeZone().ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE"));

                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/StudentInformation/Pdf/EnrollmentReportUNJBG.cshtml", template);

                objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" },
                    FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pág: [page]/[toPage]"
                    }
                };
            }
            else
            {
                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/StudentInformation/Pdf/EnrollmentReport.cshtml", template);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/academic/studentinformation/enrollmentreport.css");

                objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah },
                    FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pág: [page]/[toPage]"
                    }
                };
            }

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return File(fileByte, "application/pdf", "Reporte matricula.pdf");
            return File(fileByte, "application/pdf", $"{template.StudentCode}-Matricula {template.Semester}.pdf");
        }

        /// <summary>
        /// Obtiene las secciones disponibles del estudiante-seccion en el periodo y curso seleccionado
        /// </summary>
        /// <param name="id">Identificador del estudiante-seccion</param>
        /// <returns>Retorna una lista la secciones disponibles</returns>
        [HttpGet("informacion/matricula-actual/{id}/secciones-disponibles")]
        public async Task<IActionResult> GetAvailableSections(Guid id)
        {
            var availableSections = await _studentService.GetAvailableSections(id);

            var result = new
            {
                items = availableSections
            };

            return Ok(result);
        }

        /// <summary>
        /// Modifica la seccion del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="model">Modelo que contiene los parametros para el cambio de seccion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("informacion/{id}/matricula-actual/cambiar-seccion")]
        public async Task<IActionResult> ChangeSection(Guid id, ChangeSectionViewModel model)
        {
            var studentSection = await _studentSectionService.Get(model.StudentSectionId);

            studentSection.SectionId = model.NewSectionId;

            var storage = new CloudStorageService(_storageCredentials);

            var fileURL = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
                Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);

            var resolution = new Resolution
            {
                //TableName = _context.Model.FindEntityType(typeof(StudentSection)).Relational().TableName,
                KeyValue = studentSection.Id,
                Description = $"Cambio de sección del estudiante",
                Number = model.Resolution,
                IssueDate = DateTime.UtcNow,
                FilePath = fileURL
            };

            await _resolutionService.Insert(resolution);

            return Ok();
        }

        /// <summary>
        /// Obtiene la vista parcial del horario para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/horario")]
        public IActionResult _Schedule(Guid id)
        {
            return PartialView();
        }

        /// <summary>
        /// Obtiene la informacion del horario del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("informacion/{id}/horario/get")]
        public async Task<IActionResult> GetSchedule(Guid id)
        {
            var term = await GetActiveTerm();

            var student = await _studentService.Get(id);

            var result = await _classScheduleService.GetSchedule(id, term.Id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista parcial del historial Académico del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/historial")]
        public async Task<IActionResult> _AcademicHistory(Guid id)
        {
            var model = await _studentSectionService.GetTermSelectListByStudent(id);
            //Actualmente usamos la Version 2 de esta vista parcial
            var version = 2;
            string partialView = "";
            switch (version)
            {
                case 1:
                    partialView = "_AcademicHistory";
                    return PartialView(partialView, model);
                case 2:
                    partialView = "_AcademicHistoryVer2";
                    return PartialView(partialView, id);
                default:
                    partialView = "_AcademicHistoryVer2";
                    return PartialView(partialView, id);
            }
        }

        //para la version 2
        /// <summary>
        /// Obtiene la lista del historial academico de alumno
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/historial/cursos")]
        public async Task<IActionResult> GetAcademicHistoryDatatable(Guid id)
        {
            //aqui
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetAcademicHistoryV2CoursesDatatable(sentParameters, id);

            return Ok(result);
        }

        /// <summary>
        /// Crea un reporte en formato de dps para el historial de notas del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una archivo PDF</returns>
        [HttpGet("informacion/{id}/historial-notas/reporte-pdf")]
        public async Task<IActionResult> AcademicHistoryPdf(Guid id)
        {
            var result = await _academicYearCourseService.GetAcademicHistoryV2Courses(id);
            var student = await _studentService.GetStudentWithCareerAndUser(id);
            var model = new ViewModels.StudentInformation.PdfViewModels.AcademicHistoryCoursePdfViewModel
            {
                ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js/lib/jsbarcode/JsBarcode.all.min.js"),
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                StudentInfo = new ViewModels.StudentInformation.PdfViewModels.StudentInfoViewModel
                {
                    Position = student.Position.ToString(),
                    Score = student.Postulants != null ? student.Postulants.FirstOrDefault()?.FinalScore.ToString("D2") ?? 0.ToString("D2") : 0.ToString("D2"),
                    Modality = student.AdmissionType.Name,
                    RegisterNumber = "",//student.use
                    IncomeYear = student.AdmissionTerm.Year.ToString(),
                    StudentName = student.User.FullName,
                    StudentCode = student.User.UserName,
                    StudentDni = student.User.Dni,
                    CareerName = student.Career.Name,
                    Faculty = student.Career.Faculty.Name,
                    CampusName = GeneralHelpers.GetInstitutionLocation(),
                    CurriculumCode = student.Curriculum.Code,
                    StudentRegime = student.AcademicProgram == null ? "" : student.AcademicProgram.Name,
                    /*****************************/
                    Image = string.IsNullOrEmpty(student.User.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, student.User.Picture)
                    /****************************/
                },
                Details = result
                .Select(x => new ViewModels.StudentInformation.PdfViewModels.HistoryCourseViewModel
                {
                    Year = x.Year,
                    Code = x.Code,
                    Term = x.Term,
                    Status = x.Status,
                    Grade = x.Grade,
                    Approved = x.Approved,
                    Credits = x.Credits,
                    Course = x.Course,
                    Observations = x.Observations,
                    Validated = x.Validated
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Code)
                .ThenBy(x => x.Term)
                .ToArray()
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/StudentInformation/Pdf/AcademicHistoryCoursePdf.cshtml", model);
            //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\academichistorypdf.css");
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 5, Right = 5 },
            };
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                },
                PagesCount = true,
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Right = "Pág: [page]/[toPage]",
                    Left ="Fecha: "+ DateTime.Now.ToString("dd 'de' MMMM, yyyy", new CultureInfo("es-ES"))+" - Hora: "+DateTime.Now.ToString("HH:mm 'hrs'", new CultureInfo("es-ES")),
                    Line = true
                },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Footer" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            if (!User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF) && !User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD))
            {
                _pdfSharpService.AddWatermarkToAllPages(ref fileByte, "Solo Lectura", 130);
            }

            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la vista parcial de las notas por curso del estudiante, para un periodo académico
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="termid">Idetificador del periodo académico</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/historial/{termid}/notas")]
        public async Task<IActionResult> GetGrades(Guid id, Guid termid)
        {

            var model = await _studentSectionService.GetGradesByStudentAnTerm(id, termid);
            //var result = _mapper.Map<List<CourseViewModel>>(model);
            var result = model.Select(x => new CourseViewModel
            {
                Try = x.Try,
                Course = x.Course,
                FinalGrade = x.FinalGrade,
                Observations = x.Observations,
                Status = x.Status,
                Formula = x.Formula,
                Section = x.Section,
                Credits = x.Credits,
                PercentageProgress = x.PercentageProgress,
                Evaluations = x.Evaluations.Select(g => new CourseEvaluationViewModel
                {
                    Name = g.Name,
                    Percentage = g.Percentage,
                    Grade = g.Grade,
                    Approved = g.Approved,
                    Attended = g.Attended,
                    Taked = g.Taked
                }).ToList()
            }).ToList();
            return PartialView("_AcademicHistoryCourses", result);
        }

        //REGISTRO DE ASISTENCIA
        /// <summary>
        /// Obtiene la vista parcial del historial de asistencia del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/asistencia")]
        public async Task<IActionResult> _AssistanceHistory(Guid id)
        {
            var model = await _studentSectionService.GetTermSelectListByStudent(id);

            return PartialView(model);
        }

        /// <summary>
        /// Obtiene una lista de asistencias del estudiante por periodo académico
        /// </summary>
        /// <param name="id">Identficador del estudiante</param>
        /// <param name="termid">Identificador del Periodo Académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/asistencia/{termid}/cursos")]
        public async Task<IActionResult> GetCoursesAssistance(Guid id, Guid termid)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetCoursesAssistanceByStudentAndTermDatatable(sentParameters, id, termid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista del detalle de asistencia del estudiante por sección
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="sectionid">Identificador de la sección</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/asistencia/{sectionid}/detalle")]
        public async Task<IActionResult> GetCoursesAssistanceDetail(Guid id, Guid sectionid)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classStudentService.GetCoursesAssistanceDetailByStudentAndSectionDatatable(sentParameters, id, sectionid);
            return Ok(result);
        }

        //SITUACION ACADEMICA
        /// <summary>
        /// Agrega un documento del historial academico
        /// </summary>
        /// <param name="id">Identificador del estudiante </param>
        /// <param name="model">Modelo que contiene el documento del historial academico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("informacion/{id}/situacion-academica/adjuntar-archivo")]
        public async Task<IActionResult> CurriculumDigitalUpload(Guid id, AcademicHistoryDocumentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Debe completar todos los campos");
            }
            var storage = new CloudStorageService(_storageCredentials);

            var student = await _studentService.GetWithIncludes(id);
            var oldDocument = await _academicHistoryDocumentService.GetByStudentId(id);
            if(oldDocument != null)
            {
                await storage.TryDelete(oldDocument.DocumentUrl, ConstantHelpers.CONTAINER_NAMES.ACADEMICHISTORYDOCUMENT);
                await _academicHistoryDocumentService.Delete(oldDocument);
            }

            var correlative = (await _academicHistoryDocumentService.GetLastCorrelative()) + 1;

            var academicHistoryDocument = new AcademicHistoryDocument
            {
                StudentId = student.Id,
                PhysicalLocation = correlative.ToString().PadLeft(6, '0')
            };

            if (model.CPDocument != null)
            {
                academicHistoryDocument.DocumentUrl = await storage.UploadFile(model.CPDocument.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ACADEMICHISTORYDOCUMENT, $"{correlative.ToString().PadLeft(6, '0')}-HA-{student.User.UserName}",
                    Path.GetExtension(model.CPDocument.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);
            }

            await _academicHistoryDocumentService.Insert(academicHistoryDocument);

            return Ok();
        }

        /// <summary>
        /// Obtiene el documento del historial academico del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("informacion/{studentId}/situacion-academica/archivo-alumno")]
        public async Task<IActionResult> CurriculumDigitalByStudent(Guid studentId)
        {
            var result = await _academicHistoryDocumentService.GetByStudentId(studentId);
            return Ok(result);
        }

        /// <summary>
        /// Descarga el documento registrado el documento de la situación académica del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Descarga un archivo</returns>
        [HttpGet("informacion/{studentId}/situacion-academica/archivo-alumno/descargar")]
        public async Task DownloadCurriculumDigitalByStudent(Guid studentId)
        {
            var entity = await _academicHistoryDocumentService.GetByStudentId(studentId);
            if (entity is null)
                return;

            var storage = new CloudStorageService(_storageCredentials);
            using (var mem = new MemoryStream())
            {
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ACADEMICHISTORYDOCUMENT, entity.DocumentUrl);

                var fileName = Path.GetFileName(entity.DocumentUrl);
                HttpContext.Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }


        /// <summary>
        /// Obtiene la situacion academica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/situacion-academica")]
        public async Task<IActionResult> _CurriculumProgress(Guid id)
        {
            var file = await _academicHistoryDocumentService.GetByStudentId(id);

            var model = new CurriculumProgressViewModel
            {
                Id = id,
                HasFile = file != null
            };

            return PartialView(model);
        }

        /// <summary>
        /// Obtiene el reporte de la situación académica del estudiante en formato PDF
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("informacion/{id}/situacion-academica/reporte-pdf")]
        public async Task<IActionResult> CurriculumProgressPdf(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAndUser(id);
            //var academicYears = await _academicYearService.GetAllWithAcademicYearCoursesAndHistoriesByCurriculumAndStudent(student.CurriculumId, student.Id);

            var studentIncomeData = await _studentIncomeScoreService.GetByStudent(student.Id);

            var academicYearCourses = await _academicYearCourseService.GetWithHistoriesByCurriculumAndStudent(student.CurriculumId, student.Id);
            var academicYears = academicYearCourses
                .GroupBy(x => x.AcademicYear)
                .ToList();

            var result = await _academicSummariesService.GetAcademicPerformanceSummary(id);

            var details = result.Select(x => new ViewModels.StudentInformation.PdfViewModels.AcademicPerformanceSummaryDetailViewModel
            {
                ApprovedCredits = x.ApprovedCredits,
                Average = x.Average,
                DisapprovedCredits = x.DisapprovedCredits,
                Term = x.Term,
                TotalCredits = x.TotalCredits,
                Year = x.Year,
                Number = x.Number,
                CumulativeScore = x.CumulativeScore,
                CumulativeWeightedAverage = x.CumulativeWeightedAverage,
                WeightedAverageGrade = x.WeightedAverageGrade,
                TermScore = x.TermScore
            }).ToList();

            var model = new ViewModels.StudentInformation.PdfViewModels.AcademicHistoryPdfViewModel
            {
                Details = details,
                ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js/lib/jsbarcode/JsBarcode.all.min.js"),
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                StudentInfo = new ViewModels.StudentInformation.PdfViewModels.StudentInfoViewModel
                {
                    //Position = student.Position.ToString(),
                    Position = $"{studentIncomeData?.Order}/{studentIncomeData?.TotalStudents}",
                    //Score = student.Postulants != null ? student.Postulants.FirstOrDefault()?.FinalScore.ToString("D2") ?? 0.ToString("D2") : 0.ToString("D2"),
                    Score = $"{studentIncomeData?.Score}/{studentIncomeData?.PossibleScore}",
                    Modality = student.AdmissionType.Name,
                    //RegisterNumber = "",//student.use
                    RegisterNumber = studentIncomeData?.RegistrationNumber,
                    IncomeYear = student.AdmissionTerm.Year.ToString(),
                    StudentName = student.User.FullName,
                    StudentCode = student.User.UserName,
                    StudentDni = student.User.Dni,
                    CareerName = student.Career.Name,
                    Faculty = student.Career.Faculty.Name,
                    CampusName = GeneralHelpers.GetInstitutionLocation(),
                    CurriculumCode = student.Curriculum.Code,
                    StudentRegime = student.AcademicProgramId.HasValue ? student.AcademicProgram.Name : "",
                    /*****************************/
                    Image = string.IsNullOrEmpty(student.User.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, student.User.Picture)
                    /****************************/
                },
                AcademicYears = academicYears.Select(ay => new ViewModels.StudentInformation.PdfViewModels.AcademicYearViewModel
                {
                    AcademicYearNumber = ay.Key,
                    Courses = ay.Select(ayc => new ViewModels.StudentInformation.PdfViewModels.CourseViewModel
                    {
                        Name = ayc.Course.Name,
                        Code = ayc.Course.Code,
                        Credits = ayc.Course.Credits,
                        IsElective = ayc.IsElective,
                        AcademicHistories = ayc.Course.AcademicHistories?
                        .OrderBy(x => x.Term.Name)
                        .Select(ah => new ViewModels.StudentInformation.PdfViewModels.AcademicHistoryViewModel
                        {
                            Grade = ah.Grade,
                            Term = ah.Term.Name,
                            IsValidated = ah.Validated,
                            Withdrawn = ah.Withdraw,
                            Approved = ah.Approved
                        }).ToList(),
                        EvaluationReports = ayc.Course.AcademicHistories.Any(ah => ah.EvaluationReportId.HasValue) ?
                        ayc.Course.AcademicHistories
                        .Where(ah => ah.EvaluationReportId.HasValue)
                        .OrderByDescending(ah => ah.Term.StartDate)
                        .Select(ah => new ViewModels.StudentInformation.PdfViewModels.EvaluationReportViewModel
                        {
                            GeneratedId = ah.EvaluationReport.Code,
                            CreatedAt = ah.EvaluationReport.LastReportGeneratedDate
                        }).FirstOrDefault() : null
                        //ayc.Course.EvaluationReports
                        //.Where(er => er.SectionId == ayc.Course.AcademicHistories.OrderBy(x => x.Term.Name).Select(x => x.SectionId).Last())
                        //.Select(er => new ViewModels.StudentInformation.PdfViewModels.EvaluationReportViewModel
                        //{
                        //    GeneratedId = er.Code,
                        //    CreatedAt = er.CreatedAt,
                        //}).FirstOrDefault() : null
                    }).OrderBy(ayc => ayc.Code)
                    .ToList()
                }).ToList()
            };
            //return View("/Areas/Academic/Views/StudentInformation/Pdf/AcademicHistory.cshtml", model);
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/StudentInformation/Pdf/AcademicHistory.cshtml", model);
            //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\academichistorypdf.css");
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 8, Right = 8 },
            };
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                },
                PagesCount = true,
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Right = "Pág: [page]/[toPage]",
                    Left ="Fecha: "+ DateTime.Now.ToString("dd 'de' MMMM, yyyy", new CultureInfo("es-ES"))+" - Hora: "+DateTime.Now.ToString("HH:mm 'hrs'", new CultureInfo("es-ES")),
                    Line = true
                },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Footer" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            if (!User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF) && !User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD))
            {
                _pdfSharpService.AddWatermarkToAllPages(ref fileByte, "Solo Lectura", 130);
            }

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene una lista de la situacion academica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/situacion-academica/cursos")]
        public async Task<IActionResult> GetCurriculumCourses(Guid id)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumCoursesDatatable(sentParameters, id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la lista de cursos electivos para la situación académica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/situacion-academica/electivos")]
        public async Task<IActionResult> GetCurriculumElectives(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumElectivesDatatable(sentParameters, id);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los cursos convalidados por equivalencia del estudiante por curso
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="course">Identificador del curso</param>
        /// <returns></returns>
        [HttpGet("informacion/{id}/situacion-academica/equivalencia")]
        public async Task<IActionResult> GetCurriculumCourseEquivalences(Guid id, Guid course)
        {
            var result = await _academicYearCourseService.GetCourseEquivalences(id, course);
            return Ok(result);
        }

        #region - CONSTANCIAS - 
        //CERTIFICADO DE ESTUDIOS
        /// <summary>
        /// Obtiene el CERTIFICADO DE ESTUDIOS para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/certificado-estudios")]
        public async Task<IActionResult> StudyRecord(Guid id)
        {
            var term = await GetActiveTerm();
            var result = await _studentService.GetStudyRecord(id);
            var model = _mapper.Map<StudyRecordViewModel>(result);
            model.PathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            model.Term = term != null ? term.Name : "...";
            model.Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES"));
            model.Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation();
            model.University = GeneralHelpers.GetInstitutionName();

            model.PageCode = await GetPageCode(ConstantHelpers.RECORDS.STUDYRECORD);

            await SaveRecordHistory(ConstantHelpers.RECORDS.STUDYRECORD, model.Student, "", id);
            
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 10,
                },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/StudentInformation/StudyRecord.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"{model.Code} - Certificado de Estudios.pdf");
        }

        /// <summary>
        /// Obtiene el CONSTANCIA DE INGRESO para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/constancia-ingreso")]
        public async Task<IActionResult> GetProofOfIncome(Guid id)
        {
            var student = await _studentService.GetStudentProofOfInCome(id);

            var postulant = await _postulantService.GetPostulantByDniAndTerm(student.User.Dni, student.AdmissionTermId);
            var studentsCount = await _postulantService.GetStudentCounttByTermAndCareer(student.AdmissionTermId, student.CareerId);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.PROOFONINCOME);

            var proof = new ProofOfIncomeViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                StudentSex = student.User.Sex,
                StudentName = student.User.RawFullName,
                EnrollmentNumber = student.User.UserName,
                Modality = student.AdmissionType.Name,
                IncomeYear = student.AdmissionTerm.Year,
                AmountOfStudents = studentsCount,
                Place = (postulant == null) ? 0 : postulant.OrderMerit,
                Score = (postulant == null) ? 0 : postulant.FinalScore,
                PageCode = activeterm
            };

            await SaveRecordHistory(ConstantHelpers.RECORDS.PROOFONINCOME, student.User.FullName, student.User.Dni, id);
            //dni term
            /***/
            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/ProofOfIncome.cshtml", proof);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/recordofenrollment.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Constancia-Ingreso.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Areas/Academic/Views/StudentInformation/Pdf/ProofOfIncome.cshtml", proof);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el CONSTANCIA DE MATRICULA para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/constancia-matricula")]
        public async Task<IActionResult> GetRecordEnrollment(Guid id)
        {

            var term = await GetActiveTerm();

            if (term == null)
            {
                return BadRequest("No existe periodo activo");
            }
            var student = await _studentService.GetStudentRecordEnrollment(id);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.ENROLLMENT);
            var record = new RecordOfEnrollmentViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                StudentSex = student.User.Sex,
                StudentName = student.User.RawFullName,
                EnrollmentNumber = student.User.UserName,
                IncomeYear = term.Name,
                Semester = term.Number,
                StartDate = student.AdmissionTerm.StartDate.ToString("dd/MM/yyyy"),
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.ENROLLMENT, student.User.FullName, student.User.Dni, id);
            /**********/
            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/RecordOfEnrollment.cshtml", record);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/recordofenrollment.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Constancia-Matricula.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/RecordOfEnrollment.cshtml", record);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el CONSTANCIA DE ESTUDIOS REGULARES para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/constancia-estudios-regulares")]
        public async Task<IActionResult> GetRecordOfRegularStudies(Guid id)
        {
            var student = await _studentService.GetStudentRecordEnrollment(id);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.REGULARSTUDIES);
            var record = new RecordOfRegularStudiesViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                StudentSex = student.User.Sex,
                StudentName = student.User.RawFullName,
                EnrollmentNumber = student.User.UserName,
                IncomeYear = student.AdmissionTerm.Name,
                Semester = student.CurrentAcademicYear.ToString("D2"),
                StartDate = student.AdmissionTerm.StartDate.ToString("dd/MM/yyyy"),
                StudentCondition = ConstantHelpers.Student.States.VALUES[student.Status],
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.REGULARSTUDIES, student.User.FullName, student.User.Dni, id);
            /************************/
            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/RecordOfRegularStudies.cshtml", record);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/recordofenrollment.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Constancia-Estudios-Regulares.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/RecordOfRegularStudies.cshtml", record);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el CONSTANCIA DE EGRESO para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/constancia-egreso")]
        public async Task<IActionResult> GetRecordOfEgress(Guid id)
        {
            var student = await _studentService.GetStudentRecordEnrollment(id);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.EGRESS);

            var record = new RecordOfEgressViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                StudentSex = student.User.Sex,
                StudentName = student.User.RawFullName,
                EnrollmentNumber = student.User.UserName,
                GraduatedYear = student.GraduationTerm?.Name,
                EndDate = student.GraduationTerm?.EndDate.ToString("dd/MM/yyyy"),
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.EGRESS, student.User.FullName, student.User.Dni, id);
            /**************/
            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/RecordOfEgress.cshtml", record);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/recordofenrollment.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Constancia-Egreso.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/RecordOfEgress.cshtml", record);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el REPORTE DE CUADRO DE MERITOS para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/cuadro-meritos")]
        public async Task<IActionResult> MeritChart(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAcademicUser(id);

            var result = await _academicSummariesService.GetDetailMeritChart(id);
            var details = _mapper.Map<List<MeritChartDetailViewModel>>(result);
            var average = await _academicSummariesService.GetAverage(student.GraduationTermId);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.MERITCHART);
            var model = new MeritChartViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                StudentName = student.User.FullName.ToUpper(),
                StudentCode = student.User.Dni,
                Career = student.Career.Name.ToUpper(),
                AcademicProgram = student.AcademicProgram is null ? "PROGRAMA ACADÉMICO" : student.AcademicProgram.Name.ToUpper(),
                WeightedAverage = average,
                Details = details,
                IsGraduated = student.Status == ConstantHelpers.Student.States.GRADUATED,
                StudentGender = student.User.Sex,
                CurrentSemester = (student.CurrentAcademicYear <= 10) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[student.CurrentAcademicYear] : student.CurrentAcademicYear + "°",
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.MERITCHART, student.User.FullName, student.User.Dni, id);

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/MeritChart.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/meritchart.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-cuadro-meritos.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/MeritChart.cshtml",model);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el REPORTE DE QUINTO SUPERIOR para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/quinto-superior")]
        public async Task<IActionResult> UpperFifth(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAcademicUser(id);
            //if (student.Status != ConstantHelpers.Student.States.BACHELOR || student.DegreeDate is null || student.GraduationTermId is null)
            //    return BadRequest("El alumno seleccionado aún no se ha graduado.");

            var current = await _academicSummariesService.GetCurrent(id, student.GraduationTermId);

            var result = await _academicSummariesService.GetDetailUpperFith(id);

            var details = _mapper.Map<List<UpperFifthDetailsViewModel>>(result);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.UPPERFIFTH);
            var model = new UpperFifthViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                AcademicProgram = student.AcademicProgram is null ? "PROGRAMA ACADÉMICO" : student.AcademicProgram.Name.ToUpper(),
                Career = student.Career.Name,
                StudentCode = student.User.Dni,
                StudentName = student.User.FullName,
                WeightedAverage = current,
                Details = details,
                StudentSex = student.User.Sex,
                IsGraduated = student.Status == ConstantHelpers.Student.States.GRADUATED,
                CurrentSemester = (student.CurrentAcademicYear <= 10) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[student.CurrentAcademicYear] : student.CurrentAcademicYear + "°",
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.UPPERFIFTH, student.User.FullName, student.User.Dni, id);

            var rangeOfterms = "";
            for (int i = 0; i < details.Count; i++)
            {
                rangeOfterms += details[i].Term;
                if (i != details.Count)
                    rangeOfterms += "-";
            }

            model.RangeOfTerms = rangeOfterms;

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/UpperFifth.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/upperfifth.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-quinto-superior.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/MeritChart.cshtml",model);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el REPORTE DE TERCIO SUPERIOR para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/tercio-superior")]
        public async Task<IActionResult> UpperThird(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAcademicUser(id);
            //if (student.Status != ConstantHelpers.Student.States.BACHELOR || student.DegreeDate is null || student.GraduationTermId is null)
            //    return BadRequest("El alumno seleccionado aún no se ha graduado.");

            var current = await _academicSummariesService.GetCurrent(id, student.GraduationTermId);

            var result = await _academicSummariesService.GetDetailUpperThird(id);

            var details = _mapper.Map<List<UpperFifthDetailsViewModel>>(result);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.UPPERTHIRD);
            var model = new UpperFifthViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                AcademicProgram = student.AcademicProgram is null ? "PROGRAMA ACADÉMICO" : student.AcademicProgram.Name.ToUpper(),
                Career = student.Career.Name,
                StudentCode = student.User.Dni,
                StudentName = student.User.FullName,
                WeightedAverage = current,
                Details = details,
                StudentSex = student.User.Sex,
                IsGraduated = student.Status == ConstantHelpers.Student.States.GRADUATED,
                CurrentSemester = (student.CurrentAcademicYear <= 10) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[student.CurrentAcademicYear] : student.CurrentAcademicYear + "°",
                PageCode = activeterm
            };

            await SaveRecordHistory(ConstantHelpers.RECORDS.UPPERTHIRD, student.User.FullName, student.User.Dni, id);

            var rangeOfterms = "";
            for (int i = 0; i < details.Count; i++)
            {
                rangeOfterms += details[i].Term;
                if (i != details.Count)
                    rangeOfterms += "-";
            }

            model.RangeOfTerms = rangeOfterms;

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/UpperThird.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/upperfifth.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-tercio-superior.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/MeritChart.cshtml",model);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el REPORTE DE GRADO BACHILLER para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/grado-bachiller")]
        public async Task<IActionResult> BachelorsDegree(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAdmissionAcademicUser(id);

            //if (student.Status != ConstantHelpers.Student.States.BACHELOR || student.DegreeDate is null || student.GraduationTermId is null)
            //    return BadRequest("El alumno seleccionado aún no se ha graduado.")

            var average = await _academicSummariesService.GetAverageBachelorsDegree(id, student.GraduationTermId);

            var bachelor = await _configurationService.GetConfigurationByGRADTupaTypeBachelor();


            var academicSemesters = await _academicSummariesService.GetacademicSemestersCount(id);

            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.BACHELOR);

            var model = new BachelorsViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                Student = student.User.FullName.ToUpper(),
                School = student.Career.Faculty.Name.ToUpper(),
                Faculty = student.Career.Name.ToUpper(),
                Specialty = student.AcademicProgram is null ? "ESPECIALIDAD" : student.AcademicProgram.Name,
                StartYear = student.AdmissionTerm.Name,
                EndYear = student.GraduationTerm is null ? "-" : student.GraduationTerm.Name,
                RegistrationNumber = student.User.UserName,
                Average = average,
                AcademicSemesters = academicSemesters,
                Bachelorship = Convert.ToByte(bachelor) == ConstantHelpers.Configuration.BachelorTypeConfiguration.TUPA.AUTOMATIC ? "AUTOMATICO" : "POR SOLICITUD",
                StudentGender = student.User.Sex,
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.BACHELOR, student.User.FullName, student.User.Dni, id);

            //var configuration = await _context.Configurations.Where(x => x.Key == ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM).FirstOrDefaultAsync();

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 40,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/BachelorsDegree.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/bachelorsDegree.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-grado-bachiller.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/BachelorsDegree.cshtml");
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }


        /// <summary>
        /// Obtiene el RECORD ACADEMICO DE TITULACION  para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/record-academico-titulacion")]
        public async Task<IActionResult> AcademicRecord(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAdmissionAcademicUser(id);
            //if (student.Status != ConstantHelpers.Student.States.BACHELOR || student.DegreeDate is null || student.GraduationTermId is null)
            //    return BadRequest("El alumno seleccionado aún no se ha graduado.");

            var average = await _academicSummariesService.GetAverageBachelorsDegree(id, student.GraduationTermId);

            var coursesDisapproved = await _academicHistoryService.GetCoursesDisapprovedByStudentId(id);
            var coursesRecovered = await _academicHistoryService.GetCoursesRecoveredByStudentId(id);
            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.ACADEMICRECORD);

            var model = new AcademicRecordViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                Student = student.User.FullName,
                EnrollmentCode = student.User.UserName,
                StartYear = $"{student.AdmissionTerm.Year}",
                Speciality = student.AcademicProgram?.Name,
                StartDateSemester = student.AdmissionTerm.Name,
                GraduatedDateSemester = student.GraduationTerm is null ? "-" : student.GraduationTerm.Name,
                RegularStudies = true ? "Si" : "No",
                DisapprovedCourses = coursesDisapproved,
                RecoveredCourses = coursesRecovered,
                Average = average,
                Observations = "-",
                PageCode = activeterm
            };

            await SaveRecordHistory(ConstantHelpers.RECORDS.ACADEMICRECORD, student.User.FullName, student.User.Dni, id);

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 12,
                    Right = 12,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/AcademicRecord.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/academicRecord.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Record-academic-titulacion.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Views/Test/Pdf/AcademicRecord.cshtml");
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el RESUMEN DEL RENDIMIENTO ACADEMICO para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("informacion/{id}/resumen-rendimeinto")]
        public async Task<IActionResult> AcademicPerformanceSummary(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAcademicUser(id);

            var result = await _academicSummariesService.GetAcademicPerformanceSummary(id);

            var details = result.Select(x => new AcademicPerformanceSummaryDetailViewModel
            {
                ApprovedCredits = x.ApprovedCredits,
                Average = x.Average,
                DisapprovedCredits = x.DisapprovedCredits,
                Term = x.Term,
                TotalCredits = x.TotalCredits
            }).ToList();

            //var average = await _academicSummariesService.GetAverage(student.GraduationTermId);
            var activeterm = await GetPageCode(ConstantHelpers.RECORDS.ACADEMICPERFORMANCESUMMARY);

            var model = new AcademicPerformanceSummaryViewModel
            {
                Date = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation(),
                StudentName = student.User.FullName.ToUpper(),
                StudentCode = student.User.Dni,
                Career = student.Career.Name.ToUpper(),
                AcademicProgram = student.AcademicProgram is null ? "PROGRAMA ACADÉMICO" : student.AcademicProgram.Name.ToUpper(),
                Details = details,
                StudentGender = student.User.Sex,
                CurrentSemester = (student.CurrentAcademicYear <= 10) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[student.CurrentAcademicYear] : student.CurrentAcademicYear + "°",
                PageCode = activeterm
            };
            await SaveRecordHistory(ConstantHelpers.RECORDS.ACADEMICPERFORMANCESUMMARY, student.User.FullName, student.User.Dni, id);

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Academic/Views/StudentInformation/Pdf/AcademicPerformanceSummary.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/meritchart.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Resumen-rendimiento-academico.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return View(@"/Areas/Academic/Views/StudentInformation/Pdf/AcademicPerformanceSummary.cshtml", model);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el codigo de la pagina, dependiendo del tipo y el periodo activo
        /// </summary>
        /// <param name="type">Indicador del tipo</param>
        /// <returns>Retorna el codigo</returns>
        private async Task<string> GetPageCode(int type)
        {
            var term = await GetActiveTerm();
            var currentNumber = await GetRecordNumber(type, term.Year);
            return $"{currentNumber.ToString().PadLeft(5, '0')}-{term.Year}";
        }

        /// <summary>
        /// Obtiene el número del historial dependiendo del año y el tipo de record
        /// </summary>
        /// <param name="type">Indicador del tipo</param>
        /// <param name="year">Año</param>
        /// <returns>Retorna un numero</returns>
        private async Task<int> GetRecordNumber(int type, int year)
        {
            return (await _recordHistoryService.GetLatestRecordNumberByType(type, year)) + 1;
        }

        /// <summary>
        /// Registra un historial nuevo
        /// </summary>
        /// <param name="recordType">Indicador del tipo</param>
        /// <param name="fullName">Nombre completo</param>
        /// <param name="dni">DNI</param>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Guarda el registro</returns>
        private async Task SaveRecordHistory(int recordType, string fullName, string dni, Guid studentId)
        {
            try
            {
                var term = await GetActiveTerm();
                await _recordHistoryService.Insert(new RecordHistory
                {
                    //Name = fullName,
                    //Dni = dni,
                    Type = recordType,
                    Date = DateTime.UtcNow,
                    Number = await GetRecordNumber(recordType, term.Year),
                    StudentId = studentId
                });
            }
            catch (Exception)
            {
                return;
            }
        }
        #endregion


        /// <summary>
        /// Obtiene la vista parcial para la boleta de notas
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("informacion/{id}/boleta-notas")]
        public async Task<IActionResult> _ReportCard(Guid id)
        {
            var model = await _studentSectionService.GetTermSelectListByStudent(id);
            return PartialView(model);
        }

        /// <summary>
        /// Obtiene la cabecera para la boleta de notas del estudiante, durante un periodo académico
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="termid">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("informacion/{id}/boleta-notas/{termid}/cabecera")]
        public async Task<IActionResult> GetReportCardHeader(Guid id, Guid termid)
        {
            var result = await _studentSectionService.GetReportCardHeader(id, termid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los cursos para la boleta de notas del estudiante, durante un periodo académico
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="termid">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/boleta-notas/{termid}/cursos")]
        public async Task<IActionResult> GetCoursesReportCard(Guid id, Guid termid)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetCoursesReportCardDatatable(sentParameters, id, termid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de cursos pendientes del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("informacion/{id}/cursos-pendientes")]
        public async Task<IActionResult> _PendingCourses(Guid id)
        {
            var student = await _studentService.Get(id);

            var courses = await _academicYearCourseService.GetPendingCoursesStudent(id, student.CurriculumId);

            var result = new
            {
                items = courses
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene un archivo del curso dirigido especificado
        /// </summary>
        /// <param name="id">Identificador del curso dirigido</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("informacion/curso-dirigido/descarga/{id}")]
        public async Task TestDowload2(Guid id)
        {
            var course = await _directedCourseService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);

            using (var mem = new MemoryStream())
            {
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PUBLIC_INFORMATION, course.File);

                var fileName = "curso-dirigido" + Path.GetExtension(course.File);
                HttpContext.Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Intenta eliminar el archivo del curso dirigido especificado
        /// </summary>
        /// <param name="id">Identificador del curso dirigido</param>
        [HttpGet("informacion/curso-dirigido/eliminar/{id}")]
        public async Task TestDelete(Guid id)
        {
            var course = await _directedCourseService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);

            var result = await storage.TryDelete(course.File, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PUBLIC_INFORMATION);
        }

        /// <summary>
        /// Obtiene una lista de los cursos matricualdos para el estudiate
        /// </summary>
        /// <param name="id">Identificador del estudiate</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("informacion/{id}/cursos-matriculados")]
        public async Task<IActionResult> GetStudentCourses(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetCoursesSelect2ClientSide(id, term.Id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las observaciones para el estudiante
        /// </summary>
        /// <returns>Retorna uan vista parcial</returns>
        [HttpGet("informacion/{id}/observaciones")]
        public IActionResult _Observations()
        {
            return PartialView();
        }

        /// <summary>
        /// Obtiene una lista de las observaciones del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("informacion/{id}/observaciones/get")]
        public async Task<IActionResult> GetObservations(Guid id)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentObservationService.GetObservationsDatatable(sentParameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva observación para el estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="Observation">Texto de la observación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("informacion/{id}/observaciones/crear")]
        public async Task<IActionResult> CreateObservation(Guid id, string Observation)
        {
            var userId = _userManager.GetUserId(User);
            var date = DateTime.UtcNow;

            var observation = new StudentObservation
            {
                UserId = userId,
                StudentId = id,
                Observation = Observation,
                Type = ConstantHelpers.OBSERVATION_TYPES.OBSERVATION,
            };
            await _studentObservationService.Insert(observation);

            return Ok();
        }

        /// <summary>
        /// Obtiene las Escuelas profesionales por Facultad
        /// </summary>
        /// <param name="id">Identificador del la facultad</param>
        /// <returns>Retorna una lista con el formato para el select</returns>
        [HttpGet("facultades/{id}/carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(Guid id)
        {
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF))
            {
                var careers = await _academicRecordDepartmentService.GetCareersSelect2ClientSide(User, id, true);
                var result = new
                {
                    items = careers
                };

                return Ok(result);
            }
            else
            {
                var careers = await _careerService.GetSelect2ByFaculty(id);
                var result = new
                {
                    items = careers
                };

                return Ok(result);
            }
        }

        /// <summary>
        /// Obtiene las especialidades dependiendo de la Escuela Profesional
        /// </summary>
        /// <param name="cid">Identificador de la Escuela Profesional</param>
        /// <returns>Retorna una lista en formato del select</returns>
        [HttpGet("especialidades/get/{cid}")]
        public async Task<IActionResult> GetAcademicPrograms(Guid cid)
        {
            var result = await _academicProgramService.GetAcademicProgramsSelect(cid);

            return Json(new { items = result });
        }
    }
}
