using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Areas.Admin.Models.TeacherAbsencesViewModels;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/docentes-inasistencias")]
    public class TeacherAbsencesController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public TeacherAbsencesController(
            ITeacherService teacherService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _teacherService = teacherService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(Guid? termId = null, Guid? academicDepartmentId = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeacherClassAttendanceDatatable(sentParameters, termId, academicDepartmentId, search);
            return Ok(result);
        }
    }
}