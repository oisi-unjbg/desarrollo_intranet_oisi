using AKDEMIC.ECONOMICMANAGEMENT.Areas.Postulant.ViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Postulant.Controllers
{
    [Area("Postulant")]
    [Route("pago-de-inscripcion")]
    public class QueryController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly IPostulantService _postulantService;
        public QueryController(
            IApplicationTermService applicationTermService,
            IPostulantService postulantService) : base()
        {
            _applicationTermService = applicationTermService;
            _postulantService = postulantService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var name = await _applicationTermService.GetApplicationTermName(ConstantHelpers.TERM_STATES.ACTIVE);
            ViewBag.TermName = name;

            return View();
        }

        [HttpGet("{dni}/valida")]
        public async Task<IActionResult> GetUserInfo(string dni)
        {
            var applicationTerm = await _applicationTermService.GetActiveTerm();
            var validate = await _postulantService.GetPostulantByDniId(applicationTerm.Id, dni);
            var validate2 = await _postulantService.GetPostulantByDniIdAdmission(applicationTerm.Id, dni);
            if (!validate)
            {
                return Ok(1);
            }

            if (!validate2)
            {
                return Ok(2);
            }

            return Ok(0);
        }

        [HttpGet("{dni}/get")]
        public async Task<IActionResult> GetPostulantDebts(string dni)
        {
            var applicationTerm = await _applicationTermService.GetActiveTerm();

            var result = await _postulantService.GetPostulantDebts(applicationTerm.Id, dni);

            return Ok(result);
        }


        [HttpGet("{paymentId}/confirmacion-de-pago")]
        public IActionResult ConfirmPayment(Guid paymentId)
        {
            ViewBag.PaymentId = paymentId;
            return View();
        }

        [HttpPost("{paymentId}/consolidado-de-pago")]
        public async Task<IActionResult> EndPayment(Guid paymentId, string name, string surname, string card)
        {
            var result = await _postulantService.GetCostPostulantById(paymentId);

            var result2 = await _postulantService.GetPostulantById(paymentId);
            result2.PaidAdmission = true;

            await _postulantService.UpdatePostulant(result2);

            var model = new EndPaymentViewModel
            {
                OperationStatus = "AUTORIZADO",
                NumberOfOperation = new Random().Next(1, 1000),
                CreditDebitCardNumber = card,
                CustomerName = $"{name} {surname ?? ""}",
                Currency = "Soles",
                DateOfPayment = DateTime.UtcNow,
                TotalAmount = result,
                ProductDescription = "Pago de Inscripción"
            };

            return View(model);
        }
    }
}