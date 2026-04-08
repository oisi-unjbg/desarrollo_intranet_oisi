using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherAssistanceViewModel;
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
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY+ "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("Admin")]
    [Route("admin/asistencia-docente")]
    public class TeacherAssistanceController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IWorkingDayService _workingDayService;
        private readonly ITeacherService _teacherService;
        private readonly ITeacherAssistanceService _teacherAssistanceService;
        private readonly IConverter _converter;
        private readonly IDataTablesService _dataTablesService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public TeacherAssistanceController(
            UserManager<ApplicationUser> userManager,
            IUserService userService,
            IWorkingDayService workingDayService,
            ITeacherService teacherService,
            ITeacherAssistanceService teacherAssistanceService,
            ITermService termService,
             IConverter converter,
             IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment) : base(userManager, termService)
        {
            _userService = userService;
            _workingDayService = workingDayService;
            _teacherService = teacherService;
            _teacherAssistanceService = teacherAssistanceService;
            _converter = converter;
            _dataTablesService = dataTablesService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Vista principal donde se marca asistencia a los docentes
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// Obtiene el listado de docentes
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de los docentes para ser usado en tablas.</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTeacher(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workingDayService.GetTeachersToTakeAssistanceDatatable(parameters, User, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Registra la asistencia del docente
        /// </summary>
        /// <param name="userId">Identificador del docente</param>
        /// <param name="status">Estado</param>
        /// <returns></returns>
        [Route("register/post")]
        [HttpPost]
        public async Task<IActionResult> RegisterAssistance(string userId, byte? status)
        {
            if (!status.HasValue)
                return BadRequest("No se ha seleccionado el estado.");

            var term = await GetActiveTerm();
            var currentDate = DateTime.UtcNow;

            var workingDays = await _workingDayService.GetWorkingDayByDateAndUser(currentDate, userId);

            if (workingDays.Any(y => !y.Endtime.HasValue && y.Status != ConstantHelpers.WORKING_DAY.STATUS.ABSENT))
            {
                var workingDay = workingDays.FirstOrDefault(x => !x.Endtime.HasValue && x.Status != ConstantHelpers.WORKING_DAY.STATUS.ABSENT);
                workingDay.Endtime = currentDate.TimeOfDay;

                await _workingDayService.Update(workingDay);
            }
            else
            {
                var entity = new WorkingDay
                {
                    TermId = term.Id,
                    UserId = userId,
                    RegisterDate = currentDate,
                    Status = ConstantHelpers.WORKING_DAY.STATUS.NORMAL
                };

                if (status != 3)
                    entity.StartTime = currentDate.TimeOfDay;

                if (status == 3)
                    entity.Status = ConstantHelpers.WORKING_DAY.STATUS.ABSENT;

                if (status == 4)
                    entity.Status = ConstantHelpers.WORKING_DAY.STATUS.LATE;

                await _workingDayService.Insert(entity);
            }


            return Ok();
        }

        #region -- SUBIDA DE ARCHIVOS

        /// <summary>
        /// Método para cargar un excel con los datos de las asistencias de los docentes
        /// </summary>
        /// <param name="file">Archivo EXCEL</param>
        /// <param name="formatType">Número del formato</param>
        /// <returns></returns>
        [Route("subir")]
        public async Task<IActionResult> UploadExcel(IFormFile file, byte formatType)
        {
            switch (formatType)
            {
                case ConstantHelpers.WORKING_DAY.TEACHER_ASSISTANCE_FORMAT.GENERAL:
                    return await ImportDataFromExcelFormat1(file);

                case ConstantHelpers.WORKING_DAY.TEACHER_ASSISTANCE_FORMAT.UNJBG_FORMAT:
                    return await ImportDataFromExcelFormat2(file);

                default:
                    return BadRequest("No se encontro el formato del archivo subido.");
            }
        }
        /// <summary>
        /// Método para carga un excel con el formato 1
        /// </summary>
        /// <param name="file">Archivo EXCEL</param>
        /// <returns>Devuelve un Ok o BadRequest.</returns>
        private async Task<IActionResult> ImportDataFromExcelFormat1(IFormFile file)
        {
            try
            {
                var list = new List<WorkingDay>();
                var term = await GetActiveTerm();
                /******************************************************/
                Spire.Xls.Workbook workbook = new Spire.Xls.Workbook();
                workbook.LoadFromStream(file.OpenReadStream());
                //Spire.Xls.Worksheet sheet = workbook.Worksheets[0];
                int i = 0;

                for (int j = 1; j < workbook.Worksheets[i].Rows.Count(); j++)
                {
                    var row = workbook.Worksheets[i].Rows[j].Cells[0].Value.ToString();

                    if (string.IsNullOrEmpty(row))
                    {
                        break;
                    }

                    var user = await _userService.GetByUserName(row);

                    var input = DateTime.TryParse(workbook.Worksheets[i].Rows[j].Cells[2].Value.ToString(), out var converteddateinput);
                    var output = DateTime.TryParse(workbook.Worksheets[i].Rows[j].Cells[3].Value.ToString(), out var converteddateoutput);

                    if (!input || !output)
                        return BadRequest("Formato de fecha inválido.");

                    var workingDay = new WorkingDay
                    {
                        TermId = term.Id,
                        UserId = user.Id,
                        RegisterDate = converteddateinput.ToUniversalTime(),
                        StartTime = converteddateinput.ToUniversalTime().TimeOfDay,
                        Endtime = converteddateoutput.ToUniversalTime().TimeOfDay,
                        Status = ConstantHelpers.WORKING_DAY.STATUS.NORMAL
                    };

                    list.Add(workingDay);
                }

                await _workingDayService.InsertRange(list);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// Método para carga un excel con el formato 2
        /// </summary>
        /// <param name="file">Archivo EXCEL</param>
        /// <returns>Devuelve un Ok o BadRequest.</returns>
        private async Task<IActionResult> ImportDataFromExcelFormat2(IFormFile file)
        {
            try
            {
                var result = new List<WorkingDay>();
                var term = await GetActiveTerm();

                var workbook = new Workbook();
                workbook.LoadFromStream(file.OpenReadStream());

                for (int i = 1; i < workbook.Worksheets[0].Rows.Count(); i++)
                {
                    var COLUMN_USER = 2;
                    var COLUMN_DATETIME = 3;
                    var COLUMN_IN = 4;
                    var COLUMN_OUT = 5;
                    var COLUMN_EXCEPTION = 6;

                    var rowUser = workbook.Worksheets[0].Rows[i].Cells[COLUMN_USER].Value.ToString();
                    var rowDateTime = workbook.Worksheets[0].Rows[i].Cells[COLUMN_DATETIME].Value.ToString();
                    var rowIn = workbook.Worksheets[0].Rows[i].Cells[COLUMN_IN].Value.ToString();
                    var rowOut = workbook.Worksheets[0].Rows[i].Cells[COLUMN_OUT].Value.ToString();
                    var rowException = workbook.Worksheets[0].Rows[i].Cells[COLUMN_EXCEPTION].Value.ToString();

                    var user = await _userService.GetByUserName(rowUser);

                    if (user is null)
                        user = await _userService.GetByFullName(rowUser);

                    var dateSplit = rowDateTime.Substring(0, 10).Trim().Split('/');
                    var timeSplit = rowDateTime.Substring(10, 11).Trim().Split(':');
                    var year = Convert.ToInt32(dateSplit[2]);
                    var month = Convert.ToInt32(dateSplit[1]);
                    var day = Convert.ToInt32(dateSplit[0]);
                    var hour = Convert.ToInt32(timeSplit[0]);
                    var min = Convert.ToInt32(timeSplit[1].Substring(0, 2));

                    if (timeSplit[1].Contains("p.m."))
                        hour += 12;

                    var dateTimeConverted = new DateTime(year, month, day, hour, min, 0);

                    if (user == null)
                        return BadRequest($"No se encontró al usuario. {rowUser}");

                    if (rowException.Trim() == "Invalido" || rowException.Trim() == "Repetido")
                        continue;

                    var dateTimeConvertedUTC = dateTimeConverted.ToUtcDateTime();

                    var entity = new WorkingDay();

                    if (string.IsNullOrEmpty(rowOut))
                    {
                        entity.RegisterDate = dateTimeConvertedUTC;
                        entity.TermId = term.Id;
                        entity.UserId = user.Id;
                        entity.IsTemp = true;
                        entity.StartTime = dateTimeConvertedUTC.TimeOfDay;
                        entity.Status = ConstantHelpers.WORKING_DAY.STATUS.NORMAL;
                        entity.IsTemp = true;
                        result.Add(entity);
                    }
                    else
                    {
                        entity = result.FirstOrDefault(x => x.IsTemp = true && !x.Endtime.HasValue && x.UserId == user.Id && x.RegisterDateLocal.Day == dateTimeConverted.Day);

                        if (entity != null)
                        {
                            entity.Endtime = dateTimeConvertedUTC.TimeOfDay;
                            entity.IsTemp = false;
                        }
                    }

                }

                await _workingDayService.InsertRange(result);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        protected static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }

        #endregion

        #region -- FORMATOS --

        /// <summary>
        /// Método para descargar el formato de la carga de excel
        /// </summary>
        /// <param name="formatType">Número de formato</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>

        [HttpGet("formato-excel")]
        public IActionResult GetExcelFormat(byte formatType)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add($"Formato de Carga");

                switch (formatType)
                {
                    case ConstantHelpers.WORKING_DAY.TEACHER_ASSISTANCE_FORMAT.GENERAL:
                        CreateFormatHeaderRowFormat1(worksheet);
                        break;

                    case ConstantHelpers.WORKING_DAY.TEACHER_ASSISTANCE_FORMAT.UNJBG_FORMAT:
                        CreateFormatHeaderRowFormat2(worksheet);
                        break;

                    default:
                        return BadRequest("No se ha encontrado el formato seleccionado.");
                }

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Carga de Asistencia - {ConstantHelpers.WORKING_DAY.TEACHER_ASSISTANCE_FORMAT.VALUES[formatType]}.xlsx");
                }
            }
        }

        /// <summary>
        /// Crea un archivo excel para la carga de asistencia dodcente
        /// </summary>
        /// <param name="worksheet">Hoja excel</param>
        protected static void CreateFormatHeaderRowFormat1(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "CODIGO", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "NOMBRE_COMPLETO", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "HORA_ENTRADA (dd/MM/yyyy HH:mm [24 horas])", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "HORA_SALIDA (dd/MM/yyyy HH:mm [24 horas])", column);

            //worksheet.Column(++column).Width = 20;
            //SetHeaderRowStyle(worksheet, "ESTADO", column);

            worksheet.SheetView.FreezeRows(position);
        }
        /// <summary>
        /// Crea un archivo excel para la carga de asistencia dodcente
        /// </summary>
        /// <param name="worksheet">Hoja excel</param>
        protected static void CreateFormatHeaderRowFormat2(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "AC-No.", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Cedula No.", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Nombre", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "Horario (dd/MM/yyyy hh:mm a.m. / p.m. [12 horas])", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Estado", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "NvoEstado", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Excepción", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "Operación", column);

            worksheet.SheetView.FreezeRows(position);
        }

        #endregion

        /// <summary>
        /// Genera un reporte donde se encuentra el listado de docentes donde se detalla la asistencia del día
        /// </summary>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("exportar-pdf")]
        public async Task<IActionResult> PrintPdfDataTable()
        {
            var _user = await GetCurrentUserAsync();
            var rrr = User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY) ? await _teacherService.GetAllPlusAssitance(secretaryId: _user.Id) : await _teacherService.GetAllPlusAssitance();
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
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Parte-general-asistencia-docente.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Genera un reporte donde se encuentra el listado de docentes donde se detalla la asistencia del día
        /// </summary>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("exportar-excel")]
        public async Task<IActionResult> GetExcel()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                //CreateHeaderRowFormat2(worksheet);
                CreateHeaderRow(worksheet);
                await LoadInformation(worksheet);
                //await LoadConsolidatedInformation(worksheet);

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
        /// Obtiene la lista consolidadas de la asistencia docente en base a los siguientes parámetros
        /// </summary>
        /// <param name="dateTime">Fec. Fin</param>
        /// <param name="endDate">Fec. Inicio</param>
        /// <returns>Retorna una archivo en formato EXCEL</returns>
        [HttpGet("obtener-consolidado")]
        public async Task<IActionResult> GetConsolidatedExcel(string dateTime, string endDate)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Report Consolidado");
                var startDateTime = ConvertHelpers.DatepickerToDatetime(dateTime);
                var endDateTime = ConvertHelpers.DatepickerToDatetime(endDate);
                CreateHeaderRowFormat2(worksheet);
                await LoadConsolidatedInformation(worksheet, startDateTime, endDateTime);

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
        /// Carga la información al excel
        /// </summary>
        /// <param name="worksheet">Archivo excel</param>
        private async Task LoadInformation(IXLWorksheet worksheet)
        {
            var _user = await GetCurrentUserAsync();

            var rrr = User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY) ? await _teacherService.GetAllPlusAssitance(secretaryId: _user.Id) : await _teacherService.GetAllPlusAssitance();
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
                SetInformationStyle(worksheet, row, ESTADO, ConstantHelpers.WORKING_DAY.STATUS.VALUES.ContainsKey(list[i].Status)?
                    ConstantHelpers.WORKING_DAY.STATUS.VALUES[list[i].Status] : "-");
                row++;
            }
        }

        /// <summary>
        /// Carga la información consolidada en el excel
        /// </summary>
        /// <param name="worksheet">Archivo excel</param>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        private async Task LoadConsolidatedInformation(IXLWorksheet worksheet, DateTime startDate, DateTime endDate)
        {
            var result = await _workingDayService.GetConsolidatedWorkingDayByMonth(startDate,endDate);
            var row = 2;
            const int TEACHER_NAME = 1;
            const int DAY = 2;
            const int DATE = 3;
            const int SCHEDULE = 4;
            const int FIRSTENTRY = 5;
            const int LASTEXIT = 6;
            const int DELAY = 7;

            foreach (var teacher in result)
            {
                foreach (var detail in teacher.Details)
                {
                    SetInformationStyle(worksheet, row, TEACHER_NAME, teacher.User);
                    SetInformationStyle(worksheet, row, DAY, detail.DayOfWeek);
                    SetInformationStyle(worksheet, row, DATE, detail.Date);
                    SetInformationStyle(worksheet, row, SCHEDULE, detail.ScheduleRange);
                    SetInformationStyle(worksheet, row, FIRSTENTRY, $"'{detail.FirstEntryStr}");
                    SetInformationStyle(worksheet, row, LASTEXIT, $"'{detail.LastExitStr}");
                    SetInformationStyle(worksheet, row, DELAY, detail.Delay);
                    row++;
                }
            }
        }
        /// <summary>
        /// Crea las cabeceras de las tablas para el reporte excel
        /// </summary>
        /// <param name="worksheet">Archivo excel</param>
        protected static void CreateHeaderRowFormat2(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "NOMBRE_COMPLETO", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "DIA", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "FECHA", column);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "HORARIO DOCENTE", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "1ER INGRESO", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "ULTIMA SALIDA", column);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "TIEMPO RETRASO", column);

            worksheet.SheetView.FreezeRows(position);
        }

        /// <summary>
        /// Crea las cabeceras de las tablas para el reporte excel
        /// </summary>
        /// <param name="worksheet">Archivo excel</param>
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
        /// Coloca estilos a la cabecera de las tablas en los reportes EXCEL
        /// </summary>
        /// <param name="worksheet">Archivo Excel</param>
        /// <param name="headerName">Nombre de la cabecera</param>
        /// <param name="column">Columna</param>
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
    }
}
