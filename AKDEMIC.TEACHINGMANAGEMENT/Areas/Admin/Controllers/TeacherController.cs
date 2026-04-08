using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers.Manage
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.TEACHERS + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("Admin")]
    [Route("admin/docentes")]
    public class TeacherController : BaseController
    {
        private readonly ITeacherService _teacherService;
        private readonly ICountryService _countryService;
        private readonly ICampusService _campusService;
        private readonly IDependencyService _dependencyService;
        private readonly ITeacherExperienceService _teacherExperienceService;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;
        private readonly IWorkerSchoolDegreeService _workerSchoolDegreeService;
        private readonly IWorkerBachelorDegreeService _workerBachelorDegreeService;
        private readonly IWorkerOtherStudyService _workerOtherStudyService;
        private readonly IWorkerDoctoralDegreeService _workerDoctoralDegreeService;
        private readonly IWorkerProfessionalSchoolService _workerProfessionalSchoolService;
        private readonly IWorkerProfessionalTitleService _workerProfessionalTitleService;
        private readonly IWorkerTechnicalStudyService _workerTechnicalStudyService;
        private readonly IWorkerTrainingService _workerTrainingService;
        private readonly IWorkerMasterDegreeService _workerMasterDegreeService;
        private readonly IWorkerDiplomateService _workerDiplomateService;
        private readonly IWorkerSecondSpecialtyService _workerSecondSpecialtyService;
        private readonly ITeacherDedicationService _teacherDedicationService;
        private readonly IUserService _userService;
        private readonly ITeacherInformationService _teacherInformationService;
        private readonly IResolutionService _resolutionService;
        private readonly ICareerService _careerService;
        private readonly AkdemicContext _context;
        private readonly IWorkerLaborCategoryService _workerLaborCategoryService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly ISelect2Service _select2Service;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDataTablesService _dataTablesService;
        private readonly IAcademicDepartmentService _academicDepartmentService;

        public TeacherController(
            UserManager<ApplicationUser> userManager,
            ITeacherService teacherService,
            ICountryService countryService,
            ICampusService campusService,
            ICareerService careerService,
            AkdemicContext context,
            IWorkerLaborCategoryService workerLaborCategoryService,
            IDependencyService dependencyService,
            ITeacherExperienceService teacherExperienceService,
            IWorkerLaborConditionService workerLaborConditionService,
            ITeacherDedicationService teacherDedicationService,
            IUserService userService,
            ITeacherInformationService teacherInformationService,
            IResolutionService resolutionService,
            IUserDependencyService userDependencyService,
            ISelect2Service select2Service,
            IConverter converter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IDataTablesService dataTablesService,
            IWorkerSchoolDegreeService workerSchoolDegreeService,
            IWorkerBachelorDegreeService workerBachelorDegreeService,
            IWorkerOtherStudyService workerOtherStudyService,
            IWorkerDoctoralDegreeService workerDoctoralDegreeService,
            IWorkerProfessionalSchoolService workerProfessionalSchoolService,
            IWorkerProfessionalTitleService workerProfessionalTitleService,
            IWorkerMasterDegreeService workerMasterDegreeService,
            IWorkerDiplomateService workerDiplomateService,
            IWorkerTechnicalStudyService workerTechnicalStudyService,
            IWorkerSecondSpecialtyService workerSecondSpecialtyService,
            IWorkerTrainingService workerTrainingService,
        IAcademicDepartmentService academicDepartmentService
            ) : base(userManager)
        {
            _teacherService = teacherService;
            _workerSchoolDegreeService = workerSchoolDegreeService;
            _workerBachelorDegreeService = workerBachelorDegreeService;
            _workerDoctoralDegreeService = workerDoctoralDegreeService;
            _workerProfessionalSchoolService = workerProfessionalSchoolService;
            _workerProfessionalTitleService = workerProfessionalTitleService;
            _workerTrainingService = workerTrainingService;
            _workerMasterDegreeService = workerMasterDegreeService;
            _workerOtherStudyService = workerOtherStudyService;
            _workerSecondSpecialtyService = workerSecondSpecialtyService;
            _workerTechnicalStudyService = workerTechnicalStudyService;
            _workerDiplomateService = workerDiplomateService;
            _countryService = countryService;
            _campusService = campusService;
            _dependencyService = dependencyService;
            _teacherExperienceService = teacherExperienceService;
            _workerLaborConditionService = workerLaborConditionService;
            _teacherDedicationService = teacherDedicationService;
            _userService = userService;
            _teacherInformationService = teacherInformationService;
            _resolutionService = resolutionService;
            _userDependencyService = userDependencyService;
            _select2Service = select2Service;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _careerService = careerService;
            _context = context;
            _workerLaborCategoryService = workerLaborCategoryService;
            _dataTablesService = dataTablesService;
            _academicDepartmentService = academicDepartmentService;
        }

        /// <summary>
        /// Vista Princial donde se encuentra el listado de docentes
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de docentes en base a los siguientes parámetros
        /// </summary>
        /// <param name="condition">Identificador de la condición</param>
        /// <param name="regimeId">Identificador del régimen</param>
        /// <param name="dedication">Identificador de la dedicación</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="category">Identificador de la categoria</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con la información de los docentes para ser usado en tablas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTeachers(Guid? condition, Guid? regimeId, Guid? dedication, Guid? academicDepartmentId, Guid? category, string search, int? maxStudyLevel)
        {
            if (regimeId == Guid.Empty) regimeId = null;
            if (condition == Guid.Empty) condition = null;
            if (dedication == Guid.Empty) dedication = null;
            if (category == Guid.Empty) dedication = null;
            var parameters = _dataTablesService.GetSentParameters();
            if (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN))
            {
                return Ok(await _teacherService.GetAllByConditionAndDedicationDataTable(parameters, condition, dedication, null, category, search, null, academicDepartmentId, regimeId, maxStudyLevel));
            }
            else
            {
                var user = await GetCurrentUserAsync();
                return Ok(await _teacherService.GetAllByConditionAndDedicationDataTable(parameters, condition, dedication, null, category, search, user.Id, academicDepartmentId, regimeId, maxStudyLevel));
            }
        }

        /// <summary>
        /// Obtiene el listado de docentes en base a los siguientes parámetros
        /// </summary>
        /// <param name="condition">Identificador de la condición</param>
        /// <param name="dedication">Identificador de la dedicación</param>
        /// <param name="category">Identificador de la categoria</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con la información de los docentes para ser usado en tablas</returns>
        [HttpGet("get-coordinator")]
        public async Task<IActionResult> GetTeachersCoordinator(Guid? condition, Guid? dedication, Guid? careerId, Guid? category, string search)
        {
            if (condition == Guid.Empty) condition = null;
            if (dedication == Guid.Empty) dedication = null;

            var user = await GetCurrentUserAsync();

            var parameters = _dataTablesService.GetSentParameters();

            return Ok(await _teacherService.GetAllByConditionAndDedicationDataTable(parameters, condition, dedication, careerId, category, search, coordinatorId: user.Id));
        }

        /// <summary>
        /// Obtiene la vista de los detalles del docente
        /// </summary>
        /// <param name="userId">Identificador del docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("detalles/{userId}")]
        public async Task<IActionResult> TeacherDetail(string userId)
        {
            var teacher = await _teacherService.GetTeacherWithData(userId);
            var model = new TeacherItemViewModel
            {
                id = teacher.UserId,
                names = teacher.User.Name,
                fullname = teacher.User.FullName,
                Picture = teacher.User.Picture,
                paternalSurname = teacher.User.PaternalSurname,
                maternalSurname = teacher.User.MaternalSurname,
                email = teacher.User.Email ?? "-",
                userName = teacher.User.UserName,
                phoneNumber = teacher.User.PhoneNumber ?? "-",
                Dni = teacher.User.Dni ?? "-",
                PlaceCode = teacher.User?.WorkerLaborInformation?.PlaceCode ?? "-",
                WorkerCode = teacher.User?.WorkerLaborInformation?.WorkerCode ?? "-",
                AcademicDepartment = teacher.AcademicDepartment?.Name ?? "Sin Asignar",
                condition = teacher.User.WorkerLaborInformation?.WorkerLaborCondition?.Name ?? "Sing ASignar",
                regime = teacher.User.WorkerLaborInformation?.WorkerLaborRegime?.Name ?? "Sin Asignar",
                category = teacher.User.WorkerLaborInformation?.WorkerLaborCategory?.Name ?? "Sin Asignar",
                dedication = teacher.TeacherDedication?.Name ?? "Sin Asignar"
            };

            return View(model);
        }

        /// <summary>
        /// Obtiene el listado docentes para select2 client-side
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <returns>Retorna un 200 con un objeto</returns>
        [HttpGet("select/get")]
        public async Task<IActionResult> GetTeachersSelect(Guid? facultyId, Guid? careerId)
        {
            return Ok(new { items = await _teacherService.GetAllAsSelect2ClientSide(facultyId: facultyId, careerId: careerId) });
        }

        /// <summary>
        /// Obtiene el listado de docentes para select2 server-sde
        /// </summary>
        /// <returns>Return un 200 con un objeto</returns>
        [HttpGet("select/get-server-side")]
        public async Task<IActionResult> GetTeachersSelectServerSide()
        {
            var _params = _select2Service.GetRequestParameters();
            var _search = _select2Service.GetSearchTerm();
            return Ok(new { items = await _teacherService.GetTeachersSelect2(_params, _search) });
        }

        /// <summary>
        /// Obtiene el listado de docentes para select2 client-sided
        /// </summary>
        /// <param name="term">Texto de búsqueda</param>
        /// <returns>Retorna un 200 con un objeto</returns>
        [HttpGet("select/filter/get")]
        public async Task<IActionResult> GetTeachersSelect(string term)
        {
            return Ok(new { items = await _teacherService.GetAllAsSelect2ClientSide(keyWord: term) });
        }

        /// <summary>
        /// Obtiene el listado de paises
        /// </summary>
        /// <returns>Retorna un 200 con un objeto</returns>
        [HttpGet("countries/get")]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await _countryService.GetAllAsSelect2ClientSide();
            return Ok(new { countries });
        }

        /// <summary>
        /// Obtiene los centros de costo
        /// </summary>
        /// <returns>Retorna un 200 con un objeto</returns>
        [HttpGet("teachlaborselect/get")]
        public async Task<IActionResult> GetTeacherLaborSelect()
        {
            var dependencies = await _dependencyService.GetAllAsSelect2ClientSide();
            var campuses = await _campusService.GetAllAsSelect2ClientSide();

            return Ok(new { dependencies, campuses });
        }

        /// <summary>
        /// Obtiene el listado de la experiencia laboral del docente
        /// </summary>
        /// <param name="id">Identificaodr del docente</param>
        /// <returns>Retorna un 200 con un objeto</returns>
        [HttpPost("teacherExperience/{id}")]
        public async Task<IActionResult> GetTeacherExperience(Guid id)
        {
            var teacherInstructions = await _teacherExperienceService.GetAllAsModelA();

            return Ok(new { teacherInstructions });
        }

        /// <summary>
        /// Obtiene el listado de los estudios del docente
        /// </summary>
        /// <param name="userId">Identificador del docente</param>
        /// <returns>Retorna un 200 con un objeto</returns>
        [HttpGet("estudios/{userId}/datatable/get")]
        public async Task<IActionResult> GetTeacherInstructions(string userId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetStudiesDatatableByUser(parameters, userId);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte con los docentes 
        /// </summary>
        /// <param name="condicion">Identificador de la condición</param>
        /// <param name="dedicacion">Identificador de la dedicación</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="category">Identificador de la categoria</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="regimeId">Identificador del regimen</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("get/pdf")]
        public async Task<IActionResult> PrintPdfDataTable(Guid? condicion, Guid? dedicacion, Guid? academicDepartmentId, Guid? category, string search, Guid? regimeId)
        {
            if (condicion == Guid.Empty) condicion = null;
            if (dedicacion == Guid.Empty) dedicacion = null;
            if (category == Guid.Empty) dedicacion = null;
            if (academicDepartmentId == Guid.Empty) academicDepartmentId = null;
            if (regimeId == Guid.Empty) regimeId = null;

            var user = (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN) ?
                        null : await GetCurrentUserAsync());
            var data = await _teacherService.GetAllByConditionAndDedication(condicion, dedicacion, null, category, search, coordinatorId: user?.Id, academicDepartmentId, regimeId);

            var model = new TeacherPdfViewModel();

            var newModel = data
                .Select(x =>
                new TeacherItemViewModel
                {
                    id = x.id,
                    career = x.career,
                    category = x.category,
                    condition = x.condition,
                    createdAt = x.createdAt,
                    dedication = x.dedication,
                    email = x.email,
                    fullname = x.fullname,
                    maternalSurname = x.maternalSurname,
                    names = x.names,
                    paternalSurname = x.paternalSurname,
                    phoneNumber = x.phoneNumber,
                    userName = x.userName,
                    AcademicDepartment = x.AcademicDepartment
                })
                .ToList();
            if (condicion.HasValue && condicion != Guid.Empty)
                model.condition = (await _workerLaborConditionService.Get(condicion.Value)).Name;
            else
                model.condition = "Todas";

            if (dedicacion.HasValue && dedicacion != Guid.Empty)
                model.dedication = (await _teacherDedicationService.GetByIdAsync(dedicacion.Value)).Name;
            else
                model.dedication = "Todas";

            if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
                model.academicDepartment = (await _academicDepartmentService.Get(academicDepartmentId.Value)).Name;
            else
                model.academicDepartment = "Todas";

            if (category.HasValue && category != Guid.Empty)
                model.category = (await _workerLaborCategoryService.Get(category.Value)).Name;
            else
                model.category = "Todas";

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.teachers = newModel;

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
                Orientation = Orientation.Landscape,
                PaperSize = PaperKind.A4
            };


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Teacher/Pdf/Teachers.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/teacher/teacherspdf.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = htmlContent,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Listado-de-docentes.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Genera un reporte con los docentes 
        /// </summary>
        /// <param name="condicion">Identificador de la condición</param>
        /// <param name="dedicacion">Identificador de la dedicación</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="category">Identificador de la categoria</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="regimeId">Identificador del regimen</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get/excel")]
        public async Task<IActionResult> PrintExcelDataTable(Guid? condicion, Guid? dedicacion, Guid? academicDepartmentId, Guid? category, string search, Guid? regimeId)
        {
            if (condicion == Guid.Empty) condicion = null;
            if (dedicacion == Guid.Empty) dedicacion = null;
            if (academicDepartmentId == Guid.Empty) academicDepartmentId = null;
            if (category == Guid.Empty) category = null;
            if (regimeId == Guid.Empty) regimeId = null;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                ActivityCreateHeaderRow(worksheet);
                await LoadActivitiesPatternInformation(worksheet, condicion, dedicacion, academicDepartmentId, category, search, regimeId);
                worksheet.RangeUsed();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Listado de Docentes" + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }
        
        /// <summary>
        /// Crea las cabeceras para las tablas del reporte EXCEL 
        /// </summary>
        /// <param name="worksheet">Worsheet</param>
        protected static void ActivityCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 6;
            var column = 0;

            worksheet.Column(++column).Width = 5;
            SetHeaderRowStyle(worksheet, "#", column, 6);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "DEPARTAMENTO ACADÉMICO", column, 6);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "NOMBRE COMPLETO", column, 6);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "USUARIO", column, 6);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "DNI", column, 6);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "CORREO ELECTRÓNICO", column, 6);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "TELÉFONO", column, 6);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "CONDICIÓN", column, 6);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "CATEGORÍA", column, 6);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "DEDICACIÓN", column, 6);

            worksheet.SheetView.FreezeRows(position);
        }
        /// <summary>
        /// Genera la cabecera del reporte con estilos definidos
        /// </summary>
        /// <param name="worksheet">Worksheet</param>
        /// <param name="headerName">Nombre la cabecera</param>
        /// <param name="column">Columna</param>
        /// <param name="position">Posición</param>
        protected static void SetHeaderRowStyle(IXLWorksheet worksheet, string headerName, int column, int? position = 1)
        {
            var fillColor = XLColor.FromArgb(0x0c618c);
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);
            var fontColor = XLColor.White;
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            const XLAlignmentHorizontalValues alignmentHorizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Column(column).Style.Alignment.Horizontal = alignmentHorizontal;
            worksheet.Cell(position.Value, column).Value = headerName;
            worksheet.Cell(position.Value, column).Style.Font.Bold = true;
            worksheet.Cell(position.Value, column).Style.Font.FontColor = fontColor;
            worksheet.Cell(position.Value, column).Style.Fill.BackgroundColor = fillColor;
            worksheet.Cell(position.Value, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(position.Value, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }

        /// <summary>
        /// Carga la información al reporte
        /// </summary>
        /// <param name="worksheet">Worsheet</param>
        /// <param name="condicion">Identificador de la condición</param>
        /// <param name="dedicacion">Identificador de la dedicación</param>
        /// <param name="academicDepartment">Identificador del departamento académico</param>
        /// <param name="category">Identificador de la categoria</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="regimeId">Identificador del regimen</param>
        /// <returns></returns>
        private async Task LoadActivitiesPatternInformation(IXLWorksheet worksheet, Guid? condicion, Guid? dedicacion, Guid? academicDepartment, Guid? category, string search, Guid? regimeId)
        {
            var user = (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN) ?
                       null : await GetCurrentUserAsync());

            var data = await _teacherService.GetAllByConditionAndDedication(condicion, dedicacion, null, category, search, coordinatorId: user?.Id, academicDepartment, regimeId);

            var cond = "";
            var dedic = "";
            var career = "";
            var categ = "";
            if (condicion.HasValue)
                cond = (await _workerLaborConditionService.Get(condicion.Value)).Name;
            else
                cond = "Todas";

            if (dedicacion.HasValue)
                dedic = (await _teacherDedicationService.GetByIdAsync(dedicacion.Value)).Name;
            else
                dedic = "Todas";

            if (academicDepartment.HasValue)
                career = (await _academicDepartmentService.Get(academicDepartment.Value)).Name;
            else
                career = "Todas";

            if (category.HasValue)
                categ = (await _workerLaborCategoryService.Get(category.Value)).Name;
            else
                categ = "Todas";

            //DETAILS
            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 2).Value = "Departamento Académico";
            worksheet.Cell(1, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 3).Value = career;
            //worksheet.Cell(2, 1).Style.Font.Bold = true;

            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 2).Value = "Condición";
            worksheet.Cell(2, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 3).Value = cond;
            //worksheet.Cell(2, 2).Style.Font.Bold = true;

            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(3, 2).Value = "Categoría";
            worksheet.Cell(3, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(3, 3).Value = categ;

            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(4, 2).Value = "Dedicación";
            worksheet.Cell(4, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(4, 3).Value = dedic;

            var row = 7;
            const int Counter = 1;
            const int ACADEMIC_DEPARTMENT = 2;
            const int FULLNAME = 3;
            const int USER = 4;
            const int DNI = 5;
            const int EMAIL = 6;
            const int PHONE = 7;
            const int CONDITION = 8;
            const int CATEGORY = 9;
            const int DEDICATION = 10;
            var countr = 1;
            if (data != null)
                foreach (var item in data)
                {
                    if (item != null)
                    {
                        SetInformationStyle(worksheet, row, Counter, (countr).ToString());
                        SetInformationStyle(worksheet, row, ACADEMIC_DEPARTMENT, item.AcademicDepartment);
                        SetInformationStyle(worksheet, row, FULLNAME, item.fullname);
                        SetInformationStyle(worksheet, row, USER, item.userName);
                        SetInformationStyle(worksheet, row, DNI, item.DNI);
                        SetInformationStyle(worksheet, row, EMAIL, item.email);
                        SetInformationStyle(worksheet, row, PHONE, item.phoneNumber);
                        SetInformationStyle(worksheet, row, CONDITION, item.condition);
                        SetInformationStyle(worksheet, row, CATEGORY, item.category);
                        SetInformationStyle(worksheet, row, DEDICATION, item.dedication);
                        row++;
                        countr++;
                    }
                }
        }

        /// <summary>
        /// Genera la información del reporte con estilos definidos
        /// </summary>
        /// <param name="worksheet"></param>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="data"></param>
        protected static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }

        /// <summary>
        /// Vista para agregar docentes
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("agregar")]
        public IActionResult Add()
        {
            return View();
        }

        /// <summary>
        /// Método para registrar un docente.
        /// </summary>
        /// <param name="model">Objeto con los datos del docente.</param>
        /// <returns>Return un Ok o BadRequest.</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(TeacherFieldsViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            if (await _userService.AnyByUserName(model.UserName))
                return BadRequest("El usuario especificado ya se encuentra registrado.");
            //ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            if (await _userService.AnyByUserName(model.Email))
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");
            //ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            try
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                //ModelState.AddModelError(nameof(model.Password), "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");

                var teacher = new ENTITIES.Models.Generals.Teacher()
                {
                    TeacherInformation = new TeacherInformation()
                    {
                        Resolution = new Resolution(),
                    }
                };
                var user = new ApplicationUser();
                FillApplicationUser(ref user, model);
                var identityResult = await _userManager.CreateAsync(user, model.Password);

                if (!identityResult.Succeeded)
                    return BadRequest("Ocurrió un problema al registrar.");

                var identityRoleResult = await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.TEACHERS);

                if (!identityRoleResult.Succeeded)
                    return BadRequest("Ocurrió un problema al registrar.");

                teacher.UserId = user.Id;
                //teacher.Condition = model.SelectedCondition;
                //teacher.TeacherDedicationId = model.SelectedDedication;
                await _teacherService.InsertAsync(teacher);
                return Ok();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Vista para editar el docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                if (id.Equals(Guid.Empty))
                    throw new ApplicationException($"No se pudo encontrar el usuario con el id {id}.");

                var teacher = await _teacherService.GetAsync(id);

                var user = await _userService.Get(id);

                var model = new EditTeacherViewModel()
                {
                    Id = teacher.UserId,
                    Fields = new EditTeacherFieldsViewModel()
                    {
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        UserName = user.UserName,
                        PaternalSurname = user.PaternalSurname,
                        MaternalSurname = user.MaternalSurname,
                        Name = user.Name,
                        Dni = user.Dni,
                        //SelectedCondition = teacher.Condition,
                        //SelectedDedication = teacher.TeacherDedicationId.Value
                    },
                    LaborFields = new EditTeacherLaborFieldsViewModel(),
                    TeacherInstruction = new TeacherInstructionViewModel(),
                    //TeacherInstruction = new TeacherInstructionViewModel()
                    //{
                    //    TeacherInstructionsViewModels = teacher.TeacherInformationId.HasValue ? (IEnumerable<TeacherInstructionViewModel>)await _teacherInstructionService.GetAllAsModelB(teacher.TeacherInformationId) : null
                    //},
                    TeacherExperience = new TeacherExperienceViewModel()
                };

                //model.TeacherInstruction = new TeacherInstructionViewModel()
                //{
                //    TeacherInstructionsViewModels = teacher.TeacherInformationId.HasValue ? (IEnumerable<TeacherInstructionViewModel>)await _teacherInstructionService.GetAllAsModelB(teacher.TeacherInformationId) : null
                //};

                if (teacher.TeacherInformationId.HasValue)
                {
                    teacher.TeacherInformation = await _teacherInformationService.GetAsync(teacher.TeacherInformationId.Value);
                    teacher.TeacherInformation.Resolution = await _resolutionService.GetAsync(teacher.TeacherInformation.ResolutionId.Value);
                    model.LaborFields = new EditTeacherLaborFieldsViewModel()
                    {
                        LaborType = teacher.TeacherInformation.LaborType,
                        Dedication = teacher.TeacherDedication == null ? "-" : teacher.TeacherDedication.Name,
                        DependencyId = teacher.TeacherInformation.DependencyId,
                        CampusId = teacher.TeacherInformation.CampusId,
                        Department = teacher.TeacherInformation.Department,

                        SeatCode = teacher.TeacherInformation.SeatCode,
                        WorkerCode = teacher.TeacherInformation.WorkerCode,
                        DateAdmission = $"{teacher.TeacherInformation.DateAdmission:dd/MM/yyyy}",
                        DateAppointment = $"{teacher.TeacherInformation.DateAppointment:dd/MM/yyyy}",
                        PathAppointment = teacher.TeacherInformation.PathAppointment,
                        DatePromotion = $"{teacher.TeacherInformation.DatePromotion:dd/MM/yyyy}",
                        PathPromotion = teacher.TeacherInformation.PathPromotion,

                        WorkloadHours = teacher.TeacherInformation.WorkloadHours,
                        WorkloadDedication = teacher.TeacherInformation.WorkloadDedication,
                        ResolutionNumber = teacher.TeacherInformation.Resolution.Number,
                        ResolutionIssueDate = $"{teacher.TeacherInformation.Resolution.IssueDate:dd/MM/yyyy}",
                        PathResolution = teacher.TeacherInformation.Resolution.FilePath,

                    };
                }

                var details = await _context.Teachers.Where(x => x.UserId == id)
                    .Select(x => new
                    {
                        condition = x.User.WorkerLaborInformation.WorkerLaborCondition.Name,
                        dedication = x.TeacherDedication.Name,
                        category = x.User.WorkerLaborInformation.WorkerLaborCategory.Name,
                        academicDepartment = x.AcademicDepartment.Name,
                        regime = x.User.WorkerLaborInformation.WorkerLaborRegime.Name,
                    })
                    .FirstOrDefaultAsync();

                model.LaborFields = new EditTeacherLaborFieldsViewModel
                {
                    Condition = details.condition ?? "Sin Asignar",
                    Dedication = details.dedication ?? "Sin Asignar",
                    Category = details.category ?? "Sin Asignar",
                    Regime = details.regime ?? "Sin Asignar",
                    Department = details.academicDepartment ?? "Sin Asignar"
                };

                return View(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Método para actualizar al docente
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del docecnte</param>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Devuelve un Ok o BadRequest.</returns>
        [Route("editar/{id}")]
        [HttpPost]
        public async Task<IActionResult> Edit(EditTeacherViewModel model, string id)
        {
            if (!ModelState.IsValid)
                return BadRequest("Complete correctamente todos los campos.");

            if (await _userService.AnyByUserName(model.Fields.UserName, id))
                return BadRequest("El usuario especificado ya se encuentra registrado.");
            //ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            if (await _userService.AnyByUserName(model.Fields.Email, id))
                return BadRequest("El correo electrónico especificado ya se encuentra registrado.");
            //ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!String.IsNullOrEmpty(model.Fields.Password))
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Fields.Password).Result.Succeeded;
                if (!passwordIsValid)
                    return BadRequest("La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }
            //ModelState.AddModelError(nameof(model.Fields.Password), "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");

            if (!ModelState.IsValid)
                return BadRequest(model);

            var teacher = await _teacherService.GetAsync(id);
            var user = await _userService.Get(teacher.UserId);
            FillEditApplicationUser(ref user, model.Fields);

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
                return BadRequest("Ocurrió un problema al registrar.");

            if (!String.IsNullOrEmpty(model.Fields.Password))
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Fields.Password);

            teacher.UserId = user.Id;
            //teacher.Condition = model.Fields.SelectedCondition;
            await _teacherService.UpdateAsync(teacher);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar al docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Devuelve un Ok o BadRequest.</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userService.Get(id);
            if (user != null)
            {
                var rolesToRemove = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                var userDependencies = await _userDependencyService.GetAllByFilters(id);
                await _userDependencyService.DeleteRange(userDependencies);

                var teacher = await _teacherService.GetAsync(id);
                if (teacher != null)
                    await _teacherService.DeleteAsync(teacher);

                await _userService.Delete(user);
                return Ok();
            }
            return BadRequest();
        }

        #region EDUCATION

        /// <summary>
        /// Obtiene el listado de los estudios del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/primaria-secundaria/listar")]
        public async Task<IActionResult> GetWorkerSchoolDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var pagedList = await _workerSchoolDegreeService.GetWorkerSchoolDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerSchoolDegreeService.GetWorkerSchoolDegreesQuantity(id);
            var result = GetDataTablePaginationObject(filterRecords, pagedList);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los estudios tipo bachiller del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/bachilleratos/listar")]
        public async Task<IActionResult> GetWorkerBachelorDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerBachelorDegreeService.GetWorkerBachelorDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerBachelorDegreeService.GetWorkerBachelorDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los diplomados del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/diplomados/listar")]
        public async Task<IActionResult> GetWorkerDiplomates(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerDiplomateService.GetWorkerDiplomatesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerDiplomateService.GetWorkerDiplomatesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los doctorados del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/doctorados/listar")]
        public async Task<IActionResult> GetWorkerDoctoralDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las maestrias del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/maestrias/listar")]
        public async Task<IActionResult> GetWorkerMasterDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerMasterDegreeService.GetWorkerMasterDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerMasterDegreeService.GetWorkerMasterDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de otros estudios del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/otros-estudios/listar")]
        public async Task<IActionResult> GetWorkerOtherStudies(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerOtherStudyService.GetWorkerOtherStudiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerOtherStudyService.GetWorkerOtherStudiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de estudios basicos del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/colegiaturas/listar")]
        public async Task<IActionResult> GetWorkerProfessionalSchools(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerProfessionalSchoolService.GetWorkerProfessionalSchoolsByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerProfessionalSchoolService.GetWorkerProfessionalSchoolsQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los titulos profesionales
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/titulos-profesionales/listar")]
        public async Task<IActionResult> GetWorkerProfessionalTitles(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerProfessionalTitleService.GetWorkerProfessionalTitlesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerProfessionalTitleService.GetWorkerProfessionalTitlesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las especialidades del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/especialidades/listar")]
        public async Task<IActionResult> GetWorkerSecondSpecialties(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerSecondSpecialtyService.GetWorkerSecondSpecialtiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerSecondSpecialtyService.GetWorkerSecondSpecialtiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los estudios técnicos del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/estudios-tecnicos/listar")]
        public async Task<IActionResult> GetWorkerTechnicalStudies(string id)
        {

            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerTechnicalStudyService.GetWorkerTechnicalStudiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerTechnicalStudyService.GetWorkerTechnicalStudiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las capacitaciones del docente
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{id}/capacitaciones/listar")]
        public async Task<IActionResult> GetWorkerTrainings(string id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerTrainingService.GetWorkerTrainingDatatble(parameters, id, null);

            return Ok(result);
        }


        /// <summary>
        /// Método para obtener los datos para ser usado en tablas
        /// </summary>
        /// <typeparam name="T">Tipo de Objeto</typeparam>
        /// <param name="filterRecords">Cantidad de datos </param>
        /// <param name="pagedList">Pagina filtrada</param>
        /// <returns></returns>
        private object GetDataTablePaginationObject<T>(int filterRecords, List<T> pagedList)
        {
            return new
            {
                draw = ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.DRAW_COUNTER,
                recordsTotal = filterRecords,
                recordsFiltered = filterRecords,
                data = pagedList
            };
        }

        /// <summary>
        /// Método para obtener los parametros de la tabla
        /// </summary>
        /// <returns>Retorna un objeto</returns>
        private PaginationParameter GetDataTablePaginationParameter()
        {
            var sentparameters = _dataTablesService.GetSentParameters();

            var paginationParameter = new PaginationParameter
            {
                SortOrder = sentparameters.OrderDirection,
                SortField = sentparameters.OrderColumn,
                CurrentNumber = sentparameters.PagingFirstRecord,
                RecordsPerPage = sentparameters.RecordsPerDraw,
                SearchValue = ""
            };
            return paginationParameter;
        }
        #endregion


        /// <summary>
        /// Método guardar los datos del usuario
        /// </summary>
        /// <param name="user">Usuario</param>
        /// <param name="model">Objeto que contiene los datos del usuario actualizados</param>
        [NonAction]
        private void FillApplicationUser(ref ApplicationUser user, TeacherFieldsViewModel model)
        {
            user.Name = model.Name;
            user.PaternalSurname = model.PaternalSurname;
            user.MaternalSurname = model.MaternalSurname;
            user.Email = model.Email;
            user.UserName = model.UserName;
            user.PhoneNumber = model.PhoneNumber;
            user.Dni = model.Dni;
        }

        /// <summary>
        /// Método guardar los datos del usuario
        /// </summary>
        /// <param name="user">Usuario</param>
        /// <param name="model">Objeto que contiene los datos del usuario actualizados</param>
        [NonAction]
        private void FillEditApplicationUser(ref ApplicationUser user, EditTeacherFieldsViewModel model)
        {
            user.Name = model.Name;
            user.PaternalSurname = model.PaternalSurname;
            user.MaternalSurname = model.MaternalSurname;
            user.Email = model.Email;
            user.UserName = model.UserName;
            user.PhoneNumber = model.PhoneNumber;
        }
    }
}
