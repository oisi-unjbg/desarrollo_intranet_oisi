using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.ViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.STORE)]
    [Area("Store")]
    [Route("ordenes-de-compra")]
    public class OrderController : BaseController
    {
        private IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IOrderService _orderService;
        private readonly IOrderChangeService _orderChangeService;
        private readonly IOrderChangeFileService _orderChangeFileService;
        private readonly IRequirementService _requirementService;
        private readonly IUserRequirementService _userRequirementService;
        private readonly IReceivedOrderService _receivedOrderService;
        private readonly IReceivedOrderHistoryService _receivedOrderHistoryService;
        public OrderController(UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IOrderService orderService,
            IOrderChangeService orderChangeService,
            IOrderChangeFileService orderChangeFileService,
            IRequirementService requirementService,
            IUserRequirementService userRequirementService,
            IReceivedOrderService receivedOrderService,
            IReceivedOrderHistoryService receivedOrderHistoryService) : base(userManager, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _orderService = orderService;
            _orderChangeService = orderChangeService;
            _orderChangeFileService = orderChangeFileService;
            _requirementService = requirementService;
            _userRequirementService = userRequirementService;
            _receivedOrderService = receivedOrderService;
            _receivedOrderHistoryService = receivedOrderHistoryService;
        }
        [HttpGet("lista-de-entregados")]
        public IActionResult OrderListDelivery()
        {
            return View();
        }

        [HttpGet("lista-de-no-entregados")]
        public IActionResult OrderListNoDelivery()
        {
            return View();
        }

        [HttpGet("lista-server-no-entregados")]
        public async Task<IActionResult> GetOrderListDelivery(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderService.GetOrderListDeliveryDatatable(sentParameters, searchValue);
            return Ok(result);

        }

        [HttpGet("lista-server-no-entregados/historial/{orderId}")]
        public async Task<IActionResult> GetOrderListHistory(Guid orderId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderChangeService.GetOrderHistory(sentParameters, orderId);
            return Ok(result);

        }
        [HttpGet("lista-server-no-entregados/items/{aid}")]
        public async Task<IActionResult> GetOrderListItem(Guid aid)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userRequirementService.GetUserRequrimentByOrder(sentParameters, aid);
            return Ok(result);

        }
        [HttpGet("lista-server-no-entregados/recibidos-historial/{uId}/{Id}")]
        public async Task<IActionResult> GetReceivedOrderHistory(Guid uId, Guid Id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var receivedOrder = await _receivedOrderService.GetByOrderIdAndUserRequirement(Id, uId);

            var result = await _receivedOrderHistoryService.GetDatatableByReceivedOrderId(sentParameters, receivedOrder.Id);
            return Ok(result);

        }
        [HttpGet("lista-server-entregados")]
        public async Task<IActionResult> GetOrderListNoDelivery(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderService.GetOrderListNoDeliveryDatatable(sentParameters, searchValue);
            return Ok(result);

        }

        [HttpPost("confirmacion")]
        public async Task<IActionResult> ConfirmationDelivery(OrderDeliveryViewModel model)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest("No se pudo confirmar la orden");
            //}
            var userId = _userManager.GetUserId(User);

            var order = await _orderService.Get(model.OrderId);
            var orderStatusPre = order.Status;
            order.Status = int.Parse(model.Status);
            order.Observation = model.Observations;
            await _orderService.Update(order);


            var orderChange = new OrderChangeHistory()
            {
                Datetime = model.Datetime,
                Description = model.Observations,
                NumberFreckle = model.NumberFreckle,
                NumberGuide = model.NumberGuide,
                OrderId = order.Id,
                StatusPre = orderStatusPre,
                StatusPost = int.Parse(model.Status)
            };
            await _orderChangeService.Add(orderChange);

            if (await _receivedOrderService.AnyByOrderId(model.OrderId))
            {
                foreach (var item in model.ReceivedOrders)
                {
                    var receivedOrder = await _receivedOrderService.GetByOrderIdAndUserRequirement(model.OrderId, item.UserRequirementId);
                    var quantityItem = await _userRequirementService.GetQuantityItem(item.UserRequirementId);

                    var receovedOrderHistory = new ReceivedOrderHistory()
                    {
                        ReceivedOrderId = receivedOrder.Id,
                        UserId = userId,
                        QuantityReceivedPrev = receivedOrder.QuantityReceived,
                        QuantityReceivedPost = item.QuantityReceived,
                        Observation = model.Observations
                    };
                    await _receivedOrderHistoryService.Add(receovedOrderHistory);

                    if (quantityItem < receivedOrder.QuantityReceived + item.QuantityReceived)
                        return BadRequest($"La cantidad de recibo no puede ser mayor a la cantidad del Item");


                    receivedOrder.QuantityReceived += item.QuantityReceived;

                    await _receivedOrderService.Update(receivedOrder);
                }
            }
            else
            {
                foreach (var item in model.ReceivedOrders)
                {
                    var quantityItem = await _userRequirementService.GetQuantityItem(item.UserRequirementId);
                    if (quantityItem < item.QuantityReceived)
                        return BadRequest($"La cantidad de recibo no puede ser mayor a la cantidad del Item");

                    var receivedOrder = new ReceivedOrder()
                    {
                        QuantityReceived = item.QuantityReceived,
                        UserId = userId,
                        UserRequirementId = item.UserRequirementId,
                        OrderId = model.OrderId
                    };

                    await _receivedOrderService.Add(receivedOrder);

                    var receovedOrderHistory = new ReceivedOrderHistory()
                    {
                        ReceivedOrderId = receivedOrder.Id,
                        UserId = userId,
                        QuantityReceivedPrev = 0,
                        QuantityReceivedPost = item.QuantityReceived,
                        Observation = model.Observations
                    };
                    await _receivedOrderHistoryService.Add(receovedOrderHistory);
                }
            }

            var orderChargeFile = new OrderChangeFileHistory()
            {
                OrderChange = orderChange,
                OrderChangeId = orderChange.Id
            };

            var fileName = model.DocumentFile.FileName;

            if (model.DocumentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
            {
                return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
            }

            if (!model.DocumentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
            {
                return BadRequest($"El contenido del archivo '{fileName}' es inválido");
            }
            var cloudStorageService = new CloudStorageService(_storageCredentials);
            try
            {
                var uploadFilePath = await cloudStorageService.UploadFile(model.DocumentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ORDER_CHANGED_FILES, Path.GetExtension(model.DocumentFile.FileName));
                orderChargeFile.Path = uploadFilePath;
                orderChargeFile.FileName = fileName;
                orderChargeFile.Size = model.DocumentFile.Length;
            }
            catch (Exception)
            {

                return BadRequest($"Hubo un problema al subir el archivo '{model.DocumentFile.FileName}'");
            }

            await _orderChangeFileService.Insert(orderChargeFile);
            return Ok();
        }

        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var order = await _orderService.GetWithData(id);
            var orderDetail = new DetailOrderViewModel()
            {
                Code = order.Code,
                OrderId = order.Id,
                Title = order.Title,
                Status = ConstantHelpers.ORDERS.STATUS.VALUES[order.Status],
                TypeString = ConstantHelpers.ORDERS.TYPE.VALUES[order.Type],
                Description = order.Description,
                FinancialSource = new SupplierViewModel
                {
                    Name = (order.UserRequirements != null || order.UserRequirements.Count > 0) ? order.UserRequirements.Select(y => y.Requirement.Supplier != null ? y.Requirement.Supplier.Name : "").FirstOrDefault() : "",
                    RUC = (order.UserRequirements != null || order.UserRequirements.Count > 0) ? order.UserRequirements.Select(y => y.Requirement.Supplier != null ? y.Requirement.Supplier.RUC : "").FirstOrDefault() : ""
                },
                Cost = order.Cost,
                Id = (order.UserRequirements != null || order.UserRequirements.Count > 0) ? order.UserRequirements.Select(y => y.Id).FirstOrDefault() : Guid.Empty,
            };
            return View(orderDetail);
        }

        [HttpGet("listar-archivos/{id}")]
        public async Task<IActionResult> GetOrderChangeFiles(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderChangeFileService.GetOrderChangeFileDatatable(sentParameters, id);
            return Ok(result);
        }

        [HttpGet("descargar-archivo/{*path}")]
        public async Task Donwload(string path)
        {

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var fileName = Path.GetFileName(path);
                await storage.TryDownload(mem, "", path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }

        }

    }

}
