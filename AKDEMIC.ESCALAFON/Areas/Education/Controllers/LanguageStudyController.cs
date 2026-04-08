// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.LanguageStudy;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.Education.Controllers
{
    [Area("Education")]
    [Route("educacion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class LanguageStudyController : BaseController
    {
        private readonly IWorkerLanguageStudyService _workerLanguageStudyService;
        public LanguageStudyController(
            IWorkerLanguageStudyService workerLanguageStudyService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(dataTablesService, userService, storageCredentials)
        {
            _workerLanguageStudyService = workerLanguageStudyService;
        }

        /// <summary>
        /// Obtiene la tabla del estudio de idioma
        /// </summary>
        /// <param name="id">Identificadro del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/idiomas/listar")]
        public async Task<IActionResult> GetWorkerLanguageStudies(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerLanguageStudyService.GetWorkerLanguageStudiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerLanguageStudyService.GetWorkerLanguageStudiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para crear un nuevo idioma
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/idiomas/crear")]
        public async Task<IActionResult> AddWorkerLanguageStudy(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new LanguageStudyViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea un nuevo estudio de idioma
        /// </summary>
        /// <param name="viewModel">Modelo del nuevo estudio de idioma</param>
        /// <returns></returns>
        [HttpPost("idiomas/crear")]
        public async Task<IActionResult> AddWorkerLanguageStudyPost(LanguageStudyViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));


            var storage = new CloudStorageService(_storageCredentials);

            string documentUrl = "";

            if (viewModel.Document != null)
            {
                documentUrl = await GetDocumentUrl(storage, viewModel.Document);
            }

            var workerLanguageStudy = new WorkerLanguageStudy
            {
                UserId = viewModel.UserId,
                InstitutionName = viewModel.InstitutionName,
                LanguageId = viewModel.LanguageId,
                Level = viewModel.Level,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                StudyDocument = documentUrl,
            };

            await _workerLanguageStudyService.Insert(workerLanguageStudy);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerLanguageStudy.UserId,
                studyId = workerLanguageStudy.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista para el estudio de idioma
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio de idioma</param>
        /// <returns></returns>
        [HttpGet("{id}/idiomas/{studyId}/editar")]
        public async Task<IActionResult> EditWorkerLanguageStudy(string id, Guid studyId)
        {
            try
            {

                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerLanguageStudy = await _workerLanguageStudyService.Get(studyId);

                if (workerLanguageStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new LanguageStudyViewModel
                {
                    StudyId = workerLanguageStudy.Id,
                    UserId = id,
                    InstitutionName = workerLanguageStudy.InstitutionName,
                    LanguageId = workerLanguageStudy.LanguageId,
                    Level = workerLanguageStudy.Level,
                    WorkerStudyModality = workerLanguageStudy.WorkerStudyModality,
                    DocumentUrl = workerLanguageStudy.StudyDocument,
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
        /// Edita el estudio de idioma
        /// </summary>
        /// <param name="viewModel">Modelo del estudio de idioma</param>
        /// <returns></returns>
        [HttpPost("idiomas/editar")]
        public async Task<IActionResult> EditWorkerLanguageStudyPost(LanguageStudyViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerLanguageStudy = await _workerLanguageStudyService.Get(viewModel.StudyId.Value);

            if (workerLanguageStudy == null)
                return BadRequest(GetRecordNotFoundMessage());


            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.Document != null)
            {
                workerLanguageStudy.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            workerLanguageStudy.InstitutionName = viewModel.InstitutionName;
            workerLanguageStudy.LanguageId = viewModel.LanguageId;
            workerLanguageStudy.Level = viewModel.Level;
            workerLanguageStudy.WorkerStudyModality = viewModel.WorkerStudyModality;


            await _workerLanguageStudyService.Update(workerLanguageStudy);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerLanguageStudy.UserId,
                studyId = workerLanguageStudy.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista de detalle del estudio de idioma
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del idioma</param>
        /// <returns></returns>
        [HttpGet("{id}/idiomas/{studyId}/detalle")]
        public async Task<IActionResult> WorkerLanguageStudyDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerLanguageStudy = await _workerLanguageStudyService.GetWithIncludes(studyId);

                if (workerLanguageStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new LanguageStudyViewModel
                {
                    StudyId = workerLanguageStudy.Id,
                    UserId = id,
                    DocumentUrl = workerLanguageStudy.StudyDocument,
                    InstitutionName = workerLanguageStudy.InstitutionName,
                    LanguageName = workerLanguageStudy.Language.Name,
                    LevelText = workerLanguageStudy.Level != null && ConstantHelpers.WORKERLANGUAGESTUDY.LEVEL.VALUES.ContainsKey(workerLanguageStudy.Level.Value) ?
                        ConstantHelpers.WORKERLANGUAGESTUDY.LEVEL.VALUES[workerLanguageStudy.Level.Value] : "",
                    WorkerStudyModalityText = workerLanguageStudy.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerLanguageStudy.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerLanguageStudy.WorkerStudyModality.Value] : "",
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
        /// Elimina el estudio de doctorado
        /// </summary>
        /// <param name="studyId">Identificador del estudio de doctorado</param>
        /// <returns></returns>
        [HttpPost("idiomas/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteWorkerLanguageStudy(Guid studyId)
        {
            var workerLanguageStudy = await _workerLanguageStudyService.Get(studyId);

            if (workerLanguageStudy == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerLanguageStudyService.Delete(workerLanguageStudy);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }
        #endregion
    }
}
