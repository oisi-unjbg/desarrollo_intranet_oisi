using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExoneratePaymentViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.EXONERATE_PAYMENT)]
    [Area("Treasury")]
    [Route("tesoreria/exoneracion-pagos")]
    public class ExoneratePaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly IStudentUserProcedureService _studentUserProcedureService;
        private readonly IStudentService _studentService;
        private readonly ITermService _termService;
        private readonly ICareerEnrollmentShiftService _careerEnrollmentShiftService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IExoneratePaymentService _exoneratePaymentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISelect2Service _select2Service;
        private readonly IUserService _userService;

        public ExoneratePaymentController(UserManager<ApplicationUser> userManager,
            IPaymentService paymentService,
            IUserProcedureService userProcedureService,
            IProcedureService procedureService,
            IStudentUserProcedureService studentUserProcedureService,
            IStudentService studentService,
            ITermService termService,
            ICareerEnrollmentShiftService careerEnrollmentShiftService,
            IEnrollmentTurnService enrollmentTurnService,
            IExoneratePaymentService exoneratePaymentService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ISelect2Service select2Service,
            IUserService userService) : base(userManager)
        {
            _paymentService = paymentService;
            _userProcedureService = userProcedureService;
            _procedureService = procedureService;
            _studentUserProcedureService = studentUserProcedureService;
            _studentService = studentService;
            _termService = termService;
            _careerEnrollmentShiftService = careerEnrollmentShiftService;
            _enrollmentTurnService = enrollmentTurnService;
            _exoneratePaymentService = exoneratePaymentService;
            _storageCredentials = storageCredentials;
            _select2Service = select2Service;
            _userService = userService;
        }
        /// <summary>
        /// Vista inicial de la gestión de exoneración de pagos
        /// </summary>
        /// <returns>Vista inical</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Método para buscar usuarios del sistema en base a un término ingresado
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de usuarios</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var sentParameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersTreasurySelect2(sentParameters, term);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Retorna la información del usuario según el código ingresado
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Objeto con la información del usuario</returns>
        [HttpGet("usuario/{code}/valida")]
        public async Task<IActionResult> GetUserInfo(string code)
        {
            var user = await _userManager.FindByNameAsync(code);
            if (user == null) return BadRequest("El usuario no existe");

            return Ok(new
            {
                id = user.Id,
                code = user.NormalizedUserName,
                name = user.FullName,
                dni = user.Dni,
                type = 1
            });
        }
        /// <summary>
        /// Retorna la lista de pagos pendientes del usuario
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Objeto con la lista de pagos pendientes</returns>
        [HttpGet("usuario/{code}/get")]
        public async Task<IActionResult> GetPendingPayments(string code)
        {
            var data = await _paymentService.GetPendingPayments(code);

            var result = data.Select(x => new
            {
                id = x.Id,
                type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                concept = x.IsPartialPayment ? $"{x.Description} - Pago Parcial" : x.Description,
                totalamount = x.IsPartialPayment ? (x.Total - x.Payments.Sum(y => y.Total) * 1.00M) : x.Total * 1.00M,
                discount = x.Discount,
                isPartialPayment = x.IsPartialPayment,
                issueDate = x.IssueDate.ToShortDateString(),
                isConcept = ConstantHelpers.PAYMENT.TYPES.CONCEPT == x.Type
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Método para exonerar al usuario de la deuda pendiente
        /// </summary>
        /// <param name="model">Modelo con los datos del pago a exonerar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("exonerar")]
        public async Task<IActionResult> ExoneratePayments(ExonerationViewModel model)
        {
            var payments = await _paymentService.GetPaymentByListPaymentGuid(model.Payments);

            foreach (var payment in payments)
            {
                payment.WasExonerated = true;
                payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                payment.OperationType = ConstantHelpers.PAYMENT.OperationType.EXONERATED;
                payment.Total = 0.00M;
                payment.SubTotal = 0.00M;
                payment.IgvAmount = 0.00M;
                payment.Discount = 0.00M;
                payment.PaymentDate = DateTime.UtcNow;

                //Verificar si existe un tramite asociado al pago
                if (payment.Type == ConstantHelpers.PAYMENT.TYPES.PROCEDURE && payment.EntityId.HasValue)
                {
                    var userProcedure = await _userProcedureService.Get(payment.EntityId.Value);

                    if (userProcedure != null)
                    {
                        var procedure = await _procedureService.Get(userProcedure.ProcedureId);

                        if (userProcedure.StudentUserProcedureId.HasValue && procedure.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC)
                        {
                            var studentUserProcedure = await _studentUserProcedureService.Get(userProcedure.StudentUserProcedureId.Value);

                            var result = await _studentService.ExecuteProcedureActivity(User, userProcedure, studentUserProcedure);
                        }

                        if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
                        {
                            if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.PENDING_PAYMENT)
                                userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.REQUESTED;

                        }
                        else
                        {
                            if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.PENDING_PAYMENT)
                                userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED;
                        }

                        payment.WasBankPaymentUsed = true;
                    }
                }

            }

            var exoneratePayment = new ExoneratePayment
            {
                Observations = model.Observations,
                UserId = model.UserId
            };

            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.EXONERATED_PAYMENTS,
                        Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ECONOMICMANAGEMENT);

                exoneratePayment.File = fileUrl;
            }

            await _exoneratePaymentService.Insert(exoneratePayment);
            return Ok();
        }
    }
}
