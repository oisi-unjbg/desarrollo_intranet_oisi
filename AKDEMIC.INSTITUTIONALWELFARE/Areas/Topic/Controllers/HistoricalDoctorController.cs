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
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.WeekMedicalAppointmentViewModels;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using System.Linq.Expressions;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{

    [Area("Topic")]
    [Authorize(Roles = ConstantHelpers.ROLES.INFIRMARY + "," + ConstantHelpers.ROLES.SUPERADMIN)]
    [Route("topico/historial-de-citas")]
    public class HistoricalDoctorController : BaseController
    {

        public HistoricalDoctorController(
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService
        ) : base(context, userManager, dataTablesService) {

        }
        /// <summary>
        /// Obtiene la vista inicial del historial de citas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el historial de las consultas medicas por cita del doctor logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("historial")]
        public async Task<IActionResult> GetHistoricalMedicalAppointmentDoctor()
        {
            var userId = _userManager.GetUserId(User);
            var result = await _context.TopicConsults
                .Where(x => x.MedicalAppointment.DoctorId == userId && x.MedicalAppointment.Attended)
                .Select(x => new
                {
                    id = x.Id,
                    code = x.MedicalAppointment.User.UserName,
                    name = x.MedicalAppointment.User.FullName,
                    email = x.MedicalAppointment.User.Email,
                    date = x.MedicalAppointment.StartTimeMedicalCare.ToShortDateString(),
                    reffered = x.MedicalAppointment.Reffered
                }).ToListAsync();
            return Ok(result);
        }
        /// <summary>
        /// Obtiene una lista del historial de citas referidas por cita medica y doctor logeado
        /// </summary>
        /// <param name="id">Identificador de cita medica</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("historial-referido/get/{id}")]
        public async Task<IActionResult> GetHistoricalReffered(Guid id)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);

            Expression<Func<HistoricalReferredAppointment, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                default:
                    orderByPredicate = ((x) => x.DateReferred);
                    break;
            }

            var query = _context.HistoricalReferredAppointments
                .Include(x => x.MedicalAppointment).Where(x => x.MedicalAppointmentId == id)
                   .AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescendingCondition(sentParameters.OrderDirection == ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw).Select(x => new
                {
                    id = x.Id,
                    referredBy = x.ReferredByDoctor.FullName,
                    referredTo = string.Join(", ", x.ReferredToDoctor.UserRoles
                    .Where(y=>y.Role.Name == ConstantHelpers.ROLES.INFIRMARY || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.NUTRITION)
                    .Select(y=>y.Role.Name).ToList()),
                    dateReferred = x.DateReferred.ToLocalDateTimeFormat(),
                    observation = x.MedicalAppointment.Observation,
                }).ToListAsync();

            var recordsTotal = data.Count;

            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsTotal = recordsTotal,
                RecordsFiltered = recordsFiltered
            };
            return Ok(newResult);

        }

        /// <summary>
        /// Obtiene informacion de la consulta por cita medica
        /// </summary>
        /// <param name="id">Identificador de la cita medica</param>
        /// <param name="toAdmin">Indicador del administrador</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("consulta/{id}")]
        public async Task<IActionResult> HistoricalMedicalAppointmentDoctor(Guid id, bool? toAdmin = null)
        {
            string p_description = "";
            string p_medicalindication = "";
            var prescriptions = await _context.Prescriptions.Where(x => x.TopicConsult.MedicalAppointment.Id == id).FirstOrDefaultAsync();
            if (prescriptions != null)
            {
                p_description = prescriptions.Description;
                p_medicalindication = prescriptions.MedicalIndication;
            }
            var result = await _context.TopicConsults
                .Where(x => x.MedicalAppointment.Id == id && x.MedicalAppointment.Attended)
                .Select(x => new TopicConsultViewModel
                {
                    Id = x.Id,
                    FullName = x.MedicalAppointment.User.FullName,
                    Age = x.MedicalAppointment.User.Age,
                    HistoricalDate = x.HistoricalDate.ToShortDateString(),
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
                    MedicalIndication = p_medicalindication,
                    ToAdmin = toAdmin.HasValue ? toAdmin.Value : false,
                    SpeacialtyName = string.Join(", ", x.Doctor.UserRoles
                        .Where(y => y.Role.Name == ConstantHelpers.ROLES.INFIRMARY || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.NUTRITION)
                        .Select(y => y.Role.Name).ToList()),
                    DoctorId = x.DoctorId,
                    MedicalDiagnosisId = x.MedicalDiagnosisId.Value
                }).FirstOrDefaultAsync();
            return View(result);
        }

    }
}
