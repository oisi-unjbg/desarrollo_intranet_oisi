using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Area("Company")]
    [Route("empresa/convalidaciones-practicantes")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE)]
    public class InternshipRequestController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IInternshipRequestService _internshipRequestService;

        public InternshipRequestController(
            IDataTablesService dataTablesService,
            IInternshipRequestService internshipRequestService,
            UserManager<ApplicationUser> userManager,
            IUserService userService
        ) :base(userManager , userService)
        {
            _dataTablesService = dataTablesService;
            _internshipRequestService = internshipRequestService;
        }

        /// <summary>
        /// Obtiene la vista inicial de convalidaciones de practicantes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de convalidaciones
        /// </summary>
        /// <param name="careerId">Identificador de escuela</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(Guid? careerId = null, string searchValue = null)
        {
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _internshipRequestService.GetInternshipEmployeeDatatable(sentParameters, userId, careerId, searchValue);
            return Ok(result);
        }
    }
}
