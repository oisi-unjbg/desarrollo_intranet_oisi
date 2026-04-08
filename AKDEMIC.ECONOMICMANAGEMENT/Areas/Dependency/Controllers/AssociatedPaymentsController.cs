using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("seguimiento-tramites")]
    public class AssociatedPaymentsController : BaseController
    {
        private readonly IUserDependencyService _userDependencyService;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IPaymentService _paymentService;
        public AssociatedPaymentsController(
            IUserDependencyService userDependencyService,
            IProcedureDependencyService procedureDependencyService,
            IUserProcedureService userProcedureService,
            IPaymentService paymentService,
            UserManager<ApplicationUser> userManager) : base(userManager)
        {
            _userDependencyService = userDependencyService;
            _procedureDependencyService = procedureDependencyService;
            _userProcedureService = userProcedureService;
            _paymentService = paymentService;
        }
        /// <summary>
        /// Vista del seguimiento de trámites asociados a pagos en el sistema
        /// </summary>
        /// <returns>Vista inicial de seguimiento de trámites</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de pagos asociados a trámites en el sistema
        /// </summary>
        /// <param name="status">Estado del pago</param>
        /// <returns>Objeto con lista de pagos</returns>
        [HttpGet("pagos-asociados")]
        public async Task<IActionResult> AssociatedPaymentsGet(byte? status)
        {
            var userId = GetUserId();

            var result = await _paymentService.GetAssociatePaymentsGet(userId, status);

            return Ok(result);

        }
    }
}
