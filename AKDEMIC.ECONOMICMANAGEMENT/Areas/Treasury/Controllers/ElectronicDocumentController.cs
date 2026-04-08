using System;
using System.Threading.Tasks;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ElectronicDocumentViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TREASURY + "," + ConstantHelpers.ROLES.TREASURY_CHIEF + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Treasury")]
    [Route("tesoreria/emision-sunat")]
    public class ElectronicDocumentController : BaseController
    {
        private readonly IInvoiceService _invoiceService;

        public ElectronicDocumentController(IDataTablesService dataTablesService,
            IInvoiceService invoiceService) : base(dataTablesService)
        {
            _invoiceService = invoiceService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string start, string end, decimal amount)
        {
            DateTime? startDate = null;
            DateTime? endDate = null;
            if (!string.IsNullOrEmpty(start)) startDate = ConvertHelpers.DatepickerToUtcDateTime(start);
            if (!string.IsNullOrEmpty(end)) endDate = ConvertHelpers.DatepickerToUtcDateTime(end).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _invoiceService.GetElectronicDocumentDatatable(sentParameters, startDate, endDate, amount);
            return Ok(result);
        }

        [HttpPost("emitir")]
        public async Task<IActionResult> Send(DocumentViewModel model)
        {
            var invoice = await _invoiceService.GetInvoice(model.Id);
            if (invoice == null) return BadRequest("No se encontro el documento");

            invoice.SunatStatus = (byte)ConstantHelpers.Efact.DocumentStatus.SENT;
            invoice.SunatTicket = model.Document;
            invoice.ElectronicDocumentType = model.Type;

            await _invoiceService.Update(invoice);
            return Ok();
        }
    }
}
