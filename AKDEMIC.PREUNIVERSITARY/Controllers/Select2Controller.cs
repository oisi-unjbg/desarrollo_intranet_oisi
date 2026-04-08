using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Controllers
{
    [Authorize]
    [ApiController]
    [Route("select2")]
    public class Select2Controller : ControllerBase
    {
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly IClassroomService _classroomService;
        private readonly IBuildingService _buildingService;
        private readonly ICampusService _campusService;
        private readonly ISelect2Service _select2Service;

        public Select2Controller(
            IPreuniversitaryTermService preuniversitaryTermService,
            ITeacherService teacherService,
            IUserService userService,
            IClassroomService classroomService,
            IBuildingService buildingService,
            ICampusService campusService,
            ISelect2Service select2Service
            )
        {
            _preuniversitaryTermService = preuniversitaryTermService;
            _teacherService = teacherService;
            _userService = userService;
            _classroomService = classroomService;
            _buildingService = buildingService;
            _campusService = campusService;
            _select2Service = select2Service;
        }

        [HttpGet("periodos")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _preuniversitaryTermService.GetPreunviersitaryTermSelect2ClientSide();
            var selected = await _preuniversitaryTermService.GetCurrentPreuniversitaryTerm();
            return Ok(new { items = result, selected });
        }

        [HttpGet("profesores")]
        public async Task<IActionResult> GetTeachers()
        {
            var result = await _teacherService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        [HttpGet("profesores-preuniversitarios")]
        public async Task<IActionResult> GetPreuniversitaryTeachers()
        {
            var result = await _userService.GetUsersByRolesSelect2ClientSide(new List<string> { ConstantHelpers.ROLES.PRE_UNIVERSITARY_TEACHERS });
            return Ok(new { items = result });
        }

        [HttpGet("aulas")]
        public async Task<IActionResult> GetClassrooms(Guid? buildingId = null, Guid? campusId = null)
        {
            var result = await _classroomService.GetClassroomsSelect2ClientSide(buildingId, campusId);
            return Ok(new { items = result });
        }

        [HttpGet("aulas/v2")]
        public async Task<IActionResult> GetClassroomsV2()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _classroomService.GetClassroomSelect2(parameters, parameters.SearchTerm);
            return Ok(result);
        }

        [HttpGet("pabellones")]
        public async Task<IActionResult> GetBuildings(Guid? campusId = null)
        {
            var result = await _buildingService.GetBuildingsSelect2ClientSide(campusId);
            return Ok(new { items = result });
        }

        [HttpGet("sedes")]
        public async Task<IActionResult> GetCampus()
        {
            var result = await _campusService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }
    }
}
