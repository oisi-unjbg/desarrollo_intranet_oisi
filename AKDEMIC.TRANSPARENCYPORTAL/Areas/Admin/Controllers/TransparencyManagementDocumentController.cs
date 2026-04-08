using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TransparencyManagementDocumentViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("admin/documentos-gestion")]
    [Area("Admin")]
    public class TransparencyManagementDocumentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITransparencyManagementDocumentService _transparencyManagementDocumentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public TransparencyManagementDocumentController(
            IDataTablesService dataTablesService,
            ITransparencyManagementDocumentService transparencyManagementDocumentService,
            IOptions<CloudStorageCredentials> storageCredentials

            )
        {
            _dataTablesService = dataTablesService;
            _transparencyManagementDocumentService = transparencyManagementDocumentService;
            _storageCredentials = storageCredentials;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetManagementDocuments()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyManagementDocumentService.GetDatatable(parameters);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddManagementdocuemtn(ManagementDocumentViewModel model)
        {
            if (!model.IsLink)
            {
                if (model.File == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var regulation = new TransparencyManagementDocument
            {
                Title = model.Title,
                IsLink = model.IsLink
            };

            if (model.IsLink)
            {
                regulation.Url = model.Url;
            }
            else
            {
                string extension = Path.GetExtension(model.File.FileName);
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_MANAGEMENT_DOCUMENTS,
                    extension,
                    CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                regulation.Url = fileUrl;
            }

            await _transparencyManagementDocumentService.Insert(regulation);

            return Ok();
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetManagementDocument(Guid id)
        {
            var regulation = await _transparencyManagementDocumentService.Get(id);
            return Ok(regulation);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> UpdateManagementDocument(ManagementDocumentViewModel model)
        {
            if (model.IsLink && string.IsNullOrEmpty(model.Url))
                return BadRequest("Debe ingresar la url externa");

            var document = await _transparencyManagementDocumentService.Get(model.Id.Value);
            var storage = new CloudStorageService(_storageCredentials);

            if (model.IsLink)
            {
                if (!document.IsLink)
                    await storage.TryDelete(document.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_MANAGEMENT_DOCUMENTS);

                document.Url = model.Url;
            }
            else
            {
                if (model.File != null)
                {
                    string extension = Path.GetExtension(model.File.FileName);
                    await storage.TryDelete(document.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_MANAGEMENT_DOCUMENTS);
                    var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                        CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_MANAGEMENT_DOCUMENTS,
                        extension,
                        CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                    await storage.TryDelete(document.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_MANAGEMENT_DOCUMENTS);

                    document.Url = fileUrl;
                }
            }

            document.IsLink = model.IsLink;
            document.Title = model.Title;

            await _transparencyManagementDocumentService.Update(document);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteManagementDocument(Guid id)
        {
            var entity = await _transparencyManagementDocumentService.Get(id);
            await _transparencyManagementDocumentService.Delete(entity);
            return Ok();
        }
    }
}
