// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.Assistance;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.RegisterAssistance;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.GEO;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/asistencia")]
    public class RegisterAssistanceController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;
        private readonly ICafeteriaDayService _cafeteriaDayService;
        private readonly ICafeteriaTermService _cafeteriaTermService;
        private readonly ICafeteriaAssistanceService _cafeteriaAssistanceService;
        private readonly ICafeteriaStudentManagmentService _cafeteriaStudentManagmentService;
        private readonly IUserService _userService;
        private readonly AkdemicContext _context;

        public RegisterAssistanceController(IDataTablesService dataTablesService,
            ICafeteriaDayService cafeteriaDayService,
            ITermService termService,
            ICafeteriaTermService cafeteriaTermService,
            ICafeteriaAssistanceService cafeteriaAssistanceService,
            IUserService userService,
            ICafeteriaStudentManagmentService cafeteriaStudentManagmentService,
            AkdemicContext context)
        {
            _dataTablesService = dataTablesService;
            _termService = termService;
            _cafeteriaDayService = cafeteriaDayService;
            _cafeteriaTermService = cafeteriaTermService;
            _cafeteriaAssistanceService = cafeteriaAssistanceService;
            _userService = userService;
            _cafeteriaStudentManagmentService = cafeteriaStudentManagmentService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //verificar periodo
            var active = await _cafeteriaTermService.GetActiveCafeteriaTerm();

            if (active == null)
            {
                WarningToastMessage("No existe un periodo activo");
                return RedirectToAction("Index", "Home", new { Area = "" });
            }
            else
                return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetDays(string date)
        {
            var activeTerm = await _cafeteriaTermService.GetActiveCafeteriaTerm();

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _cafeteriaDayService.GetTurnDatatable(sentParameters, activeTerm.Id, date);
            return Ok(result);
        }

        [HttpGet("{cafeteriaDayId}")]
        public async Task<IActionResult> DayTurn(Guid cafeteriaDayId)
        {

            var day = await _cafeteriaDayService.FirstOrDefaultById(cafeteriaDayId);
            ViewBag.CafeteriaDayId = cafeteriaDayId;
            ViewBag.Type = ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES[day.Type];
            ViewBag.SubTitle = $"Turno | {ViewBag.Type} | {day.StartTime.ToLocalDateFormat()} ({day.StartTime.ToLocalTimeFormat()} - {day.EndTime.ToLocalTimeFormat()})";
            var active = await _cafeteriaTermService.GetActiveCafeteriaTerm();

            if (active == null)
            {
                WarningToastMessage("No existe un periodo activo");
                return RedirectToAction("Index", "Home", new { Area = "" });
            }
            else
                return View();
        }

        [HttpGet("estudiantes/datatable/{cafeteriaDayId}")]
        public async Task<IActionResult> GetStudentWithServiceForAssistanceDatatableClientSide(Guid cafeteriaDayId)
        {
            var term = await _termService.GetActiveTerm();

            var result = await _cafeteriaAssistanceService.GetCafeteriaStudentsWithServiceForAssistanceDatatableClientSide(term.Id, cafeteriaDayId);
            return Ok(result);
        }
        [HttpGet("excel")]
        public async Task<IActionResult> Excel()
        {

            return View();
        }

        [HttpPost("upload/excel")]
        public async Task<IActionResult> UploadExcel(ExcelViewModel model)
        {
            var errors = new List<dynamic>();
            var data = new List<dynamic>();

            var turnsDataExcel = new List<RegisterAssistanceViewModel>();
            var lstAssistancesInsert = new List<CafeteriaAssistance>();
            var lstAssistancesUpdate = new List<CafeteriaAssistance>();

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(model.File.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;
                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var currentRow = row.RowIndex;
                        try
                        {
                            var cells = row.Elements<Cell>();
                            var datetime = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));

                            var dt = DateTime.ParseExact(datetime, "dd/MM/yyyy hh:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
                            dt = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                            var formatedDate = TimeZoneInfo.ConvertTimeToUtc(dt, ConvertHelpers.FindOperatingSystemTimeZoneById(ConstantHelpers.LINUX_TIMEZONE_ID, ConstantHelpers.OSX_TIMEZONE_ID, ConstantHelpers.WINDOWS_TIMEZONE_ID));

                            var username = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));

                            var findUser = await _userService.GetByUserName(username);
                            if (findUser == null)
                            {
                                errors.Add($"Fila : {currentRow} - no se encontró al usuario {username}");
                                continue;
                            }
                            var findStudentManagment = await _cafeteriaStudentManagmentService.FirstOrDefaultByUserId(findUser.Id);
                            if (findStudentManagment == null)
                            {
                                errors.Add($"Fila : {currentRow} - no se encontró data del usuario {username}");
                                continue;
                            }
                            //var formatedDate = ConvertHelpers.DatetimepickerToUtcDateTime(datetime);
                            var findDateTime = await _cafeteriaDayService.GetDayByDateTime(formatedDate);
                            if (findStudentManagment == null)
                            {
                                errors.Add($"Fila : {currentRow} - no se encontró el turno para la fecha {datetime}");
                                continue;
                            }

                            var children = await _cafeteriaStudentManagmentService.GetChildrenById(findStudentManagment.Id);

                            //var isWithdrawnStudent = ConstantHelpers.OBSERVATION_TYPES.WITHDRAWN == findStudentManagment.Status ? true : false;


                            if (!turnsDataExcel.Any(x => x.CafeteriaDayId == findDateTime.Id && findStudentManagment.Id == x.CafeteriaStudentManagmentId) && findStudentManagment.Status != ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Denied)
                            {
                                turnsDataExcel.Add(new RegisterAssistanceViewModel
                                {
                                    CafeteriaStudentManagmentId = findStudentManagment.Id,
                                    CafeteriaDayId = findDateTime.Id,
                                    IsAbsent = false,

                                });
                            }
                        }
                        catch (Exception)
                        {
                            errors.Add($"Fila : {currentRow}");
                            continue;
                        }
                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            //Si no hay errores...

            foreach (var t in turnsDataExcel)
            {
                var exist = await _cafeteriaAssistanceService.AnyByStudentAndDay(t.CafeteriaStudentManagmentId, t.CafeteriaDayId);

                if (!exist)
                {
                    var assistance = new CafeteriaAssistance
                    {
                        CafeteriaDayId = t.CafeteriaDayId,
                        CafeteriaStudentManagmentId = t.CafeteriaStudentManagmentId,
                        IsAbsent = false,

                    };

                    lstAssistancesInsert.Add(assistance);
                }

                else
                {
                    var result = await _cafeteriaAssistanceService.FindByStudentAndDay(t.CafeteriaStudentManagmentId, t.CafeteriaDayId);
                    result.IsAbsent = false;

                    lstAssistancesUpdate.Add(result);
                }

            }

            await _context.CafeteriaAssistances.AddRangeAsync(lstAssistancesInsert);
            _context.CafeteriaAssistances.UpdateRange(lstAssistancesUpdate);

            await _context.SaveChangesAsync();

            return Ok();
        }

    }
}
