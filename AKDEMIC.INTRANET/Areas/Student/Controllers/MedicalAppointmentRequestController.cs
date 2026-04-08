using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INTRANET.Areas.Student.Models.MedicalAppointmentRequestViewModels;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INTRANET.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("alumno/solicitud-citas-medicas")]
    public class MedicalAppointmentRequestController : BaseController
    {
        private readonly IMedicalAppointmentRequestService _medicalAppointmentRequestService;

        public MedicalAppointmentRequestController(
            IDataTablesService dataTablesService,
            IMedicalAppointmentRequestService medicalAppointmentRequestService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, dataTablesService)
        {
            _medicalAppointmentRequestService = medicalAppointmentRequestService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(int? state = null, string searchValue = null)
        {
            int? stateSearch = null;
            if (state != -1)
                stateSearch = state;
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _medicalAppointmentRequestService.GetAllByUserDatatable(sentParameters, user.Id, stateSearch, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(MedicalAppointmentRequestViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Revise el formulario");

            var user = await _userManager.GetUserAsync(User);

            var startTimeMedicalCare = ConvertHelpers.DatetimepickerToUtcDateTime(viewModel.StartTimeMedicalCare);

            if (startTimeMedicalCare < DateTime.UtcNow)
                return BadRequest("La fecha y hora de inicio de la cita no puede ser menor a la fecha y hora actual");

            var endTimeMedicalCare = startTimeMedicalCare.AddMinutes(30);

            //Validar doctor
            var isDoctorValid = await _medicalAppointmentRequestService.IsValidDoctor(viewModel.DoctorId);

            if (!isDoctorValid) return BadRequest("El doctor no es valido para este proceso");

            //Validacion de Cruce con Horarios
            var classCross = await _medicalAppointmentRequestService.StudentCrossClass(user.Id, startTimeMedicalCare, endTimeMedicalCare);

            if (classCross) return BadRequest("La fecha de la cita se cruza con alguna de sus clases, revise su horarios");

            //Validacion con Horario de cita del Doctor
            var doctorMedicalAppointmentCross = await _medicalAppointmentRequestService.DoctorCrossMedicalAppointment(viewModel.DoctorId, startTimeMedicalCare, endTimeMedicalCare);

            if (doctorMedicalAppointmentCross) return BadRequest("El doctor ya tiene una cita dentro de este horario");

            //Validacion con Horario de solicitud de cita del Doctor
            var doctorMedicalAppointmentRequestCross = await _medicalAppointmentRequestService.DoctorCrossMedicalAppointmentRequest(viewModel.DoctorId, startTimeMedicalCare, endTimeMedicalCare);

            if (doctorMedicalAppointmentRequestCross) return BadRequest("El doctor ya tiene una solicitud de cita dentro de este horario");

            //Validacion con Horario de cita del usuario
            var userMedicalAppointmentCross = await _medicalAppointmentRequestService.UserCrossMedicalAppointment(user.Id, startTimeMedicalCare, endTimeMedicalCare);

            if (userMedicalAppointmentCross) return BadRequest("Usted ya tiene una cita dentro de este horario");

            //Validacion con Horario de solicitud de cita del usuario
            var userMedicalAppointmentRequestCross = await _medicalAppointmentRequestService.UserCrossMedicalAppointmentRequest(user.Id, startTimeMedicalCare, endTimeMedicalCare);

            if (userMedicalAppointmentRequestCross) return BadRequest("Usted ya tiene una solicitud de cita dentro de este horario");

            var medicalAppointmentRequest = new MedicalAppointmentRequest
            {
                UserId = user.Id,
                DoctorId = viewModel.DoctorId,
                State = ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING,
                StartTimeMedicalCare = startTimeMedicalCare,
                EndTimeMedicalCare = endTimeMedicalCare
            };

            await _medicalAppointmentRequestService.Insert(medicalAppointmentRequest);

            return Ok();
        }


        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var medicalAppointmentRequest = await _medicalAppointmentRequestService.GetInformation(id);

            if (medicalAppointmentRequest == null) return BadRequest("Sucedio un error");

            if (medicalAppointmentRequest.UserId != user.Id)
                return BadRequest("No tienes permiso para ver esta información");

            var result = new
            {
                medicalAppointmentRequest.Id,
                medicalAppointmentRequest.DoctorId,
                medicalAppointmentRequest.DoctorFullName,
                medicalAppointmentRequest.State,
                startTimeMedicalCare = medicalAppointmentRequest.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                endTimeMedicalCare = medicalAppointmentRequest.EndTimeMedicalCare.ToLocalDateTimeFormat()
            };

            return Ok(result);
        }


        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(MedicalAppointmentRequestEditViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var medicalAppointmentRequest = await _medicalAppointmentRequestService.Get(viewModel.Id);

            if (medicalAppointmentRequest.UserId != user.Id)
                return BadRequest("No tienes permiso para editar esta información");

            var startTimeMedicalCare = ConvertHelpers.DatetimepickerToUtcDateTime(viewModel.StartTimeMedicalCare);

            if (startTimeMedicalCare < DateTime.UtcNow)
                return BadRequest("La fecha y hora de inicio de la cita no puede ser menor a la fecha y hora actual");

            var endTimeMedicalCare = startTimeMedicalCare.AddMinutes(30);

            if (medicalAppointmentRequest.State != ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING || medicalAppointmentRequest.MedicalAppointmentId != null)
                return BadRequest("Solo puedes editar una solicitud que tenga estado pendiente y no haya sido asginada");

            //Validar doctor
            var isDoctorValid = await _medicalAppointmentRequestService.IsValidDoctor(viewModel.DoctorId);

            if (!isDoctorValid) return BadRequest("El doctor no es valido para este proceso");

            //Validacion de Cruce con Horarios
            var classCross = await _medicalAppointmentRequestService.StudentCrossClass(user.Id, startTimeMedicalCare, endTimeMedicalCare);

            if (classCross) return BadRequest("La fecha de la cita se cruza con alguna de sus clases, revise su horarios");

            //Validacion con Horario de cita del Doctor
            var doctorMedicalAppointmentCross = await _medicalAppointmentRequestService.DoctorCrossMedicalAppointment(viewModel.DoctorId, startTimeMedicalCare, endTimeMedicalCare);

            if (doctorMedicalAppointmentCross) return BadRequest("El doctor ya tiene una cita dentro de este horario");

            //Validacion con Horario de solicitud de cita del Doctor
            var doctorMedicalAppointmentRequestCross = await _medicalAppointmentRequestService.DoctorCrossMedicalAppointmentRequest(viewModel.DoctorId, startTimeMedicalCare, endTimeMedicalCare, medicalAppointmentRequest.Id);

            if (doctorMedicalAppointmentRequestCross) return BadRequest("El doctor ya tiene una solicitud de cita dentro de este horario");

            //Validacion con Horario de cita del usuario
            var userMedicalAppointmentCross = await _medicalAppointmentRequestService.UserCrossMedicalAppointment(user.Id, startTimeMedicalCare, endTimeMedicalCare);

            if (userMedicalAppointmentCross) return BadRequest("Usted ya tiene una cita dentro de este horario");

            //Validacion con Horario de solicitud de cita del usuario
            var userMedicalAppointmentRequestCross = await _medicalAppointmentRequestService.UserCrossMedicalAppointmentRequest(user.Id, startTimeMedicalCare, endTimeMedicalCare, medicalAppointmentRequest.Id);

            if (userMedicalAppointmentRequestCross) return BadRequest("Usted ya tiene una solicitud de cita dentro de este horario");

            medicalAppointmentRequest.DoctorId = viewModel.DoctorId;
            medicalAppointmentRequest.StartTimeMedicalCare = startTimeMedicalCare;
            medicalAppointmentRequest.EndTimeMedicalCare = endTimeMedicalCare;

            await _medicalAppointmentRequestService.Update(medicalAppointmentRequest);

            return Ok();
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var medicalAppointmentRequest = await _medicalAppointmentRequestService.Get(id);
            if (medicalAppointmentRequest == null) return BadRequest("No se encontró la solicitud");

            if (medicalAppointmentRequest.UserId != user.Id)
                return BadRequest("No tienes permiso para eliminar esta solicitud");

            if (medicalAppointmentRequest.State != ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING || medicalAppointmentRequest.MedicalAppointmentId != null)
                return BadRequest("Solo puedes eliminar una solicitud que tenga estado pendiente y no haya sido asginada");

            await _medicalAppointmentRequestService.Delete(medicalAppointmentRequest);
            return Ok();
        }

    }
}
