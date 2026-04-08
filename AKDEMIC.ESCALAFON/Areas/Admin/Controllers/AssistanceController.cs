using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Spire.Xls;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Spreadsheet;
using ClosedXML.Excel;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.AssistanceViewModels;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/control-asistencia")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class AssistanceController : BaseController
    {
        private readonly IWorkingDayService _workingDayService;
        private readonly IUserService _userService;
        private readonly ITermService _termService;

        public AssistanceController(
            IWorkingDayService workingDayService,
            IUserService userService,
            ITermService termService)
        {
            _workingDayService = workingDayService;
            _userService = userService;
            _termService = termService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("reporte-consolidado")]
        public IActionResult ConsolidatedReport() => View();

        #region -- SUBIDA DE ARCHIVOS

        /// <summary>
        /// En la vista se encuentran los formatos existentes, Este metodo recibe el excel y el tipo de formato y inserta un registros de asistencia
        /// </summary>
        /// <param name="file"></param>
        /// <param name="formatType"></param>
        /// <returns>Retorna un Ok o BadRequest dependiendo si encontro un error o no</returns>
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
        /// Metodo privado que lee un excel, segun un formato 1 y inserta un registro de asistencia
        /// </summary>
        /// <param name="file">archivo excel</param>
        /// <returns>Retorna un Ok o BadRequest dependiendo si encontro un error o no</returns>
        private async Task<IActionResult> ImportDataFromExcelFormat1(IFormFile file)
        {
            try
            {
                var list = new List<WorkingDay>();
                var term = await _termService.GetActiveTerm();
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
                        return BadRequest("Formato de fecha inválido");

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
        /// Metodo privado que lee un excel, segun un formato 2 y inserta un registro de asistencia
        /// </summary>
        /// <param name="file">archivo excel</param>
        /// <returns>Retorna un Ok o BadRequest dependiendo si encontro un error o no</returns>
        private async Task<IActionResult> ImportDataFromExcelFormat2(IFormFile file)
        {
            try
            {
                var result = new List<WorkingDay>();
                var term = await _termService.GetActiveTerm();

                Spire.Xls.Workbook workbook = new Spire.Xls.Workbook();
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
                        return BadRequest($"No se encontró al usuario {rowUser}.");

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

        #endregion

        #region -- FORMATOS --

        /// <summary>
        /// General un formato excel, dependiendo del tipo de formato seleccionado
        /// </summary>
        /// <param name="formatType">indicador del tipo de formato</param>
        /// <returns>Devuelve un archivo excel, dependiendo del tipo de formato especificado</returns>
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
        /// Crea la cabecera del formato 1
        /// </summary>
        /// <param name="worksheet">Hoja de Excel</param>
        protected static void CreateFormatHeaderRowFormat1(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;
            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "CÓDIGO", column);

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
        /// Crea la cabecera del formato 2
        /// </summary>
        /// <param name="worksheet">Hoja de Excel</param>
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

        #region -- REPORTES --

        /// <summary>
        /// General un reporte consolidado de asistencia en formato excel 
        /// </summary>
        /// <param name="model">Objecto con los datos para generar el reporte</param>
        /// <returns>Devuelve un archivo excel, con los datos de asistencia</returns>
        [HttpPost("obtener-consolidado")]
        public async Task<IActionResult> GetConsolidatedExcel(ConsolidatedReportViewModel model)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Report Consolidado");
                var startDateTime = ConvertHelpers.DatepickerToDatetime(model.StartDate);
                var endDateTime = ConvertHelpers.DatepickerToDatetime(model.EndDate);
                CreateHeaderRowConsolidatedReport(worksheet);
                await LoadConsolidatedInformation(worksheet, startDateTime, endDateTime, model.UsersId);

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte_Consolidado_Asistencia.xlsx");
                }
            }
        }

        /// <summary>
        /// Crea la cabecera del Reporte consolidado Excel
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        protected static void CreateHeaderRowConsolidatedReport(IXLWorksheet worksheet)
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
        /// Carga la informacion dena lista de usuarios, en base al rango de fechas proporcionadas para general un reporte consolidado de asistencias
        /// </summary>
        /// <param name="worksheet">Hoja de excel</param>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha de fin</param>
        /// <param name="usersId">Usuario</param>
        /// <returns>Da formato y estilo a la hoja de excel en base a la informacion cargada</returns>
        private async Task LoadConsolidatedInformation(IXLWorksheet worksheet, DateTime startDate, DateTime endDate, List<string> usersId)
        {
            var result = await _workingDayService.GetConsolidatedWorkingDayByMonth(startDate, endDate, usersId);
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

        #endregion
    }
}
