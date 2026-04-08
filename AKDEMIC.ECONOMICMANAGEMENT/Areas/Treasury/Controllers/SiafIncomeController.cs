using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE + "," + CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER)]
    [Area("Treasury")]
    [Route("tesoreria/ingreso-siaf")]
    public class SiafIncomeController : BaseController
    {
        private readonly IUserRoleService _userRoleService;
        private readonly IStructureForIncomeService _structureForIncomeService;
        private readonly IDependencyService _dependencyService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public SiafIncomeController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            IUserRoleService userRoleService,
            IStructureForIncomeService structureForIncomeService,
            IDependencyService dependencyService) : base(userManager, dataTablesService)
        {
            _hostingEnvironment = environment;
            _userRoleService = userRoleService;
            _structureForIncomeService = structureForIncomeService;
            _dependencyService = dependencyService;
        }
        /// <summary>
        /// Vista inicial de la gestión de ingresos Siaf del tesorero
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var rol = await _userRoleService.GetByUserIdAndRoleName(userId, CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER);
            ViewBag.rol = rol;
            var fecha = DateTime.MinValue;
            if (await _structureForIncomeService.Count() > 0)
                fecha = await _structureForIncomeService.GetLastDate();
            ViewBag.Fecha = fecha.ToLocalTime();
            return View();
        }
        /// <summary>
        /// Retorna la lista de estructuras de ingresos del sistema
        /// </summary>
        /// <param name="dependecyId">Id de la dependencia</param>
        /// <param name="caseFile">Archivo del caso</param>
        /// <param name="year">Año</param>
        /// <returns>Objeto con la lista de estructuras</returns>
        [HttpGet("get/structure-income")]
        public async Task<IActionResult> GetStructureForIncomeExcelImport(Guid dependecyId, string caseFile, string year)
        {
            var userId = _userManager.GetUserId(User);

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _structureForIncomeService.GetStructureForIncomesExcelImportDatatable(sentParamters, dependecyId, caseFile, year, userId);

            return Ok(result);
        }
        /// <summary>
        /// Método para la carga de ingresos Siaf a través de un documento Excel
        /// </summary>
        /// <param name="format">Documento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("subir-ingresos")]
        public async Task<IActionResult> UploadIncome(IFormFile format)
        {
            var list = new List<StructureForIncome>();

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
                            var expense = new StructureForIncome();

                            expense.ExecutionYear = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)));
                            expense.ExecutionMonth = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            expense.CaseFile = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)));
                            expense.FinancingSource = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            expense.DocumentCod = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)));
                            expense.DocumentName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            expense.DocumentNum = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                            double d = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)));
                            expense.DocumentDate = DateTime.FromOADate(d);
                            expense.Amount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)));
                            expense.IncomeClassifier = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)));
                            expense.IncomeClassifierName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));

                            var dependency = await _dependencyService.GetDependencyByAcronym(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11)));
                            expense.DependencyId = dependency.Id;

                            list.Add(expense);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            await _structureForIncomeService.InsertRange(list);
            return Ok();
        }
        /// <summary>
        /// Método para descargar el formato de carga de ingresos Siaf
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato-ingresos.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Comprobante Formato.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}
