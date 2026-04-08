using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reportes/distribucion-concepto")]
    public class ConceptDistributionController : BaseController
    {
        private readonly IConceptDistributionService _conceptDistributionService;

        public ConceptDistributionController(
            IDataTablesService dataTablesService,
            IConceptDistributionService conceptDistributionService
        ) : base(dataTablesService)
        {
            _conceptDistributionService = conceptDistributionService;
        }
        /// <summary>
        /// Reporte de ingresos obtenidos por distribución de ingresos
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de distribuciones de centros de costo con los ingresos obtenidos
        /// </summary>
        /// <returns>Objeto con lista de distribuciones</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetReport()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptDistributionService.GetConceptDistributionReportDatatable(sentParameters);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte en formato Excel de ingresos de la distribución de ingresos específica mostrando el monto obtenido por cada centro de costo relacionado
        /// </summary>
        /// <param name="id">Id de la distribución de ingresos</param>
        /// <returns></returns>
        [HttpGet("{id}/reporte-excel")]
        public async Task<IActionResult> Excel(Guid id)
        {
            //Reporte de Excel, segun distribucionId => "id"
            var dataReport = await _conceptDistributionService.GetConceptDistributionExcel(id);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Concepto");
            if (dataReport.Count == 0 || dataReport == null)
            {
                dt.Rows.Add("No se encontro resultados");
            }
            else
            {
                var headerCount = dataReport[0].ConceptDistributions.Count;
                for (var i = 0; i < headerCount; i++)
                {
                    dt.Columns.Add($"{dataReport[0].ConceptDistributions[i].Dependency} ({dataReport[0].ConceptDistributions[i].Weight} %)");
                }

                dt.Columns.Add("Total por Concepto");

                var total = 0.00M;

                for (var i = 0; i < dataReport.Count; i++)
                {
                    var dataRow = dt.NewRow();
                    dataRow[0] = dataReport[i].Concept;
                    for (var j = 0; j < dataReport[i].ConceptDistributions.Count; j++)
                    {
                        dataRow[j + 1] = dataReport[i].ConceptDistributions[j].Amount;
                    }

                    dataRow[headerCount + 1] = dataReport[i].Total;

                    total = total + dataReport[i].Total;

                    dt.Rows.Add(dataRow);
                }

                var dataTotalRow = dt.NewRow();
                dataTotalRow[0] = "Total por Centro";

                for (var i = 0; i < headerCount; i++)
                {
                    var subtotal = 0.0M;

                    foreach (var item in dataReport)
                        subtotal = subtotal + item.ConceptDistributions[i].Amount;

                    dataTotalRow[i + 1] = subtotal;
                }

                dataTotalRow[headerCount + 1] = total;
                dt.Rows.Add(dataTotalRow);
            }

            dt.AcceptChanges();
            var fileName = "ReporteDistribucionDeIngresos.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                var ws = wb.Worksheets.FirstOrDefault(x => x.Name == dt.TableName);

                var totalRow = dt.Rows.Count + 1;
                ws.Row(totalRow).Style.Font.Bold = true;

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
