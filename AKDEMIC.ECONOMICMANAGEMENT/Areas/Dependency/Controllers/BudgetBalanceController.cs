using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.ViewModels.BudgetBalanceViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/saldo-presupuestal")]
    public class BudgetBalanceController : BaseController
    {
        private readonly IExpenseService _expenseService;
        private readonly IExpenditureProvisionService _expenditureProvisionService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly ICashierDependencyService _cashierDependencyService;
        private readonly IExpenseOutputService _expenseOutputService;
        private readonly IDependencyService _dependencyService;
        private readonly IIncomeService _incomeService;
        private readonly IBalanceTransferService _balanceTransferService;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;

        public BudgetBalanceController(UserManager<ApplicationUser> userManager,
            IDependencyService dependencyService,
            IExpenseService expenseService, IIncomeService incomeService,
            IExpenseOutputService expenseOutputService, IBalanceTransferService balanceTransferService,
            IExpenditureProvisionService expenditureProvisionService,
            IUserDependencyService userDependencyService,
            ICashierDependencyService cashierDependencyService,
            IConverter dinkConverter, IViewRenderService viewRenderService) : base(userManager)
        {
            _expenseService = expenseService;
            _expenditureProvisionService = expenditureProvisionService;
            _userDependencyService = userDependencyService;
            _cashierDependencyService = cashierDependencyService;
            _expenseOutputService = expenseOutputService;
            _dependencyService = dependencyService;
            _incomeService = incomeService;
            _balanceTransferService = balanceTransferService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
        }
        /// <summary>
        /// Vista del reporte de saldo presupuestal por dependencia
        /// </summary>
        /// <returns>Vista inicial del reporte</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna el reporte del saldo presupuestal de la dependencia indicada en forma de lista de ingresos y gastos
        /// </summary>
        /// <param name="id">Id de la dependencia</param>
        /// <returns>Objeto con listado de ingresos y gastos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var incomes = (await _incomeService.GetAllByDependency(id))
              .Select(x => new
              {
                  orderDate = x.Date,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = x.Invoice,
                  document = "",
                  order = "",
                  concept = x.Description,
                  month = "",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = x.Amount,
                  expense = 0.00M
              }).ToList();

            var transfers = await _balanceTransferService.GetAllBalanceTransfers();

            var intransfers = transfers
                .Where(x => x.ToDependencyId == id && !x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (De: {x.FromDependency.Name})",
                    month = $"",
                    transfer = x.Amount,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M
                })
                .ToList();

            var outtransfers = transfers
                .Where(x => x.FromDependencyId == id && !x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (A: {x.ToDependency.Name})",
                    month = $"",
                    transfer = x.Amount * -1.0M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M
                })
                .ToList();

            var cuttransfers = transfers
                .Where(x => x.FromDependencyId == id && x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    month = $"{x.Date:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = x.Amount,
                    expense = x.Amount
                })
                .ToList();

            var expenses = (await _expenseService.GetExpensesList(id))
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = x.Invoice,
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    month = $"{x.Date:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                })
                .ToList();

            var provision = (await _expenditureProvisionService.GetExpenditureProvisionList(id, ConstantHelpers.ExpenditureProvision.Status.PENDING))
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Concept,
                    month = "",
                    transfer = 0.00M,
                    provision = x.Amount,
                    income = 0.00M,
                    expense = 0.00M
                }).ToList();

            var expenseOutputs = (await _expenseOutputService.GetExpenseOutputReportList(id))
                .Select(x => new {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Description,
                    month = "",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                }).ToList();

            var data = incomes;
            data.AddRange(expenses);
            data.AddRange(provision);
            data.AddRange(expenseOutputs);
            data.AddRange(intransfers);
            data.AddRange(outtransfers);
            data.AddRange(cuttransfers);

            var pagedList = data.OrderBy(x => x.orderDate).ToList();
            var filterRecords = pagedList.Count;
            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de dependencias disponibles para el usuario
        /// </summary>
        /// <returns>Objeto con lista de dependencias</returns>
        [HttpGet("dependencias/get")]
        public async Task<IActionResult> GetDependencies()
        {
            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.INCOMES))
            {
                var alldependencies = await _dependencyService.GetAllAsSelect2ClientSide();
                var result1 = new
                {
                    items = alldependencies
                };
                return Ok(result1);
            }

            var userId = _userManager.GetUserId(User);

            var dependencies = (await _userDependencyService.GetDependeciesByUserIdList(userId))
                .Select(x => new
                {
                    id = x.DependencyId,
                    text = x.Dependency.Name
                }).Distinct().ToList();

            var cashierDependencies = (await _cashierDependencyService.GetCashierDependenciesByUserId(userId))
                .Select(x => new
                {
                    id = x.DependencyId,
                    text = x.Dependency.Name
                }).Distinct().ToList();

            dependencies.AddRange(cashierDependencies);

            var result = new
            {
                items = dependencies.Distinct().ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Genera el reporte de saldo presupuestal en formato PDF de la dependencia indicada
        /// </summary>
        /// <param name="id">Id de la dependencia</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> PdfReport(Guid id)
        {
            var dependency = await _dependencyService.Get(id);

            var incomes = (await _incomeService.GetAllByDependency(id))
              .Select(x => new
              {
                  orderDate = x.Date,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = x.Invoice,
                  document = "",
                  order = "",
                  concept = x.Description,
                  unit = dependency.Name,
                  month = "",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = x.Amount,
                  expense = 0.00M
              }).ToList();

            var transfers = await _balanceTransferService.GetAllBalanceTransfers();

            var intransfers = transfers
                .Where(x => x.ToDependencyId == id)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (De: {x.FromDependency.Name})",
                    unit = x.ToDependency.Name,
                    month = $"",
                    transfer = x.Amount,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M
                })
                .ToList();

            var outtransfers = transfers
                .Where(x => x.FromDependencyId == id)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (A: {x.ToDependency.Name})",
                    unit = x.FromDependency.Name,
                    month = $"",
                    transfer = x.Amount * 1.0M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M
                })
                .ToList();

            var expenses = (await _expenseService.GetAllExpenses())
                .Where(x => x.DependencyId == id)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = x.Invoice,
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependency.Name,
                    month = $"{x.Date:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                })
                .ToList();
            
            var provision = (await _expenditureProvisionService.GetAllExpenditureProvisions())
                .Where(x => x.DependencyId == id && x.Status == CORE.Helpers.ConstantHelpers.ExpenditureProvision.Status.PENDING)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Concept,
                    unit = dependency.Name,
                    month = "",
                    transfer = 0.00M,
                    provision = x.Amount,
                    income = 0.00M,
                    expense = 0.00M
                }).ToList();

            var expenseOutputs = (await _expenseOutputService.GetAllExpenseOutputs())
                .Where(x => x.DependencyId == id)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Description,
                    unit = dependency.Name,
                    month = "",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                }).ToList();

            var data = incomes;
            data.AddRange(expenses);
            data.AddRange(provision);
            data.AddRange(expenseOutputs);
            data.AddRange(intransfers);
            data.AddRange(outtransfers);

            var totalAmount = 0.00M;
            var availableAmount = 0.00M;

            var details = data
                .OrderBy(x => x.orderDate)
                .Select(x =>
                {
                    totalAmount = totalAmount + x.income - x.expense + x.transfer;
                    availableAmount = totalAmount + x.income - x.expense + x.transfer - x.provision;

                    return new DetailViewModel
                    {
                        Date = x.date,
                        Siaf = x.siaf,
                        Invoice = x.invoice,
                        Document = x.document,
                        Order = x.order,
                        Concept = x.concept,
                        Month = x.month,
                        Unit = x.unit,
                        Transfer = x.transfer,
                        Provision = x.provision,
                        Income = x.income,
                        Expense = x.expense,
                        TotalAmount = totalAmount,
                        AvailableAmount = availableAmount
                    };
                })
                .ToList();

            //return View(details);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 25, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte Saldo Presupuestal"
            };

            //return View();

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Dependency/Views/BudgetBalance/PdfReport.cshtml", details);
            //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/educationalratesummary.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                //WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            var filename = $"{globalSettings.DocumentTitle}.pdf";

            //HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", filename);
        }
    }
}
