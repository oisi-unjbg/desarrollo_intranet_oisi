using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.NonTeachingLoadViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN
        )]
    [Area("Admin")]
    [Route("admin/carga-no-lectiva")]
    public class NonTeachingLoadController : BaseController
    {
        private readonly ITeacherService _teacherService;
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly INonTeachingLoadDeliverableService _nonTeachingLoadDeliverableService;
        private readonly INonTeachingLoadActivityService _nonTeachingLoadActivityService;
        private readonly IUserService _userService;
        private readonly ITermService _termService;
        private readonly IAcademicDepartmentService _academicDepartmentService;

        public NonTeachingLoadController(
            ITeacherService teacherService,
            AkdemicContext context,
            IDataTablesService dataTablesService,
            INonTeachingLoadService nonTeachingLoadService,
            INonTeachingLoadDeliverableService nonTeachingLoadDeliverableService,
            INonTeachingLoadActivityService nonTeachingLoadActivityService,
            IUserService userService,
            ITermService termService,
            IAcademicDepartmentService academicDepartmentService
            )
        {
            _teacherService = teacherService;
            _context = context;
            _dataTablesService = dataTablesService;
            _nonTeachingLoadService = nonTeachingLoadService;
            _nonTeachingLoadDeliverableService = nonTeachingLoadDeliverableService;
            _nonTeachingLoadActivityService = nonTeachingLoadActivityService;
            _userService = userService;
            _termService = termService;
            _academicDepartmentService = academicDepartmentService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-docentes")]
        public async Task<IActionResult> GetTeachersDatatable(Guid termId, string search, Guid? academicDepartmentId, bool vieWAll)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersWithNonTeachingLoadDatatable(parameters, termId, search, academicDepartmentId, vieWAll);
            return Ok(result);
        }


        [HttpGet("detalle/{userId}/periodo/{termId}")]
        public async Task<IActionResult> DetailedNonTeachingLoad(string userId, Guid termId)
        {
            var user = await _userService.GetUserById(userId);
            var teacher = await _teacherService.GetAsync(user.Id);
            var term = await _termService.Get(termId);

            var model = new NonTeachingLoadViewModel
            {
                TermId = termId,
                TeacherId = userId,
                Teacher = user.FullName,
                Term = term.Name,
                UserName = user.UserName,
            };

            if (teacher.AcademicDepartmentId.HasValue)
            {
                var academicDeparment = await _academicDepartmentService.Get(teacher.AcademicDepartmentId.Value);
                model.AcademicDepartment = academicDeparment.Name;
            }

            return View(model);
        }

        [HttpGet("get-carga-docente")]
        public async Task<IActionResult> GetNonTeachingLoadDatatable(string userId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadService.GetNonTeachingLoadByTeacher(parameters, userId, termId);
            return Ok(result);
        }

        [HttpGet("get-entregables")]
        public async Task<IActionResult> NonTeachingLoadDeliverablesPartial(Guid nonTeachingLoadId)
        {
            var deliverables = await _nonTeachingLoadDeliverableService.GetNonTeachingLoadDeliverables(nonTeachingLoadId);
            return PartialView(deliverables);
        }

        [HttpGet("get-actividades")]
        public async Task<IActionResult> GetNonTeachingLoadActivityDatatable(Guid nonTeachingLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadActivityService.GetNonTeachingLoadActivitiesDatatable(parameters, nonTeachingLoadId);
            return Ok(result);
        }

        [HttpPost("validar-entregable")]
        public async Task<IActionResult> ValidateDeliverable(Guid id)
        {
            var entity = await _nonTeachingLoadDeliverableService.Get(id);
            if (entity.Status != ConstantHelpers.NON_TEACHING_LOAD_DELIVERABLE.STATUS.PENDING)
                return BadRequest("El entregable no se encuentra con estado PENDIENTE.");

            entity.Status = ConstantHelpers.NON_TEACHING_LOAD_DELIVERABLE.STATUS.APPROVED;
            await _nonTeachingLoadDeliverableService.Update(entity);

            return Ok();
        }

        [HttpPost("rechazar-entregable")]
        public async Task<IActionResult> RejectDeliverable(Guid id)
        {
            var entity = await _nonTeachingLoadDeliverableService.Get(id);
            if (entity.Status != ConstantHelpers.NON_TEACHING_LOAD_DELIVERABLE.STATUS.PENDING)
                return BadRequest("El entregable no se encuentra con estado PENDIENTE.");

            entity.Status = ConstantHelpers.NON_TEACHING_LOAD_DELIVERABLE.STATUS.REJECTED;
            await _nonTeachingLoadDeliverableService.Update(entity);

            return Ok();
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel(Guid termId, Guid? academicDepartmentId)
        {
            var query = _context.Teachers.Where(x => x.NonTeachingLoads.Any(x => x.TermId == termId)).AsNoTracking();

            if (academicDepartmentId.HasValue)
                query = query.Where(x => x.AcademicDepartmentId == academicDepartmentId);

            var dataDB = await query
            .Select(x => new
            {
                x.UserId,
                x.User.UserName,
                x.User.FullName,
                AcademicDepartment = x.AcademicDepartment.Name,
            })
            .ToListAsync();

            var nonTeacherSchedules = await _context.NonTeachingLoadSchedules.Where(x => x.NonTeachingLoad.TermId == termId)
              .Select(x => new
              {
                  starTime = x.StartTime.ToLocalTimeSpanUtc(),
                  endTime = x.EndTime.ToLocalTimeSpanUtc(),
                  x.NonTeachingLoad.TeacherId
              })
              .ToListAsync();

            var data = dataDB
                .Select(x => new
                {
                    x.UserId,
                    x.UserName,
                    x.FullName,
                    x.AcademicDepartment,
                    hours = nonTeacherSchedules.Where(y => y.TeacherId == x.UserId).Sum(y => y.endTime.Subtract(y.starTime).TotalHours).ToString("0.0")
                })
                .ToList();

            var dt = new System.Data.DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Departamento Académico");
            dt.Columns.Add("Horas Asignadas");

            foreach (var item in data)
                dt.Rows.Add(item.UserName, item.FullName, item.AcademicDepartment, item.hours);

            dt.AcceptChanges();

            var fileName = $"Listado de Docentes.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Docentes", null,4);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
