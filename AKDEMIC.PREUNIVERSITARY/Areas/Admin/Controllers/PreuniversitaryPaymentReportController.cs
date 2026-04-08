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
    [Route("admin/reporte-deudas-pagos")]
    public class PreuniversitaryPaymentReportController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;
        private readonly IDataTablesService _dataTablesService;

        public PreuniversitaryPaymentReportController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager, 
            IOptions<CloudStorageCredentials> storageCredentials,
            IPreuniversitaryPostulantService preuniversitaryPostulantService,
            IDataTablesService dataTablesService
            ) : base(userManager, roleManager)
        {
            _storageCredentials = storageCredentials;
            _preuniversitaryPostulantService = preuniversitaryPostulantService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("postulantes-pagos/{termId}")]
        public async Task<IActionResult> GetPostulanPayments(string searchValue, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPostulantPaymentDatatable_V2(parameters, termId, searchValue);
            return Ok(result);
        }
    }
}