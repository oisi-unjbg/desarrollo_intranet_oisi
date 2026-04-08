// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.TUTORING.Areas.FacultyCoordinator.ViewModels.TutorViewModels;
using System.Linq;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;

namespace AKDEMIC.TUTORING.Areas.FacultyCoordinator.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR)]
    [Area("FacultyCoordinator")]
    [Route("coordinador-facultad/tutores")]
    public class TutorController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly ITutoringFacultyCoordinatorService _tutoringFacultyCoordinatorService;
        public TutorController(
            ITutorService tutorService,
            IDataTablesService dataTablesService,
            ITutoringFacultyCoordinatorService tutoringFacultyCoordinatorService,
            UserManager<ApplicationUser> userManager
        ) : base(dataTablesService, userManager)
        {
            _tutorService = tutorService;
            _tutoringFacultyCoordinatorService = tutoringFacultyCoordinatorService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTutors(Guid? termId = null, Guid? careerId = null, int? type = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutorService.GetFacultyTutorsDatatable(sentParameters, termId, careerId, type, searchValue, User);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            var userId = _userManager.GetUserId(User);
            var careersId = await _tutoringFacultyCoordinatorService.GetCareersFromFacultyCoordinator(userId);
            var tutor = await _tutorService.GetWithData(id);

            if (tutor == null || !careersId.Any(x => x == tutor.CareerId))
                return RedirectToAction("Index");

            var model = new TutorViewModel
            {
                Name = tutor.User.Name,
                MaternalSurname = tutor.User.MaternalSurname,
                PaternalSurname = tutor.User.PaternalSurname,
                Dni = tutor.User.Dni,
                Email = tutor.User.Email,
                PhoneNumber = tutor.User.PhoneNumber,
                PictureUrl = tutor.User.Picture,
                Sex = tutor.User.Sex,
                BirthDate = tutor.User.BirthDate.ToDateFormat(),
                Address = tutor.User.Address,
                UserName = tutor.User.UserName,
                Career = tutor.Career.Name,
                Faculty = tutor.Career.Faculty.Name
            };
            return View(model);
        }
    }
}
