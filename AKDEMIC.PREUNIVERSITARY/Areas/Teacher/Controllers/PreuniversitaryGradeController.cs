using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.PREUNIVERSITARY.Areas.Teacher.ViewModels.PreuniversitaryGradeViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static AKDEMIC.PREUNIVERSITARY.Areas.Teacher.ViewModels.PreuniversitaryGradeViewModels.GradeViewModel;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PRE_UNIVERSITARY_TEACHERS)]
    [Area("Teacher")]
    [Route("profesor/notas")]
    public class PreuniversitaryGradeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly IPreuniversitaryGroupService _preuniversitaryGroupService;
        private readonly IUserService _userService;
        private readonly IPreuniversitaryUserGroupService _preuniversitaryUserGroupService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public PreuniversitaryGradeController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager, 
            IDataTablesService dataTablesService,
            IPreuniversitaryTermService preuniversitaryTermService,
            IPreuniversitaryGroupService preuniversitaryGroupService,
            IUserService userService,
            IPreuniversitaryUserGroupService preuniversitaryUserGroupService,
            IOptions<CloudStorageCredentials> storageCredentials) 
            : base(userManager, roleManager)
        {
            _dataTablesService = dataTablesService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _preuniversitaryGroupService = preuniversitaryGroupService;
            _userService = userService;
            _preuniversitaryUserGroupService = preuniversitaryUserGroupService;
            _storageCredentials = storageCredentials;
        }

        public async Task<IActionResult> Index()
        {
            var currentTermExist = false;
            var currentTerm = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();
            if (currentTerm != null)
            {
                currentTermExist = true;
            }
            return View(currentTermExist);
        }

        [HttpGet("calificar/{id}")]
        public async Task<ActionResult> GradeDetail(Guid id)
        {
            var data = await _preuniversitaryGroupService.Get(id);
            var result = new ToEvaluateViewModel
            {
                Id = data.Id,
                Course = data.PreuniversitaryCourse.Name,
                Group = data.Code
            };

            return View(result);
        }

        [HttpGet("obtener-cursos-grupos")]
        public async Task<IActionResult> GetCourseGroups(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var currentUser = await _userService.GetUserByClaim(User);
            var currentTerm = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();
            var result = await _preuniversitaryGroupService.GetCourseGroupByTeacherDatatable(parameters, currentTerm.Id, currentUser.Id, searchValue);
            return Ok(result);
        }

        [HttpGet("grupo-estudiantes/{id}")]
        public async Task<IActionResult> GetStudentGroups(Guid id)
        {
            var result = await _preuniversitaryUserGroupService.GetStudentGroupToTeacher(id);
            return Ok(result);
        }

        [HttpPost("guardar-notas")]
        public async Task<IActionResult> SaveGrades(ListGradeViewModel model )
        {
            if (model.ListRendered == null)
            {
                return BadRequest("No se pudo guardar las notas");
            }
            foreach (var item in model.ListRendered)
            {
                var userGroup = await _preuniversitaryUserGroupService.Get(item.Id);
                userGroup.Grade = item.Grade;
                userGroup.IsQualified = true;
                await _preuniversitaryUserGroupService.Update(userGroup);
            }
            return Ok();
        }
    }
}
