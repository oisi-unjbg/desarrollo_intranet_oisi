using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ReportViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherAssistanceViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.TEACHING_QUALITY)]
    [Area("Admin")]
    [Route("admin/reportes")]
    public class ReportController : BaseController
    {
        private readonly ITeacherSectionService _teacherSectionService;
        //private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWorkingDayService _workingDayService;
        private readonly IClassService _classService;
        private readonly IPerformanceEvaluationUserService _performanceEvaluationUserService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ISurveyItemService _surveyItemService;
        private readonly ISurveyService _surveyService;
        private readonly ITeacherSurveyService _teacherSurveyService;
        private readonly IPerformanceEvaluationService _performanceEvaluationService;
        private readonly ISurveyUserService _surveyUserService;
        private readonly ISectionService _sectionService;
        private readonly ITeacherAssistanceService _teacherAssistanceService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        protected ReportSettings _reportSettings;

        public ReportController(UserManager<ApplicationUser> userManager,
            IConverter dinkConverter,
            IWebHostEnvironment environment,
            IViewRenderService viewRenderService,
            IWorkingDayService workingDayService,
            IFacultyService facultyService,
            ICareerService careerService,
            ITeacherSectionService teacherSectionService,
            IDataTablesService dataTablesService,
            ISurveyItemService surveyItemService,
            ISurveyService surveyService,
            ITeacherScheduleService teacherScheduleService,
            ITeacherSurveyService teacherSurveyService,
            IPerformanceEvaluationService performanceEvaluationService,
            ISurveyUserService surveyUserService,
            ITeacherAssistanceService teacherAssistanceService,
            ISectionService sectionService,
            IConfiguration configuration,
            IClassService classService,
            IPerformanceEvaluationUserService performanceEvaluationUserService,
            ITeacherService teacherService,
            ITermService termService,
            IUserService userService,
            IAcademicDepartmentService academicDepartmentService,
            IConfigurationService configurationService,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(userManager, configuration, termService, configurationService)
        {
            //_userManager = userManager;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _careerService = careerService;
            _facultyService = facultyService;
            _teacherService = teacherService;
            _userService = userService;
            _academicDepartmentService = academicDepartmentService;
            _teacherSectionService = teacherSectionService;
            _dataTablesService = dataTablesService;
            _surveyItemService = surveyItemService;
            _surveyService = surveyService;
            _teacherSurveyService = teacherSurveyService;
            _performanceEvaluationService = performanceEvaluationService;
            _surveyUserService = surveyUserService;
            _teacherAssistanceService = teacherAssistanceService;
            _sectionService = sectionService;
            _teacherScheduleService = teacherScheduleService;
            _workingDayService = workingDayService;
            _classService = classService;
            _performanceEvaluationUserService = performanceEvaluationUserService;
            _reportSettings = reportSettings.Value;
        }

        #region ASISTENCIA DEL DIA

        /// <summary>
        /// Vista donde se lista los docentes con carga academica asignada en base a un periodo
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("asistencia-dia")]
        public IActionResult DailyAssistance()
        {
            return View();
        }

        /// <summary>
        /// Listado de docentes con carga academica asignada en base a los siguientes parámetros
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de los docentes para ser usado en tablas</returns>
        [HttpGet("asistencia-dia/get")]
        public async Task<IActionResult> GetTeachersDailyAssistance(Guid term, Guid? academicDepartmentId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetAllByTermandCareer2(parameters, term, null, null, null, searchValue, academicDepartmentId, User);
            return Ok(result);
        }

        /// <summary>
        /// Reporte en donde se lista los horarios asignados al docente 
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <returns></returns>
        [Route("asistencia-dia/pdf")]
        public async Task<IActionResult> Report2(Guid term, Guid academicDepartmentId, string teacherId = null)
        {
            //var startDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startdate);
            //var endDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(enddate);
            var termEntity = await _termService.Get(term);
            var auxterm = await _termService.Get(term);

            if (auxterm == null)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            var model = new ReportDailyAssistanceViewModel();

            model.HeaderText = _reportSettings.Report2HeaderText;

            if (academicDepartmentId != Guid.Empty)
            {
                var academicDepartment = await _academicDepartmentService.Get(academicDepartmentId);
                if (academicDepartment != null)
                {
                    model.AcademicDepartment = academicDepartment.Name;
                    var faculty = await _facultyService.Get(academicDepartment.FacultyId);
                    model.Faculty = faculty.Name;
                }
            }
            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = auxterm.Year;
            model.Cycle = auxterm.Number;

            //componente curricular = Course = asignatura
            var sections = await _teacherScheduleService.GetDaiylyReportAsTemplateA(auxterm.Id, null, termEntity.ClassStartDate.Date, termEntity.ClassEndDate.Date, teacherId, academicDepartmentId);

            model.Details = sections.Select(x => new ReportDailyAssistanceDetail
            {
                ClassRoom = x.Classroom,
                CurriculumComponent = x.Course,
                Cycle = x.Cycle.ToString(),
                NumberOfStudents = x.Students.ToString(),
                Schedule = x.Schedule,
                Section = x.Section,
                Subject = x.Subject,
                Teacher = x.TeacherName
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"CONTROL DIARIO DEL DESARROLLO DE COMPONENTES CURRICULARES POR DOCENTE"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Report/DailyAssistancePdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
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
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
        #endregion

        #region ASISTENCIA DEL DIA 2

        /// <summary>
        /// Reporte que controla la asistencia del docente
        /// </summary>
        /// <returns></returns>
        [HttpGet("asistencia-docente")]
        public IActionResult DailyAssistance2()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de docentes donde se detalla su hora de entrada y salida.
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un objeto para ser usado en tablas</returns>
        [Route("asistencia-docente/get")]
        public async Task<IActionResult> GetTeacher(string teacherId, string startDate, string search)
        {
            var startdatetime = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(startDate))
                startdatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startDate);

            var sentParameters = _dataTablesService.GetSentParameters();
            var searchValue = _dataTablesService.GetSearchValue();
            return Ok(await _workingDayService.GetTeachersDailyAssitance(sentParameters, teacherId, startdatetime, search, User));
        }

        /// <summary>
        /// Reporte en donde se detalla la asistencia del docente (Hora de entrada y salida) en base a los siguientes parámetros
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("asistencia-docente/exportar-pdf")]
        public async Task<IActionResult> PrintPdfDataTable(string teacherId, string startDate, string search)
        {
            var startdatetime = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(startDate))
                startdatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startDate);

            var _user = await GetCurrentUserAsync();
            var rrr = await _workingDayService.GetTeachersDailyAssitance(teacherId, startdatetime, search, User);
            var list = rrr.Select(
                    x => new TeacherAssistanceViewModel
                    {
                        Ind = x.Ind,
                        EndDate = x.EndDate,
                        FullName = x.FullName,
                        StartDate = x.StartDate,
                        Status = x.Status,
                        TeacherId = x.TeacherId,
                        Time = x.Time,
                        UserName = x.UserName
                    }
                ).ToList();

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


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/TeacherAssistance/Pdf.cshtml", list);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/pdf.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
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

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Parte-general-asistencia-docente.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Reporte en donde se detalla la asistencia del docente (Hora de entrada y salida) en base a los siguientes parámetros
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("asistencia-docente/exportar-excel")]
        public async Task<IActionResult> GetExcel(string teacherId, string startDate, string search)
        {
            var startdatetime = DateTime.Now;
            if (!string.IsNullOrEmpty(startDate))
                startdatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startDate);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadInformation(worksheet, teacherId, startdatetime, search);

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte_Asistencia.xlsx");
                }
            }
        }

        /// <summary>
        /// Carga la información de la asistencia docente en un worsheet
        /// </summary>
        /// <param name="worksheet">Área de trabajo EXCEL</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de búsqueda</param>
        private async Task LoadInformation(IXLWorksheet worksheet, string teacherId, DateTime startDate, string search)
        {
            var _user = await GetCurrentUserAsync();

            var rrr = await _workingDayService.GetTeachersDailyAssitance(teacherId, startDate, search, User);
            var list = rrr.Select(
                    x => new TeacherAssistanceViewModel
                    {
                        Ind = x.Ind,
                        EndDate = x.EndDate,
                        FullName = x.FullName,
                        StartDate = x.StartDate,
                        Status = x.Status,
                        TeacherId = x.TeacherId,
                        Time = x.Time,
                        UserName = x.UserName
                    }
                ).ToList();

            for (int i = 0; i < list.Count; i++)
            {
                list[i].Ind = i + 1;
            }

            var row = 2;
            const int NOMBRE_COMPLETO = 1;
            const int CODIGO = 2;
            const int HORA_ENTRADA = 3;
            const int HORA_SALIDA = 4;
            const int ESTADO = 5;

            for (int i = 0; i < list.Count; i++)
            {
                SetInformationStyle(worksheet, row, NOMBRE_COMPLETO, list[i].FullName);
                SetInformationStyle(worksheet, row, CODIGO, list[i].UserName);
                SetInformationStyle(worksheet, row, HORA_ENTRADA, list[i].StartDate);
                SetInformationStyle(worksheet, row, HORA_SALIDA, list[i].EndDate);
                SetInformationStyle(worksheet, row, ESTADO, ConstantHelpers.WORKING_DAY.STATUS.VALUES.ContainsKey(list[i].Status) ?
             ConstantHelpers.WORKING_DAY.STATUS.VALUES[list[i].Status] : "-");
                row++;
            }
        }

        /// <summary>
        /// Coloca las cabeceras a la hoja excel para el reporte de asistencia diaria
        /// </summary>
        /// <param name="worksheet">Área de trabajo EXCEL</param>
        /// <param name="headerName">Nombre de la cabecera</param>
        /// <param name="column">Número de columna</param>
        protected static void SetHeaderRowStyle(IXLWorksheet worksheet, string headerName, int column)
        {
            const int position = 1;
            var fillColor = XLColor.FromArgb(0x0c618c);
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);
            var fontColor = XLColor.White;
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            const XLAlignmentHorizontalValues alignmentHorizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Column(column).Style.Alignment.Horizontal = alignmentHorizontal;
            worksheet.Cell(position, column).Value = headerName;
            worksheet.Cell(position, column).Style.Font.Bold = true;
            worksheet.Cell(position, column).Style.Font.FontColor = fontColor;
            worksheet.Cell(position, column).Style.Fill.BackgroundColor = fillColor;
            worksheet.Cell(position, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(position, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }

        /// <summary>
        /// Coloca las cabeceras a la hoja excel para el reporte de asistencia diaria
        /// </summary>
        /// <param name="worksheet">Área de trabajo EXCEL</param>
        protected static void CreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "NOMBRE_COMPLETO", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "CODIGO", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "HORA_ENTRADA", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "HORA_SALIDA", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "ESTADO", column);


            worksheet.SheetView.FreezeRows(position);
        }
        /// <summary>
        /// Metodo por defecto para colocar información en el excel
        /// </summary>
        /// <param name="worksheet">Área de trabajo</param>
        /// <param name="row">Fila</param>
        /// <param name="column">Columna</param>
        /// <param name="data">Información a colocar</param>
        protected static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
        #endregion

        #region ASISTENCIA MENSUAL

        /// <summary>
        /// Reporte donde se lista la asistencia mensual de los docentes
        /// </summary>
        /// <returns>Retorna la vista principal del reporte</returns>
        [HttpGet("asistencia-mensual")]
        public IActionResult MonthlyAssistance()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de docentes detallando la asistencia mensual
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns></returns>
        [Route("asistencia-mensual/get")]
        public async Task<IActionResult> GetTeacherMonthlyAssistance(string teacherId, string startDate, string search)
        {
            var model = await _workingDayService.GetMonthlyAssistance(teacherId, startDate, search, User);
            var newModel = model.List
                .Select(x => new ReportMonthlyAssitance
                {
                    Career = x.Career,
                    FullName = x.FullName,
                    TeacherId = x.TeacherId,
                    UserName = x.UserName,
                    Months = x.Months
                })
                .ToList();

            return PartialView("/Areas/Admin/Views/Report/_MonthlyAssistanceTable.cshtml", newModel);
        }

        /// <summary>
        /// Se genera un reporte donde se lista los docentes detallando la asistencia mensual
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("asistencia-mensual/exportar-pdf")]
        public async Task<IActionResult> PrintPdfMonthlyAssistanceDataTable(string teacherId, string startDate, string search)
        {
            var model = await _workingDayService.GetMonthlyAssistance(teacherId, startDate, search, User);
            var month = string.IsNullOrEmpty(startDate) ? DateTime.UtcNow.Month : Convert.ToInt32(startDate.Split("-")[0]);
            var year = string.IsNullOrEmpty(startDate) ? DateTime.UtcNow.Year : Convert.ToInt32(startDate.Split("-")[1]);
            var newModel = model.List
                .Select(x => new ReportMonthlyAssitance
                {
                    Career = x.Career,
                    FullName = x.FullName,
                    TeacherId = x.TeacherId,
                    UserName = x.UserName,
                    Months = x.Months,
                    month = month,
                    year = year,
                })
                .ToList();

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 15,
                    Left = 15,
                    Right = 15,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Report/MonthlyAssistancePdf.cshtml", newModel);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/pdf.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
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

            var fileContents = _dinkConverter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Parte-general-asistencia-docente.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Se genera un reporte donde se lista los docentes detallando la asistencia mensual
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="startDate">Fecha</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("asistencia-mensual/exportar-excel")]
        public async Task<IActionResult> GetExcelMonthlyAssistance(string teacherId, string startDate, string search)
        {
            var month = string.IsNullOrEmpty(startDate) ? DateTime.UtcNow.Month : Convert.ToInt32(startDate.Split("-")[0]);
            var year = string.IsNullOrEmpty(startDate) ? DateTime.UtcNow.Year : Convert.ToInt32(startDate.Split("-")[1]);
            DateTime dateee = new DateTime(year, month, 01);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderMonthlyAssistanceRow(worksheet, dateee);
                await LoadInformationMonthlyAssistance(worksheet, teacherId, startDate, search, dateee);

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte_Asistencia.xlsx");
                }
            }
        }

        /// <summary>
        /// Carga la información de la asistencia mensual del docente en un worsheet
        /// </summary>
        /// <param name="worksheet"></param>
        /// <param name="teacherId"></param>
        /// <param name="startDate"></param>
        /// <param name="search"></param>
        /// <param name="date"></param>
        private async Task LoadInformationMonthlyAssistance(IXLWorksheet worksheet, string teacherId, string startDate, string search, DateTime date)
        {
            var model = await _workingDayService.GetMonthlyAssistance(teacherId, startDate, search, User);
            var list = model.List
                .Select(x => new ReportMonthlyAssitance
                {
                    Career = x.Career,
                    FullName = x.FullName,
                    TeacherId = x.TeacherId,
                    UserName = x.UserName,
                    Months = x.Months
                })
                .ToList();

            var row = 2;
            const int NOMBRE_COMPLETO = 1;
            const int CODIGO = 2;
            const int CAREER = 3;
            const int START_DAY = 4;

            for (int i = 0; i < list.Count; i++)
            {
                SetInformationStyle(worksheet, row, NOMBRE_COMPLETO, list[i].FullName);
                SetInformationStyle(worksheet, row, CODIGO, list[i].UserName);
                SetInformationStyle(worksheet, row, CAREER, list[i].Career);
                for (int j = 1; j <= DateTime.DaysInMonth(date.Year, date.Month); j++)
                {
                    var v = (byte)list[i].Months[(j - 1)];
                    SetInformationStyle(worksheet, row, START_DAY + (j - 1), Helpers.ConstantHelpers.WORKING_DAY.STATUS.VALUES.ContainsKey(v) ? Helpers.ConstantHelpers.WORKING_DAY.STATUS.VALUES[v] : "-");
                }
                row++;
            }
        }

        /// <summary>
        /// Coloca las cabeceras a la hoja excel para el reporte mensual docente
        /// </summary>
        /// <param name="worksheet">Área de trabajo EXCEL</param>
        protected static void CreateHeaderMonthlyAssistanceRow(IXLWorksheet worksheet, DateTime startDate)
        {
            const int position = 1;
            var column = 0;
            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "NOMBRE_COMPLETO", column);

            worksheet.Column(++column).Width = 10;
            SetHeaderRowStyle(worksheet, "CODIGO", column);

            worksheet.Column(++column).Width = 38;
            SetHeaderRowStyle(worksheet, "ESCUELA", column);


            for (int i = 1; i <= DateTime.DaysInMonth(startDate.Year, startDate.Month); i++)
            {
                worksheet.Column(++column).Width = 8;
                SetHeaderRowStyle(worksheet, i.ToString(), column);
            }

            worksheet.SheetView.FreezeRows(position);
        }
        #endregion

        #region ASISTENCIA CLASES     

        /// <summary>
        /// Vista donde se muestran las clases de las secciones
        /// </summary>
        /// <returns>Retorna una vista con el detalle de las clases</returns>
        [HttpGet("asistencias-clases")]
        public IActionResult ClassAssistance()
        {
            return View();
        }

        /// <summary>
        /// Listado de clases 
        /// </summary>
        /// <param name="termId"></param>
        /// <param name="academicdepartmentId"></param>
        /// <param name="teacherId"></param>
        /// <param name="courseId"></param>
        /// <param name="startSearchDate"></param>
        /// <param name="endSearchDate"></param>
        /// <returns></returns>
        [HttpGet("asistencias-clases/get")]
        public async Task<IActionResult> GetTeacherClassAssistance(Guid termId, Guid academicdepartmentId, string teacherId, Guid courseId, string startSearchDate, string endSearchDate)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classService.GetTeacherClassesReport(sentParameters, termId, null, teacherId, courseId, User, startSearchDate, endSearchDate, academicdepartmentId);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte donde se lista las clases detallando si fue dictada y el tema desarrollado
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="startSearchDate">Fecha de Inicio</param>
        /// <param name="endSearchDate">Fecha Fin</param>
        /// <param name="academicDepartmentId">Identificador del Departamento académico</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("asistencias-clases/reporte-excel")]
        public async Task<IActionResult> GetTeacherClassAssitanceExcel(Guid termId, Guid? careerId, string teacherId, Guid courseId, string startSearchDate, string endSearchDate, Guid? academicDepartmentId)
        {
            var data = await _classService.GetTeacherClassesExcelData(termId, careerId, teacherId, courseId, User, startSearchDate, endSearchDate, academicDepartmentId);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Horario");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Componente Curricular");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Grupo");
            dt.Columns.Add("Aula");
            dt.Columns.Add("N° Estudiantes");
            dt.Columns.Add("Docente(s)");
            dt.Columns.Add("Departamento(s) Académico");
            dt.Columns.Add("Tema Desarrollado");
            dt.Columns.Add("Videoconferencia Asociada");
            dt.Columns.Add("¿Dictada?");

            foreach (var item in data)
            {
                dt.Rows.Add(item.Schedule, item.Career, item.Course, item.AcademicYear, item.SectionCode, item.Classroom, item.StudentsCount, item.Teachers, item.AcademicDepartments, item.Subject, item.VirtualClass, item.Dictated);
            }


            dt.AcceptChanges();

            var fileName = $"Reporte-clases-Docentes.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera un reporte donde se lista las clases detallando si fue dictada y el tema desarrollado
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="startSearchDate">Fecha de Inicio</param>
        /// <param name="endSearchDate">Fecha Fin</param>
        /// <param name="academicDepartmentId">Identificador del Departamento académico</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("asistencias-clases/reporte")]
        public async Task<IActionResult> GetTeacherClassAssistanceReport(Guid termId, string teacherId, Guid courseId, string startSearchDate, string endSearchDate, Guid? academicDepartmentId)
        {
            var model = new ReportClassAssistanceViewModel();

            model.HeaderText = _reportSettings.GetTeacherClassAssistanceReportHeaderText;

            if (termId != Guid.Empty)
            {
                var auxterm = await _termService.Get(termId);
                model.Year = auxterm.Year;
            }
            //if (careerId != Guid.Empty)
            //{
            //    //var auxcareer = (await _careerService.GetCareerFacultyById(careerId)).FirstOrDefault();
            //    //model.Career = auxcareer.Name;
            //    //model.Faculty = auxcareer.Faculty.Name;
            //}
            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            //componente curricular = Course = asignatura
            var data = await _classService.GetTeachersClassReportData(termId, null, teacherId, courseId, User, startSearchDate, endSearchDate, academicDepartmentId);

            model.Details = data.Select(x => new ReportClassAssitance
            {
                career = x.career,
                course = x.course,
                section = x.section,
                teacher = x.teacher,
                classroom = x.classroom,
                academicyear = x.academicyear,
                cycle = x.cycle,
                schedule = x.schedule,
                start = x.start,
                students = x.students,
                subject = x.subject,
                IsDictated = x.IsDictated,
                VirtualClass = x.VirtualClass,
                DictatedDate = x.DictatedDate
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"CONTROL DESARROLLO DE COMPONENTES CURRICULARES"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Report/ClassAssistancePdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
        #endregion

        #region PERFORMANCE EVALUATION TEACHER

        /// <summary>
        /// Vista donde se encuentra el listado de docentes
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("satisfaccion-docente")]
        public IActionResult PerformanceEvaluationTeacher()
            => View();

        /// <summary>
        /// Listado de docentes en base a los siguientes parámetros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con la información de los docentes para ser usado en tablas.</returns>
        [HttpGet("satisfaccion-docente/profesores-get")]
        public async Task<IActionResult> PerformanceEvaluationTeacherGet(Guid termId, Guid? academicDepartmentId, string searchValue)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term != null)
                    termId = term.Id;
            }

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersDatatable(parameters, null, null, searchValue, termId, academicDepartmentId, User);
            return Ok(result);
        }

        /// <summary>
        /// Vista en donde se detalla los resultados de la evaluación de desempeño docente en base a los siguientes parámetros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="performanceEvaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("satisfaccion-docente/{teacherId}/periodo/{termId}/encuesta/{performanceEvaluationId}/detalle")]
        public async Task<IActionResult> PerformanceEvaluationTeacherDetail(Guid termId, string teacherId, Guid performanceEvaluationId)
        {
            var term = await _termService.Get(termId);
            if (term == null)
                term = new ENTITIES.Models.Enrollment.Term();
            var teacher = await _teacherService.GetAsync(teacherId);
            var user = await _userService.Get(teacherId);
            var performanceEvaluation = await _performanceEvaluationService.Get(performanceEvaluationId);

            var model = new PerformanceEvaluationTeacherDetailViewModel
            {
                TeacherFullName = user.FullName,
                TeacherId = user.Id,
                PerformanceEvaluationName = performanceEvaluation.Name,
                PerformanceEvaluationId = performanceEvaluationId,
                TermId = termId,
                TermName = term?.Name ?? ""
            };

            if (teacher.AcademicDepartmentId.HasValue)
            {
                var academicDepartment = await _academicDepartmentService.Get(teacher.AcademicDepartmentId.Value);
                model.AcademicDepartment = academicDepartment.Name;
            }

            return View(model);
        }

        /// <summary>
        /// PartialView donde se encuentran las preguntas de la evaluación de desempeño docente con su calificación del docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un PartialView</returns>
        [HttpGet("satisfaccion-docente/{teacherId}/evaluacion/{evaluationId}/detalle/{sectionId}")]
        public async Task<IActionResult> GetPerformanceEvaluationTeacherResult(string teacherId, Guid sectionId, Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetResultBySection(evaluationId, sectionId, teacherId);
            return PartialView("_PerformanceEvaluationTeacherPartial", result);
        }

        [HttpGet("satisfaccion-docente/{teacherId}/evaluacion/{evaluationId}/detalle/{sectionId}/pdf")]
        public async Task<IActionResult> GetPerformanceEvaluationTeacherResultPDF(string teacherId, Guid sectionId, Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetResultBySection(evaluationId, sectionId, teacherId);
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var teacher = await _teacherService.GetTeacherWithData(teacherId);
            var section = await _sectionService.GetWithCourseTermAndCourse(sectionId);
            var term = await _termService.Get(evaluation.TermId);

            var model = new PerformenaceEvaluationTeacherResultViewModel
            {
                Evaluation = evaluation.Name,
                Teacher = teacher.User.FullName,
                AcademicDepartment = teacher.AcademicDepartment?.Name,
                Section = section.Code,
                Course = $"{section.CourseTerm.Course.Code}-{section.CourseTerm.Course.Name}",
                Term = term.Name,
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png"),
                UserDetail = result,
                EvaluatedStudents = result.EvaluatedStudents
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"EVALUACIÓN DOCENTE - {teacher.User.FullName}"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Report/PerformanceEvaluationTeacherResultPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        [HttpGet("satisfaccion-docente/{teacherId}/evaluacion/{evaluationId}/detalle/{sectionId}/excel")]
        public async Task<IActionResult> GetPerformanceEvaluationTeacherResultEXCEL(string teacherId, Guid sectionId, Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetResultBySection(evaluationId, sectionId, teacherId);
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var teacher = await _teacherService.GetTeacherWithData(teacherId);
            var section = await _sectionService.GetWithCourseTermAndCourse(sectionId);
            var term = await _termService.Get(evaluation.TermId);

            var dt = new DataTable
            {
                TableName = $"Resultados"
            };

            dt.Columns.Add("PREGUNTAS");
            for (int j = result.Questions[0].Max; j > 0; j--)
            {
                dt.Columns.Add(ConstantHelpers.PERFORMANCE_EVALUATION.RATING_SCALE.GET_NAME(result.Questions[0].Max, (byte)j));
            }

            for (int i = 0; i < result.Questions.Count; i++)
            {
                var data = new List<string>
                {
                    result.Questions[i].Description.Trim()
                };
                for (var j = result.Questions[i].Max; j > 0; j--)
                {
                    data.Add($"{result.Questions[i].Responses[(j - 1)].Count}");
                }

                dt.Rows.Add(data.ToArray());
            }

            dt.AcceptChanges();
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            string fileName = $"RESULTADOS DEL DOCENTE {teacher.User.FullName}.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(8);

                var mergeRangeColumn = 'E';

                //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img));
                //worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("E1")).Scale(0.5);

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Resultados del Docente";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = "DOCENTE";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 11;
                worksheet.Cell(4, 2).Value = $"{teacher.User.FullName}";
                worksheet.Range($"B4:{mergeRangeColumn}4").Merge();

                worksheet.Cell(5, 1).Value = "EVALUACIÓN / PERIODO";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = $"'{evaluation.Name} / {term.Name}";
                worksheet.Range($"B5:{mergeRangeColumn}5").Merge();

                worksheet.Cell(6, 1).Value = "CURSO / SECCIÓN";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = $"{section.CourseTerm.Course.Code}-{section.CourseTerm.Course.Name} / {section.Code}";
                worksheet.Range($"B6:{mergeRangeColumn}6").Merge();

                worksheet.Cell(7, 1).Value = "PROMEDIO FINAL";
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Value = $"'{result.Qualification:0.00}";
                worksheet.Range($"B7:{mergeRangeColumn}7").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        [HttpGet("satisfaccion-docente/{evaluationId}/consolidado-docente-seccion-pdf")]
        [HttpGet("satisfaccion-docente/{evaluationId}/consolidado-docente-seccion-pdf/departamento/{academicDepartmentId}")]
        public async Task<IActionResult> GetConsolidatedPerformanceEvaluationTeacherSectionPDF(Guid evaluationId, Guid? academicDepartmentId)
        {
            var model = await _performanceEvaluationService.GetReportSectionConsolidated(evaluationId, academicDepartmentId);
            model.Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Resultados evaluación desempeño docente por sección"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Report/Pdf/ConsolidatedPerformanceEvaluationTeacherSectionPdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        [HttpGet("satisfaccion-docente/{evaluationId}/consolidado-docente-seccion-excel")]
        [HttpGet("satisfaccion-docente/{evaluationId}/consolidado-docente-seccion-excel/departamento/{academicDepartmentId}")]
        public async Task<IActionResult> GetConsolidatedPerformanceEvaluationTeacherSectionEXCEL(Guid evaluationId, Guid? academicDepartmentId)
        {
            var model = await _performanceEvaluationService.GetReportSectionConsolidated(evaluationId, academicDepartmentId);

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("DOCENTE");
            dt.Columns.Add("COD. ASIGNATURA");
            dt.Columns.Add("NOMBRE ASIGNATURA");
            dt.Columns.Add("SECCIÓN");
            dt.Columns.Add("PROMEDIO");

            foreach (var teacher in model.Teachers)
            {

                foreach (var section in teacher.Sections)
                {
                    dt.Rows.Add(
                        teacher.FullName,
                        section.CourseCode,
                        section.Course,
                        section.Code,
                        $"{section.Average:00.00}"
                        );
                }

                //dt.Rows.Add(
                //       "",
                //       "",
                //       "",
                //       "PROMEDIO",
                //       $"{teacher.Average:00.00}"
                //       );
            }

            dt.AcceptChanges();

            string fileName = $"Resultados evaluación desempeño docente por sección.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(5);

                var mergeRangeColumn = 'D';

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"{model.EvaluationName}";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = $"{model.AcademicDepartment}";
                worksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A4:{mergeRangeColumn}4").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        #endregion
    }
}
