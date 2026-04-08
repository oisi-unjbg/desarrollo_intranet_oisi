using AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaManagement;
using System.Linq;
using System.Threading.Tasks;
using System.Management.Automation.Runspaces;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Google.Apis.PeopleService.v1.Data;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-cafeteria")]
    public class CafeteriaManagementController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IStudentService _studentService;
        private readonly AkdemicContext _context;
        private readonly ICareerService _careerService;
        private readonly ICafeteriaTermService _cafeteriaTermService;
        private readonly ICafeteriaWeekService _cafeteriaWeekService;
        private readonly ICafeteriaDayService _cafeteriaDayService;
        private readonly ICafeteriaAssistanceService _cafeteriaAssistanceService;
        private readonly ICafeteriaStudentManagmentService _cafeteriaStudentManagmentService;
        private readonly ITermService _termService;

        public CafeteriaManagementController(
            ISelect2Service select2Service,
            IAcademicProgramService academicProgramService,
            IDataTablesService dataTablesService,
            IStudentService studentService,
            AkdemicContext context,
            ICareerService careerService,
            ICafeteriaTermService cafeteriaTermService,
            ICafeteriaWeekService cafeteriaWeekService,
            ICafeteriaDayService cafeteriaDayService,
            ICafeteriaStudentManagmentService cafeteriaStudentManagmentService,
            ICafeteriaAssistanceService cafeteriaAssistanceService,
            ITermService termService
        )
        {
            _select2Service = select2Service;
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _context = context;
            _academicProgramService = academicProgramService;
            _careerService = careerService;
            _cafeteriaTermService = cafeteriaTermService;
            _cafeteriaWeekService = cafeteriaWeekService;
            _cafeteriaDayService = cafeteriaDayService;
            _cafeteriaAssistanceService = cafeteriaAssistanceService;
            _cafeteriaStudentManagmentService = cafeteriaStudentManagmentService;
            _termService = termService;
        }

        //[HttpGet("estudiantes")]
        //public async Task<IActionResult> Students()
        //{
        //    var active = await _cafeteriaServiceTermService.GetActiveCafeteriaServiceTerm();

        //    if (active != null)
        //        return View();
        //    else
        //    {
        //        WarningToastMessage("No existe un periodo activo");
        //        return RedirectToAction("Index", "Home", new { Area = "" });
        //    }
        //}

        //[HttpGet("estudiantes/listar")]
        //public async Task<IActionResult> GetStudents(string searchValue, bool isAllChecked, Guid? careerId)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _studentService.GetCafeteriaStudentsDatatable(sentParameters, isAllChecked, searchValue, careerId);

        //    return Ok(result);
        //}

        //[HttpPost("estudiante/cambiar-estado")]
        //public async Task<IActionResult> StudentChangeState(Guid id)
        //{
        //    //id, es id del studiante
        //    var userCafeteriaServiceTerm = await _userCafeteriaServiceTermService.GetByTermActiveAndStudent(id);

        //    //Si el estudiante tiene el servicio activo, entonces lo eliminamos
        //    if (userCafeteriaServiceTerm == null)
        //    {
        //        var cafeteriaServiceTerm = await _cafeteriaServiceTermService.GetActiveCafeteriaServiceTerm();
        //        var newUserCafeteriaServiceTerm = new UserCafeteriaServiceTerm
        //        {
        //            StudentId = id,
        //            CafeteriaServiceTermId = cafeteriaServiceTerm.Id
        //        };
        //        await _userCafeteriaServiceTermService.Insert(newUserCafeteriaServiceTerm);
        //    }
        //    else
        //    {
        //        await _userCafeteriaServiceTermService.Delete(userCafeteriaServiceTerm);
        //    }

        //    return Ok();
        //}

        [HttpGet("estudiantes-con-servicio")]
        public async Task<IActionResult> StudentWithService()
        {
            var active = await _cafeteriaTermService.GetActiveCafeteriaTerm();

            if (active != null)
                return View();
            else
            {
                WarningToastMessage("No existe un periodo activo");
                return RedirectToAction("Index", "Home", new { Area = "", errormessage = "No existe un periodo activo" });
            }
        }

        [HttpGet("estudiantes-con-servicio/listar")]
        public async Task<IActionResult> GetStudentWithService(string searchValue)
        {
            var cafeteriaTerm = await _termService.GetActiveTerm();
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _cafeteriaStudentManagmentService.GetAllStudentsByIdDatatable(sentParameters,cafeteriaTerm.Id,searchValue);

            return Ok(result);
        }

        [HttpGet("asistencia")]
        public async Task<IActionResult> Assistance()
        {
            //verificar periodo
            var active = await _cafeteriaTermService.GetActiveCafeteriaTerm();

            if (active != null)
            {
                //verificar si existe una semana activa
                var activeWeek = await _cafeteriaWeekService.GetActiveWeek();
                if (activeWeek != null)
                {
                    var activeTurn = await _cafeteriaDayService.GetActiveDayAndTurn(activeWeek.Id);
                    if (activeTurn != null)
                    {
                        ViewBag.Id = activeTurn.Id;
                        ViewBag.Type = ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES[activeTurn.Type];
                        return View();
                    }
                    else
                    {
                        WarningToastMessage("No existe un turno activo");
                        return RedirectToAction("Index", "Home", new { Area = "" });
                    }
                }
                WarningToastMessage("No existe una semana activa");
                return RedirectToAction("Index", "Home", new { Area = "" });
            }
            WarningToastMessage("No existe un periodo activo");
            return RedirectToAction("Index", "Home", new { Area = "" });
        }

        //[HttpGet("asistencia-estudiantes/listar")]
        //public async Task<IActionResult> GetStudentWithServiceForAssistance(string searchValue)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _cafeteriaTermService.GetCafeteriaTermDatatable(sentParameters, searchValue);

        //    return Ok(result);
        //}

        [HttpGet("asistencia-estudiantes/listar/datatable")]
        public async Task<IActionResult> GetStudentWithServiceForAssistanceDatatableClientSide()
        {
            var term = await _termService.GetActiveTerm();

            var activeWeek = await _cafeteriaWeekService.GetActiveWeek();

            var activeTurn = await _cafeteriaDayService.GetActiveDayAndTurn(activeWeek.Id);
            var result = await _cafeteriaAssistanceService.GetCafeteriaStudentsWithServiceForAssistanceDatatableClientSide(term.Id, activeTurn.Id);
            return Ok(result);



        }

        [HttpPost("cambiar-estado-estudiante/{id}/post")]
        public async Task<IActionResult> ChangeStatusCafeteriaStudentManagment(Guid id)
        {
            var cafeteria = await _cafeteriaStudentManagmentService.FirstOrDefaultById(id);

            if (cafeteria.Status == ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Approved)
                cafeteria.Status = ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Denied;
            else
                cafeteria.Status = ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Approved;

            await _cafeteriaStudentManagmentService.Update(cafeteria);
            return Ok();
        }

        //[HttpPost("asistencia-estudiantes/marcar-asistencia/{id}/{weekId}")]
        //public async Task<IActionResult> MarkAssistance(Guid id, Guid weekId)
        //{
        //    var newassistance = new UserCafeteriaDailyAssistance()
        //    {
        //        UserCafeteriaServiceTermId = id,
        //        CafeteriaWeeklyScheduleTurnDetailId = weekId
        //    };
        //    await _cafeteriaServiceScheduleService.InsertAssistance(newassistance);
        //    return Ok();
        //}

        [HttpPost("asistencia-estudiantes/marcar-asistencia-bloque")]
        public async Task<IActionResult> MarkAssistance(AssistanceViewModel model)
        {

            var list = new List<CafeteriaAssistance>();

            var dailyassitance = await _context.CafeteriaAssistances.Where(x => x.CafeteriaDayId == model.WeekId).ToListAsync();

            if (model.Students != null)
            {
                foreach (var item in model.Students)
                {
                    var entity = dailyassitance.Where(x => x.CafeteriaStudentManagmentId == item.Id).FirstOrDefault();

                    if (entity == null)
                    {
                        var newassistance = new CafeteriaAssistance()
                        {
                            CafeteriaDayId = model.WeekId,
                            CafeteriaStudentManagmentId = item.Id,
                            IsAbsent = !item.Attendance
                        };

                        list.Add(newassistance);
                    }
                    else
                    {
                        entity.IsAbsent = !item.Attendance;
                    }
                }
            }

            await _context.CafeteriaAssistances.AddRangeAsync(list);
            await _context.SaveChangesAsync();
            return Ok();
        }

        //[HttpGet("historial")]
        //public async Task<IActionResult> HistoricAssistance()
        //{
        //    var active = await _cafeteriaServiceTermService.GetActiveCafeteriaServiceTerm();

        //    if (active != null)
        //        return View();
        //    else
        //    {
        //        WarningToastMessage("No existe un periodo activo");
        //        return RedirectToAction("Index", "Home", new { Area = "", errormessage = "No existe un periodo activo" });
        //    }
        //}

        //[HttpGet("historial/listar")]
        //public async Task<IActionResult> GetHistoricalAssistance(Guid? weekId, string searchValue, int day = -1, int turn = 1)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    //CAMBIAR EL TURNO POR 
        //    var result = await _userCafeteriaServiceTermService.GetHistoricAssistanceDatatable(sentParameters, weekId, day, turn, searchValue);

        //    return Ok(result);
        //}

        //[HttpGet("historial/listar/fecha")]
        //public async Task<IActionResult> GetHistoricalAssistance(string date, int turn, string search)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var dateTime = DateTime.MinValue;
        //    if (!string.IsNullOrEmpty(date))
        //        dateTime = ConvertHelpers.DatepickerToDatetime(date);

        //    var result = await _userCafeteriaServiceTermService.GetHistoricAssistanceByDateDatatable(sentParameters, dateTime, turn, search);
        //    return Ok(result);
        //}

        [HttpGet("especialidad/get")]
        public async Task<IActionResult> GetAcademicPrograms(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _academicProgramService.GetAcademicProgramsSelect2(requestParameters, Guid.Empty, (searchValue ?? requestParameters.SearchTerm) ?? "");

            return Ok(users);
        }
        //[HttpGet("obtener-semanas")]
        //public async Task<IActionResult> GetWeeks(string searchValue)
        //{
        //    var requestParameters = _select2Service.GetRequestParameters();
        //    var weeks = await _cafeteriaServiceScheduleService.GetWeeksSelect2ClientSide(requestParameters, searchValue);
        //    return Ok(weeks);
        //}
        [HttpGet("obtener-dias")]
        public IActionResult GetSelectDays()
        {
            var result = ConstantHelpers.WEEKDAY
                              .VALUES.Select(x => new
                              {
                                  id = x.Key,
                                  text = x.Value
                              }).ToList();

            return Ok(new { items = result });
        }
        [HttpGet("obtener-turnos")]
        public IActionResult GetSelectTurn()
        {
            var result = ConstantHelpers.CAFETERIA_TURN_TYPE
                              .VALUES.Select(x => new
                              {
                                  id = x.Key,
                                  text = x.Value
                              }).ToList();

            return Ok(new { items = result });
        }
        [HttpGet("obtener-carreras")]
        public async Task<IActionResult> GetCareers(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _careerService.GetCareerSelect2(requestParameters, searchValue);
            return Ok(result);
        }

        //[HttpPost("guardar-estudiantes")]
        //public async Task<IActionResult> SaveStudents(StudentCafeteriaAdd model)
        //{
        //    await _userCafeteriaServiceTermService.SaveStudentList(model.CareerId, model.IsCheckAll, model.LstToAdd, model.LstToAvoid);
        //    return Ok();

        //}

    }
}
