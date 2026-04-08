using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("DocumentReception")]
    [Route("mesa-partes/tramites/externos/usuarios")]
    public class UserExternalProcedureController : BaseController
    {

        private readonly IExternalProcedureService _externalProcedureService;
        private readonly IPaymentService _paymentService;
        private readonly ITermService _termService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;

        public UserExternalProcedureController(
            UserManager<ApplicationUser> userManager,
            IExternalProcedureService externalProcedureService,
            IPaymentService paymentService,
            ITermService termService,
            IUserExternalProcedureService userExternalProcedureService
        ) : base(userManager)
        {
            _externalProcedureService = externalProcedureService;
            _paymentService = paymentService;
            _termService = termService;
            _userExternalProcedureService = userExternalProcedureService;

        }

        /// <summary>
        /// Método para crear un trámite externo
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite externo</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateUserExternalProcedure(UserExternalProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var externalProcedure = await _externalProcedureService.Get(model.ExternalProcedureId);
            var term = await _termService.GetTermByDateTime(DateTime.Now.ToUniversalTime());
            var user = await _userManager.GetUserAsync(User);
            var userExternalProcedure = new UserExternalProcedure
            {
                DependencyId = model.DependencyId,
                ExternalProcedureId = model.ExternalProcedureId,
                ExternalUserId = model.ExternalUserId,
                TermId = term?.Id,
                Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED
            };

            var externalProcedureCost = externalProcedure.Cost;
            var igvAmount = externalProcedureCost * ConstantHelpers.PAYMENT.IGV;

            await _userExternalProcedureService.Insert(userExternalProcedure);

            if (externalProcedureCost != 0)
            {
                var payment = new Payment
                {
                    EntityId = userExternalProcedure.Id,
                    Description = externalProcedure.Name,
                    IgvAmount = igvAmount,
                    SubTotal = externalProcedureCost,
                    Total = externalProcedureCost + igvAmount,
                    Type = ConstantHelpers.PAYMENT.TYPES.EXTERNAL_PROCEDURE
                };

                await _paymentService.Insert(payment);

                userExternalProcedure.PaymentId = payment.Id;
            }

            await _userExternalProcedureService.Update(userExternalProcedure);

            return Ok();
        }
    }
}
