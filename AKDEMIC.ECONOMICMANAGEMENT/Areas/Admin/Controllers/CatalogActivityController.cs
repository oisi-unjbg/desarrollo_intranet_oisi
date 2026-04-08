using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{

    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE + "," +
    CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER + "," +
    ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," +
    ConstantHelpers.ROLES.PROGRAMMING_UNIT + "," +
    ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT + "," +
    ConstantHelpers.ROLES.LOGISTIC + "," +
    ConstantHelpers.ROLES.QUOTATIONS + "," +
    ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES + "," +
    ConstantHelpers.ROLES.PURCHASE_ORDERS_A + "," +
    ConstantHelpers.ROLES.PURCHASE_ORDERS_B + "," +
    ConstantHelpers.ROLES.PURCHASE_ORDERS_C + "," +
    ConstantHelpers.ROLES.PURCHASE_ORDERS_D + "," +
    ConstantHelpers.ROLES.PREVIOUS_CONTROL + "," +
    ConstantHelpers.ROLES.REQUIREMENT_RECORD + "," +
    ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A + "," +
    ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B + "," +
    ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C + "," +
    ConstantHelpers.ROLES.STORE + "," +
    CORE.Helpers.ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D)]
    [Area("Admin")]
    [Route("catalogo-actividades")]
    public class CatalogActivityController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICatalogActivityService _catalogActivityService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IUserRoleService _userRoleService;
        public CatalogActivityController(IOptions<CloudStorageCredentials> storageCredentials,
            ICatalogActivityService catalogActivityService, UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            IUserRoleService userRoleService) : base(userManager, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _catalogActivityService = catalogActivityService;
            _userRoleService = userRoleService;
            _hostingEnvironment = environment;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var rol = await _userRoleService.GetByUserIdAndRoleName(userId, CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER);
            ViewBag.rol = rol;
            var fecha = DateTime.MinValue;
            if (await _catalogActivityService.Count() > 0)
                fecha = await _catalogActivityService.GetLastDate();
            ViewBag.Fecha = fecha.ToLocalTime();


            var IsProgramUnit = false;

            if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                IsProgramUnit = true;
            }

            ViewBag.IsProgramUnit = IsProgramUnit;
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetCatalogActivity(string search = null)
        {
            var userId = _userManager.GetUserId(User);

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _catalogActivityService.GetCatalogActivityDatatable(sentParamters, search);

            return Ok(result);
        }

        [HttpPost("subir-activitys")]
        public async Task<IActionResult> UploadActivity(IFormFile format)
        {
            var list = new List<CatalogActivity>();
            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    var test = workbookPart.Workbook;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;
                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();
                            var activity = new CatalogActivity();

                            activity.Year = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) : 0;
                            activity.SectionEjec = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1))) : 0;
                            activity.Type = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2))) : 0;
                            activity.General = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3))) : 0;
                            activity.Name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            activity.Group = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            activity.Status = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? char.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6))) : (char)0;                            activity.NameGroup = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));
                            activity.Level = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? char.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8))) : (char)0;
                            activity.TypePpto = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9))) : 0;
                            activity.TypeUse = !string.IsNullOrEmpty(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0))) ? char.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10))) : (char)0;
                            activity.IdActPoi = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                            list.Add(activity);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            await _catalogActivityService.InsertRange(list);
            return Ok();
        }

        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato_actividades.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Actividades.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}