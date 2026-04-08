using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashBookViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using iTextSharp.text.pdf.qrcode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("cajero/libro-diario")]
    public class PettyCashBookController : BaseController
    {
        private readonly IPettyCashService _pettyCashService;
        private readonly IPettyCashBookService _pettyCashBookService;
        private readonly IBankDepositService _bankDepositService;
        private readonly IInvoiceService _invoiceService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IPaymentService _paymentService;
        private readonly IInvoiceDetailsService _invoiceDetailsService;
        private readonly IUserService _userService;

        public PettyCashBookController(UserManager<ApplicationUser> userManager,
            IConverter converter, IViewRenderService viewRenderService,
            IPettyCashService pettyCashService,
            IDataTablesService dataTablesService,
            IBankDepositService bankDepositService,
             IPettyCashBookService pettyCashBookService,
             IInvoiceService invoiceService,
            IPaymentService paymentService,
            IInvoiceDetailsService invoiceDetailsService,
            IUserService userService) : base(userManager, dataTablesService)
        {
            _dinkConverter = converter;
            _viewRenderService = viewRenderService;
            _pettyCashService = pettyCashService;
            _bankDepositService = bankDepositService;
            _invoiceService = invoiceService;
            _pettyCashBookService = pettyCashBookService;
            _paymentService = paymentService;
            _invoiceDetailsService = invoiceDetailsService;
            _userService = userService;
        }
        /// <summary>
        /// Vista inicial del libro diario del cajero
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retorna la lista de libros diarios del usuario
        /// </summary>
        /// <returns>Objeto con lista de libros diarios</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _pettyCashBookService.GetPettyCashBookDataTable(sentParameters, User);
            return Ok(result);
        }
        /// <summary>
        /// Método para registrar un nuevo libro diario
        /// </summary>
        /// <param name="model">Modelo con valores del libro diario</param>
        /// <returns>Redirige al detalle del libro diario</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(PettyCashBookViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var book = new PettyCashBook
            {
                Date = ConvertHelpers.DatepickerToUtcDateTime(model.Date),
                UserId = userId
            };
            await _pettyCashBookService.Insert(book);

            return RedirectToAction("Detail", new { id = book.Id });
        }

        /// <summary>
        /// Vista del detalle del libro diario
        /// </summary>
        /// <param name="id">Id del libro diario</param>
        /// <returns>Vista de detalle</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var book = await _pettyCashBookService.Get(id);
            var payments = await _paymentService.GetByPettyCashBookId(id);

            var startDate = payments.OrderBy(x => x.PaymentDate).Select(x => x.PaymentDate).FirstOrDefault();
            var endDate = payments.OrderBy(x => x.PaymentDate).Select(x => x.PaymentDate).LastOrDefault();

            if (!startDate.HasValue || !endDate.HasValue)
            {
                startDate = book.Date;
                endDate = book.Date;
            }

            var date = ConvertHelpers.GetStringDatetimeRange(startDate.Value, endDate.Value);

            var model = new DetailViewModel
            {
                Id = book.Id,
                Date = date
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de recibos generados en la fecha del libro diario
        /// </summary>
        /// <param name="id">Id del libro diario</param>
        /// <returns>Objeto con la lista dde recibos</returns>
        [HttpGet("detalle/{id}/get")]
        public async Task<IActionResult> GetInvoices(Guid id)
        {
            var data = await _invoiceService.GetDailyInvoicesByUser(id, ConstantHelpers.Treasury.Invoice.PaymentType.CASH);
            return Ok(data);
        }
        /// <summary>
        /// Método para crear un nuevo depósito bancario
        /// </summary>
        /// <param name="model">Modelo con los datos del depósito bancario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("detalle/crear")]
        public async Task<IActionResult> CreateDeposit(BankDepositViewModel model)
        {
            var deposit = new BankDeposit
            {
                Date = DateTime.UtcNow,
                Number = model.Number,
                Description = model.Description,
                Amount = model.Amount,
                CurrentAccountId = model.CurrentAccountId,
                PettyCashBookId = model.PettyCashBookId
            };

            await _bankDepositService.InsertBankDeposit(deposit);
            return Ok();
        }
        /// <summary>
        /// Método para editar el depósito bancario
        /// </summary>
        /// <param name="model">Modelo del depósito actualizado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("detalle/editar")]
        public async Task<IActionResult> EditDeposit(BankDepositViewModel model)
        {
            var deposit = await _bankDepositService.Get(model.Id);

            //deposit.Date = DateTime.UtcNow;
            deposit.Number = model.Number;
            deposit.Description = model.Description;
            deposit.Amount = model.Amount;
            deposit.CurrentAccountId = model.CurrentAccountId;

            await _bankDepositService.UpdateBankDeposit(deposit);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar un depósito bancario
        /// </summary>
        /// <param name="id">Id del depósito bancario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("detalle/eliminar")]
        public async Task<IActionResult> DeleteDeposit(Guid id)
        {
            var deposit = await _bankDepositService.Get(id);
            await _bankDepositService.DeleteBankDeposit(deposit);
            return Ok();
        }
        /// <summary>
        /// Genera el reporte de ingresos del libro diario en formato PDF
        /// </summary>
        /// <param name="id">Id del libro diario</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte/{id}")]
        public async Task<IActionResult> Report(Guid id)
        {
            var pettyCashBook = await _pettyCashBookService.Get(id);
            if (pettyCashBook == null) return RedirectToAction("Index");

            //var invoices = await _paymentService.GetByPettyCashBookId(pettyCashBook.Id);
            var invoices = await _invoiceDetailsService.GetByPettyCashBook(pettyCashBook.Id);
            var bankDeposits = await _bankDepositService.GetAllByPettyCashBookId(pettyCashBook.Id);

            var user = await _userService.Get(pettyCashBook.UserId);

            var model = new ReportViewModel
            {
                Day = pettyCashBook.Date.Day,
                Month = ConstantHelpers.MONTHS.VALUES[pettyCashBook.Date.Month],
                Year = pettyCashBook.Date.Year,
                TotalIncome = $"{invoices.Where(x => !x.Invoice.Annulled).Sum(x => x.Total):F2}",
                TotalExpense = $"{(bankDeposits.Sum(x => x.Amount) + invoices.Where(x => !x.Invoice.Annulled && x.Invoice.PaymentType == ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER).Sum(x => x.Total)):F2}",
                UserName = user.UserName,
                FullName = user.FullName
            };

            model.ReportDetails = invoices.Select(x => new ReportDetailViewModel
            {
                DateTime = x.Invoice.Date,
                Date = x.Invoice.Date.ToLocalDateFormat(),
                Number = "",
                InvoicePaymentType = x.Invoice?.PaymentType,
                InvoiceAnnulled = x.Invoice != null && x.Invoice.Annulled,
                Description = x.Invoice.Annulled ? $"ANULADO - {x.Description}" : x.Description,
                Invoice = x.Invoice != null ? x.Invoice.Annulled ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}-" : $"{x.Invoice.Series} - {x.Invoice.Number:00000000}" : "",
                Income = $"{x.Total:F2}",
                Expense = x.Invoice != null && !x.Invoice.Annulled && x.Invoice.PaymentType == ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER ? $"{x.Total:F2}" : "",
                Account = x.ConceptId.HasValue ? x.Concept.AccountingPlan.Code : ""
            }).ToList();

            var expenses = bankDeposits.Select(x => new ReportDetailViewModel
            {
                DateTime = x.Date,
                Date = x.Date.ToLocalDateFormat(),
                Number = x.Number,
                Description = x.Description,
                Invoice = "",
                Income = "",
                Expense = $"{x.Amount:F2}",
                Account = x.CurrentAccount.Name,
            }).ToList();

            model.ReportDetails.AddRange(expenses);
            model.ReportDetails = model.ReportDetails.OrderBy(x => x.DateTime).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte de libro caja diario"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Cashier/Views/PettyCashBook/ReportPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
    }
}
