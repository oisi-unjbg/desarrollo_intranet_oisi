using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.AppoimentRefferedViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY + "," + ConstantHelpers.ROLES.NUTRITION + "," + ConstantHelpers.ROLES.INFIRMARY)]
    [Area("Topic")]
    [Route("topico/citas-referidos")]
    public class AppoimentRefferedController : BaseController
    {
        public AppoimentRefferedController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager)
        {

        }

        /// <summary>
        /// Obtiene la vista inicial de las citas referidas a topico
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene todas las citas referidas para el doctor logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAppointmentReffered()
        {
            var userId = _userManager.GetUserId(User);

            var result = await _context.MedicalAppointments
                .Where(x => x.DoctorId == userId && !x.Attended && x.Reffered)
                .Select(x => new
                {
                    code = x.User.UserName,
                    name = x.User.FullName,
                    email = x.User.Email,
                    dateReffered = x.DateReffered.Value.ToLocalDateFormat(),
                    id = x.Id
                }).ToListAsync();

            return Ok(result);

        }

        /// <summary>
        /// Obtiene la cita referida
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/cita-referidas/get")]
        public async Task<IActionResult> GetAppoimentRefferedById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar la atención");

            var medicalAppointment = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new 
                {
                    UserFullName = x.User.FullName,
                    x.UserId,
                    DoctorFullName = x.Doctor.FullName,
                    x.DoctorId,
                    DateReffered = x.DateReffered.HasValue ? x.DateReffered.Value.ToLocalDateFormat() : "-",
                    x.Observation,
                    DoctorRoles = x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name)
                        .ToList(),
                })
                .FirstOrDefaultAsync();

            if (medicalAppointment == null)
                return BadRequest($"No se pudo encontrar la atención");

            return Ok(new
            {
                student = medicalAppointment.UserFullName,
                nameUserReffered = medicalAppointment.DoctorFullName,
                userId = medicalAppointment.UserId,
                studentName = medicalAppointment.UserFullName,
                doctorId = medicalAppointment.DoctorId,
                dateReffered = medicalAppointment.DateReffered,
                doctor = string.Join(", ", medicalAppointment.DoctorRoles),
                observation = medicalAppointment.Observation
            });
        }

        /// <summary>
        /// Crea/Refiere una cita medica
        /// </summary>
        /// <param name="model">Modelo con los parametros de la cita referida</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cita-referidas/post")]
        public async Task<IActionResult> EditAppoimentRefferedById(AppoimentRefferedViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agendar la cita");
            }

            var canpossible = true;
            var doctorId = _userManager.GetUserId(User);

            var medicalAppoiment = await _context.MedicalAppointments
                .Where(x => x.Id == model.AppoimentRefferedId)
                .FirstOrDefaultAsync();

            var dt = DateTime.ParseExact(model.TimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);
            var std = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(dt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));
            var etd = std.AddMinutes(40);

            medicalAppoiment.StartTimeMedicalCare = std;
            medicalAppoiment.EndTimeMedicalCare = etd;
            medicalAppoiment.Reffered = false;

            var lstmedicalAppointments = await _context.MedicalAppointments
                .Where(x => x.DoctorId == doctorId && x.Id != model.AppoimentRefferedId)
                .ToListAsync();

            foreach (var item in lstmedicalAppointments)
            {

                if (item.StartTimeMedicalCare == medicalAppoiment.StartTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                if (item.StartTimeMedicalCare < medicalAppoiment.StartTimeMedicalCare && medicalAppoiment.StartTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else if (item.StartTimeMedicalCare < medicalAppoiment.EndTimeMedicalCare && medicalAppoiment.EndTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else
                {
                    canpossible = true;
                }
            }

            if (canpossible)
            {
                var dateModel = DateTime.ParseExact(model.DateMedicalCare, ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
                if (lstmedicalAppointments.Any(x => x.StartTimeMedicalCare.ToDefaultTimeZone().Date == dateModel.Date && x.UserId == medicalAppoiment.UserId))
                {
                    return BadRequest("No se puede asignar 2 citas al paciente el mismo día");
                }
                else
                {
                    await _context.SaveChangesAsync();
                }

            }
            else
            {
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
            }
            return Ok();
        }

    }
}
