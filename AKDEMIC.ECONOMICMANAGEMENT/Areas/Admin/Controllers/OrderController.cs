using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.OrderViewModels;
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

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.BUDGET_OFFICE + "," +
        ConstantHelpers.ROLES.COST_CENTER + "," +
        ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," +
        ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT + "," +
        ConstantHelpers.ROLES.PROGRAMMING_UNIT + "," +
        ConstantHelpers.ROLES.TREASURY_CHIEF + "," +
        ConstantHelpers.ROLES.SUPPLY_OFFICE + "," +
        ConstantHelpers.ROLES.RECEIPT_ORDERS)]
    [Area("Admin")]
    [Route("admin/ordenes")]
    public class OrderController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IOrderChangeFileService _orderChangeFileService;
        private readonly IOrderService _orderService;
        private readonly IOrderChangeService _orderChangeService;
        private readonly IRequirementService _requirementService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IUserRequirementService _userRequirementService;
        private readonly IExpenseService _expenseService;

        public OrderController(
            IDataTablesService dataTablesService,
            IRequirementService requirementService,
            IOrderChangeFileService orderChangeFileService,
            IOrderService orderService,
            IOrderChangeService orderChangeService,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserRequirementService userRequirementService,
            IExpenseService expenseService
        ) : base(userManager)
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _requirementService = requirementService;
            _orderChangeFileService = orderChangeFileService;
            _orderService = orderService;
            _orderChangeService = orderChangeService;
            _userRequirementService = userRequirementService;
            _expenseService = expenseService;
        }

        public IActionResult Index()
        {

            var IsCostCenter = false;
            var IsProgramUnit = false;
            var IsBudgetOffice = false;
            var IsLogistic = false;
            var IsMarketResearchProgramingA = false;
            var IsMarketResearchProgramingB = false;
            var IsMarketResearchProgramingC = false;
            var IsMarketResearchProgramingD = false;
            var IsQuotations = false;
            var IsComparisonChartQuotes = false;
            var IsPurchaseOrdersA = false;
            var IsPurchaseOrdersB = false;
            var IsPurchaseOrdersC = false;
            var IsPurchaseOrdersD = false;
            var IsPreviousControl = false;
            var IsRequirementRecord = false;
            var IsProcurementsUnit = false;

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                IsCostCenter = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                IsProgramUnit = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                IsProcurementsUnit = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                IsBudgetOffice = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.LOGISTIC))
            {
                IsLogistic = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_A))
            {
                IsMarketResearchProgramingA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_B))
            {
                IsMarketResearchProgramingB = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_C))
            {
                IsMarketResearchProgramingC = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.MARKET_RESEARCH_PROGRAMMING_D))
            {
                IsMarketResearchProgramingD = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.QUOTATIONS))
            {
                IsQuotations = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.COMPARISON_CHART_QUOTES))
            {
                IsComparisonChartQuotes = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_A))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_B))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_C))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PURCHASE_ORDERS_D))
            {
                IsPurchaseOrdersA = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.PREVIOUS_CONTROL))
            {
                IsPreviousControl = true;
            }
            if (User.IsInRole(ConstantHelpers.ROLES.REQUIREMENT_RECORD))
            {
                IsRequirementRecord = true;
            }

            ViewBag.IsCostCenter = IsCostCenter;
            ViewBag.IsProgramUnit = IsProgramUnit;
            ViewBag.IsBudgetOffice = IsBudgetOffice;
            ViewBag.IsLogistic = IsLogistic;
            ViewBag.IsMarketResearchProgramingA = IsMarketResearchProgramingA;
            ViewBag.IsMarketResearchProgramingB = IsMarketResearchProgramingB;
            ViewBag.IsMarketResearchProgramingC = IsMarketResearchProgramingC;
            ViewBag.IsMarketResearchProgramingD = IsMarketResearchProgramingD;
            ViewBag.IsQuotations = IsQuotations;
            ViewBag.IsComparisonChartQuotes = IsComparisonChartQuotes;
            ViewBag.IsPurchaseOrdersA = IsPurchaseOrdersA;
            ViewBag.IsPurchaseOrdersB = IsPurchaseOrdersB;
            ViewBag.IsPurchaseOrdersC = IsPurchaseOrdersC;
            ViewBag.IsPurchaseOrdersD = IsPurchaseOrdersD;
            ViewBag.IsPreviousControl = IsPreviousControl;
            ViewBag.IsRequirementRecord = IsRequirementRecord;
            ViewBag.IsProcurementsUnit = IsProcurementsUnit;
            return View();
        }

        [HttpGet("listar/get")]
        public async Task<IActionResult> ListOrders(int filterValue, string searchValue)
        {
            var userRequirementIndex = 0;

            var paginationParameter = GetDataTablePaginationParameter();

            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {

                userRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.COST_CENTER;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROGRAMMING_UNIT))
            {
                userRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROGRAMMING_UNIT;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.BUDGET_OFFICE))
            {
                userRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.BUDGET_OFFICE;
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.PROCUREMENTS_UNIT))
            {
                userRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.PROCUREMENTS_UNIT;
            }
            else
            {
                userRequirementIndex = ConstantHelpers.USER_REQUIREMENTES_ROLES.SELECTION_PROCESS_UNIT;
            }

            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _requirementService.GetRequirementOrderDatatable(sentParameters, userRequirementIndex, searchValue, filterValue);


            return Ok(result);
        }

        [HttpGet("{userRequirementId}/detalle")]
        public async Task<IActionResult> OrderDetail(Guid userRequirementId)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(userRequirementId);

            var result = new DetailOrderViewModel
            {
                Id = userRequirement.Id,
                RequirementId = userRequirement.RequirementId,
                Title = userRequirement.Order.Title,
                Dependency = userRequirement.Requirement.Dependency.Name,
                Type = userRequirement.Order.Type,
                Status = userRequirement.Order.Status,
                Description = userRequirement.Order.Description,
                Item = await _userRequirementService.GetItemById(userRequirementId),
                StartDate = userRequirement.Order.StartDate.ToLocalDateFormat(),
                EndDate = userRequirement.Order.StartDate.ToLocalDateFormat(),
                FinancialSource = new SupplierViewModel
                {
                    Name = userRequirement.Requirement.Supplier == null ? "" : userRequirement.Requirement.Supplier.Name,
                    RUC = userRequirement.Requirement.Supplier == null ? "" : userRequirement.Requirement.Supplier.RUC
                },
                Cost = userRequirement.Order.Cost
            };

            return View(result);
        }

        [HttpGet("descargar-archivo/{id}")]
        public async Task Donwload(Guid id)
        {
            var orderChangeFiles = await _orderChangeFileService.Get(id);

            if (!string.IsNullOrEmpty(orderChangeFiles.Path))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.ORDER_CHANGED_FILES, orderChangeFiles.Path);

                    var text = $"attachment;filename=\"{orderChangeFiles.FileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }

        }

        [HttpGet("{userRequirementId}/editar")]
        public async Task<IActionResult> OrderEdit(Guid userRequirementId)
        {
            var userRequirement = await _userRequirementService.GetWithIncludesId(userRequirementId);

            var result = new EditOrderViewModel
            {
                Id = userRequirement.Id,
                RequirementId = userRequirement.RequirementId,
                Number = userRequirement.Order.Number,
                Title = userRequirement.Order.Title,
                Dependency = userRequirement.Requirement.Dependency.Name,
                Description = userRequirement.Order.Description,
                Status = userRequirement.Order.Status,
                Type = userRequirement.Order.Type,
                Item = await _userRequirementService.GetItemById(userRequirementId),
                StartDate = userRequirement.Order.StartDate.ToLocalDateFormat(),
                EndDate = userRequirement.Order.StartDate.ToLocalDateFormat(),
                SupplierSource = new SupplierViewModel
                {
                    Name = userRequirement.Requirement.Supplier == null ? "" : userRequirement.Requirement.Supplier.Name,
                    RUC = userRequirement.Requirement.Supplier == null ? "" : userRequirement.Requirement.Supplier.RUC
                },
                Cost = userRequirement.Order.Cost
            };

            return View(result);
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

        [HttpGet("archivos-de-cambios/{requirementId}/get")]
        public async Task<IActionResult> GetChangedFiles(Guid requirementId)
        {
            var order = await _orderService.GetByUserRequirementOn(requirementId);
            var orderChangeFiles = await _orderChangeFileService.GetAllByOrder(order.Id);

            var result = orderChangeFiles
                .Select(x => new
                {
                    id = x.Id,
                    name = x.FileName,
                    size = x.Size,
                    isdatabase = true
                }).ToList();

            return Ok(result);
        }

        [HttpGet("archivos-de-cambios/{requirementId}/list")]
        public async Task<IActionResult> GetChangedFilesList(Guid requirementId)
        {
            var order = await _orderService.GetByUserRequirementOn(requirementId);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderChangeFileService.GetOrderChangeFilesByOrderDatatable(sentParameters, order.Id);
            return Ok(result);
        }

        [HttpGet("obtener-orden/{requirementId}")]
        public async Task<IActionResult> GetOrderData(Guid requirementId)
        {
            var requirement = await _userRequirementService.Get(requirementId);
            if (requirement == null)
            {
                return BadRequest("No se pudo encontrar las órdenes");
            }
            var order = await _orderService.Get(requirement.OrderId.Value);
            var result = new
            {
                order.Status,
                order.Id
            };

            return Ok(result);
        }

        [HttpPost("cambiar-estado")]
        public async Task<IActionResult> SaveStatus(OrderViewModel model)
        {
            var order = await _orderService.Get(model.Id);
            if (order == null)
            {
                return BadRequest("No se pudo encontrar la orden");
            }

            order.Status = model.StatusOrder;
            await _orderService.Update(order);
            return Ok();
        }

        [HttpGet("{requirementId}/gastos/get")]
        public async Task<IActionResult> GetExpenses(Guid requirementId)
        {
            var order = await _orderService.GetByUserRequirementOn(requirementId);
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _expenseService.GetOrderExpensesDatatable(sentParameters, order.Id);
            return Ok(result);
        }
    }
}
