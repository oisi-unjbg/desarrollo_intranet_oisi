using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Annex;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.Controllers
{
    [Area("Resolution")]
    [Route("resolucion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class AnnexController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleSectionAnnexService _scaleSectionAnnexService;
        private readonly IStringLocalizer<AnnexController> _localizer;

        public AnnexController(IUserService userService, IScaleSectionService scaleSectionService, 
            IScaleSectionAnnexService scaleSectionAnnexService, 
            IStringLocalizer<AnnexController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _userService = userService;
            _scaleSectionService = scaleSectionService;
            _scaleSectionAnnexService = scaleSectionAnnexService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene los anexos asociados al usuario y una de las secciones escalafonarias
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="sectionId">Identificador de la Seccion Escalafonaria</param>
        /// <returns>Retorna la lista con los anexios especificados por los parametros</returns>
        [HttpGet("{id}/secciones/{sectionId}/anexos/listar")]
        public async Task<IActionResult> GetAnnexes(string id, Guid sectionId)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleSectionAnnexService.GetScaleSectionAnnexesByPaginationParameters(id, sectionId, paginationParameter);

            var filterRecords = await _scaleSectionAnnexService.GetScaleSectionAnnexesQuantity(id, sectionId);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para agregar un anexo al usuario en una seccion escalafonaria
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="sectionId">Identificador de la Seccion</param>
        /// <returns>Retorna una vista o redireccion en caso de error</returns>
        [HttpGet("{id}/secciones/{sectionId}/anexos/crear")]
        public async Task<IActionResult> AddAnnex(string id, Guid sectionId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var sectionNumber = (await _scaleSectionService.Get(sectionId)).SectionNumber;

                var viewModel = new AnnexViewModel
                {
                    UserId = user.Id,
                    ScaleSectionId = sectionId,
                    SectionNumber = sectionNumber,
                    FullName = user.FullName
                };
                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Crea el anexo al usuario y la seccion especificada
        /// </summary>
        /// <param name="viewModel">Modelo que contiene el nuevo anexo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("anexos/crear")]
        public async Task<IActionResult> AddAnnexPost(AnnexViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.AnnexDocument == null)
                return BadRequest(GetDocumentRequiredMessage());

            var storage = new CloudStorageService(_storageCredentials);
            var documentUrl = await GetDocumentUrl(storage, viewModel.AnnexDocument);

            if (documentUrl == null)
                return BadRequest("No se pudo subir el archivo");

            var annex = new ScaleSectionAnnex
            {
                UserId = viewModel.UserId,
                ScaleSectionId = viewModel.ScaleSectionId.Value,
                Name = viewModel.Name,
                IssueAgency = viewModel.IssueAgency,
                Description = viewModel.Description,
                DocumentNumber = viewModel.DocumentNumber,
                AnnexDocument = documentUrl,
                ExpeditionDate = !string.IsNullOrWhiteSpace(viewModel.ExpeditionDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate) : (DateTime?)null,
                BeginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null,
                EndDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null
            };

            await _scaleSectionAnnexService.Insert(annex);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = annex.UserId,
                scaleSectionId = annex.ScaleSectionId,
                annexId = annex.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista para editar un anexo
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="sectionId">Identificador de la seccion</param>
        /// <param name="annexId">Identificador del anexo</param>
        /// <returns>Retorna una vista o redireciona en caso de error</returns>
        [HttpGet("{id}/secciones/{sectionId}/anexos/{annexId}/editar")]
        public async Task<IActionResult> EditAnnex(string id, Guid sectionId, Guid annexId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var annex = await _scaleSectionAnnexService.Get(annexId);

                if (annex == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User", new { area = "Admin", id });
                }

                var sectionNumber = (await _scaleSectionService.Get(sectionId)).SectionNumber;

                var viewModel = new AnnexViewModel
                {
                    AnnexId = annex.Id,
                    UserId = annex.UserId,
                    ScaleSectionId = annex.ScaleSectionId,
                    SectionNumber = sectionNumber,
                    Name = annex.Name,
                    IssueAgency = annex.IssueAgency,
                    Description = annex.Description,
                    DocumentNumber = annex.DocumentNumber,
                    AnnexDocumentUrl = annex.AnnexDocument,
                    ExpeditionDate = annex.ExpeditionDate.HasValue ? annex.ExpeditionDate.Value.ToLocalDateFormat() : null,
                    BeginDate = annex.BeginDate.HasValue ? annex.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = annex.EndDate.HasValue ? annex.EndDate.Value.ToLocalDateFormat() : null,
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Edita un anexo
        /// </summary>
        /// <param name="viewModel">Modelo que contiene el anexo y sus parametros a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("anexos/editar")]
        public async Task<IActionResult> EditAnnexPost(AnnexViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var annex = await _scaleSectionAnnexService.Get(viewModel.AnnexId.Value);

            if (viewModel.AnnexDocument != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                annex.AnnexDocument = await GetDocumentUrl(storage, viewModel.AnnexDocument);
            }

            annex.Name = viewModel.Name;
            annex.DocumentNumber = viewModel.DocumentNumber;
            annex.IssueAgency = viewModel.IssueAgency;
            annex.Description = viewModel.Description;
            annex.ExpeditionDate = !string.IsNullOrWhiteSpace(viewModel.ExpeditionDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate) : (DateTime?)null;
            annex.BeginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            annex.EndDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            await _scaleSectionAnnexService.Update(annex);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = annex.UserId,
                scaleSectionId = annex.ScaleSectionId,
                annexId = annex.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista con el detalle de un anexo
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="sectionId">Identificador de la seccion Escalafonaria</param>
        /// <param name="annexId">Identificador del anexo</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("{id}/secciones/{sectionId}/anexos/{annexId}/detalle")]
        public async Task<IActionResult> AnnexDetail(string id, Guid sectionId, Guid annexId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var annex = await _scaleSectionAnnexService.Get(annexId);

                if (annex == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User", new { area = "Admin", id });
                }

                var sectionNumber = (await _scaleSectionService.Get(sectionId)).SectionNumber;

                var viewModel = new AnnexViewModel
                {
                    AnnexId = annex.Id,
                    UserId = annex.UserId,
                    ScaleSectionId = annex.ScaleSectionId,
                    SectionNumber = sectionNumber,
                    Name = annex.Name,
                    IssueAgency = annex.IssueAgency,
                    Description = annex.Description,
                    DocumentNumber = annex.DocumentNumber,
                    AnnexDocumentUrl = annex.AnnexDocument,
                    ExpeditionDate = annex.ExpeditionDate.HasValue ? annex.ExpeditionDate.Value.ToLocalDateFormat() : null,
                    BeginDate = annex.BeginDate.HasValue ? annex.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = annex.EndDate.HasValue ? annex.EndDate.Value.ToLocalDateFormat() : null,
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Elimina el anexo
        /// </summary>
        /// <param name="annexId">Identificador del anexo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("anexos/{annexId}/eliminar")]
        public async Task<IActionResult> DeleteAnnex(Guid annexId)
        {
            var annex = await _scaleSectionAnnexService.Get(annexId);

            if (annex == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _scaleSectionAnnexService.Delete(annex);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.WORKER_RESOLUTIONS_ANNEXES,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }

        #endregion
    }
}
