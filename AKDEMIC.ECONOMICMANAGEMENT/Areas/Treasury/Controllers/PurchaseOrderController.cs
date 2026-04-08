using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.PurchaseOrderViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize]
    [Area("Treasury")]
    [Route("tesoreria/ordenes-compra")]
    public class PurchaseOrderController : BaseController
    {
        private readonly IOrderChangeService _orderChangeService;
        private readonly IOrderChangeFileService _orderChangeFileService;
        private readonly IConceptService _conceptService;
        private readonly IUserRequirementService _userRequirementService;
        private readonly IOrderService _orderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public PurchaseOrderController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IOrderChangeService orderChangeService,
            IOrderChangeFileService orderChangeFileService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IConceptService conceptService,
            IUserRequirementService userRequirementService,
            IOrderService orderService) : base(userManager, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _orderChangeService = orderChangeService;
            _orderChangeFileService = orderChangeFileService;
            _conceptService = conceptService;
            _userRequirementService = userRequirementService;
            _orderService = orderService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? dependencyId)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderService.GetOrderListDatatable(sentParameters, dependencyId);
            //var result = await _conceptService.GetPurchaseOrderDatatable(sentParameters, dependencyId);

            return Ok(result);
        }

        [HttpPost("editar/post")]
        public async Task<IActionResult> OrderEditPost(EditOrderViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("No se pudo editar la orden");

            var order = await _orderService.GetByUserRequirementOn(model.Id);

            //var isValid = await _orderService.ValidateOrderNumber(order.Id , order.Number);
            //if (!isValid)
            //{
            //    return BadRequest("El número ingresado para el requerimiento ya existe");
            //}
            //else
            //{
            //    order.Number = model.Number;
            //}
            order.Number = model.Number;
            order.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            order.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            order.Status = model.Status;
            //order.Type = model.Type;
            order.Title = model.Title;
            order.Description = model.Description;
            order.Cost = model.Cost;
            order.Status = model.Status;


            var documentFiles = model.DocumentFiles;

            if (model.LstDeleteds != null)
            {
                var deletedFiles = await _orderChangeFileService.CompareFilesFromOrder(order.Id, model.LstDeleteds);

                _orderChangeFileService.DeleteRangeWithOutSaving(deletedFiles);
            }

            if (documentFiles != null)
            {
                var newOrderChange = new OrderChangeHistory
                {
                    OrderId = order.Id,
                    Description = model.OrderChange.Description
                };

                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.FileName;

                    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                newOrderChange.OrderChangeFiles = new List<OrderChangeFileHistory>();

                var cloudStorageService = new CloudStorageService(_storageCredentials);

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ORDER_CHANGED_FILES, Path.GetExtension(documentFile.FileName));

                        newOrderChange.OrderChangeFiles.Add(new OrderChangeFileHistory
                        {
                            FileName = documentFile.FileName,
                            Path = uploadFilePath,
                            Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                    }
                }
                await _orderChangeService.Add(newOrderChange);
            }
            try
            {
                await _orderService.Update(order);
            }
            catch (Exception)
            {
                //This either returns a error string, or null if it can’t handle that error
                //var error = CheckHandleError(e);
                //if (error != null)
                //{
                //    return error; //return the error string
                //}
                //throw; //couldn’t handle that error, so rethrow
            }
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();
        }

        //[HttpGet("{userRequirementId}/detalle")]
        //public async Task<IActionResult> OrderDetail(Guid userRequirementId)
        //{
        //    var userRequirement = await _userRequirementService.GetWithIncludesId(userRequirementId);

        //    var result = new DetailOrderViewModel
        //    {
        //        Id = userRequirement.Id,
        //        RequirementId = userRequirement.RequirementId,
        //        Title = userRequirement.Order.Title,
        //        Dependency = userRequirement.Requirement.Dependency.Name,
        //        Type = userRequirement.Order.Type,
        //        Status = userRequirement.Order.Status,
        //        Description = userRequirement.Order.Description,
        //        Item = await _userRequirementService.GetItemById(userRequirementId),
        //        StartDate = userRequirement.Order.StartDate.ToLocalDateFormat(),
        //        EndDate = userRequirement.Order.StartDate.ToLocalDateFormat(),
        //        FinancialSource = new SupplierViewModel
        //        {
        //            Name = userRequirement.Requirement.Supplier == null ? "" : userRequirement.Requirement.Supplier.Name,
        //            RUC = userRequirement.Requirement.Supplier == null ? "" : userRequirement.Requirement.Supplier.RUC
        //        },
        //        Cost = userRequirement.Order.Cost
        //    };

        //    return View(result);
        //}

        //[HttpGet("archivos-de-cambios/{requirementId}/get")]
        //public async Task<IActionResult> GetChangedFiles(Guid requirementId)
        //{
        //    var order = await _orderService.GetByUserRequirementOn(requirementId);
        //    var orderChangeFiles = await _orderChangeFileService.GetAllByOrder(order.Id);

        //    var result = orderChangeFiles
        //        .Select(x => new
        //        {
        //            id = x.Id,
        //            name = x.FileName,
        //            size = x.Size,
        //            isdatabase = true
        //        }).ToList();

        //    return Ok(result);
        //}

        //[HttpGet("archivos-de-cambios/{requirementId}/list")]
        //public async Task<IActionResult> GetChangedFilesList(Guid requirementId)
        //{
        //    var order = await _orderService.GetByUserRequirementOn(requirementId);
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _orderChangeFileService.GetOrderChangeFilesByOrderDatatable(sentParameters, order.Id);
        //    return Ok(result);
        //}
    }
}
