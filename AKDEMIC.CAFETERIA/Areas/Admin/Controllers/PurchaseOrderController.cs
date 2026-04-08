using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.PurchaseOrder;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/ordenes-de-compra")]
    public class PurchaseOrderController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IProviderService _providerService;
        private readonly ISupplyService _supplyService;
        private readonly IUserService _userService;
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IPurchaseOrderDetailService _purchaseOrderDetailService;

        public PurchaseOrderController(IDataTablesService dataTablesService,
            IProviderService providerService,
            IPurchaseOrderService purchaseOrderService,
            IPurchaseOrderDetailService purchaseOrderDetailService,
            ISupplyService supplyService,
            IUserService userService
            )
        {
            _dataTablesService = dataTablesService;
            _providerService = providerService;
            _purchaseOrderService = purchaseOrderService;
            _purchaseOrderDetailService = purchaseOrderDetailService;
            _supplyService = supplyService;
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetSelectProviders());
        }

        [HttpGet("get-proveedor/{id}")]
        public async Task<IActionResult> GetProvedier(Guid id)
        {
            var provider = await _providerService.Get(id);
            var user = await _userService.Get(provider.UserId);

            var data = new
            {
                user.FullName,
                user.Document,
                user.Address,
                user.UserName,
                provider.ContactName,
                provider.PhoneContact,
                user.PhoneNumber
            };

            return Ok(data);
        }

        [HttpGet("obtener-ordenes-de-compra")]
        public async Task<IActionResult> GetPurchaseOrders(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _purchaseOrderService.GetPurchaseOrderDatatable(sentParameters, searchValue));
        }

        [HttpGet("obtener-detalle-orden-de-compra/{purchaseOrderId}")]
        public async Task<IActionResult> GetPurchaseOrdersParameter(Guid purchaseOrderId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _purchaseOrderDetailService.GetPurchaseOrderDetailDatatable(sentParameters, purchaseOrderId, searchValue));
        }

        //[HttpGet("obtener-detalle-orden-de-compra")]
        //public async Task<IActionResult> GetPurchaseOrdersWithoutParemeter(string searchValue)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    return Ok(await _purchaseOrderDetailService.GetPurchaseOrderDetailDatatable(sentParameters, null, searchValue));
        //}


        [HttpPost("registrar-orden-de-compra")]
        public async Task<IActionResult> SavePurchaseOrder(PurchaseOrderViewModel model)
        {
            var AmountSum = 0.0M;
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo guardar la orden de compra");
            }
            var lstPurchaseOrderDetailTmp = new List<PurchaseOrderDetail>();
            var purchaseOrderEntry = new PurchaseOrder();
            if (await _purchaseOrderService.NumberExist(model.Number))
            {
                return BadRequest("El número ingresado ya existe");
            }
            purchaseOrderEntry.Number = model.Number;
            purchaseOrderEntry.ProviderId = model.ProviderId;
            purchaseOrderEntry.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            purchaseOrderEntry.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            await _purchaseOrderService.Add(purchaseOrderEntry);
            if (model.PurchaseOrderDetails != null)
            {
                if (model.PurchaseOrderDetails.Count <= 0)
                {
                    return BadRequest("No se encontró ningún insumo para la creación de la orden de compra");
                }
                else
                {
                    for (int i = 0; i < model.PurchaseOrderDetails.Count; i++)
                    {
                        var purchaseOrderDetailEntry = new PurchaseOrderDetail();
                        purchaseOrderDetailEntry.PurchaseOrder = purchaseOrderEntry;
                        purchaseOrderDetailEntry.Item = i + 1;
                        purchaseOrderDetailEntry.Quantity = model.PurchaseOrderDetails[i].Quantity;
                        purchaseOrderDetailEntry.ProviderSupplyId = model.PurchaseOrderDetails[i].SupplyId;
                        purchaseOrderDetailEntry.UnitPrice = model.PurchaseOrderDetails[i].UnitPrice;
                        purchaseOrderDetailEntry.Amount = model.PurchaseOrderDetails[i].Amount;
                        AmountSum += model.PurchaseOrderDetails[i].Amount;
                        lstPurchaseOrderDetailTmp.Add(purchaseOrderDetailEntry);
                    }

                    await _purchaseOrderDetailService.AddRange(lstPurchaseOrderDetailTmp);
                    purchaseOrderEntry.IGV = AmountSum * AKDEMIC.CORE.Helpers.ConstantHelpers.PAYMENT.IGV;
                    purchaseOrderEntry.Price = AmountSum + (AmountSum * AKDEMIC.CORE.Helpers.ConstantHelpers.PAYMENT.IGV);
                    await _purchaseOrderDetailService.UpdateRange(lstPurchaseOrderDetailTmp);
                    return Ok();
                }
            }
            else
            {
                return BadRequest("No se encontró ningún insumo para la creación de la orden de compra");
            }

        }

        [HttpGet("creacion-orden-de-compra")]
        public IActionResult PurchaseOrderCreation()
        {
            var IGV = AKDEMIC.CORE.Helpers.ConstantHelpers.PAYMENT.IGV;
            return View(IGV);
        }

        [HttpGet("obtener-detalle-orden-de-compra")]
        public async Task<IActionResult> GetPurchaseOrderDetailDatatable(Guid purchaseOrderId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _purchaseOrderDetailService.GetPurchaseOrderDetailDatatable(sentParameters, purchaseOrderId, searchValue));

        }

        [HttpGet("obtener-insumos/{providerId}")]
        public async Task<IActionResult> GetSupplySelect(Guid providerId)
        {
            return Ok(await _supplyService.GetSupplySelect(providerId));
        }
    }
}
