// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AutoMapper;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels;
using System.Linq;
using AKDEMIC.SERVICE.Services.Tutoring.Implementations;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;

namespace AKDEMIC.TUTORING.Areas.FacultyCoordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR)]
    [Area("FacultyCoordinator")]
    [Route("coordinador-facultad/tutorados")]
    public class TutoringStudentController : BaseController
    {
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly ITutoringFacultyCoordinatorService _tutoringFacultyCoordinatorService;
        private readonly IMapper _mapper;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IStudentService _studentService;
        public TutoringStudentController(
            IDataTablesService dataTablesService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            ITutoringFacultyCoordinatorService tutoringFacultyCoordinatorService,
            IMapper mapper,
            IStudentSectionService studentSectionService,
            IStudentService studentService,
            ITermService termService,
            UserManager<ApplicationUser> userManager
        ) : base(termService, dataTablesService, userManager)
        {
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _tutoringFacultyCoordinatorService = tutoringFacultyCoordinatorService;
            _mapper = mapper;
            _studentSectionService = studentSectionService;
            _studentService = studentService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(Guid? termId = null, Guid? careerId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutorTutoringStudentService.GetTutorTutoringStudentDatatable(sentParameters, termId, careerId, searchValue, User);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id, Guid termId)
        {
            var userId = _userManager.GetUserId(User);
            var careersId = await _tutoringFacultyCoordinatorService.GetCareersFromFacultyCoordinator(userId);

            var model = await _studentService.GetStudentinformationById(id);

            if (model == null || !careersId.Any(x => x == model.CareerId))
                return RedirectToAction("Index");

            var result = _mapper.Map<StudentViewModel>(model);

            var term = await _termService.Get(termId);
            result.CurrentTermId = termId;
            result.CurrentTerm = term.Name;

            var studentSections = await _studentSectionService.GetByStudentAndTerm(termId, id);
            result.Disapproved = studentSections.Any(x => x.Try == 2);
            result.Risk = studentSections.Any(x => x.Try > 2);

            return View(result);
        }
    }
}
