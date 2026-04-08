using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryScheduleViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/horarios")]
    public class PreuniversitaryScheduleController : BaseController
    {
        private readonly IPreuniversitaryGroupService _preuniversitaryGroupService;
        private readonly IPreuniversitaryCourseService _preuniversitaryCourseService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly IPreuniversitaryScheduleService _preuniversitaryScheduleService;

        public PreuniversitaryScheduleController(
            IPreuniversitaryGroupService preuniversitaryGroupService,
            IPreuniversitaryCourseService preuniversitaryCourseService,
            IDataTablesService dataTablesService,
            IPreuniversitaryTermService preuniversitaryTermService,
            IPreuniversitaryScheduleService preuniversitaryScheduleService
            )
        {
            _preuniversitaryGroupService = preuniversitaryGroupService;
            _preuniversitaryCourseService = preuniversitaryCourseService;
            _dataTablesService = dataTablesService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _preuniversitaryScheduleService = preuniversitaryScheduleService;
        }

        public IActionResult Index() => View();

        [HttpGet("curso/{courseId}/periodo/{termId}/grupo/{groupId}")]
        public async Task<IActionResult> Edit(Guid courseId, Guid termId, Guid groupId)
        {
            var data = await _preuniversitaryGroupService.Get(groupId);

            var model = new EditCourseViewModel
            {
                Id = data.Id,
                Group = data.Code,
                Code = data.PreuniversitaryCourse.Code,
                Name = data.PreuniversitaryCourse.Name
            };

            return View(model);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid preuniversitaryTermId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryCourseService.GetCoursesToScheduleDatatable(parameters, preuniversitaryTermId);
            return Ok(result);
        }

        [HttpGet("curso/{courseId}/periodo/{termId}/grupos/get")]
        public async Task<IActionResult> GetGroups(Guid courseId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryGroupService.GetGroupsDatatable(parameters, courseId, termId);
            return Ok(result);
        }

        [HttpGet("curso/{courseId}/periodo/{termId}/grupos/{groupId}/get")]
        public async Task<IActionResult> GetGroup(Guid courseId, Guid termId, Guid groupId)
        {
            if (groupId == Guid.Empty)
                return BadRequest($"Grupo con '{groupId}' no encontrado.");

            var data = await _preuniversitaryGroupService.Get(groupId);

            var result = new
            {
                id = data.Id,
                code = data.Code,
                teacherId = data.TeacherId,
                capacity = data.Capacity
            };

            return Ok(result);
        }

        [HttpPost("curso/{courseId}/periodo/{termId}/grupos/crear/post")]
        public async Task<IActionResult> CreateGroup(Guid courseId, Guid termId, PreuniversitaryGroupViewModel model)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var group = new PreuniversitaryGroup
            {
                Code = model.Code,
                PreuniversitaryCourseId = courseId,
                PreuniversitaryTermId = termId,
                TeacherId = model.TeacherId,
                Capacity = model.Capacity
            };
            await _preuniversitaryGroupService.Insert(group);
            return Ok();
        }

        [HttpPost("curso/{courseId}/periodo/{termId}/grupos/editar/post")]
        public async Task<IActionResult> EditGroup(Guid courseId, Guid termId, [Bind(Prefix = "Edit")]PreuniversitaryGroupViewModel model)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!model.Id.HasValue || model.Id == Guid.Empty)
                return BadRequest($"Grupo con Id '{model.Id}' no encontrado.");
            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");
            var group = await _preuniversitaryGroupService.Get(model.Id.Value);
            group.Code = model.Code;
            group.TeacherId = model.TeacherId;
            group.Capacity = model.Capacity;
            await _preuniversitaryGroupService.Update(group);
            return Ok();
        }

        [HttpPost("curso/{courseId}/periodo/{termId}/grupos/eliminar/post")]
        public async Task<IActionResult> DeleteGroup(Guid courseId, Guid termId, Guid id)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var group = await _preuniversitaryGroupService.Get(id);
            await _preuniversitaryGroupService.Delete(group);
            return Ok();
        }

        [HttpGet("curso/{courseId}/periodo/{termId}/grupo/{groupId}/horarios/get")]
        public async Task<IActionResult> GetSchedules(Guid courseId, Guid termId, Guid groupId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryScheduleService.GetSchedulesDatatable(parameters, courseId, termId, groupId);
            return Ok(result);
        }

        [HttpGet("curso/{courseId}/periodo/{termId}/grupo/{groupId}/horarios/{scheduleId}/get")]
        public async Task<IActionResult> GetSchedule(Guid courseId, Guid termId, Guid groupId, Guid scheduleId)
        {
            if (scheduleId == Guid.Empty)
                return BadRequest($"Horario con '{scheduleId}' no encontrado.");
            var data = await _preuniversitaryScheduleService.Get(scheduleId);

            var result = new
            {
                id = data.Id,
                dayOfWeek = data.DayOfWeek,
                startTime = data.StartTime.ToLocalDateTimeFormatUtc(),
                endTime = data.EndTime.ToLocalDateTimeFormatUtc(),
                groupId = data.PreuniversitaryGroupId,
                classroomId = data.ClassroomId,
                buildingId = data.Classroom.BuildingId,
                campusId = data.Classroom.Building.CampusId
            };

            return Ok(result);
        }

        [HttpPost("curso/{courseId}/periodo/{termId}/grupo/{groupId}/horarios/crear/post")]
        public async Task<IActionResult> CreateSchedule(Guid courseId, Guid termId, Guid groupId, [Bind(Prefix = "Add")]PreuniversitaryScheduleViewModel model)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (groupId == Guid.Empty)
                return BadRequest($"Grupo con Id '{groupId}' no encontrado.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);
            if (std >= etd)
                return BadRequest("Rango de tiempo no válido.");
            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            if(await _preuniversitaryScheduleService.AnyGroupIdByDayOfWeekAndTimeConflict(groupId,model.DayOfWeek,st,et))
                return BadRequest("El horario se cruza con otro.");

            var classroomConflicted = await _preuniversitaryScheduleService.GetClassroomConflicted(model.ClassroomId, model.DayOfWeek, st, et);

            if (classroomConflicted != null)
                return BadRequest($"El salón está ocupado en dicho rango de horas por el grupo {classroomConflicted.PreuniversitaryGroup.Code} del curso {classroomConflicted.PreuniversitaryGroup.PreuniversitaryCourse.Name}");

            var group = await _preuniversitaryGroupService.Get(groupId);

            var teacherConflicted = await _preuniversitaryScheduleService.GetTeacherConflicted(group.TeacherId, model.DayOfWeek, st, et);

            if (teacherConflicted != null)
                return BadRequest($"El profesor está ocupado en dicho rango de horas por el grupo {teacherConflicted.PreuniversitaryGroup.Code} del curso {teacherConflicted.PreuniversitaryGroup.PreuniversitaryCourse.Name}");

            var schedule = new PreuniversitarySchedule
            {
                ClassroomId = model.ClassroomId,
                EndTime = et,
                StartTime = st,
                DayOfWeek = model.DayOfWeek,
                PreuniversitaryGroupId = groupId,
            };

            await _preuniversitaryScheduleService.Insert(schedule);
            return Ok();
        }

        [HttpPost("curso/{courseId}/periodo/{termId}/grupo/{groupId}/horarios/editar/post")]
        public async Task<IActionResult> EditSchedule(Guid courseId, Guid termId, Guid groupId, [Bind(Prefix = "Edit")]PreuniversitaryScheduleViewModel model)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (groupId == Guid.Empty)
                return BadRequest($"Grupo con Id '{groupId}' no encontrado.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);

            if (std >= etd)
                return BadRequest("Rango de tiempo no válido.");
            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            if(await _preuniversitaryScheduleService.AnyGroupIdByDayOfWeekAndTimeConflict(groupId,model.DayOfWeek,st,et,model.Id))
                return BadRequest("El horario se cruza con otro.");

            var classroomConflicted = await _preuniversitaryScheduleService.GetClassroomConflicted(model.ClassroomId, model.DayOfWeek, st, et, model.Id);

            if (classroomConflicted != null)
                return BadRequest($"El salón está ocupado en dicho rango de horas por el grupo {classroomConflicted.PreuniversitaryGroup.Code} del curso {classroomConflicted.PreuniversitaryGroup.PreuniversitaryCourse.Name}");

            var group = await _preuniversitaryGroupService.Get(groupId);

            var teacherConflicted = await _preuniversitaryScheduleService.GetTeacherConflicted(group.TeacherId, model.DayOfWeek, st, et, model.Id);

            if (teacherConflicted != null)
                return BadRequest($"El profesor está ocupado en dicho rango de horas por el grupo {teacherConflicted.PreuniversitaryGroup.Code} del curso {teacherConflicted.PreuniversitaryGroup.PreuniversitaryCourse.Name}");

            var schedule = await _preuniversitaryScheduleService.Get(model.Id.Value);
            schedule.EndTime = et;
            schedule.StartTime = st;
            schedule.DayOfWeek = model.DayOfWeek;
            schedule.ClassroomId = model.ClassroomId;
            schedule.PreuniversitaryGroupId = groupId;

            await _preuniversitaryScheduleService.Update(schedule);
            return Ok();
        }

        [HttpPost("curso/{courseId}/periodo/{termId}/grupo/{groupId}/horarios/eliminar/post")]
        public async Task<IActionResult> DeleteSchedule(Guid courseId, Guid termId, Guid groupId, Guid id)
        {
            if (courseId == Guid.Empty)
                return BadRequest($"Curso preuniversitario con Id '{courseId}' no encontrado.");
            if (termId == Guid.Empty)
                return BadRequest($"Período preuniversitario con Id '{termId}' no encontrado.");
            if (groupId == Guid.Empty)
                return BadRequest($"Grupo preuniversitario con Id '{groupId}' no encontrado.");
            if (id == Guid.Empty)
                return BadRequest($"Horario preuniversitario con Id '{id}' no encontrado.");

            var term = await _preuniversitaryTermService.Get(termId);
            if (term.IsFinished)
                return BadRequest($"No se puede modificar para un período finalizado.");

            var schedule = await _preuniversitaryScheduleService.Get(id);
            await _preuniversitaryScheduleService.Delete(schedule);
            return Ok();
        }
    }
}
