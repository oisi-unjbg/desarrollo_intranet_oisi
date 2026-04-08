using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.AccountingPlanViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Cashier")]
    [Route("plan-contable")]
    public class AccountingPlanController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAccountingPlanService _accountingPlanService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public AccountingPlanController(
            IWebHostEnvironment hostingEnvironment,
            IDataTablesService dataTablesService,
            IAccountingPlanService accountingPlanService)
        {
            _dataTablesService = dataTablesService;
            _accountingPlanService = accountingPlanService;
            _hostingEnvironment = hostingEnvironment;
        }
        /// <summary>
        /// Vista principal de la gestión de planes contables
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de planes contables registrados en el sistema
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de planes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var paramters = _dataTablesService.GetSentParameters();
            var result = await _accountingPlanService.GetAccountingPlansDatatable(paramters, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para insertar un nuevo plan contable
        /// </summary>
        /// <param name="model">Modelo con datos del nuevo plan</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(AccountingPlanViewModel model)
        {
            //if (await _accountingPlanService.AnyByName(model.Name))
            //    return BadRequest($"Ya existe un plan contable con el nombre {model.Name}");

            if (await _accountingPlanService.AnyByCode(model.Code))
                return BadRequest($"Ya existe un plan contable con el código {model.Code}");

            var entity = new AccountingPlan
            {
                Code = model.Code,
                Name = model.Name
            };

            await _accountingPlanService.Insert(entity);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un plan contable
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados del plan</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(AccountingPlanViewModel model)
        {
            var entity = await _accountingPlanService.Get(model.Id.Value);
            if (entity is null)
                return BadRequest("No se encontró el plan contable seleccionado.");

            //if (await _accountingPlanService.AnyByName(model.Name, model.Id))
            //    return BadRequest($"Ya existe un plan contable con el nombre {model.Name}");

            if (await _accountingPlanService.AnyByCode(model.Code, model.Id))
                return BadRequest($"Ya existe un plan contable con el código {model.Code}");

            entity.Name = model.Name;
            entity.Code = model.Code;
            await _accountingPlanService.Update(entity);
            return Ok();
        }
        /// <summary>
        /// Retorna la información del plan contable para su edición
        /// </summary>
        /// <param name="id">Id del plan contable</param>
        /// <returns>Objeto con datos del plan contable</returns>
        [HttpGet("editar")]
        public async Task<IActionResult> Get(Guid id)
        {
            var entity = await _accountingPlanService.Get(id);
            if (entity is null)
                return BadRequest("No se encontró el plan contable seleccionado.");
            return Ok(entity);
        }
        /// <summary>
        /// Método para eliminar un plan contable
        /// </summary>
        /// <param name="id">Id del plan contable</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var entity = await _accountingPlanService.Get(id);
                await _accountingPlanService.Delete(entity);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("El plan contable seleccionado tiene data asociada.");
            }
        }
        /// <summary>
        /// Método para cargar un documento Excel e insertar planes contables de manera masiva
        /// </summary>
        /// <param name="file">Documento Excel</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("subir-excel")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                var excelExtensions = new string[] { ".xls", ".xlsx" };
                var excelFile = file.FileName;
                var extension = Path.GetExtension(excelFile);

                var currentAccountingPlans = await _accountingPlanService.GetAll();

                if (!excelExtensions.Any(x => x == extension))
                    return BadRequest("Solo se admiten archivos con extension '.xls', '.xlsx'.");

                var accountingPlans = new List<AccountingPlan>();
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            var code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            var codeExist = currentAccountingPlans.Any(x => x.Code == code);
                            //var nameExist = currentAccountingPlans.Any(x => x.Name == name);

                            if (name == "Venta De Servicios")
                            {
                                var entro = true;
                            }

                            if (!codeExist/* && !nameExist*/)
                            {
                                accountingPlans.Add(new AccountingPlan
                                {
                                    Code = code,
                                    Name = name
                                });
                            }
                        }
                    }
                }

                await _accountingPlanService.InsertRange(accountingPlans);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("No se reconoce la versión del excel adjuntado.");
            }
        }
        /// <summary>
        /// Método para descargar el formato de carga de planes contables
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("descargar/formato")]
        public async Task DownloadFormat()
        {
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, @"files/formato_cta_contable.xlsx");
            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"Formato Clasificador.xlsx\"";

            using (var mem = new MemoryStream())
            {
                if (System.IO.File.Exists(filePath))
                {
                    using (var file = new FileStream(filePath, FileMode.Open))
                    {
                        await file.CopyToAsync(mem);
                    }
                }

                var fileName = Path.GetFileName(filePath);
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
