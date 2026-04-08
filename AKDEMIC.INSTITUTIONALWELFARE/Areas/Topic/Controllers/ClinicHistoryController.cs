using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.ClinicHistoryViewModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.WeekMedicalAppointmentViewModels;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INFIRMARY)]
    [Area("Topic")]
    [Route("topico/historiales-clinicos")]
    public class ClinicHistoryController : BaseController
    {
        public ClinicHistoryController(AkdemicContext context, UserManager<ApplicationUser> userManager) : base(context, userManager) { }

        /// <summary>
        /// Obtiene la vista inicial de historiales clinicos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de historiales clinicos
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var result = await _context.ClinicHistories
                .Select(x => new
                {
                    code = x.User.UserName,
                    name = x.User.FullName,
                    email = x.User.Email,
                    id = x.UserId
                }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la historia clinica del paciente
        /// </summary>
        /// <param name="userId">Identificador del paciente</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{userId}")]
        public async Task<IActionResult> Details(string userId)
        {
            var result = await _context.ClinicHistories
                .Where(x => x.UserId == userId)
                .Select(x => new ClinicHistoryViewModel
                {
                    Id = x.Id,
                    Age = x.User.Age,
                    UserType = x.User.Type,
                    AcademicDepartment = x.User.Teachers.Where(y => y.UserId == x.UserId).Select(y => y.AcademicDepartment.Name).FirstOrDefault(),
                    Birthday = x.User.BirthDate.ToDateFormat(),
                    FullName = x.User.FullName,
                    ComeFrom = x.User.District.Province.Department.Name + "-" + x.User.District.Province.Name + "-" + x.User.District.Name,
                    DNI = x.User.Dni,
                    CareerName = x.User.Students.Where(y => y.UserId == x.UserId).Select(y => y.Career.Name).FirstOrDefault(),
                    HomeAddress = x.User.Address,
                    Phone = x.User.PhoneNumber,
                    TypeInsurance = "ESSALUD",
                    WorkPlace = "---"
                }).FirstOrDefaultAsync();
            return View(result);
        }

        /// <summary>
        /// Obtiene la receta prescrita en consulta
        /// </summary>
        /// <param name="id">Identificador de la consulta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("receta/{id}")]
        public async Task<IActionResult> Prescriptions(Guid id)
        {

            var result = await _context.TopicConsults
                .Where(x => x.ClinicHistoryId == id)
                .Select(x => new
                {
                    id = x.Id,
                    dateatention = x.HistoricalDate.ToDateFormat(),
                    reason = x.ConsultReason,
                    doctor_name = x.Doctor.FullName

                }).ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion de la consulta medica indicada
        /// </summary>
        /// <param name="id">Identificador de la consulta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("consulta/{id}")]
        public async Task<IActionResult> Consult(Guid id)
        {
            string p_description = "";
            string p_medicalindication = "";
            var prescriptions = await _context.Prescriptions
                .Where(x => x.TopicConsultId == id)
                .FirstOrDefaultAsync();

            if (prescriptions != null)
            {
                p_description = prescriptions.Description;
                p_medicalindication = prescriptions.MedicalIndication;
            }
            var result = await _context.TopicConsults
                .Where(x => x.Id == id)
                .Select(x => new TopicConsultViewModel
                {
                    Attended = x.MedicalAppointment.Attended,
                    Id = x.Id,
                    FullName = x.MedicalAppointment.User.FullName,
                    Age = x.MedicalAppointment.User.Age,
                    HistoricalDate = x.HistoricalDate.ToLocalDateFormat(),
                    CurrentTime = x.CurrentTime.ToLocalDateFormat(),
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
                    NextAppointmentDate = x.NextAppointmentDate.ToLocalDateFormat(),
                    Description = p_description,
                    MedicalIndication = p_medicalindication,
                    SpeacialtyName = string.Join(", ", x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.NUTRITION || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.INFIRMARY)
                        .Select(y => y.Role.Name)),
                    DoctorId = x.DoctorId
                }).FirstOrDefaultAsync();
            return View(result);
        }
    }
}
