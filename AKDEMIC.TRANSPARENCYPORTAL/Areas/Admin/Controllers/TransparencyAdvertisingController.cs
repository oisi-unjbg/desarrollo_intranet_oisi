using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TemplateViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/plantillas/publicidad")]
    public class TransparencyAdvertisingController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public readonly ITransparencyAdvertisingService _transparencyAdvertisingService;
       
        public TransparencyAdvertisingController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyAdvertisingService transparencyAdvertisingService
        ) : base()
        {
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
            _transparencyAdvertisingService = transparencyAdvertisingService;
        }
        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyAdvertisingService.GetConciliationActsDataTable(sentParameters);
            return Ok(result);
        }
   
        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyAdvertising>();

            if (viewModel.TemplateFile == null)
                return BadRequest("Debe ingresar un archivo Excel");

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(viewModel.TemplateFile.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    var test = workbookPart.Workbook;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(8))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.ElementAt(1).CellValue == null ||
                                cells.ElementAt(2).CellValue == null ||
                                cells.ElementAt(3).CellValue == null ||
                                cells.ElementAt(4).CellValue == null ||
                                cells.ElementAt(8).CellValue == null ||
                                cells.ElementAt(10).CellValue == null ||
                                cells.ElementAt(11).CellValue == null ||
                                cells.ElementAt(12).CellValue == null ||
                                cells.ElementAt(13).CellValue == null)
                                continue;

                            //Constantes
                            string financialSource = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string expenseType = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));

                            string yearString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            string monthString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            string amountString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                            string supplierRucString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));
                            string contractAmountString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                            string penaltyAmountString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));
                            string finalAmountString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13));

                            const string RUCUNJBG = "20147796634";

                            if (!ConstantHelpers.TEMPLATES.FINANCIALSOURCE.VALUES.ContainsKey(financialSource)) return BadRequest("La fuente de financiamiento no se encuentra registrada");
                            if (!ConstantHelpers.TEMPLATES.EXPENSETYPE.VALUES.ContainsKey(expenseType)) return BadRequest("El tipo de gasto no se encuentra registrado");

                            if (yearString.Length != 4) return BadRequest("Formato de año invalido");
                            if (monthString.Length != 2) return BadRequest("Formato de mes invalido");
                            if (supplierRucString.Length != 11) return BadRequest("El ruc debe tener un tamaño de 11");

                            var transparencyAdvertising = new TransparencyAdvertising
                            {
                                ChargeDate = DateTime.UtcNow,
                                Ruc = RUCUNJBG,
                                FinancialSource = financialSource,
                                Year = int.Parse(yearString),
                                Month = monthString,
                                ExpenseType = expenseType,
                                ProcessType = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                                ContractNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                Reason = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)),
                                Amount = decimal.Parse(amountString),
                                Supplier = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)),
                                SupplierRuc = supplierRucString,
                                ContractAmount = decimal.Parse(contractAmountString),
                                PenaltyAmount = decimal.Parse(penaltyAmountString),
                                FinalAmount = decimal.Parse(finalAmountString),
                                Observation = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14)),

                            };

                            list.Add(transparencyAdvertising);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido. Por favor valide el formato.");
            }


            while (list.Count > 0)
            {
                var part = list.Count > 1000 ? list.Take(1000).ToList() : list;

                await _transparencyAdvertisingService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-publicidad.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Publicidad.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}