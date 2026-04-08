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
    [Route("administrador/plantillas/registro-de-visitas")]
    public class TransparencyVisitsRecordController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ITransparencyVisitRecordService _transparencyVisitRecordService;

        public TransparencyVisitsRecordController(
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            ITransparencyVisitRecordService transparencyVisitRecordService
        ) : base()
        {
            _hostingEnvironment = environment;
            _dataTablesService = dataTablesService;
            _transparencyVisitRecordService = transparencyVisitRecordService;
        }
        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyVisitRecordService.GetConciliationActsDataTable(sentParameters);

            return Ok(result);
        }

        [HttpPost("subirdata")]
        public async Task<IActionResult> ConvertFileToData(GeneralTemplateViewModel viewModel)
        {
            var list = new List<TransparencyVisitsRecord>();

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
                                cells.ElementAt(11).CellValue == null ||
                                cells.ElementAt(12).CellValue == null)
                                continue;

                            var date = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)));
                            var dateTime = DateTime.FromOADate(date);

                            var enterTime = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11)));
                            var enterTimeSpan = TimeSpan.FromDays(enterTime);

                            var leaveTime = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12)));
                            var leaveTimeSpan = TimeSpan.FromDays(leaveTime);

                            var transparencyVisitsRecord = new TransparencyVisitsRecord
                            {
                                ChargeDate = DateTime.UtcNow,
                                Number = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))),
                                Date = dateTime,
                                Visitor = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)),
                                DocumentType = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)),
                                DocumentNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)),
                                Entity  = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)),
                                Reason = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)),
                                Sede = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)),
                                PublicEmployee = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)),
                                Office = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)),
                                MeetingPlace = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10)),
                                EnterTime = enterTimeSpan,
                                LeaveTime = leaveTimeSpan,
                            };

                            list.Add(transparencyVisitsRecord);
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

                await _transparencyVisitRecordService.InsertRange(part);
                list.RemoveRange(0, part.Count());
            }
            return Ok();
        }

        [HttpGet("descargar/plantilla")]
        public IActionResult DownloadTemplate()
        {
            var theme = GeneralHelpers.GetTheme();
            string path = $"files/{theme}/plantilla-registro-visitas.xlsx";
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Plantilla de Registro de Visitas.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}