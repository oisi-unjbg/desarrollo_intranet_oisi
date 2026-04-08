using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        CORE.Helpers.ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Admin")]
    [Route("admin/rectificaciones")]
    public class RectificationController : BaseController
    {
        private readonly IAdminEnrollmentService _adminEnrollmentService;
        private readonly ICareerService _careerService;

        public RectificationController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager,
            IAdminEnrollmentService adminEnrollmentService, ICareerService careerService) : base(dataTablesService, userManager)
        {
            _adminEnrollmentService = adminEnrollmentService;
            _careerService = careerService;
        }
        /// <summary>
        /// Retorna el Index de rectificaciones de matrícula como administrador
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes que han tenido una matrícula realizada por algún coordinador o usuario
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Términoo a filtrar</param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _adminEnrollmentService.GetDataDatatable(sentParameters, search, term, career, faculty, User);
            return Ok(result);
        }
    }
}
