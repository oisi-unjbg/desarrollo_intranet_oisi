using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/pagos-por-estudiante")]
    public class PreuniversitaryPaymentByStudentReportController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _datatableService;
        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;

        public PreuniversitaryPaymentByStudentReportController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager, 
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService datatableService,
            IPreuniversitaryPostulantService preuniversitaryPostulantService) 
            
            : base(userManager, roleManager)
        {
            _storageCredentials = storageCredentials;
            _datatableService = datatableService;
            _preuniversitaryPostulantService = preuniversitaryPostulantService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("detalle/{id}")]
        public IActionResult Details(Guid id)
        {
            return View(id);
        }

        [HttpGet("postulantes-periodo/{termId}")]
        public async Task<IActionResult> GetPostulanPayments(string searchValue, Guid termId)
        {
            var parameters = _datatableService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPostulantPaymentDatatable(parameters, termId, searchValue);
            return Ok(result);
        }

        [HttpGet("postulantes-pagos/detalle/{id}")]
        public async Task<IActionResult> PaymentDetails(Guid guid)
        {
            var parameters = _datatableService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPaymentDetailsDatatable(parameters ,guid);
            return Ok(result);
        }
    }
}