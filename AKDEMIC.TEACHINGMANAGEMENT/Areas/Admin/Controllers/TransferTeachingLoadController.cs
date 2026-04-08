// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN
    )]
    [Area("Admin")]
    [Route("admin/transferir-carga")]
    public class TransferTeachingLoadController : BaseController
    {
        private readonly ITermService _termService;
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ITeacherService _teacherService;

        public TransferTeachingLoadController(
            ITermService termService,
            AkdemicContext context,
            IDataTablesService dataTablesService,
            ITeacherSectionService teacherSectionService
            )
        {
            _termService = termService;
            _context = context;
            _dataTablesService = dataTablesService;
            _teacherSectionService = teacherSectionService;
        }

        public async Task<IActionResult> Index()
        {
            var term = await _termService.GetActiveTerm();
            ViewBag.TermId = term.Id;
            ViewBag.TermName = term.Name;
            return View();
        }

        [HttpGet("get-docentes-carga/datatable")]
        public async Task<IActionResult> GetSectionsDatatable(Guid termId, string teacherId)
        {
            var paramters = _dataTablesService.GetSentParameters();
            var result = await _teacherSectionService.GetTeacherSectionByTeacherId(paramters, teacherId, termId, true);
            return Ok(result);
        }

        [HttpPost("validar")]
        public async Task<IActionResult> Validate(Guid id, string teacherId)
        {
            var teacherSection = await _teacherSectionService.Get(id);
            return Ok();
            //return BadRequest($"Error al validar {Environment.NewLine} Pruebas");
        }

        [HttpPost("transferir")]
        public async Task<IActionResult> Transfer(Guid id, string teacherId)
        {
            var teacherSection = await _teacherSectionService.Get(id);
            var teacherSchdules = await _context.TeacherSchedules.Where(x => x.ClassSchedule.SectionId == teacherSection.SectionId && x.TeacherId == teacherSection.TeacherId).ToListAsync();

            teacherSection.TeacherId = teacherId;
            teacherSchdules.ForEach(x => x.TeacherId = teacherId);

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
