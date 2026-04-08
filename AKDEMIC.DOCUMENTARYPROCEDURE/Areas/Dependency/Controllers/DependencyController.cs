using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/dependencias")]
    public class DependencyController : BaseController
    {
        private readonly ISelect2Service _select2Service;
        private readonly IDependencyService _dependencyService;
        private readonly IConfigurationService _configurationService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly AkdemicContext _context;

        public DependencyController(
            UserManager<ApplicationUser> userManager, 
            ISelect2Service select2Service, 
            IDependencyService dependencyService, 
            IConfigurationService configurationService, 
            IUserDependencyService userDependencyService,
            AkdemicContext context
            ) : base(userManager)
        {
            _select2Service = select2Service;
            _dependencyService = dependencyService;
            _configurationService = configurationService;
            _userDependencyService = userDependencyService;
            _context = context;
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [Route("get")]
        public async Task<IActionResult> GetDependencies()
        {
            var result = await _dependencyService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias asociadas a un trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get")]
        public async Task<IActionResult> GetDependenciesByProcedure(Guid pid)
        {
            var result = await _dependencyService.GetDependenciesByProcedure(pid);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias asociadas a un trámite interno
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="ipid">Identificador del trámite interno</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/internos/{ipid}/tramites/internos/usuarios/select2/get")]
        public async Task<IActionResult> GetUserInternalProcedureDependenciesByInternalProcedure(string searchValue, Guid ipid)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetUserInternalProcedureDependenciesSelect2ByInternalProcedure(requestParameters, ipid, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencia con los datos de la dependencia padre
        /// </summary>
        /// <param name="searchValue">Textó de ´busqueda</param>
        /// <returns>Retorna un OK</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetDependenciesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetDependeciesHigher(requestParameters, searchValue);
            //var result = await _dependencyService.GetDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias asociadas al usuario logueado
        /// </summary>
        /// <param name="searchValue">Texto de búqueda</param>
        /// <returns>Retorna un OK</returns>
        [Route("select2/config/get")]
        public async Task<IActionResult> GetDependenciesConfigSelect2(string searchValue)
        {
            var userId = _userManager.GetUserId(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == userId).ToListAsync();

            var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var dependencyClaimId = Guid.Parse(userDependencyId);

            var requestParameters = _select2Service.GetRequestParameters();
            var derivationTypeConfiguration = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.DocumentaryProcedureManagement.DERIVATION_CONFIGURATION);
            var derivationTypeConfigurationValue = bool.Parse(derivationTypeConfiguration);
            var result = await _dependencyService.GetDependenciesSelect2Configuration(requestParameters, null, derivationTypeConfigurationValue, searchValue ?? requestParameters.SearchTerm, dependencyClaimId);

            return Ok(result);
        }
    }
}
