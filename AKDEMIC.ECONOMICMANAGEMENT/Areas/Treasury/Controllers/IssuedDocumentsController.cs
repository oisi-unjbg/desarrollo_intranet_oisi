using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.IssuedDocumentsViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF)]
    [Area("Treasury")]
    [Route("documentos-emitidos")]
    public class IssuedDocumentsController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IElectronicIssuanceService _electronicIssuance;
        private readonly IInvoiceService _invoiceService;
        private readonly ICreditNoteService _creditNoteService;
        private readonly IPaymentService _paymentService;
        private readonly IConceptService _conceptService;
        private readonly IExternalUserService _externalUserService;
        private readonly IConfigurationService _configurationService;

        public IssuedDocumentsController(UserManager<ApplicationUser> userManager,
            IElectronicIssuanceService electronicIssuance,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IInvoiceService invoiceService,
            ICreditNoteService creditNoteService,
            IPaymentService paymentService,
            IConceptService conceptService,
            IExternalUserService externalUserService,
            IConfigurationService configurationService) : base(userManager)
        {
            _electronicIssuance = electronicIssuance;
            _dinkConverter = dinkConverter;
            _invoiceService = invoiceService;
            _viewRenderService = viewRenderService;
            _creditNoteService = creditNoteService;
            _paymentService = paymentService;
            _conceptService = conceptService;
            _externalUserService = externalUserService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Retorna la vista de documentos emitidoos por el sistema
        /// </summary>
        /// <returns>Vista de documentos emitidos</returns>
        public IActionResult Index()
        {
            var date = DateTime.UtcNow;
            var startDate = new DateTime(date.Year, date.Month, 1).ToDateFormat();

            var endDate = DateTime.Now.ToDateFormat();
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            return View();
        }
        /// <summary>
        /// RRetorna la lista de comprobantes generados dentro del rango de fechas
        /// </summary>
        /// <param name="startDatetime">Fecha de inicio</param>
        /// <param name="endDateTime">Fecha fin</param>
        /// <returns>Objeto con lista de comprobantes</returns>
        [HttpGet("recibos/get")]
        public async Task<IActionResult> GetInvoices(string startDatetime, string endDateTime)
        {
            var userId = _userManager.GetUserId(User);

            var _startDateTime = string.IsNullOrEmpty(startDatetime) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(startDatetime);
            var _endDateTime = string.IsNullOrEmpty(endDateTime) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(endDateTime).AddDays(1).AddTicks(-1);

            var result = await _invoiceService.GetInvoiceByUserIdDatetime(userId, _startDateTime, _endDateTime);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte en formato Excel de la lista de comprobantes generados dentro del rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("recibos/reporte")]
        public async Task<IActionResult> GetInvoicesReport(string startDate, string endDate)
        {
            var userId = _userManager.GetUserId(User);

            var data = _invoiceService.GetInvoiceByUserId(userId);

            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
            {
                var startDateTime = ConvertHelpers.DatepickerToUtcDateTime(startDate);
                var endDateTime = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

                data = data.Where(x => x.Date >= startDateTime && x.Date <= endDateTime);
            }


            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CreateHeaderRow(worksheet);
                await LoadInvoicesInformation(worksheet, data);

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte de Documentos Emitidos.xlsx");
                }
            }
        }
        /// <summary>
        /// Método privado para generar las filas del documento Excel con la información de los comprobantes
        /// </summary>
        /// <param name="worksheet">Hoja del documento Excel</param>
        /// <param name="data">Query de la lista de comprobantes</param>
        /// <returns>Hoja Excel con información cargada</returns>
        [NonAction]
        public async Task LoadInvoicesInformation(IXLWorksheet worksheet, IQueryable<ENTITIES.Models.Intranet.Invoice> data)
        {
            var result = await data
                .Select(
                    x => new
                    {
                        number = $"{x.Series} - {x.Number:00000000}",
                        type = x.DocumentType == 1 ? "Boleta Interna" : x.DocumentType == 2 ? "Boleta" : "Factura",
                        customer = x.ClientName,
                        payments = x.Payments.Count,
                        payedDate = x.Date.ToDefaultTimeZone(),
                        totalAmount = $"{x.TotalAmount:F}"
                    }
                )
                .ToListAsync();


            var row = 2;
            const int numberPosition = 1;
            const int typePosition = 2;
            const int customerPostion = 3;
            const int paymentPosition = 4;
            const int payedDatePosition = 5;
            const int amountPosition = 6;

            foreach (var item in result)
            {
                SetInformationStyle(worksheet, row, numberPosition, item.number);
                SetInformationStyle(worksheet, row, typePosition, item.type);
                SetInformationStyle(worksheet, row, customerPostion, item.customer);
                SetInformationStyle(worksheet, row, paymentPosition, $"{item.payments}");
                SetInformationStyle(worksheet, row, payedDatePosition, $"{item.payedDate:dd-MM-yyy}");
                SetInformationStyle(worksheet, row, amountPosition, item.totalAmount);

                row++;
            }
        }
        /// <summary>
        /// Retorna el monto total de los recibos emitidos en un rango de fechas
        /// </summary>
        /// <param name="startDatetime">Fecha dde inicio</param>
        /// <param name="endDateTime">Fecha fin</param>
        /// <returns>Valor decimal</returns>
        [HttpGet("recibos/monto-total/get")]
        public async Task<IActionResult> GetInvoicesTotalAmount(string startDatetime, string endDateTime)
        {
            var userId = _userManager.GetUserId(User);

            var data = _invoiceService.GetInvoiceByUserIdAndSunatStatus(userId, 5);

            var _startDateTime = string.IsNullOrEmpty(startDatetime) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(startDatetime);
            var _endDateTime = string.IsNullOrEmpty(endDateTime) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(endDateTime).AddDays(1).AddTicks(-1);

            data = data.Where(x => x.Date >= _startDateTime && x.Date <= _endDateTime);
            var result = await data.ToListAsync();

            var sum = 0M;

            if (result != null && result.Count > 0)
            {
                sum = result.Sum(x => x.TotalAmount);
            }

            return Ok(sum);
        }
        /// <summary>
        /// Genera el reporte Excel de ddocumentos emitidos en el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>DDocumento Excel</returns>
        [HttpGet("recibos/get-reporte")]
        public async Task<IActionResult> GetInvoicesReportExcel(string startDate, string endDate)
        {
            var userId = _userManager.GetUserId(User);
            var data = _invoiceService.GetInvoiceByUserId(userId);

            var _startDateTime = string.IsNullOrEmpty(startDate) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(startDate);
            var _endDateTime = string.IsNullOrEmpty(endDate) ? DateTime.UtcNow : ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            data = data.Where(x => x.Date >= _startDateTime && x.Date <= _endDateTime.AddDays(1));

            var result = await data.Select(x => new
            {
                issueDate = x.Date.ToLocalDateFormat(),
                type = ConstantHelpers.Treasury.DocumentType.NAMES[x.DocumentType],
                number = $"{x.Series} - {x.Number:00000000}",
                client = x.ClientName,
                amount = x.TotalAmount,
                sunatStatus = x.SunatStatus == 1 ? "Enviado" :
                                x.SunatStatus == 2 ? "Pendiente" :
                                x.SunatStatus == 3 ? "Error" :
                                x.SunatStatus == 5 ? "Anulado" : "--"
            }).ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte de Recibos Generados"
            };

            dt.Columns.Add("Tipo");
            dt.Columns.Add("Fecha Emision");
            dt.Columns.Add("Nro. de Recibo");
            dt.Columns.Add("Cliente");
            dt.Columns.Add("Monto Total");
            dt.Columns.Add("Estado Sunat");

            foreach (var item in result)
            {
                dt.Rows.Add(item.type, item.issueDate, item.number, item.client, item.amount, item.sunatStatus);
            }

            dt.AcceptChanges();

            string fileName = "Reporte de Recibos Generados.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Método para consultar el estado del documento emitido a la Sunat y actualizarlo en el sistema
        /// </summary>
        /// <param name="id">Id de recibo o nota de crédito</param>
        /// <param name="type">Tipo de documento (recibo o nota de crédito)</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpGet("{id}/consultar-ticket")]
        public async Task<IActionResult> QueryTicket(Guid id, int type) // type 1 = invoice, type 2 = creditnote
        {
            if (type == 1)
            {
                var invoice = await _invoiceService.GetInvoice(id);

                var result = await _electronicIssuance.QueryTicket(invoice.SunatTicket);

                if (result.DocumentStatus == ConstantHelpers.Efact.DocumentStatus.ERROR)
                {
                    return BadRequest(result.Message);
                }

                invoice.SunatStatus = (byte)result.DocumentStatus;
                await _invoiceService.Update(invoice);

                return Ok();
            }
            else
            {
                var creditNote = await _creditNoteService.Get(id);

                var result = await _electronicIssuance.QueryTicket(creditNote.SunatTicket);

                if (result.DocumentStatus == ConstantHelpers.Efact.DocumentStatus.ERROR)
                {
                    return BadRequest(result.Message);
                }

                creditNote.SunatStatus = (byte)result.DocumentStatus;
                await _creditNoteService.Update(creditNote);

                return Ok();
            }
        }
        /// <summary>
        /// Método para obtener el cdr a través de los servicios de la Sunat
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Cadena de texto</returns>
        [HttpGet("{id}/obtener-cdr")]
        public async Task<IActionResult> GetCdr(Guid id)
        {
            var invoice = await _invoiceService.GetInvoice(id);
            return Ok(await _electronicIssuance.GetCdr(invoice.SunatTicket));
        }
        /// <summary>
        /// Método para obtener el cancel cdr a través de los servicios de la Sunat
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Cadena de texto</returns>
        [HttpGet("{id}/obtener-cancel-cdr")]
        public async Task<IActionResult> GetCancelCdr(Guid id)
        {
            var creditNote = await _creditNoteService.Get(id);
            return Ok(await _electronicIssuance.GetCdr(creditNote.SunatTicket));
        }
        /// <summary>
        /// Método para enviar un documento emitido a Sunat
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/emitir-documento")]
        public async Task<IActionResult> SendDocument(Guid id)
        {
            var invoice = await _invoiceService.GetInclude(id);
            var data = await _paymentService.GetDetailsDocument(invoice.Id);

            var details = data
                .Select(
                    x => new
                    {
                        x.Description,
                        x.Quantity,
                        ConceptAmount = _conceptService.GetConceptoByDocument(x.ConceptId ?? x.EntityId)
                    }
                )
                .ToList();

            var invoiceDetails = new List<Services.ElectronicIssuance.Models.InvoiceDetail>();
            var order = 1;
            foreach (var item in details)
            {
                var detail = new Services.ElectronicIssuance.Models.InvoiceDetail
                {
                    Order = order,
                    Name = item.Description,
                    Quantity = Convert.ToDecimal(item.Quantity),
                    UnitaryPrice = item.ConceptAmount.Result,
                    DiscountPercentage = 0.00M,
                    UnitOfMeasure = "NIU",
                    InternalCode = null
                };

                order++;
                invoiceDetails.Add(detail);
            }

            var apiModel = new Invoice
            {
                Number = invoice.Number,
                Serie = invoice.Series,
                UtcIssueDate = invoice.Date,
                Customer = new Customer
                {
                    BusinessName = invoice.ExternalUser.BusinessName,
                    MatSurname = invoice.ExternalUser.MaternalSurname,
                    Name = invoice.ExternalUser.Name,
                    NumberOfDocumentOfIdentification = invoice.ExternalUser.DocumentNumber,
                    PatSurname = invoice.ExternalUser.PaternalSurname,
                    TypeOfDocumentOfIdentification = invoice.ExternalUser.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC ? "6" : "1"
                },
                Details = invoiceDetails
            };

            IssuanceResult result;
            if (invoice.DocumentType == 2)
                result = await _electronicIssuance.SendBallot(apiModel);
            else
                result = await _electronicIssuance.SendInvoice(apiModel);

            if (result.DocumentStatus == ConstantHelpers.Efact.DocumentStatus.ERROR)
            {
                return BadRequest(result.Message);
            }

            invoice.SunatTicket = result.TicketId;
            invoice.SunatStatus = (byte)result.DocumentStatus;
            await _invoiceService.Update(invoice);

            return Ok();
        }
        /// <summary>
        /// Genera el documento PDF en formato Ticket del recibo inddicado
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("{id}/imprimir-recibo")]
        public async Task<IActionResult> PrintReceipt(Guid id)
        {
            var user = _userManager.GetUserName(User);
            var userData = await _userManager.GetUserAsync(User);
            var data = await _invoiceService.GetInvoiceList(id);
            var invoice = data
               .Select(i => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
               {
                   User = user,
                   UserFullName = userData.FullName,
                   Number = $"{i.Series} - {i.Number:00000000}",
                   Address = i.ExternalUserId.HasValue ? i.ExternalUser.Address : "",
                   Title = i.DocumentType == ConstantHelpers.Treasury.DocumentType.TICKET ? "RECIBO DE PAGO" : "FACTURA ELECTRÓNICA",
                   FullName = i.ClientName,
                   Igv = i.IgvAmount,
                   SubTotal = i.Subtotal,
                   Ruc = i.ExternalUserId.HasValue ? i.ExternalUser.DocumentNumber : "",
                   TotalAmount = i.TotalAmount,
                   Date = $"{i.Date:dd/MM/yyyy}",
                   AmountAsWords = NumberToText(i.TotalAmount)
               }).First();

            var institutionName = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_NAME);
            var institutionRuc = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_RUC);
            var institutionAddress = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS);

            invoice.InstitutionName = institutionName;
            invoice.InstitutionRuc = institutionRuc;
            invoice.InstitutionAddress = institutionAddress;

            var paymentData = await _paymentService.GetPaymentsByIdList(id);
            invoice.Details = paymentData
             .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
             {
                 Quantity = x.Quantity,
                 Concept = x.Description,
                 UnitaryAmount = _conceptService.GetConceptoByDocument(x.ConceptId ?? x.EntityId).Result,
                 Amount = x.Total,
                 Exonerated = !x.Concept.IsTaxed ? x.SubTotal : 0M,
             }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.Number9Envelope,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Recibo Nro {invoice.Number}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Ticket.cshtml", invoice);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Feeder" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Método para crear una nueva nota de crédito y enviarla a la Sunat
        /// </summary>
        /// <param name="model">Modelo con los datos de la nota de crédito</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/emitir-nota-de-credito")]
        public async Task<IActionResult> SendCreditNote(SentCreditNoteViewModel model)
        {
            var invoice = await _invoiceService.GetInclude(model.InvoiceId);
            if (invoice.SunatStatus == 5)
            {
                return BadRequest("El documento ya se encuentra anulado.");
            }
            var paymentData = await _paymentService.GetPaymentsByIdList(invoice.Id);
            var details = paymentData
                .Select(
                    x => new
                    {
                        x.Description,
                        x.Quantity,
                        ConceptAmount = _conceptService.GetConceptoByDocument(x.ConceptId ?? x.EntityId).Result
                    }
                )
                .ToList();

            var creditNoteNextNumber = await _creditNoteService.GetCreditNoteNextNumber();
            var noteDetails = new List<Services.ElectronicIssuance.Models.CreditNoteDetail>();
            var dbCreditNoteDetails = new List<ENTITIES.Models.EconomicManagement.CreditNoteDetail>();

            foreach (var item in details)
            {
                var detail = new Services.ElectronicIssuance.Models.CreditNoteDetail
                {
                    Name = item.Description,
                    Quantity = Convert.ToDecimal(item.Quantity),
                    UnitaryPrice = item.ConceptAmount,
                    DiscountPercentage = 0.00M,
                    UnitOfMeasure = "NIU",
                    InternalCode = null
                };

                var dbDetail = new ENTITIES.Models.EconomicManagement.CreditNoteDetail
                {
                    Name = item.Description,
                    Quantity = Convert.ToDecimal(item.Quantity),
                    UnitaryPrice = item.ConceptAmount,
                    DiscountPercentage = 0.00M,
                    UnitOfMeasure = "NIU"
                };

                noteDetails.Add(detail);
                dbCreditNoteDetails.Add(dbDetail);
            }

            var dbCreditNote = new ENTITIES.Models.EconomicManagement.CreditNote
            {
                ExternalUserId = invoice.ExternalUserId.Value,
                CreditNoteCode = "01",
                Description = model.Description,
                InvoiceId = model.InvoiceId,
                Number = creditNoteNextNumber,
                Serie = "F001",
                ReferencedDocumentNumber = invoice.Number,
                ReferencedDocumentSerie = invoice.Series,
                ReferencedDocumentType = invoice.DocumentType == 2 ? "03" : "01",
                CreditNoteDetails = dbCreditNoteDetails
            };

            await _creditNoteService.AddAsync(dbCreditNote);

            var apiModel = new Services.ElectronicIssuance.Models.CreditNote
            {
                Number = invoice.Number,
                Serie = invoice.Series,
                CreditNoteCode = dbCreditNote.CreditNoteCode,
                Description = dbCreditNote.Description,
                ReferencedDocumentNumber = dbCreditNote.ReferencedDocumentNumber,
                ReferencedDocumentSerie = dbCreditNote.ReferencedDocumentSerie,
                ReferencedDocumentType = dbCreditNote.ReferencedDocumentType,
                Customer = new Customer
                {
                    BusinessName = invoice.ExternalUser.BusinessName,
                    MatSurname = invoice.ExternalUser.MaternalSurname,
                    Name = invoice.ExternalUser.Name,
                    NumberOfDocumentOfIdentification = invoice.ExternalUser.DocumentNumber,
                    PatSurname = invoice.ExternalUser.PaternalSurname,
                    TypeOfDocumentOfIdentification = invoice.ExternalUser.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC ? "6" : "1"
                },
                Details = noteDetails
            };

            var result = await _electronicIssuance.SendCreditNote(apiModel);
            if (result.DocumentStatus == ConstantHelpers.Efact.DocumentStatus.ERROR)
            {
                return BadRequest(result.Message);
            }

            invoice.SunatStatus = 5;
            invoice.Annulled = true;
            dbCreditNote.SunatTicket = result.TicketId;
            dbCreditNote.SunatStatus = (byte)result.DocumentStatus;

            await _invoiceService.Update(invoice);
            return Ok();
        }
    }
}
