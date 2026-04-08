using AKDEMIC.CAFETERIA.Areas.Admin.Models.SupplyOrder;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/solicitudes-de-insumos")]
    public class SupplyOrderController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IProviderService _providerService;
        private readonly ISupplyService _supplyService;
        private readonly ISupplyOrderService _supplyOrderService;
        private readonly ISupplyOrderDetailService _supplyOrderDetailService;
        private readonly IPurchaseOrderDetailService _purchaseOrderDetailService;
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly AkdemicContext _context;
        private readonly IHostingEnvironment _hostingEnvironment;

        public SupplyOrderController(
            IConverter converter,
            IViewRenderService viewRenderService,
            AkdemicContext context,
            IHostingEnvironment hostingEnvironment,
            IDataTablesService dataTablesService,
            IProviderService providerService,
            ISupplyOrderService supplyOrderService,
            ISupplyService supplyService,
            IPurchaseOrderService purchaseOrderService,
            IPurchaseOrderDetailService purchaseOrderDetailService,
            ISupplyOrderDetailService supplyOrderDetailService)
        {
            _converter = converter;
            _viewRenderService = viewRenderService;
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _dataTablesService = dataTablesService;
            _providerService = providerService;
            _supplyOrderService = supplyOrderService;
            _supplyService = supplyService;
            _purchaseOrderService = purchaseOrderService;
            _purchaseOrderDetailService = purchaseOrderDetailService;
            _supplyOrderDetailService = supplyOrderDetailService;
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

        [HttpGet("obtener-ordenes-de-servicio")]
        public async Task<IActionResult> GetPurchaseOrderSelect()
        {
            return Ok(await _purchaseOrderService.GetPurchaseOrderSelect());
        }
        [HttpGet("obtener-solicitudes-de-insumos")]
        public async Task<IActionResult> GetSupplyOrders(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderService.GetSupplyOrderDatatable(sentParameters, null, searchValue));
        }

        [HttpGet("obtener-solicitudes-de-insumos/excel")]
        public async Task<IActionResult> GetSupplyOrdersExcel()
        {

            var result = await _context.SupplyOrders
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    id = x.Id,
                    Code = x.Code + " " + x.GeneratedId.ToString(),
                    FullName = (x.PurchaseOrder.Provider.User.PaternalSurname == null && x.PurchaseOrder.Provider.User.MaternalSurname == null) ? x.PurchaseOrder.Provider.User.Name : x.PurchaseOrder.Provider.User.FullName,
                    state =  x.State ? "Cumplido" : "Pendiente",
                    CreatedAt = x.CreatedAt.ToLocalDateFormat()
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Fecha de Creación");
            dt.Columns.Add("Estado");

            foreach (var item in result)
                dt.Rows.Add(item.Code, item.FullName, item.CreatedAt, item.state);
            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Soliciudes de Insumos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Soliciudes de Insumos", null);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("creacion-solicitud-de-insumo")]
        public IActionResult SupplyOrderCreation()
        {
            return View();
        }
        [HttpGet("obtener-detalle-de-insumos/{supplyOrderId}/{turnId}")]
        public async Task<IActionResult> GetSupplyOrderDetails(Guid supplyOrderId, byte turnId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderDetailService.GetSupplyOrderDetailDatatable(sentParameters, supplyOrderId, turnId, searchValue));
        }

        [HttpGet("obtener-detalle-de-insumos-clientside/{supplyOrderId}")]
        public async Task<IActionResult> GetSupplyOrderDetailClientSide(Guid supplyOrderId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderDetailService.GetSupplyOrderDetailDatatableClientSide(supplyOrderId));
        }
        [HttpPost("registrar-detalle-solicitud-de-insumo")]
        public async Task<IActionResult> SavePurchaseOrder(SupplyOrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo guardar la solicitud de insumos");
            }
            var today = DateTime.UtcNow;
            var lstSupplyOrderDetailTmp = new List<SupplyOrderDetail>();
            var supplyOrderEntry = new SupplyOrder();
            var purchaseOrder = await _purchaseOrderService.GetWithDetails(model.PurchaseOrderId);
            if (!(purchaseOrder.StartDate <= today && today <= purchaseOrder.EndDate))
            {
                return BadRequest("No se puede crear una solicitud fuera de la fecha del contrato");
            }

            supplyOrderEntry.PurchaseOrderId = model.PurchaseOrderId;

            await _supplyOrderService.Add(supplyOrderEntry);
            if (model.SupplyOrderDetailsBreakfast != null && model.SupplyOrderDetailsLunch != null && model.SupplyOrderDetailsDinner != null)
            {
                if (model.SupplyOrderDetailsBreakfast.Count <= 0 && model.SupplyOrderDetailsBreakfast.Count <= 0 && model.SupplyOrderDetailsBreakfast.Count <= 0)
                {
                    return BadRequest("No se encontró ningún insumo para la solicitud de insumos");
                }
                else
                {
                    foreach (var supplyOrderDetail in model.SupplyOrderDetailsBreakfast)
                    {
                        if (supplyOrderDetail.Quantity > 0)
                        {
                            var supplyOrderDetailEntry = new SupplyOrderDetail();
                            supplyOrderDetailEntry.TurnId = ConstantHelpers.CAFETERIA_TURN_TYPE.Breakfast;
                            supplyOrderDetailEntry.Quantity = supplyOrderDetail.Quantity;
                            supplyOrderDetailEntry.ProviderSupplyId = supplyOrderDetail.ProviderSupplyId;
                            supplyOrderDetailEntry.SupplyOrder = supplyOrderEntry;
                            if (await _supplyOrderService.ExceededCapacity(purchaseOrder, supplyOrderDetail.ProviderSupplyId, (supplyOrderDetail.Quantity + lstSupplyOrderDetailTmp.Where(x => x.ProviderSupplyId == supplyOrderDetail.ProviderSupplyId).Sum(x => x.Quantity))))
                            {
                                return BadRequest("La cantidad solicitada para el insumo de " + supplyOrderDetail.SupplyName + " excede el monto establecido en la orden de compra para " + ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES[ConstantHelpers.CAFETERIA_TURN_TYPE.Breakfast]);
                            }
                            else
                            {
                                lstSupplyOrderDetailTmp.Add(supplyOrderDetailEntry);
                                if (await _purchaseOrderDetailService.GetQuantityBySupplyFinished(purchaseOrder, supplyOrderDetail.ProviderSupplyId, supplyOrderDetail.Quantity))
                                {
                                    var purchaseOrderDetail = purchaseOrder.PurchaseOrderDetails.Where(x => x.ProviderSupplyId == supplyOrderDetail.ProviderSupplyId).FirstOrDefault();
                                    purchaseOrderDetail.State = true;
                                    await _purchaseOrderDetailService.Update(purchaseOrderDetail);
                                }
                            }
                        }
                    }
                    foreach (var supplyOrderDetail in model.SupplyOrderDetailsLunch)
                    {
                        if (supplyOrderDetail.Quantity > 0)
                        {
                            var supplyOrderDetailEntry = new SupplyOrderDetail();
                            supplyOrderDetailEntry.TurnId = ConstantHelpers.CAFETERIA_TURN_TYPE.Lunch;
                            supplyOrderDetailEntry.Quantity = supplyOrderDetail.Quantity;
                            supplyOrderDetailEntry.ProviderSupplyId = supplyOrderDetail.ProviderSupplyId;
                            supplyOrderDetailEntry.SupplyOrder = supplyOrderEntry;
                            if (await _supplyOrderService.ExceededCapacity(purchaseOrder, supplyOrderDetail.ProviderSupplyId, (supplyOrderDetail.Quantity + lstSupplyOrderDetailTmp.Where(x => x.ProviderSupplyId == supplyOrderDetail.ProviderSupplyId).Sum(x => x.Quantity))))
                            {
                                return BadRequest("La cantidad solicitada para el insumo de " + supplyOrderDetail.SupplyName + " excede el monto establecido en la orden de compra" + ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES[ConstantHelpers.CAFETERIA_TURN_TYPE.Lunch]);
                            }
                            else
                            {
                                lstSupplyOrderDetailTmp.Add(supplyOrderDetailEntry);
                                if (await _purchaseOrderDetailService.GetQuantityBySupplyFinished(purchaseOrder, supplyOrderDetail.ProviderSupplyId, supplyOrderDetail.Quantity))
                                {
                                    var purchaseOrderDetail = purchaseOrder.PurchaseOrderDetails.Where(x => x.ProviderSupplyId == supplyOrderDetail.ProviderSupplyId).FirstOrDefault();
                                    purchaseOrderDetail.State = true;
                                    await _purchaseOrderDetailService.Update(purchaseOrderDetail);
                                }
                            }
                        }
                    }
                    foreach (var supplyOrderDetail in model.SupplyOrderDetailsDinner)
                    {
                        if (supplyOrderDetail.Quantity > 0)
                        {
                            var supplyOrderDetailEntry = new SupplyOrderDetail();
                            supplyOrderDetailEntry.TurnId = ConstantHelpers.CAFETERIA_TURN_TYPE.Dinner;
                            supplyOrderDetailEntry.Quantity = supplyOrderDetail.Quantity;
                            supplyOrderDetailEntry.ProviderSupplyId = supplyOrderDetail.ProviderSupplyId;
                            supplyOrderDetailEntry.SupplyOrder = supplyOrderEntry;
                            if (await _supplyOrderService.ExceededCapacity(purchaseOrder, supplyOrderDetail.ProviderSupplyId, (supplyOrderDetail.Quantity + lstSupplyOrderDetailTmp.Where(x => x.ProviderSupplyId == supplyOrderDetail.ProviderSupplyId).Sum(x => x.Quantity))))
                            {
                                return BadRequest("La cantidad solicitada para el insumo de " + supplyOrderDetail.SupplyName + " excede el monto establecido en la orden de compra" + ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES[ConstantHelpers.CAFETERIA_TURN_TYPE.Dinner]);
                            }
                            else
                            {
                                lstSupplyOrderDetailTmp.Add(supplyOrderDetailEntry);
                                if (await _purchaseOrderDetailService.GetQuantityBySupplyFinished(purchaseOrder, supplyOrderDetail.ProviderSupplyId, supplyOrderDetail.Quantity))
                                {
                                    var purchaseOrderDetail = purchaseOrder.PurchaseOrderDetails.Where(x => x.ProviderSupplyId == supplyOrderDetail.ProviderSupplyId).FirstOrDefault();
                                    purchaseOrderDetail.State = true;
                                    await _purchaseOrderDetailService.Update(purchaseOrderDetail);
                                }
                            }
                        }
                    }
                    await _supplyOrderDetailService.AddRange(lstSupplyOrderDetailTmp);
                    await _supplyOrderDetailService.UpdateRange(lstSupplyOrderDetailTmp);

                    if (await _supplyOrderDetailService.GetQuantityFinished(model.PurchaseOrderId))
                    {
                        purchaseOrder.State = true;
                    }
                    await _purchaseOrderService.Update(purchaseOrder);
                    return Ok();
                }
            }
            else
            {
                return BadRequest("No se encontró ningún insumo para la solicitud de insumos");
            }
        }

        [HttpGet("guia-remision/{id}")]
        public async Task<IActionResult> ReferralGuide(Guid id)
        {
            var model = new ReferralGuidePdfViewModel();

            var data = await _supplyOrderService.GetReferralGuideData(id);
            var newModel = data
                                .Select(x =>
                                new ReferralGuideViewModel
                                {
                                    supplyOrderGeneratedId = x.supplyOrderGeneratedId,
                                    supplyName = x.supplyName,
                                    ummc = x.ummc,
                                    status = x.status,
                                    totalprice = x.totalprice,
                                    unitprice = x.unitprice,
                                    quantity_solicited = x.quantity_solicited,
                                    providerSupplyGeneratedId = x.providerSupplyGeneratedId,
                                    package = x.package
                                }).ToList();

            //var provider = await _providerService.Get(providerId);

            //model.RUC = provider.User.Dni;
            //model.ProviderName = provider.User.FullName;
            //model.PurchaseOrderDetailReport = newModel;

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Report/Pdf/PurchaseOrderDetailReportPdf.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/report/report.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", /*UserStyleSheet = userStyleSheet */}
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-insumos-de-proveedor.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }
    }
}
