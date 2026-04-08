using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.ViewModels.InternalOuput;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.STORE)]
    [Area("Store")]
    [Route("salida-almacen")]
    public class InternalOutputController : BaseController
    {
        private readonly IInternalOutputService _internalOutputService;
        private readonly ICatalogItemService _catalogItemService;
        private readonly IUserService _userService;
        private readonly IHeritageService _heritageService;
        private readonly IDependencyService _dependencyService;
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;

        public InternalOutputController(
            IInternalOutputService InternalOutputService,
            ICatalogItemService catalogItemService,
            IUserService userService,
            IHeritageService heritageService,
            IDependencyService dependencyService,
            IReceivedOrderService receivedOrderService,
            IDataTablesService dataTablesService,
            IOrderService orderService,
            AkdemicContext context,
            IUserRequirementService userRequirementService
            )
        {
            _internalOutputService = InternalOutputService;
            _catalogItemService = catalogItemService;
            _userService = userService;
            _heritageService = heritageService;
            _dependencyService = dependencyService;
            _dataTablesService = dataTablesService;
            _context = context;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _internalOutputService.GetInternalOuputsDatatable(parameters, search);
            return Ok(result);
        }

        [HttpGet("agregar")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpGet("get-items")]
        public async Task<IActionResult> GetItems(Guid dependencyId)
        {
            var result = await _catalogItemService.GetCatalogItemsToInternalOuput(dependencyId);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(InternalOuputViewModel model)
        {
            var entity = new InternalOutput
            {
                ToUserId = model.ToUserId,
                DependencyId = model.DependencyId
            };

            if (model.Heritages is null || !model.Heritages.Any() || model.Heritages.Sum(y=>y.Quantity) == 0)
                return BadRequest("Es necesario ingresar un item.");

            var internalOutputItems = new List<InternalOutputItem>();
            var heritages = new List<Heritage>();

            foreach (var item in model.Heritages.Where(y=>y.Quantity != 0).ToList())
            {
                var quantityReceived = await _context.ReceivedOrders.Where(y => y.UserRequirement.UserRequirementItems.Any(z => z.CatalogItemId == item.CatalogItemId) &&
                    y.UserRequirement.Requirement.DependencyId == model.DependencyId && y.UserRequirement.OrderId.HasValue && (y.UserRequirement.Order.Status == ConstantHelpers.ORDERS.STATUS.INTERNSHIP || y.UserRequirement.Order.Status == ConstantHelpers.ORDERS.STATUS.FINALIZED)).SumAsync(y => y.QuantityReceived);
                var internalOuputItemsSum = await _context.InternalOutputItems.Where(x=>x.CatalogItemId == item.CatalogItemId).SumAsync(x => x.Quantity);

                if (item.Quantity > (quantityReceived - internalOuputItemsSum))
                {
                    var catalogItem = await _context.CatalogItems.Where(x => x.Id == item.CatalogItemId).FirstOrDefaultAsync();
                    return BadRequest($"El item {catalogItem.Code} tiene disponble {(quantityReceived - internalOuputItemsSum)} {catalogItem.UnitMeasurement}");
                }

                var internalItem = new InternalOutputItem
                {
                    CatalogItemId = item.CatalogItemId,
                    Quantity = item.Quantity
                };

                internalOutputItems.Add(internalItem);

                var heritage = await _heritageService.Get(item.CatalogItemId, model.DependencyId);

                if (heritage is null)
                {
                    var orderChangeHistory = await _context.OrderChanges.Where(x => x.Order.UserRequirements.Any(y => y.Requirement.DependencyId == model.DependencyId && y.UserRequirementItems.Any(z => z.CatalogItemId == item.CatalogItemId))).ToListAsync();

                    heritages.Add(new Heritage
                    {
                        PecosaCode = orderChangeHistory.Select(x => x.NumberFreckle).FirstOrDefault(),
                        CatalogItemId = item.CatalogItemId,
                        DependencyId = model.DependencyId,
                        Quantity = item.Quantity
                    });
                }
                else
                {
                    heritage.Quantity += item.Quantity;
                }
            }

            entity.InternalOutputItems = internalOutputItems;
            await _context.InternalOutputs.AddAsync(entity);
            await _context.Heritages.AddRangeAsync(heritages);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("detalles/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var entity = await _internalOutputService.Get(id);
            var user = await _userService.Get(entity.ToUserId);
            var dependency = await _dependencyService.Get(entity.DependencyId);
            var model = new InternalOuputViewModel
            {
                Id = entity.Id,
                ToUser = user?.FullName,
                Dependency = dependency.Name
            };

            return View(model);
        }

        [HttpGet("get-salidas-detalle-items")]
        public async Task<IActionResult> GetInternalOutputItems(Guid internalOutputId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _internalOutputService.GetInternalOutputItemsDatatable(parameters, internalOutputId, search);
            return Ok(result);
        }

        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> DeleteInternalOuput(Guid id)
        {
            var entity = await _internalOutputService.Get(id);
            var items = await _context.InternalOutputItems.Where(x => x.InternalOutputId == entity.Id).ToListAsync();

            foreach (var item in items)
            {
                var heritage = await _context.Heritages.Where(x => x.DependencyId == entity.DependencyId && x.CatalogItemId == item.CatalogItemId).FirstOrDefaultAsync();
                if (heritage != null)
                    heritage.Quantity = heritage.Quantity - item.Quantity < 0 ? 0 : heritage.Quantity - item.Quantity;
            }

            _context.InternalOutputItems.RemoveRange(items);
            _context.InternalOutputs.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
