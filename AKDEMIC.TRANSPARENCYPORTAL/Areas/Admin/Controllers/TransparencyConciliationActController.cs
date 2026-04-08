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
    [Route("administrador/plantillas/acta-de-conciliacion")]
    public class TransparencyConciliationActController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencyConciliationActService _transparencyConciliationActService;

        public TransparencyConciliationActController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyConciliationActService transparencyConciliationActService
        ) :base()
        {
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
            _transparencyConciliationActService = transparencyConciliationActService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

           var result = await _transparencyConciliationActService.GetConciliationActsDataTable(sentParameters);

            return Ok(result);
        }
     
        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyConciliationAct>();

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
                            if (cells.ElementAt(7).CellValue == null || cells.ElementAt(8).CellValue == null)
                                continue;
                            var transparencyConciliationAct = new TransparencyConciliationAct
                            {
                                ChargeDate = DateTime.UtcNow,
                                CorrelativeNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)),
                                Record = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)),
                                Petitioner = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)),
                                Guest = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)),
                                ConciliationCenter = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)),
                                Contract = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                                Topic = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                ContractAmount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7))),
                                RequestedAmount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8))),
                                State = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)),
                                Number = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10)),
                            };

                            list.Add(transparencyConciliationAct);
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

                await _transparencyConciliationActService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-actas-de-conciliacion.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Actas de Conciliacion.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}