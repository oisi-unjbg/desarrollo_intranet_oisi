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
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareViewModels;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Data;
using ClosedXML.Excel;
using System.IO;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Doctor")]
    [Route("doctor/horario-citas")]
    public class WeekMedicalAppointmentController : BaseController
    {
        public WeekMedicalAppointmentController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager) { }
        /// <summary>
        /// Obtiene la vista inicial del horario de las citas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene las citas medica del doctor logeado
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
        /// Obtiene el detalle historico de la cita para el estudiante
        /// </summary>
        /// <param name="id">Identificador de la cita</param>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle-historico/{id}")]
        public async Task<IActionResult> GetHistoricalMedicalDetail(Guid id)
        {
            var currentDate = DateTime.ParseExact(DateTime.UtcNow.ToLocalDateFormat(), ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
            var doctor = await _userManager.GetUserAsync(User);
            var medicalAppoitment = await _context.MedicalAppointments
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    PsychologicalRecordId = x.PsychologicalRecord == null ? null : x.PsychologicalRecord.Id,
                    x.UserId,
                    Isrehabilitated = x.PsychologicalRecord == null ? false : x.PsychologicalRecord.Isrehabilitated,
                    x.User.FullName,
                    x.User.Sex,
                    x.User.Address,
                    x.User.BirthDate,
                    x.User.Age,
                    x.User.UserName,
                    x.User.Dni,
                    x.User.PhoneNumber,
                    DepartmentName = x.User.District.Province.Department.Name,
                    UserType = x.User.Type,
                    AcademicDepartment = x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault(),
                    CareerName = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    CurrentAcademicYear = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.CurrentAcademicYear).FirstOrDefault(),

                })
                .FirstOrDefaultAsync();

            if (medicalAppoitment == null)
            {
                return RedirectToAction(nameof(Areas.Doctor.Controllers.WeekMedicalAppointmentController.Index), "WeekMedicalAppointment");
            }

            if (medicalAppoitment.PsychologicalRecordId == null)
            {
                var psychologicalRecord = new PsychologicalRecord
                {
                    Id = medicalAppoitment.Id,
                    CurrentDate = DateTime.UtcNow.Date,
                };

                await _context.PsychologicalRecords.AddAsync(psychologicalRecord);
                await _context.SaveChangesAsync();
            }
            var listCurrentHistoricalDiagnostic = await _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == medicalAppoitment.PsychologicalRecordId).ToListAsync();
            var currentHistoricalDiagnostic = Guid.Empty;
            if (listCurrentHistoricalDiagnostic.Count != 0)
            {
                currentHistoricalDiagnostic = listCurrentHistoricalDiagnostic.OrderByDescending(x => x.DateHistorical).FirstOrDefault().PsychologicalDiagnosticId;
            }

            var statusRehabilitaded = await _context.PsychologyTestExams
                .AnyAsync(x => x.PsychologicalRecordId == medicalAppoitment.PsychologicalRecordId && x.CreatedAt.Value.Date == currentDate.Date);

            var model = new PsychologicalRecordViewModel
            {
                Id = medicalAppoitment.Id,
                MedicalAppointmet = medicalAppoitment.Id,
                UserType = medicalAppoitment.UserType,
                AcademicDepartment = medicalAppoitment.AcademicDepartment,
                UserId = medicalAppoitment.UserId,
                DoctorView = "true",
                IsTestFinished = statusRehabilitaded,
                IsRehabilitaded = medicalAppoitment.Isrehabilitated,
                FullName = medicalAppoitment.FullName,
                Birthday = $"{medicalAppoitment.BirthDate:dd/MM/yyyy}",
                Sex = ConstantHelpers.SEX.VALUES.ContainsKey(medicalAppoitment.Sex) ?
                    ConstantHelpers.SEX.VALUES[medicalAppoitment.Sex] : "-",
                Address = string.IsNullOrEmpty(medicalAppoitment.Address) ? "" : medicalAppoitment.Address,
                Age = medicalAppoitment.Age,
                UserName = medicalAppoitment.UserName,
                DNI = medicalAppoitment.Dni,
                ComeFrom = medicalAppoitment.DepartmentName,
                CurrentAddress = medicalAppoitment.Address,
                CareerName = medicalAppoitment.CareerName,
                Cycle = medicalAppoitment.CurrentAcademicYear.ToString(),
                Phone = medicalAppoitment.PhoneNumber,
                currenthistoricaldiagnostic = currentHistoricalDiagnostic
            };

            return View(model);
        }

        /// <summary>
        /// Obtiene el detalle historio de las citas del estudiante segun el registro de la ficha psicologica
        /// </summary>
        /// <param name="pid">Identificador de la ficha psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle-historico-todos/{pid}")]
        public async Task<IActionResult> GetHistoricalMedicalHistoric(Guid pid)
        {
            var psychologicalRecord = await _context.PsychologicalRecords
                .Where(x => x.Id == pid)
                .Select(x => new
                {
                    x.Id,
                    MedicalAppointmentId = x.MedicalAppointment.Id,
                    x.MedicalAppointment.UserId,
                })
                .FirstOrDefaultAsync();

            if (psychologicalRecord == null)
                return BadRequest("Sucedio un error");

            var userId = _userManager.GetUserId(User);

            var result = await _context.MedicalAppointments
                .Where(x => x.UserId == psychologicalRecord.UserId && x.DoctorId == userId && x.Attended)
                .Select(x => new
                {
                    Id = x.Id,
                    Datemedicalcare = $"{x.StartTimeMedicalCare.ToDefaultTimeZone().Date:dd/MM/yyyy}",
                    Username = x.User.UserName,
                    Fullname = x.User.FullName,
                    Doctor = x.Doctor.FullName,
                    psychologicalid = psychologicalRecord.Id

                }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Agrega una cita medica
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para la creacion de la nueva cita</param>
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
            //Paciente
            var user = await _context.Users.Where(x => x.Id == model.UserId)
                .FirstOrDefaultAsync();

            if (user == null)
                return BadRequest("No encontró el usuario indicado");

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

                await _context.MedicalAppointments.AddAsync(medicalAppointment);
                await _context.SaveChangesAsync();
            }
            else
            {
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
            }

            return Ok();
        }

        /// <summary>
        /// Elimina una cita medica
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
        /// Obtiene el detalle de la cita medica
        /// </summary>
        /// <param name="id">Identifciador de la cita medica</param>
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
        /// Edita la cita medica
        /// </summary>
        /// <param name="model">Modelo que contiene la información para editar en la cita medica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-cita/post")]
        public async Task<IActionResult> EditMedicalAppointment(WeekMedicalAppointmentViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo editar la cita");
            }
            var canpossible = true;
            var doctorId = _userManager.GetUserId(User);
            var medicalAppointment = await _context.MedicalAppointments.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (medicalAppointment == null)
                return BadRequest("No se encontró la cita");

            var medicalAppointmentRequest = await _context.MedicalAppointmentRequests.Where(x => x.MedicalAppointmentId == medicalAppointment.Id).FirstOrDefaultAsync();

            //Si esta cita fue generada por una solicitud el doctor no puede editarlo
            if (medicalAppointmentRequest != null)
            {
                return BadRequest("Esta cita fue generada por una solicitud, por lo que no se podrá editar.");
            }


            var sdt = DateTime.ParseExact(model.StartTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);
            var edt = DateTime.ParseExact(model.EndTimeMedicalCare, CORE.Helpers.ConstantHelpers.FORMATS.TIME, System.Globalization.CultureInfo.InvariantCulture);

            var std = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(sdt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));
            var etd = TimeZoneInfo.ConvertTimeToUtc(CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.DateMedicalCare).Date.Add(edt.TimeOfDay), CORE.Helpers.ConvertHelpers.FindOperatingSystemTimeZoneById(CORE.Helpers.ConstantHelpers.LINUX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.OSX_TIMEZONE_ID, CORE.Helpers.ConstantHelpers.WINDOWS_TIMEZONE_ID));

            //Paciente
            var user = await _context.Users.Where(x => x.Id == model.UserId)
                .FirstOrDefaultAsync();

            if (user == null)
                return BadRequest("No encontró el usuario indicado");

            medicalAppointment.UserId = user.Id;
            medicalAppointment.DoctorId = doctorId;
            medicalAppointment.StartTimeMedicalCare = std;
            medicalAppointment.EndTimeMedicalCare = etd;

            var lstmedicalAppointments = await _context.MedicalAppointments.Where(x => x.DoctorId == doctorId && x.Id != medicalAppointment.Id).ToListAsync();

            foreach (var item in lstmedicalAppointments)
            {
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
                return BadRequest("Existe un horario asignado o existen cruces con otros horarios establecidos , verifique las fechas");
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene la ficha medica
        /// </summary>
        /// <param name="pid">Identificador de la cita medica</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("ficha/{pid}")]
        public async Task<IActionResult> HistoricalPsychologicMedicalAppointment(Guid pid)
        {
            var currentDate = DateTime.ParseExact(DateTime.UtcNow.ToLocalDateFormat(), ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
            var listcurrentHistoricalDiagnostic = await _context.PsychologicRecordDiagnostics.Where(x => x.PsychologicalRecordId == pid).ToListAsync();
            Guid currentHistoricalDiagnostic = Guid.Empty;
            if (listcurrentHistoricalDiagnostic.Count != 0)
            {
                currentHistoricalDiagnostic = listcurrentHistoricalDiagnostic.OrderByDescending(x => x.DateHistorical).FirstOrDefault().PsychologicalDiagnosticId;
            }

            var result = await _context.Students
                .Where(x => x.PsychologicalRecordId == pid)
                .Select(x => new PsychologicalRecordViewModel
                {
                    Id = x.PsychologicalRecordId,
                    UserId = x.UserId,
                    FullName = x.User.FullName,
                    Birthday = $"{x.User.BirthDate:dd/MM/yyyy}",
                    Sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.User.Sex) ?
                        ConstantHelpers.SEX.VALUES[x.User.Sex] : "-",
                    Address = String.IsNullOrEmpty(x.User.Address) == false ? "" : x.User.Address,
                    Age = x.User.Age,
                    UserName = x.User.UserName,
                    DNI = x.User.Dni,
                    ComeFrom = x.User.District.Province.Department.Name,
                    CurrentAddress = x.User.Address,
                    CareerName = x.Career.Name,
                    Cycle = x.CurrentAcademicYear.ToString(),
                    Phone = x.User.PhoneNumber,
                    currenthistoricaldiagnostic = currentHistoricalDiagnostic
                }).FirstOrDefaultAsync();

            return View(result);
        }

        /// <summary>
        /// Obtiene una lista de la informacion del examen psicologico asociado a una ficha psicologica
        /// </summary>
        /// <param name="pid">Identificador de la ficha psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("test-psicologico/{pid}")]
        public async Task<IActionResult> TestPychologyResults(Guid pid)
        {
            var result = await _context.PsychologyTestExams.Where(x => x.PsychologicalRecordId == pid).GroupBy(x => new { x.CreatedAt.Value.Date })
                .OrderByDescending(x => x.Key.Date)
                .Select(x => new
                {
                    name = $"Test Psicológico - {x.Key.Date:dd/MM/yyyy}",
                    date = $"{x.Key.Date:dd/MM/yyy}"

                }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista del detalle de la informacion del examen psicologico asociado a una ficha psicologica
        /// </summary>
        /// <param name="pid">Identificador de la ficha psicologica</param>
        /// <param name="date">Fecha del examen psicologico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("test-psicologico-detalle")]
        public async Task<IActionResult> TestPychologyDetailResults([FromQuery] Guid pid, [FromQuery] string date)
        {
            var sDateTime = DateTime.ParseExact(date, ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();

            var result = await _context.PsychologyTestExams.Where(x => x.PsychologicalRecordId == pid && x.CreatedAt.Value.Date == sDateTime.Date)
                .Select(x => new
                {
                    description = x.PsychologyTestQuestion.Question,
                    answer = x.Answer

                }).ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la puntuacion historica de los test psicologicos
        /// </summary>
        /// <param name="pid">Identificador de la ficha psicologica</param>
        /// <param name="date">Fecha actual</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("test-psicologico-puntuacion-historica")]
        public async Task<IActionResult> TestPychologyHistoricalResults([FromQuery] Guid pid, [FromQuery] string date)
        {
            var sDateTime = DateTime.ParseExact(date, ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();

            var list1 = await _context.PsychologyTestExams.Include(x => x.PsychologyTestQuestion.Category)
                        .Where(x => x.CreatedAt.Value.Date == sDateTime.Date && x.PsychologicalRecordId == pid)
                        .Select(x => new
                        {
                            x.Answer,
                            c = x.PsychologyTestQuestion.Category
                        }).ToListAsync();

            var list2 = list1.GroupBy(x => x.c).Select(x => new
            {
                name = x.Key.Name,
                count = x.Count(s => s.Answer == true)
            }).ToList();

            return Ok(list2);
        }

        /// <summary>
        /// Obtiene el test psicologico actual
        /// </summary>
        /// <param name="pid">Identificador de la ficha psicologica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("test-actual/{pid}")]
        public async Task<IActionResult> CurrentPsychologyTest(Guid pid)
        {
            DateTime currentDate = DateTime.ParseExact(DateTime.UtcNow.ToLocalDateFormat(), ConstantHelpers.FORMATS.DATE, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();

            var list1 = await _context.PsychologyTestExams.Include(x => x.PsychologyTestQuestion.Category)
                .Where(x => x.CreatedAt.Value.Date == currentDate.Date && x.PsychologicalRecordId == pid)
                .Select(x => new
                {
                    c = x.PsychologyTestQuestion.Category,
                    x.Answer
                }).ToListAsync();

            var list2 = list1.GroupBy(x => x.c)
                                .Select(x => new
                                {
                                    name = x.Key.Name,
                                    count = x.Count(s => s.Answer == true)
                                }).ToList();
            return Ok(list2);
        }


        [HttpGet("citas-programadas/get-excel")]
        public async Task<IActionResult> GetMedicalAppointmentExcelReport(string searchDateTimeInit = null, string searchDateTimeEnd = null)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return BadRequest("Sucedio un error");

            if (string.IsNullOrEmpty(searchDateTimeInit) ||
                string.IsNullOrEmpty(searchDateTimeEnd))
            {
                return BadRequest("Debe especificar las fechas");
            }

            var dateInitTime = ConvertHelpers.DatetimepickerToUtcDateTime(searchDateTimeInit);
            var dateFinishTime = ConvertHelpers.DatetimepickerToUtcDateTime(searchDateTimeEnd);


            if (DateTime.UtcNow.AddMinutes(-5) > dateInitTime)
            {
                return BadRequest("La fecha de inicio y hora no puede ser menor a la fecha y hora actual");
            }

            var medicalAppointments = await _context.MedicalAppointments
                .Where(x => x.DoctorId == user.Id && x.StartTimeMedicalCare >= dateInitTime && x.StartTimeMedicalCare < dateFinishTime)
                .Select(x => new
                {
                    x.User.UserName,
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    x.User.Name,
                    StartTimeMedicalCare = x.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                    EndTimeMedicalCare = x.EndTimeMedicalCare.ToLocalDateTimeFormat(),
                })
                .ToListAsync();

            var dt = new DataTable();

            dt.TableName = "Citas";

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Paterno");
            dt.Columns.Add("Materno");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Inicio de Cita");
            dt.Columns.Add("Fin de Cita");

            foreach (var item in medicalAppointments)
            {
                dt.Rows.Add(item.UserName, item.PaternalSurname, item.MaternalSurname, item.Name, item.StartTimeMedicalCare, item.EndTimeMedicalCare);
            }
            dt.AcceptChanges();

            string fileName = "CitasMedicasProgramadas.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

    }


}
