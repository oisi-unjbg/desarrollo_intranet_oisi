using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Extensions;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.WeekMedicalAppointmentViewModels;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.WeekMedicalAppointmentViewModels;
using System.Globalization;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INFIRMARY)]
    [Area("Topic")]
    [Route("topico/horario-citas")]
    public class WeekMedicalAppointmentController : BaseController
    {
        public WeekMedicalAppointmentController(
            AkdemicContext context,
            UserManager<ApplicationUser> userManager
        ) : base(context, userManager) { }

        /// <summary>
        /// Obtiene la vista inicial de horario de citas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de citas medicas del doctor logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetMedicalAppointment(DateTime start, DateTime end)
        {
            var userId = _userManager.GetUserId(User);
            //ToUtcTime
            start = start.ToUtcDateTime();
            end = end.ToUtcDateTime();
            var result = await _context.MedicalAppointments
                .Where(x => x.DoctorId == userId && x.StartTimeMedicalCare >= start && x.EndTimeMedicalCare <= end)
                .Select(x => new
                {
                    id = x.Id,
                    docId = x.DoctorId,
                    userId = x.UserId,
                    fullName = x.User.FullName,
                    attended = x.Attended,
                    dateFinish = (x.StartTimeMedicalCare < DateTime.UtcNow && x.EndTimeMedicalCare < DateTime.UtcNow),
                    title = $"{x.User.FullName}-{x.User.UserName}",
                    allDay = false,
                    start = x.StartTimeMedicalCare.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                    end = x.EndTimeMedicalCare.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                    cite = "Cita Programada"
                }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle historio de una cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle-historico/{id}")]
        public async Task<IActionResult> GetHistoricalMedicalDetail(Guid id)
        {
            var doctor = await _userManager.GetUserAsync(User);

            var today = DateTime.UtcNow;

            var medicalAppoitment = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.UserId,
                    x.User.Age,
                    x.StartTimeMedicalCare,
                    x.EndTimeMedicalCare,
                    x.TopicConsult
                })
                .FirstOrDefaultAsync();

            if (medicalAppoitment == null)
            {
                return RedirectToAction(nameof(Areas.Topic.Controllers.WeekMedicalAppointmentController.Index), "WeekMedicalAppointment");
            }

            if (!(medicalAppoitment.StartTimeMedicalCare < today && today < medicalAppoitment.EndTimeMedicalCare))
            {
                return RedirectToAction(nameof(Areas.Topic.Controllers.WeekMedicalAppointmentController.Index), "WeekMedicalAppointment");
            }

            if (medicalAppoitment.TopicConsult == null)
            {
                var clinicHistory = await _context.ClinicHistories.Where(x => x.UserId == medicalAppoitment.UserId).FirstOrDefaultAsync();

                if (clinicHistory == null)
                {
                    clinicHistory = new ClinicHistory
                    {
                        UserId = medicalAppoitment.UserId
                    };
                    await _context.ClinicHistories.AddAsync(clinicHistory);
                }


                var topicConsult = new TopicConsult
                {
                    Id = medicalAppoitment.Id,
                    DoctorId = doctor.Id,
                    ClinicHistoryId = clinicHistory.Id,
                    HistoricalDate = medicalAppoitment.StartTimeMedicalCare,
                };

                await _context.TopicConsults.AddAsync(topicConsult);
                await _context.SaveChangesAsync();
            }

            var p_description = "";
            var p_medicalindication = "";
            var prescriptions = await _context.Prescriptions.Where(x => x.TopicConsult.MedicalAppointment.Id == id).FirstOrDefaultAsync();
            if (prescriptions != null)
            {
                p_description = prescriptions.Description;
                p_medicalindication = prescriptions.MedicalIndication;
            }

            var result = await _context.TopicConsults
                .Where(x => x.MedicalAppointment.Id == id)
                .Select(x => new TopicConsultViewModel
                {
                    Id = x.Id,
                    UserId = x.MedicalAppointment.UserId,
                    FullName = x.MedicalAppointment.User.FullName,
                    Age = x.MedicalAppointment.User.Age,
                    HistoricalDate = x.HistoricalDate.ToLocalDateFormat(),
                    CurrentTime = x.CurrentTime.ToShortTimeString(),
                    ConsultReason = x.ConsultReason,
                    SickTime = x.SickTime,
                    Appetite = x.Appetite,
                    Thirst = x.Thirst,
                    Dream = x.Dream,
                    StateOfMind = x.StateOfMind,
                    Urine = x.Urine,
                    Depositions = x.Depositions,
                    VitalSigns = x.VitalSigns,
                    Temperature = x.Temperature,
                    BloodPresure = x.BloodPresure,
                    HeartRate = x.HeartRate,
                    BreathingFrequency = x.BreathingFrequency,
                    Weight = x.Weight,
                    IMC = x.IMC,
                    PhysicalExploration = x.PhysicalExploration,
                    Diagnosis = x.Diagnosis,
                    Treatment = x.Treatment,
                    Size = x.Size,
                    Evacuation = x.Evacuation,
                    NextAppointmentDate = x.NextAppointmentDate.ToShortDateString(),
                    Description = p_description,
                    MedicalIndication = p_medicalindication
                })
                .FirstOrDefaultAsync();

            return View(result);
        }

        /// <summary>
        /// Obtiene el detalle historio de citas medicas del estudiante
        /// </summary>
        /// <param name="psychologicalRecordId">Identificador del historial psicológico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle-historico-todos/{psychologicalRecordId}")]
        public async Task<IActionResult> GetHistoricalMedicalHistoric(Guid psychologicalRecordId)
        {
            var student = await _context.Students.Where(x => x.PsychologicalRecordId == psychologicalRecordId).FirstOrDefaultAsync();

            var result = await _context.MedicalAppointments
                .Where(x => x.UserId == student.UserId)
                .Select(x => new
                {
                    Id = x.Id,
                    Datemedicalcare = x.StartTimeMedicalCare.ToShortDateString(),
                    Username = x.User.UserName,
                    Fullname = x.User.FullName,
                    Doctor = x.Doctor.FullName
                }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Agrega una cita medica
        /// </summary>
        /// <param name="model">Modelo que contiene la información de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-cita/post")]
        public async Task<IActionResult> AddMedicalAppointment(WeekMedicalAppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar la cita");
            }
            var canpossible = true;
            var doctorId = _userManager.GetUserId(User);

            var sdt = DateTime.ParseExact(model.StartTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);
            var edt = DateTime.ParseExact(model.EndTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);

            var std = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(sdt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));
            var etd = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(edt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));

            var medicalAppointment = new MedicalAppointment
            {
                UserId = model.UserId,
                DoctorId = doctorId,
                StartTimeMedicalCare = std,
                EndTimeMedicalCare = etd
            };


            var lstmedicalAppointments = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId).ToListAsync();

            foreach (var item in lstmedicalAppointments)
            {

                if (item.StartTimeMedicalCare == medicalAppointment.StartTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                if (item.StartTimeMedicalCare < medicalAppointment.StartTimeMedicalCare && medicalAppointment.StartTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else if (item.StartTimeMedicalCare < medicalAppointment.EndTimeMedicalCare && medicalAppointment.EndTimeMedicalCare < item.EndTimeMedicalCare)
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
                if (lstmedicalAppointments.Any(x => x.StartTimeMedicalCare.ToDefaultTimeZone().Date == dateModel.Date && x.UserId == medicalAppointment.UserId))
                {
                    return BadRequest("No se puede asignar 2 citas al paciente el mismo día");
                }
                else
                {
                    await _context.MedicalAppointments.AddAsync(medicalAppointment);
                    await _context.SaveChangesAsync();
                }

            }
            else
            {
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
            }

            return Ok();
        }

        /// <summary>
        /// Guarda la informacion de una consulta de topico
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion de la consulta de topico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar")]
        public async Task<IActionResult> SaveData(TopicConsultViewModel model)
        {

            var TopicConsult = await _context.TopicConsults.FindAsync(model.Id);

            if (!String.IsNullOrEmpty(model.NextAppointmentDate))
            {

                var canpossible = true;
                var doctorId = _userManager.GetUserId(User);


                var medicalAppointment = new MedicalAppointment
                {
                    UserId = model.UserId,
                    DoctorId = doctorId,
                    StartTimeMedicalCare = ConvertHelpers.DatetimepickerToUtcDateTime(model.NextAppointmentDate),
                    EndTimeMedicalCare = ConvertHelpers.DatetimepickerToUtcDateTime(model.NextAppointmentDate).AddMinutes(40)
                };


                var lstmedicalAppointments = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId).ToListAsync();

                foreach (var item in lstmedicalAppointments)
                {

                    if (item.StartTimeMedicalCare == medicalAppointment.StartTimeMedicalCare)
                    {
                        canpossible = false;
                        break;
                    }
                    if (item.StartTimeMedicalCare < medicalAppointment.StartTimeMedicalCare && medicalAppointment.StartTimeMedicalCare < item.EndTimeMedicalCare)
                    {
                        canpossible = false;
                        break;
                    }
                    else if (item.StartTimeMedicalCare < medicalAppointment.EndTimeMedicalCare && medicalAppointment.EndTimeMedicalCare < item.EndTimeMedicalCare)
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
                    var dateModel = DateTime.ParseExact(model.NextAppointmentDate, ConstantHelpers.FORMATS.DATETIME, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
                    if (lstmedicalAppointments.Any(x => x.StartTimeMedicalCare.ToDefaultTimeZone().Date == dateModel.Date && x.UserId == medicalAppointment.UserId))
                    {
                        return BadRequest("No se puede asignar 2 citas al paciente el mismo día");
                    }
                    else
                    {
                        await _context.MedicalAppointments.AddAsync(medicalAppointment);
                    }

                }
                else
                {
                    return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
                }

            }
            TopicConsult.ConsultReason = model.ConsultReason ?? "";
            TopicConsult.SickTime = model.SickTime == null ? "" : model.Appetite;
            TopicConsult.Appetite = model.Appetite ?? "";
            TopicConsult.Thirst = model.Thirst ?? "";
            TopicConsult.Dream = model.Dream ?? "";
            TopicConsult.StateOfMind = model.StateOfMind ?? "";
            TopicConsult.Urine = model.Urine ?? "";
            TopicConsult.Depositions = model.Depositions ?? "";
            TopicConsult.VitalSigns = model.VitalSigns ?? "";
            TopicConsult.Temperature = model.Temperature;
            TopicConsult.BloodPresure = model.BloodPresure;
            TopicConsult.HeartRate = model.HeartRate;
            TopicConsult.BreathingFrequency = model.BreathingFrequency;
            TopicConsult.Weight = model.Weight;
            TopicConsult.Size = model.Size;
            TopicConsult.IMC = model.IMC;
            TopicConsult.PhysicalExploration = model.PhysicalExploration ?? "";
            TopicConsult.Diagnosis = model.Diagnosis ?? "";
            TopicConsult.Treatment = model.Treatment == null ? "" : model.Treatment;
            TopicConsult.Diagnosis = model.Diagnosis ?? "";
            TopicConsult.Evacuation = model.Evacuation ?? "";
            TopicConsult.MedicalDiagnosisId = model.MedicalDiagnosisId;

            var Prescription = await _context.Prescriptions.Where(x => x.TopicConsult.Id == model.Id).FirstOrDefaultAsync();
            if (Prescription == null)
            {
                var PrescriptionEntity = new Prescription()
                {
                    Description = model.Description,
                    MedicalIndication = model.MedicalIndication,
                    TopicConsultId = model.Id,
                    CurrentDate = DateTime.UtcNow

                };
                await _context.Prescriptions.AddAsync(PrescriptionEntity);
            }
            else
            {
                Prescription.Description = model.Description;
                Prescription.MedicalIndication = model.MedicalIndication;
                Prescription.CurrentDate = DateTime.UtcNow;
            }

            var medicalAppointmentFromTopic = await _context.MedicalAppointments.Where(x => x.TopicConsult.Id == model.Id).FirstOrDefaultAsync();
            medicalAppointmentFromTopic.Attended = true;
            medicalAppointmentFromTopic.EndTimeMedicalCare = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            SuccessToastMessage(ConstantHelpers.MESSAGES.SUCCESS.MESSAGE, ConstantHelpers.MESSAGES.SUCCESS.TITLE);
            return Ok();
        }

        /// <summary>
        /// Elimina la cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> DeleteNutritionalAppointment(Guid id)
        {

            var result = await _context.MedicalAppointments.FindAsync(id);
            _context.MedicalAppointments.Remove(result);
            await _context.SaveChangesAsync();

            return Ok();

        }

        /// <summary>
        /// Obtiene la información de una cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener/{id}")]
        public async Task<IActionResult> GetMedicalAppointment(Guid id)
        {
            var today = DateTime.UtcNow;

            var result = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    userType = x.User.Type,
                    userId = x.UserId,
                    fullName = x.User.FullName,
                    datemedicalcare = x.StartTimeMedicalCare.ToLocalDateFormat(),
                    starttimemedicalcare = x.StartTimeMedicalCare.ToLocalTimeFormat(),
                    endtimemedicalcare = x.EndTimeMedicalCare.ToLocalTimeFormat(),
                    isPossibleMedicalAtention = (x.StartTimeMedicalCare < today && today < x.EndTimeMedicalCare)
                }).FirstOrDefaultAsync();

            return Ok(result);
        }

        /// <summary>
        /// Edita la información de una cita medica
        /// </summary>
        /// <param name="model">Modelo que contiene la información de una cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-cita/post")]
        public async Task<IActionResult> EditMedicalAppointment(WeekMedicalAppointmentViewModel model)
        {
            var canpossible = true;
            var doctorId = _userManager.GetUserId(User);
            var medicalAppointment = await _context.MedicalAppointments.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            var medicalAppointmentRequest = await _context.MedicalAppointmentRequests.Where(x => x.MedicalAppointmentId == medicalAppointment.Id).FirstOrDefaultAsync();

            //Si esta cita fue generada por una solicitud el doctor no puede editarlo
            if (medicalAppointmentRequest != null)
            {
                return BadRequest("Esta cita fue generada por una solicitud, por lo que no se podrá editar.");
            }


            var sdt = DateTime.ParseExact(model.StartTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture);
            var edt = DateTime.ParseExact(model.EndTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture);

            var std = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(sdt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));
            var etd = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(edt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));

            medicalAppointment.StartTimeMedicalCare = std;
            medicalAppointment.DoctorId = doctorId;
            medicalAppointment.EndTimeMedicalCare = etd;
            medicalAppointment.UserId = model.UserId;

            var lstmedicalAppointments = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId && x.Id != medicalAppointment.Id).ToListAsync();

            foreach (var item in lstmedicalAppointments)
            {
                if (item.StartTimeMedicalCare == medicalAppointment.StartTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                if (item.StartTimeMedicalCare < medicalAppointment.StartTimeMedicalCare && medicalAppointment.StartTimeMedicalCare < item.EndTimeMedicalCare)
                {
                    canpossible = false;
                    break;
                }
                else if (item.StartTimeMedicalCare < medicalAppointment.EndTimeMedicalCare && medicalAppointment.EndTimeMedicalCare < item.EndTimeMedicalCare)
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
                await _context.SaveChangesAsync();
            }
            else
            {
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas y horas");
            }

            return Ok();
        }
    }


}
