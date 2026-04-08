using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Area("Company")]
    [Route("empresa/alumnos-trabajando")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE)]
    public class StudentWorkingController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentExperienceService _studentExperienceService;
        private readonly ICompanyService _companyService;

        public StudentWorkingController(
           IDataTablesService dataTablesService,
           IStudentExperienceService studentExperienceService,
           ICompanyService companyService,
           UserManager<ApplicationUser> userManager
       ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _studentExperienceService = studentExperienceService;
            _companyService = companyService;
        }

        /// <summary>
        /// Obtiene la vista inicial de alumnos trabajando
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de alumnos activos trabajando
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de escuela</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-alumnos-activos-trabajando")]
        public async Task<IActionResult> GetStudentWorking(string searchValue, Guid? careerId)
        {
            var userId = _userManager.GetUserId(User);
            var company = await _companyService.GetByUserId(userId);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentExperienceService.GetStudentWorkingDatatable(sentParameters, company.Id, careerId, searchValue);
            return Ok(result);
        }
    }
}
