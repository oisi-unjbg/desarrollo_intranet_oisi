// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Management.Automation.Language;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Spire.Xls;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INFIRMARY)]
    [Area("Topic")]
    [Route("topico/solicitud-citas-medicas")]
    public class MedicalAppointmentRequestController : BaseController
    {
        private readonly IMedicalAppointmentRequestService _medicalAppointmentRequestService;
        private readonly IMedicalAppointmentService _medicalAppointmentService;
        public MedicalAppointmentRequestController(
            IMedicalAppointmentRequestService medicalAppointmentRequestService,
            IMedicalAppointmentService medicalAppointmentService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, dataTablesService)
        {
            _medicalAppointmentRequestService = medicalAppointmentRequestService;
            _medicalAppointmentService = medicalAppointmentService;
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
            var result = await _medicalAppointmentRequestService.GetAllByDoctorDatatable(sentParameters, user.Id, stateSearch, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var medicalAppointmentRequest = await _medicalAppointmentRequestService.GetInformation(id);

            if (medicalAppointmentRequest == null) return BadRequest("Sucedio un error");

            if (medicalAppointmentRequest.DoctorId != user.Id)
                return BadRequest("No tienes permiso para ver esta información");

            var result = new
            {
                medicalAppointmentRequest.Id,
                medicalAppointmentRequest.UserUserName,
                medicalAppointmentRequest.UserFullName,
                medicalAppointmentRequest.State,
                startTimeMedicalCare = medicalAppointmentRequest.StartTimeMedicalCare.ToLocalDateTimeFormat(),
                endTimeMedicalCare = medicalAppointmentRequest.EndTimeMedicalCare.ToLocalDateTimeFormat()
            };

            return Ok(result);
        }

        [HttpPost("acepta-solicitud-cita")]
        public async Task<IActionResult> AcceptRequest(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var medicalAppointmentRequest = await _medicalAppointmentRequestService.Get(id);

            if (medicalAppointmentRequest == null) return BadRequest("Sucedio un error");

            if (medicalAppointmentRequest.DoctorId != user.Id)
                return BadRequest("No tienes permiso para ver esta información");

            if (medicalAppointmentRequest.State != ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING)
                return BadRequest("Solo se puede aceptar una solicitud que este pendiente");

            if (medicalAppointmentRequest.StartTimeMedicalCare < DateTime.UtcNow)
                return BadRequest("No puedes aceptar una solicitud, cuya fecha de inicio es menor a la fecha actual");

            //Validacion de Cruce con Horarios
            var classCross = await _medicalAppointmentRequestService.StudentCrossClass(user.Id, medicalAppointmentRequest.StartTimeMedicalCare, medicalAppointmentRequest.EndTimeMedicalCare);

            if (classCross) return BadRequest("La fecha de la cita se cruza con alguna de las clases del paciente");

            //Validacion con Horario de cita del Doctor
            var doctorMedicalAppointmentCross = await _medicalAppointmentRequestService.DoctorCrossMedicalAppointment(medicalAppointmentRequest.DoctorId, medicalAppointmentRequest.StartTimeMedicalCare, medicalAppointmentRequest.EndTimeMedicalCare);

            if (doctorMedicalAppointmentCross) return BadRequest("Usted ya tiene una cita dentro de este horario");

            //Validacion con Horario de cita del usuario
            var userMedicalAppointmentCross = await _medicalAppointmentRequestService.UserCrossMedicalAppointment(medicalAppointmentRequest.UserId, medicalAppointmentRequest.StartTimeMedicalCare, medicalAppointmentRequest.EndTimeMedicalCare);

            if (userMedicalAppointmentCross) return BadRequest("El paciente ya tiene una cita dentro de este horario");

            var medicalAppointment = new MedicalAppointment
            {
                UserId = medicalAppointmentRequest.UserId,
                DoctorId = medicalAppointmentRequest.DoctorId,
                StartTimeMedicalCare = medicalAppointmentRequest.StartTimeMedicalCare,
                EndTimeMedicalCare = medicalAppointmentRequest.EndTimeMedicalCare
            };

            await _medicalAppointmentService.Add(medicalAppointment);

            medicalAppointmentRequest.State = ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.ACCEPT;
            medicalAppointmentRequest.MedicalAppointmentId = medicalAppointment.Id;

            await _medicalAppointmentRequestService.Update(medicalAppointmentRequest);

            return Ok();
        }

        [HttpPost("rechaza-solicitud-cita")]
        public async Task<IActionResult> RejectRequest(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);

            var medicalAppointmentRequest = await _medicalAppointmentRequestService.Get(id);

            if (medicalAppointmentRequest == null) return BadRequest("Sucedio un error");

            if (medicalAppointmentRequest.DoctorId != user.Id)
                return BadRequest("No tienes permiso para ver esta información");

            if (medicalAppointmentRequest.State != ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.PENDING)
                return BadRequest("Solo se puede rechazar una solicitud que este pendiente");


            medicalAppointmentRequest.State = ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.REJECT;
            await _medicalAppointmentRequestService.Update(medicalAppointmentRequest);

            return Ok();
        }
    }
}
