using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Route("admin/evaluacion-extraordinaria")]
    public class ExtraordinaryEvaluationController : BaseController
    {
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly ICareerService _careerService;

        public ExtraordinaryEvaluationController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager,
            IAcademicHistoryService academicHistoryService, ICareerService careerService) : base(dataTablesService, userManager)
        {
            _academicHistoryService = academicHistoryService;
            _careerService = careerService;
        }
        /// <summary>
        /// Vista de la gestión de evaluaciones extraordinarias
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de registros académicos del tipo Evaluación Extraordinaria
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de notas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid term, Guid faculty, Guid career, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicHistoryService.GetExtraordinaryEvaluationHistoryDatatable(sentParameters, term, faculty, career, search, User);
            return Ok(result);
        }
    }
}
