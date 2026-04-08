using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Teacher.ViewModels.PreuniversitaryAssistanceViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PRE_UNIVERSITARY_TEACHERS)]
    [Area("Teacher")]
    [Route("profesor/asistencia")]
    public class PreuniversitaryAssistanceController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IPreuniversitaryScheduleService _preuniversitaryScheduleService;
        private readonly IPreuniversitaryTemaryService _preuniversitaryTemaryService;
        private readonly IPreuniversitaryAssistanceService _preuniversitaryAssistanceService;

        public PreuniversitaryAssistanceController(
            IUserService userService,
            IPreuniversitaryScheduleService preuniversitaryScheduleService,
            IPreuniversitaryTemaryService preuniversitaryTemaryService,
            IPreuniversitaryAssistanceService preuniversitaryAssistanceService
            )
        {
            _userService = userService;
            _preuniversitaryScheduleService = preuniversitaryScheduleService;
            _preuniversitaryTemaryService = preuniversitaryTemaryService;
            _preuniversitaryAssistanceService = preuniversitaryAssistanceService;
        }

        public async Task<IActionResult> Index()
        {
            var currentDayOfWeek = DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek == DayOfWeek.Sunday
                ? ConstantHelpers.WEEKDAY.SUNDAY : ((byte)DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek - 1);

            //var user = await GetCurrentUserAsync();
            var user = await _userService.GetUserByClaim(User);
            var data = await _preuniversitaryScheduleService.GetScheduleToTeacher(user.Id, currentDayOfWeek);

            var model = new PreuniversitaryClassViewModel();

            if (data != null)
            {
                model.Id = data.Id;
                model.Course = data.PreuniversitaryGroup.PreuniversitaryCourse.FullName;
                model.Group = data.PreuniversitaryGroup.Code;
                model.DateTime = $"{DateTime.UtcNow.ToLocalDateFormat()} {data.StartTime.ToLocalDateTimeFormatUtc()} - {data.EndTime.ToLocalDateTimeFormatUtc()}";

                var nextCurrentOfWeek = await _preuniversitaryScheduleService.GetNextCurrentOfWeek(user.Id, currentDayOfWeek);

                if (nextCurrentOfWeek != null)
                {
                    var msg = "No se encuentra en un horario para la toma de asistencia.";
                    var subMsg = "";
                    if (nextCurrentOfWeek != null)
                    {
                        var diff = nextCurrentOfWeek.StartTime + new TimeSpan(nextCurrentOfWeek.DayOfWeek - currentDayOfWeek, 0, 0, 0) - DateTime.UtcNow.TimeOfDay;
                        if (diff.Hours == 0)
                        {
                            subMsg = $"{diff.Minutes}{(diff.Minutes > 1 ? "minutos" : "minuto")}";
                        }
                        else if (diff.Days == 0)
                        {
                            subMsg = $"{diff.Hours}{(diff.Hours > 1 ? "horas" : "hora")}";
                            if (diff.Minutes != 0)
                            {
                                subMsg += $" y {diff.Minutes}{(diff.Minutes > 1 ? "minutos" : "minuto")}";
                            }
                        }
                        else if (diff.Days > 0)
                        {
                            subMsg = $"{diff.Days}{(diff.Days > 1 ? "día" : "días")}";
                        }
                        msg += $" Su siguiente clase será en {subMsg}. Día: {ConstantHelpers.WEEKDAY.VALUES[nextCurrentOfWeek.DayOfWeek]}";
                    }
                    return View("NoCurrentSession", msg);
                }
            }

            return View(model);
        }

        [HttpGet("temarios")]
        public async Task<IActionResult> GetTemaryByCourse()
        {
            var currentDayOfWeek = DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek == DayOfWeek.Sunday
                ? ConstantHelpers.WEEKDAY.SUNDAY : ((byte)DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek - 1);

            var user = await _userService.GetUserByClaim(User);

            var schedule = await _preuniversitaryScheduleService.GetScheduleToTemaries(user.Id, currentDayOfWeek);

            var result = await _preuniversitaryTemaryService.GetTemariesListByCourseIdAndTermId(schedule.PreuniversitaryGroup.PreuniversitaryCourseId, schedule.PreuniversitaryGroup.PreuniversitaryTermId);

            var assistance = await _preuniversitaryAssistanceService.GetByScheduleAndCurrentDate(schedule.Id);

            return Ok(new { items = result, selected = assistance != null ? assistance.PreuniversitaryTemaryId : (Guid?)null });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetStudents()
        {
            var currentDayOfWeek = DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek == DayOfWeek.Sunday
                ? ConstantHelpers.WEEKDAY.SUNDAY : ((byte)DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek - 1);
            var user = await _userService.GetUserByClaim(User);
            var result = new List<PreuniversitaryUserGroupViewModel>();

            var schedule = await _preuniversitaryScheduleService.GetScheduleToTeacher(user.Id, currentDayOfWeek);

            if (schedule != null)
            {
                var assistance = await _preuniversitaryAssistanceService.GetByScheduleAndCurrentDate(schedule.Id);
                var data = await _preuniversitaryAssistanceService.GetAssistancesStudentByAssistanceId(assistance, user.Id, schedule.Id, assistance != null ? assistance.Id : Guid.Empty);

                result = data
                    .Select(x => new PreuniversitaryUserGroupViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Dni = x.Dni,
                        UserName = x.UserName,
                        //Status = 2
                    })
                    .ToList();
            }
            return Ok(result);
        }

        [HttpPost("registrar/post")]
        public async Task<IActionResult> Assistance(PreuniversitaryAssistanceViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var currentDayOfWeek = DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek == DayOfWeek.Sunday
                ? ConstantHelpers.WEEKDAY.SUNDAY : ((byte)DateTime.UtcNow.ToDefaultTimeZone().DayOfWeek - 1);
            var user = await _userService.GetUserByClaim(User);

            var schedule = await _preuniversitaryScheduleService.GetScheduleToTeacher(user.Id, currentDayOfWeek);

            if (schedule != null)
            {
                var assistance = await _preuniversitaryAssistanceService.GetByScheduleAndCurrentDate(schedule.Id);

                if (assistance == null)
                {
                    assistance = new ENTITIES.Models.Preuniversitary.PreuniversitaryAssistance
                    {
                        DateTime = DateTime.UtcNow,
                        PreuniversitaryTemaryId = model.TemaryId,
                        PreuniversitaryScheduleId = schedule.Id
                    };
                    await _preuniversitaryAssistanceService.Insert(assistance);
                    await _preuniversitaryAssistanceService.InsertRangeStudentAssistance(model.UserGroups.Select(x => new PreuniversitaryAssistanceStudent
                    {
                        PreuniversitaryUserGroupId = x.Id,
                        IsAbsent = x.Status == 3,
                        Delay = x.Status == 2,
                        PreuniversitaryAssistance = assistance
                    }));
                }
                else
                {

                    assistance.PreuniversitaryTemaryId = model.TemaryId;
                    assistance.PreuniversitaryAssistanceStudents.ToList()
                        .ForEach(x =>
                        {
                            x.IsAbsent = model.UserGroups.First(m => m.Id == x.PreuniversitaryUserGroupId).Status == 3;
                            x.Delay = model.UserGroups.First(m => m.Id == x.PreuniversitaryUserGroupId).Status == 2;
                        }
                        );

                    await _preuniversitaryAssistanceService.Update(assistance);
                }
            }
            return Ok();
        }
    }
}
