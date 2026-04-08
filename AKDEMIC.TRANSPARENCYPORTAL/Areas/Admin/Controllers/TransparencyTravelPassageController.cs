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
    [Route("administrador/plantillas/viaticos-y-pasajes")]
    public class TransparencyTravelPassageController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencyTravelPassageService _transparencyTravelPassageService;

        public TransparencyTravelPassageController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyTravelPassageService transparencyTravelPassageService
        ) 
        {
            _hostingEnvironment = environment;
            _transparencyTravelPassageService = transparencyTravelPassageService;
            _dataTablesService = dataTablesService;
        }
        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyTravelPassageService.GetTransparencyTravelPassageDataTable(sentParameters);
            return Ok(result);
        }


        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyTravelPassage>();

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
                                cells.ElementAt(2).CellValue == null ||
                                cells.ElementAt(3).CellValue == null ||
                                cells.ElementAt(4).CellValue == null ||
                                cells.ElementAt(5).CellValue == null ||
                                cells.ElementAt(8).CellValue == null ||
                                cells.ElementAt(9).CellValue == null)
                                continue;

                            string financialSource = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                            int travelTypeParsed = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)));
                            int travelModalityParsed = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)));
                            string yearString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            string monthString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            var departDateParsed = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)));
                            var returnDateParsed = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)));
                            var departDateTime = DateTime.FromOADate(departDateParsed);
                            var returnDateTime = DateTime.FromOADate(returnDateParsed);

                            const string RUCUNJBG = "20147796634";

                            if (!ConstantHelpers.TEMPLATES.FINANCIALSOURCE.VALUES.ContainsKey(financialSource))
                            {
                                return BadRequest("La fuente de financiamiento no se encuentra registrada");
                            }

                            if (!ConstantHelpers.TEMPLATES.TRAVELTYPE.VALUES.ContainsKey(travelTypeParsed))
                            {
                                return BadRequest("El tipo de viatico no se encuentra registrado");
                            }
                            if (!ConstantHelpers.TEMPLATES.TRAVELMODALITY.VALUES.ContainsKey(travelModalityParsed))
                            {
                                return BadRequest("El Medio de Transporte no se encuentra registrado");
                            }

                            if (yearString.Length != 4)
                            {
                                return BadRequest("Formato de año invalido");
                            }
                            if (monthString.Length != 2)
                            {
                                return BadRequest("Formato de mes invalido");
                            }

                            var transparencyTravelPassage = new TransparencyTravelPassage
                            {
                                ChargeDate = DateTime.UtcNow,
                                FinancialSource = financialSource,
                                Ruc = RUCUNJBG,
                                TravelType = travelTypeParsed,
                                TravelModality = travelModalityParsed,
                                Year = int.Parse(yearString),
                                Month = monthString,
                                Area = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                UserFullName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)),
                                DepartDate = departDateTime,
                                ReturnDate = returnDateTime,
                                Route = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10)),
                                AreaAuthorization = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11)),
                                CostPassageAmount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12))),
                                CostTravelAmount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13))),
                                TotalCost = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14))),
                                ResolutionAuthorization = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15))
                            };
                            list.Add(transparencyTravelPassage);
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
                await _transparencyTravelPassageService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-viaticos-y-pasajes.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Viaticos y Pasajes.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}