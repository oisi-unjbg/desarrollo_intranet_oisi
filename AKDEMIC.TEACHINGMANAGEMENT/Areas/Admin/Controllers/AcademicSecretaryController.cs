using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicSecretaryViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/secretarios-academicos")]
    public class AcademicSecretaryController : BaseController
    {
        private readonly ITeacherService _teacherService;
        private readonly IFacultyService _facultyService;
        private readonly IAcademicSecretaryService _academicSecretaryService;
        private readonly IUserService _userService;

        public AcademicSecretaryController(UserManager<ApplicationUser> userManager, ITeacherService teacherService, IFacultyService facultyService, IAcademicSecretaryService academicSecretaryService, IUserService userService) : base(userManager)
        {
            _teacherService = teacherService;
            _facultyService = facultyService;
            _academicSecretaryService = academicSecretaryService;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetAcademicSecretaries(Guid? facultyId)
            => Ok(await _academicSecretaryService.GetAllAsModelA(facultyId));

        [HttpGet("get")]
        public async Task<IActionResult> GetAcademicSecretary(Guid id)
            => Ok(await _academicSecretaryService.GetAsModelB(id));

        [HttpPost("nuevo")]
        public async Task<IActionResult> NewAcademicSecretary(NewAcademicSecretaryViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Completas los campos indicados.");

            var teacherId = model.TeacherId.ToString();

            if (model.TeacherId.ToString().Substring(0, 1) != "{")
                teacherId = "{" + model.TeacherId.ToString() + "}";

            var user = await _userService.Get(teacherId);

            if (user is null)
                return BadRequest("El profesor indicado se encuentra temporalmente inhabilitado.");

            var isAlreadyAssigned = await _academicSecretaryService.AnyByTeacherIdAndFacultyId(model.TeacherId, model.FacultyId);
            var totalAssigned = await _academicSecretaryService.CountByTeacherId(model.TeacherId);

            if (isAlreadyAssigned)
                return BadRequest("El secretario académico está actualmente asignado a la facultad indicada.");

            if (totalAssigned >= 1)
                return BadRequest("El secretario académico está actualmente asignado a una facultad.");


            if (!await _userManager.IsInRoleAsync(user, ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var assignToRoleResult = await _userManager.AddToRoleAsync(user, ConstantHelpers.ROLES.ACADEMIC_SECRETARY);
                if (!assignToRoleResult.Succeeded)
                    return BadRequest("No se pudo completar el proceso.");
            }

            await _academicSecretaryService.InsertAsync(new ENTITIES.Models.TeachingManagement.AcademicSecretary
            {
                TeacherId = model.TeacherId,
                FacultyId = model.FacultyId
            });

            return Ok("El secretario académico ha sido asignado a la facultad.");
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateAcademicSecretary(NewAcademicSecretaryViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Completas los campos indicados.");

            var user = await _userService.Get($"{model.TeacherId}");

            if (user is null)
                return BadRequest("El profesor indicado se encuentra temporalmente inhabilitado.");

            var academicSecretary = await _academicSecretaryService.GetAsync(model.Id);
            var totalAssigned = await _academicSecretaryService.CountByTeacherId(model.TeacherId);

            if (totalAssigned > 1)
                return BadRequest("El secretario académico está actualmente asignado a una facultad.");

            if (academicSecretary is null)
                return BadRequest("Ha ocurrido un error en el proceso.");

            academicSecretary.FacultyId = model.FacultyId;
            await _academicSecretaryService.UpdateAsync(academicSecretary);

            return Ok("El secretario académico ha sido re-asignado a la facultad.");
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteAcademicSecretary(Guid id)
        {
            var academicSecretary = await _academicSecretaryService.GetAsync(id);

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == $"{academicSecretary.TeacherId}");

            await _academicSecretaryService.DeleteAsync(academicSecretary);

            var result = await _userManager.RemoveFromRoleAsync(user, ConstantHelpers.ROLES.ACADEMIC_SECRETARY);
            if (!result.Succeeded)
                return BadRequest("Ha ocurrido un error interno.");
            return Ok();
        }

        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers()
            => Ok(await _teacherService.GetAllAsSelect2ClientSide());

        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties()
            => Ok(await _facultyService.GetAllAsSelect2ClientSide());
    }
}
