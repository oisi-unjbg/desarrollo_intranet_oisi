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
    [Route("administrador/plantillas/telefonia")]
    public class TransparencyTelephoneController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencyTelephoneService _transparencyTelephoneService;

        public TransparencyTelephoneController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyTelephoneService transparencyTelephoneService
        ) 
        {
            _hostingEnvironment = environment;
            _transparencyTelephoneService = transparencyTelephoneService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyTelephoneService.GetTransparencyTelephoneDataTable(sentParameters);
            return Ok(result);
        }


        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyTelephone>();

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
                                cells.ElementAt(8).CellValue == null)
                                continue;


                            string yearString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            string monthString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            int typeParsed = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)));


                            const string RUCUNJBG = "20147796634";

                            if (!ConstantHelpers.TEMPLATES.TELEPHONETYPE.VALUES.ContainsKey(typeParsed))
                            {
                                return BadRequest("El tipo de telefonia no se encuentra registrado");
                            }

                            if (yearString.Length != 4)
                            {
                                return BadRequest("Formato de año invalido");
                            }
                            if (monthString.Length != 2)
                            {
                                return BadRequest("Formato de mes invalido");
                            }

                            var transparencyTelephone = new TransparencyTelephone
                            {
                                ChargeDate = DateTime.UtcNow,
                                Ruc = RUCUNJBG,
                                Year = int.Parse(yearString),
                                Month = monthString,
                                Type = typeParsed,
                                Area = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)),
                                UserAsigned = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                                Supplier = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                Charge = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)),
                                Amount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)))
                            };

                            list.Add(transparencyTelephone);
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

                await _transparencyTelephoneService.AddRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-telefonia.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Telefonia.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}