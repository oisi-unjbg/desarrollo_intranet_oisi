using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Controllers
{
    [Authorize]
    [Area("CareerDirector")]
    [Route("coordinador-academico/docentes")]
    public class TeacherController : BaseController
    {
        private readonly ITeacherService _teacherService;
        private readonly ISelect2Service _select2Service;

        public TeacherController(UserManager<ApplicationUser> userManager, ITeacherService teacherService, ICareerService careerService, ISelect2Service select2Service) : base(userManager, careerService)
        {
            _teacherService = teacherService;
            _select2Service = select2Service;
        }

        /// <summary>
        /// Retorna la lista de docentes en base a su condición(opcional) en formato select2.
        /// </summary>
        /// <returns></returns>
        [HttpGet("select/get")]
        public async Task<IActionResult> GetTeachersSelect()
        {
            var user = await GetCurrentUserAsync();

            var result = await _teacherService.GetAllAsSelect2ClientSide(coordinatorId: user.Id);

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de docentes para ser usado en select server-side
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("select/get-server-side")]
        public async Task<IActionResult> GetTeachersSelectServerSide()
        {
            var _params = _select2Service.GetRequestParameters();
            var _search = _select2Service.GetSearchTerm();
            return Ok(await _teacherService.GetTeachersSelect2(_params, _search,null,null,User));
        }
    }
}
