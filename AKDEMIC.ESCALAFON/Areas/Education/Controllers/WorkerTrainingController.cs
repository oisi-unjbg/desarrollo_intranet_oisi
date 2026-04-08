using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.WorkerTraining;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.WindowsAzure.Storage.Auth;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Education.Controllers
{
    [Area("Education")]
    [Route("educacion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class WorkerTrainingController : BaseController
    {
        private readonly IWorkerTrainingService _workerTrainingService;

        public WorkerTrainingController
            (
            IDataTablesService dataTablesService,
            IWorkerTrainingService workerTrainingService,
            IUserService userService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(dataTablesService, userService, storageCredentials)
        {
            _workerTrainingService = workerTrainingService;
        }

        /// <summary>
        /// Muestra todas las capacitaciones del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/capacitaciones/listar")]
        public async Task<IActionResult> GetWorkerTrainings(string id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerTrainingService.GetWorkerTrainingDatatble(parameters, id, null);

            return Ok(result);
        }

        /// <summary>
        /// Carga la vista de creacion de capacitaciones
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}/capacitaciones/crear")]
        public async Task<IActionResult> AddWorkerTraining(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new WorkerTrainingViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea una nueva capacitacion para el usuario
        /// </summary>
        /// <param name="model">Modelo de la nueva capacitacion</param>
        /// <returns></returns>
        [HttpPost("capacitaciones/crear")]
        public async Task<IActionResult> AddWorkerTrainingPost(WorkerTrainingViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise el formulario");

            var startDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);

            if (startDate >= endDate)
                return BadRequest("La fecha de fin no debe ser menor o igual a la fecha de inicio");

            var storage = new CloudStorageService(_storageCredentials);

            var workerTraining = new WorkerTraining
            {
                UserId = model.UserId,
                Institution = model.Institution,
                WorkerStudyModality = model.WorkerStudyModality,
                RegisterNumber = model.RegisterNumber,
                StartDate = startDate,
                EndDate = endDate,
                TotalHours = model.TotalHours,
                Type = model.Type,
                Credits = model.Credits
            };

            if (model.TrainingDocument != null)
            {
                workerTraining.TrainingDocumentUrl = await GetDocumentUrl(storage, model.TrainingDocument);
            }

            await _workerTrainingService.Insert(workerTraining);
            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerTraining.UserId,
                workerTrainingId = workerTraining.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista con la capacitacion a editar
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="workerTrainingId">Identificador de la capacitacion</param>
        /// <returns></returns>
        [HttpGet("{id}/capacitaciones/{workerTrainingId}/editar")]
        public async Task<IActionResult> EditWorkerTraining(string id, Guid workerTrainingId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerTraining = await _workerTrainingService.Get(workerTrainingId);

                if (workerTraining == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new WorkerTrainingViewModel
                {
                    EndDate = workerTraining.EndDate.ToLocalDateFormat(),
                    Institution = workerTraining.Institution,
                    WorkerStudyModality = workerTraining.WorkerStudyModality,
                    RegisterNumber = workerTraining.RegisterNumber,
                    StartDate = workerTraining.StartDate.ToLocalDateFormat(),
                    TotalHours = workerTraining.TotalHours,
                    Type = workerTraining.Type,
                    UserId = workerTraining.UserId,
                    WorkerTrainingId = workerTraining.Id,
                    Credits = workerTraining.Credits,
                    FullName = user.FullName,
                    TrainingDocumentUrl = workerTraining.TrainingDocumentUrl,
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "WorkerEducation", new { id });
            }
        }

        /// <summary>
        /// Edita una capacitacion
        /// </summary>
        /// <param name="model">Modelo de la capacitacion</param>
        /// <returns></returns>
        [HttpPost("capacitaciones/editar")]
        public async Task<IActionResult> EditWorkerTrainingPost(WorkerTrainingViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerTraining = await _workerTrainingService.Get(model.WorkerTrainingId.Value);

            var startDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);

            if (startDate >= endDate)
                return BadRequest(GetDateGreaterThanInfoMessage());

            workerTraining.StartDate = startDate;
            workerTraining.EndDate = endDate;
            workerTraining.Institution = model.Institution;
            workerTraining.WorkerStudyModality = model.WorkerStudyModality;
            workerTraining.RegisterNumber = model.RegisterNumber;
            workerTraining.TotalHours = model.TotalHours;
            workerTraining.Type = model.Type;
            workerTraining.Credits = model.Credits;

            await _workerTrainingService.Update(workerTraining);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerTraining.UserId,
                workerTrainingId = workerTraining.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista con el detalle de la capacitacion
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="workerTrainingId">Identificador de la capacitacion</param>
        /// <returns></returns>
        [HttpGet("{id}/capacitaciones/{workerTrainingId}/detalle")]
        public async Task<IActionResult> WorkerTrainingDetail(string id, Guid workerTrainingId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerTraining = await _workerTrainingService.Get(workerTrainingId);

                if(workerTraining == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new WorkerTrainingViewModel
                {
                    EndDate = workerTraining.EndDate.ToLocalDateFormat(),
                    WorkerTrainingId = workerTraining.Id,
                    Institution = workerTraining.Institution,
                    WorkerStudyModalityText = workerTraining.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerTraining.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerTraining.WorkerStudyModality.Value] : "",
                    RegisterNumber = workerTraining.RegisterNumber,
                    StartDate = workerTraining.StartDate.ToLocalDateFormat(),
                    TotalHours = workerTraining.TotalHours,
                    Type = workerTraining.Type,
                    UserId = workerTraining.UserId,
                    Credits = workerTraining.Credits,
                    TrainingDocumentUrl = workerTraining.TrainingDocumentUrl,
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "WorkerEducation", new { id });
            }
        }

        /// <summary>
        /// Elimina la capacitacion
        /// </summary>
        /// <param name="workerTrainingId">Identificador de la Capacitacion</param>
        /// <returns></returns>
        [HttpPost("capacitaciones/{workerTrainingId}/eliminar")]
        public async Task<IActionResult> DeleteOtherStudy(Guid workerTrainingId)
        {
            var workerTraining = await _workerTrainingService.Get(workerTrainingId);

            if (workerTraining == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerTrainingService.Delete(workerTraining);

            return Ok();
        }


        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }
    }
}
