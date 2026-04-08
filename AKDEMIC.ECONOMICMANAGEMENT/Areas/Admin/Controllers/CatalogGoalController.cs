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
    [Route("catalogo-metas")]
    public class CatalogGoalController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICatalogGoalService _catalogGoalService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IUserRoleService _userRoleService;
        public CatalogGoalController(IOptions<CloudStorageCredentials> storageCredentials,
            ICatalogGoalService catalogGoalService, UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            IUserRoleService userRoleService) : base(userManager, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _catalogGoalService = catalogGoalService;
            _userRoleService = userRoleService;
            _hostingEnvironment = environment;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var rol = await _userRoleService.GetByUserIdAndRoleName(userId, CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER);
            ViewBag.rol = rol;
            var fecha = DateTime.MinValue;
            if (await _catalogGoalService.Count() > 0)
                fecha = await _catalogGoalService.GetLastDate();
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
        public async Task<IActionResult> GetCatalogGoal(string search = null)
        {
            var userId = _userManager.GetUserId(User);

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _catalogGoalService.GetCatalogGoalDatatable(sentParamters, search);

            return Ok(result);
        }

        [HttpPost("subir-goals")]
        public async Task<IActionResult> UploadGoal(IFormFile format)
        {
            var list = new List<CatalogGoal>();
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
                            var goal = new CatalogGoal();

                            goal.SecFunc = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            goal.Program = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            goal.ProdPry = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            goal.ActWork = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            goal.Function = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            goal.DivisionFunc = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            goal.Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                            goal.Year = DateTime.UtcNow.Year.ToString();
                            list.Add(goal);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            await _catalogGoalService.InsertRange(list);
            return Ok();
        }

        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato_meta.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Meta.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}