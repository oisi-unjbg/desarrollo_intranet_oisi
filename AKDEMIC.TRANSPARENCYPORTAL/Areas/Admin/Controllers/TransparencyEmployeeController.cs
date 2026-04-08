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
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/plantillas/personal")]
    public class TransparencyEmployeeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencyEmployeeService _transparencyEmployeeService;

        public TransparencyEmployeeController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyEmployeeService transparencyEmployeeService
        ) : base()
        {
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
            _transparencyEmployeeService = transparencyEmployeeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _transparencyEmployeeService.GetConciliationActsDataTable(sentParameters);

            return Ok(result);
        }

        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyEmployee>();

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
                                cells.ElementAt(3).CellValue == null ||
                                cells.ElementAt(10).CellValue == null ||
                                cells.ElementAt(11).CellValue == null ||
                                cells.ElementAt(12).CellValue == null ||
                                cells.ElementAt(13).CellValue == null ||
                                cells.ElementAt(14).CellValue == null ||
                                cells.ElementAt(15).CellValue == null)
                                continue;
                            string rucString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            string yearString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string monthString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            string dniString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));

                            if (rucString.Length != 11) return BadRequest("Formato de Ruc Invalido");
                            if (yearString.Length != 4) return BadRequest("Formato de año invalido");
                            if (monthString.Length != 2) return BadRequest("Formato de mes invalido");
                            if (dniString.Length != 8) return BadRequest("Formato de mes invalido");

                            var transparencyEmployee = new TransparencyEmployee
                            {
                                ChargeDate = DateTime.UtcNow,
                                Ruc = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)),
                                Year = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1))),
                                Month = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)),
                                Dni = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)),
                                Regime = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)),
                                PaternalSurname = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                                MaternalSurname = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                Name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)),
                                Charge = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)),
                                Dependency = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)),
                                Remuneration = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10))),
                                Honorary = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11))),
                                Incentive = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12))),
                                Gratification = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13))),
                                Benefit = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14))),
                                Total = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15))),
                                Observations = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(16)),
                            };

                            list.Add(transparencyEmployee);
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

                await _transparencyEmployeeService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-personal.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Personal.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}