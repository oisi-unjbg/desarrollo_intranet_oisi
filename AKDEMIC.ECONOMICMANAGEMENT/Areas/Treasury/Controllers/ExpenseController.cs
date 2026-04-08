using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExpenseViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Treasury")]
    [Route("tesoreria/gastos")]
    public class ExpenseController : BaseController
    {
        private readonly IExpenseService _expenseService;
        private readonly IMonthlyBalanceService _monthlyBalanceService;
        private readonly IOrderService _orderService;

        public ExpenseController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IExpenseService expenseService,
            IMonthlyBalanceService monthlyBalanceService,
            IOrderService orderService) : base(userManager, dataTablesService)
        {
            _expenseService = expenseService;
            _monthlyBalanceService = monthlyBalanceService;
            _orderService = orderService;
        }
        /// <summary>
        /// Vista de la gestión de gastos de los centros de costo
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de gastos registrados de los centros de costo
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de gastos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenseService.GetExpenseDatatable(sentParameters, search);

            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo gasto
        /// </summary>
        /// <param name="model">Modelo con los datos del nuevo gasto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(ExpenseViewModel model)
        {
            var date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);

            var parseResult = DateTime.TryParse(model.Month, out var month);
            if (!parseResult) return BadRequest("Ocurrió un problema con la información ingresada");

            var lastBalance = await _monthlyBalanceService.GetLastClosedBalance();
            var lastBalanceMonth = new DateTime(lastBalance.Year, lastBalance.Month, 1).AddMonths(1);

            if (date < lastBalanceMonth || month.ToUtcDateTime() < lastBalanceMonth) return BadRequest("No puede generar un gasto de un mes cerrado");

            var expense = new Expense
            {
                Invoice = model.Invoice,
                Amount = model.Amount,
                Code = model.Code,
                Type = model.TypeId,
                Concept = model.Concept,
                Date = date,
                Month = month.ToUtcDateTime(),
                Order = model.Order,
                ReferenceDocument = model.ReferenceDocument,
                DependencyId = model.DependencyId,
                Comment = model.Comment
            };

            if (model.TypeId == ConstantHelpers.Treasury.ExpenseTypes.Expense
                && model.RelatedOrderId.HasValue && model.RelatedOrderId != Guid.Empty)
                expense.RelatedOrderId = model.RelatedOrderId;
            else expense.RelatedOrder = null;

            await _expenseService.InsertExpense(expense);

            return Ok();
        }
        /// <summary>
        /// Retorna la información detallada del gasto seleccionado en su vista de edición
        /// </summary>
        /// <param name="id">Id del gasto</param>
        /// <returns>Vista de edición</returns>
        [HttpGet("editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = (await _expenseService.GetExpensesListById(id))
                .Select(x => new ExpenseViewModel
                {
                    Id = x.Id,
                    Invoice = x.Invoice,
                    Amount = x.Amount,
                    Code = x.Code,
                    Concept = x.Concept,
                    Date = $"",
                    Order = x.Order,
                    TypeId = x.Type,
                    ReferenceDocument = x.ReferenceDocument,
                    Comment = x.Comment
                }).FirstOrDefault();

            return View(model);
        }
        /// <summary>
        /// Método para actualizar los datos del gasto
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados del gasto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ExpenseViewModel model)
        {
            var expense = await _expenseService.GetExpenseById(model.Id);
            var date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);
            var parseResult = DateTime.TryParse(model.Month, out var month);
            if (!parseResult) return BadRequest("Ocurrió un problema con la información ingresada");

            var lastBalance = await _monthlyBalanceService.GetLastClosedBalance();
            var lastBalanceMonth = new DateTime(lastBalance.Year, lastBalance.Month, 1).AddMonths(1);

            if (date < lastBalanceMonth || month.ToUtcDateTime() < lastBalanceMonth) return BadRequest("No puede generar un gasto de un mes cerrado");

            expense.Invoice = model.Invoice;
            expense.Amount = model.Amount;
            expense.Code = model.Code;
            expense.Concept = model.Concept;
            expense.Date = date;
            expense.Month = month.ToUtcDateTime();
            expense.Order = model.Order;
            expense.ReferenceDocument = model.ReferenceDocument;
            expense.DependencyId = model.DependencyId;
            expense.Type = model.TypeId;
            expense.Comment = model.Comment;

            if (model.TypeId == ConstantHelpers.Treasury.ExpenseTypes.Expense
                && model.RelatedOrderId.HasValue && model.RelatedOrderId != Guid.Empty)
                expense.RelatedOrderId = model.RelatedOrderId;
            else expense.RelatedOrder = null;

            await _expenseService.UpdateExpense(expense);

            return Ok();
        }
        /// <summary>
        /// Método para realizar la cancelación del gasto
        /// </summary>
        /// <param name="id">Id del gasto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cancelar")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            await _expenseService.CancelExpense(id);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de ordenes de la dependencia
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <returns>Lista de ordenes</returns>
        [HttpGet("ordenes/get")]
        public async Task<IActionResult> GetDependencyOrders(Guid dependencyId)
        {
            var orders = await _orderService.GetAllByDependency(dependencyId);
            var result = orders
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Title
                }).OrderBy(x => x.text).ToList();
            return Ok(new
            {
                items = result
            });
        }

    }
}
