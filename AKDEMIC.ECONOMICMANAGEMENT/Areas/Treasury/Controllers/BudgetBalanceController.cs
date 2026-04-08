using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BudgetBalanceViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT)]
    [Area("Treasury")]
    [Route("tesoreria/saldo-presupuestal")]
    public class BudgetBalanceController : BaseController
    {
        private readonly IConceptService _conceptService;
        private readonly IConfigurationService _configurationService;
        private readonly IPaymentService _paymentService;
        private readonly IExpenseService _expenseService;
        private readonly IDependencyService _dependencyService;
        private readonly IIncomeService _incomeService;
        private readonly IBalanceTransferService _balanceTransferService;
        private readonly IExpenditureProvisionService _expenditureProvisionService;
        private readonly IExpenseOutputService _expenseOutputService;
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IUserCurrentAccountService _userCurrentAccountService;

        public BudgetBalanceController(UserManager<ApplicationUser> userManager,
            IConceptService conceptService, IBalanceTransferService balanceTransferService, IExpenseOutputService expenseOutputService,
            IPaymentService paymentService, IIncomeService incomeService, IExpenseService expenseService,
            IDependencyService dependencyService, IExpenditureProvisionService expenditureProvisionService,
            IWebHostEnvironment hostingEnvironment, IConverter dinkConverter, IViewRenderService viewRenderService, IUserCurrentAccountService userCurrentAccountService,
            IConfigurationService configurationService) : base(userManager)
        {
            _conceptService = conceptService;
            _paymentService = paymentService;
            _dependencyService = dependencyService;
            _incomeService = incomeService;
            _balanceTransferService = balanceTransferService;
            _expenseService = expenseService;
            _expenditureProvisionService = expenditureProvisionService;
            _expenseOutputService = expenseOutputService;

            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _userCurrentAccountService = userCurrentAccountService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista principal del reporte de saldo presupuestal para tesorero
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var model = new IndexViewModel();

            if (User.IsInRole(ConstantHelpers.ROLES.INCOMES))
            {
                var userId = _userManager.GetUserId(User);
                var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);

                model.IncomeCurrentAccount = accounts.Where(x => !x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
                model.OutcomeCurrentAccount = accounts.Where(x => x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
            }

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de ingresos, egresados y transferencias en el mes indicado
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="month">Mes indicado</param>
        /// <returns>Objeto con la lista de movimientos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? dependencyId, string month)
        {
            var date = (DateTime?)null;

            if (!string.IsNullOrEmpty(month))
            {
                var result = DateTime.TryParse(month, out var monthDatetime);
                if (!result) return BadRequest("Formato de mes incorrecto");

                date = monthDatetime;
            }

            var data = await _dependencyService.GetBudgetBalanceReport(dependencyId, date, User);
            return Ok(data);
        }
        /// <summary>
        /// Genera el reporte del saldo presupuestal en formato PDF con el detalle de movimientos realizados en el mes
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="month">Mes a filtrar</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> BudgetPdfReport(Guid? dependencyId, string month)
        {
            var dependencies = await _dependencyService.GetAllWithData();

            if (dependencyId.HasValue && dependencyId != Guid.Empty)
                dependencies = dependencies.Where(x => x.Id == dependencyId).ToList();

            var incomes = await _incomeService.GetAllIncomes();
            var transfers = await _balanceTransferService.GetAllBalanceTransfers();

            var model = new BudgetReportViewModel();
            var outcomeAccountIncomes = new List<Income>();

            if (User.IsInRole(ConstantHelpers.ROLES.INCOMES))
            {
                var userId = _userManager.GetUserId(User);
                var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);
                var incomesAccount = accounts.Any(x => !x.IsExpenseAccount) ? accounts.FirstOrDefault(x => !x.IsExpenseAccount).CurrentAccountId : (Guid?)null;
                var outcomesAccount = accounts.Any(x => x.IsExpenseAccount) ? accounts.FirstOrDefault(x => x.IsExpenseAccount).CurrentAccountId : (Guid?)null;

                outcomeAccountIncomes = incomes.Where(x => x.CurrentAccountId.HasValue && x.CurrentAccountId == outcomesAccount).ToList();
                incomes = incomes.Where(x => x.CurrentAccountId.HasValue && x.CurrentAccountId == incomesAccount).ToList();

                model.IncomeCurrentAccount = accounts.Where(x => !x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
                model.OutcomeCurrentAccount = accounts.Where(x => x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
            }

            var firstDayOfMonth = (DateTime?)null;
            var lastDayOfMonth = (DateTime?)null;
            var dateString = "---";

            if (!string.IsNullOrEmpty(month))
            {
                var result = DateTime.TryParse(month, out var monthDatetime);
                firstDayOfMonth = new DateTime(monthDatetime.Year, monthDatetime.Month, 1).ToUtcDateTime();
                lastDayOfMonth = firstDayOfMonth.Value.AddMonths(1).AddTicks(-1);

                dateString = $"{ConstantHelpers.MONTHS.VALUES[firstDayOfMonth.Value.Date.Month]} de {firstDayOfMonth.Value.Date.Year}";
            }

            var data = dependencies
                .Select(x => new
                {
                    id = x.Id,
                    code = x.Acronym,
                    name = x.Name,

                    prevbalance = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount)
                        : x.Expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance).Sum(e => e.Amount),

                    income = !string.IsNullOrEmpty(month)
                        ? incomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME && firstDayOfMonth <= p.Date && p.Date <= lastDayOfMonth).Sum(c => c.Amount)
                        : incomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME).Sum(c => c.Amount),
                    devolutions = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount)
                             + transfers.Where(y => y.FromDependencyId == x.Id && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Outcome).Sum(y => y.Amount)
                        : x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution).Sum(e => e.Amount)
                            + transfers.Where(y => y.FromDependencyId == x.Id && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Outcome).Sum(y => y.Amount),


                    canceled = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => (e.IsCanceled || e.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment) && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount)
                            + transfers.Where(y => y.ToDependencyId == x.Id && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Income).Sum(y => y.Amount)
                            + outcomeAccountIncomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME && firstDayOfMonth <= p.Date && p.Date <= lastDayOfMonth).Sum(c => c.Amount)
                        : x.Expenses.Where(e => e.IsCanceled || e.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment).Sum(e => e.Amount)
                            + transfers.Where(y => y.ToDependencyId == x.Id && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Income).Sum(y => y.Amount)
                            + outcomeAccountIncomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME).Sum(c => c.Amount),
                    expenses = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount) + x.ExpenseOutputs.Where(e => firstDayOfMonth <= e.CreatedAt && e.CreatedAt <= lastDayOfMonth).Sum(e => e.Amount)
                        : x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense).Sum(e => e.Amount) + x.ExpenseOutputs.Sum(e => e.Amount),


                    transfers = !string.IsNullOrEmpty(month)
                        ? transfers.Where(y => y.ToDependencyId == x.Id && !y.IsCutTransfer && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth).Sum(y => y.Amount) - transfers.Where(y => y.FromDependencyId == x.Id && !y.IsCutTransfer && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth).Sum(y => y.Amount)
                        : transfers.Where(y => y.ToDependencyId == x.Id && !y.IsCutTransfer).Sum(y => y.Amount) - transfers.Where(y => y.FromDependencyId == x.Id && !y.IsCutTransfer).Sum(y => y.Amount),
                    provision = x.ExpenditureProvisions.Where(p => p.Status == CORE.Helpers.ConstantHelpers.ExpenditureProvision.Status.PENDING).Sum(p => p.Amount)
                }).ToList();

            var cutDependency = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.CUT_DEPENDENCY);
            var cutDependencyId = (Guid?)null;
            if (!string.IsNullOrEmpty(cutDependency)) cutDependencyId = Guid.Parse(cutDependency);

            data = data.Where(x => x.income > 0 || x.id == cutDependencyId).ToList();

            var details = data
                .Select(x => new BudgetDetailViewModel
                {
                    Dependency = x.name,

                    PrevBalance = x.prevbalance,

                    Income = x.income,
                    Devolution = x.devolutions,

                    Canceled = x.canceled,
                    Expense = x.expenses,

                    Transfer = x.transfers,
                    Provision = x.provision,

                    TotalAmount = x.prevbalance + x.income - x.devolutions + x.canceled - x.expenses + x.transfers,
                    AvailableAmount = x.prevbalance + x.income - x.devolutions + x.canceled - x.expenses + x.transfers - x.provision
                }).ToList();

            model.Date = dateString;
            model.Details = details;
            model.TotalIncome = details.Sum(x => x.Income);
            model.TotalDevolution = details.Sum(x => x.Devolution);
            model.TotalCanceled = details.Sum(x => x.Canceled);
            model.TotalExpense = details.Sum(x => x.Expense);
            model.TotalTransfer = details.Sum(x => x.Transfer);
            model.TotalProvision = details.Sum(x => x.Provision);
            model.TotalAmount = details.Sum(x => x.TotalAmount);
            model.TotalAvailableAmount = details.Sum(x => x.AvailableAmount);
            model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte por centro de costos"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Treasury/Views/BudgetBalance/BudgetPdfReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", filename);
        }
        /// <summary>
        /// Genera el reporte del saldo presupuestal en formato eXCEL con el detalle de movimientos realizados en el mes
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="month">Mes a filtrar</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> BudgetExcelReport(Guid? dependencyId, string month)
        {
            #region Data
            var dependencies = await _dependencyService.GetAllWithData();

            if (dependencyId.HasValue && dependencyId != Guid.Empty)
                dependencies = dependencies.Where(x => x.Id == dependencyId).ToList();

            var incomes = await _incomeService.GetAllIncomes();
            var transfers = await _balanceTransferService.GetAllBalanceTransfers();

            var incomeCurrentAccount = "";
            var outcomeCurrentAccount = "";
            var outcomeAccountIncomes = new List<Income>();

            if (User.IsInRole(ConstantHelpers.ROLES.INCOMES))
            {
                var userId = _userManager.GetUserId(User);
                var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);
                var incomesAccount = accounts.Any(x => !x.IsExpenseAccount) ? accounts.FirstOrDefault(x => !x.IsExpenseAccount).CurrentAccountId : (Guid?)null;
                var outcomesAccount = accounts.Any(x => x.IsExpenseAccount) ? accounts.FirstOrDefault(x => x.IsExpenseAccount).CurrentAccountId : (Guid?)null;

                outcomeAccountIncomes = incomes.Where(x => x.CurrentAccountId.HasValue && x.CurrentAccountId == outcomesAccount).ToList();
                incomes = incomes.Where(x => x.CurrentAccountId.HasValue && x.CurrentAccountId == incomesAccount).ToList();

                incomeCurrentAccount = accounts.Where(x => !x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
                outcomeCurrentAccount = accounts.Where(x => x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();

            }

            var firstDayOfMonth = (DateTime?)null;
            var lastDayOfMonth = (DateTime?)null;

            var dateString = "---";
            if (!string.IsNullOrEmpty(month))
            {
                var result = DateTime.TryParse(month, out var monthDatetime);
                firstDayOfMonth = new DateTime(monthDatetime.Year, monthDatetime.Month, 1).ToUtcDateTime();
                lastDayOfMonth = firstDayOfMonth.Value.AddMonths(1).AddTicks(-1);

                dateString = $"{ConstantHelpers.MONTHS.VALUES[firstDayOfMonth.Value.Date.Month]} de {firstDayOfMonth.Value.Date.Year}".ToUpper();
            }

            var data = dependencies
                .Select(x => new
                {
                    id = x.Id,
                    code = x.Acronym,
                    name = x.Name,

                    prevbalance = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount)
                        : x.Expenses.Where(e => e.DependencyId == x.Id && !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance).Sum(e => e.Amount),

                    income = !string.IsNullOrEmpty(month)
                        ? incomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME && firstDayOfMonth <= p.Date && p.Date <= lastDayOfMonth).Sum(c => c.Amount)
                        : incomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME).Sum(c => c.Amount),
                    devolutions = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount)
                            + transfers.Where(y => y.FromDependencyId == x.Id && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Outcome).Sum(y => y.Amount)
                        : x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution).Sum(e => e.Amount)
                             + transfers.Where(y => y.FromDependencyId == x.Id && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Outcome).Sum(y => y.Amount),


                    canceled = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => (e.IsCanceled || e.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment) && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount)
                            + transfers.Where(y => y.ToDependencyId == x.Id && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Income).Sum(y => y.Amount)
                            + outcomeAccountIncomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME && firstDayOfMonth <= p.Date && p.Date <= lastDayOfMonth).Sum(c => c.Amount)
                        : x.Expenses.Where(e => e.IsCanceled || e.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment).Sum(e => e.Amount)
                            + transfers.Where(y => y.ToDependencyId == x.Id && y.IsCutTransfer && y.CutType == ConstantHelpers.Treasury.CutType.Income).Sum(y => y.Amount)
                            + outcomeAccountIncomes.Where(p => p.DependencyId == x.Id && p.Type == ConstantHelpers.Treasury.Income.Type.INCOME).Sum(c => c.Amount),
                    expenses = !string.IsNullOrEmpty(month)
                        ? x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense && firstDayOfMonth <= e.Date && e.Date <= lastDayOfMonth).Sum(e => e.Amount) + x.ExpenseOutputs.Where(e => firstDayOfMonth <= e.CreatedAt && e.CreatedAt <= lastDayOfMonth).Sum(e => e.Amount)
                        : x.Expenses.Where(e => !e.IsCanceled && e.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense).Sum(e => e.Amount) + x.ExpenseOutputs.Sum(e => e.Amount),


                    transfers = !string.IsNullOrEmpty(month)
                        ? transfers.Where(y => y.ToDependencyId == x.Id && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth && !y.IsCutTransfer).Sum(y => y.Amount) - transfers.Where(y => y.FromDependencyId == x.Id && firstDayOfMonth <= y.Date && y.Date <= lastDayOfMonth && !y.IsCutTransfer).Sum(y => y.Amount)
                        : transfers.Where(y => y.ToDependencyId == x.Id && !y.IsCutTransfer).Sum(y => y.Amount) - transfers.Where(y => y.FromDependencyId == x.Id && !y.IsCutTransfer).Sum(y => y.Amount),
                    provision = x.ExpenditureProvisions.Where(p => p.Status == CORE.Helpers.ConstantHelpers.ExpenditureProvision.Status.PENDING).Sum(p => p.Amount)
                }).ToList();

            var cutDependency = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.CUT_DEPENDENCY);
            var cutDependencyId = (Guid?)null;
            if (!string.IsNullOrEmpty(cutDependency)) cutDependencyId = Guid.Parse(cutDependency);

            data = data.Where(x => x.income > 0 || x.id == cutDependencyId).ToList();

            var resultData = data
                .Select(x => new string[]
                {
                    x.name, //Centro de Costo
                    x.prevbalance.ToString(), //Saldo Inicial

                    x.income.ToString(),//Movimiento Debe
                    x.devolutions.ToString(), //Devoluciones
                    
                    x.canceled.ToString(), //Anulacion extornos
                    x.expenses.ToString(), //Movimiento Haber

                    x.transfers >= 0 ? x.transfers.ToString() : "0.00" , //Transferencias Positivo Debe
                    x.transfers < 0 ? (x.transfers * -1).ToString() : "0.00" , //Transferencias Negativo Haber

                    x.provision.ToString(), //Provision de Gasto

                    (x.prevbalance + x.income - x.devolutions + x.canceled - x.expenses + x.transfers).ToString(), //Saldo
                    (x.prevbalance + x.income - x.devolutions + x.canceled - x.expenses + x.transfers - x.provision).ToString() //Disponible
                }).ToArray();

            #endregion

            var logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            string fileName = $"Reporte por Centro de Costos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add("Reporte");
                var ws = wb.Worksheet("Reporte");

                #region Header
                ws.Row(1).InsertRowsAbove(8);
                //if (!string.IsNullOrEmpty(logo))
                //{
                //    //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(logo));
                //    using (var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(logo)))
                //    {
                //        ws.AddPicture(memoryStream).MoveTo(ws.Cell("B1")).WithSize(65, 70);
                //    }
                //}

                ws.Cell("B2").Value = CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Range("B2:D2").Merge();
                ws.Cell("B2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("B2").Style.Font.FontColor = XLColor.FromArgb(0, 32, 96);


                ws.Cell("B3").Value = "DIRECCIÓN GENERAL DE ADMINISTRACIÓN";
                ws.Range("B3:D3").Merge();
                ws.Cell("B3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("B3").Style.Font.FontColor = XLColor.FromArgb(0, 32, 96);

                ws.Cell("B4").Value = "OFICINA DE TESORERÍA";
                ws.Range("B4:D4").Merge();
                ws.Cell("B4").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("B4").Style.Font.FontColor = XLColor.FromArgb(0, 32, 96);

                ws.Range($"B2:B4").Style.Font.Bold = true;
                ws.Range($"B2:B4").Style.Font.FontName = "Arial Narrow";
                ws.Range($"B2:B4").Style.Font.FontSize = 9;

                ws.Cell("E5").Value = "MOVIMIENTOS POR CENTRO DE COSTO";
                ws.Range("E5:G5").Merge();
                ws.Cell("E5").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("E5").Style.Font.FontName = "Arial";
                ws.Cell("E5").Style.Font.FontSize = 10;

                ws.Cell("E6").Value = "RECURSOS DIRECTAMENTE RECAUDADOS";
                ws.Range("E6:G6").Merge();
                ws.Cell("E6").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("E6").Style.Font.FontName = "Arial";
                ws.Cell("E6").Style.Font.FontSize = 10;

                ws.Cell("E7").Value = $"'{dateString}";
                ws.Range("E7:G7").Merge();
                ws.Cell("E7").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("E7").Style.Font.FontName = "Arial";
                ws.Cell("E7").Style.Font.FontSize = 10;


                ws.Range($"E5:G7").Style.Font.Bold = true;

                ws.Cell("J3").Value = "FOLIO:";
                ws.Cell("J3").Style.Font.Bold = true;
                ws.Cell("J3").Style.Font.FontName = "Arial";
                ws.Cell("J3").Style.Font.FontSize = 8;

                ws.Cell("K3").Value = "001";
                ws.Cell("K3").Style.Font.Bold = true;
                ws.Cell("K3").Style.Font.FontName = "Arial Narrow";
                ws.Cell("K3").Style.Font.FontSize = 10;

                ws.Cell("J4").Value = "Cta. Cte.";
                ws.Cell("J4").Style.Font.Bold = true;
                ws.Cell("J4").Style.Font.FontName = "Arial Narrow";
                ws.Cell("J4").Style.Font.FontSize = 8;

                ws.Cell("K4").Value = incomeCurrentAccount;
                ws.Cell("K4").Style.Font.Bold = true;
                ws.Cell("K4").Style.Font.FontName = "Arial Narrow";
                ws.Cell("K4").Style.Font.FontSize = 8;

                ws.Cell("J5").Value = "Cta. Cte.";
                ws.Cell("J5").Style.Font.Bold = true;
                ws.Cell("J5").Style.Font.FontName = "Arial Narrow";
                ws.Cell("J5").Style.Font.FontSize = 8;

                ws.Cell("K5").Value = outcomeCurrentAccount;
                ws.Cell("K5").Style.Font.Bold = true;
                ws.Cell("K5").Style.Font.FontName = "Arial Narrow";
                ws.Cell("K5").Style.Font.FontSize = 8;

                //var monthString = !string.IsNullOrEmpty(month) ? ConstantHelpers.MONTHS.VALUES[monthDatetime.Month] : ConstantHelpers.MONTHS.VALUES[DateTime.Today.Month];

                //ws.Cell("J6").Value = $"MES: {monthString.ToUpper()}";
                //ws.Cell("J6").Style.Font.Bold = true;
                //ws.Cell("J6").Style.Font.FontName = "Arial";
                //ws.Cell("J6").Style.Font.FontSize = 10;
                //ws.Cell("J6").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                //var year = !string.IsNullOrEmpty(month) ? monthDatetime.Year : DateTime.Today.Year;
                //ws.Cell("K6").Value = $"AÑO: {year}";
                //ws.Cell("K6").Style.Font.Bold = true;
                //ws.Cell("K6").Style.Font.FontName = "Arial";
                //ws.Cell("K6").Style.Font.FontSize = 10;
                //ws.Cell("K6").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                ws.Range("A1:M8").Style.Fill.BackgroundColor = XLColor.White;
                #endregion

                #region ReportHeader
                //var reportHeader = ws.Range("B1:L4");
                //reportHeader.Merge();
                //reportHeader.Value = CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper();
                //reportHeader.Style.Font.FontName = "Arial Narrow";
                //reportHeader.Style.Font.Bold = true;
                //reportHeader.Style.Font.FontSize = 14;
                //reportHeader.Style.Alignment.Indent = 10;
                //reportHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                //reportHeader.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                //reportHeader.Style.Fill.BackgroundColor = XLColor.White;
                //reportHeader.Style.Border.OutsideBorder = XLBorderStyleValues.None;

                ////if (!string.IsNullOrEmpty(img))
                ////    ws.AddPicture(img).MoveTo(ws.Cell("B1")).Scale(0.5);

                //ws.Range("B5:L8").Style.Font.FontName = "Arial Narrow";
                //ws.Range("B5:L8").Style.Font.Bold = true;
                //ws.Range("B5:L8").Style.Font.FontSize = 14;
                //ws.Range("B5:L8").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Range("B5:L8").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                //ws.Range("B5:L5").Merge();
                //ws.Range("B5:L5").Value = "MOVIMIENTOS POR CENTRO DE COSTO";
                //ws.Range("B5:L5").Style.Fill.BackgroundColor = XLColor.White;

                //ws.Range("B6:L6").Merge();
                //ws.Range("B6:L6").Value = "";
                //ws.Range("B6:L6").Style.Fill.BackgroundColor = XLColor.FromArgb(217, 225, 242);

                //ws.Range("B7:L7").Merge();
                //ws.Range("B7:L7").Value = "RECURSOS DIRECTAMENTE RECAUDADOS";
                //ws.Range("B7:L7").Style.Fill.BackgroundColor = XLColor.White;

                //ws.Range("B8:L8").Merge();
                //ws.Range("B8:L8").Value = dateString;
                ////ws.Range("B8:L8").Value = DateTime.Today.ToString("dd 'de' MMMM 'del' yyyy");
                //ws.Range("B8:L8").Style.Fill.BackgroundColor = XLColor.White;
                #endregion

                #region TableHeader
                //Data Header

                ws.Column("B").Width = 35;
                ws.Columns("C", "L").Width = 14;

                var firstHeaderRow = new string[]
                {
                    "CENTRO DE COSTO"   , "SALDO ANTERIOR"   , "CTA. DE INGRESOS" , "", "CTA. DE EGRESOS" , ""               ,
                    "TRANSFERENCIAS"    , "" , "PROVISIÓN" , "SALDO", "SALDO"
                };

                if (!string.IsNullOrEmpty(incomeCurrentAccount) && !string.IsNullOrEmpty(outcomeCurrentAccount))
                {
                    firstHeaderRow = new string[]
                {
                    "CENTRO DE COSTO"   , "SALDO ANTERIOR"   , incomeCurrentAccount.ToUpper() , "", outcomeCurrentAccount.ToUpper() , ""               ,
                    "TRANSFERENCIAS"    , "" , "PROVISIÓN" , "SALDO", "SALDO"
                };
                }

                var secondHeaderRow = new string[]
                {
                    ""                  , ""                , "INGRESOS"                     , "GASTOS"          , "INGRESOS"                     , "GASTOS",
                    "DEBE"              , "HABER"          , "DE GASTO"        , ""                         , "DISPONIBLE"
                };

                const int ColumnCount = 11;
                const int RowStart = 9;
                const int ColumnStart = 2;
                //Filling First rows Header
                for (int i = 0; i < ColumnCount; i++)
                {
                    var currentCell = ws.Cell(RowStart, ColumnStart + i);

                    if (string.IsNullOrWhiteSpace(firstHeaderRow[i]))
                    {
                        ws.Range(currentCell.CellLeft(), currentCell).Merge();
                    }
                    else
                    {
                        currentCell.Value = firstHeaderRow[i];
                    }

                    currentCell.Style.Font.FontName = "Arial";
                    currentCell.Style.Font.Bold = true;
                    currentCell.Style.Font.FontColor = XLColor.White;
                    currentCell.Style.Font.FontSize = 10;
                    currentCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    currentCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    currentCell.Style.Fill.BackgroundColor = XLColor.FromArgb(47, 117, 181);
                    currentCell.Style.Alignment.WrapText = true;
                    currentCell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                //Filling Second rows Header
                for (int i = 0; i < ColumnCount; i++)
                {
                    var currentCell = ws.Cell(RowStart + 1, ColumnStart + i);

                    currentCell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    if (!currentCell.CellAbove().IsMerged())
                    {
                        currentCell.CellAbove().Style.Border.BottomBorder = XLBorderStyleValues.None;
                        currentCell.Style.Border.TopBorder = XLBorderStyleValues.None;
                    }

                    //if (i == ColumnCount - 1)
                    //{
                    //    currentCell.Style.Font.FontColor = XLColor.Blue;
                    //}
                    //else
                    //{
                    currentCell.Style.Font.FontColor = XLColor.White;
                    //}

                    currentCell.Value = secondHeaderRow[i];
                    currentCell.Style.Font.FontName = "Arial";
                    currentCell.Style.Font.Bold = true;
                    currentCell.Style.Font.FontSize = 10;
                    currentCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    currentCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    currentCell.Style.Fill.BackgroundColor = XLColor.FromArgb(47, 117, 181);
                    currentCell.Style.Alignment.WrapText = true;
                }
                #endregion

                #region Fill
                //Total de datos extraidos del query
                int DataCount = resultData.Length;
                int RowDataStart = 11;
                //Row de Sumar
                var footerCellStart = ws.Cell(RowDataStart + DataCount, ColumnStart);
                var footerCellEnd = ws.Cell(RowDataStart + DataCount, ColumnStart + ColumnCount - 1);

                var DataCellStart = ws.Cell(RowDataStart, ColumnStart);
                var DataCellEnd = ws.Cell(RowDataStart + DataCount - 1, ColumnStart + ColumnCount - 1);

                //Filling Data rows
                ws.Range(DataCellStart, DataCellEnd).Style.Font.FontName = "Arial";
                ws.Range(DataCellStart, DataCellEnd).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range(DataCellStart, DataCellEnd).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range(DataCellStart.CellRight(), DataCellEnd).Style.Font.FontSize = 8;
                ws.Range(ws.Cell(RowDataStart, ColumnStart + 1), DataCellEnd).Style.NumberFormat.Format = "#,##0.00";

                for (int i = 0; i < DataCount; i++)
                {
                    for (int j = 0; j < ColumnCount; j++)
                    {
                        var currentCell = ws.Cell(RowDataStart + i, ColumnStart + j);
                        currentCell.Value = resultData[i][j];
                        currentCell.Style.Border.BottomBorder = XLBorderStyleValues.Hair;
                        currentCell.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        currentCell.Style.Border.RightBorder = XLBorderStyleValues.Thin;

                        if (j == 0)
                        {
                            currentCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        }
                    }
                }

                //Filling FooterRows
                ws.Range(footerCellStart, footerCellEnd).Style.Font.FontName = "Arial";
                ws.Range(footerCellStart, footerCellEnd).Style.Font.Bold = true;
                ws.Range(footerCellStart, footerCellEnd).Style.Font.FontSize = 9;
                ws.Range(footerCellStart, footerCellEnd).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range(footerCellStart, footerCellEnd).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range(footerCellStart, footerCellEnd).Style.NumberFormat.Format = "#,##0.00";


                for (int i = 0; i < ColumnCount; i++)
                {
                    var currentCell = ws.Cell(RowDataStart + DataCount, ColumnStart + i);
                    currentCell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    if (i == 0)
                    {
                        currentCell.Value = "TOTAL";
                        currentCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    }
                    else
                    {
                        currentCell.FormulaA1 = $"=SUM({currentCell.CellAbove(DataCount).Address}:{currentCell.CellAbove().Address})";
                    }

                }


                #endregion

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    Response.Headers.Add("Set-Cookie", "fileDownload=true; path=/");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Vista del reporte con el formato Kardex de los ingresos
        /// </summary>
        /// <returns>Vista del reporte kardex</returns>
        [HttpGet("kardex")]
        public IActionResult Kardex() => View();
        /// <summary>
        /// Retorna los movimientos realizados en el mes en formato Kardex
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="month">Mes a filtrar</param>
        /// <returns>Lista de movimientos</returns>
        [HttpGet("kardex/get")]
        public async Task<IActionResult> GetKardex(Guid? dependencyId, string month)
        {
            var start = (DateTime?)null;
            var end = (DateTime?)null;

            var parseResult = DateTime.TryParse(month, out var monthDatetime);
            if (parseResult)
            {
                start = new DateTime(monthDatetime.Year, monthDatetime.Month, 1).ToUtcDateTime();
                end = start.Value.AddMonths(1).AddTicks(-1);
            }

            var result = await _dependencyService.GetBudgetBalanceKardexReport(dependencyId, start, end, User);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte Kardex del mes indicado en PDF
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="month">Mes a filtrar</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("kardex/reporte-pdf")]
        public async Task<IActionResult> KardexPdfReport(Guid? dependencyId, string month)
        {
            var dependencies = await _dependencyService.GetAll();
            var dependenciesHash = dependencies.Select(x => x.Id).ToHashSet();

            var model = new KardexViewModel
            {
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + @"/logo-report.png")
            };

            var incomesData = await _incomeService.GetAllIncomes();
            if (User.IsInRole(ConstantHelpers.ROLES.INCOMES))
            {
                var userId = _userManager.GetUserId(User);
                var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);
                var incomesAccount = accounts.Any(x => !x.IsExpenseAccount) ? accounts.FirstOrDefault(x => !x.IsExpenseAccount).CurrentAccountId : (Guid?)null;
                var outcomesAccount = accounts.Any(x => x.IsExpenseAccount) ? accounts.FirstOrDefault(x => x.IsExpenseAccount).CurrentAccountId : (Guid?)null;

                incomesData = incomesData.Where(x => x.CurrentAccountId.HasValue && (x.CurrentAccountId == incomesAccount || x.CurrentAccountId == outcomesAccount)).ToList();

                model.IncomeCurrentAccount = accounts.Where(x => !x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
                model.OutcomeCurrentAccount = accounts.Where(x => x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault();
            }

            var incomes = incomesData
                .Where(x => dependenciesHash.Contains(x.DependencyId))
              .Select(x => new
              {
                  orderDate = x.Date,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = x.Invoice,
                  document = "",
                  order = "",
                  concept = x.Description,
                  unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                  unitId = x.DependencyId,
                  month = "",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = x.Amount,
                  expense = 0.00M
              }).ToList();

            var transfers = await _balanceTransferService.GetAllBalanceTransfers();

            var intransfers = transfers
                .Where(x => x.FromDependency != null && x.ToDependency != null && !x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (De: {x.FromDependency.Name})",
                    unit = dependencies.FirstOrDefault(y => y.Id == x.ToDependencyId).Name,
                    unitId = x.ToDependencyId,
                    month = $"",
                    transfer = x.Amount,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M
                })
                .ToList();

            var outtransfers = transfers
                .Where(x => x.FromDependency != null && x.ToDependency != null && !x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (A: {x.ToDependency.Name})",
                    unit = dependencies.FirstOrDefault(y => y.Id == x.FromDependencyId).Name,
                    unitId = x.FromDependencyId,
                    month = $"",
                    transfer = x.Amount * -1.0M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M
                })
                .ToList();

            var outcuttransfers = transfers
               .Where(x => x.FromDependency != null && x.IsCutTransfer && x.CutType == ConstantHelpers.Treasury.CutType.Outcome)
               .Select(x => new
               {
                   orderDate = x.CreatedAt.Value,
                   date = x.Date.ToLocalDateFormat(),
                   siaf = "",
                   invoice = "",
                   document = x.ReferenceDocument,
                   order = x.Order,
                   concept = x.Concept,
                   unit = dependencies.FirstOrDefault(y => y.Id == x.FromDependencyId).Name,
                   unitId = x.FromDependencyId,
                   month = $"{x.Date:MM/yyyy}",
                   transfer = 0.00M,
                   provision = 0.00M,
                   income = 0.00M,
                   expense = x.Amount
               })
               .ToList();

            var incuttransfers = transfers
              .Where(x => x.FromDependency != null && x.IsCutTransfer && x.CutType == ConstantHelpers.Treasury.CutType.Income)
              .Select(x => new
              {
                  orderDate = x.CreatedAt.Value,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = "",
                  document = x.ReferenceDocument,
                  order = x.Order,
                  concept = x.Concept,
                  unit = dependencies.FirstOrDefault(y => y.Id == x.FromDependencyId).Name,
                  unitId = x.FromDependencyId,
                  month = $"{x.Date:MM/yyyy}",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = x.Amount,
                  expense = 0.00M
              })
              .ToList();

            var expensesData = await _expenseService.GetAllExpenses();

            var previousBalances = expensesData
               .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance)
               .Select(x => new
               {
                   orderDate = x.Date,
                   date = x.Date.ToLocalDateFormat(),
                   siaf = x.Code,
                   invoice = $"R-{x.Invoice}",
                   document = x.ReferenceDocument,
                   order = x.Order,
                   concept = x.Concept,
                   unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                   unitId = x.DependencyId,
                   month = $"{x.Month:MM/yyyy}",
                   transfer = 0.00M,
                   provision = 0.00M,
                   income = x.Amount,
                   expense = 0.00M
               })
               .ToList();

            var devolutions = expensesData
                .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = $"R-{x.Invoice}",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = $"{x.Month:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                })
                .ToList();

            var expenses = expensesData
                .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = $"G-{x.Invoice}",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = $"{x.Month:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                })
                .ToList();

            var annuled = expensesData
                .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = $"G-{x.Invoice}",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = $"{x.Month:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = x.Amount,
                    expense = 0.00M
                })
                .ToList();

            var provisiondata = await _expenditureProvisionService.GetAllExpenditureProvisions();

            var provision = (await _expenditureProvisionService.GetAllExpenditureProvisions())
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.ExpenditureProvision.Status.PENDING)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Concept,
                    unit = dependencies.Any(y => y.Id == x.DependencyId) ? dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name : "---",
                    unitId = x.DependencyId,
                    month = "",
                    transfer = 0.00M,
                    provision = x.Amount,
                    income = 0.00M,
                    expense = 0.00M
                }).ToList();

            var expenseOutputs = (await _expenseOutputService.GetAllExpenseOutputs())
                .Where(x => dependenciesHash.Contains(x.DependencyId))
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Description,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = "",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount
                }).ToList();

            var data = incomes;
            data.AddRange(expenses);
            data.AddRange(previousBalances);
            data.AddRange(devolutions);
            data.AddRange(annuled);
            data.AddRange(provision);
            data.AddRange(expenseOutputs);
            data.AddRange(intransfers);
            data.AddRange(outtransfers);
            data.AddRange(outcuttransfers);
            data.AddRange(incuttransfers);

            if (dependencyId.HasValue && dependencyId != Guid.Empty)
                data = data.Where(x => x.unitId == dependencyId).ToList();

            if (!string.IsNullOrEmpty(month))
            {
                var parseResult = DateTime.TryParse(month, out var monthDatetime);
                if (parseResult)
                {
                    var start = new DateTime(monthDatetime.Year, monthDatetime.Month, 1).ToUtcDateTime();
                    var end = start.AddMonths(1).AddTicks(-1);

                    data = data.Where(x => (start <= x.orderDate && x.orderDate <= end) || x.provision != 0).ToList();

                    model.Month = ConstantHelpers.MONTHS.VALUES[start.Month];
                    model.Year = start.Year;
                }
            }

            var totalAmount = 0.00M;
            var availableAmount = 0.00M;

            var details = data
                .OrderBy(x => x.orderDate)
                .Select(x =>
                {
                    totalAmount = totalAmount + x.income - x.expense + x.transfer;
                    availableAmount = availableAmount + x.income - x.expense + x.transfer - x.provision;

                    return new KardexDetailViewModel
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

            model.Details = details;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 25, Left = 5, Right = 5 },
                DocumentTitle = !string.IsNullOrEmpty(month) ? $"Reporte Auxiliar Estandar {month}" : $"Reporte Auxiliar Estandar"
            };

            //return View("KardexPdfReport", model);
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Treasury/Views/BudgetBalance/KardexPdfReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                HeaderSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Line = false,
                    Right = "Página [page]/[toPage]"

                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", filename);
        }
        /// <summary>
        /// Genera el reporte Kardex del mes indicado en Excel
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="month">Mes a filtrar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("kardex/reporte-excel")]
        public async Task<IActionResult> Excel(Guid? dependencyId, string month)
        {
            var dependencies = await _dependencyService.GetAll();
            var dependenciesHash = dependencies.Select(x => x.Id).ToHashSet();

            var incomesData = await _incomeService.GetAllIncomes();

            var incomeAccount = "";
            var outcomeAccount = "";
            if (User.IsInRole(ConstantHelpers.ROLES.INCOMES))
            {
                var userId = _userManager.GetUserId(User);
                var accounts = await _userCurrentAccountService.GetUserCurrentAccounts(userId);
                var incomesAccount = accounts.Any(x => !x.IsExpenseAccount) ? accounts.FirstOrDefault(x => !x.IsExpenseAccount).CurrentAccountId : (Guid?)null;
                var outcomesAccount = accounts.Any(x => x.IsExpenseAccount) ? accounts.FirstOrDefault(x => x.IsExpenseAccount).CurrentAccountId : (Guid?)null;

                incomesData = incomesData.Where(x => x.CurrentAccountId.HasValue && (x.CurrentAccountId == incomesAccount || x.CurrentAccountId == outcomesAccount)).ToList();

                incomeAccount = accounts.Any(x => !x.IsExpenseAccount) ? accounts.Where(x => !x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault() : "";
                outcomeAccount = accounts.Any(x => x.IsExpenseAccount) ? accounts.Where(x => x.IsExpenseAccount).Select(x => x.CurrentAccount.Name).FirstOrDefault() : "";
            }

            var incomes = incomesData
                .Where(x => dependenciesHash.Contains(x.DependencyId))
              .Select(x => new
              {
                  orderDate = x.Date,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = x.Invoice,
                  document = "",
                  order = "",
                  concept = x.Description,
                  unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                  unitId = x.DependencyId,
                  month = "",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = x.Amount,
                  expense = 0.00M,
                  comment = ""
              }).ToList();

            var transfers = await _balanceTransferService.GetAllBalanceTransfers();

            var intransfers = transfers
                .Where(x => x.FromDependency != null && x.ToDependency != null && !x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (De: {x.FromDependency.Name})",
                    unit = dependencies.FirstOrDefault(y => y.Id == x.ToDependencyId).Name,
                    unitId = x.ToDependencyId,
                    month = $"",
                    transfer = x.Amount,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M,
                    comment = ""
                })
                .ToList();

            var outtransfers = transfers
                .Where(x => x.FromDependency != null && x.ToDependency != null && !x.IsCutTransfer)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = $"Transferencia Interna (A: {x.ToDependency.Name})",
                    unit = dependencies.FirstOrDefault(y => y.Id == x.FromDependencyId).Name,
                    unitId = x.FromDependencyId,
                    month = $"",
                    transfer = x.Amount * -1.0M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = 0.00M,
                    comment = ""
                })
                .ToList();

            var outcuttransfers = transfers
              .Where(x => x.FromDependency != null && x.IsCutTransfer && x.CutType == ConstantHelpers.Treasury.CutType.Outcome)
              .Select(x => new
              {
                  orderDate = x.CreatedAt.Value,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = "",
                  document = x.ReferenceDocument,
                  order = x.Order,
                  concept = x.Concept,
                  unit = dependencies.FirstOrDefault(y => y.Id == x.FromDependencyId).Name,
                  unitId = x.FromDependencyId,
                  month = $"{x.Date:MM/yyyy}",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = 0.00M,
                  expense = x.Amount,
                  comment = ""
              })
              .ToList();

            var incuttransfers = transfers
              .Where(x => x.FromDependency != null && x.IsCutTransfer && x.CutType == ConstantHelpers.Treasury.CutType.Income)
              .Select(x => new
              {
                  orderDate = x.CreatedAt.Value,
                  date = x.Date.ToLocalDateFormat(),
                  siaf = "",
                  invoice = "",
                  document = x.ReferenceDocument,
                  order = x.Order,
                  concept = x.Concept,
                  unit = dependencies.FirstOrDefault(y => y.Id == x.FromDependencyId).Name,
                  unitId = x.FromDependencyId,
                  month = $"{x.Date:MM/yyyy}",
                  transfer = 0.00M,
                  provision = 0.00M,
                  income = x.Amount,
                  expense = 0.00M,
                  comment = ""
              })
              .ToList();

            var expensesData = await _expenseService.GetAllExpenses();

            var previousBalances = expensesData
               .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.PreviousBalance)
               .Select(x => new
               {
                   orderDate = x.Date,
                   date = x.Date.ToLocalDateFormat(),
                   siaf = x.Code,
                   invoice = $"R-{x.Invoice}",
                   document = x.ReferenceDocument,
                   order = x.Order,
                   concept = x.Concept,
                   unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                   unitId = x.DependencyId,
                   month = $"{x.Month:MM/yyyy}",
                   transfer = 0.00M,
                   provision = 0.00M,
                   income = x.Amount,
                   expense = 0.00M,
                   comment = x.Comment
               })
               .ToList();

            var devolutions = expensesData
                .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.Devolution)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = $"R-{x.Invoice}",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = $"{x.Month:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount,
                    comment = x.Comment
                })
                .ToList();

            var expenses = expensesData
                .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.Expense)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = $"G-{x.Invoice}",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = $"{x.Month:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount,
                    comment = x.Comment
                })
                .ToList();

            var annuled = expensesData
                .Where(x => x.Dependency != null && x.Type == ConstantHelpers.Treasury.ExpenseTypes.Annulment)
                .Select(x => new
                {
                    orderDate = x.Date,
                    date = x.Date.ToLocalDateFormat(),
                    siaf = x.Code,
                    invoice = $"G-{x.Invoice}",
                    document = x.ReferenceDocument,
                    order = x.Order,
                    concept = x.Concept,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = $"{x.Month:MM/yyyy}",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = x.Amount,
                    expense = 0.00M,
                    comment = x.Comment
                })
                .ToList();

            var provisiondata = await _expenditureProvisionService.GetAllExpenditureProvisions();

            var provision = (await _expenditureProvisionService.GetAllExpenditureProvisions())
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.ExpenditureProvision.Status.PENDING)
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Concept,
                    unit = dependencies.Any(y => y.Id == x.DependencyId) ? dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name : "---",
                    unitId = x.DependencyId,
                    month = "",
                    transfer = 0.00M,
                    provision = x.Amount,
                    income = 0.00M,
                    expense = 0.00M,
                    comment = ""
                }).ToList();

            var expenseOutputs = (await _expenseOutputService.GetAllExpenseOutputs())
                .Where(x => dependenciesHash.Contains(x.DependencyId))
                .Select(x => new
                {
                    orderDate = x.CreatedAt.Value,
                    date = x.CreatedAt.ToLocalDateFormat(),
                    siaf = "",
                    invoice = "",
                    document = "",
                    order = "",
                    concept = x.Description,
                    unit = dependencies.FirstOrDefault(y => y.Id == x.DependencyId).Name,
                    unitId = x.DependencyId,
                    month = "",
                    transfer = 0.00M,
                    provision = 0.00M,
                    income = 0.00M,
                    expense = x.Amount,
                    comment = ""
                }).ToList();

            var data = incomes;
            data.AddRange(expenses);
            data.AddRange(annuled);
            data.AddRange(devolutions);
            data.AddRange(previousBalances);
            data.AddRange(provision);
            data.AddRange(expenseOutputs);
            data.AddRange(intransfers);
            data.AddRange(outtransfers);
            data.AddRange(incuttransfers);
            data.AddRange(outcuttransfers);

            if (dependencyId.HasValue && dependencyId != Guid.Empty)
                data = data.Where(x => x.unitId == dependencyId).ToList();

            var monthDatetime = new DateTime();

            if (!string.IsNullOrEmpty(month))
            {
                var parseResult = DateTime.TryParse(month, out monthDatetime);
                if (parseResult)
                {
                    var start = new DateTime(monthDatetime.Year, monthDatetime.Month, 1).ToUtcDateTime();
                    var end = start.AddMonths(1).AddTicks(-1);

                    data = data.Where(x => (start <= x.orderDate && x.orderDate <= end) || x.provision != 0).ToList();
                }
            }

            var totalAmount = 0.00M;
            var availableAmount = 0.00M;

            var details = data
                .OrderBy(x => x.orderDate)
                .Select(x =>
                {
                    totalAmount = totalAmount + x.income - x.expense + x.transfer;
                    availableAmount = availableAmount + x.income - x.expense + x.transfer - x.provision;

                    return new KardexDetailViewModel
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
                        AvailableAmount = availableAmount,
                        Comment = x.comment
                    };
                })
                .ToList();

            var fileName = !string.IsNullOrEmpty(month) ? $"Reporte Auxiliar Estandar {month}.xlsx" : $"Reporte Auxiliar Estandar.xlsx";

            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                var ws = wb.AddWorksheet("Hoja 1");

                var rowNumber = 1;

                //CONFIGURACION COLUMNAS
                ws.Style.Fill.BackgroundColor = XLColor.White;

                ws.Column("D").Width = 21;
                ws.Column("E").Width = 21;
                ws.Column("F").Width = 21;

                ws.Column("H").Width = 10.5;
                ws.Column("I").Width = 10.5;
                ws.Column("J").Width = 10.5;
                ws.Column("K").Width = 10.5;
                ws.Column("L").Width = 10.5;
                ws.Column("M").Width = 10.5;

                ws.Column("N").Width = 21;

                //CREACION CABECERA TABLA
                #region CABECERA DE LA TABLA
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Fill.BackgroundColor = XLColor.FromTheme(XLThemeColor.Accent1, 0.8);
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Font.Bold = true;
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Font.FontName = "Arial";
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Font.FontSize = 8;
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Alignment.WrapText = true;
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A{rowNumber}:N{rowNumber + 1}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                ws.Cell($"A{rowNumber}").Value = "FECHA";
                ws.Range($"A{rowNumber}:A{rowNumber + 1}").Merge();

                ws.Cell($"B{rowNumber}").Value = "SIAF";
                ws.Range($"B{rowNumber}:B{rowNumber + 1}").Merge();

                ws.Cell($"C{rowNumber}").Value = "RECIBO INGRESO";
                ws.Range($"C{rowNumber}:C{rowNumber + 1}").Merge();

                ws.Cell($"D{rowNumber}").Value = "DOCUMENTO REFERENCIA";
                ws.Range($"D{rowNumber}:D{rowNumber + 1}").Merge();

                ws.Cell($"E{rowNumber}").Value = "A LA ORDEN DE";
                ws.Range($"E{rowNumber}:E{rowNumber + 1}").Merge();

                ws.Cell($"F{rowNumber}").Value = "CONCEPTO";
                ws.Range($"F{rowNumber}:F{rowNumber + 1}").Merge();

                ws.Cell($"G{rowNumber}").Value = "MES DE PAGO";
                ws.Range($"G{rowNumber}:G{rowNumber + 1}").Merge();

                ws.Cell($"H{rowNumber}").Value = "TRANSFERENCIA";
                ws.Range($"H{rowNumber}:H{rowNumber + 1}").Merge();

                ws.Cell($"I{rowNumber}").Value = "PROVISIÓN DE GASTOS";
                ws.Range($"I{rowNumber}:I{rowNumber + 1}").Merge();

                ws.Cell($"J{rowNumber}").Value = "MOVIMIENTO";
                ws.Range($"J{rowNumber}:L{rowNumber}").Merge();

                ws.Cell($"J{rowNumber + 1}").Value = "DEBE";
                ws.Cell($"K{rowNumber + 1}").Value = "HABER";
                ws.Cell($"L{rowNumber + 1}").Value = "SALDO";

                ws.Cell($"M{rowNumber}").Value = "SALDO DISPONIBLE";
                ws.Range($"M{rowNumber}:M{rowNumber + 1}").Merge();

                ws.Cell($"N{rowNumber}").Value = "COMENTARIO";
                ws.Range($"N{rowNumber}:N{rowNumber + 1}").Merge();
                #endregion

                #region DATA DE LA TABLA
                var currentRow = rowNumber + 2;

                var totalTransfer = 0.00M;
                var totalProvision = 0.00M;
                var totalIncome = 0.00M;
                var totalExpense = 0.00M;

                foreach (var item in details)
                {
                    ws.Cell($"A{currentRow}").Value = !string.IsNullOrEmpty(item.Date) ? item.Date : " ";
                    ws.Cell($"B{currentRow}").Value = !string.IsNullOrEmpty(item.Siaf) ? item.Siaf.ToUpper() : " ";
                    ws.Cell($"C{currentRow}").Value = !string.IsNullOrEmpty(item.Invoice) ? item.Invoice.ToUpper() : " ";
                    ws.Cell($"D{currentRow}").Value = !string.IsNullOrEmpty(item.Document) ? item.Document.ToUpper() : " ";
                    ws.Cell($"E{currentRow}").Value = !string.IsNullOrEmpty(item.Order) ? item.Order.ToUpper() : " ";
                    ws.Cell($"F{currentRow}").Value = !string.IsNullOrEmpty(item.Concept) ? item.Concept.ToUpper() : " ";
                    ws.Cell($"G{currentRow}").Style.DateFormat.Format = "mm/yyyy";
                    ws.Cell($"G{currentRow}").Value = !string.IsNullOrEmpty(item.Month) ? item.Month.ToUpper() : " ";

                    if (item.Transfer != 0)
                    {
                        ws.Cell($"H{currentRow}").Value = item.Transfer;
                        ws.Cell($"H{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                    }

                    if (item.Provision != 0)
                    {
                        ws.Cell($"I{currentRow}").Value = item.Provision;
                        ws.Cell($"I{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                    }

                    if (item.Income != 0)
                    {
                        ws.Cell($"J{currentRow}").Value = item.Income;
                        ws.Cell($"J{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                    }

                    if (item.Expense != 0)
                    {
                        ws.Cell($"K{currentRow}").Value = item.Expense;
                        ws.Cell($"K{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                    }


                    ws.Cell($"L{currentRow}").Value = item.TotalAmount;
                    ws.Cell($"L{currentRow}").Style.NumberFormat.Format = "#,##0.00";

                    ws.Cell($"M{currentRow}").Value = item.AvailableAmount;
                    ws.Cell($"M{currentRow}").Style.NumberFormat.Format = "#,##0.00";

                    if (!string.IsNullOrEmpty(item.Comment))
                    {
                        ws.Cell($"N{currentRow}").Value = item.Comment;
                    }
                    totalTransfer += item.Transfer;
                    totalProvision += item.Provision;
                    totalIncome += item.Income;
                    totalExpense += item.Expense;


                    ws.Range($"A{currentRow}:N{currentRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    //ws.Range($"A{currentRow}:L{currentRow}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{currentRow}:N{currentRow}").Style.Border.BottomBorder = XLBorderStyleValues.Hair;

                    currentRow++;
                }

                ws.Cell($"L{currentRow}").Value = totalAmount;
                ws.Cell($"L{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                ws.Cell($"M{currentRow}").Value = availableAmount;
                ws.Cell($"M{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                ws.Range($"A{currentRow}:N{currentRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A{currentRow}:N{currentRow}").Style.Border.BottomBorder = XLBorderStyleValues.Hair;
                currentRow++;

                ws.Cell($"L{currentRow}").Value = totalAmount;
                ws.Cell($"L{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                ws.Cell($"M{currentRow}").Value = availableAmount;
                ws.Cell($"M{currentRow}").Style.NumberFormat.Format = "#,##0.00";
                ws.Range($"A{currentRow}:N{currentRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A{currentRow}:N{currentRow}").Style.Border.BottomBorder = XLBorderStyleValues.Hair;
                currentRow++;

                ws.Cell($"A{currentRow}").Value = "TOTAL";
                ws.Range($"A{currentRow}:G{currentRow}").Merge();
                ws.Range($"A{currentRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                ws.Cell($"H{currentRow}").Value = totalTransfer;
                ws.Cell($"H{currentRow}").Style.NumberFormat.Format = "#,##0.00";

                ws.Cell($"I{currentRow}").Value = totalProvision;
                ws.Cell($"I{currentRow}").Style.NumberFormat.Format = "#,##0.00";

                ws.Cell($"J{currentRow}").Value = totalIncome;
                ws.Cell($"J{currentRow}").Style.NumberFormat.Format = "#,##0.00";

                ws.Cell($"K{currentRow}").Value = totalExpense;
                ws.Cell($"K{currentRow}").Style.NumberFormat.Format = "#,##0.00";

                //ws.Range($"A{rowNumber}:L{currentRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A{rowNumber}:N{currentRow}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                ws.Range($"A{rowNumber}:N{currentRow}").Style.Font.FontName = "Arial";
                ws.Range($"A{rowNumber}:N{currentRow}").Style.Font.FontSize = 8;
                ws.Range($"A{currentRow}:N{currentRow}").Style.Font.Bold = true;

                ws.Range($"A{currentRow}:N{currentRow}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                ws.Range($"A{currentRow}:N{currentRow}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                #endregion

                //AGREGAR CABECERA

                //var logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
                //ws.AddHeaderToWorkSheet($"NOMBRE DEL CENTRO DE COSTO", img, 12);

                ws.Row(1).InsertRowsAbove(8);

                //if (!string.IsNullOrEmpty(logo))
                //{
                //    //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(logo));
                //    using (var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(logo)))
                //    {
                //        ws.AddPicture(memoryStream).MoveTo(ws.Cell("A1")).WithSize(65, 70);
                //    }
                //}

                ws.Cell("B2").Value = CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Range("B2:D2").Merge();
                ws.Cell("B2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("B2").Style.Font.FontColor = XLColor.FromArgb(0, 32, 96);


                ws.Cell("B3").Value = "DIRECCIÓN GENERAL DE ADMINISTRACIÓN";
                ws.Range("B3:D3").Merge();
                ws.Cell("B3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("B3").Style.Font.FontColor = XLColor.FromArgb(0, 32, 96);

                ws.Cell("B4").Value = "OFICINA DE TESORERÍA";
                ws.Range("B4:D4").Merge();
                ws.Cell("B4").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("B4").Style.Font.FontColor = XLColor.FromArgb(0, 32, 96);

                ws.Range($"B2:B4").Style.Font.Bold = true;
                ws.Range($"B2:B4").Style.Font.FontName = "Arial Narrow";
                ws.Range($"B2:B4").Style.Font.FontSize = 9;

                ws.Cell("C7").Value = "Cuenta del Mayor";
                ws.Cell("C7").Style.Font.Bold = true;
                ws.Cell("C7").Style.Font.FontName = "Arial";
                ws.Cell("C7").Style.Font.FontSize = 12;

                ws.Cell("E5").Value = "AUXILIAR ESTANDAR";
                ws.Cell("E5").Style.Font.FontName = "Arial";
                ws.Cell("E5").Style.Font.FontSize = 10;

                if (dependencyId.HasValue && dependencyId != Guid.Empty)
                {
                    var dependency = await _dependencyService.Get(dependencyId.Value);
                    ws.Cell("E7").Value = dependency.Name;

                    ws.Cell("E7").Style.Font.Bold = true;
                    ws.Cell("E7").Style.Font.FontName = "Arial";
                    ws.Cell("E7").Style.Font.FontSize = 12;
                }

                ws.Cell("J3").Value = "FOLIO:";
                ws.Cell("J3").Style.Font.Bold = true;
                ws.Cell("J3").Style.Font.FontName = "Arial";
                ws.Cell("J3").Style.Font.FontSize = 8;

                ws.Cell("K3").Value = "001";
                ws.Cell("K3").Style.Font.Bold = true;
                ws.Cell("K3").Style.Font.FontName = "Arial Narrow";
                ws.Cell("K3").Style.Font.FontSize = 10;

                ws.Cell("J4").Value = "Cta. Cte.";
                ws.Cell("J4").Style.Font.Bold = true;
                ws.Cell("J4").Style.Font.FontName = "Arial Narrow";
                ws.Cell("J4").Style.Font.FontSize = 8;

                ws.Cell("K4").Value = incomeAccount;
                ws.Cell("K4").Style.Font.Bold = true;
                ws.Cell("K4").Style.Font.FontName = "Arial Narrow";
                ws.Cell("K4").Style.Font.FontSize = 8;

                ws.Cell("J5").Value = "Cta. Cte.";
                ws.Cell("J5").Style.Font.Bold = true;
                ws.Cell("J5").Style.Font.FontName = "Arial Narrow";
                ws.Cell("J5").Style.Font.FontSize = 8;

                ws.Cell("K5").Value = outcomeAccount;
                ws.Cell("K5").Style.Font.Bold = true;
                ws.Cell("K5").Style.Font.FontName = "Arial Narrow";
                ws.Cell("K5").Style.Font.FontSize = 8;

                var monthString = !string.IsNullOrEmpty(month) ? ConstantHelpers.MONTHS.VALUES[monthDatetime.Month] : ConstantHelpers.MONTHS.VALUES[DateTime.Today.Month];

                ws.Cell("J6").Value = $"MES: {monthString.ToUpper()}";
                ws.Cell("J6").Style.Font.Bold = true;
                ws.Cell("J6").Style.Font.FontName = "Arial";
                ws.Cell("J6").Style.Font.FontSize = 10;
                ws.Cell("J6").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                var year = !string.IsNullOrEmpty(month) ? monthDatetime.Year : DateTime.Today.Year;
                ws.Cell("K6").Value = $"AÑO: {year}";
                ws.Cell("K6").Style.Font.Bold = true;
                ws.Cell("K6").Style.Font.FontName = "Arial";
                ws.Cell("K6").Style.Font.FontSize = 10;
                ws.Cell("K6").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                ws.Range("A1:M8").Style.Fill.BackgroundColor = XLColor.White;

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
