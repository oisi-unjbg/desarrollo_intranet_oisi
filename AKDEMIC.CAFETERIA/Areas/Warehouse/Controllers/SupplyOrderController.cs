using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Areas.Warehouse.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFETERIA_WAREHOUSE)]
    [Area("Warehouse")]
    [Route("almacen/solicitudes-de-insumos")]
    public class SupplyOrderController : BaseController
    {
        private readonly ISupplyOrderService _supplyOrderService;
        private readonly ISupplyOrderDetailService _supplyOrderDetailService;
        private readonly IProviderService _providerService;
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public SupplyOrderController(IDataTablesService dataTablesService,
            ISupplyOrderService supplyOrderService,
            IProviderService providerService,
            AkdemicContext context,
            ISupplyOrderDetailService supplyOrderDetailService) : base()
        {
            _dataTablesService = dataTablesService;
            _supplyOrderService = supplyOrderService;
            _supplyOrderDetailService = supplyOrderDetailService;
            _providerService = providerService;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-solicitudes-de-insumos/excel")]
        public async Task<IActionResult> GetExcel()
        {
            var result = await _context.SupplyOrders
                .Select(x => new
                {
                    PurchaseOrderCode = x.PurchaseOrder.Code,
                    x.PurchaseOrder.Provider.User.Document,
                    Code = x.Code + " " + x.GeneratedId.ToString(),
                    x.PurchaseOrder.Provider.User.FullName,
                    x.State,
                    CreatedAt = x.CreatedAt.ToLocalDateFormat()
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("RUC");
            dt.Columns.Add("Fec. Creación");
            dt.Columns.Add("Orden de Compra");
            dt.Columns.Add("Estado");

            foreach (var item in result)
                dt.Rows.Add(item.Code, item.FullName, item.Document, item.CreatedAt, item.PurchaseOrderCode, item.State ? "Recibida" : "Pendiente");

            dt.AcceptChanges();

            var fileName = $"Solicitud de insumos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Solicitud de insumos", null);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("obtener-solicitudes-de-insumos")]
        public async Task<IActionResult> GetSupplyOrders(string searchValue, Guid? providerId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderService.GetSupplyOrderDatatable(sentParameters, providerId, searchValue));
        }
        [HttpGet("obtener-detalle-de-insumos/{supplyOrderId}/{turnId}")]
        public async Task<IActionResult> GetSupplyOrderDetails(Guid supplyOrderId, byte turnId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderDetailService.GetSupplyOrderDetailDatatable(sentParameters, supplyOrderId, turnId, searchValue));

        }
        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetSelectProviders());

        }
        [HttpPost("cambiar-estado")]
        public async Task<IActionResult> ChangeState(Guid id)
        {
            await _supplyOrderService.ChangeState(id);
            return Ok();

        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var supplyOrder = await _context.SupplyOrders.Where(x => x.Id == id).FirstOrDefaultAsync();
            var supplyOrderDetails = await _context.SupplyOrderDetails.Where(x => x.SupplyOrderId == id).ToListAsync();

            _context.SupplyOrderDetails.RemoveRange(supplyOrderDetails);
            _context.SupplyOrders.Remove(supplyOrder);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
