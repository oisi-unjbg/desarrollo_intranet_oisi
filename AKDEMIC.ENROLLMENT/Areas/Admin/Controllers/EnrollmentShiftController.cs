using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentShiftViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Diagnostics;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/turno-matricula")]
    public class EnrollmentShiftController : BaseController
    {
        private readonly ITermService _termService;
        private readonly IEnrollmentShiftService _enrollmentShiftService;
        private readonly ICareerService _careerService;
        private readonly ICareerEnrollmentShiftService _careerEnrollmentShiftService;
        private readonly IResolutionService _resolutionService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public EnrollmentShiftController(IOptions<CloudStorageCredentials> storageCredentials,
            ITermService termService, IEnrollmentShiftService enrollmentShiftService, ICareerService careerService,
            ICareerEnrollmentShiftService careerEnrollmentShiftService, IResolutionService resolutionService, IEnrollmentTurnService enrollmentTurnService) : base()
        {
            _termService = termService;
            _enrollmentShiftService = enrollmentShiftService;
            _careerService = careerService;
            _careerEnrollmentShiftService = careerEnrollmentShiftService;
            _resolutionService = resolutionService;
            _enrollmentTurnService = enrollmentTurnService;

            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión horarios para la matrícula online
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var term = await _termService.GetActiveTerm();

            if (term == null) return View("ErrorMessage", "No presenta un periodo académico activo");

            var model = new EnrollmentShiftViewModel
            {
                Term = term.Name
            };

            var enrollmentShift = await _enrollmentShiftService.GetByTerm(term.Id);

            if (enrollmentShift == null) return View(model);

            model.EnrollmentShiftId = enrollmentShift.Id;

            if (!enrollmentShift.WasExecuted) return View("Confirmation", model);

            return View("Summary", model);
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales y sus horarios de matrícula
        /// </summary>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetEnrollmentShiftDatatableClientSide();
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales y sus horarios de matrícula
        /// </summary>
        /// <param name="id">Id de la configuración de horarios</param>
        /// <returns>Lista de escuelas con su horario de matricula</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetCareers(Guid id)
        {
            var result = await _careerEnrollmentShiftService.GetDataDatatableClientSide(id, User);
            return Ok(result);
        }
        /// <summary>
        /// Método para agregar una nueva configuración de horarios y sus escuelas
        /// </summary>
        /// <param name="model">Parámetros a insertar</param>
        /// <returns>Redirecciona al Index del controlador</returns>
        [HttpPost]
        public async Task<IActionResult> Add(EnrollmentShiftViewModel model)
        {
            foreach (var item in model.CareerShifts)
            {
                if (!string.IsNullOrEmpty(item.StartDateTime) && !string.IsNullOrEmpty(item.EndDateTime))
                {
                    if (CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.EndDateTime) < CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.StartDateTime))
                    {
                        ModelState.AddModelError("CareerShifts", "La fecha de fin debe ser mayor a la fecha de inicio");
                    }
                }
            }

            var term = await _termService.GetActiveTerm();

            var storage = new CloudStorageService(_storageCredentials);
            var fileUrl = await storage.UploadProductBinary(model.ResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);

            var resolution = new Resolution
            {
                IssueDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                TableName = nameof(EnrollmentShift), //_context.Model.FindEntityType(typeof(EnrollmentShift)).Relational().TableName,
                Description = $"Turno de Matrícula {term.Name}",
                FilePath = fileUrl,
                Number = model.Resolution,
                UserName = ""
            };

            await _resolutionService.Insert(resolution);

            var careerShifts = new List<CareerEnrollmentShift>();

            foreach (var item in model.CareerShifts)
            {
                if (string.IsNullOrEmpty(item.StartDateTime) || string.IsNullOrEmpty(item.EndDateTime)) continue;

                var careerShift = new CareerEnrollmentShift
                {
                    CareerId = item.CareerId,
                    //EnrollmentShiftId = enrollmentShift.Id,
                    StartDateTime = CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.StartDateTime),
                    EndDateTime = CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.EndDateTime)
                };

                careerShifts.Add(careerShift);
            }

            var enrollmentShift = new EnrollmentShift
            {
                TermId = term.Id,
                Resolution = resolution,
                CareerEnrollmentShifts = careerShifts
            };

            await _enrollmentShiftService.Insert(enrollmentShift);

            ///////////////////////////////////////////////////

            resolution.KeyValue = enrollmentShift.Id;

            await _resolutionService.Update(resolution);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Retorna la vista de edición de la configuración de horarios
        /// </summary>
        /// <returns>Vista de edición</returns>
        [HttpGet("editar")]
        public async Task<IActionResult> Edit()
        {
            var term = await _termService.GetActiveTerm();
            var enrollmentShift = await _enrollmentShiftService.GetByTerm(term.Id);

            var model = new EnrollmentShiftViewModel
            {
                Term = enrollmentShift.Term.Name,
                EnrollmentShiftId = enrollmentShift.Id
            };

            return View(model);
        }
        /// <summary>
        /// Método para guardar la edición de horarios
        /// </summary>
        /// <param name="model">Parámetros actualizados</param>
        /// <returns>Redirecciona al Index del controlador</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Update(EnrollmentShiftViewModel model)
        {
            foreach (var item in model.CareerShifts)
            {
                if (!string.IsNullOrEmpty(item.StartDateTime) && !string.IsNullOrEmpty(item.EndDateTime))
                {
                    if (CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.EndDateTime) < CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.StartDateTime))
                    {
                        ModelState.AddModelError("CareerShifts", "La fecha de fin debe ser mayor a la fecha de inicio");
                    }
                }
            }

            var term = await _termService.GetActiveTerm();

            var storage = new CloudStorageService(_storageCredentials);
            var fileUrl = await storage.UploadProductBinary(model.ResolutionFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);

            var resolution = new Resolution
            {
                IssueDate = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                TableName = nameof(EnrollmentShift),//_context.Model.FindEntityType(typeof(EnrollmentShift)).Relational().TableName,
                Description = $"Turno de Matrícula {term.Name}",
                FilePath = fileUrl,
                Number = model.Resolution,
                UserName = User.GetFullName(),
                KeyValue = model.EnrollmentShiftId
            };

            await _resolutionService.Insert(resolution);

            var careerShifts = new List<CareerEnrollmentShift>();

            foreach (var item in model.CareerShifts)
            {
                if (string.IsNullOrEmpty(item.StartDateTime) || string.IsNullOrEmpty(item.EndDateTime)) continue;

                var careerShift = new CareerEnrollmentShift
                {
                    CareerId = item.CareerId,
                    EnrollmentShiftId = model.EnrollmentShiftId.Value,
                    StartDateTime = CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.StartDateTime),
                    EndDateTime = CORE.Helpers.ConvertHelpers.DatetimepickerToUtcDateTime(item.EndDateTime)
                };

                careerShifts.Add(careerShift);
            }
            await _careerEnrollmentShiftService.UpdateInEnrollmentShift(model.EnrollmentShiftId.Value, careerShifts);

            var enrollmentShift = await _enrollmentShiftService.Get(model.EnrollmentShiftId.Value);

            enrollmentShift.Resolution = resolution;
            enrollmentShift.WasExecuted = false;

            await _enrollmentShiftService.Update(enrollmentShift);

            return RedirectToAction("Index");
        }
        /// <summary>
        /// Método para generar los turnos de matrícula de estudiantes según la configuración
        /// </summary>
        /// <returns>Redirecciona al Index del controlador</returns>
        [HttpPost("generar")]
        public async Task<IActionResult> GenerateTurns()
        {
            var term = await _termService.GetActiveTerm();
            var enrollmentShift = await _enrollmentShiftService.GetByTerm(term.Id);

            if (enrollmentShift.WasExecuted) return RedirectToAction("Index");

            var result = await _enrollmentTurnService.GenerateTurns(enrollmentShift.Id);

            if (!result.Item1)
                ErrorToastMessage(message: result.Item2);
            else
                SuccessToastMessage();

            return RedirectToAction("Index");
        }
        /// <summary>
        /// Método para generar los turnos de matrícula de una escuela específica
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpGet("generar/{careerId}")]
        public async Task<IActionResult> GenerateTurns(Guid careerId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await _termService.GetActiveTerm();
            var enrollmentShift = await _enrollmentShiftService.GetByTerm(term.Id);

            var result = await _enrollmentTurnService.GenerateTurns(enrollmentShift.Id, careerId);

            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok($"Turnos generados. Tiempo transcurrido: {stopwatch.Elapsed}");
        }
        /// <summary>
        /// Retorna la lista de estudiantes y su turno de matricula de una escuela específica
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("estudiantes/get/{id}")]
        public async Task<IActionResult> GetStudents(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _enrollmentTurnService.GetStudentsDetailDatatable(term.Id, id);
            return Ok(result);
        }
    }
}
