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
    [Route("administrador/plantillas/comite-de-seleccion")]
    public class TransparencySelectionCommitteeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencySelectionCommitteeService _transparencySelectionCommitteeService;

        public TransparencySelectionCommitteeController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencySelectionCommitteeService transparencySelectionCommitteeService
        ) : base()
        {
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
            _transparencySelectionCommitteeService = transparencySelectionCommitteeService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

           var result = await _transparencySelectionCommitteeService.GetConciliationActsDataTable(sentParameters);

            return Ok(result);
        }

        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencySelectionCommittee>();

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

                            if (cells.ElementAt(1).CellValue == null || cells.ElementAt(2).CellValue == null)
                                continue;
                            string yearString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string monthString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            if (yearString.Length != 4)
                            {
                                return BadRequest("Formato de año invalido");
                            }
                            if (monthString.Length != 2)
                            {
                                return BadRequest("Formato de mes invalido");
                            }

                            var transparencySelectionCommittee = new TransparencySelectionCommittee
                            {
                                ChargeDate = DateTime.UtcNow,
                                CorrelativeNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)),
                                Year = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1))),
                                Month = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)),
                                Area = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)),
                                CommitteMembers = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)),
                                Number = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                            };

                            list.Add(transparencySelectionCommittee);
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

                await _transparencySelectionCommitteeService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-comite-seleccion.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Comite de Seleccion.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}