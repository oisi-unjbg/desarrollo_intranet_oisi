using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.Classifier;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE + "," +
        CORE.Helpers.ConstantHelpers.ROLES.COLLECTION + "," +
        ConstantHelpers.ROLES.TREASURY + "," +
        CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," +
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," +
        CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/clasificadores")]
    public class ClassifierController : BaseController
    {
        private readonly IClassifierService _classifierService;
        public ClassifierController(UserManager<ApplicationUser> userManager,
            IClassifierService classifierService, IDataTablesService dataTablesService) : base(userManager, dataTablesService)
        {
            _classifierService = classifierService;
        }
        /// <summary>
        /// Vista del reporte de ingresos por clasificadores 
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de clasificadores con el total de ingresos en el rango de fechas ingresado
        /// </summary>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a buscar</param>
        /// <returns>Objeto con lista de clasificadores</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search, int type, bool showAll)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classifierService.GetClassifiersDatatableReport(sentParameters, search, start, end, type, showAll);

            return Ok(result);
        }

        [HttpGet("get/total")]
        public async Task<IActionResult> GetTotalAmount(string startDate, string endDate, string search, int type)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _classifierService.GetClassifiersDatatableReportTotalAmount(search, start, end, type);

            return Ok($"S/. {result:F2}");
        }

        /// <summary>
        /// Genera el reporte de pagos realizados de un clasificador en formato Excel
        /// </summary>
        /// <param name="classifierId">Id del clasificador</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("get-pagos-excel")]
        public async Task<IActionResult> GetPaymentsExcel(Guid classifierId, string startDate, string endDate, int type)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var classifier = await _classifierService.Get(classifierId);
            var payments = await _classifierService.GetPaymentsByClassifierId(classifierId, start, end, type);

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("Numero-Serie");
            dt.Columns.Add("Creado por");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Descripción");
            dt.Columns.Add("Usuario Relacionado");
            dt.Columns.Add("Fec. Emisión");
            dt.Columns.Add("Fec. Pago");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Monto Total");

            foreach (var item in payments)
            {
                dt.Rows.Add(
                    $"{item.Serie}-{item.Number:00000000}",
                    item.CreatedBy,
                    item.PaymentType,
                    item.Description,
                    item.User,
                    item.IssueDate,
                    item.PaymentType,
                    item.Quantity,
                    item.TotalAmount
                    );
            }

            dt.Rows.Add(
                    "",
                    "",
                    "",
                    "",
                    "",
                    "",
                    "",
                    "TOTAL:",
                    payments.Sum(x => x.TotalAmount)
                    );

            dt.AcceptChanges();

            var fileName = $"PAGOS ASOCIADOS AL CLASIFICADOR {classifier.Code}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"PAGOS ASOCIADOS AL CLASIFICADOR {classifier.Code}", null /*img*/, 9);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }


        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetExcelReport(string startDate, string endDate, string search, bool showAll, int type)
        {
            DateTime? start = null;
            DateTime? end = null;
            var classifierReportParentDigits = 3;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var data = await _classifierService.GetClassifiersReportData(search, start, end, type, showAll);

            var classifiers = await _classifierService.GetAll();
            var parents = classifiers
                .Where(x => x.Code.Split('.').Count() == classifierReportParentDigits)
                .ToList();

            var dataWithParents = data
                .Select(x => new
                {
                    ParentCode = parents.Where(y => x.Code.StartsWith($"{y.Code}.")).Select(y => y.Code).FirstOrDefault(),
                    ParentName = parents.Where(y => x.Code.StartsWith($"{y.Code}.")).Select(y => y.Name).FirstOrDefault(),
                    x.Code,
                    x.Name,
                    x.Count,
                    x.Total
                })
                .ToList();

            var grouped = dataWithParents
                .GroupBy(x => new { x.ParentCode, x.ParentName })
                .Select(x => new
                {
                    Code = x.Key.ParentCode,
                    Name = x.Key.ParentName,
                    Childs = x.OrderBy(y => y.Code).ToList(),
                    Total = x.Sum(y => y.Total),
                    Count = x.Sum(y => y.Count)
                })
                .OrderBy(x => x.Code)
                .ToList();

            var dt = new DataTable
            {
                TableName = "REPORTE CLASIFICADORES"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Monto total");

            //foreach (var item in data)
            //{
            //    dt.Rows.Add(
            //        item.Code,
            //        item.Name,
            //        item.Count,
            //        item.Total
            //        );
            //}

            foreach (var parent in grouped)
            {
                dt.Rows.Add(
                    parent.Code,
                    parent.Name,
                    "",
                    ""
                    );

                foreach (var child in parent.Childs)
                {
                    dt.Rows.Add(
                        child.Code,
                        child.Name,
                        child.Count,
                        child.Total
                        );
                }

                dt.Rows.Add(
                    "",
                    "",
                    "Total",
                    parent.Total
                    );
            }

            dt.Rows.Add("", "Total:", data.Sum(x => x.Count), data.Sum(x => x.Total));

            dt.AcceptChanges();

            var fileName = $"INGRESOS POR CLASIFICADOR.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                ws.Row(1).InsertRowsAbove(6);

                ws.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(2, 1).Style.Font.FontSize = 12;
                ws.Cell(2, 1).Style.Font.Bold = true;
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A2:D2").Merge();

                ws.Cell(3, 1).Value = "INGRESOS RESUMIDOS POR CLASIFICADOR";
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A3:D3").Merge();

                var dateText = $"{start.ToLocalDateFormat()} - {end.ToLocalDateFormat()}";
                ws.Cell(4, 1).Value = dateText;
                ws.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A4:D4").Merge();

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        private DataTpmReportConsolidatedViewModel GetHierarchical(List<REPOSITORY.Repositories.EconomicManagement.Templates.Classifier.ClassifierTemplate> classifiers, Guid classifierId)
        {
            var result = classifiers.Where(x => x.Id == classifierId)
                .Select(x => new DataTpmReportConsolidatedViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    TotalAmount = x.Total,
                    Classifiers = new List<DataTpmReportConsolidatedViewModel>()
                })
                .FirstOrDefault();

            var childrens = classifiers.Where(x => x.ParentId == result.Id).ToList();
            foreach (var item in childrens)
            {
                result.Classifiers.Add(GetHierarchical(classifiers, item.Id));
            }

            return result;
        }

        [HttpGet("reporte-excel-consolidado")]
        public async Task<IActionResult> GetExcelConsolidatedReport(string startDate, string endDate, string search, int type)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var data = await _classifierService.GetClassifiersReportData(search, start, end, type, true);

            data = data.OrderBy(x => x.Code).ToList();

            var fileName = $"CONSOLIDADO CLASIFICADORES.xlsx";

            var maxColumnsTitle = 10;



            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Consolidado");

                ws.Cell(2, 1).Value = CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(2, 1).Style.Font.FontSize = 12;
                ws.Cell(2, 1).Style.Font.Bold = true;
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range(2, 1, 2, maxColumnsTitle).Merge();

                ws.Cell(3, 1).Value = "Reporte Consolidado de Clasificadores";
                ws.Cell(3, 1).Style.Font.FontSize = 12;
                ws.Cell(3, 1).Style.Font.Bold = true;
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range(3, 1, 3, maxColumnsTitle).Merge();

                //Tabla

                ws.Cell(6, 1).Value = "Código";
                ws.Cell(6, 1).Style.Font.Bold = true;
                ws.Cell(6, 1).Style.Font.FontSize = 11;
                ws.Cell(6, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 2).Value = "Nombre";
                ws.Cell(6, 2).Style.Font.Bold = true;
                ws.Cell(6, 2).Style.Font.FontSize = 11;
                ws.Cell(6, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 3).Value = "Monto";
                ws.Cell(6, 3).Style.Font.Bold = true;
                ws.Cell(6, 3).Style.Font.FontSize = 11;
                ws.Cell(6, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                var index = 7;

                var dataWithoutParent = data.Where(x => !x.ParentId.HasValue).ToList();

                foreach (var item in dataWithoutParent)
                {
                    var result = GetHierarchical(data, item.Id);

                    var columnItems = 1;

                    ws.Cell(index, columnItems).Value = $"'{item.Code}";
                    ws.Cell(index, columnItems).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(index, columnItems).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell(index, columnItems).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Cell(index, columnItems).Style.Border.OutsideBorderColor = XLColor.Black;

                    var child = result.Classifiers;

                    while (child.Any())
                    {
                        columnItems++;
                        index++;

                        ws.Cell(index, columnItems).Value = $"'{item.Code}";
                        ws.Cell(index, columnItems).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Cell(index, columnItems).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        ws.Cell(index, columnItems).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, columnItems).Style.Border.OutsideBorderColor = XLColor.Black;

                    }

                    //ws.Cell(index, 2).Value = item.Name;
                    //ws.Cell(index, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    //ws.Cell(index, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    //ws.Cell(index, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    //ws.Cell(index, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                    //ws.Cell(index, 3).Value = $"{item.Total:F}";
                    //ws.Cell(index, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    //ws.Cell(index, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    //ws.Cell(index, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    //ws.Cell(index, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                    index++;
                }

                ws.Columns().AdjustToContents();
                ws.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }
    }
}
