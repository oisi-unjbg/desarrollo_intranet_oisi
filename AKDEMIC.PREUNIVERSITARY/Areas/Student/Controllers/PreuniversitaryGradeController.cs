using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PRE_UNIVERSITARY_STUDENTS)]
    [Area("Student")]
    [Route("estudiante/mis-notas")]
    public class PreuniversitaryGradeController : BaseController
    {
        private readonly IPreuniversitaryUserGroupService _preuniversitaryUserGroupService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public PreuniversitaryGradeController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager, 
            IPreuniversitaryUserGroupService preuniversitaryUserGroupService,
            IPreuniversitaryTermService preuniversitaryTermService,
            IOptions<CloudStorageCredentials> storageCredentials) 
            :
            base(userManager, roleManager)
        {
            _preuniversitaryUserGroupService = preuniversitaryUserGroupService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _storageCredentials = storageCredentials;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-notas")]
        public async Task<IActionResult> GetGradesByStudentAsync()
        {
            var userId = _userManager.GetUserId(User);
            var currentTerm = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();
            var result = await _preuniversitaryUserGroupService.GetUserGroupByStudent(userId, currentTerm.Id);
            return Ok(result);
        }
    }
}