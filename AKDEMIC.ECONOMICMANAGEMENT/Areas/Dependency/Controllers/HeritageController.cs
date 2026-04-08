using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.ViewModels.HeritageViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.Controllers
{
    [Authorize (Roles = ConstantHelpers.ROLES.COST_CENTER)]
    [Area("Dependency")]
    [Route("dependencia/patrimonio")]
    public class HeritageController : BaseController
    {
        private readonly IHeritageService _heritageService;
        private readonly IDependencyService _dependencyService;
        private readonly ICatalogItemService _catalogItemService;
        private readonly IDataTablesService _dataTablesService;

        public HeritageController(
            IHeritageService heritageService,
            IDependencyService dependencyService,
            ICatalogItemService catalogItemService,
            IDataTablesService dataTablesService
            )
        {
            _heritageService = heritageService;
            _dependencyService = dependencyService;
            _catalogItemService = catalogItemService;
            _dataTablesService = dataTablesService;
        }
        /// <summary>
        /// Vista principal de la gestión de patrimonio de la dependencia
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
            => View();
        /// <summary>
        /// Retorna la lista de patrimonio de la dependencia
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de patrimonios</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _heritageService.GetHeritageDatatable(parameters, User, search);
            return Ok(result);
        }

        /// <summary>
        /// Retorna los detalles del patrimonio 
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="catalogItemId">Id del catálogo</param>
        /// <returns>Objeto con la información del patrimonio</returns>
        [HttpGet("get-detalle")]
        public async Task<IActionResult> GetDetails(Guid dependencyId, Guid catalogItemId)
        {
            var heritage = await _heritageService.Get(catalogItemId, dependencyId);
            var dependency = await _dependencyService.Get(heritage.DependencyId);
            var item = await _catalogItemService.Get(heritage.CatalogItemId);

            var data = new
            {
                heritage.PecosaCode,
                heritage.Ubication,
                heritage.Code,
                dependency = dependency.Name,
                item = item.Description,
                heritage.Quantity
            };

            return Ok(data);
        }
        /// <summary>
        /// Método para editar los datos de un patrimonio
        /// </summary>
        /// <param name="model">Modelo con datos del patrimonio</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(HeritageViewModel model)
        {
            var entity = await _heritageService.Get(model.CatalogItemId, model.DependencyId);
            entity.PecosaCode = model.PecosaCode;
            entity.Ubication = model.Ubication;
            entity.Code = model.Code;

            await _heritageService.Update(entity);
            return Ok();
        }
        /// <summary>
        /// Genera el reporte de patrimonio 
        /// </summary>
        /// <returns>Documento Excel</returns>
        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel()
        {
            var heritages = await _heritageService.GetHeritages(User);

            var dt = new DataTable
            {
                TableName = "REPORTE DE PATRIMONIO"
            };

            dt.Columns.Add("DEPENDENCIA");
            dt.Columns.Add("ITEM");
            dt.Columns.Add("CÓDIGO");
            dt.Columns.Add("COD. PECOSA");
            dt.Columns.Add("UBICACIÓN");
            dt.Columns.Add("CANTIDAD");

            foreach (var item in heritages)
            {
                dt.Rows.Add(
                    item.Dependency.Name,
                    item.CatalogItem.Code,
                    item.Code,
                    item.PecosaCode,
                    item.Ubication,
                    item.Quantity
                   );
            }

            dt.AcceptChanges();

            var fileName = $"REPORTE DE PATRIMONIO.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"REPORTE DE PATRIMONIO", null /*img*/);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
