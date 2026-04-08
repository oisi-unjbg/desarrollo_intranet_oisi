using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.CatalogViewModels;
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
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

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
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D)]
    [Area("Admin")]
    [Route("catalogo-items")]
    public class CatalogItemController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICatalogItemService _catalogItemService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IUserRoleService _userRoleService;
        public CatalogItemController(IOptions<CloudStorageCredentials> storageCredentials,
            ICatalogItemService catalogItemService, UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            IUserRoleService userRoleService) : base(userManager, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _catalogItemService = catalogItemService;
            _userRoleService = userRoleService;
            _hostingEnvironment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var rol = await _userRoleService.GetByUserIdAndRoleName(userId, CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER);
            ViewBag.rol = rol;
            var fecha = DateTime.MinValue;
            if (await _catalogItemService.Count() > 0)
                fecha = await _catalogItemService.GetLastDate();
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
        public async Task<IActionResult> GetCatalogItem(byte? type = null, string searchCode = null, string searchName = null)
        {
            var userId = _userManager.GetUserId(User);

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _catalogItemService.GetCatalogItemDatatable(sentParamters, type, searchCode, searchName);

            return Ok(result);
        }

        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateItem([Bind(Prefix = "Add")]ItemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if(await _catalogItemService.AnyByCode(model.Code))
                return BadRequest($"Ya existe un item con ese código");

            var item = new CatalogItem
            {
                Code = model.Code,
                Description = model.Description,
                CodeUnitMeasurement = int.Parse(model.UnitMeasurement),
                UnitMeasurement = ConstantHelpers.ECONOMICMANAGEMENT.UNITMEASUREMENT.VALUES[int.Parse(model.UnitMeasurement)],
                Type = model.Type
            };

            await _catalogItemService.InsertCatalogItem(item);
            return Ok();
        }
        [HttpGet("{id}/get")]
        public async Task<IActionResult> EditItem(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id {id} inválido.");
            var item = await _catalogItemService.GetCatalogItemById(id);
            return Ok(item);
        }
        [HttpPost("edit/post")]
        public async Task<IActionResult> EditItem([Bind(Prefix = "Edit")]ItemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var item = await _catalogItemService.GetCatalogItemById(model.Id.Value);

            item.Code = model.Code;
            item.Description = model.Description;
            item.CodeUnitMeasurement = int.Parse(model.UnitMeasurement);
            item.UnitMeasurement = ConstantHelpers.ECONOMICMANAGEMENT.UNITMEASUREMENT.VALUES[int.Parse(model.UnitMeasurement)];

            await _catalogItemService.UpdateCatalogItem(item);

            return Ok();
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id {id} inválido.");
            var item = await _catalogItemService.GetCatalogItemById(id);
            await _catalogItemService.DeleteCatalogItem(item);
            return Ok();
        }

        [HttpPost("subir-items")]
        public async Task<IActionResult> UploadItem(IFormFile format)
        {
            var list = new List<CatalogItem>();
            int loop = 0;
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
                        loop++;
                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();
                            var item = new CatalogItem();

                            item.Code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            item.Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                            item.CodeUnitMeasurement = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)));
                            item.UnitMeasurement = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                            if (loop == 1)
                                item.Type = 1;
                            else
                                item.Type = 2;
                            list.Add(item);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            await _catalogItemService.InsertRange(list);
            return Ok();
        }

        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato_catalogo.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Catalogo.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }

        [HttpGet("tipo/get")]
        public async Task<IActionResult> GetType()
        {
            var data =  _catalogItemService.GetTypeCatalog();
            var result = data.Select(x => new
            {
                id = x.Value,
                text = x.Text
            }).ToList();
            return Ok(new { items = result });
        }


    }
}