using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Route("admin/recepcion-ficha")]
    public class EnrollmentReceptionController : BaseController
    {
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly ITermService _termService;
        private readonly ICareerService _careerService;
        private readonly IConfigurationService _configurationService;

        public EnrollmentReceptionController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager,
            IEnrollmentTurnService enrollmentTurnService, ITermService termService, ICareerService careerService, IConfigurationService configurationService) : base(dataTablesService, userManager)
        {
            _enrollmentTurnService = enrollmentTurnService;
            _termService = termService;
            _careerService = careerService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista inicial de la recepción de fichas de matrícula de estudiantes
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var isRequired = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.REQUIRE_ENROLLMENT_RECEPTION));
            return View(isRequired);
        }

        /// <summary>
        /// RRetorna la lista de estudiantes con turno de matrícula del periodo actual
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <param name="confirmed">Flag de mostrar con matrícula confirrmada</param>
        /// <param name="received">Flag para mostrar con ficha recibida</param>
        /// <returns>Lista de estudiante con turno</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, string search, int confirmed, int received)
        {
            var term = await _termService.GetActiveTerm();
            if (term == null) term = new ENTITIES.Models.Enrollment.Term();

            bool? isConfirmed;
            switch (confirmed)
            {
                case 2: isConfirmed = true; break;
                case 3: isConfirmed = false; break;
                default:
                    isConfirmed = null;
                    break;
            }

            bool? isReceived;
            switch (received)
            {
                case 2: isReceived = true; break;
                case 3: isReceived = false; break;
                default:
                    isReceived = null;
                    break;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentTurnService.GetDataDatatableWithCredits(sentParameters, term.Id, faculty, career, search, User, isConfirmed, isReceived);
            return Ok(result);
        }
        /// <summary>
        /// Método para registrar la recepción de la ficha de matrícula
        /// </summary>
        /// <param name="id">Id del turno de matrícula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("recibir")]
        public async Task<IActionResult> Receive(Guid id)
        {
            var enrollmentTurn = await _enrollmentTurnService.Get(id);

            if (enrollmentTurn.EnrollmentTurnHistories == null)
                enrollmentTurn.EnrollmentTurnHistories = new List<ENTITIES.Models.Enrollment.EnrollmentTurnHistory>();

            enrollmentTurn.EnrollmentTurnHistories.Add(new ENTITIES.Models.Enrollment.EnrollmentTurnHistory
            {
                CreatedAt = DateTime.UtcNow,
                ConfirmationDate = enrollmentTurn.ConfirmationDate,
                CreditsLimit = enrollmentTurn.CreditsLimit,
                FileUrl = enrollmentTurn.FileUrl,
                IsConfirmed = enrollmentTurn.IsConfirmed,
                IsReceived = enrollmentTurn.IsReceived,
                IsRectificationActive = enrollmentTurn.IsRectificationActive,
                Observations = enrollmentTurn.Observations,
                SpecialEnrollment = enrollmentTurn.SpecialEnrollment,
            });

            enrollmentTurn.IsReceived = true;
            await _enrollmentTurnService.Update(enrollmentTurn);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar las matrículas de estudiantes que no llegaron a presentar la ficha y se registró su recepción
        /// </summary>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("validar-matriculas")]
        public async Task<IActionResult> ValidateReceivedEnrollments()
        {
            await _enrollmentTurnService.ValidateReceivedEnrollments();
            return Ok();
        }
    }
}
