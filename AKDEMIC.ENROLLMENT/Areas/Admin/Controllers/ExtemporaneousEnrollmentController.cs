using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Route("admin/matricula-extemporanea")]
    public class ExtemporaneousEnrollmentController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IConfigurationService _configurationService;
        private readonly IConceptService _conceptService;
        private readonly IUserProcedureService _userProcedureService;

        public ExtemporaneousEnrollmentController(ICareerService careerService,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService, IConceptService conceptService, IUserProcedureService userProcedureService) : base()
        {
            _careerService = careerService;
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
            _conceptService = conceptService;
            _userProcedureService = userProcedureService;
        }
        /// <summary>
        /// Retorna la vista de la gestion de matrículas extemporaneas
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de solicitudes de matrícula extemporánea
        /// </summary>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var isIntegrated = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM));

            if (isIntegrated)
            {
                var result = await _userProcedureService.GetExtemporaneousEnrollmentDatatableServerSide(parameters, User);
                return Ok(result);
            }
            else
            {
                var result = await _conceptService.GetExtemporaneousEnrollmentDatatableServerSide(parameters, User);
                return Ok(result);
            }
        }
    }
}
