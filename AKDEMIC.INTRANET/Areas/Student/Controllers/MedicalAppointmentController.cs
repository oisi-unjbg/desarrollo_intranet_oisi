using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INTRANET.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("alumno/citas-medicas")]
    public class MedicalAppointmentController : BaseController
    {
        private readonly IMedicalAppointmentService _medicalAppointmentService;
        public MedicalAppointmentController(
            IMedicalAppointmentService medicalAppointmentService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, dataTablesService)
        {
            _medicalAppointmentService = medicalAppointmentService;
        }

        public IActionResult Index() => View();


        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _medicalAppointmentService.GetAllByUserDatatable(sentParameters, user.Id, searchValue);
            return Ok(result);
        }

    }
}
