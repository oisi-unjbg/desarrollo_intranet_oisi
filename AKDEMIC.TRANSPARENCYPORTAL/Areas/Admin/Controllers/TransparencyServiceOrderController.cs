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
    [Route("administrador/plantillas/ordenes-de-servicio")]
    public class TransparencyServiceOrderController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencyServiceOrderService _transparencyServiceOrderService;

        public TransparencyServiceOrderController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyServiceOrderService transparencyServiceOrderService
        ) : base()
        {
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
            _transparencyServiceOrderService = transparencyServiceOrderService;
        }
        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _transparencyServiceOrderService.GetConciliationActsDataTable(sentParameters);

            return Ok(result);
        }

        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyServiceOrder>();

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

                            if (cells.ElementAt(0).CellValue == null ||
                                cells.ElementAt(1).CellValue == null ||
                                cells.ElementAt(2).CellValue == null || 
                                cells.ElementAt(7).CellValue == null ||
                                cells.ElementAt(8).CellValue == null ) 
                                continue;

                            int typeParsed = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)));
                            string yearString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string monthString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            var date = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)));
                            var dateTime = DateTime.FromOADate(date);

                            const string RUCUNJBG = "20147796634";

                            if (!ConstantHelpers.TEMPLATES.ORDERTYPE.VALUES.ContainsKey(typeParsed))
                            {
                                return BadRequest("El tipo debe ser 1 para Compra o 2 para Servicio");
                            }

                            if (yearString.Length != 4)
                            {
                                return BadRequest("Formato de año invalido");
                            }
                            if (monthString.Length != 2)
                            {
                                return BadRequest("Formato de mes invalido");
                            }

                            var transparencyServiceOrder = new TransparencyServiceOrder
                            {
                                ChargeDate = DateTime.UtcNow,
                                Type = typeParsed,
                                Year = int.Parse(yearString),
                                Month = monthString,
                                Ruc = RUCUNJBG,
                                Term = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)),
                                OrderNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                                Siaf = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                OrderDate = dateTime,
                                OrderAmount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8))),
                                Supplier = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)),
                                Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10))
                            };

                            list.Add(transparencyServiceOrder);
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

                await _transparencyServiceOrderService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-ordenes-servicio.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Ordenes de Servicios.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}