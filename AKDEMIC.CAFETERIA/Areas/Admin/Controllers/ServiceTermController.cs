using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.ServiceTerm;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2013.Word;
using iTextSharp.text.pdf.parser.clipper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spire.Xls;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/periodo-atencion")]
    public class ServiceTermController : BaseController
    {

        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;
        private readonly ICafeteriaTermService _cafeteriaTermService;
        private readonly ICafeteriaWeekService _cafeteriaWeekService;
        private readonly ICafeteriaDayService _cafeteriaDayService;
        private readonly ICafeteriaAssistanceService _cafeteriaAssistanceService;
        private readonly ICafeteriaStudentManagmentService _cafeteriaStudentManagmentService;
        private readonly IInstitutionalRecordCategorizationByStudentService _institutionalRecordCategorizationByStudentService;

        public ServiceTermController(IDataTablesService dataTablesService,
            ICafeteriaTermService cafeteriaTermService,
            ICafeteriaWeekService cafeteriaWeekService,
            ICafeteriaDayService cafeteriaDayService,
            ICafeteriaStudentManagmentService cafeteriaStudentManagmentService,
            ICafeteriaAssistanceService cafeteriaAssistanceService,
            ITermService termService,
            IInstitutionalRecordCategorizationByStudentService institutionalRecordCategorizationByStudentService)
        {
            _dataTablesService = dataTablesService;
            _termService = termService;
            _cafeteriaTermService = cafeteriaTermService;
            _cafeteriaWeekService = cafeteriaWeekService;
            _cafeteriaDayService = cafeteriaDayService;
            _cafeteriaAssistanceService = cafeteriaAssistanceService;
            _cafeteriaStudentManagmentService = cafeteriaStudentManagmentService;
            _institutionalRecordCategorizationByStudentService = institutionalRecordCategorizationByStudentService;

        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetTerms(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _cafeteriaTermService.GetCafeteriaTermDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetTerm(Guid id)
        {
            var result = await _cafeteriaTermService.GetCustom(id);

            return Ok(result);
        }

        [HttpGet("get/term")]
        public async Task<IActionResult> GetActiveEnrollmentTerm()
        {
            var result = await _termService.GetActiveTerm();

            return Ok(result);
        }


        [HttpGet("get/quantity-students")]
        public async Task<IActionResult> GetQuantityOfStudents()
        {
            var term = await _termService.GetActiveTerm();

            var list = await _institutionalRecordCategorizationByStudentService.GetStudentCafeteriaList(term.Id);

            return Ok(list.Count());
        }

        [HttpGet("get/quantity-rest-students")]
        public async Task<IActionResult> GetQuantityOfRestStudents()
        {
            var term = await _termService.GetActiveTerm();

            var list = await _institutionalRecordCategorizationByStudentService.GetStudentCafeteriaRestList(term.Id);

            return Ok(list.Count());
        }

        [HttpPost("add/post")]
        public async Task<IActionResult> AddServiceTerm(ServiceTermViewModel model)
        {
            if (await _cafeteriaTermService.AnyByTerm(model.TermId))
            {
                return BadRequest("Ya Existe un Registro para el Periodo Actual");
            }

            if (model.HasBreakfast == false && model.HasLunch == false && model.HasDinner == false)
            {
                return BadRequest("Seleccione al menos un tipo de almuerzo");
            }

            var term = new CafeteriaTerm
            {
                DaysPerWeek = model.DaysPerWeek,
                DateBegin = ConvertHelpers.DatepickerToUtcDateTime(model.DateBegin),
                DateEnd = ConvertHelpers.DatepickerToUtcDateTime(model.DateEnd),
                HasBreakfast = model.HasBreakfast,
                HasLunch = model.HasLunch,
                HasDinner = model.HasDinner,
                TermId = model.TermId,
                Status = ConstantHelpers.CAFETERIA_SERVICE_ENROLLMENT_TERM.PENDING,
            };



            if (model.HasBreakfast)
            {
                if ((ConvertHelpers.TimepickerToTimeSpan(model.BreakfastBegin) > ConvertHelpers.TimepickerToTimeSpan(model.BreakfastEnd))
                || (ConvertHelpers.TimepickerToTimeSpan(model.BreakfastBegin) == ConvertHelpers.TimepickerToTimeSpan(model.BreakfastEnd)))
                {
                    return BadRequest("Las horas del desayuno son inválidas");
                }
                else
                {
                    term.BreakfastBegin = ConvertHelpers.TimepickerToUtcTimeSpan(model.BreakfastBegin);
                    term.BreakfastEnd = ConvertHelpers.TimepickerToUtcTimeSpan(model.BreakfastEnd);
                }
            }

            if (model.HasLunch)
            {
                if ((ConvertHelpers.TimepickerToTimeSpan(model.LunchBegin) > ConvertHelpers.TimepickerToTimeSpan(model.LunchEnd))
                || (ConvertHelpers.TimepickerToTimeSpan(model.LunchBegin) == ConvertHelpers.TimepickerToTimeSpan(model.LunchEnd)))
                {
                    return BadRequest("Las horas del almuerzo son inválidas");
                }
                else
                {
                    term.LunchBegin = ConvertHelpers.TimepickerToUtcTimeSpan(model.LunchBegin);
                    term.LunchEnd = ConvertHelpers.TimepickerToUtcTimeSpan(model.LunchEnd);
                }
            }

            if (model.HasDinner)
            {
                if ((ConvertHelpers.TimepickerToTimeSpan(model.DinnerBegin) > ConvertHelpers.TimepickerToTimeSpan(model.DinnerEnd))
                || (ConvertHelpers.TimepickerToTimeSpan(model.DinnerBegin) == ConvertHelpers.TimepickerToTimeSpan(model.DinnerEnd)))
                {
                    return BadRequest("Las horas de la cena son inválidas");
                }
                else
                {
                    term.DinnerBegin = ConvertHelpers.TimepickerToUtcTimeSpan(model.DinnerBegin);
                    term.DinnerEnd = ConvertHelpers.TimepickerToUtcTimeSpan(model.DinnerEnd);
                }
            }


            await _cafeteriaTermService.Insert(term);

            return Ok();
        }

        [HttpPost("edit/post")]
        public async Task<IActionResult> EditServiceTerm(ServiceTermViewModel model)
        {
            var term = await _cafeteriaTermService.Get(model.Id);

            if (term == null)
                return BadRequest("Ocurrió un error");

            //term.Year = model.Year;
            //term.Description = model.Description;
            term.DaysPerWeek = model.DaysPerWeek;
            //term.WeeksPerTerm = model.WeeksPerTerm;
            term.DateBegin = ConvertHelpers.DatepickerToUtcDateTime(model.DateBegin);
            term.DateEnd = ConvertHelpers.DatepickerToUtcDateTime(model.DateEnd);

            term.DaysPerWeek = model.DaysPerWeek;
            term.DateBegin = ConvertHelpers.DatepickerToUtcDateTime(model.DateBegin);
            term.DateEnd = ConvertHelpers.DatepickerToUtcDateTime(model.DateEnd);
            term.HasBreakfast = model.HasBreakfast;

            term.HasLunch = model.HasLunch;

            term.HasDinner = model.HasDinner;



            if (model.HasBreakfast)
            {
                if ((ConvertHelpers.TimepickerToTimeSpan(model.BreakfastBegin) > ConvertHelpers.TimepickerToTimeSpan(model.BreakfastEnd))
                || (ConvertHelpers.TimepickerToTimeSpan(model.BreakfastBegin) == ConvertHelpers.TimepickerToTimeSpan(model.BreakfastEnd)))
                {
                    return BadRequest("Las horas del desayuno son inválidas");
                }
                else
                {
                    term.BreakfastBegin = ConvertHelpers.TimepickerToUtcTimeSpan(model.BreakfastBegin);
                    term.BreakfastEnd = ConvertHelpers.TimepickerToUtcTimeSpan(model.BreakfastEnd);
                }
            }

            if (model.HasLunch)
            {
                if ((ConvertHelpers.TimepickerToTimeSpan(model.LunchBegin) > ConvertHelpers.TimepickerToTimeSpan(model.LunchEnd))
                || (ConvertHelpers.TimepickerToTimeSpan(model.LunchBegin) == ConvertHelpers.TimepickerToTimeSpan(model.LunchEnd)))
                {
                    return BadRequest("Las horas del almuerzo son inválidas");
                }
                else
                {
                    term.LunchBegin = ConvertHelpers.TimepickerToUtcTimeSpan(model.LunchBegin);
                    term.LunchEnd = ConvertHelpers.TimepickerToUtcTimeSpan(model.LunchEnd);
                }
            }

            if (model.HasDinner)
            {
                if ((ConvertHelpers.TimepickerToTimeSpan(model.DinnerBegin) > ConvertHelpers.TimepickerToTimeSpan(model.DinnerEnd))
                || (ConvertHelpers.TimepickerToTimeSpan(model.DinnerBegin) == ConvertHelpers.TimepickerToTimeSpan(model.DinnerEnd)))
                {
                    return BadRequest("Las horas de la cena son inválidas");
                }
                else
                {
                    term.DinnerBegin = ConvertHelpers.TimepickerToUtcTimeSpan(model.DinnerBegin);
                    term.DinnerEnd = ConvertHelpers.TimepickerToUtcTimeSpan(model.DinnerEnd);
                }
            }

            term.TermId = model.TermId;

            await _cafeteriaTermService.Update(term);
            return Ok();
        }

        [HttpPost("generate-schedule/{id}/post")]
        public async Task<IActionResult> GenerateServiceTermDetail(Guid id)
        {
            var serviceTerm = await _cafeteriaTermService.Get(id);
            var term = await _termService.GetActiveTerm();
            if (serviceTerm == null)
                return BadRequest("Ocurrió un error");

            if (serviceTerm.Status == ConstantHelpers.CAFETERIA_SERVICE_ENROLLMENT_TERM.PENDING)
            {
                serviceTerm.Status = ConstantHelpers.CAFETERIA_SERVICE_ENROLLMENT_TERM.INPROGRESS;
                await _cafeteriaTermService.Update(serviceTerm);

                var dif = serviceTerm.DateEnd - serviceTerm.DateBegin;
                decimal res = (decimal)(dif.Days) / (decimal)(7.00);
                var weeks = (int)Math.Ceiling(res);

                for (int i = 0; i < weeks; i++)
                {
                    var week = new CafeteriaWeek //semanas
                    {
                        CafeteriaTermId = serviceTerm.Id,
                        DateBegin = serviceTerm.DateBegin.AddDays(i * 7),
                        Description = "Semana " + (int)(i + 1),
                        DateEnd = serviceTerm.DateBegin.AddDays((i * 7) + serviceTerm.DaysPerWeek),
                    };

                    await _cafeteriaWeekService.Insert(week);

                    var currentDate = week.DateBegin.Date;
                    for (int j = 0; j < serviceTerm.DaysPerWeek; j++)
                    {
                        if (serviceTerm.HasBreakfast)
                        {
                            var breakfastBeginLocalTime = serviceTerm.BreakfastBegin.ToLocalTimeSpanUtc();
                            var breakfastEndLocaltime = serviceTerm.BreakfastEnd.ToLocalTimeSpanUtc();

                            var start_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, breakfastBeginLocalTime.Hours, breakfastBeginLocalTime.Minutes, 0);
                            var end_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, breakfastEndLocaltime.Hours, breakfastEndLocaltime.Minutes, 0);

                            var day = new CafeteriaDay
                            {
                                CafeteriaWeekId = week.Id,
                                DayOfWeek = j,
                                Type = ConstantHelpers.CAFETERIA_TURN_TYPE.Breakfast,
                                StartTime = start_day.ToUtcDateTime(),
                                EndTime = end_day.ToUtcDateTime(),
                            };

                            await _cafeteriaDayService.Insert(day);
                        }

                        if (serviceTerm.HasLunch)
                        {
                            var lunchBeginLocalTime = serviceTerm.LunchBegin.ToLocalTimeSpanUtc();
                            var lunchEndLocaltime = serviceTerm.LunchEnd.ToLocalTimeSpanUtc();

                            var start_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, lunchBeginLocalTime.Hours, lunchBeginLocalTime.Minutes, 0);
                            var end_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, lunchEndLocaltime.Hours, lunchEndLocaltime.Minutes, 0);

                            var day = new CafeteriaDay
                            {
                                CafeteriaWeekId = week.Id,
                                DayOfWeek = j,
                                Type = ConstantHelpers.CAFETERIA_TURN_TYPE.Lunch,
                                StartTime = start_day.ToUtcDateTime(),
                                EndTime = end_day.ToUtcDateTime(),
                            };

                            await _cafeteriaDayService.Insert(day);
                        }

                        if (serviceTerm.HasDinner)
                        {
                            var dinnerBeginLocalTime = serviceTerm.DinnerBegin.ToLocalTimeSpanUtc();
                            var dinnerEndLocaltime = serviceTerm.DinnerEnd.ToLocalTimeSpanUtc();

                            var start_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, dinnerBeginLocalTime.Hours, dinnerBeginLocalTime.Minutes, 0);
                            var end_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, dinnerEndLocaltime.Hours, dinnerEndLocaltime.Minutes, 0);

                            var day = new CafeteriaDay
                            {
                                CafeteriaWeekId = week.Id,
                                DayOfWeek = j,
                                Type = ConstantHelpers.CAFETERIA_TURN_TYPE.Dinner,
                                StartTime = start_day.ToUtcDateTime(),
                                EndTime = end_day.ToUtcDateTime(),
                            };

                            await _cafeteriaDayService.Insert(day);
                        }

                        currentDate = currentDate.AddDays(1);
                    }
                }

                var studentlist = await _institutionalRecordCategorizationByStudentService.GetStudentCafeteriaList(serviceTerm.TermId);

                if (studentlist == null)
                    return BadRequest("Ningún alumno esta registrado para usar comedor");

                foreach (var benefit in studentlist)
                {
                    var management = new CafeteriaStudentManagment
                    {
                        InstitutionalRecordCategorizationByStudentId = benefit.Id,
                        Status = ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Approved,
                    };

                    await _cafeteriaStudentManagmentService.Insert(management);

                }
            }
            else if (serviceTerm.Status == ConstantHelpers.CAFETERIA_SERVICE_ENROLLMENT_TERM.INPROGRESS)
            {
                var existRegister = await _cafeteriaAssistanceService.AnyByEnrollmentServiceTermId(id);
                if (existRegister)
                {
                    var list = await _institutionalRecordCategorizationByStudentService.GetStudentCafeteriaRestList(term.Id);

                    if (list == null)
                        return BadRequest("Ningún alumno esta registrado para usar comedor");

                    foreach (var benefit in list)
                    {
                        var management = new CafeteriaStudentManagment
                        {
                            InstitutionalRecordCategorizationByStudentId = benefit.Id,
                            Status = ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Approved,
                        };

                        await _cafeteriaStudentManagmentService.Insert(management);

                    }
                }
                else
                {
                    await _cafeteriaStudentManagmentService.DeleteByServiceTermId(serviceTerm.Id);
                    await _cafeteriaDayService.DeleteByServiceTermId(serviceTerm.Id);
                    await _cafeteriaWeekService.DeleteByServiceTermId(serviceTerm.Id);

                    var dif = serviceTerm.DateEnd - serviceTerm.DateBegin;
                    decimal res = (decimal)(dif.Days) / (decimal)(7.00);
                    var weeks = (int)Math.Ceiling(res);

                    for (int i = 0; i < weeks; i++)
                    {
                        var week = new CafeteriaWeek //semanas
                        {
                            CafeteriaTermId = serviceTerm.Id,
                            DateBegin = serviceTerm.DateBegin.AddDays(i * 7),
                            Description = "Semana " + (int)(i + 1),
                            DateEnd = serviceTerm.DateBegin.AddDays((i * 7) + serviceTerm.DaysPerWeek),
                        };

                        await _cafeteriaWeekService.Insert(week);

                        var currentDate = week.DateBegin.Date;
                        for (int j = 0; j < serviceTerm.DaysPerWeek; j++)
                        {
                            if (serviceTerm.HasBreakfast)
                            {
                                var breakfastBeginLocalTime = serviceTerm.BreakfastBegin.ToLocalTimeSpanUtc();
                                var breakfastEndLocaltime = serviceTerm.BreakfastEnd.ToLocalTimeSpanUtc();

                                var start_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, breakfastBeginLocalTime.Hours, breakfastBeginLocalTime.Minutes, 0);
                                var end_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, breakfastEndLocaltime.Hours, breakfastEndLocaltime.Minutes, 0);

                                var day = new CafeteriaDay
                                {
                                    CafeteriaWeekId = week.Id,
                                    DayOfWeek = j,
                                    Type = ConstantHelpers.CAFETERIA_TURN_TYPE.Breakfast,
                                    StartTime = start_day.ToUtcDateTime(),
                                    EndTime = end_day.ToUtcDateTime(),
                                };

                                await _cafeteriaDayService.Insert(day);
                            }

                            if (serviceTerm.HasLunch)
                            {
                                var lunchBeginLocalTime = serviceTerm.LunchBegin.ToLocalTimeSpanUtc();
                                var lunchEndLocaltime = serviceTerm.LunchEnd.ToLocalTimeSpanUtc();

                                var start_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, lunchBeginLocalTime.Hours, lunchBeginLocalTime.Minutes, 0);
                                var end_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, lunchEndLocaltime.Hours, lunchEndLocaltime.Minutes, 0);

                                var day = new CafeteriaDay
                                {
                                    CafeteriaWeekId = week.Id,
                                    DayOfWeek = j,
                                    Type = ConstantHelpers.CAFETERIA_TURN_TYPE.Lunch,
                                    StartTime = start_day.ToUtcDateTime(),
                                    EndTime = end_day.ToUtcDateTime(),
                                };

                                await _cafeteriaDayService.Insert(day);
                            }

                            if (serviceTerm.HasDinner)
                            {
                                var dinnerBeginLocalTime = serviceTerm.DinnerBegin.ToLocalTimeSpanUtc();
                                var dinnerEndLocaltime = serviceTerm.DinnerEnd.ToLocalTimeSpanUtc();

                                var start_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, dinnerBeginLocalTime.Hours, dinnerBeginLocalTime.Minutes, 0);
                                var end_day = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, dinnerEndLocaltime.Hours, dinnerEndLocaltime.Minutes, 0);

                                var day = new CafeteriaDay
                                {
                                    CafeteriaWeekId = week.Id,
                                    DayOfWeek = j,
                                    Type = ConstantHelpers.CAFETERIA_TURN_TYPE.Dinner,
                                    StartTime = start_day.ToUtcDateTime(),
                                    EndTime = end_day.ToUtcDateTime(),
                                };

                                await _cafeteriaDayService.Insert(day);
                            }

                            currentDate = currentDate.AddDays(1);
                        }
                    }

                    var studentlist = await _institutionalRecordCategorizationByStudentService.GetStudentCafeteriaList(serviceTerm.TermId);

                    if (studentlist == null)
                        return BadRequest("Ningún alumno esta registrado para usar comedor");

                    foreach (var benefit in studentlist)
                    {
                        var management = new CafeteriaStudentManagment
                        {
                            InstitutionalRecordCategorizationByStudentId = benefit.Id,
                            Status = ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Approved,
                        };

                        await _cafeteriaStudentManagmentService.Insert(management);

                    }
                }

            }
            return Ok();
        }

        [HttpPost("{id}/remove/post")]
        public async Task<IActionResult> RemoveServiceTerm(Guid id)
        {
            var term = await _cafeteriaTermService.Get(id);
            if (term == null) return BadRequest();
            await _cafeteriaTermService.Delete(id);
            return Ok();
        }
    }
}
