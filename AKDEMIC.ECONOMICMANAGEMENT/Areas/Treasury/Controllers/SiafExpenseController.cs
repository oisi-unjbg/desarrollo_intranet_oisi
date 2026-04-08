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
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE + "," + CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER + "," + ConstantHelpers.ROLES.GENERAL_COUNTER)]
    [Area("Treasury")]
    [Route("tesoreria/egresos-siaf")]
    public class SiafExpenseController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IUserRoleService _userRoleService;
        private readonly IStructureForExpenseService _structureForExpenseService;
        private readonly ISiafExpenseService _siafExpenseService;
        public SiafExpenseController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IWebHostEnvironment environment,
            IDependencyService dependencyService,
            IUserRoleService userRoleService,
            IStructureForExpenseService structureForExpenseService,
            ISiafExpenseService siafExpenseService) : base(userManager, dataTablesService)
        {
            _hostingEnvironment = environment;
            _dependencyService = dependencyService;
            _userRoleService = userRoleService;
            _structureForExpenseService = structureForExpenseService;
            _siafExpenseService = siafExpenseService;
        }
        /// <summary>
        /// Vista inicial del reporte de egresos del Siaf para tesorero
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var rol = await _userRoleService.GetByUserIdAndRoleName(userId, CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER);
            ViewBag.rol = rol;
            var fecha = DateTime.MinValue;
            if (await _structureForExpenseService.Count() > 0)
                fecha = await _structureForExpenseService.GetLastDate();
            ViewBag.Fecha = fecha.ToLocalTime();
            return View();
        }
        /// <summary>
        /// Retorna la lista de estructuras para gastos
        /// </summary>
        /// <param name="dependecyId">Id de la dependencia</param>
        /// <param name="caseFile">Archivo del caso</param>
        /// <param name="year">Año del caso</param>
        /// <returns>Objeto con lista de estructuras</returns>
        [HttpGet("get/structure-expenses")]
        public async Task<IActionResult> GetStructureForExpensesExcelImport(Guid dependecyId, string caseFile, string year)
        {

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _structureForExpenseService.GetStructureForExpensesExcelImportDatatable(sentParamters, dependecyId, caseFile, year);

            return Ok(result);
        }

        /// <summary>
        /// Retorna la vista de comprobantes del Siaf
        /// </summary>
        /// <returns>Vista de gastos</returns>
        [HttpGet("comprobantes")]
        public IActionResult SiafExpense() => View();
        /// <summary>
        /// Retorna la lista de gastos del Siaf
        /// </summary>
        /// <returns>Objeto con la lista de gastos</returns>
        [HttpGet("comprobantes/get")]
        public async Task<IActionResult> Get()
        {
            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _siafExpenseService.GetSiafExpenseDatatable(sentParamters);

            return Ok(result);
        }
        /// <summary>
        /// Método para la carga masiva de gastos del Siaf a través de un documento Excel
        /// </summary>
        /// <param name="format">Documento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("subir-comprobantes")]
        public async Task<IActionResult> UploadExpenses(IFormFile format)
        {
            var list = new List<SiafExpense>();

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
                            if (cells.Count() < 29)
                            {
                                continue;
                            }

                            var expense = new SiafExpense();

                            expense.Record = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            expense.Document = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));

                            var date = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11)));
                            //expense.Date = ConvertHelpers.DatepickerToUtcDateTime(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11)));
                            expense.Date = DateTime.FromOADate(date);
                            expense.Client = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));
                            expense.Amount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15)));
                            expense.AssociatedDocument = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(23));
                            expense.Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(29));

                            list.Add(expense);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            while (list.Count > 0)
            {
                var part = list.Count > 1000 ? list.Take(1000).ToList() : list;

                await _siafExpenseService.InsertRangeSiafExpense(part);

                list.RemoveRange(0, part.Count());
            }

            //await _siafExpenseService.InsertRangeSiafExpense(list);

            return Ok();
        }
        /// <summary>
        /// Método para la carga masiva de estructuras de gastos a través de un documento Excel
        /// </summary>
        /// <param name="format">Documento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("subir-gastos")]
        public async Task<IActionResult> UploadStructureExpenses(IFormFile format)
        {
            var list = new List<StructureForExpense>();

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
                            var expense = new StructureForExpense();

                            expense.ExecutionYear = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)));
                            expense.ExecutionMonth = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            expense.CaseFile = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)));
                            expense.FinancingSource = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            expense.DocumentCod = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)));
                            expense.DocumentName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            expense.DocumentNum = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)));
                            double d = double.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)));
                            expense.DocumentDate = DateTime.FromOADate(d);
                            expense.ExpenseClassifier = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)));
                            expense.ExpenseClassifierName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9));
                            expense.ProjectActivityCode = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10)));
                            expense.ProjectActivityName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                            expense.Goals = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));
                            expense.Amount = decimal.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13)));
                            expense.Provider = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14));

                            var dependency = await _dependencyService.GetDependencyByAcronym(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15)));
                            expense.DependencyId = dependency.Id;

                            expense.POAOperationalActivityCod = int.Parse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(17)));
                            expense.POAOperationalActivityName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(18));

                            list.Add(expense);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            await _structureForExpenseService.InsertRange(list);

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de centros de costo en formato para elmementos Select2
        /// </summary>
        /// <returns>Objeto con lista de centros de costo</returns>
        [HttpGet("getCostCenter")]
        public async Task<IActionResult> GetCostCenterSelect2()
        {
            var data = await _dependencyService.GetCostCenterSelect();

            return Ok(data);
        }
        /// <summary>
        /// Retorna la vista de gastos derivados
        /// </summary>
        /// <returns>Vista de gastos derivados</returns>
        [HttpGet("derivados")]
        public IActionResult Derived() => View();
        /// <summary>
        /// Retorna la lista de gastos derivados relacionados al rol del usuario
        /// </summary>
        /// <returns>Objeto con la lista de gastos derivados</returns>
        [HttpGet("derivados/get")]
        public async Task<IActionResult> GetDerivedExpenses()
        {
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _siafExpenseService.GetDerivedExpensesDatatable(sentParameters, user.Id);

            return Ok(result);
        }
        /// <summary>
        /// ´Método para indicar la recepción de la derivación
        /// </summary>
        /// <param name="id">Id del gasto Siaf derivado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("derivados/recibido")]
        public async Task<IActionResult> Received(Guid id)
        {
            var expense = await _siafExpenseService.GetSiafExpenseById(id);

            expense.Received = true;

            await _siafExpenseService.UpdateSiafExpense(expense);

            return Ok();
        }
        /// <summary>
        ///´Método para descargar el formato de carga de egresos del sistema
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("descargar/formato")]
        public IActionResult DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato-egresos.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Estructura Gastos.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
        /// <summary>
        /// Método para descargar el formato de comprobantes
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("descargar/formato/comprobante")]
        public IActionResult DownloadExpenseFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/comprobante-formato.xlsx");

            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Comprobantes.xlsx\"";

            var req = new WebClient();

            var data = req.DownloadData(new Uri(filePath));

            return File(data, "application/octet-stream");
        }
    }
}
