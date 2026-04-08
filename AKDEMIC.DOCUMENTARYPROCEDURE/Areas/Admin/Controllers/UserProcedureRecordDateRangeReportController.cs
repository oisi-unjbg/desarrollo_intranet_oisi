using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/usuarios/expedientes/reportes/fechas")]
    public class UserProcedureRecordDateRangeReportController : Controller
    {
        private readonly IUserProcedureRecordService _userProcedureRecordService;

        public UserProcedureRecordDateRangeReportController(IUserProcedureRecordService userProcedureRecordService)
        {
            _userProcedureRecordService = userProcedureRecordService;
        }

        /// <summary>
        /// Vista donde se generan el reporte sobre los expedientes de trámites TUPA
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Reporte donde se listan los expedientes de trámites TUPA por rango de fechas
        /// </summary>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("excel/get")]
        public async Task GetUserProcedureRecordDateRangeReportExcel(string startDate = null, string endDate = null)
        {
            DateTime? endDateUtc = null;
            DateTime? startDateUtc = null;

            if (endDate != null)
            {
                endDateUtc = ConvertHelpers.DatepickerToUtcDateTime(endDate);
            }

            if (startDate != null)
            {
                startDateUtc = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            }

            IEnumerable<UserProcedureRecord> userProcedureRecords = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userProcedureRecords = await _userProcedureRecordService.GetUserProcedureRecordsByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userProcedureRecords = await _userProcedureRecordService.GetUserProcedureRecordsByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userProcedureRecords = await _userProcedureRecordService.GetUserProcedureRecordsByStartDate(startDateUtc.Value);
            }
            else
            {
                userProcedureRecords = await _userProcedureRecordService.GetUserProcedureRecords();
            }

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add("REPOEXPETRAMRANGFECH");

                    worksheet.BoldThickBorderedCell("A2").Value = "FECHA DE INICIO";
                    worksheet.BoldThinBorderedCell("B2").Value = startDate;
                    worksheet.BoldThickBorderedCell("D2").Value = "FECHA DE FIN";
                    worksheet.BoldThinBorderedCell("E2").Value = endDate;

                    worksheet.BoldThickBorderedCell("A4").Value = "Nº";
                    worksheet.BoldThickBorderedCell("B4").Value = "FECHA RECIBIDO";
                    worksheet.BoldThickBorderedCell("C4").Value = "DOCUMENTO";
                    worksheet.BoldThickBorderedCell("D4").Value = "REMITENTE";
                    worksheet.BoldThickBorderedCell("E4").Value = "FOLIO";
                    worksheet.BoldThickBorderedCell("F4").Value = "ASUNTO";
                    worksheet.BoldThickBorderedCell("G4").Value = "DERIVADO A";
                    worksheet.BoldThickBorderedCell("H4").Value = "FECHA DE RECIBIDO - FIRMA";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var rowNumber = 5;

                    foreach (var userProcedureRecord in userProcedureRecords)
                    {
                        worksheet.ThinBorderedCell("A" + rowNumber).Value = userProcedureRecord.UserProcedure.GeneratedId;
                        worksheet.ThinBorderedCell("B" + rowNumber).Value = userProcedureRecord.ParsedCreatedAt;
                        worksheet.ThinBorderedCell("C" + rowNumber).Value = userProcedureRecord.UserProcedure.Procedure.Name;
                        worksheet.ThinBorderedCell("D" + rowNumber).Value = userProcedureRecord.UserProcedure.User.FullName;
                        worksheet.ThinBorderedCell("E" + rowNumber).Value = userProcedureRecord.Pages;
                        worksheet.ThinBorderedCell("F" + rowNumber).Value = userProcedureRecord.Subject;
                        worksheet.ThinBorderedCell("G" + rowNumber).Value = userProcedureRecord.UserProcedure.Dependency?.Name;
                        worksheet.ThinBorderedCell("H" + rowNumber).Value = "";
                        worksheet.Row(rowNumber).Height = 100;
                        rowNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Expedientes Trámites TUPA-Rango Fechas.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
