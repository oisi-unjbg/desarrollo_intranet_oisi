using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportViews
{
    public class EconomicManagementReportViewService : CommonReportsService, IEconomicManagementReportViewService
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public EconomicManagementReportViewService(AkdemicContext context, IDataTablesService dataTablesService)
        {
            _context = context;
            _dataTablesService = dataTablesService;
            SystemUrl = InformationSystems.EconomicManagement.URL;
            SystemName = InformationSystems.EconomicManagement.NAME;
        }

        public IActionResult BudgetBalanceByCostCenters()
        {
            ReportUrl = InformationSystems.EconomicManagement.SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO;

            var model = new BudgetBalanceByCostCentersModel();
            return View("Report/EconomicManagement/ReportViews/SaldoPresupuestalPorCentrosDeCosto", model);
        }

        public async Task<IActionResult> BudgetBalanceByCostCentersChart(string startSearchDate = null, string endSearchDate = null)
        {
            var incomes = _context.Incomes.AsQueryable();

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                incomes = incomes.Where(x => x.Date >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                incomes = incomes.Where(x => x.Date <= endDate);
            }

            var dependencies = await _context.Dependencies
                    .Select(x => new
                    {
                        id = x.Id,
                        code = x.Acronym,
                        name = x.Name,
                        income = incomes.Where(y => y.DependencyId == x.Id).Sum(y => y.Amount),
                        expenses = x.Expenses.Sum(e => e.Amount),
                        provision = x.ExpenditureProvisions.Where(p => p.Status == ConstantHelpers.ExpenditureProvision.Status.PENDING).Sum(p => p.Amount)
                    })
                    .ToListAsync();

            var data = dependencies
                    .Select(x => new
                    {
                        dependency = x.name,
                        balance = x.income - x.expenses,
                        available = x.income - x.expenses - x.provision
                    }).ToList();

            var stackedBar = new List<StackedBarViewModel>
            {
                new StackedBarViewModel
                {
                    Name = "Saldo",
                    Categories = data.Select(x => x.dependency).ToList(),
                    Values = data.Select(x => x.balance).ToList()
                },
                new StackedBarViewModel
                {
                    Name = "Saldo Disponible",
                    Categories = data.Select(x => x.dependency).ToList(),
                    Values = data.Select(x => x.available).ToList()
                }
            };

            var result = new
            {
                categories = data.Select(x => x.dependency).ToList(),
                series = stackedBar
            };

            return Ok(result);
        }

        public async Task<IActionResult> BudgetBalanceByCostCentersData(string startSearchDate = null, string endSearchDate = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            //var concepts = await _context.Concepts.ToListAsync();

            var incomes = _context.Incomes.AsQueryable();

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                incomes = incomes.Where(x => x.Date >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                incomes = incomes.Where(x => x.Date <= endDate);
            }
            var query = _context.Dependencies.AsQueryable();

            var recordsFiltered = await query.CountAsync();


            var dependencies = await _context.Dependencies
                              .Select(x => new
                              {
                                  id = x.Id,
                                  code = x.Acronym,
                                  name = x.Name,
                                  income = incomes.Where(y => y.DependencyId == x.Id).Sum(y => y.Amount),
                                  //income = _context.Payments.Where(p => x.Concepts.Any(c => c.Id == p.EntityId)).Sum(c => c.Total),
                                  expenses = x.Expenses.Sum(e => e.Amount),
                                  provision = x.ExpenditureProvisions.Where(p => p.Status == ConstantHelpers.ExpenditureProvision.Status.PENDING).Sum(p => p.Amount)
                              })
                              .Skip(sentParameters.PagingFirstRecord)
                              .Take(sentParameters.RecordsPerDraw)
                              .ToListAsync();

            var data = dependencies
                .Select(x => new
                {
                    x.id,
                    x.code,
                    dependency = x.name,
                    balance = x.income - x.expenses,
                    available = x.income - x.expenses - x.provision
                }).ToList();

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        public IActionResult IncomeByCostCenters()
        {
            ReportUrl = InformationSystems.EconomicManagement.INGRESO_POR_CENTROS_DE_COSTO;

            var model = new IncomeByCostCentersModel();
            return View("Report/EconomicManagement/ReportViews/IngresoPorCentrosDeCosto", model);
        }

        public async Task<IActionResult> IncomeByCostCentersChart(string startSearchDate = null, string endSearchDate = null)
        {
            var incomes = _context.Incomes.AsQueryable();

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                incomes = incomes.Where(x => x.Date >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                incomes = incomes.Where(x => x.Date <= endDate);
            }

            var data = await _context.Dependencies
                .Select(x => new
                {
                    dependency = x.Name,
                    totalAmount = incomes.Where(y => y.DependencyId == x.Id).Sum(y => y.Amount)
                }).ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.dependency).ToList(),
                data = data.Select(x => x.totalAmount).ToList()
            };

            return Ok(result);
        }

        public async Task<IActionResult> IncomeByCostCentersData(string startSearchDate = null, string endSearchDate = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var incomes = _context.Incomes.AsQueryable();

            if (!string.IsNullOrEmpty(startSearchDate))
            {
                var startDate = ConvertHelpers.DatepickerToUtcDateTime(startSearchDate);
                incomes = incomes.Where(x => x.Date >= startDate);
            }

            if (!string.IsNullOrEmpty(endSearchDate))
            {
                var endDate = ConvertHelpers.DatepickerToUtcDateTime(endSearchDate);
                incomes = incomes.Where(x => x.Date <= endDate);
            }
            var query = _context.Dependencies.AsQueryable();

            var recordsFiltered = await query.CountAsync();

            var data = await _context.Dependencies
                .Select(x => new
                {
                    id = x.Id,
                    account = x.Acronym,
                    name = x.Name,
                    totalAmount = incomes.Where(y => y.DependencyId == x.Id).Sum(y => y.Amount)
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            var recordsTotal = data.Count;

            var result =  new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }        
    }
}