using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.REPOSITORY.Data;
using Bogus.DataSets;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Treasury")]
    [Route("tesoreria/saldo-mensual")]
    public class MonthlyBalanceController : BaseController
    {
        private readonly AkdemicContext _context;

        public MonthlyBalanceController(AkdemicContext context)
        {
            _context = context;
        }
        /// <summary>
        /// Retorna la lista de meses del año actual indicando si ya estan cerrados o no
        /// </summary>
        /// <returns>Objeto con lista de meses</returns>
        [HttpGet("meses/get")]
        public async Task<IActionResult> GetMonths()
        {
            var activeMonths = await _context.MonthlyBalances
                .Where(x => x.Year == DateTime.UtcNow.Year)
                .ToListAsync();

            var currentMonth = activeMonths.Any(y => !y.WasClosed) ? activeMonths.Where(x => !x.WasClosed).OrderBy(x => x.Month).Select(x => x.Month).FirstOrDefault()
                : ConstantHelpers.MONTHS.VALUES.Where(x => !activeMonths.Any(y => y.Month == x.Key)).Select(x => x.Key).FirstOrDefault();

            var result = ConstantHelpers.MONTHS.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value.ToUpper() + (activeMonths.Any(y => y.Month == x.Key && y.WasClosed) ? " - C" : ""),
                    closed = activeMonths.Any(y => y.Month == x.Key && y.WasClosed),
                    current = currentMonth == x.Key
                }).ToList();

            return Ok(new { items = result });
        }
        /// <summary>
        /// Método para reabrir un mes previamente cerrado
        /// </summary>
        /// <param name="month">Número del mes</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("reabrir")]
        public async Task<IActionResult> ReopenMonth(byte month)
        {
            var currentMonth = new DateTime(DateTime.UtcNow.Year, month, 1).ToUtcDateTime();

            //reabrir meses entre ambos
            var prevBalances = await _context.Expenses
                .Where(x => x.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance && currentMonth.Date < x.Month.Date && x.Date.Date <= DateTime.Today)
                .ToListAsync();

            _context.Expenses.RemoveRange(prevBalances);

            var monthlyBalances = await _context.MonthlyBalances
                .Where(x => x.Year == DateTime.UtcNow.Year && month <= x.Month)
                .ToListAsync();

            foreach (var item in monthlyBalances)
            {
                item.WasClosed = false;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }
        /// <summary>
        /// Método para cerrar un mes, se calculan los saldos por dependencia para el mes siguiente al cerrado
        /// </summary>
        /// <param name="month">Número de mes</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cerrar")]
        public async Task<IActionResult> CloseMonth(byte month)
        {
            var lastClosedMonth = await _context.MonthlyBalances
              .Where(x => x.WasClosed)
              .OrderByDescending(x => x.Year)
              .ThenByDescending(x => x.Month)
              .FirstOrDefaultAsync();

            if (lastClosedMonth != null)
            {
                var lastmonth = DateTime.Parse($"{lastClosedMonth.Month.ToString().PadLeft(2, '0')}/{lastClosedMonth.Year}");
                var nextmonth = lastmonth.AddMonths(1);
                if (nextmonth.Month != month || nextmonth.Year != DateTime.UtcNow.Year) return BadRequest("Debe cerrar el mes anterior primero");
            }

            var monthlybalance = await _context.MonthlyBalances.FirstOrDefaultAsync(x => x.Month == month && x.Year == DateTime.UtcNow.Year);
            if (monthlybalance == null)
            {
                monthlybalance = new MonthlyBalance
                {
                    Year = DateTime.UtcNow.Year,
                    Month = month,
                    WasClosed = true
                };
                await _context.MonthlyBalances.AddAsync(monthlybalance);
            }
            else
            {
                if (monthlybalance.WasClosed) return BadRequest("El mes seleccionado ya fue cerrado");
                monthlybalance.WasClosed = true;
            }

            var dependencies = await _context.Dependencies.ToListAsync();

            var qryIncomes = _context.Incomes.AsNoTracking();
            var qryTransfers = _context.BalanceTransfers.AsNoTracking();
            var qryExpenses = _context.Expenses.AsNoTracking();
            var qryExpenseOutputs = _context.ExpenseOutputs.AsNoTracking();
            var qryExpenditureProvisions = _context.ExpenditureProvisions.AsNoTracking();

            var firstDayOfMonth = new DateTime(DateTime.UtcNow.Year, month, 1).ToUtcDateTime();
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddTicks(-1);

            var incomes = await qryIncomes.Where(x => firstDayOfMonth <= x.Date && x.Date <= lastDayOfMonth).ToListAsync();
            var transfers = await qryTransfers.Where(x => firstDayOfMonth <= x.Date && x.Date <= lastDayOfMonth).ToListAsync();
            var expenses = await qryExpenses.Where(x => firstDayOfMonth <= x.Date && x.Date <= lastDayOfMonth).ToListAsync();
            var expenseOutputs = await qryExpenseOutputs.Where(x => firstDayOfMonth <= x.CreatedAt && x.CreatedAt <= lastDayOfMonth).ToListAsync();
            var expenditureProvisions = await qryExpenditureProvisions
                //.Where(x => firstDayOfMonth <= x.Date && x.Date <= lastDayOfMonth)
                .ToListAsync();

            var data = dependencies
                .Select(x => new
                {
                    id = x.Id,
                    prevbalance = expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance).Sum(e => e.Amount),

                    //cta. ingresos ingresos y gastos
                    income = incomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME).Sum(c => c.Amount),
                    devolutions = expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution).Sum(e => e.Amount)
                        + transfers.Where(y => y.FromDependencyId == x.Id && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Outcome).Sum(y => y.Amount),

                    //cta. egresos ingresos y gastos
                    canceled = expenses.Where(e => e.DependencyId == x.Id && e.IsCanceled).Sum(e => e.Amount)
                        + expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment).Sum(e => e.Amount)
                        + transfers.Where(y => y.ToDependencyId == x.Id && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Income).Sum(y => y.Amount),
                    expenses = expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense).Sum(e => e.Amount)
                        + expenseOutputs.Where(e => e.DependencyId == x.Id).Sum(e => e.Amount),

                    transfers = transfers.Where(y => y.ToDependencyId == x.Id && !y.IsCutTransfer).Sum(y => y.Amount) - transfers.Where(y => y.FromDependencyId == x.Id && !y.IsCutTransfer).Sum(y => y.Amount),
                    provision = expenditureProvisions.Where(p => p.DependencyId == x.Id && p.Status == ConstantHelpers.ExpenditureProvision.Status.PENDING).Sum(p => p.Amount)
                }).ToList();

            var processedData = data
                .Select(x => new
                {
                    x.id,

                    x.prevbalance,
                    x.income,
                    x.devolutions,

                    x.canceled,
                    x.expenses,

                    x.transfers,
                    x.provision,
                    balance = x.prevbalance + x.income - x.devolutions + x.canceled - x.expenses + x.transfers,
                    available = x.prevbalance + x.income - x.devolutions + x.canceled - x.expenses + x.transfers - x.provision
                }).ToList();

            var balanceExpenses = new List<Expense>();

            foreach (var item in processedData)
            {
                balanceExpenses.Add(new Expense
                {
                    Invoice = "",
                    Amount = item.available,
                    Code = "",
                    Type = ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance,
                    Concept = $"SALDO ANTERIOR {ConstantHelpers.MONTHS.VALUES[firstDayOfMonth.Month].ToUpper()} {DateTime.UtcNow.Year}",
                    Date = DateTime.UtcNow,
                    Month = firstDayOfMonth.AddMonths(1),
                    Order = "",
                    ReferenceDocument = "",
                    DependencyId = item.id
                });
            }

            await _context.Expenses.AddRangeAsync(balanceExpenses);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
